// VFXFinal · WP-20 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// Vista del destello de tiro a la cabeza (LG-02, efecto 31). La misma clase cumple dos papeles, como PS-04:
    /// <list type="bullet">
    /// <item><b>Director</b> (<c>Prefabs/Views/VFXF_Lg02_DestelloCabezaView.prefab</c>, con <c>emitterPrefab</c>): escucha
    /// <see cref="HeadshotBurstCue"/>, calcula el plan (<see cref="Lg02_BurstMath"/>) y alquila del pool del ámbito un
    /// emisor en el punto del impacto. El pool se calienta entero al enlazar (8 emisores): un destello no crea nada.</item>
    /// <item><b>Emisor</b> (<c>Prefabs/Views/VFXF_Lg02_DestelloCabeza_Emisor.prefab</c>, con <c>effect</c>): una instancia
    /// de <c>VFXGraphs/LG-02_DestelloCabeza.vfx</c>. Fija las propiedades expuestas, envía <c>Destellar</c> un cuadro
    /// después de activarse, anima la edad de la estrella y del anillo con el reloj del ámbito y vuelve al pool al
    /// terminar.</item>
    /// </list>
    /// El VFX simula en espacio local y el emisor no rota: local = mundo desplazado. Avanza con el reloj del ámbito
    /// (<see cref="VfxClockStep"/>): con el reloj quieto el destello queda en pausa.
    /// </summary>
    public sealed class Lg02_DestelloCabezaView : CueViewBehaviour, IPooledView
    {
        /// <summary>Evento del VFX: ráfaga de chispas, estrella y anillo.</summary>
        public const string BurstEvent = "Destellar";

        public const string SparkCountProperty = "CantidadChispas";
        public const string DirectionProperty = "DireccionSalida";
        public const string FocusProperty = "EnfoqueCono";
        public const string SpeedMinProperty = "VelocidadMin";
        public const string SpeedMaxProperty = "VelocidadMax";
        public const string GravityProperty = "Gravedad";
        public const string SparkColorProperty = "ColorChispa";
        public const string StarColorProperty = "ColorEstrella";
        public const string RingColorProperty = "ColorAnillo";
        public const string StarSizeProperty = "TamanoEstrella";
        public const string RingSizeProperty = "TamanoAnillo";
        public const string StarSecondsProperty = "DuracionEstrella";
        public const string RingSecondsProperty = "DuracionAnillo";
        public const string ScaleProperty = "EscalaDestello";
        public const string StarAgeProperty = "EdadEstrella";
        public const string RingAgeProperty = "EdadAnillo";

        /// <summary>Updates del emisor entre <see cref="Play"/> y el evento (el 2.º cae en un cuadro posterior a la activación).</summary>
        public const int BurstDelayUpdates = 2;

        private static readonly int BurstEventId = Shader.PropertyToID(BurstEvent);
        private static readonly int SparkCountId = Shader.PropertyToID(SparkCountProperty);
        private static readonly int DirectionId = Shader.PropertyToID(DirectionProperty);
        private static readonly int FocusId = Shader.PropertyToID(FocusProperty);
        private static readonly int SpeedMinId = Shader.PropertyToID(SpeedMinProperty);
        private static readonly int SpeedMaxId = Shader.PropertyToID(SpeedMaxProperty);
        private static readonly int GravityId = Shader.PropertyToID(GravityProperty);
        private static readonly int SparkColorId = Shader.PropertyToID(SparkColorProperty);
        private static readonly int StarColorId = Shader.PropertyToID(StarColorProperty);
        private static readonly int RingColorId = Shader.PropertyToID(RingColorProperty);
        private static readonly int StarSizeId = Shader.PropertyToID(StarSizeProperty);
        private static readonly int RingSizeId = Shader.PropertyToID(RingSizeProperty);
        private static readonly int StarSecondsId = Shader.PropertyToID(StarSecondsProperty);
        private static readonly int RingSecondsId = Shader.PropertyToID(RingSecondsProperty);
        private static readonly int ScaleId = Shader.PropertyToID(ScaleProperty);
        private static readonly int StarAgeId = Shader.PropertyToID(StarAgeProperty);
        private static readonly int RingAgeId = Shader.PropertyToID(RingAgeProperty);

        [SerializeField] private Lg02_DestelloCabezaViewConfig config;

        [Tooltip("Sólo en el director: prefab del emisor que se alquila por cada destello.")]
        [SerializeField] private Lg02_DestelloCabezaView emitterPrefab;

        [Tooltip("Sólo en el emisor: el VisualEffect con LG-02_DestelloCabeza.vfx.")]
        [SerializeField] private VisualEffect effect;

        private readonly List<Lg02_DestelloCabezaView> _active = new List<Lg02_DestelloCabezaView>(8);
        private Lg02_BurstPlan _plan;
        private bool _playing;
        private bool _burstPending;
        private int _updatesSincePlay;
        private float _startedAt;
        private float _lastClock;

        /// <summary>true si esta instancia es el director (escucha el cue y alquila emisores).</summary>
        public bool IsDirector => emitterPrefab != null;

        /// <summary>true si esta instancia es un emisor de pool (tiene el VisualEffect).</summary>
        public bool IsEmitter => emitterPrefab == null && effect != null;

        public VisualEffect Effect => effect;

        public Lg02_DestelloCabezaViewConfig Config => config;

        /// <summary>Emisor: true entre <see cref="Play"/> y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        /// <summary>Emisor: true si el evento todavía no salió (espera un cuadro tras la activación).</summary>
        public bool IsBurstPending => _burstPending;

        /// <summary>Último plan (director: el último calculado; emisor: el que reproduce).</summary>
        public Lg02_BurstPlan LastPlan => _plan;

        /// <summary>Director: el último emisor alquilado (diagnóstico y tests).</summary>
        public Lg02_DestelloCabezaView LastEmitter { get; private set; }

        /// <summary>Director: destellos pedidos desde el último reinicio.</summary>
        public int BurstCount { get; private set; }

        /// <summary>Director: emisores alquilados que todavía no terminaron.</summary>
        public int ActiveEmitters
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Para los builders: director (con <paramref name="emitter"/>) o emisor (con <paramref name="visualEffect"/>).</summary>
        public void Configure(Lg02_DestelloCabezaViewConfig viewConfig, Lg02_DestelloCabezaView emitter, VisualEffect visualEffect)
        {
            config = viewConfig;
            emitterPrefab = emitter;
            effect = visualEffect;
        }

        /// <summary>Convierte la config en los números del cálculo (sin Unity: lo usan los tests).</summary>
        public static Lg02_BurstTuning Tuning(Lg02_DestelloCabezaViewConfig source)
        {
            if (source == null)
            {
                return Lg02_BurstTuning.CreateDefault();
            }

            return new Lg02_BurstTuning
            {
                SparkCount = source.SparkCount,
                SpeedMin = source.SpeedMin,
                SpeedMax = source.SpeedMax,
                ConeDegrees = source.ConeDegrees,
                UpBias = source.UpBias,
                SparkLifetimeMax = source.SparkLifetimeMax,
                Gravity = source.Gravity,
                StarSeconds = source.StarSeconds,
                RingSeconds = source.RingSeconds,
                StarSize = source.StarSize,
                RingSize = source.RingSize,
                Scale = source.Scale,
            };
        }

        protected override void OnBind()
        {
            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Lg02_DestelloCabezaView sin config; no va a destellar.");
                }
                else if (Context.Pools != null)
                {
                    if (config.Pool.Max <= 0)
                    {
                        Context.Log.Warn(name + ": el pool de emisores de LG-02 tiene Max <= 0; revisar la config.");
                    }

                    Context.Pools.Prewarm(emitterPrefab, config.Pool);
                }

                Listen<HeadshotBurstCue>(OnBurst);
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                ReturnAll();
                _plan = default;
                LastEmitter = null;
                BurstCount = 0;
                return;
            }

            StopEmitter();
        }

        protected override void OnUnbind()
        {
            if (IsDirector)
            {
                ReturnAll();
                return;
            }

            StopEmitter();
        }

        // ------------------------------------------------------------------ director

        private void OnBurst(in HeadshotBurstCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            Lg02_BurstTuning tuning = Tuning(config);
            _plan = Lg02_BurstMath.Compute(cue.Point, cue.Direction, in tuning);
            Prune();
            Lg02_DestelloCabezaView emitter = Context.Pools.Rent(emitterPrefab, _plan.Position, Quaternion.identity, config.Pool);
            if (emitter == null)
            {
                return;   // pool lleno con DropNew: se ignora este destello
            }

            emitter.Play(in _plan, config);
            _active.Add(emitter);
            LastEmitter = emitter;
            BurstCount++;
        }

        private void ReturnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] != null && Context.Pools != null)
                {
                    Context.Pools.Return(_active[i]);
                }
            }

            _active.Clear();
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

        // ------------------------------------------------------------------ emisor

        /// <summary>Emisor: fija las propiedades del VFX con el plan y deja la ráfaga lista para el cuadro siguiente.</summary>
        public void Play(in Lg02_BurstPlan plan, Lg02_DestelloCabezaViewConfig viewConfig)
        {
            _plan = plan;
            _playing = true;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _lastClock = _startedAt;
            if (effect == null)
            {
                return;
            }

            effect.pause = false;
            effect.SetFloat(SparkCountId, plan.SparkCount);
            effect.SetVector3(DirectionId, plan.Direction);
            effect.SetFloat(FocusId, plan.Focus);
            effect.SetFloat(SpeedMinId, plan.SpeedMin);
            effect.SetFloat(SpeedMaxId, plan.SpeedMax);
            effect.SetVector3(GravityId, plan.Gravity);
            effect.SetFloat(StarSizeId, plan.StarSize);
            effect.SetFloat(RingSizeId, plan.RingSize);
            effect.SetFloat(StarSecondsId, plan.StarSeconds);
            effect.SetFloat(RingSecondsId, plan.RingSeconds);
            effect.SetFloat(ScaleId, plan.Scale);
            effect.SetFloat(StarAgeId, 0f);
            effect.SetFloat(RingAgeId, 0f);
            if (viewConfig != null)
            {
                effect.SetVector4(SparkColorId, viewConfig.SparkColor);
                effect.SetVector4(StarColorId, viewConfig.StarColor);
                effect.SetVector4(RingColorId, viewConfig.RingColor);
            }

            // Recién salido del pool (activado en este cuadro): un evento enviado ahora se pierde. Sale en el 2.º Update.
            _burstPending = true;
            _updatesSincePlay = 0;
        }

        private void Update()
        {
            if (!IsBound || !_playing || effect == null)
            {
                return;
            }

            if (_burstPending)
            {
                if (++_updatesSincePlay < BurstDelayUpdates)
                {
                    return;
                }

                _burstPending = false;
                _startedAt = Context.Clock.Time;
                _lastClock = _startedAt;
                effect.SendEvent(BurstEventId);
            }

            float now = Context.Clock.Time;
            float t = now - _startedAt;
            effect.SetFloat(StarAgeId, Mathf.Clamp01(t / Mathf.Max(0.01f, _plan.StarSeconds)));
            effect.SetFloat(RingAgeId, Mathf.Clamp01(t / Mathf.Max(0.01f, _plan.RingSeconds)));
            float delta = now - _lastClock;
            _lastClock = now;
            VfxClockStep.Advance(effect, delta);
        }

        private void StopEmitter()
        {
            _playing = false;
            _burstPending = false;
            if (effect != null && effect.isActiveAndEnabled)
            {
                effect.pause = false;
                effect.Reinit();
            }
        }

        public void OnRent()
        {
            _playing = false;
            _burstPending = false;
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

                return !_burstPending && Context.Clock.Time - _startedAt >= _plan.FinishSeconds;
            }
        }

        public void OnReturn()
        {
            StopEmitter();
        }
    }
}
