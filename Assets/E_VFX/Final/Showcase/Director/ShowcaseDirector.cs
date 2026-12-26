// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Director del showcase: modos (Ver todos / Uno por uno), estación enfocada (siempre hay una), pausa, reinicio,
    /// interacción, cámara y fichas. No conoce ningún efecto concreto. Cada paso: cámara -> actividad de cada
    /// estación (<see cref="StationActivityPolicy"/>) -> <c>StationRoot.Step</c> de todas.
    /// Con <see cref="AutoStep"/> (por defecto) avanza solo en Update con el delta del cuadro; los tests lo apagan y
    /// llaman a <see cref="Step"/> a mano.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShowcaseDirector : MonoBehaviour, IShowcaseCommandSink
    {
        private static readonly IReadOnlyList<StationRoot> NoStations = Array.Empty<StationRoot>();

        [SerializeField] private ShowcaseCompositionRoot root;
        [SerializeField] private ShowcaseCameraRig rig;
        [SerializeField] private Camera mainCamera;
        [SerializeField] private ShowcaseMode initialMode = ShowcaseMode.All;
        [SerializeField] private bool autoStep = true;
        [SerializeField] private StationActivityPolicy policy = new StationActivityPolicy();

        [Tooltip("Delta máximo por paso (s): un cuadro trabado no salta medio loop.")]
        [SerializeField, Min(0.01f)] private float maxDeltaTime = 0.1f;

        private readonly Plane[] _frustum = new Plane[6];
        private ShowcaseMode _mode = ShowcaseMode.All;
        private CameraRigMode _allModeRig = CameraRigMode.Selector;
        private int _focused;
        private bool _started;

        public IReadOnlyList<StationRoot> Stations => root != null ? root.Stations : NoStations;

        public int FocusedIndex => _focused;

        public StationRoot Focused
        {
            get
            {
                IReadOnlyList<StationRoot> list = Stations;
                return _focused >= 0 && _focused < list.Count ? list[_focused] : null;
            }
        }

        public ShowcaseMode Mode => _mode;

        /// <summary>Pausa global de los loops (la cámara sigue).</summary>
        public bool Paused { get; set; }

        public Camera MainCamera => mainCamera;

        public ShowcaseCameraRig Rig => rig;

        public StationActivityPolicy Policy => policy;

        /// <summary>Si es true, Update llama a Step(Time.deltaTime).</summary>
        public bool AutoStep
        {
            get => autoStep;
            set => autoStep = value;
        }

        public bool HelpVisible { get; set; }

        public bool FichasVisible { get; private set; } = true;

        public bool IsStarted => _started;

        /// <summary>Para builders.</summary>
        public void Configure(ShowcaseCompositionRoot compositionRoot, ShowcaseCameraRig cameraRig, Camera camera, ShowcaseMode startMode)
        {
            root = compositionRoot;
            rig = cameraRig;
            mainCamera = camera;
            initialMode = startMode;
        }

        /// <summary>Inicializa las estaciones, arma la cámara y enfoca la primera (idempotente; lo llama Start).</summary>
        public void StartShowcase()
        {
            if (_started)
            {
                return;
            }

            _started = true;
            if (root == null)
            {
                Debug.LogError("[Showcase] ShowcaseDirector: falta la referencia al ShowcaseCompositionRoot.");
                return;
            }

            root.Initialize();
            if (rig != null)
            {
                rig.Initialize(Stations);
            }

            _mode = initialMode;
            _focused = 0;
            ApplyFocus(true, true);
            UpdateActivities();
        }

        public void Execute(ShowcaseCommand command, int argument)
        {
            if (!_started)
            {
                StartShowcase();
            }

            switch (command)
            {
                case ShowcaseCommand.ToggleMode:
                    SetMode(_mode == ShowcaseMode.All ? ShowcaseMode.Single : ShowcaseMode.All);
                    break;
                case ShowcaseCommand.Next:
                    Focus(_focused + 1);
                    break;
                case ShowcaseCommand.Previous:
                    Focus(_focused - 1);
                    break;
                case ShowcaseCommand.GotoRow:
                    GotoRow(argument);
                    break;
                case ShowcaseCommand.PauseResume:
                    Paused = !Paused;
                    break;
                case ShowcaseCommand.RestartLoop:
                    if (Focused != null)
                    {
                        Focused.RestartLoop();
                    }

                    break;
                case ShowcaseCommand.Interact:
                    if (Focused != null)
                    {
                        Focused.Interact();
                    }

                    break;
                case ShowcaseCommand.Tour:
                    ToggleRig(CameraRigMode.Tour);
                    break;
                case ShowcaseCommand.FreeCamera:
                    ToggleRig(CameraRigMode.Free);
                    break;
                case ShowcaseCommand.ToggleFichas:
                    SetFichasVisible(!FichasVisible);
                    break;
                case ShowcaseCommand.Help:
                    HelpVisible = !HelpVisible;
                    break;
            }
        }

        /// <summary>Enfoca la estación (con vuelta al otro extremo) y lleva la cámara a su ancla.</summary>
        public void Focus(int index)
        {
            if (!_started)
            {
                StartShowcase();
            }

            int count = Stations.Count;
            if (count == 0)
            {
                return;
            }

            int wrapped = ((index % count) + count) % count;
            if (rig != null && rig.Mode == CameraRigMode.Tour)
            {
                rig.SetMode(CameraRigMode.Selector, wrapped);
                if (_mode == ShowcaseMode.All)
                {
                    _allModeRig = CameraRigMode.Selector;
                }
            }

            _focused = wrapped;
            ApplyFocus(true, false);
            UpdateActivities();
        }

        public void SetMode(ShowcaseMode mode)
        {
            if (!_started)
            {
                StartShowcase();
            }

            if (mode == _mode)
            {
                return;
            }

            if (rig != null)
            {
                if (mode == ShowcaseMode.Single)
                {
                    _allModeRig = rig.Mode;
                    if (rig.Mode == CameraRigMode.Tour)
                    {
                        rig.SetMode(CameraRigMode.Selector, _focused);
                    }
                }
                else if (_allModeRig == CameraRigMode.Tour)
                {
                    rig.SetMode(CameraRigMode.Tour, _focused);
                }
            }

            _mode = mode;
            ApplyFocus(true, false);
            UpdateActivities();
        }

        /// <summary>Enfoca la primera estación de esa fila (0 = SH-OP ... 6 = EX). Si no hay ninguna, no hace nada.</summary>
        public void GotoRow(int row)
        {
            IReadOnlyList<StationRoot> list = Stations;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].Row == row)
                {
                    Focus(i);
                    return;
                }
            }
        }

        public void SetFichasVisible(bool visible)
        {
            FichasVisible = visible;
            IReadOnlyList<StationRoot> list = Stations;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    list[i].SetFichaVisible(visible);
                }
            }
        }

        /// <summary>Entrada analógica de la cámara libre (la manda ShowcaseInput).</summary>
        public void FreeCameraInput(Vector3 move, Vector2 lookDelta, bool fast)
        {
            if (rig != null)
            {
                rig.SetFreeInput(move, lookDelta, fast);
            }
        }

        /// <summary>Un paso del showcase: cámara, actividades y loops (los loops no avanzan en pausa).</summary>
        public void Step(float deltaTime)
        {
            if (!_started)
            {
                StartShowcase();
            }

            if (float.IsNaN(deltaTime) || deltaTime < 0f)
            {
                deltaTime = 0f;
            }

            if (deltaTime > maxDeltaTime)
            {
                deltaTime = maxDeltaTime;
            }

            if (rig != null)
            {
                rig.Step(deltaTime);
                if (rig.Mode == CameraRigMode.Tour)
                {
                    int touring = rig.TourStationIndex;
                    if (touring >= 0 && touring < Stations.Count && touring != _focused)
                    {
                        _focused = touring;
                        ApplyFocus(false, false);
                    }
                }
            }

            UpdateActivities();
            if (Paused)
            {
                return;
            }

            IReadOnlyList<StationRoot> list = Stations;
            for (int i = 0; i < list.Count; i++)
            {
                StationRoot station = list[i];
                if (station != null)
                {
                    station.Step(deltaTime);
                }
            }
        }

        private void Start()
        {
            StartShowcase();
        }

        private void Update()
        {
            if (autoStep)
            {
                Step(Time.deltaTime);
            }
        }

        private void ToggleRig(CameraRigMode mode)
        {
            if (rig == null)
            {
                return;
            }

            CameraRigMode next = rig.Mode == mode ? CameraRigMode.Selector : mode;
            if (next == CameraRigMode.Tour && _mode == ShowcaseMode.Single)
            {
                // El recorrido es de "Ver todos".
                _allModeRig = CameraRigMode.Tour;
                SetMode(ShowcaseMode.All);
                return;
            }

            if (next == CameraRigMode.Selector)
            {
                StationRoot focused = Focused;
                if (focused != null)
                {
                    rig.FocusOn(focused, false);
                }
            }

            rig.SetMode(next, _focused);
            if (_mode == ShowcaseMode.All)
            {
                _allModeRig = next;
            }
        }

        private void ApplyFocus(bool moveCamera, bool instant)
        {
            IReadOnlyList<StationRoot> list = Stations;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null)
                {
                    list[i].SetFocus(mainCamera, i == _focused, _mode);
                }
            }

            StationRoot focused = Focused;
            if (moveCamera && rig != null && focused != null)
            {
                rig.FocusOn(focused, instant);
            }
        }

        private void UpdateActivities()
        {
            IReadOnlyList<StationRoot> list = Stations;
            bool haveFrustum = mainCamera != null;
            Vector3 eye = Vector3.zero;
            if (haveFrustum)
            {
                GeometryUtility.CalculateFrustumPlanes(mainCamera, _frustum);
                eye = mainCamera.transform.position;
            }

            int stride = policy.EffectiveStride;
            for (int i = 0; i < list.Count; i++)
            {
                StationRoot station = list[i];
                if (station == null)
                {
                    continue;
                }

                Bounds bounds = station.WorldBounds;
                float distance = haveFrustum ? Vector3.Distance(eye, bounds.center) : 0f;
                bool inView = !haveFrustum || GeometryUtility.TestPlanesAABB(_frustum, bounds);
                StationActivity activity = policy.Evaluate(_mode, i == _focused, distance, inView);
                station.SetActivity(activity, stride);
            }
        }
    }
}
