// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Una estación del showcase y dueña de su loop (anexo B, 9). Ciclo de una vuelta:
    /// <c>SceneCompositionRoot.Build</c> -> <c>scenario.Begin</c> -> por paso: <c>Tick</c> del ámbito +
    /// <c>scenario.Tick</c> + <see cref="StationProgressCue"/> -> al llegar a <see cref="LoopSeconds"/>:
    /// <c>scenario.End</c> -> <c>Teardown</c> (publica ResetCue y desenlaza las vistas) -> <c>Build</c> -> <c>Begin</c>.
    /// El paso que cruza el final se parte: el loop dura exactamente LoopSeconds aunque el cuadro llegue tarde.
    /// No tiene Update: la avanza el director (<see cref="Step"/>). Aplica la política de cámaras del contrato v1.1 (C).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StationRoot : MonoBehaviour
    {
        public const float DefaultLoopSeconds = 8f;

        /// <summary>Vueltas completas como máximo por paso (un delta enorme no cuelga el cuadro).</summary>
        public const int MaxLoopsPerStep = 4;

        private const double LoopEpsilon = 1e-5;

        [SerializeField] private EffectDefinition definition;
        [SerializeField] private string effectCode = string.Empty;
        [SerializeField] private StationKind kind = StationKind.Tarima;
        [SerializeField, Min(1)] private int span = 1;
        [SerializeField] private StationCameraPolicy cameraPolicy = StationCameraPolicy.MainAlways;
        [Tooltip("Duración del loop si la definición no la trae.")]
        [SerializeField] private float fallbackLoopSeconds = DefaultLoopSeconds;
        [Tooltip("Tamaño de la estación en metros (ancho, alto, profundidad), centrado en el origen y apoyado en el suelo.")]
        [SerializeField] private Vector3 footprint = new Vector3(6f, 4f, 6f);
        [SerializeField] private SceneCompositionRoot composition;
        [SerializeField] private MockWorld world;
        [SerializeField] private StationAnchors anchors;
        [SerializeField] private ViewScope views;
        [SerializeField] private ScenarioAsset scenario;
        [SerializeField] private Camera monitorCamera;
        [SerializeField] private FichaView ficha;
        [SerializeField] private StationPlaceholder placeholder;

        private readonly List<Camera> _cameras = new List<Camera>(2);
        private IShowcaseScenario _scenario;
        private ScenarioContext _context;
        private ILog _log = new NullLog();
        private Camera _main;
        private ShowcaseMode _mode = ShowcaseMode.All;
        private StationActivity _activity = StationActivity.Dormant;
        private bool _initialized;
        private bool _begun;
        private bool _focused;
        private double _loopTime;
        private int _loopCount;
        private int _stride = 1;
        private int _reducedFrames;
        private float _reducedDelta;

        // ------------------------------------------------------------------ datos

        public string EffectCode => definition != null && !string.IsNullOrEmpty(definition.Code) ? definition.Code : effectCode;

        public EffectDefinition Definition => definition;

        public StationKind Kind => kind;

        public int Span => span < 1 ? 1 : span;

        public int Row => definition != null ? definition.Station.Row : 0;

        public int Column => definition != null ? definition.Station.Column : 0;

        public StationCameraPolicy CameraPolicy => cameraPolicy;

        public float LoopSeconds
        {
            get
            {
                if (definition != null && definition.LoopSeconds > 0f && !float.IsInfinity(definition.LoopSeconds))
                {
                    return definition.LoopSeconds;
                }

                return fallbackLoopSeconds > 0f ? fallbackLoopSeconds : DefaultLoopSeconds;
            }
        }

        /// <summary>Segundos desde el inicio de la vuelta en curso.</summary>
        public float LoopTime => (float)_loopTime;

        public float Progress01
        {
            get
            {
                float p = (float)(_loopTime / LoopSeconds);
                return p < 0f ? 0f : p > 1f ? 1f : p;
            }
        }

        /// <summary>Vueltas completas desde Initialize (RestartLoop no cuenta).</summary>
        public int LoopCount => _loopCount;

        /// <summary>Pausa propia de la estación (además de la pausa global del director).</summary>
        public bool Paused { get; set; }

        public bool IsInitialized => _initialized;

        /// <summary>El escenario empezó y la vuelta corre (false en Dormida).</summary>
        public bool IsRunning => _begun;

        public StationActivity Activity => _activity;

        public bool Focused => _focused;

        public IStationAnchors Anchors => anchors;

        public StationAnchors AnchorSet => anchors;

        public IMockWorld World => world;

        public MockWorld MockWorld => world;

        public SceneCompositionRoot Composition => composition;

        public ViewScope Views => views;

        public Camera MonitorCamera => monitorCamera;

        public FichaView Ficha => ficha;

        public StationPlaceholder Placeholder => placeholder;

        public bool IsPlaceholder => placeholder != null;

        public ScenarioAsset ScenarioAsset => scenario;

        public IShowcaseScenario Scenario => _scenario;

        /// <summary>Contexto de la vuelta en curso (null si el ámbito no está construido).</summary>
        public IScenarioContext ScenarioContext => _context;

        /// <summary>Cámaras que ve hoy el ámbito de la estación (según la política).</summary>
        public IReadOnlyList<Camera> ActiveCameras => _cameras;

        public Vector3 Footprint => footprint;

        public Bounds WorldBounds => new Bounds(transform.position + new Vector3(0f, footprint.y * 0.5f, 0f), footprint);

        // ------------------------------------------------------------------ configuración (builders)

        public void Configure(EffectDefinition effect, string code, StationKind stationKind, int stationSpan,
            StationCameraPolicy policy, Vector3 size, SceneCompositionRoot stationComposition, MockWorld stationWorld,
            StationAnchors stationAnchors, ViewScope stationViews, Camera stationMonitorCamera)
        {
            definition = effect;
            effectCode = code ?? string.Empty;
            kind = stationKind;
            span = stationSpan < 1 ? 1 : stationSpan;
            cameraPolicy = policy;
            footprint = size;
            composition = stationComposition;
            world = stationWorld;
            anchors = stationAnchors;
            views = stationViews;
            monitorCamera = stationMonitorCamera;
        }

        public void SetDefinition(EffectDefinition effect)
        {
            definition = effect;
        }

        public void SetScenario(ScenarioAsset asset)
        {
            scenario = asset;
        }

        public void SetFicha(FichaView fichaView)
        {
            ficha = fichaView;
        }

        public void SetPlaceholder(StationPlaceholder marker)
        {
            placeholder = marker;
        }

        public void SetFallbackLoopSeconds(float seconds)
        {
            fallbackLoopSeconds = seconds;
        }

        /// <summary>Política de cámaras que corresponde a un efecto (contrato v1.1, C).</summary>
        public static StationCameraPolicy PolicyFor(StationKind stationKind, IReadOnlyList<string> composes)
        {
            if (stationKind == StationKind.Monitor)
            {
                return StationCameraPolicy.MonitorPlusMainWhenSingleFocused;
            }

            if (stationKind == StationKind.Arena && composes != null)
            {
                for (int i = 0; i < composes.Count; i++)
                {
                    string code = composes[i];
                    if (code != null && code.StartsWith("PP-", StringComparison.Ordinal))
                    {
                        return StationCameraPolicy.MainOnlyWhenFocused;
                    }
                }
            }

            return StationCameraPolicy.MainAlways;
        }

        // ------------------------------------------------------------------ ciclo

        /// <summary>
        /// Prepara la estación: crea el escenario (una vez) y construye el ámbito. Queda Dormida (vistas en su estado
        /// de reinicio, escenario sin empezar) hasta <see cref="Begin"/> o <see cref="SetActivity"/>. Idempotente.
        /// </summary>
        public void Initialize(Camera mainCamera, ILog log)
        {
            if (_initialized)
            {
                if (mainCamera != null)
                {
                    _main = mainCamera;
                }

                return;
            }

            _initialized = true;
            _main = mainCamera;
            _log = log ?? new NullLog();
            if (world != null)
            {
                world.SetLog(_log);
            }

            if (composition == null)
            {
                _log.Error("StationRoot '" + name + "': falta el SceneCompositionRoot; la estación queda inactiva.");
                return;
            }

            if (anchors == null)
            {
                _log.Warn("StationRoot '" + name + "': falta StationAnchors; el escenario no tiene anclas.");
            }

            if (scenario != null)
            {
                if (!string.IsNullOrEmpty(scenario.EffectCode) && !string.Equals(scenario.EffectCode, EffectCode, StringComparison.Ordinal))
                {
                    _log.Warn("StationRoot '" + name + "': el escenario es de " + scenario.EffectCode + " y la estación de " + EffectCode + ".");
                }

                try
                {
                    _scenario = scenario.Create();
                }
                catch (Exception exception)
                {
                    _log.Error("StationRoot '" + name + "': ScenarioAsset.Create lanzó una excepción. " + exception);
                }
            }

            StationActivity requested = _activity;   // un SetActivity anterior a Initialize se respeta
            _activity = StationActivity.Dormant;
            BuildScope();
            SetMonitorCameraEnabled(false);
            PublishProgress();
            if (requested != StationActivity.Dormant)
            {
                SetActivity(requested, _stride);
            }
        }

        /// <summary>Empieza la vuelta si no corría (pasa de Dormida a Activa).</summary>
        public void Begin()
        {
            if (!_initialized)
            {
                Initialize(_main, _log);
            }

            if (_activity == StationActivity.Dormant)
            {
                _activity = StationActivity.Active;
                SetMonitorCameraEnabled(true);
            }

            if (!IsBuilt)
            {
                BuildScope();
            }

            if (!_begun)
            {
                BeginScenario();
            }
        }

        /// <summary>Avanza la estación <paramref name="deltaTime"/> segundos (no hace nada en pausa o Dormida).</summary>
        public void Step(float deltaTime)
        {
            if (!_initialized || Paused || !_begun || _activity == StationActivity.Dormant)
            {
                return;
            }

            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime <= 0f)
            {
                return;
            }

            if (_activity == StationActivity.Reduced && _stride > 1)
            {
                _reducedDelta += deltaTime;
                _reducedFrames++;
                if (_reducedFrames < _stride)
                {
                    return;
                }

                deltaTime = _reducedDelta;
                _reducedDelta = 0f;
                _reducedFrames = 0;
            }

            Advance(deltaTime);
        }

        /// <summary>Corta la vuelta en curso y empieza otra desde 0 (si estaba Dormida, sólo reinicia el ámbito).</summary>
        public void RestartLoop()
        {
            if (!_initialized)
            {
                return;
            }

            bool run = _begun || _activity != StationActivity.Dormant;
            EndScenario();
            TeardownScope();
            BuildScope();
            _loopTime = 0d;
            if (run)
            {
                BeginScenario();
            }
            else
            {
                PublishProgress();
            }
        }

        /// <summary>Tecla E o clic: la acción principal del escenario fuera de la línea de tiempo.</summary>
        public void Interact()
        {
            if (!_begun || _scenario == null)
            {
                return;
            }

            try
            {
                _scenario.TriggerInteraction();
            }
            catch (Exception exception)
            {
                _log.Error("StationRoot '" + name + "': TriggerInteraction lanzó una excepción. " + exception);
            }
        }

        /// <summary>
        /// Política de cámaras (contrato v1.1, C): decide la lista de cámaras del ámbito según el tipo de estación,
        /// si está enfocada y el modo.
        /// </summary>
        public void SetFocus(Camera main, bool focused, ShowcaseMode mode)
        {
            if (main != null)
            {
                _main = main;
            }

            _focused = focused;
            _mode = mode;
            ApplyCameras();
        }

        /// <summary>
        /// Activa (cada paso), Reducida (cada <paramref name="reducedStride"/> pasos) o Dormida (vuelve al estado de
        /// reinicio y no corre).
        /// </summary>
        public void SetActivity(StationActivity activity, int reducedStride = StationActivityPolicy.DefaultReducedStride)
        {
            _stride = reducedStride < 1 ? 1 : reducedStride;
            if (activity == _activity)
            {
                return;
            }

            StationActivity previous = _activity;
            _activity = activity;
            _reducedDelta = 0f;
            _reducedFrames = 0;
            if (!_initialized)
            {
                return;
            }

            if (activity == StationActivity.Dormant)
            {
                bool wasRunning = _begun;
                EndScenario();
                if (wasRunning)
                {
                    TeardownScope();
                    BuildScope();
                }

                _loopTime = 0d;
                PublishProgress();
                SetMonitorCameraEnabled(false);
                return;
            }

            SetMonitorCameraEnabled(true);
            if (previous == StationActivity.Dormant)
            {
                if (!IsBuilt)
                {
                    BuildScope();
                }

                if (!_begun)
                {
                    BeginScenario();
                }
            }
        }

        /// <summary>Pose del ancla "Camara" (o la de por defecto: 7 m al frente, 1,7 m de alto, mirando a 1,2 m).</summary>
        public void GetCameraPose(out Vector3 position, out Quaternion rotation)
        {
            if (anchors != null && anchors.TryFind(StationAnchors.CameraName, out Transform anchor))
            {
                position = anchor.position;
                rotation = anchor.rotation;
                return;
            }

            position = transform.TransformPoint(new Vector3(0f, 1.7f, -7f));
            Vector3 target = transform.TransformPoint(new Vector3(0f, 1.2f, 0f));
            rotation = Quaternion.LookRotation(target - position, Vector3.up);
        }

        public void SetFichaVisible(bool visible)
        {
            if (ficha != null)
            {
                ficha.gameObject.SetActive(visible);
            }
        }

        /// <summary>Termina la vuelta y desarma el ámbito (al destruir la escena).</summary>
        public void Shutdown()
        {
            EndScenario();
            TeardownScope();
            _initialized = false;
            _activity = StationActivity.Dormant;
        }

        private void OnDestroy()
        {
            if (_initialized)
            {
                // INT: al cerrar la escena no se llama composition.Teardown(): su Teardown "vivo" saca el Pool de la
                // jerarquía y, en plena descarga, ese objeto quedaba huérfano ("Some objects were not cleaned up").
                // El SceneCompositionRoot se desarma solo en su OnDestroy (Teardown(destroying: true)).
                EndScenario();
                _context = null;
                _initialized = false;
                _activity = StationActivity.Dormant;
            }
        }

        // ------------------------------------------------------------------ interno

        private bool IsBuilt => composition != null && composition.IsBuilt;

        private void Advance(float deltaTime)
        {
            double remaining = deltaTime;
            int loops = 0;
            while (remaining > 0d && _begun)
            {
                double toEnd = LoopSeconds - _loopTime;
                double step = remaining < toEnd ? remaining : toEnd;
                if (step > 0d)
                {
                    TickOnce((float)step);
                    remaining -= step;
                }

                if (_loopTime >= LoopSeconds - LoopEpsilon)
                {
                    CompleteLoop();
                    loops++;
                    if (loops >= MaxLoopsPerStep)
                    {
                        break;
                    }
                }
                else if (step <= 0d)
                {
                    break;
                }
            }

            PublishProgress();
        }

        private void TickOnce(float deltaTime)
        {
            try
            {
                composition.Tick(deltaTime);
            }
            catch (Exception exception)
            {
                _log.Error("StationRoot '" + name + "': el Tick del ámbito lanzó una excepción. " + exception);
            }

            _loopTime += deltaTime;
            if (_scenario == null)
            {
                return;
            }

            try
            {
                _scenario.Tick((float)_loopTime, deltaTime);
            }
            catch (Exception exception)
            {
                _log.Error("StationRoot '" + name + "': el escenario lanzó una excepción en Tick. " + exception);
            }
        }

        private void CompleteLoop()
        {
            EndScenario();
            TeardownScope();
            BuildScope();
            BeginScenario();
            _loopCount++;
        }

        private void BuildScope()
        {
            if (composition == null)
            {
                return;
            }

            try
            {
                composition.Build();
            }
            catch (Exception exception)
            {
                _log.Error("StationRoot '" + name + "': SceneCompositionRoot.Build lanzó una excepción. " + exception);
            }

            if (!composition.IsBuilt)
            {
                _context = null;
                _log.Error("StationRoot '" + name + "': el ámbito no quedó construido.");
                return;
            }

            ApplyCameras();
            Scope scope = composition.Scope;
            _context = new ScenarioContext(scope.Domain, scope.Clock, scope.Scheduler, scope.Random, anchors, world, LoopSeconds);
        }

        private void BeginScenario()
        {
            _loopTime = 0d;
            _reducedDelta = 0f;
            _reducedFrames = 0;
            if (!IsBuilt || _context == null)
            {
                return;
            }

            if (world != null)
            {
                world.Clear();
            }

            _begun = true;
            if (_scenario != null)
            {
                try
                {
                    _scenario.Begin(_context);
                }
                catch (Exception exception)
                {
                    _log.Error("StationRoot '" + name + "': el escenario lanzó una excepción en Begin. " + exception);
                }
            }

            PublishProgress();
        }

        private void EndScenario()
        {
            if (!_begun)
            {
                return;
            }

            _begun = false;
            if (_scenario == null)
            {
                return;
            }

            try
            {
                _scenario.End();
            }
            catch (Exception exception)
            {
                _log.Error("StationRoot '" + name + "': el escenario lanzó una excepción en End. " + exception);
            }
        }

        private void TeardownScope()
        {
            _context = null;
            if (IsBuilt)
            {
                try
                {
                    composition.Teardown();
                }
                catch (Exception exception)
                {
                    _log.Error("StationRoot '" + name + "': SceneCompositionRoot.Teardown lanzó una excepción. " + exception);
                }
            }

            if (world != null)
            {
                world.Clear();
            }
        }

        private void ApplyCameras()
        {
            _cameras.Clear();
            switch (cameraPolicy)
            {
                case StationCameraPolicy.MonitorPlusMainWhenSingleFocused:
                    if (monitorCamera != null)
                    {
                        _cameras.Add(monitorCamera);
                    }

                    if (_focused && _mode == ShowcaseMode.Single && _main != null)
                    {
                        _cameras.Add(_main);
                    }

                    break;

                case StationCameraPolicy.MainOnlyWhenFocused:
                    if (_focused && _main != null)
                    {
                        _cameras.Add(_main);
                    }

                    break;

                default:
                    if (_main != null)
                    {
                        _cameras.Add(_main);
                    }

                    break;
            }

            if (IsBuilt)
            {
                composition.SetCameras(_cameras);
            }
        }

        private void SetMonitorCameraEnabled(bool enabled)
        {
            if (monitorCamera != null)
            {
                monitorCamera.enabled = enabled;
            }
        }

        private void PublishProgress()
        {
            if (!IsBuilt)
            {
                return;
            }

            ICueBus cues = composition.Scope.Cues;
            if (cues != null)
            {
                cues.Publish(new StationProgressCue(Progress01, LoopSeconds));
            }
        }
    }
}
