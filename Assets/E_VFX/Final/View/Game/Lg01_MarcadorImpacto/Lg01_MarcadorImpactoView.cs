// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// Vista del marcador de impacto (LG-01, efecto 30). Un quad (<c>M_Quad_Camara</c>) con
    /// <c>Shaders/LG-01_MarcadorImpacto.shadergraph</c> (sin luz, aditivo, sin prueba de profundidad) que se dibuja delante
    /// de la cámara principal del ámbito: cuatro marcas en polares que se abren alrededor de la mira y se apagan.
    /// <list type="bullet">
    /// <item>Cada <see cref="HitMarkerCue"/> reinicia la animación con el estilo del golpe (<see cref="Lg01_MarkerStyle"/>)
    /// y el quad aparece en ese mismo cuadro; a los <c>DurationSeconds</c> (como mucho 0,25 s) el renderer se apaga.</item>
    /// <item>Las propiedades <c>_Avance</c>, <c>_ColorMarcador</c>, <c>_Escala</c> y <c>_Giro</c> se escriben con
    /// <see cref="MaterialDriver"/> (bloque de propiedades: nunca se instancia el material).</item>
    /// <item>El quad no se cuelga de la cámara (no se toca la jerarquía del juego): se ubica justo antes de que la
    /// cámara principal dibuje (<c>RenderPipelineManager.beginCameraRendering</c>) y también en <c>LateUpdate</c>.</item>
    /// <item>El tiempo sale de <c>Context.Clock</c>: con el reloj del ámbito quieto el marcador queda quieto.</item>
    /// </list>
    /// </summary>
    public sealed class Lg01_MarcadorImpactoView : CueViewBehaviour
    {
        public const string AdvanceProperty = "_Avance";
        // G2b (Integrador, C-05): "_Color" es una referencia por defecto y el DSL de Shader Graph la rechaza al guardar.
        public const string ColorProperty = "_ColorMarcador";
        public const string ScaleProperty = "_Escala";
        public const string SpinProperty = "_Giro";

        private static readonly int AdvanceId = Shader.PropertyToID(AdvanceProperty);
        private static readonly int ColorId = Shader.PropertyToID(ColorProperty);
        private static readonly int ScaleId = Shader.PropertyToID(ScaleProperty);
        private static readonly int SpinId = Shader.PropertyToID(SpinProperty);

        [SerializeField] private Lg01_MarcadorImpactoViewConfig config;

        [Tooltip("El quad con el material de LG-01 (hijo de esta vista).")]
        [SerializeField] private MeshRenderer marker;

        private MaterialDriver _driver;
        private Lg01_MarkerStyle _style;
        private Lg01_MarkerTuning _tuning = Lg01_MarkerTuning.CreateDefault();
        private float _startedAt;
        private bool _showing;
        private bool _cameraHooked;

        /// <summary>true mientras el marcador está a la vista.</summary>
        public bool IsShowing => _showing;

        /// <summary>Marcadores mostrados desde el último reinicio (diagnóstico y tests).</summary>
        public int ShownCount { get; private set; }

        /// <summary>Estilo del último marcador.</summary>
        public Lg01_MarkerStyle LastStyle => _style;

        /// <summary>Último avance escrito en el material (0..1).</summary>
        public float LastAdvance { get; private set; }

        public MeshRenderer Marker => marker;

        public Lg01_MarcadorImpactoViewConfig Config => config;

        /// <summary>Para los builders y las pruebas.</summary>
        public void Configure(Lg01_MarcadorImpactoViewConfig viewConfig, MeshRenderer markerRenderer)
        {
            config = viewConfig;
            marker = markerRenderer;
        }

        /// <summary>Convierte la config en los números de la vista (sin Unity: lo usan los tests).</summary>
        public static Lg01_MarkerTuning Tuning(Lg01_MarcadorImpactoViewConfig source)
        {
            if (source == null)
            {
                return Lg01_MarkerTuning.CreateDefault();
            }

            return new Lg01_MarkerTuning
            {
                DurationSeconds = source.DurationSeconds,
                LethalExtraSeconds = source.LethalExtraSeconds,
                ScaleMin = source.ScaleMin,
                ScaleMax = source.ScaleMax,
                LethalScale = source.LethalScale,
                BodyColor = source.BodyColor,
                HeadColor = source.HeadColor,
                LethalColor = source.LethalColor,
                RestSpinRadians = source.RestSpinRadians,
                SpinTravelRadians = source.SpinTravelRadians,
                DistanceMeters = source.DistanceMeters,
                ScreenFraction = source.ScreenFraction,
            };
        }

        protected override void OnBind()
        {
            if (config == null)
            {
                Context.Log.Warn(name + ": Lg01_MarcadorImpactoView sin config; se usan los valores por defecto.");
            }

            _tuning = Tuning(config);
            if (marker == null)
            {
                Context.Log.Warn(name + ": Lg01_MarcadorImpactoView sin quad; no va a dibujar.");
            }
            else
            {
                _driver = new MaterialDriver(marker);
            }

            Listen<HitMarkerCue>(OnHitMarker);
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            _cameraHooked = true;
            OnReset();
        }

        protected override void OnReset()
        {
            Hide();
            ShownCount = 0;
            LastAdvance = 0f;
            _driver?.Clear();
        }

        protected override void OnUnbind()
        {
            if (_cameraHooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                _cameraHooked = false;
            }

            Hide();
            _driver?.Clear();
            _driver = null;
        }

        private void OnHitMarker(in HitMarkerCue cue)
        {
            _style = Lg01_MarkerStyle.Compute(in cue, in _tuning);
            _startedAt = Context.Clock.Time;
            _showing = true;
            ShownCount++;
            Write(0f);
            if (marker != null)
            {
                marker.enabled = true;
            }

            Follow(PrimaryCamera());
        }

        private void LateUpdate()
        {
            if (!IsBound || !_showing)
            {
                return;
            }

            float t = (Context.Clock.Time - _startedAt) / _style.DurationSeconds;
            if (t >= 1f)
            {
                Hide();
                return;
            }

            Write(t);
            Follow(PrimaryCamera());
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (_showing && IsBound && camera != null && camera == PrimaryCamera())
            {
                Follow(camera);
            }
        }

        private void Write(float t)
        {
            float advance = Lg01_MarkerStyle.Advance(t);
            LastAdvance = advance;
            if (_driver == null)
            {
                return;
            }

            _driver.SetFloat(AdvanceId, advance);
            _driver.SetColor(ColorId, _style.Color);
            _driver.SetFloat(ScaleId, _style.Scale);
            _driver.SetFloat(SpinId, _style.SpinAt(advance));
            _driver.Apply();
        }

        private void Hide()
        {
            _showing = false;
            if (marker != null)
            {
                marker.enabled = false;
            }
        }

        private Camera PrimaryCamera()
        {
            return Context.Cameras != null ? Context.Cameras.Primary : null;
        }

        private void Follow(Camera camera)
        {
            if (camera == null || marker == null)
            {
                return;
            }

            Transform eye = camera.transform;
            float distance = Lg01_MarkerStyle.SafeDistance(_tuning.DistanceMeters, camera.nearClipPlane);
            float side = Lg01_MarkerStyle.QuadSize(camera.orthographic, camera.orthographicSize, camera.fieldOfView, distance, _tuning.ScreenFraction);
            Transform quad = marker.transform;
            quad.SetPositionAndRotation(eye.position + eye.forward * distance, eye.rotation);
            Transform parent = quad.parent;
            Vector3 parentScale = parent != null ? parent.lossyScale : Vector3.one;
            quad.localScale = new Vector3(Safe(side, parentScale.x), Safe(side, parentScale.y), 1f);
        }

        private static float Safe(float size, float parentScale)
        {
            return parentScale > 1e-5f || parentScale < -1e-5f ? size / parentScale : size;
        }
    }
}
