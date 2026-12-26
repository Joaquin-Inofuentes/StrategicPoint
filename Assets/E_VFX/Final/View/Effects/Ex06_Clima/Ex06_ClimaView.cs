// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// EX-06 · Lluvia o ceniza (ficha 29). Dos aparejos Shuriken armados por código en el prefab
    /// (<c>Prefabs/Views/Ex06_ClimaView.prefab</c>):
    /// <list type="bullet">
    /// <item>Lluvia: gotas en billboard estirado que caen a 14 m/s desde una caja, con Collision contra el plano del piso
    /// y un sub-emisor de salpicadura; bruma baja de quads blandos.</item>
    /// <item>Ceniza: copos lentos con Noise fuerte y Rotation over Lifetime, y un sistema aparte con el 5 % de ascuas
    /// que titilan.</item>
    /// </list>
    /// <see cref="PrecipitationCue"/> fija el nivel pedido de cada aparejo; el visible va hacia él a ritmo constante
    /// (<c>CrossfadeSeconds</c> de 0 a 1): la lluvia baja mientras sube la ceniza y a mitad conviven. El viento del cue va
    /// a Velocity over Lifetime. <see cref="SurfaceWetnessCue"/> moja (oscurece y da brillo) y encenaza la maqueta de la
    /// estación (objetivos agregados con <c>StationBuilder.AddTargets</c>) por MaterialPropertyBlock.
    /// Las partículas se simulan con el reloj del ámbito (pausa y reproducibilidad).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Ex06_ClimaView : CueViewBehaviour, ITargetedView
    {
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");

        [SerializeField] private Ex06_ClimaViewConfig config;
        [SerializeField] private ParticleSystem rain;
        [SerializeField] private ParticleSystem splash;
        [SerializeField] private ParticleSystem mist;
        [SerializeField] private ParticleSystem ash;
        [SerializeField] private ParticleSystem embers;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<MaterialDriver> _rainDrivers = new List<MaterialDriver>();
        private readonly List<MaterialDriver> _ashDrivers = new List<MaterialDriver>();
        private readonly List<MaterialDriver> _surfaceDrivers = new List<MaterialDriver>();

        private float _rainTarget, _ashTarget;
        private float _rainLevel, _ashLevel;
        private float _wetTarget, _ashCoverTarget;
        private float _wetness, _ashCover;
        private Vector3 _wind;
        private float _lastSimTime;
        private float _appliedRain = -1f, _appliedAsh = -1f;
        private float _appliedWet = -1f, _appliedAshCover = -1f;
        private bool _surfaceDirty;

        public Ex06_ClimaViewConfig Config => config;
        public ParticleSystem Rain => rain;
        public ParticleSystem Splash => splash;
        public ParticleSystem Mist => mist;
        public ParticleSystem Ash => ash;
        public ParticleSystem Embers => embers;
        public int TargetCount => targets.Count;

        /// <summary>Nivel pedido por el último cue (0..1) para la lluvia y para la ceniza.</summary>
        public float RainTarget => _rainTarget;
        public float AshTarget => _ashTarget;

        /// <summary>Nivel visible de cada aparejo (va hacia el pedido en <c>CrossfadeSeconds</c>).</summary>
        public float RainLevel => _rainLevel;
        public float AshLevel => _ashLevel;

        /// <summary>Viento aplicado (dirección por fuerza, del cue).</summary>
        public Vector3 Wind => _wind;

        /// <summary>Humedad y ceniza visibles de la maqueta (suavizadas).</summary>
        public float Wetness => _wetness;
        public float AshCover => _ashCover;

        public int RainParticles => Count(rain) + Count(mist);
        public int SplashParticles => Count(splash);
        public int AshParticles => Count(ash) + Count(embers);
        public int TotalParticles => Count(rain) + Count(splash) + Count(mist) + Count(ash) + Count(embers);

        /// <summary>Para el builder de assets.</summary>
        public void Configure(Ex06_ClimaViewConfig viewConfig, ParticleSystem rainSystem, ParticleSystem splashSystem,
            ParticleSystem mistSystem, ParticleSystem ashSystem, ParticleSystem emberSystem)
        {
            config = viewConfig;
            rain = rainSystem;
            splash = splashSystem;
            mist = mistSystem;
            ash = ashSystem;
            embers = emberSystem;
        }

        public void AddTarget(GameObject target)
        {
            if (target != null && !targets.Contains(target))
            {
                targets.Add(target);
            }
        }

        public void ClearTargets()
        {
            targets.Clear();
        }

        // ------------------------------------------------------------------ ciclo de vista

        protected override void OnBind()
        {
            _rainDrivers.Clear();
            _ashDrivers.Clear();
            AddDriver(_rainDrivers, rain);
            AddDriver(_rainDrivers, splash);
            AddDriver(_rainDrivers, mist);
            AddDriver(_ashDrivers, ash);
            AddDriver(_ashDrivers, embers);
            CollectSurfaces();
            ApplyAreaOverride();
            ApplyNearClear();
            if (config == null)
            {
                Context.Log.Warn("Ex06_ClimaView '" + name + "': sin Ex06_ClimaViewConfig; no se va a ver.");
            }

            Listen<PrecipitationCue>(OnPrecipitation);
            Listen<SurfaceWetnessCue>(OnWetness);
            OnReset();
        }

        protected override void OnReset()
        {
            _rainTarget = 0f;
            AnyRaining = AnyAsh = false;
            _ashTarget = 0f;
            _rainLevel = 0f;
            _ashLevel = 0f;
            _wetTarget = 0f;
            _ashCoverTarget = 0f;
            _wetness = 0f;
            _ashCover = 0f;
            _wind = Vector3.zero;
            _appliedRain = -1f;
            _appliedAsh = -1f;
            _appliedWet = -1f;
            _appliedAshCover = -1f;
            _surfaceDirty = false;
            _lastSimTime = IsBound ? Context.Clock.Time : 0f;
            Restart(rain, 61u);
            Restart(splash, 62u);
            Restart(mist, 63u);
            Restart(ash, 64u);
            Restart(embers, 65u);
            ApplyWind();
            ClearDrivers();
        }

        protected override void OnUnbind()
        {
            AnyRaining = AnyAsh = false;
            ClearDrivers();
        }

        // ------------------------------------------------------------------ cues

        private void OnPrecipitation(in PrecipitationCue cue)
        {
            float intensity = cue.Kind == PrecipitationKind.None ? 0f : Mathf.Clamp01(cue.Intensity01);
            _rainTarget = cue.Kind == PrecipitationKind.Rain ? intensity : 0f;
            AnyRaining = _rainTarget > 0f;
            AnyAsh = _ashTarget > 0f;
            _ashTarget = cue.Kind == PrecipitationKind.Ash ? intensity : 0f;
            _wind = Vector3.ClampMagnitude(cue.Wind, 1f);
            ApplyWind();
        }

        private void OnWetness(in SurfaceWetnessCue cue)
        {
            _wetTarget = Mathf.Clamp01(cue.Wetness01);
            _ashCoverTarget = Mathf.Clamp01(cue.AshCover01);
            _surfaceDirty = true;
        }

        // ------------------------------------------------------------------ animación

        private void Update()
        {
            if (!IsBound || config == null)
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

            FollowCamera();
        }

        /// <summary>Avanza niveles, humedad y partículas <paramref name="dt"/> segundos del reloj del ámbito.</summary>
        public void Advance(float dt)
        {
            if (config == null || !(dt > 0f))
            {
                return;
            }

            _rainLevel = Ex06_ClimaViewConfig.Slew(_rainLevel, _rainTarget, dt, config.CrossfadeSeconds);
            _ashLevel = Ex06_ClimaViewConfig.Slew(_ashLevel, _ashTarget, dt, config.CrossfadeSeconds);
            _wetness = Ex06_ClimaViewConfig.Smooth(_wetness, _wetTarget, dt, config.WetnessSmoothSeconds);
            _ashCover = Ex06_ClimaViewConfig.Smooth(_ashCover, _ashCoverTarget, dt, config.WetnessSmoothSeconds);
            ApplyEmission();
            ApplyMaterials();
            ApplySurface();
            Simulate(dt);
        }

        private void ApplyEmission()
        {
            SetEmission(rain, config.RainRate * _rainLevel);
            SetEmission(mist, config.MistRate * _rainLevel);
            SetEmission(ash, config.AshRate * (1f - config.EmberFraction) * _ashLevel);
            SetEmission(embers, config.AshRate * config.EmberFraction * _ashLevel);
        }

        private void ApplyWind()
        {
            if (config == null)
            {
                return;
            }

            SetWind(rain, _wind * config.RainWindSpeed);
            SetWind(mist, _wind * config.MistWindSpeed);
            SetWind(ash, _wind * config.AshWindSpeed);
            SetWind(embers, _wind * config.AshWindSpeed);
        }

        private void ApplyMaterials()
        {
            if (Mathf.Abs(_rainLevel - _appliedRain) > 0.002f)
            {
                _appliedRain = _rainLevel;
                Write(_rainDrivers, config.ShaderIntensity(_rainLevel));
            }

            if (Mathf.Abs(_ashLevel - _appliedAsh) > 0.002f)
            {
                _appliedAsh = _ashLevel;
                Write(_ashDrivers, config.ShaderIntensity(_ashLevel));
            }
        }

        private void ApplySurface()
        {
            if (!_surfaceDirty || _surfaceDrivers.Count == 0)
            {
                return;
            }

            if (Mathf.Abs(_wetness - _appliedWet) < 0.002f && Mathf.Abs(_ashCover - _appliedAshCover) < 0.002f)
            {
                return;
            }

            _appliedWet = _wetness;
            _appliedAshCover = _ashCover;
            Color color = config.SurfaceColor(_wetness, _ashCover);
            float smoothness = config.SurfaceSmoothness(_wetness, _ashCover);
            for (int i = 0; i < _surfaceDrivers.Count; i++)
            {
                _surfaceDrivers[i].SetColor(BaseColorId, color);
                _surfaceDrivers[i].SetFloat(SmoothnessId, smoothness);
                _surfaceDrivers[i].Apply();
            }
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
                Step(rain, sub);
                Step(splash, sub);
                Step(mist, sub);
                Step(ash, sub);
                Step(embers, sub);
            }
        }

        private void FollowCamera()
        {
            if (!config.FollowCamera || Context.Cameras == null)
            {
                return;
            }

            Camera camera = Context.Cameras.Primary;
            if (camera == null)
            {
                return;
            }

            Vector3 target = camera.transform.position;
            Vector3 position = transform.position;
            float y = config.FollowCameraHeight ? target.y - config.FloorBelowCamera : position.y;
            transform.position = new Vector3(target.x, y, target.z);
        }

        /// <summary>Cuántas vistas de clima tienen lluvia a la vista (para que el juego no dibuje una segunda lluvia).</summary>
        public static bool AnyRaining { get; private set; }
        public static bool AnyAsh { get; private set; }

        private void ApplyNearClear()
        {
            if (config == null || config.NearClearRadius <= 0f || !config.FollowCamera || rain == null)
            {
                return;
            }

            // Anillo en lugar de caja: ninguna gota nace pegada a la cámara.
            ParticleSystem.ShapeModule shape = rain.shape;
            float radius = Mathf.Max(config.AreaOverride.x, config.AreaOverride.y, 2f * config.NearClearRadius) * 0.6f;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(90f, 0f, 0f);
            shape.scale = Vector3.one;
            shape.radius = radius;
            shape.radiusThickness = 1f - config.NearClearRadius / radius;
            ParticleSystemRenderer drops = rain.GetComponent<ParticleSystemRenderer>();
            drops.maxParticleSize = 0.004f;
            drops.velocityScale = 0.02f;
        }

        /// <summary>Cajas y topes propios de la config (el juego usa una caja grande; el showcase, la del prefab).</summary>
        private void ApplyAreaOverride()
        {
            if (config == null || config.AreaOverride.x <= 0f || config.AreaOverride.y <= 0f)
            {
                return;
            }

            SetArea(rain, config.MaxRainParticles);
            SetArea(ash, config.MaxAshParticles);
            SetArea(embers, Mathf.Max(20, config.MaxAshParticles / 10));
            if (splash != null)
            {
                ParticleSystem.MainModule main = splash.main;
                main.maxParticles = Mathf.Max(main.maxParticles, config.MaxRainParticles / 3);
            }
        }

        private void SetArea(ParticleSystem system, int maxParticles)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.MainModule main = system.main;
            main.maxParticles = maxParticles;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.scale = new Vector3(config.AreaOverride.x, config.AreaOverride.y, shape.scale.z);
        }

        // ------------------------------------------------------------------ ayudas

        private void CollectSurfaces()
        {
            _surfaceDrivers.Clear();
            for (int i = 0; i < targets.Count; i++)
            {
                GameObject target = targets[i];
                if (target == null)
                {
                    continue;
                }

                Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
                for (int r = 0; r < renderers.Length; r++)
                {
                    if (!(renderers[r] is ParticleSystemRenderer))
                    {
                        _surfaceDrivers.Add(new MaterialDriver(renderers[r]));
                    }
                }
            }
        }

        private static void AddDriver(List<MaterialDriver> drivers, ParticleSystem system)
        {
            ParticleSystemRenderer renderer = system != null ? system.GetComponent<ParticleSystemRenderer>() : null;
            if (renderer != null)
            {
                drivers.Add(new MaterialDriver(renderer));
            }
        }

        private static void Write(List<MaterialDriver> drivers, float intensity)
        {
            for (int i = 0; i < drivers.Count; i++)
            {
                drivers[i].SetFloat(IntensityId, intensity);
                drivers[i].Apply();
            }
        }

        private void ClearDrivers()
        {
            for (int i = 0; i < _rainDrivers.Count; i++)
            {
                _rainDrivers[i].Clear();
            }

            for (int i = 0; i < _ashDrivers.Count; i++)
            {
                _ashDrivers[i].Clear();
            }

            for (int i = 0; i < _surfaceDrivers.Count; i++)
            {
                _surfaceDrivers[i].Clear();
            }
        }

        private static int Count(ParticleSystem system)
        {
            return system != null ? system.particleCount : 0;
        }

        private static void Step(ParticleSystem system, float dt)
        {
            if (system != null)
            {
                system.Simulate(dt, false, false, false);
            }
        }

        private static void Restart(ParticleSystem system, uint seed)
        {
            if (system == null)
            {
                return;
            }

            system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Clear(false);
            system.randomSeed = seed;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTimeMultiplier = 0f;
            system.Simulate(0f, false, true, false);   // reinicia en t = 0 y queda en pausa: la avanza Simulate
        }

        private static void SetEmission(ParticleSystem system, float rate)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = true;
            emission.rateOverTimeMultiplier = rate > 0f ? rate : 0f;
        }

        private static void SetWind(ParticleSystem system, Vector3 velocity)
        {
            if (system == null)
            {
                return;
            }

            ParticleSystem.VelocityOverLifetimeModule module = system.velocityOverLifetime;
            module.enabled = true;
            module.space = ParticleSystemSimulationSpace.World;
            module.x = new ParticleSystem.MinMaxCurve(velocity.x);
            module.y = new ParticleSystem.MinMaxCurve(velocity.y);
            module.z = new ParticleSystem.MinMaxCurve(velocity.z);
        }
    }
}
