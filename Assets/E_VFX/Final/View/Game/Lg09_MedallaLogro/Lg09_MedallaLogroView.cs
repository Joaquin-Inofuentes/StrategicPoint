// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// LG-09 (n° 38): con cada <see cref="MedalToastCue"/> muestra la medalla (renderer con <c>M_Medalla</c> y el material
    /// <c>VFXF_LG-09_Medalla</c>) y el nombre del logro. Escribe por <see cref="MaterialDriver"/> <c>_Nivel</c>,
    /// <c>_Emblema</c>, <c>_Giro</c>, <c>_Aparicion</c> y <c>_Barrido</c> según <see cref="Lg09_MedallaLogroMath"/>, con el
    /// reloj del ámbito. En el juego cuelga de la cámara principal del ámbito (arriba a la derecha); en la tarima del
    /// showcase queda donde está (<c>FollowCamera</c> en false). Una medalla nueva reemplaza a la que esté (el controller
    /// ya las espacia). El texto pasa por <see cref="ITextProvider"/> si alguien lo asigna (<see cref="SetTextProvider"/>).
    /// </summary>
    public sealed class Lg09_MedallaLogroView : CueViewBehaviour
    {
        private static readonly int NivelId = Shader.PropertyToID("_Nivel");
        private static readonly int EmblemaId = Shader.PropertyToID("_Emblema");
        private static readonly int GiroId = Shader.PropertyToID("_Giro");
        private static readonly int AparicionId = Shader.PropertyToID("_Aparicion");
        private static readonly int BarridoId = Shader.PropertyToID("_Barrido");
        private static readonly int ColorBronceId = Shader.PropertyToID("_ColorBronce");
        private static readonly int ColorPlataId = Shader.PropertyToID("_ColorPlata");
        private static readonly int ColorOroId = Shader.PropertyToID("_ColorOro");

        /// <summary>true con la pantalla de resultado puesta: la medalla va a la esquina (por fracción de pantalla, no por FOV) para no tapar la tabla.</summary>
        public static bool Arrinconada;

        public static readonly Vector2 EsquinaEnPantalla = new Vector2(0.93f, 0.91f);
        private const float AltoEnEsquina = 0.07f;

        [SerializeField] private Lg09_MedallaLogroViewConfig config;

        [Tooltip("Objeto que se mueve con la cámara (padre de la medalla y del nombre).")]
        [SerializeField] private Transform medalRoot;

        [Tooltip("Renderer de la medalla (M_Medalla + material VFXF_LG-09_Medalla).")]
        [SerializeField] private Renderer medalRenderer;

        [Tooltip("Nombre del logro (TextMeshPro en el mundo). Opcional.")]
        [SerializeField] private TMP_Text label;

        private MaterialDriver _driver;
        private ITextProvider _text;
        private float _startedAt;
        private bool _showing;
        private Vector3 _restPosition;
        private Quaternion _restRotation;
        private Vector3 _restScale;
        private bool _hasRest;

        /// <summary>Configuración asignada.</summary>
        public Lg09_MedallaLogroViewConfig Config => config;

        /// <summary>true mientras hay una medalla en pantalla.</summary>
        public bool IsShowing => _showing;

        /// <summary>Logro de la medalla actual (o de la última).</summary>
        public AchievementId CurrentId { get; private set; }

        /// <summary>Nivel de la medalla actual (o de la última).</summary>
        public MedalTier CurrentTier { get; private set; }

        /// <summary>Texto que se muestra (o se mostró por última vez).</summary>
        public string CurrentLabel { get; private set; } = string.Empty;

        /// <summary>Últimos valores escritos (pruebas).</summary>
        public float Appear { get; private set; }

        public float Spin { get; private set; }

        public float Sweep { get; private set; }

        public float Emblem { get; private set; }

        public float Level { get; private set; }

        /// <summary>Medallas mostradas desde el enlace.</summary>
        public int ShownCount { get; private set; }

        /// <summary>Para builders y pruebas.</summary>
        public void Configure(Lg09_MedallaLogroViewConfig viewConfig, Transform root, Renderer renderer, TMP_Text text)
        {
            config = viewConfig;
            medalRoot = root;
            medalRenderer = renderer;
            label = text;
        }

        /// <summary>Proveedor de textos (WP-26, <c>SpTextProvider</c>); null = español.</summary>
        public void SetTextProvider(ITextProvider provider)
        {
            _text = provider;
        }

        protected override void OnBind()
        {
            if (medalRoot == null)
            {
                medalRoot = transform;
            }

            if (medalRenderer == null)
            {
                medalRenderer = GetComponentInChildren<Renderer>(true);
            }

            if (!_hasRest)
            {
                _restPosition = medalRoot.localPosition;
                _restRotation = medalRoot.localRotation;
                _restScale = medalRoot.localScale;
                _hasRest = true;
            }

            _driver = medalRenderer != null ? new MaterialDriver(medalRenderer) : null;
            if (_driver == null)
            {
                Context.Log.Warn(name + ": Lg09_MedallaLogroView sin renderer; la medalla no se dibuja.");
            }

            if (config == null)
            {
                Context.Log.Warn(name + ": Lg09_MedallaLogroView sin config; usa los valores por defecto.");
            }

            Hide();
            Listen<MedalToastCue>(OnMedal);
            // La medalla se vuelve a colocar justo antes de dibujar: la cámara puede moverse después de LateUpdate.
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
        }

        protected override void OnReset()
        {
            Hide();
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (this != null && IsBound && _showing && Context.Cameras != null && camera == Context.Cameras.Primary)
            {
                Place();
            }
        }

        protected override void OnUnbind()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            Hide();
            _driver?.Clear();
            _driver = null;
        }

        private void OnMedal(in MedalToastCue cue)
        {
            CurrentId = cue.Id;
            CurrentTier = cue.Tier;
            CurrentLabel = Lg09_MedallaLogroCatalog.DisplayName(cue.Id, _text);
            Level = Lg09_MedallaLogroCatalog.LevelValue(cue.Tier);
            Emblem = (float)(int)Lg09_MedallaLogroCatalog.EmblemOf(cue.Id);
            _startedAt = Context.Clock.Time;
            _showing = true;
            ShownCount++;
            if (medalRenderer != null)
            {
                medalRenderer.enabled = true;
            }

            if (label != null)
            {
                label.text = CurrentLabel;
                label.gameObject.SetActive(true);
            }

            if (_driver != null)
            {
                _driver.SetColor(ColorBronceId, config != null ? config.BronzeColor : Lg09_MedallaLogroMath.DefaultBronze);
                _driver.SetColor(ColorPlataId, config != null ? config.SilverColor : Lg09_MedallaLogroMath.DefaultSilver);
                _driver.SetColor(ColorOroId, config != null ? config.GoldColor : Lg09_MedallaLogroMath.DefaultGold);
            }

            Animate();
        }

        private void LateUpdate()
        {
            if (!IsBound || !_showing)
            {
                return;
            }

            Animate();
        }

        private void Animate()
        {
            float t = Context.Clock.Time - _startedAt;
            float onScreen = config != null ? config.OnScreenSeconds : Lg09_MedallaLogroMath.DefaultOnScreenSeconds;
            if (!Lg09_MedallaLogroMath.Visible(t, onScreen))
            {
                Hide();
                return;
            }

            Appear = Lg09_MedallaLogroMath.Appear01(t, onScreen,
                config != null ? config.AppearSeconds : Lg09_MedallaLogroMath.DefaultAppearSeconds,
                config != null ? config.DisappearSeconds : Lg09_MedallaLogroMath.DefaultDisappearSeconds);
            Spin = Lg09_MedallaLogroMath.Spin(t,
                config != null ? config.SpinSeconds : Lg09_MedallaLogroMath.DefaultSpinSeconds,
                config != null ? config.SpinTurns : Lg09_MedallaLogroMath.DefaultSpinTurns);
            Sweep = Lg09_MedallaLogroMath.Sweep01(t,
                config != null ? config.SweepStartSeconds : Lg09_MedallaLogroMath.DefaultSweepStartSeconds,
                config != null ? config.SweepSeconds : Lg09_MedallaLogroMath.DefaultSweepSeconds);
            Place();
            if (label != null)
            {
                Color c = label.color;
                c.a = Appear;
                label.color = c;
            }

            if (_driver != null)
            {
                _driver.SetFloat(NivelId, Level);
                _driver.SetFloat(EmblemaId, Emblem);
                _driver.SetFloat(GiroId, Spin);
                _driver.SetFloat(AparicionId, Appear);
                _driver.SetFloat(BarridoId, Sweep);
                _driver.Apply();
            }
        }

        private void Place()
        {
            bool follow = config == null || config.FollowCamera;
            Camera camera = follow && Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera == null)
            {
                return;
            }

            Transform cam = camera.transform;
            Vector3 local = config != null ? config.CameraLocalPosition : Lg09_MedallaLogroMath.DefaultCameraLocalPosition;
            float scale = config != null ? config.CameraScale : 0.11f;
            Vector3 position = cam.TransformPoint(local);
            if (Arrinconada)
            {
                position = camera.ViewportToWorldPoint(new Vector3(EsquinaEnPantalla.x, EsquinaEnPantalla.y, local.z));
                float alto = 2f * local.z * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
                scale = alto * AltoEnEsquina;
            }

            medalRoot.SetPositionAndRotation(position, cam.rotation);
            medalRoot.localScale = new Vector3(scale, scale, scale);
        }

        private void Hide()
        {
            _showing = false;
            Appear = 0f;
            if (medalRenderer != null)
            {
                medalRenderer.enabled = false;
            }

            if (label != null)
            {
                label.gameObject.SetActive(false);
            }

            if (medalRoot != null && _hasRest && medalRoot != transform)
            {
                medalRoot.localPosition = _restPosition;
                medalRoot.localRotation = _restRotation;
                medalRoot.localScale = _restScale;
            }

            if (_driver != null)
            {
                _driver.SetFloat(AparicionId, 0f);
                _driver.Apply();
            }
        }
    }
}
