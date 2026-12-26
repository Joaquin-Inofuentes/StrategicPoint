// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// LG-10 · Victoria: vista de <see cref="VictoryFinaleCue"/>.
    /// <list type="bullet">
    /// <item>En el mundo, en el punto del cue (girado hacia la cámara principal al empezar): un mástil que sale del piso
    /// (<c>M_Mastil</c>) y un estandarte que sube y flamea (<c>LG-10_Estandarte</c> sobre <c>M_Estandarte</c>; la onda crece
    /// con <c>_Izado</c> y con el viento de Fase 1).</item>
    /// <item>Bengalas (<c>LG-10_BengalasVictoria.vfx</c>, una instancia por bengala, hijas del monumento): la vista mueve la
    /// cabeza por un tiro vertical (<see cref="Lg10_FlarePlan"/>) con la estela prendida y, al llegar arriba, manda el evento
    /// <c>Estallar</c> en ese punto (chispas que caen, brillos y humo). El VFX avanza con el reloj del ámbito.</item>
    /// <item>Delante de cada cámara de <c>Context.Cameras</c> (como LG-08): el color cálido con barrido de entrada
    /// (<c>LG-10_ColorVictoria</c>) cuando ya estallaron las primeras, y el texto con el puntaje del cue.</item>
    /// </list>
    /// Con la pausa del juego todo espera (reloj del ámbito quieto). <see cref="EffectTuningCue"/> de LG-10 apaga o cambia la
    /// intensidad (cantidades, brillo del color, del emblema y de las bengalas). Nada se instancia: al cambiar de escena se
    /// va con ella.
    /// </summary>
    public sealed class Lg10_VictoriaView : CueViewBehaviour
    {
        private static readonly int ColorTelaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.ColorTelaProperty);
        private static readonly int ColorBordeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.ColorBordeProperty);
        private static readonly int ColorEmblemaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.ColorEmblemaProperty);
        private static readonly int AmplitudBajaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AmplitudBajaProperty);
        private static readonly int AmplitudAltaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AmplitudAltaProperty);
        private static readonly int FrecuenciaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.FrecuenciaProperty);
        private static readonly int VelocidadOndaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.VelocidadOndaProperty);
        private static readonly int InfluenciaVientoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.InfluenciaVientoProperty);
        private static readonly int IzadoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.IzadoProperty);
        private static readonly int BrilloEmblemaId = Shader.PropertyToID(Lg10_VictoriaViewConfig.BrilloEmblemaProperty);

        private static readonly int ColorCalidoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.ColorCalidoProperty);
        private static readonly int ColorResplandorId = Shader.PropertyToID(Lg10_VictoriaViewConfig.ColorResplandorProperty);
        private static readonly int AlfaBaseId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AlfaBaseProperty);
        private static readonly int AlfaBordeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AlfaBordeProperty);
        private static readonly int DireccionId = Shader.PropertyToID(Lg10_VictoriaViewConfig.DireccionProperty);
        private static readonly int AnchoBarridoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AnchoBarridoProperty);
        private static readonly int AlfaBarridoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.AlfaBarridoProperty);
        private static readonly int CambioId = Shader.PropertyToID(Lg10_VictoriaViewConfig.CambioProperty);
        private static readonly int BarridoId = Shader.PropertyToID(Lg10_VictoriaViewConfig.BarridoProperty);
        private static readonly int IntensidadId = Shader.PropertyToID(Lg10_VictoriaViewConfig.IntensidadProperty);

        private static readonly int HeadPositionId = Shader.PropertyToID(Lg10_VictoriaViewConfig.HeadPositionProperty);
        private static readonly int TrailRateId = Shader.PropertyToID(Lg10_VictoriaViewConfig.TrailRateProperty);
        private static readonly int FlareColorId = Shader.PropertyToID(Lg10_VictoriaViewConfig.FlareColorProperty);
        private static readonly int BurstPointId = Shader.PropertyToID(Lg10_VictoriaViewConfig.BurstPointProperty);
        private static readonly int SparkCountId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SparkCountProperty);
        private static readonly int SparkSpeedMinId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SparkSpeedMinProperty);
        private static readonly int SparkSpeedMaxId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SparkSpeedMaxProperty);
        private static readonly int GlitterCountId = Shader.PropertyToID(Lg10_VictoriaViewConfig.GlitterCountProperty);
        private static readonly int GlitterColorId = Shader.PropertyToID(Lg10_VictoriaViewConfig.GlitterColorProperty);
        private static readonly int SmokeCountId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SmokeCountProperty);
        private static readonly int SmokeColorId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SmokeColorProperty);
        private static readonly int GravityId = Shader.PropertyToID(Lg10_VictoriaViewConfig.GravityProperty);
        private static readonly int TrailAgeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.TrailAgeProperty);
        private static readonly int BurstAgeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.BurstAgeProperty);
        private static readonly int GlitterAgeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.GlitterAgeProperty);
        private static readonly int SmokeAgeId = Shader.PropertyToID(Lg10_VictoriaViewConfig.SmokeAgeProperty);
        private static readonly int BurstEventId = Shader.PropertyToID(Lg10_VictoriaViewConfig.BurstEvent);

        /// <summary>Edad que ve la estela mientras la bengala sube (chispas nuevas, brillantes).</summary>
        public const float TrailFreshAge = 0.1f;

        /// <summary>Segundos en que se apaga lo que queda de la estela después del estallido.</summary>
        public const float TrailFadeSeconds = 0.4f;

        [SerializeField] private Lg10_VictoriaViewConfig config;

        [Tooltip("Raíz del monumento (hija de la vista): se mueve al punto del cue y se gira hacia la cámara al empezar.")]
        [SerializeField] private Transform monumentRoot;

        [Tooltip("Malla del mástil (M_Mastil, pivote en la base): crece en Y.")]
        [SerializeField] private Transform mastTransform;

        [Tooltip("Malla del estandarte (M_Estandarte, pivote abajo en el borde fijo).")]
        [SerializeField] private Transform standardTransform;

        [SerializeField] private Renderer standardRenderer;

        [Tooltip("Una instancia de LG-10_BengalasVictoria.vfx por bengala (hijas del monumento, en su origen).")]
        [SerializeField] private VisualEffect[] flares = new VisualEffect[0];

        [Tooltip("Raíz de la superposición (hija de la vista): se coloca delante de cada cámara antes de dibujarla.")]
        [SerializeField] private Transform overlayRoot;

        [Tooltip("Cuadro de pantalla (M_Quad_Camara con LG-10_ColorVictoria).")]
        [SerializeField] private Renderer colorRenderer;

        [Tooltip("Raíz de los textos (escala = alto de pantalla).")]
        [SerializeField] private Transform textRoot;

        [SerializeField] private TMP_Text titleText;

        [SerializeField] private TMP_Text scoreText;

        [Tooltip("0 = sin límite. Si es mayor, la superposición sólo se dibuja para cámaras a menos de esta distancia de la "
            + "vista (el showcase lo usa para no teñir la vista de todas las estaciones).")]
        [Min(0f)]
        [SerializeField] private float maxCameraDistance;

        private MaterialDriver _standard;
        private MaterialDriver _color;
        private Renderer _titleRenderer;
        private Renderer _scoreRenderer;
        private Lg10_VictoriaTimeline _timeline;
        private Lg10_FlarePlan[] _plans = new Lg10_FlarePlan[0];
        private bool[] _burstSent = new bool[0];
        private VictoryFinaleCue _cue;
        private bool _playing;
        private float _startTime;
        private float _lastClock;
        private bool _tuningEnabled = true;
        private float _intensity = 1f;
        private int _effectNumber = 39;
        private bool _renderHooked;

        /// <summary>true mientras el final está en curso.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Último cue recibido.</summary>
        public VictoryFinaleCue CurrentCue => _cue;

        /// <summary>Segundos del ámbito desde el cue.</summary>
        public float Elapsed { get; private set; }

        /// <summary>Altura del mástil 0..1.</summary>
        public float MastGrowth { get; private set; }

        /// <summary>Izado del estandarte 0..1.</summary>
        public float Hoist { get; private set; }

        /// <summary>Cambio de color de pantalla 0..1.</summary>
        public float ColorAmount { get; private set; }

        /// <summary>Barrido de entrada del color 0..1.</summary>
        public float ColorSweep { get; private set; }

        /// <summary>Alfa del texto 0..1.</summary>
        public float TextAlpha { get; private set; }

        /// <summary>Bengalas en vuelo ahora.</summary>
        public int FlaresInFlight { get; private set; }

        /// <summary>Estallidos ya disparados en este final.</summary>
        public int BurstsSent { get; private set; }

        /// <summary>Bengalas del plan actual.</summary>
        public int PlannedFlares => _plans.Length;

        /// <summary>Intensidad del efecto (EffectTuningCue; 1 si nunca llegó).</summary>
        public float Intensity => _intensity;

        /// <summary>false si EffectTuningCue apagó LG-10.</summary>
        public bool TuningEnabled => _tuningEnabled;

        public Lg10_VictoriaViewConfig Config => config;

        public Transform MonumentRoot => monumentRoot;

        public Transform MastTransform => mastTransform;

        public Transform StandardTransform => standardTransform;

        public Renderer StandardRenderer => standardRenderer;

        public Transform OverlayRoot => overlayRoot;

        public Renderer ColorRenderer => colorRenderer;

        public TMP_Text TitleText => titleText;

        public TMP_Text ScoreText => scoreText;

        /// <summary>Instancias de VFX de las bengalas (las que se usan son las primeras <see cref="PlannedFlares"/>).</summary>
        public VisualEffect[] Flares => flares;

        /// <summary>Distancia máxima a la cámara (0 = sin límite).</summary>
        public float MaxCameraDistance
        {
            get => maxCameraDistance;
            set => maxCameraDistance = value > 0f ? value : 0f;
        }

        /// <summary>Plan de la bengala <paramref name="index"/> del final actual.</summary>
        public Lg10_FlarePlan PlanOf(int index)
        {
            return _plans[index];
        }

        /// <summary>Posición en el mundo de la cabeza de la bengala <paramref name="index"/> ahora.</summary>
        public Vector3 HeadWorldPosition(int index)
        {
            Vector3 local = _plans[index].HeadAt(Elapsed);
            return monumentRoot != null ? monumentRoot.TransformPoint(local) : local;
        }

        /// <summary>Conecta las piezas (lo llama el constructor de assets y las pruebas).</summary>
        public void Configure(Lg10_VictoriaViewConfig viewConfig, Transform monument, Transform mast, Transform standard,
            Renderer standardMesh, VisualEffect[] flareEffects, Transform overlay, Renderer color, Transform texts, TMP_Text title,
            TMP_Text score, float maxDistance)
        {
            config = viewConfig;
            monumentRoot = monument != transform ? monument : null;
            mastTransform = mast;
            standardTransform = standard;
            standardRenderer = standardMesh;
            flares = flareEffects ?? new VisualEffect[0];
            overlayRoot = overlay != transform ? overlay : null;
            colorRenderer = color;
            textRoot = texts;
            titleText = title;
            scoreText = score;
            MaxCameraDistance = maxDistance;
        }

        protected override void OnBind()
        {
            _standard = standardRenderer != null ? new MaterialDriver(standardRenderer) : null;
            _color = colorRenderer != null ? new MaterialDriver(colorRenderer) : null;
            _titleRenderer = titleText != null ? titleText.GetComponent<Renderer>() : null;
            _scoreRenderer = scoreText != null ? scoreText.GetComponent<Renderer>() : null;
            _effectNumber = EffectRoster.TryFind(Lg10_VictoriaViewConfig.EffectCode, out EffectRosterEntry entry) ? entry.Number : 39;
            _tuningEnabled = true;
            _intensity = 1f;
            if (config == null)
            {
                Context.Log.Warn("Lg10_VictoriaView: falta la config; la vista no muestra nada.");
            }

            Listen<VictoryFinaleCue>(OnFinale);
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
            _standard?.Clear();
            _color?.Clear();
            _standard = null;
            _color = null;
        }

        private void OnFinale(in VictoryFinaleCue cue)
        {
            if (!_tuningEnabled || config == null)
            {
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

        private void Begin(in VictoryFinaleCue cue)
        {
            StopAll();
            _cue = cue;
            _timeline = config.Timeline();
            _plans = config.Plans();
            if (_burstSent.Length != _plans.Length)
            {
                _burstSent = new bool[_plans.Length];
            }

            _startTime = Context.Clock.Time;
            _lastClock = _startTime;
            _playing = true;

            PlaceMonument(cue.Position);
            if (monumentRoot != null && !monumentRoot.gameObject.activeSelf)
            {
                monumentRoot.gameObject.SetActive(true);
            }

            if (overlayRoot != null && !overlayRoot.gameObject.activeSelf)
            {
                overlayRoot.gameObject.SetActive(true);
            }

            if (titleText != null)
            {
                titleText.text = config.Title;
            }

            if (scoreText != null)
            {
                scoreText.text = Lg10_VictoriaMath.ScoreText(cue.Score, config.ScoreFormat);
            }

            ApplyStyle();
            StartFlares();
            Evaluate();
        }

        private void PlaceMonument(Vector3 position)
        {
            if (monumentRoot == null)
            {
                return;
            }

            Camera primary = Context.Cameras != null ? Context.Cameras.Primary : null;
            Quaternion facing = primary != null ? Lg10_VictoriaMath.FacingCamera(position, primary.transform.position) : Quaternion.identity;
            monumentRoot.SetPositionAndRotation(position + facing * config.MonumentOffset, facing);
            SetUnitWorldScale(monumentRoot);
        }

        private void StartFlares()
        {
            float k = Mathf.Min(_intensity, 1f);
            for (int i = 0; i < flares.Length; i++)
            {
                VisualEffect flare = flares[i];
                if (flare == null)
                {
                    continue;
                }

                bool used = i < _plans.Length;
                if (flare.gameObject.activeSelf != used)
                {
                    flare.gameObject.SetActive(used);
                }

                if (!used || !Drivable(flare))
                {
                    continue;
                }

                flare.pause = false;
                flare.Reinit();
                Color tint = config.FlareColor(i);
                flare.SetVector4(FlareColorId, new Vector4(tint.r * k, tint.g * k, tint.b * k, 1f));
                Color glitter = config.GlitterColor;
                flare.SetVector4(GlitterColorId, new Vector4(glitter.r * k, glitter.g * k, glitter.b * k, 1f));
                flare.SetVector4(SmokeColorId, config.SmokeColor);
                flare.SetVector3(GravityId, new Vector3(0f, -config.Gravity, 0f));
                flare.SetFloat(SparkSpeedMinId, Mathf.Min(config.SparkSpeedMin, config.SparkSpeedMax));
                flare.SetFloat(SparkSpeedMaxId, Mathf.Max(config.SparkSpeedMin, config.SparkSpeedMax));
                flare.SetVector3(HeadPositionId, _plans[i].Launch);
                flare.SetVector3(BurstPointId, _plans[i].Apex);
                flare.SetFloat(TrailRateId, 0f);
                flare.SetFloat(TrailAgeId, TrailFreshAge);
                flare.SetFloat(BurstAgeId, 0f);
                flare.SetFloat(GlitterAgeId, 0f);
                flare.SetFloat(SmokeAgeId, 0f);
            }
        }

        private void LateUpdate()
        {
            if (!IsBound || !_playing)
            {
                return;
            }

            float now = Context.Clock.Time;
            float delta = now - _lastClock;
            _lastClock = now;
            Evaluate();
            if (!_playing)
            {
                return;
            }

            for (int i = 0; i < flares.Length && i < _plans.Length; i++)
            {
                if (flares[i] != null && Drivable(flares[i]))
                {
                    VfxClockStep.Advance(flares[i], delta);
                }
            }

            // Respaldo sin pipeline programable (pruebas): la cámara principal del ámbito. Con URP, además, cada cámara de
            // la lista la vuelve a colocar justo antes de dibujarse (OnBeginCameraRendering).
            Camera primary = Context.Cameras != null ? Context.Cameras.Primary : null;
            if (primary != null)
            {
                bool show = Allowed(primary);
                SetOverlayRenderers(show);
                if (show)
                {
                    PlaceOverlay(primary);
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
            SetOverlayRenderers(show);
            if (show)
            {
                PlaceOverlay(cam);
            }
        }

        private void Evaluate()
        {
            float t = Mathf.Max(0f, Context.Clock.Time - _startTime);
            Elapsed = t;
            if (_timeline.IsFinished(t))
            {
                StopAll();
                return;
            }

            MastGrowth = _timeline.MastGrowth(t);
            Hoist = _timeline.Hoist(t);
            ColorAmount = _timeline.ColorAmount(t);
            ColorSweep = _timeline.ColorSweep(t);
            TextAlpha = config.ShowText ? _timeline.TextAlpha(t) : 0f;
            ApplyMonument();
            ApplyFlares(t);
            ApplyOverlay();
        }

        private void ApplyStyle()
        {
            if (_standard != null)
            {
                _standard.SetColor(ColorTelaId, config.ClothColor);
                _standard.SetColor(ColorBordeId, config.BorderColor);
                _standard.SetColor(ColorEmblemaId, config.EmblemColor);
                _standard.SetFloat(AmplitudBajaId, config.WaveAmplitudeLow);
                _standard.SetFloat(AmplitudAltaId, config.WaveAmplitudeHigh);
                _standard.SetFloat(FrecuenciaId, config.WaveFrequency);
                _standard.SetFloat(VelocidadOndaId, config.WaveSpeed);
                _standard.SetFloat(InfluenciaVientoId, config.WindInfluence);
            }

            if (_color != null)
            {
                Vector2 direction = config.SweepDirection.sqrMagnitude > 0.000001f ? config.SweepDirection : new Vector2(0.35f, 1f);
                _color.SetColor(ColorCalidoId, config.WarmColor);
                _color.SetColor(ColorResplandorId, config.GlowColor);
                _color.SetFloat(AlfaBaseId, config.BaseAlpha);
                _color.SetFloat(AlfaBordeId, config.EdgeAlpha);
                _color.SetFloat(AlfaBarridoId, config.SweepAlpha);
                _color.SetVector(DireccionId, new Vector4(direction.x, direction.y, 0f, 0f));
                _color.SetFloat(AnchoBarridoId, config.SweepWidth);
            }
        }

        private void ApplyMonument()
        {
            float growth = Mathf.Clamp01(MastGrowth);
            if (mastTransform != null)
            {
                mastTransform.localPosition = Vector3.zero;
                mastTransform.localRotation = Quaternion.identity;
                mastTransform.localScale = new Vector3(1f, Mathf.Max(0.0001f, growth), 1f);
            }

            if (standardTransform != null)
            {
                float y = Lg10_VictoriaMath.StandardHeightAt(Hoist, config.HoistBottom, config.HoistTop) * growth;
                float unfold = Mathf.Max(0.0001f, growth * growth * (3f - 2f * growth));
                standardTransform.localPosition = new Vector3(config.MastClearance, y, 0f);
                standardTransform.localRotation = Quaternion.identity;
                standardTransform.localScale = new Vector3(unfold, unfold, 1f);
            }

            if (_standard != null)
            {
                _standard.SetFloat(IzadoId, Hoist);
                _standard.SetFloat(BrilloEmblemaId, config.EmblemGlow * Hoist * Mathf.Min(_intensity, 1f));
                _standard.Apply();
            }
        }

        private void ApplyFlares(float t)
        {
            int flying = 0;
            for (int i = 0; i < _plans.Length; i++)
            {
                Lg10_FlarePlan plan = _plans[i];
                bool inFlight = plan.IsFlying(t);
                if (inFlight)
                {
                    flying++;
                }

                bool burstNow = !_burstSent[i] && t >= plan.BurstTime;
                if (burstNow)
                {
                    _burstSent[i] = true;
                    BurstsSent++;
                }

                VisualEffect flare = i < flares.Length ? flares[i] : null;
                if (flare == null || !Drivable(flare))
                {
                    continue;
                }

                flare.SetVector3(HeadPositionId, plan.HeadAt(t));
                flare.SetFloat(TrailRateId, inFlight ? config.TrailRate * _intensity : 0f);
                float sinceBurst = t - plan.BurstTime;
                flare.SetFloat(TrailAgeId, sinceBurst > 0f ? Mathf.Lerp(TrailFreshAge, 1f, Mathf.Clamp01(sinceBurst / TrailFadeSeconds)) : TrailFreshAge);
                flare.SetFloat(BurstAgeId, sinceBurst > 0f ? Mathf.Clamp01(sinceBurst / config.BurstLifetime) : 0f);
                flare.SetFloat(GlitterAgeId, sinceBurst > 0f ? Mathf.Clamp01(sinceBurst / config.GlitterLifetime) : 0f);
                flare.SetFloat(SmokeAgeId, sinceBurst > 0f ? Mathf.Clamp01(sinceBurst / config.SmokeLifetime) : 0f);
                if (burstNow)
                {
                    flare.SetVector3(BurstPointId, plan.Apex);
                    flare.SetFloat(SparkCountId, Lg10_VictoriaMath.ScaledCount(config.SparkCount, _intensity));
                    flare.SetFloat(GlitterCountId, Lg10_VictoriaMath.ScaledCount(config.GlitterCount, _intensity));
                    flare.SetFloat(SmokeCountId, Lg10_VictoriaMath.ScaledCount(config.SmokeCount, _intensity));
                    flare.SendEvent(BurstEventId);
                }
            }

            FlaresInFlight = flying;
        }

        private void ApplyOverlay()
        {
            if (_color != null)
            {
                _color.SetFloat(CambioId, ColorAmount);
                _color.SetFloat(BarridoId, ColorSweep);
                _color.SetFloat(IntensidadId, Mathf.Min(_intensity, 1f));
                _color.Apply();
            }

            SetTextColor(titleText, config.TextColor, TextAlpha);
            SetTextColor(scoreText, config.TextColor, TextAlpha);
        }

        private void PlaceOverlay(Camera cam)
        {
            if (overlayRoot == null || config == null)
            {
                return;
            }

            Transform eye = cam.transform;
            float distance = Lg10_VictoriaMath.SafeDistance(config.OverlayDistance, cam.nearClipPlane, cam.farClipPlane);
            float height = Lg10_VictoriaMath.FrustumHeight(distance, cam.fieldOfView, cam.orthographic, cam.orthographicSize);
            float width = height * Mathf.Max(0.1f, cam.aspect);
            overlayRoot.SetPositionAndRotation(eye.position + eye.forward * distance, eye.rotation);
            SetUnitWorldScale(overlayRoot);

            if (colorRenderer != null)
            {
                Transform quad = colorRenderer.transform;
                quad.localPosition = Vector3.zero;
                quad.localRotation = Quaternion.identity;
                quad.localScale = new Vector3(width * config.OverlayMargin, height * config.OverlayMargin, 1f);
            }

            if (textRoot != null)
            {
                textRoot.localRotation = Quaternion.identity;
                textRoot.localPosition = new Vector3(0f, config.TextHeight * height, -0.04f * distance);
                textRoot.localScale = new Vector3(height, height, height);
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

        private void SetOverlayRenderers(bool allowed)
        {
            if (colorRenderer != null)
            {
                colorRenderer.enabled = allowed && ColorAmount > 0.0001f;
            }

            bool text = allowed && TextAlpha > 0.0001f;
            if (_titleRenderer != null)
            {
                _titleRenderer.enabled = text;
            }

            if (_scoreRenderer != null)
            {
                _scoreRenderer.enabled = text;
            }
        }

        private void StopAll()
        {
            _playing = false;
            MastGrowth = 0f;
            Hoist = 0f;
            ColorAmount = 0f;
            ColorSweep = 0f;
            TextAlpha = 0f;
            FlaresInFlight = 0;
            BurstsSent = 0;
            for (int i = 0; i < _burstSent.Length; i++)
            {
                _burstSent[i] = false;
            }

            for (int i = 0; i < flares.Length; i++)
            {
                VisualEffect flare = flares[i];
                if (flare != null && Drivable(flare))
                {
                    flare.SetFloat(TrailRateId, 0f);
                    flare.pause = false;
                    flare.Reinit();
                }
            }

            if (_color != null)
            {
                _color.SetFloat(CambioId, 0f);
                _color.SetFloat(BarridoId, 0f);
                _color.Apply();
            }

            if (_standard != null)
            {
                _standard.SetFloat(IzadoId, 0f);
                _standard.SetFloat(BrilloEmblemaId, 0f);
                _standard.Apply();
            }

            if (monumentRoot != null && monumentRoot != transform && monumentRoot.gameObject.activeSelf)
            {
                monumentRoot.gameObject.SetActive(false);
            }

            if (overlayRoot != null && overlayRoot != transform && overlayRoot.gameObject.activeSelf)
            {
                overlayRoot.gameObject.SetActive(false);
            }
        }

        private static bool Drivable(VisualEffect flare)
        {
            return flare.visualEffectAsset != null && flare.isActiveAndEnabled;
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
