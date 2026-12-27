// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// LG-08 · Misión cumplida: vista de <see cref="MissionBannerCue"/>. Delante de la cámara (una superposición que se
    /// coloca justo antes de dibujar cada cámara de <c>Context.Cameras</c>, sin pasada del renderer): una banda que cruza
    /// la pantalla en diagonal (<c>LG-08_BarridoMision</c>, con <c>SGS_BandaBarrido</c>), franjas de cine y viñeta en la
    /// cámara lenta, y una cinta que baja ondeando (<c>LG-08_Cinta</c> sobre <c>M_Cinta_Banner</c>, con
    /// <c>SGS_OndaBandera</c>) con el título y el resumen en TextMeshPro.
    /// <para>
    /// La cámara lenta es LOCAL: el efecto calcula su propio tiempo sobre el reloj del ámbito
    /// (<see cref="Lg08_MisionCumplidaTimeline"/>); no lee ni escribe el tiempo de Unity. Con el juego en pausa el reloj del
    /// ámbito no avanza y el tramo lento espera; al terminar, la dilatación vale 1 exacto. Un cartel de inicio que llega
    /// con otro a la vista espera su turno (<see cref="Lg08_BannerPolicy"/>). <see cref="EffectTuningCue"/> de LG-08
    /// apaga lo que está a la vista o cambia su intensidad (banda, viñeta y profundidad de la cámara lenta).
    /// </para>
    /// </summary>
    public sealed class Lg08_MisionCumplidaView : CueViewBehaviour
    {
        private static readonly int AvanceId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.AvanceProperty);
        private static readonly int DireccionId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.DireccionProperty);
        private static readonly int AnchoId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.AnchoProperty);
        private static readonly int SuavidadId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.SuavidadProperty);
        private static readonly int ColorBandaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.ColorBandaProperty);
        private static readonly int ColorNucleoId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.ColorNucleoProperty);
        private static readonly int LentitudId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.LentitudProperty);
        private static readonly int FranjasId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.FranjasProperty);
        private static readonly int AltoFranjasId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.AltoFranjasProperty);
        private static readonly int FuerzaVinetaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.FuerzaVinetaProperty);
        private static readonly int ColorFranjasId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.ColorFranjasProperty);
        private static readonly int IntensidadId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.IntensidadProperty);
        private static readonly int ColorCintaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.ColorCintaProperty);
        private static readonly int ColorRibeteId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.ColorRibeteProperty);
        private static readonly int DespliegueId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.DespliegueProperty);
        private static readonly int OpacidadId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.OpacidadProperty);
        private static readonly int BrilloId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.BrilloProperty);
        private static readonly int AmplitudOndaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.AmplitudOndaProperty);
        private static readonly int FrecuenciaOndaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.FrecuenciaOndaProperty);
        private static readonly int VelocidadOndaId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.VelocidadOndaProperty);
        private static readonly int OndaVerticalId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.OndaVerticalProperty);
        private static readonly int SombreadoId = Shader.PropertyToID(Lg08_MisionCumplidaViewConfig.SombreadoProperty);

        [SerializeField] private Lg08_MisionCumplidaViewConfig config;

        [Tooltip("Raíz de la superposición (hija de la vista): se coloca delante de cada cámara antes de dibujarla.")]
        [SerializeField] private Transform overlayRoot;

        [Tooltip("Cuadro de pantalla (M_Quad_Camara con LG-08_BarridoMision).")]
        [SerializeField] private Renderer screenRenderer;

        [Tooltip("Raíz de la cinta y sus textos (escala uniforme).")]
        [SerializeField] private Transform bannerRoot;

        [Tooltip("Objeto de la malla de la cinta (escala en Y = grosor).")]
        [SerializeField] private Transform ribbonTransform;

        [Tooltip("Renderer de la cinta (M_Cinta_Banner con LG-08_Cinta).")]
        [SerializeField] private Renderer ribbonRenderer;

        [SerializeField] private TMP_Text titleText;

        [SerializeField] private TMP_Text summaryText;

        [Tooltip("0 = sin límite. Si es mayor, la superposición sólo se dibuja para cámaras a menos de esta distancia de la "
            + "vista (el showcase lo usa para no tapar la vista de todas las estaciones).")]
        [Min(0f)]
        [SerializeField] private float maxCameraDistance;

        private MaterialDriver _screen;
        private MaterialDriver _ribbon;
        private Renderer _titleRenderer;
        private Renderer _summaryRenderer;
        private Lg08_MisionCumplidaTimeline _timeline;
        private Lg08_BannerStyle _style;
        private MissionBannerCue _current;
        private MissionBannerCue _pending;
        private bool _hasPending;
        private bool _playing;
        private float _startTime;
        private bool _tuningEnabled = true;
        private float _intensity = 1f;
        private int _effectNumber = 37;
        private bool _renderHooked;

        /// <summary>true mientras hay un cartel a la vista.</summary>
        public bool IsPlaying => _playing;

        /// <summary>true si hay un cartel de inicio esperando su turno.</summary>
        public bool HasPending => _hasPending;

        /// <summary>Clase del cartel actual (o del último).</summary>
        public BannerKind CurrentKind => _current.Kind;

        /// <summary>Misión del cartel actual (o del último).</summary>
        public int CurrentMission => _current.MissionId;

        /// <summary>Segundos del ámbito desde el cue.</summary>
        public float Elapsed { get; private set; }

        /// <summary>Tiempo propio del efecto (con la cámara lenta).</summary>
        public float LocalElapsed { get; private set; }

        /// <summary>Dilatación del tiempo del efecto ahora (1 = normal). Vuelve a 1 al terminar o al reiniciar.</summary>
        public float Dilation { get; private set; } = 1f;

        /// <summary>Profundidad de la cámara lenta 0..1.</summary>
        public float Slowness { get; private set; }

        /// <summary>Avance de la banda 0..1.</summary>
        public float SweepProgress { get; private set; }

        /// <summary>Franjas de cine 0..1.</summary>
        public float Bars { get; private set; }

        /// <summary>Bajada de la cinta 0..1.</summary>
        public float RibbonDrop { get; private set; }

        /// <summary>Desenrollado de la cinta 0..1.</summary>
        public float RibbonUnroll { get; private set; }

        /// <summary>Subida final de la cinta 0..1.</summary>
        public float RibbonRise { get; private set; }

        /// <summary>Reflejo que cruza la cinta 0..1.</summary>
        public float Glint { get; private set; }

        /// <summary>Alfa de los textos 0..1.</summary>
        public float TextAlpha { get; private set; }

        /// <summary>Intensidad del efecto (EffectTuningCue; 1 si nunca llegó).</summary>
        public float Intensity => _intensity;

        /// <summary>false si EffectTuningCue apagó LG-08.</summary>
        public bool TuningEnabled => _tuningEnabled;

        /// <summary>Línea de tiempo del cartel actual.</summary>
        public Lg08_MisionCumplidaTimeline Timeline => _timeline;

        public Lg08_MisionCumplidaViewConfig Config => config;

        public Transform OverlayRoot => overlayRoot;

        public Transform BannerRoot => bannerRoot;

        public Renderer ScreenRenderer => screenRenderer;

        public Renderer RibbonRenderer => ribbonRenderer;

        public TMP_Text TitleText => titleText;

        public TMP_Text SummaryText => summaryText;

        /// <summary>Distancia máxima a la cámara (0 = sin límite).</summary>
        public float MaxCameraDistance
        {
            get => maxCameraDistance;
            set => maxCameraDistance = value > 0f ? value : 0f;
        }

        /// <summary>Conecta las piezas (lo llama el constructor de assets y las pruebas).</summary>
        public void Configure(Lg08_MisionCumplidaViewConfig viewConfig, Transform overlay, Renderer screen, Transform banner,
            Transform ribbon, Renderer ribbonMesh, TMP_Text title, TMP_Text summary, float maxDistance)
        {
            config = viewConfig;
            overlayRoot = overlay != transform ? overlay : null;
            screenRenderer = screen;
            bannerRoot = banner;
            ribbonTransform = ribbon;
            ribbonRenderer = ribbonMesh;
            titleText = title;
            summaryText = summary;
            MaxCameraDistance = maxDistance;
        }

        protected override void OnBind()
        {
            _screen = screenRenderer != null ? new MaterialDriver(screenRenderer) : null;
            _ribbon = ribbonRenderer != null ? new MaterialDriver(ribbonRenderer) : null;
            _titleRenderer = titleText != null ? titleText.GetComponent<Renderer>() : null;
            _summaryRenderer = summaryText != null ? summaryText.GetComponent<Renderer>() : null;
            _effectNumber = EffectRoster.TryFind(Lg08_MisionCumplidaViewConfig.EffectCode, out EffectRosterEntry entry) ? entry.Number : 37;
            _tuningEnabled = true;
            _intensity = 1f;
            if (config == null)
            {
                Context.Log.Warn("Lg08_MisionCumplidaView: falta la config; la vista no muestra nada.");
            }

            Listen<MissionBannerCue>(OnBanner);
            Listen<EffectTuningCue>(OnTuning);
            RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
            _renderHooked = true;
            StopAll();
        }

        protected override void OnReset()
        {
            StopAll();
        }

        protected override void OnUnbind()
        {
            if (_renderHooked)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                _renderHooked = false;
            }

            StopAll();
            _screen?.Clear();
            _ribbon?.Clear();
            _screen = null;
            _ribbon = null;
        }

        private void OnBanner(in MissionBannerCue cue)
        {
            if (!_tuningEnabled || config == null)
            {
                return;
            }

            if (_playing && Lg08_BannerPolicy.Queues(_current.Kind, cue.Kind))
            {
                _pending = cue;
                _hasPending = true;
                return;
            }

            Begin(in cue);
        }

        private void OnTuning(in EffectTuningCue cue)
        {
            if (cue.EffectNumber != _effectNumber)
            {
                return;
            }

            _tuningEnabled = cue.Enabled;
            _intensity = float.IsNaN(cue.Intensity) ? 1f : Mathf.Clamp(cue.Intensity, 0f, 1.5f);
            if (!_tuningEnabled || _intensity <= 0f)
            {
                StopAll();
            }
        }

        private void Begin(in MissionBannerCue cue)
        {
            _current = cue;
            _style = config.StyleFor(cue.Kind);
            _timeline = config.TimelineFor(cue.Kind, _intensity);
            _startTime = Context.Clock.Time;
            _playing = true;
            if (titleText != null)
            {
                // El tramo Bosque (MissionIds.OperationForest = 1) no es el final del nivel: no dice "misión cumplida".
                titleText.text = cue.Kind == BannerKind.MissionComplete && cue.MissionId == 1 ? "TRAMO SUPERADO" : _style.Title;
            }

            if (summaryText != null)
            {
                summaryText.text = config.SecondLine(cue.Kind, cue.MissionId, cue.Seconds, cue.Kills, cue.Headshots, cue.Score);
            }

            if (overlayRoot != null && !overlayRoot.gameObject.activeSelf)
            {
                overlayRoot.gameObject.SetActive(true);
            }

            ApplyStyle();
            Evaluate();
        }

        private void LateUpdate()
        {
            if (!IsBound || !_playing)
            {
                return;
            }

            Evaluate();
            if (!_playing)
            {
                return;
            }

            // Respaldo sin pipeline programable (pruebas): la cámara principal del ámbito. Con URP, además, cada cámara de
            // la lista la vuelve a colocar justo antes de dibujarse (OnBeginCameraRendering).
            Camera primary = Context.Cameras != null ? Context.Cameras.Primary : null;
            if (primary != null)
            {
                bool show = Allowed(primary);
                SetRenderers(show);
                if (show)
                {
                    Place(primary);
                }
            }
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera cam)
        {
            if (!IsBound || !_playing || cam == null)
            {
                return;
            }

            bool show = Allowed(cam);
            SetRenderers(show);
            if (show)
            {
                Place(cam);
            }
        }

        private void Evaluate()
        {
            float t = Mathf.Max(0f, Context.Clock.Time - _startTime);
            float local = _timeline.LocalTime(t);
            Elapsed = t;
            LocalElapsed = local;
            if (_timeline.IsFinished(t))
            {
                Finish();
                return;
            }

            Dilation = _timeline.Dilation(t);
            Slowness = _timeline.Slowness(t);
            SweepProgress = _timeline.SweepProgress(t);
            Bars = Lg08_MisionCumplidaMath.Bars(Slowness);
            RibbonDrop = _timeline.RibbonDropProgress(local);
            RibbonUnroll = _timeline.RibbonUnrollProgress(local);
            RibbonRise = _timeline.RibbonRiseProgress(local);
            Glint = _timeline.GlintProgress(local);
            TextAlpha = _timeline.TextAlpha(local);
            ApplyDynamic(_timeline.RibbonVisible(local));
        }

        private void ApplyStyle()
        {
            if (_screen != null)
            {
                Vector2 direction = config.BandDirection.sqrMagnitude > 0.000001f ? config.BandDirection : new Vector2(1f, 0.42f);
                _screen.SetVector(DireccionId, new Vector4(direction.x, direction.y, 0f, 0f));
                _screen.SetFloat(AnchoId, _style.BandWidth);
                _screen.SetFloat(SuavidadId, config.BandSoftness);
                _screen.SetColor(ColorBandaId, _style.BandColor);
                _screen.SetColor(ColorNucleoId, _style.CoreColor);
                _screen.SetColor(ColorFranjasId, config.BarsColor);
                _screen.SetFloat(AltoFranjasId, config.BarsHeight);
            }

            if (_ribbon != null)
            {
                _ribbon.SetColor(ColorCintaId, _style.RibbonColor);
                _ribbon.SetColor(ColorRibeteId, _style.TrimColor);
                _ribbon.SetFloat(FrecuenciaOndaId, config.WaveFrequency);
                _ribbon.SetFloat(VelocidadOndaId, config.WaveSpeed);
                _ribbon.SetFloat(OndaVerticalId, config.WaveVertical);
                _ribbon.SetFloat(SombreadoId, config.FoldShading);
            }
        }

        private void ApplyDynamic(bool ribbonVisible)
        {
            if (_screen != null)
            {
                _screen.SetFloat(AvanceId, SweepProgress);
                _screen.SetFloat(LentitudId, Slowness);
                _screen.SetFloat(FranjasId, Bars);
                _screen.SetFloat(FuerzaVinetaId, config.VignetteStrength * Mathf.Min(_intensity, 1f));
                _screen.SetFloat(IntensidadId, _intensity);
                _screen.Apply();
            }

            if (_ribbon != null)
            {
                _ribbon.SetFloat(DespliegueId, ribbonVisible ? RibbonUnroll : 0f);
                _ribbon.SetFloat(OpacidadId, ribbonVisible ? 1f - Lg08_MisionCumplidaTimeline.EaseIn(RibbonRise) : 0f);
                _ribbon.SetFloat(BrilloId, Glint);
                _ribbon.SetFloat(AmplitudOndaId, Lg08_MisionCumplidaMath.WaveAmplitude(config.WaveAmplitudeDrop, config.WaveAmplitudeRest, RibbonDrop));
                _ribbon.Apply();
            }

            SetTextColor(titleText, _style.TextColor, TextAlpha);
            SetTextColor(summaryText, _style.TextColor, TextAlpha);
        }

        private void Place(Camera cam)
        {
            if (overlayRoot == null || config == null)
            {
                return;
            }

            Transform eye = cam.transform;
            float distance = Lg08_MisionCumplidaMath.SafeDistance(config.OverlayDistance, cam.nearClipPlane, cam.farClipPlane);
            float height = Lg08_MisionCumplidaMath.FrustumHeight(distance, cam.fieldOfView, cam.orthographic, cam.orthographicSize);
            float width = height * Mathf.Max(0.1f, cam.aspect);
            overlayRoot.SetPositionAndRotation(eye.position + eye.forward * distance, eye.rotation);
            SetUnitWorldScale(overlayRoot);

            if (screenRenderer != null)
            {
                Transform screen = screenRenderer.transform;
                screen.localPosition = Vector3.zero;
                screen.localRotation = Quaternion.identity;
                screen.localScale = new Vector3(width * config.OverlayMargin, height * config.OverlayMargin, 1f);
            }

            if (bannerRoot != null)
            {
                float scale = Lg08_MisionCumplidaMath.RibbonScale(width, config.RibbonWidthFraction);
                float ribbonHeight = Lg08_MisionCumplidaMath.RibbonMeshHeight * config.RibbonThickness * scale;
                float y = Lg08_MisionCumplidaMath.RibbonHeight(height, config.RibbonRestHeight, ribbonHeight, RibbonDrop, RibbonRise,
                    config.RibbonOvershoot);
                bannerRoot.localRotation = Quaternion.identity;
                bannerRoot.localPosition = new Vector3(-0.5f * Lg08_MisionCumplidaMath.RibbonMeshWidth * scale, y, -0.05f * distance);
                bannerRoot.localScale = new Vector3(scale, scale, scale);
                if (ribbonTransform != null)
                {
                    ribbonTransform.localScale = new Vector3(1f, config.RibbonThickness, 1f);
                }
            }
        }

        private bool Allowed(Camera cam)
        {
            if (!IsListed(cam))
            {
                return false;
            }

            return !(maxCameraDistance > 0f)
                || (cam.transform.position - transform.position).sqrMagnitude <= maxCameraDistance * maxCameraDistance;
        }

        private bool IsListed(Camera cam)
        {
            IViewCameras cameras = Context.Cameras;
            if (cameras == null || cam == null)
            {
                return false;
            }

            for (int i = 0; i < cameras.Count; i++)
            {
                if (cameras.Get(i) == cam)
                {
                    return true;
                }
            }

            return false;
        }

        private void SetRenderers(bool on)
        {
            if (screenRenderer != null)
            {
                screenRenderer.enabled = on;
            }

            if (ribbonRenderer != null)
            {
                ribbonRenderer.enabled = on;
            }

            if (_titleRenderer != null)
            {
                _titleRenderer.enabled = on;
            }

            if (_summaryRenderer != null)
            {
                _summaryRenderer.enabled = on;
            }
        }

        private void Finish()
        {
            _playing = false;
            if (_hasPending)
            {
                MissionBannerCue next = _pending;
                _hasPending = false;
                Begin(in next);
                return;
            }

            HideAll();
        }

        private void StopAll()
        {
            _playing = false;
            _hasPending = false;
            HideAll();
        }

        private void HideAll()
        {
            Dilation = 1f;
            Slowness = 0f;
            SweepProgress = 0f;
            Bars = 0f;
            RibbonDrop = 0f;
            RibbonUnroll = 0f;
            RibbonRise = 0f;
            Glint = 0f;
            TextAlpha = 0f;
            if (_screen != null)
            {
                _screen.SetFloat(AvanceId, 0f);
                _screen.SetFloat(LentitudId, 0f);
                _screen.SetFloat(FranjasId, 0f);
                _screen.Apply();
            }

            if (_ribbon != null)
            {
                _ribbon.SetFloat(OpacidadId, 0f);
                _ribbon.SetFloat(DespliegueId, 0f);
                _ribbon.Apply();
            }

            if (overlayRoot != null && overlayRoot != transform && overlayRoot.gameObject.activeSelf)
            {
                overlayRoot.gameObject.SetActive(false);
            }
        }

        private static void SetTextColor(TMP_Text text, Color color, float alpha)
        {
            if (text != null)
            {
                text.color = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01(alpha));
            }
        }

        private static void SetUnitWorldScale(Transform target)
        {
            Transform parent = target.parent;
            Vector3 lossy = parent != null ? parent.lossyScale : Vector3.one;
            target.localScale = new Vector3(Inverse(lossy.x), Inverse(lossy.y), Inverse(lossy.z));
        }

        private static float Inverse(float value)
        {
            return Mathf.Abs(value) > 0.0001f ? 1f / value : 1f;
        }
    }
}
