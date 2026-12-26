// VFXFinal · A6 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un agujero de bala de EX-03 (instancia del pool, <c>Prefabs/Views/Ex03_ImpactosBala_Agujero.prefab</c>): un quad con
    /// el material de <c>Shaders/EX-03_Agujero.shadergraph</c> (núcleo oscuro, borde astillado por coordenadas polares y
    /// grietas radiales). Lo deja <see cref="Ex03_ImpactosBalaView"/> alineado a la normal, a 2 mm de la superficie y con un
    /// giro al azar; sus parámetros van por <see cref="MaterialDriver"/> (nunca toca el material compartido). Queda entero
    /// <c>HoleLifetimeSeconds</c> (20 s), se desvanece y recién ahí <see cref="IsFinished"/> lo devuelve al pool.
    /// </summary>
    public sealed class BulletHoleView : CueViewBehaviour, IPooledView
    {
        public const string CoreColorProperty = "_ColorNucleo";
        public const string RimColorProperty = "_ColorBorde";
        public const string CracksProperty = "_Grietas";
        public const string SeedProperty = "_Semilla";
        public const string OpacityProperty = "_Opacidad";

        /// <summary>Cambio mínimo de opacidad para volver a escribir el renderer.</summary>
        public const float MinWriteStep = 0.01f;

        private static readonly int CoreColorId = Shader.PropertyToID(CoreColorProperty);
        private static readonly int RimColorId = Shader.PropertyToID(RimColorProperty);
        private static readonly int CracksId = Shader.PropertyToID(CracksProperty);
        private static readonly int SeedId = Shader.PropertyToID(SeedProperty);
        private static readonly int OpacityId = Shader.PropertyToID(OpacityProperty);

        [SerializeField] private MeshRenderer holeRenderer;

        private MaterialDriver _driver;
        private bool _rented;
        private bool _placed;
        private bool _finished;
        private float _placedAt;
        private float _lifetime = 20f;
        private float _fade = 1.5f;
        private float _written = -1f;

        /// <summary>Sube en cada alquiler: el director detecta que un agujero reciclado ya no es el suyo.</summary>
        public int Generation { get; private set; }

        /// <summary>true mientras está alquilado y no terminó.</summary>
        public bool IsActive => _rented && !_finished;

        /// <summary>Opacidad dibujada ahora.</summary>
        public float CurrentOpacity { get; private set; }

        /// <summary>Normal con la que se colocó (mundo).</summary>
        public Vector3 Normal { get; private set; }

        public MeshRenderer Renderer => holeRenderer;

        /// <summary>Para el builder.</summary>
        public void Configure(MeshRenderer renderer)
        {
            holeRenderer = renderer;
        }

        protected override void OnBind()
        {
            if (holeRenderer == null)
            {
                holeRenderer = GetComponentInChildren<MeshRenderer>(true);
            }

            _driver = holeRenderer != null ? new MaterialDriver(holeRenderer) : null;
        }

        protected override void OnReset()
        {
            // ResetCue: el director devuelve sus agujeros; si quedara alguno suelto, termina ya.
            if (_rented)
            {
                _finished = true;
            }

            Hide();
        }

        protected override void OnUnbind()
        {
            Hide();
            _driver = null;
        }

        public void OnRent()
        {
            Generation++;
            _rented = true;
            _placed = false;
            _finished = false;
            CurrentOpacity = 0f;
            Hide();
        }

        public bool IsFinished => _finished || !_rented;

        public void OnReturn()
        {
            _rented = false;
            _placed = false;
            _finished = false;
            CurrentOpacity = 0f;
            Hide();
        }

        /// <summary>
        /// Coloca el agujero: quad mirando hacia <paramref name="normal"/>, separado <paramref name="lift"/> de la superficie,
        /// de lado <paramref name="size"/> y girado <paramref name="rollDegrees"/> alrededor de la normal.
        /// </summary>
        public void Place(Vector3 point, Vector3 normal, float lift, float size, float rollDegrees, float seed, float cracks01,
            Color rimColor, Color coreColor, float lifetimeSeconds, float fadeSeconds)
        {
            Vector3 n = Ex03_ImpactosBalaMath.SafeNormal(normal);
            Normal = n;
            Vector3 up = Mathf.Abs(n.y) > 0.99f ? Vector3.forward : Vector3.up;

            // El quad de la forja mira a -Z: forward = -normal deja la cara visible hacia afuera.
            Quaternion facing = Quaternion.LookRotation(-n, up);
            transform.SetPositionAndRotation(point + n * lift, Quaternion.AngleAxis(rollDegrees, n) * facing);
            float side = size > 0.01f ? size : 0.01f;
            transform.localScale = new Vector3(side, side, side);

            _lifetime = lifetimeSeconds > 0f ? lifetimeSeconds : 20f;
            _fade = fadeSeconds > 0f ? fadeSeconds : 1.5f;
            _placedAt = IsBound ? Context.Clock.Time : 0f;
            _placed = true;
            _finished = false;
            CurrentOpacity = 1f;

            if (holeRenderer != null)
            {
                holeRenderer.enabled = true;
            }

            if (_driver != null)
            {
                _driver.SetColor(CoreColorId, coreColor);
                _driver.SetColor(RimColorId, rimColor);
                _driver.SetFloat(CracksId, Mathf.Clamp01(cracks01));
                _driver.SetFloat(SeedId, seed);
                _driver.SetFloat(OpacityId, 1f);
                _driver.Apply();
                _written = 1f;
            }
        }

        private void Update()
        {
            if (!IsBound || !_rented || !_placed || _finished)
            {
                return;
            }

            float age = Context.Clock.Time - _placedAt;
            float opacity = Ex03_ImpactosBalaMath.HoleAlpha(age, _lifetime, _fade);
            CurrentOpacity = opacity;
            if (opacity <= 0f)
            {
                _finished = true;
                Hide();
                return;
            }

            if (_driver != null && Mathf.Abs(opacity - _written) >= MinWriteStep)
            {
                _driver.SetFloat(OpacityId, opacity);
                _driver.Apply();
                _written = opacity;
            }
        }

        private void Hide()
        {
            _driver?.Clear();
            _written = -1f;
            if (holeRenderer != null)
            {
                holeRenderer.enabled = false;
            }
        }
    }
}
