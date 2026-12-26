// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Controller del destello de tiro a la cabeza (LG-02, efecto 31). <see cref="HitConfirmed"/> con
    /// <see cref="HitZone.Head"/> -> <see cref="HeadshotBurstCue"/> en el punto exacto del impacto (en StrategicPoint
    /// viene de <c>HeadshotEvent.Point</c>) con la dirección del disparo normalizada, y el sonido propio del efecto
    /// (<see cref="SoundId.Headshot"/>) como <see cref="SoundCue"/>, para que también obedezca la compuerta. Un golpe
    /// en el cuerpo no destella. Dos tiros a la cabeza dentro de <c>MinIntervalSeconds</c> dan un solo destello.
    /// </summary>
    public sealed class Lg02_DestelloCabezaController : ControllerBase
    {
        private readonly Lg02_DestelloCabezaControllerSettings _settings;
        private float _lastBurstTime = float.NegativeInfinity;

        public Lg02_DestelloCabezaController(
            IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg02_DestelloCabezaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            if (settings.IsUnset)
            {
                settings = Lg02_DestelloCabezaControllerSettings.CreateDefault();
                Log.Warn("Lg02_DestelloCabezaController: ajustes sin configurar (todo en cero); se usan los valores por defecto.");
            }

            _settings = settings;
            On<HitConfirmed>(OnHitConfirmed);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Lg02_DestelloCabezaControllerSettings Settings => _settings;

        /// <summary>Destellos publicados (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Golpes ignorados (cuerpo, sin tirador, no letal si no se incluyen, o dentro del intervalo).</summary>
        public int SkippedCount { get; private set; }

        /// <summary>Dirección normalizada; si es nula o inválida, (0, 0, 1).</summary>
        public static Vector3 SafeDirection(Vector3 direction)
        {
            float sq = direction.x * direction.x + direction.y * direction.y + direction.z * direction.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return new Vector3(0f, 0f, 1f);
            }

            float inv = 1f / Mathf.Sqrt(sq);
            return new Vector3(direction.x * inv, direction.y * inv, direction.z * inv);
        }

        private void OnHitConfirmed(in HitConfirmed fact)
        {
            if (fact.Zone != HitZone.Head || fact.Shooter.IsNone || (!fact.Lethal && !_settings.IncludeNonLethal))
            {
                SkippedCount++;
                return;
            }

            float now = Clock.Time;
            if (now - _lastBurstTime < _settings.MinIntervalSeconds)
            {
                SkippedCount++;
                return;
            }

            _lastBurstTime = now;
            var cue = new HeadshotBurstCue(fact.Point, SafeDirection(fact.Direction));
            PublishedCount++;
            Cues.Publish(in cue);

            if (_settings.Volume01 > 0f)
            {
                var sound = new SoundCue(SoundId.Headshot, fact.Point, _settings.Volume01 < 1f ? _settings.Volume01 : 1f, 1f);
                Cues.Publish(in sound);
            }
        }
    }
}
