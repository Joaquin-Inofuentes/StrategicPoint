// VFXFinal · A6 · contrato v1
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Un emisor de humo de bengala de EX-01 (instancia del pool, <c>Prefabs/Views/Ex01_HumoBengala_Emisor.prefab</c>): el
    /// VFX <c>VFXGraphs/EX-01_HumoBengala.vfx</c> (humo, chispas y resplandor en espacio local) más una luz chica. Lo alquila
    /// <see cref="Ex01_HumoBengalaView"/> por cada bengala encendida en su posición; <see cref="Stop"/> corta la emisión y el
    /// emisor vuelve al pool cuando ya no puede quedar humo (vida máxima + 0,5 s). Todo con el reloj del ámbito.
    /// </summary>
    public sealed class SignalSmokeEmitterView : CueViewBehaviour, IPooledView
    {
        public const string IgniteEvent = "Encender";
        public const string SmokeColorProperty = "ColorHumo";
        public const string DensityProperty = "Densidad";
        public const string SparkRateProperty = "TasaChispas";
        public const string SparkColorProperty = "ColorChispa";
        public const string WindProperty = "Viento";
        public const string TopHeightProperty = "AlturaTope";
        public const string SmokeAgeProperty = "EdadHumo";
        public const string GlowProperty = "Brillo";

        /// <summary>Updates entre Play y el evento (el 2.º cae siempre en un cuadro posterior a la activación).</summary>
        public const int EventDelayUpdates = 2;

        /// <summary>Segundos en que el resplandor se apaga después de <see cref="Stop"/>.</summary>
        public const float GlowFadeSeconds = 0.3f;

        private static readonly int IgniteEventId = Shader.PropertyToID(IgniteEvent);
        private static readonly int SmokeColorId = Shader.PropertyToID(SmokeColorProperty);
        private static readonly int DensityId = Shader.PropertyToID(DensityProperty);
        private static readonly int SparkRateId = Shader.PropertyToID(SparkRateProperty);
        private static readonly int SparkColorId = Shader.PropertyToID(SparkColorProperty);
        private static readonly int WindId = Shader.PropertyToID(WindProperty);
        private static readonly int TopHeightId = Shader.PropertyToID(TopHeightProperty);
        private static readonly int SmokeAgeId = Shader.PropertyToID(SmokeAgeProperty);
        private static readonly int GlowId = Shader.PropertyToID(GlowProperty);

        [SerializeField] private VisualEffect effect;
        [SerializeField] private Light flareLight;

        private Ex01_SmokeSettings _settings;
        private Vector3 _wind;
        private int _flareId;
        private bool _playing;
        private bool _eventPending;
        private bool _stopping;
        private int _updatesSincePlay;
        private float _startedAt;
        private float _stoppedAt;
        private float _lastClock;
        private int _stillFrames;

        public VisualEffect Effect => effect;

        public Light FlareLight => flareLight;

        /// <summary>Bengala que reproduce (0 si está libre).</summary>
        public int FlareId => _flareId;

        /// <summary>Entre <see cref="Play"/> y la devolución al pool (también mientras se apaga).</summary>
        public bool IsPlaying => _playing;

        /// <summary>true si sigue emitiendo humo (encendida y sin <see cref="Stop"/>).</summary>
        public bool IsEmitting => _playing && !_stopping;

        /// <summary>true entre <see cref="Stop"/> y la devolución.</summary>
        public bool IsStopping => _playing && _stopping;

        public bool IsEventPending => _eventPending;

        /// <summary>Ajustes de la bengala en curso.</summary>
        public Ex01_SmokeSettings Settings => _settings;

        /// <summary>Para el builder.</summary>
        public void Configure(VisualEffect visualEffect, Light lightComponent)
        {
            effect = visualEffect;
            flareLight = lightComponent;
        }

        /// <summary>Enciende la bengala: fija colores, tope y viento; la emisión arranca con el evento (2.º Update).</summary>
        public void Play(int flareId, in Ex01_SmokeSettings settings, Vector3 wind)
        {
            _flareId = flareId;
            _settings = settings;
            _wind = wind;
            _playing = true;
            _stopping = false;
            _eventPending = true;
            _updatesSincePlay = 0;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _lastClock = _startedAt;
            _stillFrames = 0;

            if (effect != null)
            {
                effect.pause = false;
                effect.SetVector4(SmokeColorId, settings.SmokeColor);
                effect.SetVector4(SparkColorId, settings.SparkColor);
                effect.SetFloat(DensityId, 0f);
                effect.SetFloat(SparkRateId, 0f);
                effect.SetFloat(TopHeightId, settings.TopHeight);
                effect.SetFloat(SmokeAgeId, settings.ActiveSmokeAge);
                effect.SetFloat(GlowId, 0f);
                ApplyWind();
            }

            if (flareLight != null)
            {
                flareLight.color = settings.SparkColor;
                flareLight.range = settings.LightRange;
                flareLight.intensity = 0f;
                flareLight.enabled = false;
            }
        }

        /// <summary>Corta la emisión; el humo que ya salió sigue su vida y el emisor vuelve al pool al terminar.</summary>
        public void Stop()
        {
            if (!_playing || _stopping)
            {
                return;
            }

            _stopping = true;
            _eventPending = false;
            _stoppedAt = IsBound ? Context.Clock.Time : 0f;
            if (effect != null)
            {
                effect.SetFloat(DensityId, 0f);
                effect.SetFloat(SparkRateId, 0f);
            }

            if (flareLight != null)
            {
                flareLight.enabled = false;
            }
        }

        /// <summary>Nuevo viento (m/s).</summary>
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
                effect.SetVector3(WindId, Ex01_HumoBengalaMath.SmokeForce(_wind, _settings.Buoyancy));
            }
        }

        protected override void OnBind()
        {
            OnReset();
        }

        protected override void OnReset()
        {
            StopNow();
        }

        protected override void OnUnbind()
        {
            StopNow();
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
                effect.SetFloat(DensityId, _settings.SmokeRate);
                effect.SetFloat(SparkRateId, _settings.SparkRate);
                effect.SendEvent(IgniteEventId);
                if (flareLight != null)
                {
                    flareLight.enabled = true;
                }
            }

            float now = Context.Clock.Time;
            float t = now - _startedAt;
            float flicker = Ex01_HumoBengalaMath.Flicker(t, _flareId, _settings.FlickerAmount, _settings.FlickerHz);
            if (_stopping)
            {
                float sinceStop = now - _stoppedAt;
                float fade = 1f - Mathf.Clamp01(sinceStop / GlowFadeSeconds);
                effect.SetFloat(GlowId, _settings.GlowIntensity * flicker * fade);
                effect.SetFloat(SmokeAgeId, Ex01_HumoBengalaMath.SmokeAge(true, sinceStop, _settings.ActiveSmokeAge, _settings.SmokeLifetimeMax));
            }
            else
            {
                effect.SetFloat(GlowId, _settings.GlowIntensity * flicker);
                if (flareLight != null)
                {
                    flareLight.intensity = _settings.LightIntensity * flicker;
                }
            }

            // INT-3: el VFX avanza con el reloj del ámbito (ver VfxClockStep; en batch el tiempo real no alcanza).
            float delta = now - _lastClock;
            _lastClock = now;
            _stillFrames = delta > 0f ? 0 : _stillFrames + 1;
            VfxClockStep.Advance(effect, delta);
        }

        private void StopNow()
        {
            _playing = false;
            _stopping = false;
            _eventPending = false;
            _flareId = 0;
            if (effect != null)
            {
                effect.SetFloat(DensityId, 0f);
                effect.SetFloat(SparkRateId, 0f);
                if (effect.isActiveAndEnabled)
                {
                    effect.pause = false;
                    effect.Reinit();
                }
            }

            if (flareLight != null)
            {
                flareLight.intensity = 0f;
                flareLight.enabled = false;
            }
        }

        public void OnRent()
        {
            _playing = false;
            _stopping = false;
            _eventPending = false;
            if (effect != null)
            {
                effect.pause = false;
                effect.SetFloat(DensityId, 0f);
                effect.SetFloat(SparkRateId, 0f);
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

                return _stopping && Context.Clock.Time - _stoppedAt >= Ex01_HumoBengalaMath.DrainSeconds(_settings.SmokeLifetimeMax);
            }
        }

        public void OnReturn()
        {
            StopNow();
        }
    }
}
