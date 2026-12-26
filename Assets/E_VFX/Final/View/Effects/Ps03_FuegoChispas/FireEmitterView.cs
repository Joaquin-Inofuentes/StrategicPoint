// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un fuego de PS-03 (instancia de pool): cuatro <see cref="ParticleSystem"/> (llamas, chispas con estela, humo y
    /// brasas que rebotan en el piso) y una luz puntual que parpadea. La arma por código el builder de assets
    /// (<c>Prefabs/Views/Ps03_FuegoChispas_Emisor.prefab</c>); la alquila <see cref="Ps03_FuegoChispasView"/>.
    /// <list type="bullet">
    /// <item>Las partículas se simulan con el reloj del ámbito (<c>ParticleSystem.Simulate</c> por sub-pasos), no con
    /// el tiempo de Unity: el fuego se pausa con la estación y es reproducible con la semilla.</item>
    /// <item>Intensidad: multiplica emisión y tamaño, sube en <c>RampSeconds</c>; radio: forma de emisión; viento:
    /// Velocity over Lifetime.</item>
    /// <item>Apagar: emisión 0 en el acto, la luz se apaga en <c>LightFadeSeconds</c>; el pool la devuelve cuando no
    /// quedan partículas (<see cref="IsFinished"/>).</item>
    /// <item>Escribe por MaterialPropertyBlock <c>_Intensidad</c> y <c>_Semilla</c> (fuego) y <c>_Densidad</c>,
    /// <c>_BrilloFuego</c> (humo iluminado por el parpadeo).</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FireEmitterView : CueViewBehaviour, IPooledView
    {
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int SeedId = Shader.PropertyToID("_Semilla");
        private static readonly int DensityId = Shader.PropertyToID("_Densidad");
        private static readonly int GlowId = Shader.PropertyToID("_BrilloFuego");

        [SerializeField] private Ps03_FuegoChispasViewConfig config;
        [SerializeField] private ParticleSystem flames;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private ParticleSystem smoke;
        [SerializeField] private ParticleSystem embers;
        [SerializeField] private Light fireLight;

        private readonly List<MaterialDriver> _fireDrivers = new List<MaterialDriver>();
        private MaterialDriver _smokeDriver;
        private bool _baseCaptured;
        private float _flameSize, _sparkSize, _smokeSize, _emberSize;
        private float _smokeLift;

        private bool _rented;
        private bool _burning;
        private int _fireId;
        private float _radius = 1f;
        private float _target;
        private float _intensity;
        private float _lightLevel;
        private float _seed;
        private float _lastSimTime;
        private float _stoppedAt;
        private Vector3 _wind;

        /// <summary>Fuego que muestra ahora (válido mientras <see cref="IsRented"/>).</summary>
        public int FireId => _fireId;

        /// <summary>true entre <see cref="OnRent"/> y <see cref="OnReturn"/>.</summary>
        public bool IsRented => _rented;

        /// <summary>true mientras emite (entre <see cref="Ignite"/> y <see cref="Extinguish"/>).</summary>
        public bool IsBurning => _burning;

        /// <summary>Intensidad pedida (0..1).</summary>
        public float TargetIntensity => _target;

        /// <summary>Intensidad visible (sube hacia la pedida en <c>RampSeconds</c>).</summary>
        public float Intensity => _intensity;

        /// <summary>Nivel de la luz (0..1, sin el parpadeo).</summary>
        public float LightLevel => _lightLevel;

        /// <summary>Viento aplicado (dirección por fuerza).</summary>
        public Vector3 Wind => _wind;

        /// <summary>Los cuatro sistemas, en orden: llamas, chispas, humo, brasas (para tests y builders).</summary>
        public ParticleSystem Flames => flames;
        public ParticleSystem Sparks => sparks;
        public ParticleSystem Smoke => smoke;
        public ParticleSystem Embers => embers;
        public Light FireLight => fireLight;
        public Ps03_FuegoChispasViewConfig Config => config;

        /// <summary>Partículas vivas sumando los cuatro sistemas.</summary>
        public int LiveParticles
        {
            get
            {
                int count = 0;
                if (flames != null) count += flames.particleCount;
                if (sparks != null) count += sparks.particleCount;
                if (smoke != null) count += smoke.particleCount;
                if (embers != null) count += embers.particleCount;
                return count;
            }
        }

        /// <summary>Sistemas con partículas vivas (0..4).</summary>
        public int SystemsAlive
        {
            get
            {
                int alive = 0;
                if (flames != null && flames.particleCount > 0) alive++;
                if (sparks != null && sparks.particleCount > 0) alive++;
                if (smoke != null && smoke.particleCount > 0) alive++;
                if (embers != null && embers.particleCount > 0) alive++;
                return alive;
            }
        }

        /// <summary>Para el builder de assets: config, sistemas y luz.</summary>
        public void Configure(Ps03_FuegoChispasViewConfig viewConfig, ParticleSystem flameSystem, ParticleSystem sparkSystem,
            ParticleSystem smokeSystem, ParticleSystem emberSystem, Light light)
        {
            config = viewConfig;
            flames = flameSystem;
            sparks = sparkSystem;
            smoke = smokeSystem;
            embers = emberSystem;
            fireLight = light;
        }

        // ------------------------------------------------------------------ ciclo de vista

        protected override void OnBind()
        {
            CaptureBase();
            _fireDrivers.Clear();
            AddDriver(flames);
            AddDriver(sparks);
            AddDriver(embers);
            ParticleSystemRenderer smokeRenderer = RendererOf(smoke);
            _smokeDriver = smokeRenderer != null ? new MaterialDriver(smokeRenderer) : null;
            if (config == null)
            {
                Context.Log.Warn("FireEmitterView '" + name + "': sin Ps03_FuegoChispasViewConfig; no se va a ver.");
            }

            OnReset();
        }

        protected override void OnReset()
        {
            _burning = false;
            _target = 0f;
            _intensity = 0f;
            _lightLevel = 0f;
            _wind = Vector3.zero;
            ResetSystems();
            ClearDrivers();
        }

        protected override void OnUnbind()
        {
            ClearDrivers();
        }

        // ------------------------------------------------------------------ pool

        public void OnRent()
        {
            _rented = true;
            _burning = false;
            _intensity = 0f;
            _lightLevel = 0f;
            ResetSystems();
            _lastSimTime = IsBound ? Context.Clock.Time : 0f;
            _stoppedAt = _lastSimTime;
        }

        public bool IsFinished
        {
            get
            {
                if (!IsBound || config == null)
                {
                    return true;
                }

                if (_burning)
                {
                    return false;
                }

                if (Context.Clock.Time - _stoppedAt >= config.MaxLingerSeconds)
                {
                    return true;
                }

                return LiveParticles == 0 && _lightLevel <= 0.001f;
            }
        }

        public void OnReturn()
        {
            _rented = false;
            _burning = false;
            _target = 0f;
            _intensity = 0f;
            _lightLevel = 0f;
            ResetSystems();
            ClearDrivers();
        }

        // ------------------------------------------------------------------ órdenes de la vista de conjunto

        /// <summary>Enciende el fuego <paramref name="fireId"/> (llamar después de alquilarla).</summary>
        public void Ignite(int fireId, float radius, float intensity01, Vector3 wind)
        {
            if (!IsBound || config == null)
            {
                return;
            }

            _fireId = fireId;
            _radius = radius > 0.05f ? radius : 0.05f;
            _target = Mathf.Clamp01(intensity01);
            _intensity = 0f;
            _lightLevel = 0f;
            _burning = true;
            _seed = Context.Random != null ? Context.Random.Range(0f, 100f) : 0f;
            _lastSimTime = Context.Clock.Time;
            _stoppedAt = _lastSimTime;

            uint seedBase = (uint)Mathf.FloorToInt(_seed * 1000f) + 1u;
            Restart(flames, seedBase, 1f);
            Restart(sparks, seedBase + 11u, 0.6f);
            Restart(smoke, seedBase + 23u, 0.5f);
            Restart(embers, seedBase + 37u, 0.5f);
            SetWind(wind);
            ApplyEmission();
            ApplyLight(Context.Clock.Time);
            ApplyMaterials(1f);
        }

        /// <summary>Cambia radio e intensidad de un fuego encendido.</summary>
        public void SetFire(float radius, float intensity01)
        {
            if (!_burning)
            {
                return;
            }

            _radius = radius > 0.05f ? radius : 0.05f;
            _target = Mathf.Clamp01(intensity01);
            SetShapeRadius(flames, 1f);
            SetShapeRadius(sparks, 0.6f);
            SetShapeRadius(smoke, 0.5f);
            SetShapeRadius(embers, 0.5f);
        }

        /// <summary>Viento: dirección (mundo) por fuerza (0..1). Se aplica como Velocity over Lifetime.</summary>
        public void SetWind(Vector3 wind)
        {
            _wind = wind;
            if (config == null)
            {
                return;
            }

            SetVelocity(flames, wind * config.WindFlameLean, 0f);
            SetVelocity(sparks, wind * config.WindSparkPush, 0f);
            SetVelocity(smoke, wind * config.WindSmokePush, _smokeLift);
        }

        /// <summary>Apaga: emisión 0 en el acto; la luz se va en <c>LightFadeSeconds</c>; las partículas mueren solas.</summary>
        public void Extinguish()
        {
            if (!_burning)
            {
                return;
            }

            _burning = false;
            _target = 0f;
            _stoppedAt = IsBound ? Context.Clock.Time : 0f;
            SetEmission(flames, 0f, false);
            SetEmission(sparks, 0f, false);
            SetEmission(smoke, 0f, false);
            SetEmission(embers, 0f, false);
        }

        // ------------------------------------------------------------------ animación

        private void Update()
        {
            if (!IsBound || !_rented || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            float dt = now - _lastSimTime;
            _lastSimTime = now;
            if (dt > 0f)
            {
                Advance(dt);
            }

            ApplyLight(now);
            ApplyMaterials(config.Flicker(now, _seed));
        }

        /// <summary>Avanza intensidad, luz y partículas <paramref name="dt"/> segundos del reloj del ámbito.</summary>
        public void Advance(float dt)
        {
            if (config == null || !(dt > 0f))
            {
                return;
            }

            float ramp = config.RampSeconds > 0.01f ? config.RampSeconds : 0.01f;
            if (_burning)
            {
                _intensity = Mathf.MoveTowards(_intensity, _target, dt / ramp);
                _lightLevel = Mathf.MoveTowards(_lightLevel, _intensity, dt / ramp);
                ApplyEmission();
            }
            else
            {
                float fade = config.LightFadeSeconds > 0.01f ? config.LightFadeSeconds : 0.01f;
                _lightLevel = Mathf.MoveTowards(_lightLevel, 0f, dt / fade);
            }

            Simulate(dt);
        }

        private void Simulate(float dt)
        {
            float step = config.SimulationStep > 0.005f ? config.SimulationStep : 0.005f;
            int steps = Mathf.CeilToInt(dt / step);
            int max = config.MaxSubsteps > 0 ? config.MaxSubsteps : 1;
            if (steps > max)
            {
                steps = max;
                dt = step * max;   // salto enorme del reloj: se descarta el resto
            }

            if (steps < 1)
            {
                steps = 1;
            }

            float sub = dt / steps;
            for (int i = 0; i < steps; i++)
            {
                Step(flames, sub);
                Step(sparks, sub);
                Step(smoke, sub);
                Step(embers, sub);
            }
        }

        private static void Step(ParticleSystem system, float dt)
        {
            if (system != null)
            {
                system.Simulate(dt, false, false, false);
            }
        }

        private void ApplyEmission()
        {
            if (config == null || !_burning)
            {
                return;
            }

            float scale = config.EmissionScale(_intensity) * config.RadiusFactor(_radius);
            SetEmission(flames, config.FlameRate * scale, true);
            SetEmission(sparks, config.SparkRate * scale, true);
            SetEmission(smoke, config.SmokeRate * scale, true);
            SetEmission(embers, config.EmberRate * scale, true);

            float size = config.SizeScale(_intensity);
            SetSize(flames, _flameSize * size);
            SetSize(sparks, _sparkSize * size);
            SetSize(smoke, _smokeSize * size);
            SetSize(embers, _emberSize * size);
        }

        private void ApplyLight(float now)
        {
            if (fireLight == null || config == null)
            {
                return;
            }

            bool on = _rented && _lightLevel > 0.001f;
            if (fireLight.enabled != on)
            {
                fireLight.enabled = on;
            }

            if (!on)
            {
                return;
            }

            fireLight.color = config.LightColor;
            fireLight.range = config.LightRange * Mathf.Sqrt(config.RadiusFactor(_radius));
            fireLight.intensity = config.LightIntensity * _lightLevel * config.Flicker(now, _seed);
        }

        private void ApplyMaterials(float flicker)
        {
            float shaderIntensity = Mathf.Max(_intensity, 0.05f);
            for (int i = 0; i < _fireDrivers.Count; i++)
            {
                _fireDrivers[i].SetFloat(IntensityId, shaderIntensity);
                _fireDrivers[i].SetFloat(SeedId, _seed);
                _fireDrivers[i].Apply();
            }

            if (_smokeDriver != null)
            {
                _smokeDriver.SetFloat(DensityId, Mathf.Lerp(0.5f, 1f, _intensity));
                _smokeDriver.SetFloat(GlowId, Mathf.Clamp01(_lightLevel * flicker));
                _smokeDriver.SetFloat(SeedId, _seed);
                _smokeDriver.Apply();
            }
        }

        // ------------------------------------------------------------------ ayudas

        private void CaptureBase()
        {
            if (_baseCaptured)
            {
                return;
            }

            _baseCaptured = true;
            _flameSize = SizeOf(flames);
            _sparkSize = SizeOf(sparks);
            _smokeSize = SizeOf(smoke);
            _emberSize = SizeOf(embers);
            if (smoke != null)
            {
                ParticleSystem.VelocityOverLifetimeModule velocity = smoke.velocityOverLifetime;
                _smokeLift = velocity.yMultiplier;
            }
        }

        private static float SizeOf(ParticleSystem system)
        {
            if (system == null)
            {
                return 1f;
            }

            ParticleSystem.MainModule main = system.main;
            return main.startSizeMultiplier;
        }

        private void AddDriver(ParticleSystem system)
        {
            ParticleSystemRenderer renderer = RendererOf(system);
            if (renderer != null)
            {
                _fireDrivers.Add(new MaterialDriver(renderer));
            }
        }

        private static ParticleSystemRenderer RendererOf(ParticleSystem system)
        {
            return system != null ? system.GetComponent<ParticleSystemRenderer>() : null;
        }

        private void ClearDrivers()
        {
            for (int i = 0; i < _fireDrivers.Count; i++)
            {
                _fireDrivers[i].Clear();
            }

            _smokeDriver?.Clear();
        }

        private void ResetSystems()
        {
            Clear(flames);
            Clear(sparks);
            Clear(smoke);
            Clear(embers);
            if (fireLight != null)
            {
                fireLight.enabled = false;
            }
        }

        private static void Clear(ParticleSystem system)
        {
            if (system == null)
            {
                return;
            }

            system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Clear(false);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;
            emission.rateOverTimeMultiplier = 0f;
        }

        private void Restart(ParticleSystem system, uint seed, float shapeFactor)
        {
            if (system == null)
            {
                return;
            }

            Clear(system);
            system.randomSeed = seed;
            SetShapeRadius(system, shapeFactor);
            system.Simulate(0f, false, true, false);   // reinicia en t = 0 y queda en pausa: la avanza Simulate
        }

        private void SetShapeRadius(ParticleSystem system, float factor)
        {
            if (system == null || config == null)
            {
                return;
            }

            ParticleSystem.ShapeModule shape = system.shape;
            shape.radius = Mathf.Max(0.02f, _radius * config.ShapeRadiusFactor * factor);
        }

        private static void SetEmission(ParticleSystem system, float rate, bool enabled)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = enabled;
            emission.rateOverTimeMultiplier = rate;
        }

        private static void SetSize(ParticleSystem system, float size)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.MainModule main = system.main;
            main.startSizeMultiplier = size;
        }

        private static void SetVelocity(ParticleSystem system, Vector3 horizontal, float lift)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.World;
            velocity.x = new ParticleSystem.MinMaxCurve(horizontal.x);
            velocity.y = new ParticleSystem.MinMaxCurve(lift + horizontal.y);
            velocity.z = new ParticleSystem.MinMaxCurve(horizontal.z);
        }
    }

    /// <summary>
    /// Regla de PS-03 para el tope de emisores (ficha 18): con el pool lleno, un fuego nuevo toma el emisor del más
    /// débil sólo si es más intenso. Los emisores ya apagados (que esperan a que mueran sus partículas) valen
    /// <see cref="ExtinguishedScore"/>: se reciclan primero. Pura: se prueba sin Unity.
    /// </summary>
    public static class FireEmitterSelection
    {
        /// <summary>Puntaje de un emisor apagado.</summary>
        public const float ExtinguishedScore = -1f;

        /// <summary>Puntaje de un emisor: su intensidad pedida, o <see cref="ExtinguishedScore"/> si ya no arde.</summary>
        public static float Score(bool burning, float targetIntensity01)
        {
            return burning ? targetIntensity01 : ExtinguishedScore;
        }

        /// <summary>Índice del menor puntaje (el primero si hay empate); -1 si la lista está vacía.</summary>
        public static int Weakest(IReadOnlyList<float> scores)
        {
            int best = -1;
            float bestScore = float.MaxValue;
            for (int i = 0; i < scores.Count; i++)
            {
                if (scores[i] < bestScore)
                {
                    bestScore = scores[i];
                    best = i;
                }
            }

            return best;
        }

        /// <summary>true si el fuego que llega (<paramref name="incoming01"/>) le gana al más débil.</summary>
        public static bool ShouldSteal(float weakestScore, float incoming01)
        {
            return incoming01 > weakestScore;
        }
    }
}
