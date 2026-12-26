// VFXFinal · A5 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Pp03_VinetaDanoController"/> (los serializa el instalador). Para valores
    /// iniciales usar <see cref="CreateDefault"/>: un struct en cero no es una configuración válida.
    /// </summary>
    [Serializable]
    public struct Pp03_VinetaDanoControllerSettings
    {
        public const float DefaultMaxHit = 40f;
        public const float DefaultLowHealthThreshold = 0.5f;
        public const float DefaultBurningHoldSeconds = 1f;
        public const float DefaultMinChange = 0.01f;

        [Tooltip("Daño efectivo que equivale a un golpe de intensidad 1 en la viñeta.")]
        [Min(0.01f)]
        public float MaxHit;

        [Tooltip("Vida normalizada (0..1) por debajo de la cual empieza el latido de vida baja.")]
        [Range(0.01f, 1f)]
        public float LowHealthThreshold;

        [Tooltip("Segundos sin daño de fuego tras los que la quemadura vuelve a 0.")]
        [Min(0.01f)]
        public float BurningHoldSeconds;

        [Tooltip("Cambio mínimo de un valor normalizado para volver a publicar un cue sin golpe.")]
        [Range(0f, 0.2f)]
        public float MinChange;

        public Pp03_VinetaDanoControllerSettings(float maxHit, float lowHealthThreshold, float burningHoldSeconds, float minChange)
        {
            MaxHit = maxHit;
            LowHealthThreshold = lowHealthThreshold;
            BurningHoldSeconds = burningHoldSeconds;
            MinChange = minChange;
        }

        /// <summary>Golpe máximo 40, umbral de vida baja 0,5, quemadura 1 s, cambio mínimo 0,01.</summary>
        public static Pp03_VinetaDanoControllerSettings CreateDefault()
        {
            return new Pp03_VinetaDanoControllerSettings(DefaultMaxHit, DefaultLowHealthThreshold, DefaultBurningHoldSeconds, DefaultMinChange);
        }
    }

    /// <summary>
    /// PP-03 · Viñeta roja de daño. Traduce <see cref="DamageApplied"/> del jugador en <see cref="DamageVignetteCue"/>:
    /// <list type="bullet">
    /// <item>Sólo el daño con <c>TargetKind == Player</c>; el resto se ignora.</item>
    /// <item>Golpe = saturate(daño / MaxHit). Vida baja = saturate((Umbral - vida después) / Umbral).</item>
    /// <item>Quemándose = 1 con daño de fuego; vuelve a 0 cuando pasan <c>BurningHoldSeconds</c> sin daño de fuego
    /// (lo mide con el reloj en <see cref="Tick"/> y publica un cue sin golpe).</item>
    /// <item>Dirección del cue = de dónde vino el golpe (opuesta a la dirección de viaje del hecho).</item>
    /// <item>Un cue con golpe siempre se publica (cada golpe es un evento); uno sin golpe sólo si algún valor cambió
    /// al menos <c>MinChange</c> respecto del último publicado.</item>
    /// </list>
    /// </summary>
    public sealed class Pp03_VinetaDanoController : ControllerBase, ITickable
    {
        private readonly Pp03_VinetaDanoControllerSettings _settings;
        private bool _burning;
        private float _lastFireTime;
        private bool _hasPublished;
        private DamageVignetteCue _last;

        public Pp03_VinetaDanoController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Pp03_VinetaDanoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = Resolve(settings, log);
            On<DamageApplied>(OnDamageApplied);
        }

        /// <summary>Ajustes efectivos (con los inválidos reemplazados por los valores por defecto).</summary>
        public Pp03_VinetaDanoControllerSettings Settings => _settings;

        /// <summary>true mientras dura la quemadura (para tests).</summary>
        public bool IsBurning => _burning;

        public void Tick(float deltaTime)
        {
            if (!_burning || Clock.Time - _lastFireTime < _settings.BurningHoldSeconds)
            {
                return;
            }

            _burning = false;
            Publish(new DamageVignetteCue(0f, _last.LowHealth01, 0f, _last.WorldDirection));
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            if (fact.TargetKind != EntityKind.Player)
            {
                return;
            }

            if (fact.Kind == DamageKind.Fire)
            {
                _burning = true;
                _lastFireTime = Clock.Time;
            }

            float hit = Saturate(fact.Amount / _settings.MaxHit);
            float threshold = _settings.LowHealthThreshold;
            float low = Saturate((threshold - fact.Health01After) / threshold);
            Vector3 from = -fact.Direction;
            Vector3 direction = from.sqrMagnitude > 1e-8f ? from.normalized : Vector3.zero;
            Publish(new DamageVignetteCue(hit, low, _burning ? 1f : 0f, direction));
        }

        private void Publish(DamageVignetteCue cue)
        {
            if (_hasPublished && cue.Hit01 < _settings.MinChange && !ChangedEnough(in _last, in cue, _settings.MinChange))
            {
                return;
            }

            _hasPublished = true;
            _last = cue;
            Cues.Publish(in cue);
        }

        private static bool ChangedEnough(in DamageVignetteCue previous, in DamageVignetteCue next, float minChange)
        {
            return Mathf.Abs(next.Hit01 - previous.Hit01) >= minChange
                || Mathf.Abs(next.LowHealth01 - previous.LowHealth01) >= minChange
                || Mathf.Abs(next.Burning01 - previous.Burning01) >= minChange
                || (next.WorldDirection - previous.WorldDirection).sqrMagnitude >= minChange * minChange;
        }

        private static Pp03_VinetaDanoControllerSettings Resolve(Pp03_VinetaDanoControllerSettings settings, ILog log)
        {
            Pp03_VinetaDanoControllerSettings defaults = Pp03_VinetaDanoControllerSettings.CreateDefault();
            Pp03_VinetaDanoControllerSettings result = settings;
            bool fixedAny = false;
            if (!IsPositive(result.MaxHit)) { result.MaxHit = defaults.MaxHit; fixedAny = true; }
            if (!IsPositive(result.LowHealthThreshold) || result.LowHealthThreshold > 1f) { result.LowHealthThreshold = defaults.LowHealthThreshold; fixedAny = true; }
            if (!IsPositive(result.BurningHoldSeconds)) { result.BurningHoldSeconds = defaults.BurningHoldSeconds; fixedAny = true; }
            if (float.IsNaN(result.MinChange) || result.MinChange < 0f || result.MinChange > 1f) { result.MinChange = defaults.MinChange; fixedAny = true; }
            if (fixedAny)
            {
                log.Warn("Pp03_VinetaDanoController: ajustes inválidos reemplazados por los valores por defecto. Inicializar con CreateDefault().");
            }

            return result;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }

        private static float Saturate(float value)
        {
            // NaN cae en 0.
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
