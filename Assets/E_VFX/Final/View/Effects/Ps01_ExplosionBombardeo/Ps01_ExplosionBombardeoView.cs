// VFXFinal · A6 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista de la explosión de bombardeo (PS-01). La misma clase cumple dos papeles (la rebanada sólo tiene como archivo
    /// extra la luz, <see cref="ExplosionLightView"/>):
    /// <list type="bullet">
    /// <item><b>Director</b> (<c>Prefabs/Views/Ps01_ExplosionBombardeoView.prefab</c>, con <c>emitterPrefab</c> y
    /// <c>lightPrefab</c>): escucha <see cref="ExplosionBurstCue"/> y <see cref="WindCue"/>; por cada explosión calcula el
    /// plan (<see cref="Ps01_ExplosionBombardeoPlan"/>), alquila un emisor en el punto del cue y una luz de destello.</item>
    /// <item><b>Emisor</b> (<c>Prefabs/Views/Ps01_ExplosionBombardeo_Emisor.prefab</c>, con <c>effect</c>): una instancia
    /// del VFX <c>VFXGraphs/PS-01_ExplosionBombardeo.vfx</c> (cinco sistemas en espacio local). Fija las propiedades
    /// expuestas, envía <c>Explotar</c>, maneja la emisión del humo (Tasa Humo) y anima edades y escalas con el reloj
    /// del ámbito; vuelve al pool cuando no queda humo.</item>
    /// </list>
    /// No usa el reloj de Unity: si el reloj del ámbito deja de avanzar, el emisor pausa el VFX.
    /// </summary>
    public sealed class Ps01_ExplosionBombardeoView : CueViewBehaviour, IPooledView
    {
        public const string ExplodeEvent = "Explotar";

        public const string GlobalScaleProperty = "EscalaGlobal";
        public const string FireColorProperty = "ColorFuego";
        public const string SmokeColorProperty = "ColorHumo";
        public const string DustColorProperty = "ColorPolvo";
        public const string SparkColorProperty = "ColorChispa";
        public const string FireCountProperty = "CantidadFuego";
        public const string DustCountProperty = "CantidadPolvo";
        public const string SparkCountProperty = "CantidadChispas";
        public const string SmokeRateProperty = "TasaHumo";
        public const string SmokeLifeMinProperty = "VidaHumoMin";
        public const string SmokeLifeMaxProperty = "VidaHumoMax";
        public const string FireballCenterProperty = "CentroBola";
        public const string FireballRadiusProperty = "RadioBola";
        public const string FireSpeedProperty = "VelocidadFuego";
        public const string DustRadiusProperty = "RadioPolvo";
        public const string DustSpeedProperty = "VelocidadPolvo";
        public const string SparkVelocityMinProperty = "VelocidadChispasMin";
        public const string SparkVelocityMaxProperty = "VelocidadChispasMax";
        public const string GravityProperty = "Gravedad";
        public const string WindProperty = "Viento";
        public const string GroundHeightProperty = "AlturaSuelo";
        public const string FireScaleProperty = "EscalaFuego";
        public const string SmokeScaleProperty = "EscalaHumo";
        public const string DustScaleProperty = "EscalaPolvo";
        public const string FlashAgeProperty = "EdadDestello";
        public const string FireAgeProperty = "EdadFuego";
        public const string SmokeAgeProperty = "EdadHumo";
        public const string DustAgeProperty = "EdadPolvo";
        public const string SparkAgeProperty = "EdadChispas";

        /// <summary>Updates del emisor entre Play y el evento (el 2.º cae siempre en un cuadro posterior a la activación).</summary>
        public const int EventDelayUpdates = 2;

        private static readonly int ExplodeEventId = Shader.PropertyToID(ExplodeEvent);
        private static readonly int GlobalScaleId = Shader.PropertyToID(GlobalScaleProperty);
        private static readonly int FireColorId = Shader.PropertyToID(FireColorProperty);
        private static readonly int SmokeColorId = Shader.PropertyToID(SmokeColorProperty);
        private static readonly int DustColorId = Shader.PropertyToID(DustColorProperty);
        private static readonly int SparkColorId = Shader.PropertyToID(SparkColorProperty);
        private static readonly int FireCountId = Shader.PropertyToID(FireCountProperty);
        private static readonly int DustCountId = Shader.PropertyToID(DustCountProperty);
        private static readonly int SparkCountId = Shader.PropertyToID(SparkCountProperty);
        private static readonly int SmokeRateId = Shader.PropertyToID(SmokeRateProperty);
        private static readonly int SmokeLifeMinId = Shader.PropertyToID(SmokeLifeMinProperty);
        private static readonly int SmokeLifeMaxId = Shader.PropertyToID(SmokeLifeMaxProperty);
        private static readonly int FireballCenterId = Shader.PropertyToID(FireballCenterProperty);
        private static readonly int FireballRadiusId = Shader.PropertyToID(FireballRadiusProperty);
        private static readonly int FireSpeedId = Shader.PropertyToID(FireSpeedProperty);
        private static readonly int DustRadiusId = Shader.PropertyToID(DustRadiusProperty);
        private static readonly int DustSpeedId = Shader.PropertyToID(DustSpeedProperty);
        private static readonly int SparkVelocityMinId = Shader.PropertyToID(SparkVelocityMinProperty);
        private static readonly int SparkVelocityMaxId = Shader.PropertyToID(SparkVelocityMaxProperty);
        private static readonly int GravityId = Shader.PropertyToID(GravityProperty);
        private static readonly int WindId = Shader.PropertyToID(WindProperty);
        private static readonly int GroundHeightId = Shader.PropertyToID(GroundHeightProperty);
        private static readonly int FireScaleId = Shader.PropertyToID(FireScaleProperty);
        private static readonly int SmokeScaleId = Shader.PropertyToID(SmokeScaleProperty);
        private static readonly int DustScaleId = Shader.PropertyToID(DustScaleProperty);
        private static readonly int FlashAgeId = Shader.PropertyToID(FlashAgeProperty);
        private static readonly int FireAgeId = Shader.PropertyToID(FireAgeProperty);
        private static readonly int SmokeAgeId = Shader.PropertyToID(SmokeAgeProperty);
        private static readonly int DustAgeId = Shader.PropertyToID(DustAgeProperty);
        private static readonly int SparkAgeId = Shader.PropertyToID(SparkAgeProperty);

        [SerializeField] private Ps01_ExplosionBombardeoViewConfig config;

        [Tooltip("Sólo en el director: prefab del emisor que se alquila por cada explosión.")]
        [SerializeField] private Ps01_ExplosionBombardeoView emitterPrefab;

        [Tooltip("Sólo en el director: prefab de la luz de destello (pool aparte).")]
        [SerializeField] private ExplosionLightView lightPrefab;

        [Tooltip("Sólo en el emisor: el VisualEffect con PS-01_ExplosionBombardeo.vfx.")]
        [SerializeField] private VisualEffect effect;

        private readonly List<Ps01_ExplosionBombardeoView> _active = new List<Ps01_ExplosionBombardeoView>();
        private readonly List<ExplosionLightView> _lights = new List<ExplosionLightView>();
        private Ps01_BurstPlan _plan;
        private Vector3 _wind;
        private bool _playing;
        private bool _eventPending;
        private bool _smokeStopped;
        private int _updatesSincePlay;
        private float _startedAt;
        private float _lastClock;
        private int _stillFrames;
        private int _stillFramesToPause = 4;

        public bool IsDirector => emitterPrefab != null;

        public bool IsEmitter => emitterPrefab == null && effect != null;

        public VisualEffect Effect => effect;

        public Ps01_ExplosionBombardeoViewConfig Config => config;

        /// <summary>Emisor: entre <see cref="Play"/> y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Emisor: true si el evento Explotar todavía no salió.</summary>
        public bool IsEventPending => _eventPending;

        /// <summary>Último plan (director: el último calculado; emisor: el que reproduce).</summary>
        public Ps01_BurstPlan LastPlan => _plan;

        /// <summary>Director: último emisor alquilado (diagnóstico y tests).</summary>
        public Ps01_ExplosionBombardeoView LastEmitter { get; private set; }

        /// <summary>Director: última luz alquilada (diagnóstico y tests).</summary>
        public ExplosionLightView LastLight { get; private set; }

        /// <summary>Viento actual en m/s (lo que fija la propiedad Viento, sin la subida del humo).</summary>
        public Vector3 CurrentWind => _wind;

        public int ActiveEmitters
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Para los builders: director (con emisor y luz) o emisor (con <paramref name="visualEffect"/>).</summary>
        public void Configure(Ps01_ExplosionBombardeoViewConfig viewConfig, Ps01_ExplosionBombardeoView emitter, ExplosionLightView flashLight,
            VisualEffect visualEffect)
        {
            config = viewConfig;
            emitterPrefab = emitter;
            lightPrefab = flashLight;
            effect = visualEffect;
        }

        protected override void OnBind()
        {
            if (config != null)
            {
                _stillFramesToPause = config.StillFramesToPause;
            }

            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Ps01_ExplosionBombardeoView sin config; no va a explotar.");
                }
                else if (Context.Pools != null)
                {
                    Context.Pools.Prewarm(emitterPrefab, config.Pool);
                    if (lightPrefab != null)
                    {
                        Context.Pools.Prewarm(lightPrefab, config.LightPool);
                    }
                }

                Listen<ExplosionBurstCue>(OnExplosion);
                Listen<WindCue>(OnWind);
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                ReturnActive();
                _plan = default;   // el viento no se borra: es del ambiente, no de la explosión
                LastEmitter = null;
                LastLight = null;
                return;
            }

            StopEmitter();
        }

        protected override void OnUnbind()
        {
            if (IsDirector)
            {
                ReturnActive();
                return;
            }

            StopEmitter();
        }

        // ------------------------------------------------------------------ director

        private void OnExplosion(in ExplosionBurstCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            float ground = config.GroundFromViewHeight ? transform.position.y : cue.Position.y;
            Ps01_ExplosionBombardeoPlan.Tuning tuning = Tuning(config);
            Ps01_KindProfile profile = config.ProfileFor(cue.Kind);
            _plan = Ps01_ExplosionBombardeoPlan.Compute(cue.Position, cue.Scale, ground, in tuning,
                profile.SmokeSeconds, profile.SmokeLifetime.x, profile.SmokeLifetime.y, profile.SmokeAmount, profile.SparkAmount);

            Prune();
            Ps01_ExplosionBombardeoView emitter = Context.Pools.Rent(emitterPrefab, _plan.EmitterPosition, Quaternion.identity, config.Pool);
            if (emitter != null)
            {
                emitter.Play(in _plan, config, config.DustColorFor(cue.Surface), _wind);
                if (!_active.Contains(emitter)) { _active.Add(emitter); }   // INT-3: el pool recicla el más viejo: no contarlo dos veces
                LastEmitter = emitter;
            }

            if (lightPrefab != null)
            {
                Vector3 lightPosition = _plan.EmitterPosition + _plan.FireballCenter;
                ExplosionLightView flash = Context.Pools.Rent(lightPrefab, lightPosition, Quaternion.identity, config.LightPool);
                if (flash != null)
                {
                    float s = _plan.Scale;
                    flash.Flash(config.LightIntensity * s, config.LightRange * Mathf.Sqrt(s), config.LightColor, config.LightSeconds);
                    if (!_lights.Contains(flash)) { _lights.Add(flash); }   // INT-3: el pool recicla el más viejo: no contarlo dos veces
                    LastLight = flash;
                }
            }
        }

        private void OnWind(in WindCue cue)
        {
            if (config == null)
            {
                return;
            }

            _wind = Ps01_ExplosionBombardeoPlan.WindVector(cue.Direction, cue.Strength01, cue.Gust01, config.WindSpeedMax);
            Prune();
            for (int i = 0; i < _active.Count; i++)
            {
                _active[i].SetWind(_wind);
            }
        }

        private void Prune()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] == null || !_active[i].IsPlaying)
                {
                    _active.RemoveAt(i);
                }
            }

            for (int i = _lights.Count - 1; i >= 0; i--)
            {
                if (_lights[i] == null || !_lights[i].IsActive)
                {
                    _lights.RemoveAt(i);
                }
            }
        }

        private void ReturnActive()
        {
            if (Context.Pools != null)
            {
                for (int i = _active.Count - 1; i >= 0; i--)
                {
                    if (_active[i] != null)
                    {
                        Context.Pools.Return(_active[i]);
                    }
                }

                for (int i = _lights.Count - 1; i >= 0; i--)
                {
                    if (_lights[i] != null)
                    {
                        Context.Pools.Return(_lights[i]);
                    }
                }
            }

            _active.Clear();
            _lights.Clear();
        }

        /// <summary>Convierte la config en los parámetros del cálculo (sin Unity: lo usan los tests).</summary>
        public static Ps01_ExplosionBombardeoPlan.Tuning Tuning(Ps01_ExplosionBombardeoViewConfig source)
        {
            return new Ps01_ExplosionBombardeoPlan.Tuning
            {
                FireCount = source.FireCount,
                DustCount = source.DustCount,
                SparkCount = source.SparkCount,
                SmokeRate = source.SmokeRate,
                FireballHeight = source.FireballHeight,
                FireballRadius = source.FireballRadius,
                FireSpeed = source.FireSpeed,
                DustRadius = source.DustRadius,
                DustSpeed = source.DustSpeed,
                SparkSpeedMin = source.SparkSpeedMin,
                SparkSpeedMax = source.SparkSpeedMax,
                Gravity = source.Gravity,
                SmokeBuoyancy = source.SmokeBuoyancy,
                FlashSeconds = source.FlashSeconds,
                FireSeconds = source.FireSeconds,
                DustSeconds = source.DustSeconds,
                SparkSeconds = source.SparkSeconds,
            };
        }

        // ------------------------------------------------------------------ emisor

        /// <summary>Emisor: fija las propiedades del VFX con el plan; el evento sale en el 2.º Update.</summary>
        public void Play(in Ps01_BurstPlan plan, Ps01_ExplosionBombardeoViewConfig viewConfig, Color dustColor, Vector3 wind)
        {
            _plan = plan;
            _wind = wind;
            _playing = true;
            _eventPending = true;
            _smokeStopped = false;
            _updatesSincePlay = 0;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _lastClock = _startedAt;
            _stillFrames = 0;
            if (viewConfig != null)
            {
                _stillFramesToPause = viewConfig.StillFramesToPause;
            }

            if (effect == null)
            {
                return;
            }

            Color fire = viewConfig != null ? viewConfig.FireColor * viewConfig.FireIntensity : new Color(1f, 0.78f, 0.5f, 1f);
            fire.a = 1f;
            // Ola 5 (L27): un Vector4 llega al VFX tal cual y el shader lo toma como lineal; SmokeColor es el color que se ve.
            Color smoke = Ps01_ExplosionBombardeoPlan.ToLinear(viewConfig != null ? viewConfig.SmokeColor : new Color(0.16f, 0.15f, 0.14f, 0.85f));
            Color spark = viewConfig != null ? viewConfig.SparkColor : new Color(1.2f, 0.7f, 0.25f, 1f);

            effect.pause = false;
            effect.SetFloat(GlobalScaleId, plan.Scale);
            effect.SetVector4(FireColorId, fire);
            effect.SetVector4(SmokeColorId, smoke);
            effect.SetVector4(DustColorId, dustColor);
            effect.SetVector4(SparkColorId, spark);
            effect.SetFloat(FireCountId, plan.FireCount);
            effect.SetFloat(DustCountId, plan.DustCount);
            effect.SetFloat(SparkCountId, plan.SparkCount);
            effect.SetFloat(SmokeRateId, 0f);
            effect.SetFloat(SmokeLifeMinId, plan.SmokeLifeMin);
            effect.SetFloat(SmokeLifeMaxId, plan.SmokeLifeMax);
            effect.SetVector3(FireballCenterId, plan.FireballCenter);
            effect.SetFloat(FireballRadiusId, plan.FireballRadius);
            effect.SetFloat(FireSpeedId, plan.FireSpeed);
            effect.SetFloat(DustRadiusId, plan.DustRadius);
            effect.SetFloat(DustSpeedId, plan.DustSpeed);
            effect.SetVector3(SparkVelocityMinId, plan.SparkVelocityMin);
            effect.SetVector3(SparkVelocityMaxId, plan.SparkVelocityMax);
            effect.SetVector3(GravityId, plan.GravityVector);
            effect.SetFloat(GroundHeightId, plan.GroundHeight);
            ApplyWind();
            ApplyTimeline(0f);
        }

        /// <summary>Emisor: nuevo viento (m/s) mientras sigue el humo.</summary>
        public void SetWind(Vector3 wind)
        {
            _wind = wind;
            if (_playing)
            {
                ApplyWind();
            }
        }

        private void ApplyWind()
        {
            if (effect != null)
            {
                effect.SetVector3(WindId, Ps01_ExplosionBombardeoPlan.SmokeForce(_wind, _plan.Buoyancy));
            }
        }

        private void ApplyTimeline(float t)
        {
            Ps01_Timeline frame = Ps01_ExplosionBombardeoPlan.Evaluate(in _plan, t);
            effect.SetFloat(FlashAgeId, frame.FlashAge);
            effect.SetFloat(FireAgeId, frame.FireAge);
            effect.SetFloat(SmokeAgeId, frame.SmokeShaderAge);   // ola 5: la edad que ve VFX_Humo (sostenida), no la lineal
            effect.SetFloat(DustAgeId, frame.DustAge);
            effect.SetFloat(SparkAgeId, frame.SparkAge);
            effect.SetVector3(FireScaleId, frame.FireScale);
            effect.SetVector3(SmokeScaleId, frame.SmokeScale);
            effect.SetVector3(DustScaleId, frame.DustScale);
        }

        private void Update()
        {
            if (!IsBound || !_playing || effect == null)
            {
                return;
            }

            if (_eventPending)
            {
                if (++_updatesSincePlay < EventDelayUpdates)
                {
                    return;
                }

                _eventPending = false;
                effect.SetFloat(SmokeRateId, _plan.SmokeRate);
                effect.SendEvent(ExplodeEventId);
            }

            float now = Context.Clock.Time;
            float t = now - _startedAt;
            if (!_smokeStopped && t >= _plan.SmokeSeconds)
            {
                _smokeStopped = true;
                effect.SetFloat(SmokeRateId, 0f);
            }

            ApplyTimeline(t);

            // INT-3: el VFX avanza con el reloj del ámbito (en batch un cuadro dura ~0,2 ms reales y el VFX no
            // simulaba nada; ver VfxClockStep). Con el reloj quieto queda en pausa, como antes.
            float delta = now - _lastClock;
            _lastClock = now;
            _stillFrames = delta > 0f ? 0 : _stillFrames + 1;
            VfxClockStep.Advance(effect, delta);
        }

        private void StopEmitter()
        {
            _playing = false;
            _eventPending = false;
            _smokeStopped = true;
            if (effect != null)
            {
                effect.SetFloat(SmokeRateId, 0f);
                if (effect.isActiveAndEnabled)
                {
                    effect.pause = false;
                    effect.Reinit();
                }
            }
        }

        public void OnRent()
        {
            _playing = false;
            _eventPending = false;
            _stillFrames = 0;
            if (effect != null)
            {
                effect.pause = false;
                effect.SetFloat(SmokeRateId, 0f);
            }
        }

        public bool IsFinished
        {
            get
            {
                if (!_playing || !IsBound)
                {
                    return true;
                }

                return Context.Clock.Time - _startedAt >= _plan.FinishSeconds;
            }
        }

        public void OnReturn()
        {
            StopEmitter();
        }
    }

    /// <summary>Lo que el director le pasa a un emisor de PS-01 (todo en el espacio local del emisor, salvo la posición).</summary>
    public readonly struct Ps01_BurstPlan
    {
        public readonly Vector3 EmitterPosition;
        public readonly float Scale;
        public readonly float GroundHeight;
        public readonly int FireCount;
        public readonly int DustCount;
        public readonly int SparkCount;
        public readonly float SmokeRate;
        public readonly float SmokeSeconds;
        public readonly float SmokeLifeMin;
        public readonly float SmokeLifeMax;
        public readonly Vector3 FireballCenter;
        public readonly float FireballRadius;
        public readonly float FireSpeed;
        public readonly float DustRadius;
        public readonly float DustSpeed;
        public readonly Vector3 SparkVelocityMin;
        public readonly Vector3 SparkVelocityMax;
        public readonly Vector3 GravityVector;
        public readonly float Buoyancy;
        public readonly float FlashSeconds;
        public readonly float FireSeconds;
        public readonly float DustSeconds;
        public readonly float SparkSeconds;
        public readonly float FinishSeconds;

        public Ps01_BurstPlan(Vector3 emitterPosition, float scale, float groundHeight, int fireCount, int dustCount, int sparkCount,
            float smokeRate, float smokeSeconds, float smokeLifeMin, float smokeLifeMax, Vector3 fireballCenter, float fireballRadius,
            float fireSpeed, float dustRadius, float dustSpeed, Vector3 sparkVelocityMin, Vector3 sparkVelocityMax, Vector3 gravityVector,
            float buoyancy, float flashSeconds, float fireSeconds, float dustSeconds, float sparkSeconds, float finishSeconds)
        {
            EmitterPosition = emitterPosition;
            Scale = scale;
            GroundHeight = groundHeight;
            FireCount = fireCount;
            DustCount = dustCount;
            SparkCount = sparkCount;
            SmokeRate = smokeRate;
            SmokeSeconds = smokeSeconds;
            SmokeLifeMin = smokeLifeMin;
            SmokeLifeMax = smokeLifeMax;
            FireballCenter = fireballCenter;
            FireballRadius = fireballRadius;
            FireSpeed = fireSpeed;
            DustRadius = dustRadius;
            DustSpeed = dustSpeed;
            SparkVelocityMin = sparkVelocityMin;
            SparkVelocityMax = sparkVelocityMax;
            GravityVector = gravityVector;
            Buoyancy = buoyancy;
            FlashSeconds = flashSeconds;
            FireSeconds = fireSeconds;
            DustSeconds = dustSeconds;
            SparkSeconds = sparkSeconds;
            FinishSeconds = finishSeconds;
        }
    }

    /// <summary>Edades (0..1) y escalas de cada sistema en un instante de la explosión.</summary>
    public readonly struct Ps01_Timeline
    {
        public readonly float FlashAge;
        public readonly float FireAge;

        /// <summary>Edad lineal de la columna (tiempo / (Duracion Humo + vida máxima)): hace crecer EscalaHumo.</summary>
        public readonly float SmokeAge;
        public readonly float DustAge;
        public readonly float SparkAge;
        public readonly Vector3 FireScale;
        public readonly Vector3 SmokeScale;
        public readonly Vector3 DustScale;

        /// <summary>
        /// Ola 5: la edad que recibe EdadHumo (VFX_Humo aclara y erosiona con ella), sostenida baja mientras la columna se
        /// alimenta y ninguna bocanada murió (<see cref="Ps01_ExplosionBombardeoPlan.SmokeShaderAge"/>).
        /// </summary>
        public readonly float SmokeShaderAge;

        public Ps01_Timeline(float flashAge, float fireAge, float smokeAge, float dustAge, float sparkAge, Vector3 fireScale,
            Vector3 smokeScale, Vector3 dustScale, float smokeShaderAge)
        {
            FlashAge = flashAge;
            FireAge = fireAge;
            SmokeAge = smokeAge;
            DustAge = dustAge;
            SparkAge = sparkAge;
            FireScale = fireScale;
            SmokeScale = smokeScale;
            DustScale = dustScale;
            SmokeShaderAge = smokeShaderAge;
        }
    }

    /// <summary>
    /// Cálculo puro de una explosión de PS-01 (sin llamadas nativas de Unity: lo prueban los tests sin el Editor). Las
    /// cantidades y medidas de la config son para escala 1; la escala del cue las multiplica (las cantidades, con tope
    /// para que entren 6 explosiones superpuestas en las capacidades del grafo).
    /// </summary>
    public static class Ps01_ExplosionBombardeoPlan
    {
        /// <summary>
        /// Capacidades de los sistemas del grafo (destello, fuego, humo, polvo, chispas). INT-4: fuego 128 -> 256 (la
        /// bola compacta usa 24 partículas por evento a escala 1; con 6 explosiones superpuestas el tope es 42 por evento).
        /// </summary>
        public const int FlashCapacity = 8;
        public const int FireCapacity = 256;
        public const int SmokeCapacity = 512;
        public const int DustCapacity = 256;
        public const int SparkCapacity = 512;

        /// <summary>Explosiones superpuestas que tienen que entrar en las capacidades (ficha: 6).</summary>
        public const int OverlappingBursts = 6;

        /// <summary>Escala mínima aceptada (una escala 0 o negativa del cue se lleva a esto).</summary>
        public const float MinScale = 0.05f;

        /// <summary>INT-4: flotación de la bola de fuego (m/s², hacia arriba; bloque Gravity del sistema de fuego).</summary>
        public const float FireBuoyancy = 2.4f;

        /// <summary>INT-4: arrastre de la bola de fuego (la ficha decía 2; con 3,5 queda compacta).</summary>
        public const float FireDrag = 3.5f;

        /// <summary>
        /// Ola 5: edad que ve el shader del humo mientras la columna se alimenta y todavía no murió ninguna bocanada
        /// (<see cref="SmokeShaderAge"/>). VFX_Humo aclara el color hacia gris 0,7 y erosiona el alfa con la edad de la
        /// instancia: con la edad lineal la columna salía gris clara y comida a los 2-3 s.
        /// </summary>
        public const float SmokeHoldAge = 0.15f;

        [System.Serializable]
        public struct Tuning
        {
            public int FireCount;
            public int DustCount;
            public int SparkCount;
            public float SmokeRate;
            public float FireballHeight;
            public float FireballRadius;
            public float FireSpeed;
            public float DustRadius;
            public float DustSpeed;
            public float SparkSpeedMin;
            public float SparkSpeedMax;
            public float Gravity;
            public float SmokeBuoyancy;
            public float FlashSeconds;
            public float FireSeconds;
            public float DustSeconds;
            public float SparkSeconds;

            /// <summary>Los mismos valores que la config por defecto.</summary>
            public static Tuning CreateDefault()
            {
                return new Tuning
                {
                    FireCount = 24,
                    DustCount = 24,
                    SparkCount = 40,
                    SmokeRate = 40f,
                    FireballHeight = 0.5f,
                    FireballRadius = 0.5f,
                    FireSpeed = 2.8f,
                    DustRadius = 0.35f,
                    DustSpeed = 8f,
                    SparkSpeedMin = 8f,
                    SparkSpeedMax = 20f,
                    Gravity = 9.81f,
                    SmokeBuoyancy = 2f,
                    FlashSeconds = 0.12f,
                    FireSeconds = 1f,
                    DustSeconds = 2.5f,
                    SparkSeconds = 1.6f,
                };
            }
        }

        /// <summary>Cantidad por explosión con tope de capacidad / 6.</summary>
        public static int CountFor(int baseCount, float scale, float amount, int capacity)
        {
            float raw = baseCount * Positive(scale) * Positive(amount);
            int cap = capacity / OverlappingBursts;
            int count = Mathf.RoundToInt(raw);
            return count < 0 ? 0 : (count > cap ? cap : count);
        }

        /// <summary>Viento en m/s: dirección normalizada x fuerza x velocidad máxima, con la ráfaga sumando hasta 50 %.</summary>
        public static Vector3 WindVector(Vector3 direction, float strength01, float gust01, float maxSpeed)
        {
            float sq = direction.x * direction.x + direction.y * direction.y + direction.z * direction.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return Vector3.zero;
            }

            float speed = Saturate(strength01) * Positive(maxSpeed) * (1f + 0.5f * Saturate(gust01));
            float k = speed / Mathf.Sqrt(sq);
            return new Vector3(direction.x * k, direction.y * k, direction.z * k);
        }

        /// <summary>Fuerza sobre el humo (propiedad Viento): el viento más la subida.</summary>
        public static Vector3 SmokeForce(Vector3 wind, float buoyancy)
        {
            return new Vector3(wind.x, wind.y + Positive(buoyancy), wind.z);
        }

        public static Ps01_BurstPlan Compute(Vector3 position, float scale, float groundHeight, in Tuning tuning, float smokeSeconds,
            float smokeLifeMin, float smokeLifeMax, float smokeAmount, float sparkAmount)
        {
            float s = scale > MinScale && !float.IsInfinity(scale) ? scale : MinScale;
            float root = Mathf.Sqrt(s);
            float ground = groundHeight - position.y;
            if (!(ground < 0f))
            {
                ground = 0f;   // el suelo nunca queda por encima del punto de la explosión
            }

            float lifeMin = Mathf.Max(0.1f, Mathf.Min(smokeLifeMin, smokeLifeMax));
            float lifeMax = Mathf.Max(lifeMin, Mathf.Max(smokeLifeMin, smokeLifeMax));
            float smokeTime = Positive(smokeSeconds);
            float smokeRate = Positive(tuning.SmokeRate) * Mathf.Clamp(smokeAmount, 0f, 2f) * Mathf.Min(1.5f, s);
            // La columna nunca puede pasar su parte de la capacidad del humo: vivas a la vez = tasa x min(duración, vida máxima).
            float maxRate = SmokeCapacity / (float)OverlappingBursts / Mathf.Max(0.1f, Mathf.Min(smokeTime, lifeMax));
            if (smokeRate > maxRate && smokeTime > 0f)
            {
                smokeRate = maxRate;
            }

            float sparkMax = Positive(tuning.SparkSpeedMax) * root;
            float sparkMin = Mathf.Min(Positive(tuning.SparkSpeedMin), Positive(tuning.SparkSpeedMax)) * root;
            float lateral = sparkMax * 0.6f;
            var sparkVelocityMin = new Vector3(-lateral, sparkMin * 0.5f, -lateral);
            var sparkVelocityMax = new Vector3(lateral, sparkMax, lateral);

            float flash = Mathf.Max(0.02f, tuning.FlashSeconds);
            float fire = Mathf.Max(0.1f, tuning.FireSeconds);
            float dust = Mathf.Max(0.1f, tuning.DustSeconds);
            float spark = Mathf.Max(0.1f, tuning.SparkSeconds);
            float finish = Mathf.Max(Mathf.Max(smokeTime + lifeMax, dust), Mathf.Max(fire, spark)) + 0.3f;

            return new Ps01_BurstPlan(
                position,
                s,
                ground,
                CountFor(tuning.FireCount, s, 1f, FireCapacity),
                CountFor(tuning.DustCount, s, 1f, DustCapacity),
                CountFor(tuning.SparkCount, s, sparkAmount, SparkCapacity),
                smokeRate,
                smokeTime,
                lifeMin,
                lifeMax,
                new Vector3(0f, Positive(tuning.FireballHeight) * s, 0f),
                Positive(tuning.FireballRadius) * s,
                Positive(tuning.FireSpeed) * s,
                Positive(tuning.DustRadius) * s,
                Positive(tuning.DustSpeed) * root,
                sparkVelocityMin,
                sparkVelocityMax,
                new Vector3(0f, -Positive(tuning.Gravity), 0f),
                Positive(tuning.SmokeBuoyancy),
                flash,
                fire,
                dust,
                spark,
                finish);
        }

        /// <summary>Edades y escalas a los <paramref name="t"/> segundos del evento.</summary>
        public static Ps01_Timeline Evaluate(in Ps01_BurstPlan plan, float t)
        {
            float time = t > 0f ? t : 0f;
            float s = plan.Scale > 0f ? plan.Scale : MinScale;
            float fireAge = Saturate(time / Mathf.Max(0.01f, plan.FireSeconds));
            float smokeTotal = Mathf.Max(0.01f, plan.SmokeSeconds + plan.SmokeLifeMax);
            float smokeAge = Saturate(time / smokeTotal);
            float dustAge = Saturate(time / Mathf.Max(0.01f, plan.DustSeconds));
            float fire = s * (0.7f + 0.9f * fireAge);   // INT-4: la bola nace más grande (0,7) y llega igual a 1,6
            float smoke = s * (0.6f + 1.4f * smokeAge);
            float dust = s * (0.7f + 1.1f * dustAge);
            return new Ps01_Timeline(
                Saturate(time / Mathf.Max(0.01f, plan.FlashSeconds)),
                fireAge,
                smokeAge,
                dustAge,
                Saturate(time / Mathf.Max(0.01f, plan.SparkSeconds)),
                new Vector3(fire, fire, fire),
                new Vector3(smoke, smoke, smoke),
                new Vector3(dust, dust, dust),
                SmokeShaderAge(time, plan.SmokeSeconds, plan.SmokeLifeMin, plan.SmokeLifeMax));
        }

        /// <summary>
        /// Ola 5 · Edad del humo para VFX_Humo (EdadHumo, una por instancia). Sube de 0 a <see cref="SmokeHoldAge"/> hasta
        /// el último de dos instantes: el fin de la emisión y la primera muerte posible (vida mínima); mientras tanto la
        /// columna se alimenta o está entera y queda oscura y densa. Después sube en línea recta hasta 1 cuando muere la
        /// última bocanada (Duracion Humo + vida máxima): se aclara y se deshace. Cada partícula, además, se achica al final
        /// de su propia vida en el grafo, así las que mueren antes no desaparecen de golpe.
        /// </summary>
        public static float SmokeShaderAge(float t, float smokeSeconds, float lifeMin, float lifeMax)
        {
            float time = t > 0f ? t : 0f;
            float emission = Positive(smokeSeconds);
            float shortest = Positive(lifeMin);
            float longest = Mathf.Max(shortest, Positive(lifeMax));
            float hold = Mathf.Max(emission, shortest);
            float end = emission + longest;
            if (time <= hold)
            {
                return hold > 0f ? SmokeHoldAge * time / hold : SmokeHoldAge;
            }

            float span = end - hold;
            float ramp = span > 1e-5f ? Saturate((time - hold) / span) : 1f;
            return ramp < 1f ? SmokeHoldAge + (1f - SmokeHoldAge) * ramp : 1f;
        }

        /// <summary>sRGB -> lineal por canal (fórmula estándar, sin llamadas nativas); el alfa no cambia (L27).</summary>
        public static Color ToLinear(Color c)
        {
            return new Color(ChannelToLinear(c.r), ChannelToLinear(c.g), ChannelToLinear(c.b), c.a);
        }

        private static float ChannelToLinear(float value)
        {
            if (!(value > 0f))
            {
                return 0f;
            }

            return value <= 0.04045f ? value / 12.92f : (float)System.Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        private static float Positive(float value)
        {
            return value > 0f && !float.IsInfinity(value) ? value : 0f;
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
