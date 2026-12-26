// VFXFinal · A6 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista de la salpicadura de sangre (PS-04). La misma clase cumple dos papeles (la rebanada no tiene archivos
    /// extra en el anexo C 6.2):
    /// <list type="bullet">
    /// <item><b>Director</b> (<c>Prefabs/Views/Ps04_SalpicaduraSangreView.prefab</c>, con <c>emitterPrefab</c>): escucha
    /// <see cref="BloodSplatterCue"/>, calcula el plan de la salpicadura (<see cref="Ps04_SalpicaduraSangrePlan"/>) y
    /// alquila del pool del ámbito un emisor en el suelo, debajo del punto del cue.</item>
    /// <item><b>Emisor</b> (<c>Prefabs/Views/Ps04_SalpicaduraSangre_Emisor.prefab</c>, con <c>effect</c>): una instancia del
    /// VFX <c>VFXGraphs/PS-04_SalpicaduraSangre.vfx</c>. Recibe el plan, fija las propiedades expuestas, envía el evento
    /// <c>Salpicar</c> y, al cumplirse el tiempo de vuelo, <c>Manchar</c>; anima la edad de la bruma y de las manchas con
    /// el reloj del ámbito y vuelve al pool cuando terminó.</item>
    /// </list>
    /// Los sistemas del VFX están en espacio local y el emisor se alquila sin rotación: local = mundo desplazado, la
    /// gravedad apunta hacia abajo y el plano del piso es y = 0 del emisor. No usa el reloj de Unity: si el reloj del
    /// ámbito deja de avanzar (pausa, estación dormida) el VFX se pausa.
    /// </summary>
    public sealed class Ps04_SalpicaduraSangreView : CueViewBehaviour, IPooledView
    {
        /// <summary>Evento del VFX: ráfaga de gotas y bruma.</summary>
        public const string SplashEvent = "Salpicar";

        /// <summary>Evento del VFX: aparecen las manchas en el piso.</summary>
        public const string StainEvent = "Manchar";

        public const string BloodColorProperty = "ColorSangre";
        public const string MistColorProperty = "ColorBruma";
        public const string DropCountProperty = "CantidadGotas";
        public const string MistCountProperty = "CantidadBruma";
        public const string StainCountProperty = "CantidadManchas";
        public const string OriginProperty = "OrigenGotas";
        public const string VelocityMinProperty = "VelocidadMin";
        public const string VelocityMaxProperty = "VelocidadMax";
        public const string GravityProperty = "Gravedad";
        public const string GroundProperty = "PuntoSuelo";
        public const string StainCenterProperty = "CentroManchas";
        public const string StainScaleProperty = "EscalaManchas";
        public const string StainSecondsProperty = "DuracionManchas";
        public const string MistAgeProperty = "EdadBruma";
        public const string StainAgeProperty = "EdadManchas";

        private static readonly int SplashEventId = Shader.PropertyToID(SplashEvent);
        private static readonly int StainEventId = Shader.PropertyToID(StainEvent);
        private static readonly int BloodColorId = Shader.PropertyToID(BloodColorProperty);
        private static readonly int MistColorId = Shader.PropertyToID(MistColorProperty);
        private static readonly int DropCountId = Shader.PropertyToID(DropCountProperty);
        private static readonly int MistCountId = Shader.PropertyToID(MistCountProperty);
        private static readonly int StainCountId = Shader.PropertyToID(StainCountProperty);
        private static readonly int OriginId = Shader.PropertyToID(OriginProperty);
        private static readonly int VelocityMinId = Shader.PropertyToID(VelocityMinProperty);
        private static readonly int VelocityMaxId = Shader.PropertyToID(VelocityMaxProperty);
        private static readonly int GravityId = Shader.PropertyToID(GravityProperty);
        private static readonly int GroundId = Shader.PropertyToID(GroundProperty);
        private static readonly int StainCenterId = Shader.PropertyToID(StainCenterProperty);
        private static readonly int StainScaleId = Shader.PropertyToID(StainScaleProperty);
        private static readonly int StainSecondsId = Shader.PropertyToID(StainSecondsProperty);
        private static readonly int MistAgeId = Shader.PropertyToID(MistAgeProperty);
        private static readonly int StainAgeId = Shader.PropertyToID(StainAgeProperty);

        [SerializeField] private Ps04_SalpicaduraSangreViewConfig config;

        [Tooltip("Sólo en el director: prefab del emisor que se alquila por cada salpicadura.")]
        [SerializeField] private Ps04_SalpicaduraSangreView emitterPrefab;

        [Tooltip("Sólo en el emisor: el VisualEffect con PS-04_SalpicaduraSangre.vfx.")]
        [SerializeField] private VisualEffect effect;

        /// <summary>Updates del emisor entre Play y el evento Salpicar (el 2.º cae siempre en un cuadro posterior a la activación).</summary>
        public const int SplashDelayUpdates = 2;

        private readonly List<Ps04_SalpicaduraSangreView> _active = new List<Ps04_SalpicaduraSangreView>();
        private Ps04_SplatterPlan _plan;
        private bool _playing;
        private bool _stainsSent;
        private bool _splashPending;
        private int _updatesSincePlay;
        private float _startedAt;
        private float _lastClock;
        private int _stillFrames;
        private float _mistSeconds = 0.35f;
        private int _stillFramesToPause = 4;

        /// <summary>true si esta instancia es el director (escucha el cue y alquila emisores).</summary>
        public bool IsDirector => emitterPrefab != null;

        /// <summary>true si esta instancia es un emisor de pool (tiene el VisualEffect).</summary>
        public bool IsEmitter => emitterPrefab == null && effect != null;

        /// <summary>El VisualEffect del emisor (null en el director).</summary>
        public VisualEffect Effect => effect;

        /// <summary>Emisor: true entre <see cref="Play"/> y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Director: emisores alquilados que todavía no terminaron.</summary>
        public int ActiveEmitters
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Director: el último emisor alquilado (puede haber vuelto ya al pool; diagnóstico y tests).</summary>
        public Ps04_SalpicaduraSangreView LastEmitter { get; private set; }

        /// <summary>Emisor: true si el evento Salpicar todavía no salió (espera un cuadro tras la activación).</summary>
        public bool IsSplashPending => _splashPending;

        /// <summary>Último plan (director: el último calculado; emisor: el que está reproduciendo).</summary>
        public Ps04_SplatterPlan LastPlan => _plan;

        public Ps04_SalpicaduraSangreViewConfig Config => config;

        /// <summary>Para los builders: director (con <paramref name="emitter"/>) o emisor (con <paramref name="visualEffect"/>).</summary>
        public void Configure(Ps04_SalpicaduraSangreViewConfig viewConfig, Ps04_SalpicaduraSangreView emitter, VisualEffect visualEffect)
        {
            config = viewConfig;
            emitterPrefab = emitter;
            effect = visualEffect;
        }

        protected override void OnBind()
        {
            if (config != null)
            {
                _mistSeconds = config.MistSeconds;
                _stillFramesToPause = config.StillFramesToPause;
            }

            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Ps04_SalpicaduraSangreView sin config; no va a salpicar.");
                }
                else if (Context.Pools != null)
                {
                    WarnIfPoolInvalid();
                    Context.Pools.Prewarm(emitterPrefab, config.Pool);
                }

                Listen<BloodSplatterCue>(OnSplatter);
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                for (int i = _active.Count - 1; i >= 0; i--)
                {
                    Ps04_SalpicaduraSangreView emitter = _active[i];
                    if (emitter != null && Context.Pools != null)
                    {
                        Context.Pools.Return(emitter);
                    }
                }

                _active.Clear();
                _plan = default;
                LastEmitter = null;
                return;
            }

            StopEmitter();
        }

        protected override void OnUnbind()
        {
            // Context sigue disponible acá: los emisores alquilados vuelven al pool (no quedan salpicaduras huérfanas).
            if (IsDirector && Context.Pools != null)
            {
                for (int i = _active.Count - 1; i >= 0; i--)
                {
                    if (_active[i] != null)
                    {
                        Context.Pools.Return(_active[i]);
                    }
                }
            }

            _active.Clear();
            if (!IsDirector)
            {
                StopEmitter();
            }
        }

        // ------------------------------------------------------------------ director

        private void OnSplatter(in BloodSplatterCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            float ground = GroundHeight(cue.Position);
            _plan = Ps04_SalpicaduraSangrePlan.Compute(cue.Position, cue.Direction, cue.Amount01, ground, Tuning(config));
            Prune();
            Ps04_SalpicaduraSangreView emitter = Context.Pools.Rent(emitterPrefab, _plan.EmitterPosition, Quaternion.identity, config.Pool);
            if (emitter == null)
            {
                return;   // pool lleno con DropNew: se ignora esta salpicadura
            }

            emitter.Play(in _plan, config);
            _active.Add(emitter);
            LastEmitter = emitter;
        }

        private const float RayStartLift = 0.2f;
        private const float RayDistance = 8f;
        private const float FallbackDrop = 1.2f;
        private readonly RaycastHit[] _groundHits = new RaycastHit[16];

        private float GroundHeight(Vector3 point)
        {
            switch (config.GroundHeightMode)
            {
                case Ps04_GroundHeightMode.Fixed:
                    return config.FixedGroundHeight;
                case Ps04_GroundHeightMode.Raycast:
                    int count = Physics.RaycastNonAlloc(point + Vector3.up * RayStartLift, Vector3.down, _groundHits, RayDistance,
                        ~0, QueryTriggerInteraction.Ignore);
                    float best = float.NegativeInfinity;
                    for (int i = 0; i < count; i++)
                    {
                        Collider hit = _groundHits[i].collider;
                        // Los cuerpos (el herido u otros soldados) no son piso.
                        if (hit.attachedRigidbody != null || hit.GetComponentInParent<CharacterController>() != null
                            || _groundHits[i].normal.y < 0.7f)
                        {
                            continue;
                        }

                        best = Mathf.Max(best, _groundHits[i].point.y);
                    }

                    return float.IsNegativeInfinity(best) ? point.y - FallbackDrop : best;
                default:
                    return transform.position.y;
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
        }

        private void WarnIfPoolInvalid()
        {
            if (config.Pool.Max <= 0)
            {
                Context.Log.Warn(name + ": el pool de emisores de PS-04 tiene Max <= 0; revisar la config.");
            }
        }

        /// <summary>Convierte la config en los parámetros del cálculo (sin Unity: lo usan los tests).</summary>
        public static Ps04_SalpicaduraSangrePlan.Tuning Tuning(Ps04_SalpicaduraSangreViewConfig source)
        {
            return new Ps04_SalpicaduraSangrePlan.Tuning
            {
                DropsMin = source.DropsMin,
                DropsMax = source.DropsMax,
                MistCount = source.MistCount,
                StainsMin = source.StainsMin,
                StainsMax = source.StainsMax,
                SpeedMin = source.SpeedMin,
                SpeedMax = source.SpeedMax,
                SpreadDegrees = source.SpreadDegrees,
                Gravity = source.Gravity,
                DropLifetimeMax = source.DropLifetimeMax,
                MistSeconds = source.MistSeconds,
                StainSeconds = source.StainSeconds,
                StainDelayMin = source.StainDelayRange.x,
                StainDelayMax = source.StainDelayRange.y,
                StainLift = source.StainLift,
            };
        }

        // ------------------------------------------------------------------ emisor

        /// <summary>Emisor: fija las propiedades del VFX con el plan y suelta la ráfaga.</summary>
        public void Play(in Ps04_SplatterPlan plan, Ps04_SalpicaduraSangreViewConfig viewConfig)
        {
            _plan = plan;
            _playing = true;
            _stainsSent = false;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _lastClock = _startedAt;
            _stillFrames = 0;
            if (viewConfig != null)
            {
                _mistSeconds = viewConfig.MistSeconds;
                _stillFramesToPause = viewConfig.StillFramesToPause;
            }

            if (effect == null)
            {
                return;
            }

            Color blood = viewConfig != null ? viewConfig.BloodColor : new Color(0.32f, 0.015f, 0.02f, 1f);
            Color mist = viewConfig != null ? viewConfig.MistColor : new Color(0.38f, 0.03f, 0.03f, 0.45f);
            effect.pause = false;
            effect.SetVector4(BloodColorId, blood);
            effect.SetVector4(MistColorId, mist);
            effect.SetFloat(DropCountId, plan.Drops);
            effect.SetFloat(MistCountId, plan.Mist);
            effect.SetFloat(StainCountId, plan.Stains);
            effect.SetVector3(OriginId, plan.Origin);
            effect.SetVector3(VelocityMinId, plan.VelocityMin);
            effect.SetVector3(VelocityMaxId, plan.VelocityMax);
            effect.SetVector3(GravityId, plan.GravityVector);
            effect.SetVector3(GroundId, Vector3.zero);
            effect.SetVector3(StainCenterId, plan.StainCenter);
            effect.SetVector3(StainScaleId, plan.StainScale);
            effect.SetFloat(StainSecondsId, plan.StainSeconds + 0.2f);
            effect.SetFloat(MistAgeId, 0f);
            effect.SetFloat(StainAgeId, 0f);

            // El emisor recién sale del pool (se activó en este mismo cuadro): un evento enviado ahora se pierde. Se
            // envía en el segundo Update, que siempre cae en un cuadro posterior a la activación.
            _splashPending = true;
            _updatesSincePlay = 0;
        }

        private void Update()
        {
            if (!IsBound || !_playing || effect == null)
            {
                return;
            }

            if (_splashPending)
            {
                if (++_updatesSincePlay < SplashDelayUpdates)
                {
                    return;
                }

                _splashPending = false;
                effect.SendEvent(SplashEventId);
            }

            float now = Context.Clock.Time;
            float t = now - _startedAt;
            if (!_stainsSent && t >= _plan.StainDelay)
            {
                _stainsSent = true;
                effect.SendEvent(StainEventId);
            }

            effect.SetFloat(MistAgeId, Mathf.Clamp01(t / Mathf.Max(0.01f, _mistSeconds)));
            float stainAge = _stainsSent ? (t - _plan.StainDelay) / Mathf.Max(0.01f, _plan.StainSeconds) : 0f;
            effect.SetFloat(StainAgeId, Mathf.Clamp01(stainAge));

            // INT-3: el VFX avanza con el reloj del ámbito (en batch el tiempo real de un cuadro es ~0,2 ms y el VFX
            // no simulaba nada). Con el reloj quieto queda en pausa, como antes.
            float delta = now - _lastClock;
            _lastClock = now;
            _stillFrames = delta > 0f ? 0 : _stillFrames + 1;
            VfxClockStep.Advance(effect, delta);
        }

        private void StopEmitter()
        {
            _playing = false;
            _stainsSent = false;
            _splashPending = false;
            if (effect != null && effect.isActiveAndEnabled)
            {
                effect.pause = false;
                effect.Reinit();
            }
        }

        public void OnRent()
        {
            _playing = false;
            _stainsSent = false;
            _splashPending = false;
            _stillFrames = 0;
            if (effect != null)
            {
                effect.pause = false;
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

    /// <summary>Lo que el director le pasa a un emisor de PS-04 (todo en el espacio local del emisor, salvo la posición).</summary>
    public readonly struct Ps04_SplatterPlan
    {
        /// <summary>Dónde se alquila el emisor (mundo): en el suelo, debajo del punto del cue.</summary>
        public readonly Vector3 EmitterPosition;

        /// <summary>Punto del golpe relativo al emisor (local; y = altura sobre el suelo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Dirección del golpe ya normalizada (mundo = local: el emisor no rota).</summary>
        public readonly Vector3 Direction;

        /// <summary>Esquinas de la caja de velocidades iniciales (azar por componente en el VFX).</summary>
        public readonly Vector3 VelocityMin;

        public readonly Vector3 VelocityMax;

        public readonly Vector3 GravityVector;

        public readonly int Drops;

        public readonly int Mist;

        public readonly int Stains;

        /// <summary>Centro del área de manchas (local, ya levantado sobre el piso).</summary>
        public readonly Vector3 StainCenter;

        /// <summary>Semiejes de la elipse de manchas (escala de la esfera de radio 1, aplastada en Y).</summary>
        public readonly Vector3 StainScale;

        /// <summary>Retraso entre el golpe y las manchas (tiempo de vuelo medio, recortado).</summary>
        public readonly float StainDelay;

        public readonly float StainSeconds;

        /// <summary>Cuándo el emisor terminó y puede volver al pool.</summary>
        public readonly float FinishSeconds;

        public Ps04_SplatterPlan(Vector3 emitterPosition, Vector3 origin, Vector3 direction, Vector3 velocityMin, Vector3 velocityMax,
            Vector3 gravityVector, int drops, int mist, int stains, Vector3 stainCenter, Vector3 stainScale, float stainDelay,
            float stainSeconds, float finishSeconds)
        {
            EmitterPosition = emitterPosition;
            Origin = origin;
            Direction = direction;
            VelocityMin = velocityMin;
            VelocityMax = velocityMax;
            GravityVector = gravityVector;
            Drops = drops;
            Mist = mist;
            Stains = stains;
            StainCenter = stainCenter;
            StainScale = stainScale;
            StainDelay = stainDelay;
            StainSeconds = stainSeconds;
            FinishSeconds = finishSeconds;
        }
    }

    /// <summary>
    /// Cálculo puro de una salpicadura (sin llamadas nativas de Unity: lo prueban los tests de EditMode sin el Editor).
    /// La caja de velocidades rodea a <c>dirección x velocidad media</c>: a lo largo de la dirección cubre de la
    /// velocidad mínima a la máxima; a lo ancho, la apertura del cono. Las manchas van donde cae la parábola de cada
    /// esquina de esa caja desde la altura del golpe (gravedad sin arrastre).
    /// </summary>
    public static class Ps04_SalpicaduraSangrePlan
    {
        /// <summary>Factor de alcance horizontal: el arrastre del VFX acorta un poco la parábola ideal.</summary>
        public const float DragRangeFactor = 0.9f;

        /// <summary>Parte de la dispersión de las esquinas que ocupa la elipse de manchas (se concentran en el centro).</summary>
        public const float StainAreaFactor = 0.6f;

        /// <summary>Semieje mínimo de la elipse de manchas (m).</summary>
        public const float MinStainRadius = 0.1f;

        /// <summary>Espesor de la elipse de manchas (escala Y de la esfera).</summary>
        public const float StainThickness = 0.0005f;

        [System.Serializable]
        public struct Tuning
        {
            public int DropsMin;
            public int DropsMax;
            public int MistCount;
            public int StainsMin;
            public int StainsMax;
            public float SpeedMin;
            public float SpeedMax;
            public float SpreadDegrees;
            public float Gravity;
            public float DropLifetimeMax;
            public float MistSeconds;
            public float StainSeconds;
            public float StainDelayMin;
            public float StainDelayMax;
            public float StainLift;

            /// <summary>Los mismos valores que la config por defecto.</summary>
            public static Tuning CreateDefault()
            {
                return new Tuning
                {
                    DropsMin = 14,
                    DropsMax = 60,
                    MistCount = 8,
                    StainsMin = 4,
                    StainsMax = 18,
                    SpeedMin = 2f,
                    SpeedMax = 7f,
                    SpreadDegrees = 35f,
                    Gravity = 9.81f,
                    DropLifetimeMax = 1.3f,
                    MistSeconds = 0.35f,
                    StainSeconds = 2.2f,
                    StainDelayMin = 0.15f,
                    StainDelayMax = 1.2f,
                    StainLift = 0.004f,
                };
            }
        }

        /// <summary>Dirección normalizada; si llega nula, +Z (hacia el fondo de la estación).</summary>
        public static Vector3 SafeDirection(Vector3 direction)
        {
            float sq = direction.x * direction.x + direction.y * direction.y + direction.z * direction.z;
            if (sq < 1e-10f || float.IsNaN(sq) || float.IsInfinity(sq))
            {
                return new Vector3(0f, 0f, 1f);
            }

            float inv = 1f / Mathf.Sqrt(sq);
            return new Vector3(direction.x * inv, direction.y * inv, direction.z * inv);
        }

        /// <summary>Cantidad entera entre mínimo y máximo según la cantidad 0..1 del cue.</summary>
        public static int CountFor(int min, int max, float amount01)
        {
            float a = Saturate(amount01);
            return Mathf.Max(0, Mathf.RoundToInt(min + (max - min) * a));
        }

        /// <summary>Tiempo hasta tocar el suelo partiendo de <paramref name="height"/> con velocidad vertical <paramref name="vy"/>.</summary>
        public static float FlightTime(float height, float vy, float gravity)
        {
            float h = height > 0f ? height : 0f;
            if (!(gravity > 0f))
            {
                return vy < 0f ? h / -vy : 0f;
            }

            float disc = vy * vy + 2f * gravity * h;
            return (vy + Mathf.Sqrt(disc > 0f ? disc : 0f)) / gravity;
        }

        public static Ps04_SplatterPlan Compute(Vector3 position, Vector3 direction, float amount01, float groundHeight, in Tuning tuning)
        {
            float a = Saturate(amount01);
            Vector3 d = SafeDirection(direction);
            float height = position.y - groundHeight;
            if (height < 0f)
            {
                height = 0f;
            }

            float scale = 0.8f + 0.35f * a;   // más daño, gotas un poco más rápidas
            float speedMin = Mathf.Min(tuning.SpeedMin, tuning.SpeedMax) * scale;
            float speedMax = Mathf.Max(tuning.SpeedMin, tuning.SpeedMax) * scale;
            float mid = (speedMin + speedMax) * 0.5f;
            float halfAlong = (speedMax - speedMin) * 0.5f;
            float lateral = Mathf.Tan(Mathf.Clamp(tuning.SpreadDegrees, 0f, 170f) * 0.5f * Mathf.Deg2Rad) * speedMax;

            Vector3 center = new Vector3(d.x * mid, d.y * mid, d.z * mid);
            Vector3 half = new Vector3(Half(d.x, halfAlong, lateral), Half(d.y, halfAlong, lateral), Half(d.z, halfAlong, lateral));
            Vector3 velocityMin = new Vector3(center.x - half.x, center.y - half.y, center.z - half.z);
            Vector3 velocityMax = new Vector3(center.x + half.x, center.y + half.y, center.z + half.z);

            float gravity = tuning.Gravity > 0f ? tuning.Gravity : 0f;
            float lifetime = tuning.DropLifetimeMax > 0f ? tuning.DropLifetimeMax : 1.3f;

            // Dónde cae la velocidad media y la dispersión de las 8 esquinas de la caja.
            float tMid = Mathf.Min(FlightTime(height, center.y, gravity), lifetime);
            float midX = center.x * tMid * DragRangeFactor;
            float midZ = center.z * tMid * DragRangeFactor;
            float minX = midX, maxX = midX, minZ = midZ, maxZ = midZ;
            for (int corner = 0; corner < 8; corner++)
            {
                float vx = (corner & 1) == 0 ? velocityMin.x : velocityMax.x;
                float vy = (corner & 2) == 0 ? velocityMin.y : velocityMax.y;
                float vz = (corner & 4) == 0 ? velocityMin.z : velocityMax.z;
                float t = Mathf.Min(FlightTime(height, vy, gravity), lifetime);
                float x = vx * t * DragRangeFactor;
                float z = vz * t * DragRangeFactor;
                minX = Mathf.Min(minX, x);
                maxX = Mathf.Max(maxX, x);
                minZ = Mathf.Min(minZ, z);
                maxZ = Mathf.Max(maxZ, z);
            }

            float semiX = Mathf.Max(MinStainRadius, (maxX - minX) * 0.5f * StainAreaFactor);
            float semiZ = Mathf.Max(MinStainRadius, (maxZ - minZ) * 0.5f * StainAreaFactor);
            float lift = tuning.StainLift > 0f ? tuning.StainLift : 0f;

            float delayMin = Mathf.Min(tuning.StainDelayMin, tuning.StainDelayMax);
            float delayMax = Mathf.Max(tuning.StainDelayMin, tuning.StainDelayMax);
            float stainDelay = Mathf.Clamp(tMid, delayMin, delayMax);
            float stainSeconds = tuning.StainSeconds > 0.1f ? tuning.StainSeconds : 0.1f;
            float mistSeconds = tuning.MistSeconds > 0f ? tuning.MistSeconds : 0.35f;
            float finish = Mathf.Max(Mathf.Max(lifetime, mistSeconds), stainDelay + stainSeconds) + 0.25f;

            return new Ps04_SplatterPlan(
                new Vector3(position.x, groundHeight, position.z),
                new Vector3(0f, height, 0f),
                d,
                velocityMin,
                velocityMax,
                new Vector3(0f, -gravity, 0f),
                CountFor(tuning.DropsMin, tuning.DropsMax, a),
                tuning.MistCount > 0 ? tuning.MistCount : 0,
                CountFor(tuning.StainsMin, tuning.StainsMax, a),
                new Vector3(midX, lift, midZ),
                new Vector3(semiX, StainThickness, semiZ),
                stainDelay,
                stainSeconds,
                finish);
        }

        private static float Half(float component, float halfAlong, float lateral)
        {
            float abs = component < 0f ? -component : component;
            float across = 1f - component * component;
            return abs * halfAlong + Mathf.Sqrt(across > 0f ? across : 0f) * lateral;
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
