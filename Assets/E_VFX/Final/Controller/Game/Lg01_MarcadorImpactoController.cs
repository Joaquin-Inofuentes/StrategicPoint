// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Controller del marcador de impacto (LG-01, efecto 30). <see cref="HitConfirmed"/> (lo publica
    /// <c>HitAttributionModel</c> sólo cuando el jugador le saca vida a un soldado enemigo) ->
    /// <see cref="HitMarkerCue"/> con la zona, si mató y el tamaño relativo según el daño
    /// (<see cref="Strength01"/>), y el sonido propio del efecto (<see cref="SoundId.HitMarker"/> o
    /// <see cref="SoundId.HitMarkerKill"/>) como <see cref="SoundCue"/>: así el sonido también pasa por la compuerta del
    /// efecto (contrato v2-SP, 5). Un golpe sin tirador o sobre un blanco que no es soldado se ignora.
    /// </summary>
    public sealed class Lg01_MarcadorImpactoController : ControllerBase
    {
        private readonly Lg01_MarcadorImpactoControllerSettings _settings;
        private float _lastSoundTime = float.NegativeInfinity;

        public Lg01_MarcadorImpactoController(
            IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg01_MarcadorImpactoControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            if (settings.IsUnset)
            {
                settings = Lg01_MarcadorImpactoControllerSettings.CreateDefault();
                Log.Warn("Lg01_MarcadorImpactoController: ajustes sin configurar (todo en cero); se usan los valores por defecto.");
            }

            _settings = settings;
            On<HitConfirmed>(OnHitConfirmed);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Lg01_MarcadorImpactoControllerSettings Settings => _settings;

        /// <summary>Marcadores publicados (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Sonidos publicados.</summary>
        public int SoundCount { get; private set; }

        /// <summary>Golpes ignorados (sin tirador o sobre algo que no es soldado).</summary>
        public int SkippedCount { get; private set; }

        /// <summary>
        /// Tamaño relativo 0..1: daño / daño de referencia, nunca menos que el mínimo. Un daño inválido (NaN, negativo)
        /// da el mínimo.
        /// </summary>
        public static float Strength01(float amount, in Lg01_MarcadorImpactoControllerSettings settings)
        {
            float min = Clamp01(settings.MinStrength01);
            float reference = settings.ReferenceDamage > 0f ? settings.ReferenceDamage : 50f;
            float raw = amount > 0f ? amount / reference : 0f;
            float value = Clamp01(raw);
            return value > min ? value : min;
        }

        /// <summary>true para los blancos que muestran el marcador (los soldados; el modelo ya filtra, esto es defensa).</summary>
        public static bool IsMarkedTarget(EntityKind kind)
        {
            return kind == EntityKind.Enemy || kind == EntityKind.Soldier || kind == EntityKind.Ally;
        }

        private void OnHitConfirmed(in HitConfirmed fact)
        {
            if (fact.Shooter.IsNone || !IsMarkedTarget(fact.TargetKind))
            {
                SkippedCount++;
                return;
            }

            var cue = new HitMarkerCue(fact.Zone, fact.Lethal, Strength01(fact.Amount, in _settings));
            PublishedCount++;
            Cues.Publish(in cue);
            PlaySound(in fact);
        }

        private void PlaySound(in HitConfirmed fact)
        {
            float now = Clock.Time;
            float volume = fact.Lethal ? _settings.KillVolume01 : _settings.HitVolume01;
            if (!(volume > 0f))
            {
                return;
            }

            if (!fact.Lethal && now - _lastSoundTime < _settings.SoundCooldownSeconds)
            {
                return;
            }

            _lastSoundTime = now;
            var sound = new SoundCue(fact.Lethal ? SoundId.HitMarkerKill : SoundId.HitMarker, fact.Point, Clamp01(volume), 1f);
            SoundCount++;
            Cues.Publish(in sound);
        }

        private static float Clamp01(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
