// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un cráter de EX-05 (instancia de pool, <c>Prefabs/Views/Ex05_Crateres_Crater.prefab</c>): la malla
    /// <c>M_Crater</c> con el material <c>EX-05_Crater</c> y un hilo de humo Shuriken. Lo alquila
    /// <see cref="Ex05_CrateresView"/>; también lo puede reutilizar un complejo (EC-01) a través de esa vista.
    /// <list type="bullet">
    /// <item>Aparece escalando de 0 al radio dibujado (radio del cue por <c>RadiusFactor</c>) en <c>AppearSeconds</c>;
    /// al fusionarse crece al radio nuevo en <c>GrowSeconds</c> y las brasas se vuelven a encender.</item>
    /// <item>Calor de 1 a 0 en <c>CoolSeconds</c> (<c>_Calor</c>); humo que se apaga en <c>SmokeSeconds</c>.</item>
    /// <item>Al reciclarse se funde en <c>RecycleFadeSeconds</c> (<c>_Opacidad</c>) y el pool lo devuelve.</item>
    /// <item>Tinte por superficie (<c>_TinteSuperficie</c>). Todo por MaterialPropertyBlock, con el reloj del ámbito.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CraterDecalView : CueViewBehaviour, IPooledView
    {
        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly int OpacityId = Shader.PropertyToID("_Opacidad");
        private static readonly int TintId = Shader.PropertyToID("_TinteSuperficie");
        private static readonly int DensityId = Shader.PropertyToID("_Densidad");
        private static readonly int GlowId = Shader.PropertyToID("_BrilloFuego");
        private static readonly int SeedId = Shader.PropertyToID("_Semilla");

        [SerializeField] private Ex05_CrateresViewConfig config;
        [SerializeField] private Transform crater;
        [SerializeField] private MeshRenderer craterRenderer;
        [SerializeField] private ParticleSystem smoke;

        private MaterialDriver _craterDriver;
        private MaterialDriver _smokeDriver;

        private bool _rented;
        private bool _shown;
        private bool _retiring;
        private int _craterId;
        private float _cueRadius;
        private float _fromRadius;
        private float _toRadius;
        private float _scaleStart;
        private float _scaleSeconds;
        private float _heatStart;
        private float _retireStart;
        private float _lastSimTime;
        private float _seed;
        private Color _tint = Color.white;
        private Vector3 _ground;
        private Vector3 _normal = Vector3.up;

        public Ex05_CrateresViewConfig Config => config;
        public Transform Crater => crater;
        public MeshRenderer CraterRenderer => craterRenderer;
        public ParticleSystem Smoke => smoke;

        /// <summary>Cráter que muestra (válido mientras <see cref="IsRented"/>).</summary>
        public int CraterId => _craterId;
        public bool IsRented => _rented;
        public bool IsShown => _shown;
        public bool IsRetiring => _retiring;

        /// <summary>Radio del último cue (escala 1, el del modelo).</summary>
        public float CueRadius => _cueRadius;

        /// <summary>Radio dibujado ahora (escala de la malla).</summary>
        public float DrawnRadius => crater != null ? crater.localScale.x : 0f;

        /// <summary>Calor (0..1) y opacidad (0..1) que se escriben ahora.</summary>
        public float Heat { get; private set; }
        public float Opacity { get; private set; }
        public int SmokeParticles => smoke != null ? smoke.particleCount : 0;

        /// <summary>Para el builder de assets.</summary>
        public void Configure(Ex05_CrateresViewConfig viewConfig, Transform craterTransform, MeshRenderer renderer, ParticleSystem smokeSystem)
        {
            config = viewConfig;
            crater = craterTransform;
            craterRenderer = renderer;
            smoke = smokeSystem;
        }

        // ------------------------------------------------------------------ ciclo de vista

        protected override void OnBind()
        {
            _craterDriver = craterRenderer != null ? new MaterialDriver(craterRenderer) : null;
            ParticleSystemRenderer smokeRenderer = smoke != null ? smoke.GetComponent<ParticleSystemRenderer>() : null;
            _smokeDriver = smokeRenderer != null ? new MaterialDriver(smokeRenderer) : null;
            if (config == null)
            {
                Context.Log.Warn("CraterDecalView '" + name + "': sin Ex05_CrateresViewConfig; no se va a ver.");
            }

            OnReset();
        }

        protected override void OnReset()
        {
            Hide();
        }

        protected override void OnUnbind()
        {
            _craterDriver?.Clear();
            _smokeDriver?.Clear();
        }

        // ------------------------------------------------------------------ pool

        public void OnRent()
        {
            _rented = true;
            Hide();
            _lastSimTime = IsBound ? Context.Clock.Time : 0f;
        }

        public bool IsFinished
        {
            get
            {
                if (!IsBound || config == null)
                {
                    return true;
                }

                if (!_shown)
                {
                    return true;   // Rent y Show van juntos en el mismo cue: uno sin mostrar no tiene nada que esperar
                }

                if (!_retiring)
                {
                    return false;
                }

                return Context.Clock.Time - _retireStart >= config.RecycleFadeSeconds;
            }
        }

        public void OnReturn()
        {
            _rented = false;
            Hide();
        }

        // ------------------------------------------------------------------ órdenes de la vista de conjunto

        /// <summary>Muestra el cráter <paramref name="craterId"/> (llamar después de alquilarlo).</summary>
        public void Show(int craterId, Vector3 position, Vector3 normal, float cueRadius, SurfaceKind surface)
        {
            if (!IsBound || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            _craterId = craterId;
            _shown = true;
            _retiring = false;
            _ground = position;
            _normal = normal.sqrMagnitude > 1e-6f ? normal.normalized : Vector3.up;
            _cueRadius = cueRadius;
            _fromRadius = 0f;
            _toRadius = config.DrawRadius(cueRadius);
            _scaleStart = now;
            _scaleSeconds = config.AppearSeconds;
            _heatStart = now;
            _lastSimTime = now;
            _tint = config.TintFor(surface);
            _seed = Context.Random != null ? Context.Random.Range(0f, 100f) : 0f;

            transform.rotation = Quaternion.FromToRotation(Vector3.up, _normal);
            if (crater != null)
            {
                crater.gameObject.SetActive(true);
            }

            RestartSmoke((uint)Mathf.FloorToInt(_seed * 1000f) + 1u);
            Apply(now);
        }

        /// <summary>Fusión: crece al radio nuevo y las brasas se vuelven a encender.</summary>
        public void Grow(float cueRadius)
        {
            if (!_shown || _retiring || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            _fromRadius = DrawnRadius;
            _toRadius = config.DrawRadius(cueRadius);
            _cueRadius = cueRadius;
            _scaleStart = now;
            _scaleSeconds = config.GrowSeconds;
            _heatStart = now;
            Apply(now);
        }

        /// <summary>Reciclado: se funde en <c>RecycleFadeSeconds</c>; el pool lo devuelve al terminar.</summary>
        public void Retire()
        {
            if (!_shown || _retiring)
            {
                return;
            }

            _retiring = true;
            _retireStart = IsBound ? Context.Clock.Time : 0f;
            SetSmokeRate(0f);
        }

        // ------------------------------------------------------------------ animación

        private void Update()
        {
            if (!IsBound || !_rented || !_shown || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float dt = now - _lastSimTime;
            _lastSimTime = now;
            Apply(now);
            if (dt > 0f)
            {
                Simulate(dt);
            }
        }

        private void Apply(float now)
        {
            float t = (now - _scaleStart) / (_scaleSeconds > 0.01f ? _scaleSeconds : 0.01f);
            float radius = Mathf.Lerp(_fromRadius, _toRadius, Ex05_CrateresViewConfig.EaseOut(t));
            if (crater != null)
            {
                crater.localScale = new Vector3(radius, radius, radius);
            }

            // Centro hundido de M_Crater (3,5 cm por metro de radio): se sube para que no quede bajo el piso.
            transform.position = _ground + _normal * (_toRadius * config.LiftPerRadius + config.LiftOffset);

            float elapsed = now - _heatStart;
            Heat = Ex05_CrateresViewConfig.HeatAt(elapsed, config.CoolSeconds);
            Opacity = _retiring ? Mathf.Clamp01(1f - (now - _retireStart) / config.RecycleFadeSeconds) : 1f;
            float smokeLevel = _retiring ? 0f : Ex05_CrateresViewConfig.HeatAt(elapsed, config.SmokeSeconds);
            SetSmokeRate(config.SmokeRate * smokeLevel);
            SetSmokeRadius(radius * config.SmokeRadiusFactor);

            if (_craterDriver != null)
            {
                _craterDriver.SetFloat(HeatId, Heat);
                _craterDriver.SetFloat(OpacityId, Opacity);
                _craterDriver.SetColor(TintId, _tint);
                _craterDriver.Apply();
            }

            if (_smokeDriver != null)
            {
                _smokeDriver.SetFloat(DensityId, 0.6f * Opacity);
                _smokeDriver.SetFloat(GlowId, Heat * config.SmokeGlow);
                _smokeDriver.SetFloat(SeedId, _seed);
                _smokeDriver.Apply();
            }
        }

        private void Simulate(float dt)
        {
            if (smoke == null)
            {
                return;
            }

            float step = config.SimulationStep > 0.005f ? config.SimulationStep : 0.005f;
            int steps = Mathf.CeilToInt(dt / step);
            int max = config.MaxSubsteps > 0 ? config.MaxSubsteps : 1;
            if (steps > max)
            {
                steps = max;
                dt = step * max;
            }

            if (steps < 1)
            {
                steps = 1;
            }

            float sub = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                smoke.Simulate(sub, false, false, false);
            }
        }

        // ------------------------------------------------------------------ ayudas

        private void Hide()
        {
            _shown = false;
            _retiring = false;
            Heat = 0f;
            Opacity = 0f;
            if (crater != null)
            {
                crater.localScale = Vector3.zero;
                crater.gameObject.SetActive(false);
            }

            if (smoke != null)
            {
                smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                smoke.Clear(false);
                SetSmokeRate(0f);
            }

            _craterDriver?.Clear();
            _smokeDriver?.Clear();
        }

        private void RestartSmoke(uint seed)
        {
            if (smoke == null)
            {
                return;
            }

            smoke.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            smoke.Clear(false);
            smoke.randomSeed = seed;
            smoke.Simulate(0f, false, true, false);   // reinicia en t = 0 y queda en pausa: la avanza Simulate
        }

        private void SetSmokeRate(float rate)
        {
            if (smoke == null)
            {
                return;
            }

            ParticleSystem.EmissionModule emission = smoke.emission;
            emission.enabled = rate > 0f;
            emission.rateOverTimeMultiplier = rate > 0f ? rate : 0f;
        }

        private void SetSmokeRadius(float radius)
        {
            if (smoke == null)
            {
                return;
            }

            ParticleSystem.ShapeModule shape = smoke.shape;
            shape.radius = Mathf.Max(0.02f, radius);
        }
    }
}
