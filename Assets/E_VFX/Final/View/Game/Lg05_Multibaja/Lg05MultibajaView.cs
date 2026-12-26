// VFXFinal · WP-21 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// Vista de la multibaja (LG-05, efecto 34). La misma clase cumple dos papeles:
    /// <list type="bullet">
    /// <item><b>Director</b> (con <c>emitterPrefab</c>): por cada <see cref="KillTrailCue"/> alquila un emisor en el caído;
    /// con <see cref="MultiKillCue"/> muestra el cartel ("DOBLE BAJA", "TRIPLE BAJA") en el contador, arriba a la derecha
    /// de la pantalla, y lo hace latir con cada estela que llega.</item>
    /// <item><b>Emisor</b> (con <c>effect</c>): una instancia de <c>VFXGraphs/LG-05_EstelaMultibaja.vfx</c>. Mueve la
    /// cabeza de la estela con <see cref="Lg05MultibajaPlan.Step"/> hacia el contador, que se recalcula en cada cuadro
    /// desde la cámara (la estela llega aunque la cámara gire). Escribe <c>PosicionCabeza</c> cada cuadro: el VFX suelta
    /// partículas en mundo detrás de ella (la estela, <c>TasaEstela</c>) y un brillo en la punta (<c>TasaNucleo</c>); al
    /// llegar apaga las dos tasas, manda <c>Estallar</c> en el destino y vuelve al pool cuando se apagó.</item>
    /// </list>
    /// El VFX avanza con el reloj del ámbito (<see cref="VfxClockStep"/>), como los de Fase 1.
    /// </summary>
    public sealed class Lg05MultibajaView : CueViewBehaviour, IPooledView
    {
        public const string BurstEvent = "Estallar";

        public const string HeadPositionProperty = "PosicionCabeza";
        public const string BurstPositionProperty = "PosicionEstallido";
        public const string TrailColorProperty = "ColorEstela";
        public const string BurstColorProperty = "ColorEstallido";
        public const string TrailRateProperty = "TasaEstela";
        public const string CoreRateProperty = "TasaNucleo";

        /// <summary>Partículas por segundo del brillo de la punta mientras vuela.</summary>
        public const float CoreRate = 90f;
        public const string TrailSecondsProperty = "LargoEstela";
        public const string BurstCountProperty = "CantidadEstallido";

        /// <summary>Updates del emisor entre Play y el encendido de la estela (la cabeza ya vuela; el VFX recién activado espera un cuadro).</summary>
        public const int LaunchDelayUpdates = 2;

        private static readonly int BurstEventId = Shader.PropertyToID(BurstEvent);
        private static readonly int HeadPositionId = Shader.PropertyToID(HeadPositionProperty);
        private static readonly int BurstPositionId = Shader.PropertyToID(BurstPositionProperty);
        private static readonly int TrailColorId = Shader.PropertyToID(TrailColorProperty);
        private static readonly int BurstColorId = Shader.PropertyToID(BurstColorProperty);
        private static readonly int TrailRateId = Shader.PropertyToID(TrailRateProperty);
        private static readonly int CoreRateId = Shader.PropertyToID(CoreRateProperty);
        private static readonly int TrailSecondsId = Shader.PropertyToID(TrailSecondsProperty);
        private static readonly int BurstCountId = Shader.PropertyToID(BurstCountProperty);

        [SerializeField] private Lg05_MultibajaViewConfig config;

        [Tooltip("Sólo en el director: prefab del emisor que se alquila por cada estela.")]
        [SerializeField] private Lg05MultibajaView emitterPrefab;

        [Tooltip("Sólo en el director: el cartel del contador (TextMeshPro en mundo).")]
        [SerializeField] private TextMeshPro banner;

        [Tooltip("Sólo en el emisor: el VisualEffect con LG-05_EstelaMultibaja.vfx.")]
        [SerializeField] private VisualEffect effect;

        private readonly List<Lg05MultibajaView> _active = new List<Lg05MultibajaView>();

        // director
        private bool _bannerVisible;
        private float _bannerShownAt;
        private float _lastArrivalAt = -100f;
        private int _arrivals;
        private int _lastCount;

        // emisor
        private Lg05MultibajaView _director;
        private Lg05TrailState _trail;
        private Lg05TrailTuning _tuning = Lg05TrailTuning.CreateDefault();
        private bool _playing;
        private bool _launchPending;
        private int _updatesSincePlay;
        private float _lastClock;
        private float _finishAfterArrival = 0.9f;
        private float _trailRate = 160f;

        public bool IsDirector => emitterPrefab != null;

        /// <summary>Director: emisores alquilados que todavía vuelan o se apagan.</summary>
        public int ActiveEmitters
        {
            get
            {
                Prune();
                return _active.Count;
            }
        }

        /// <summary>Director: estelas que llegaron al contador desde el último cartel (diagnóstico y tests).</summary>
        public int Arrivals => _arrivals;

        /// <summary>Director: conteo de la última multibaja mostrada.</summary>
        public int LastCount => _lastCount;

        /// <summary>Director: true mientras el cartel está a la vista.</summary>
        public bool BannerVisible => _bannerVisible;

        /// <summary>Director: el último emisor alquilado.</summary>
        public Lg05MultibajaView LastEmitter { get; private set; }

        /// <summary>Emisor: estado de la cabeza (tests).</summary>
        public Lg05TrailState Trail => _trail;

        /// <summary>Emisor: true entre Play y la devolución al pool.</summary>
        public bool IsPlaying => _playing;

        public VisualEffect Effect => effect;

        public TextMeshPro Banner => banner;

        public Lg05_MultibajaViewConfig Config => config;

        /// <summary>Para los builders: director (con <paramref name="emitter"/> y <paramref name="bannerText"/>) o emisor.</summary>
        public void Configure(Lg05_MultibajaViewConfig viewConfig, Lg05MultibajaView emitter, TextMeshPro bannerText, VisualEffect visualEffect)
        {
            config = viewConfig;
            emitterPrefab = emitter;
            banner = bannerText;
            effect = visualEffect;
        }

        /// <summary>Copia el vuelo de la config al cálculo puro (lo usan los tests).</summary>
        public static Lg05TrailTuning TuningOf(Lg05_MultibajaViewConfig source)
        {
            return new Lg05TrailTuning
            {
                AttractionStart = source.AttractionStart,
                AttractionEnd = source.AttractionEnd,
                Damping = source.Damping,
                MaxFlightSeconds = source.MaxFlightSeconds,
                ArriveRadius = source.ArriveRadius,
            };
        }

        /// <summary>Destino de las estelas: el contador delante de la cámara principal del ámbito (false sin cámara).</summary>
        public bool TryGetCounterPoint(out Vector3 point)
        {
            point = transform.position;
            Camera camera = IsBound && Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera == null || config == null)
            {
                return false;
            }

            Transform t = camera.transform;
            point = Lg05MultibajaPlan.CounterPoint(t.position, t.forward, t.right, t.up, camera.fieldOfView, camera.aspect,
                config.CounterViewport, config.CounterDepth);
            return true;
        }

        protected override void OnBind()
        {
            if (IsDirector)
            {
                if (config == null)
                {
                    Context.Log.Warn(name + ": Lg05MultibajaView sin config; no va a mostrar multibajas.");
                }
                else if (Context.Pools != null)
                {
                    Context.Pools.Prewarm(emitterPrefab, config.Pool);
                }

                Listen<KillTrailCue>(OnKillTrail);
                Listen<MultiKillCue>(OnMultiKill);
                // El cartel se vuelve a colocar justo antes de dibujar: la cámara puede moverse después de Update.
                RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
                RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            }

            OnReset();
        }

        protected override void OnReset()
        {
            if (IsDirector)
            {
                ReturnAll();
                HideBanner();
                LastEmitter = null;
                _arrivals = 0;
                _lastCount = 0;
                return;
            }

            StopEmitter();
        }

        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (this != null && IsBound && Context.Cameras != null && camera == Context.Cameras.Primary)
            {
                PlaceBanner();
            }
        }

        protected override void OnUnbind()
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            if (IsDirector)
            {
                ReturnAll();
                HideBanner();
                return;
            }

            StopEmitter();
        }

        // ------------------------------------------------------------------ director

        private void OnKillTrail(in KillTrailCue cue)
        {
            if (config == null || Context.Pools == null)
            {
                return;
            }

            Prune();
            Lg05MultibajaView emitter = Context.Pools.Rent(emitterPrefab, cue.From, Quaternion.identity, config.Pool);
            if (emitter == null)
            {
                return;
            }

            Vector3 side = Vector3.right;
            Camera camera = Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera != null)
            {
                side = camera.transform.right;
            }

            float side01 = Context.Random != null ? Context.Random.Range(-1f, 1f) : 0f;
            Vector3 launch = Lg05MultibajaPlan.LaunchVelocity(config.LaunchSpeed, config.LaunchUp, side, side01);
            emitter.Launch(this, cue.From, launch, config);
            _active.Add(emitter);
            LastEmitter = emitter;
        }

        private void OnMultiKill(in MultiKillCue cue)
        {
            if (config == null)
            {
                return;
            }

            _lastCount = cue.Count;
            _arrivals = 0;
            _bannerVisible = config.ShowBanner;
            _bannerShownAt = Context.Clock.Time;
            _lastArrivalAt = _bannerShownAt;
            if (banner != null)
            {
                banner.text = Lg05MultibajaPlan.BannerText(cue.Count, config.DoubleText, config.TripleText, config.ManyText);
                banner.color = config.BannerColor;
                banner.enabled = config.ShowBanner;
            }

            PlaceBanner();
        }

        /// <summary>Lo llama un emisor cuando su estela llegó: el contador late.</summary>
        internal void NotifyArrival()
        {
            _arrivals++;
            if (IsBound)
            {
                _lastArrivalAt = Context.Clock.Time;
            }
        }

        private void PlaceBanner()
        {
            if (banner == null || !_bannerVisible || config == null)
            {
                return;
            }

            Camera camera = IsBound && Context.Cameras != null ? Context.Cameras.Primary : null;
            if (camera == null || !TryGetCounterPoint(out Vector3 point))
            {
                return;
            }

            float now = Context.Clock.Time;
            float scale = Lg05MultibajaPlan.PulseScale(now - _lastArrivalAt, config.ArrivalPulse);
            Transform t = banner.transform;
            t.position = point;
            t.rotation = camera.transform.rotation;
            float size = config.BannerHeight * scale;
            t.localScale = new Vector3(size, size, size);

            float age = now - _bannerShownAt;
            float fade = config.BannerSeconds > 0.2f ? 1f - Mathf.Clamp01((age - (config.BannerSeconds - 0.3f)) / 0.3f) : 1f;
            Color color = config.BannerColor;
            color.a *= fade;
            banner.color = color;
            if (age >= config.BannerSeconds)
            {
                HideBanner();
            }
        }

        private void HideBanner()
        {
            _bannerVisible = false;
            if (banner != null)
            {
                banner.enabled = false;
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

        private void ReturnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i] != null && IsBound && Context.Pools != null)
                {
                    Context.Pools.Return(_active[i]);
                }
            }

            _active.Clear();
        }

        // ------------------------------------------------------------------ emisor

        /// <summary>Emisor: arranca la estela desde <paramref name="from"/> con la velocidad de salida dada.</summary>
        public void Launch(Lg05MultibajaView director, Vector3 from, Vector3 launchVelocity, Lg05_MultibajaViewConfig viewConfig)
        {
            Lg05_MultibajaViewConfig c = viewConfig != null ? viewConfig : config;
            _director = director;
            _trail = Lg05MultibajaPlan.Begin(from, launchVelocity);
            _playing = true;
            _launchPending = true;
            _updatesSincePlay = 0;
            _lastClock = IsBound ? Context.Clock.Time : 0f;
            if (c != null)
            {
                _tuning = TuningOf(c);
                _finishAfterArrival = c.BurstSeconds + c.TrailSeconds;
                _trailRate = c.TrailRate;
            }

            if (effect == null)
            {
                return;
            }

            effect.pause = false;
            effect.SetVector3(HeadPositionId, ToEffectSpace(from));
            effect.SetVector3(BurstPositionId, ToEffectSpace(from));
            effect.SetFloat(TrailRateId, 0f);
            effect.SetFloat(CoreRateId, 0f);
            if (c != null)
            {
                effect.SetVector4(TrailColorId, c.TrailColor);
                effect.SetVector4(BurstColorId, c.BurstColor);
                effect.SetFloat(TrailSecondsId, c.TrailSeconds);
                effect.SetFloat(BurstCountId, c.BurstCount);
            }
        }

        /// <summary>
        /// G2b C-26 (PED-G2b-09): en el .vfx los centros de <c>PositionSphere</c> (cabeza y estallido) quedan en espacio
        /// Local dentro de sistemas World, así que VFX Graph les aplica la transformada del emisor, que el pool deja en el
        /// caído. Las posiciones se calculan en mundo y se escriben en el espacio del emisor; las partículas siguen en mundo.
        /// </summary>
        private Vector3 ToEffectSpace(Vector3 world)
        {
            return effect != null ? effect.transform.InverseTransformPoint(world) : world;
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            if (IsDirector)
            {
                PlaceBanner();
                return;
            }

            if (!_playing)
            {
                return;
            }

            float now = Context.Clock.Time;
            float delta = now - _lastClock;
            _lastClock = now;

            Vector3 target = _trail.Position;
            if (_director != null && _director.TryGetCounterPoint(out Vector3 counter))
            {
                target = counter;
            }

            bool arrivedNow = Lg05MultibajaPlan.Step(ref _trail, target, delta, in _tuning);
            if (effect != null)
            {
                if (_launchPending && ++_updatesSincePlay >= LaunchDelayUpdates && !_trail.Arrived)
                {
                    _launchPending = false;
                    effect.SetFloat(TrailRateId, _trailRate);
                    effect.SetFloat(CoreRateId, CoreRate);
                }

                effect.SetVector3(HeadPositionId, ToEffectSpace(_trail.Position));
                if (arrivedNow)
                {
                    _launchPending = false;
                    effect.SetFloat(TrailRateId, 0f);
                    effect.SetFloat(CoreRateId, 0f);
                    effect.SetVector3(BurstPositionId, ToEffectSpace(_trail.Position));
                    effect.SendEvent(BurstEventId);
                }

                VfxClockStep.Advance(effect, delta);
            }

            if (arrivedNow && _director != null)
            {
                _director.NotifyArrival();
            }
        }

        private void StopEmitter()
        {
            _playing = false;
            _launchPending = false;
            _director = null;
            if (effect != null && effect.isActiveAndEnabled)
            {
                effect.pause = false;
                effect.Reinit();
            }
        }

        public void OnRent()
        {
            _playing = false;
            _launchPending = false;
            if (effect != null)
            {
                effect.pause = false;
            }
        }

        public bool IsFinished => !_playing || !IsBound || (_trail.Arrived && _trail.Age - _trail.ArrivedAge >= _finishAfterArrival);

        public void OnReturn()
        {
            StopEmitter();
        }
    }
}
