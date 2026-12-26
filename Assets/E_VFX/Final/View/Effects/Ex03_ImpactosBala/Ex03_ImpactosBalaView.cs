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
    /// Vista de impactos de bala (EX-03). La misma clase cumple dos papeles (como PS-01 y PS-04):
    /// <list type="bullet">
    /// <item><b>Director</b> (<c>Prefabs/Views/Ex03_ImpactosBalaView.prefab</c>, con <c>emitterPrefab</c> y
    /// <c>holePrefab</c>): escucha <see cref="ImpactCue"/>, toma el <see cref="Ex03_ImpactProfile"/> de la superficie,
    /// calcula el plan (<see cref="Ex03_ImpactosBalaMath"/>), alquila un emisor en el punto del impacto y, si el perfil lo
    /// pide, deja un agujero (<see cref="BulletHoleView"/>, anillo de 64 que recicla el más viejo).</item>
    /// <item><b>Emisor</b> (<c>Prefabs/Views/Ex03_ImpactosBala_Emisor.prefab</c>, con <c>effect</c>): una instancia del VFX
    /// <c>VFXGraphs/EX-03_ImpactosBala.vfx</c> (nube, fragmentos y chispas en espacio local). Fija colores, cantidades,
    /// cajas de velocidades y gravedad, envía <c>Impactar</c> un cuadro después de activarse, anima las edades con el
    /// reloj del ámbito y vuelve al pool a los ~1,4 s.</item>
    /// </list>
    /// El emisor se alquila sin rotación (local = mundo desplazado): las velocidades salen de la normal en el cálculo y la
    /// gravedad apunta siempre hacia abajo. <c>OnReset</c> devuelve emisores y agujeros.
    /// </summary>
    public sealed class Ex03_ImpactosBalaView : CueViewBehaviour, IPooledView
    {
        public const string ImpactEvent = "Impactar";
        public const string CloudColorProperty = "ColorNube";
        public const string FragmentColorProperty = "ColorFragmentos";
        public const string SparkColorProperty = "ColorChispas";
        public const string CloudCountProperty = "CantidadNube";
        public const string FragmentCountProperty = "CantidadFragmentos";
        public const string SparkCountProperty = "CantidadChispas";
        public const string CloudVelocityMinProperty = "VelocidadNubeMin";
        public const string CloudVelocityMaxProperty = "VelocidadNubeMax";
        public const string FragmentVelocityMinProperty = "VelocidadFragmentosMin";
        public const string FragmentVelocityMaxProperty = "VelocidadFragmentosMax";
        public const string SparkVelocityMinProperty = "VelocidadChispasMin";
        public const string SparkVelocityMaxProperty = "VelocidadChispasMax";
        public const string CloudSizeMinProperty = "TamanoNubeMin";
        public const string CloudSizeMaxProperty = "TamanoNubeMax";
        public const string FragmentSizeMinProperty = "TamanoFragmentosMin";
        public const string FragmentSizeMaxProperty = "TamanoFragmentosMax";
        public const string FragmentScaleProperty = "EscalaFragmentos";
        public const string CloudScaleProperty = "EscalaNube";
        public const string GravityProperty = "Gravedad";
        public const string CloudForceProperty = "FuerzaNube";
        public const string CloudAgeProperty = "EdadNube";
        public const string FragmentAgeProperty = "EdadFragmentos";
        public const string SparkAgeProperty = "EdadChispas";

        /// <summary>Updates del emisor entre Play y el evento (el 2.º cae siempre en un cuadro posterior a la activación).</summary>
        public const int EventDelayUpdates = 2;

        private static readonly int ImpactEventId = Shader.PropertyToID(ImpactEvent);
        private static readonly int CloudColorId = Shader.PropertyToID(CloudColorProperty);
        private static readonly int FragmentColorId = Shader.PropertyToID(FragmentColorProperty);
        private static readonly int SparkColorId = Shader.PropertyToID(SparkColorProperty);
        private static readonly int CloudCountId = Shader.PropertyToID(CloudCountProperty);
        private static readonly int FragmentCountId = Shader.PropertyToID(FragmentCountProperty);
        private static readonly int SparkCountId = Shader.PropertyToID(SparkCountProperty);
        private static readonly int CloudVelocityMinId = Shader.PropertyToID(CloudVelocityMinProperty);
        private static readonly int CloudVelocityMaxId = Shader.PropertyToID(CloudVelocityMaxProperty);
        private static readonly int FragmentVelocityMinId = Shader.PropertyToID(FragmentVelocityMinProperty);
        private static readonly int FragmentVelocityMaxId = Shader.PropertyToID(FragmentVelocityMaxProperty);
        private static readonly int SparkVelocityMinId = Shader.PropertyToID(SparkVelocityMinProperty);
        private static readonly int SparkVelocityMaxId = Shader.PropertyToID(SparkVelocityMaxProperty);
        private static readonly int CloudSizeMinId = Shader.PropertyToID(CloudSizeMinProperty);
        private static readonly int CloudSizeMaxId = Shader.PropertyToID(CloudSizeMaxProperty);
        private static readonly int FragmentSizeMinId = Shader.PropertyToID(FragmentSizeMinProperty);
        private static readonly int FragmentSizeMaxId = Shader.PropertyToID(FragmentSizeMaxProperty);
        private static readonly int FragmentScaleId = Shader.PropertyToID(FragmentScaleProperty);
        private static readonly int CloudScaleId = Shader.PropertyToID(CloudScaleProperty);
        private static readonly int GravityId = Shader.PropertyToID(GravityProperty);
        private static readonly int CloudForceId = Shader.PropertyToID(CloudForceProperty);
        private static readonly int CloudAgeId = Shader.PropertyToID(CloudAgeProperty);
        private static readonly int FragmentAgeId = Shader.PropertyToID(FragmentAgeProperty);
        private static readonly int SparkAgeId = Shader.PropertyToID(SparkAgeProperty);

        [SerializeField] private Ex03_ImpactosBalaViewConfig config;

        [Tooltip("Sólo en el director: prefab del emisor que se alquila por cada impacto.")]
        [SerializeField] private Ex03_ImpactosBalaView emitterPrefab;

        [Tooltip("Sólo en el director: prefab del agujero (quad con el material EX-03_Agujero).")]
        [SerializeField] private BulletHoleView holePrefab;

        [Tooltip("Sólo en el emisor: el VisualEffect con EX-03_ImpactosBala.vfx.")]
        [SerializeField] private VisualEffect effect;

        private readonly List<Ex03_ImpactosBalaView> _active = new List<Ex03_ImpactosBalaView>();
        private BulletHoleView[] _holes;
        private int[] _holeGenerations;
        private Ex03_HoleRing _ring;
        private Ex03_BurstPlan _plan;
        private bool _playing;
        private bool _eventPending;
        private int _updatesSincePlay;
        private float _startedAt;
        private float _lastClock;

        /// <summary>true si esta instancia es el director (escucha el cue y alquila emisores y agujeros).</summary>
        public bool IsDirector => emitterPrefab != null;

        /// <summary>El VisualEffect del emisor (null en el director).</summary>
        public VisualEffect Effect => effect;

        public Ex03_ImpactosBalaViewConfig Config => config;

        /// <summary>Emisor: true entre <see cref="Play"/> y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Emisor: true si el evento todavía no salió.</summary>
        public bool IsEventPending => _eventPending;

        /// <summary>Último plan (director: el último calculado; emisor: el que reproduce).</summary>
        public Ex03_BurstPlan LastPlan => _plan;

        /// <summary>Director: el último emisor alquilado (diagnóstico y tests).</summary>
        public Ex03_ImpactosBalaView LastEmitter { get; private set; }

        /// <summary>Director: el último agujero dejado (diagnóstico y tests).</summary>
        public BulletHoleView LastHole { get; private set; }

        /// <summary>Director: emisores que no terminaron.</summary>
        public int ActiveEmitters
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Director: agujeros a la vista (los del anillo que siguen alquilados).</summary>
        public int LiveHoles
        {
            get
            {
                if (_holes == null)
                {
                    return 0;
                }

                int count = 0;
                for (int i = 0; i < _holes.Length; i++)
                {
                    if (IsHoleAlive(i))
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Para los builders: director (con emisor y agujero) o emisor (con el VisualEffect).</summary>
        public void Configure(Ex03_ImpactosBalaViewConfig viewConfig, Ex03_ImpactosBalaView emitter, BulletHoleView hole, VisualEffect visualEffect)
        {
            config = viewConfig;
            emitterPrefab = emitter;
            holePrefab = hole;
            effect = visualEffect;
        }

        protected override void OnBind()
        {
            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Ex03_ImpactosBalaView sin config; no va a mostrar impactos.");
                }
                else
                {
                    int capacity = Mathf.Max(1, config.HoleCapacity);
                    _holes = new BulletHoleView[capacity];
                    _holeGenerations = new int[capacity];
                    _ring = new Ex03_HoleRing(capacity);
                    if (Context.Pools != null)
                    {
                        Context.Pools.Prewarm(emitterPrefab, config.EmitterPool);
                        if (holePrefab != null)
                        {
                            Context.Pools.Prewarm(holePrefab, config.HolePool);
                        }
                    }
                }

                Listen<ImpactCue>(OnImpact);
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                ReturnEverything();
                _plan = default;
                LastEmitter = null;
                LastHole = null;
                return;
            }

            StopEmitter();
        }

        protected override void OnUnbind()
        {
            if (IsDirector)
            {
                ReturnEverything();
                return;
            }

            StopEmitter();
        }

        // ------------------------------------------------------------------ director

        private void OnImpact(in ImpactCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            Ex03_ImpactProfile profile = config.ProfileFor(cue.Surface);
            if (profile.IsEmpty)
            {
                return;   // Flesh: la sangre es de PS-04
            }

            Ex03_ImpactosBalaMath.Tuning tuning = Tuning(config);
            _plan = Ex03_ImpactosBalaMath.Compute(cue.Normal, in profile, in tuning);
            Prune();
            if (_plan.HasParticles)
            {
                Ex03_ImpactosBalaView emitter = Context.Pools.Rent(emitterPrefab, cue.Point, Quaternion.identity, config.EmitterPool);
                if (emitter != null)
                {
                    emitter.Play(in _plan, config);
                    if (!_active.Contains(emitter)) { _active.Add(emitter); }   // INT-3: el pool recicla el más viejo: no contarlo dos veces
                    LastEmitter = emitter;
                }
            }

            if (profile.LeavesHole && holePrefab != null && _ring != null)
            {
                PlaceHole(cue.Point, _plan.Normal, in profile);
            }
        }

        private void PlaceHole(Vector3 point, Vector3 normal, in Ex03_ImpactProfile profile)
        {
            int slot = _ring.Push();
            if (IsHoleAlive(slot))
            {
                Context.Pools.Return(_holes[slot]);   // anillo lleno: el más viejo deja su lugar
            }

            _holes[slot] = null;
            BulletHoleView hole = Context.Pools.Rent(holePrefab, point, Quaternion.identity, config.HolePool);
            if (hole == null)
            {
                return;
            }

            float seed = Ex03_ImpactosBalaMath.Hash01(point, 1);
            float roll = Ex03_ImpactosBalaMath.Hash01(point, 2) * 360f;
            hole.Place(point, normal, config.HoleLift, profile.HoleSize, roll, seed * 100f, profile.Cracks01, profile.HoleRimColor,
                config.HoleCoreColor, config.HoleLifetimeSeconds, config.HoleFadeSeconds);
            _holes[slot] = hole;
            _holeGenerations[slot] = hole.Generation;
            LastHole = hole;
        }

        private bool IsHoleAlive(int slot)
        {
            BulletHoleView hole = _holes != null ? _holes[slot] : null;
            return hole != null && hole.IsActive && hole.Generation == _holeGenerations[slot];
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

        private void ReturnEverything()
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

                if (_holes != null)
                {
                    for (int i = 0; i < _holes.Length; i++)
                    {
                        if (IsHoleAlive(i))
                        {
                            Context.Pools.Return(_holes[i]);
                        }
                    }
                }
            }

            _active.Clear();
            if (_holes != null)
            {
                for (int i = 0; i < _holes.Length; i++)
                {
                    _holes[i] = null;
                }
            }

            _ring?.Clear();
        }

        /// <summary>Convierte la config en los parámetros del cálculo (sin Unity: lo usan los tests).</summary>
        public static Ex03_ImpactosBalaMath.Tuning Tuning(Ex03_ImpactosBalaViewConfig source)
        {
            return new Ex03_ImpactosBalaMath.Tuning
            {
                SparkCountMax = source.SparkCountMax,
                SparkColor = source.SparkColor,
                SparkSpeed = source.SparkSpeed,
                CloudSeconds = source.CloudSeconds,
                FragmentSeconds = source.FragmentSeconds,
                SparkSeconds = source.SparkSeconds,
                CloudGrowth = source.CloudGrowth,
                CloudRise = source.CloudRise,
                Gravity = source.Gravity,
            };
        }

        // ------------------------------------------------------------------ emisor

        /// <summary>Emisor: fija las propiedades con el plan; la ráfaga sale con el evento en el 2.º Update.</summary>
        public void Play(in Ex03_BurstPlan plan, Ex03_ImpactosBalaViewConfig viewConfig)
        {
            _plan = plan;
            _playing = true;
            _eventPending = true;
            _updatesSincePlay = 0;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _lastClock = _startedAt;

            if (effect == null)
            {
                return;
            }

            effect.pause = false;
            effect.SetVector4(CloudColorId, plan.CloudColor);
            effect.SetVector4(FragmentColorId, plan.FragmentColor);
            effect.SetVector4(SparkColorId, plan.SparkColor);
            effect.SetFloat(CloudCountId, plan.CloudCount);
            effect.SetFloat(FragmentCountId, plan.FragmentCount);
            effect.SetFloat(SparkCountId, plan.SparkCount);
            effect.SetVector3(CloudVelocityMinId, plan.CloudVelocityMin);
            effect.SetVector3(CloudVelocityMaxId, plan.CloudVelocityMax);
            effect.SetVector3(FragmentVelocityMinId, plan.FragmentVelocityMin);
            effect.SetVector3(FragmentVelocityMaxId, plan.FragmentVelocityMax);
            effect.SetVector3(SparkVelocityMinId, plan.SparkVelocityMin);
            effect.SetVector3(SparkVelocityMaxId, plan.SparkVelocityMax);
            effect.SetFloat(CloudSizeMinId, plan.CloudSizeMin);
            effect.SetFloat(CloudSizeMaxId, plan.CloudSizeMax);
            effect.SetFloat(FragmentSizeMinId, plan.FragmentSizeMin);
            effect.SetFloat(FragmentSizeMaxId, plan.FragmentSizeMax);
            effect.SetVector3(FragmentScaleId, plan.FragmentScale);
            effect.SetVector3(GravityId, plan.GravityVector);
            effect.SetVector3(CloudForceId, plan.CloudForce);
            ApplyTimeline(0f);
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
                _startedAt = Context.Clock.Time;   // las edades cuentan desde la ráfaga
                effect.SendEvent(ImpactEventId);
            }

            float now = Context.Clock.Time;
            ApplyTimeline(now - _startedAt);

            // LECCIONES L12: el VFX avanza con el reloj del ámbito (en batch el tiempo real no alcanza para simular). Si el
            // reloj no avanza, el efecto queda en pausa (VfxClockStep lo pausa y no simula).
            float delta = now - _lastClock;
            _lastClock = now;
            VfxClockStep.Advance(effect, delta);
        }

        private void ApplyTimeline(float seconds)
        {
            Ex03_Timeline timeline = Ex03_ImpactosBalaMath.Evaluate(in _plan, seconds);
            effect.SetFloat(CloudAgeId, timeline.CloudAge);
            effect.SetFloat(FragmentAgeId, timeline.FragmentAge);
            effect.SetFloat(SparkAgeId, timeline.SparkAge);
            effect.SetVector3(CloudScaleId, new Vector3(timeline.CloudScale, timeline.CloudScale, timeline.CloudScale));
        }

        private void StopEmitter()
        {
            _playing = false;
            _eventPending = false;
            if (effect != null && effect.isActiveAndEnabled)
            {
                effect.pause = false;
                effect.Reinit();
            }
        }

        public void OnRent()
        {
            _playing = false;
            _eventPending = false;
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

                return !_eventPending && Context.Clock.Time - _startedAt >= _plan.FinishSeconds;
            }
        }

        public void OnReturn()
        {
            StopEmitter();
        }
    }

    /// <summary>Lo que el director le pasa a un emisor de EX-03 (velocidades en el espacio local = mundo desplazado).</summary>
    public struct Ex03_BurstPlan
    {
        public Vector3 Normal;
        public int CloudCount;
        public int FragmentCount;
        public int SparkCount;
        public Color CloudColor;
        public Color FragmentColor;
        public Color SparkColor;
        public Vector3 CloudVelocityMin;
        public Vector3 CloudVelocityMax;
        public Vector3 FragmentVelocityMin;
        public Vector3 FragmentVelocityMax;
        public Vector3 SparkVelocityMin;
        public Vector3 SparkVelocityMax;
        public float CloudSizeMin;
        public float CloudSizeMax;
        public float FragmentSizeMin;
        public float FragmentSizeMax;
        public Vector3 FragmentScale;
        public Vector3 GravityVector;
        public Vector3 CloudForce;
        public float CloudSeconds;
        public float FragmentSeconds;
        public float SparkSeconds;
        public float CloudGrowth;
        public float FinishSeconds;

        public bool HasParticles => CloudCount > 0 || FragmentCount > 0 || SparkCount > 0;
    }

    /// <summary>Edades (0..1) y escala de la nube en un instante.</summary>
    public struct Ex03_Timeline
    {
        public float CloudAge;
        public float FragmentAge;
        public float SparkAge;
        public float CloudScale;
    }

    /// <summary>
    /// Anillo de índices para los agujeros: cada impacto toma el siguiente lugar; con el anillo lleno, el lugar que toca
    /// es el del agujero más viejo (que se devuelve). Puro: lo prueban los tests sin Unity.
    /// </summary>
    public sealed class Ex03_HoleRing
    {
        private int _next;

        public Ex03_HoleRing(int capacity)
        {
            Capacity = capacity > 0 ? capacity : 1;
        }

        public int Capacity { get; }

        /// <summary>Lugares ocupados (nunca más que <see cref="Capacity"/>).</summary>
        public int Count { get; private set; }

        /// <summary>Total de impactos que pasaron por el anillo desde el último <see cref="Clear"/>.</summary>
        public int Pushed { get; private set; }

        /// <summary>true si el próximo <see cref="Push"/> pisa un agujero.</summary>
        public bool IsFull => Count >= Capacity;

        /// <summary>Lugar del agujero más viejo (el próximo que se pisa con el anillo lleno).</summary>
        public int OldestSlot => IsFull ? _next : 0;

        /// <summary>Toma el próximo lugar y lo devuelve.</summary>
        public int Push()
        {
            int slot = _next;
            _next = (_next + 1) % Capacity;
            if (Count < Capacity)
            {
                Count++;
            }

            Pushed++;
            return slot;
        }

        public void Clear()
        {
            _next = 0;
            Count = 0;
            Pushed = 0;
        }
    }

    /// <summary>Cálculos puros de EX-03 (sin llamadas nativas de Unity: los prueban los tests sin el Editor).</summary>
    public static class Ex03_ImpactosBalaMath
    {
        /// <summary>Capacidades por sistema del grafo (un emisor por impacto).</summary>
        public const int CloudCapacity = 48;
        public const int FragmentCapacity = 48;
        public const int SparkCapacity = 96;

        /// <summary>Margen después de la última edad para devolver el emisor.</summary>
        public const float FinishMargin = 0.25f;

        /// <summary>Parte de la velocidad máxima que es la mínima.</summary>
        public const float MinSpeedFraction = 0.45f;

        [System.Serializable]
        public struct Tuning
        {
            public int SparkCountMax;
            public Color SparkColor;
            public float SparkSpeed;
            public float CloudSeconds;
            public float FragmentSeconds;
            public float SparkSeconds;
            public float CloudGrowth;
            public float CloudRise;
            public float Gravity;

            /// <summary>Los mismos valores que la config por defecto.</summary>
            public static Tuning CreateDefault()
            {
                return new Tuning
                {
                    SparkCountMax = 60,
                    SparkColor = new Color(1.2f, 0.78f, 0.32f, 1f),
                    SparkSpeed = 7f,
                    CloudSeconds = 1.1f,
                    FragmentSeconds = 0.9f,
                    SparkSeconds = 0.45f,
                    CloudGrowth = 2.4f,
                    CloudRise = 0.5f,
                    Gravity = 9.81f,
                };
            }
        }

        /// <summary>Normal normalizada; si llega nula, arriba.</summary>
        public static Vector3 SafeNormal(Vector3 normal)
        {
            float sq = normal.x * normal.x + normal.y * normal.y + normal.z * normal.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return new Vector3(0f, 1f, 0f);
            }

            float inv = 1f / Mathf.Sqrt(sq);
            return new Vector3(normal.x * inv, normal.y * inv, normal.z * inv);
        }

        /// <summary>
        /// Caja de velocidades alrededor de <c>normal x velocidad media</c>: a lo largo de la normal cubre de
        /// <paramref name="speedMin"/> a <paramref name="speedMax"/>; a lo ancho, la apertura del cono.
        /// </summary>
        public static void VelocityBox(Vector3 normal, float speedMin, float speedMax, float spreadDegrees, out Vector3 min, out Vector3 max)
        {
            Vector3 n = SafeNormal(normal);
            float lo = Mathf.Max(0f, Mathf.Min(speedMin, speedMax));
            float hi = Mathf.Max(0f, Mathf.Max(speedMin, speedMax));
            float mid = (lo + hi) * 0.5f;
            float halfAlong = (hi - lo) * 0.5f;
            float lateral = Mathf.Tan(Mathf.Clamp(spreadDegrees, 0f, 170f) * 0.5f * Mathf.Deg2Rad) * mid;
            var center = new Vector3(n.x * mid, n.y * mid, n.z * mid);
            var half = new Vector3(Half(n.x, halfAlong, lateral), Half(n.y, halfAlong, lateral), Half(n.z, halfAlong, lateral));
            min = new Vector3(center.x - half.x, center.y - half.y, center.z - half.z);
            max = new Vector3(center.x + half.x, center.y + half.y, center.z + half.z);
        }

        /// <summary>Cantidad recortada a [0, capacidad].</summary>
        public static int Clamp(int count, int capacity)
        {
            return count < 0 ? 0 : (count > capacity ? capacity : count);
        }

        /// <summary>Chispas de un perfil: Chispas 0..1 x máximo, recortado a la capacidad.</summary>
        public static int SparkCount(float sparks01, int sparkCountMax)
        {
            float s = sparks01 > 0f ? (sparks01 < 1f ? sparks01 : 1f) : 0f;
            return Clamp(Mathf.RoundToInt(s * (sparkCountMax > 0 ? sparkCountMax : 0)), SparkCapacity);
        }

        /// <summary>Plan de un impacto con la normal de la superficie y su perfil.</summary>
        public static Ex03_BurstPlan Compute(Vector3 normal, in Ex03_ImpactProfile profile, in Tuning tuning)
        {
            Vector3 n = SafeNormal(normal);
            var plan = new Ex03_BurstPlan
            {
                Normal = n,
                CloudCount = Clamp(profile.CloudCount, CloudCapacity),
                FragmentCount = Clamp(profile.FragmentCount, FragmentCapacity),
                SparkCount = SparkCount(profile.Sparks01, tuning.SparkCountMax),
                CloudColor = profile.CloudColor,
                FragmentColor = profile.FragmentColor,
                SparkColor = tuning.SparkColor,
                CloudSizeMin = Mathf.Max(0.01f, Mathf.Min(profile.CloudSize.x, profile.CloudSize.y)),
                CloudSizeMax = Mathf.Max(0.01f, Mathf.Max(profile.CloudSize.x, profile.CloudSize.y)),
                FragmentSizeMin = Mathf.Max(0.01f, Mathf.Min(profile.FragmentSize.x, profile.FragmentSize.y)),
                FragmentSizeMax = Mathf.Max(0.01f, Mathf.Max(profile.FragmentSize.x, profile.FragmentSize.y)),
                FragmentScale = profile.FragmentScale.sqrMagnitude > 1e-6f ? profile.FragmentScale : new Vector3(1f, 1f, 1f),
                GravityVector = new Vector3(0f, -(tuning.Gravity > 0f ? tuning.Gravity : 0f), 0f),
                CloudForce = new Vector3(0f, tuning.CloudRise, 0f),
                CloudSeconds = tuning.CloudSeconds > 0.1f ? tuning.CloudSeconds : 0.1f,
                FragmentSeconds = tuning.FragmentSeconds > 0.1f ? tuning.FragmentSeconds : 0.1f,
                SparkSeconds = tuning.SparkSeconds > 0.05f ? tuning.SparkSeconds : 0.05f,
                CloudGrowth = tuning.CloudGrowth > 1f ? tuning.CloudGrowth : 1f,
            };

            float spread = profile.SpreadDegrees;
            VelocityBox(n, profile.CloudSpeed * 0.3f, profile.CloudSpeed, Mathf.Min(170f, spread + 25f), out plan.CloudVelocityMin, out plan.CloudVelocityMax);
            VelocityBox(n, profile.FragmentSpeed * MinSpeedFraction, profile.FragmentSpeed, spread, out plan.FragmentVelocityMin, out plan.FragmentVelocityMax);
            VelocityBox(n, tuning.SparkSpeed * MinSpeedFraction, tuning.SparkSpeed, Mathf.Min(170f, spread + 10f), out plan.SparkVelocityMin, out plan.SparkVelocityMax);

            float longest = 0f;
            if (plan.CloudCount > 0) longest = Mathf.Max(longest, plan.CloudSeconds);
            if (plan.FragmentCount > 0) longest = Mathf.Max(longest, plan.FragmentSeconds);
            if (plan.SparkCount > 0) longest = Mathf.Max(longest, plan.SparkSeconds);
            plan.FinishSeconds = longest + FinishMargin;
            return plan;
        }

        /// <summary>Edades y escala de la nube <paramref name="seconds"/> después de la ráfaga.</summary>
        public static Ex03_Timeline Evaluate(in Ex03_BurstPlan plan, float seconds)
        {
            float t = seconds > 0f ? seconds : 0f;
            float cloud = Saturate(t / (plan.CloudSeconds > 0f ? plan.CloudSeconds : 1f));
            return new Ex03_Timeline
            {
                CloudAge = cloud,
                FragmentAge = Saturate(t / (plan.FragmentSeconds > 0f ? plan.FragmentSeconds : 1f)),
                SparkAge = Saturate(t / (plan.SparkSeconds > 0f ? plan.SparkSeconds : 1f)),
                CloudScale = 1f + ((plan.CloudGrowth > 1f ? plan.CloudGrowth : 1f) - 1f) * Mathf.Sqrt(cloud),
            };
        }

        /// <summary>Opacidad de un agujero: 1 hasta <paramref name="lifetime"/>, después baja a 0 en <paramref name="fade"/>.</summary>
        public static float HoleAlpha(float age, float lifetime, float fade)
        {
            if (!(age > lifetime))
            {
                return 1f;
            }

            if (!(fade > 0f))
            {
                return 0f;
            }

            return Saturate(1f - (age - lifetime) / fade);
        }

        /// <summary>Azar determinista 0..1 a partir de un punto (semilla y giro de cada agujero; sin estado global).</summary>
        public static float Hash01(Vector3 point, int salt)
        {
            unchecked
            {
                int h = (int)2166136261;
                h = (h ^ Mathf.RoundToInt(point.x * 1000f)) * 16777619;
                h = (h ^ Mathf.RoundToInt(point.y * 1000f)) * 16777619;
                h = (h ^ Mathf.RoundToInt(point.z * 1000f)) * 16777619;
                h = (h ^ salt) * 16777619;
                h ^= h >> 13;
                h *= 1274126177;
                h ^= h >> 16;
                return (h & 0x00FFFFFF) / 16777216f;
            }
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
