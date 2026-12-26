// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Controller de la baja confirmada (LG-03, efecto 32). Traduce <see cref="KillConfirmed"/> en
    /// <see cref="KillConfirmCue"/> y en el sonido <see cref="SoundId.KillConfirm"/>:
    /// <list type="bullet">
    /// <item><see cref="KillConfirmed"/> sólo lo publica <c>HitAttributionModel</c> y sólo para bajas del jugador: cada
    /// uno da un cue (cada baja es un evento discreto, se publica siempre).</item>
    /// <item>Número: los puntos si la baja trae puntos y <see cref="Lg03BajaSettings.PreferPoints"/>; si no, la distancia
    /// del disparo redondeada a metros (anexo E SP, 1). Siempre entre 0 y <see cref="Lg03BajaSettings.MaxValue"/>.</item>
    /// <item>El sonido sale por el mismo bus que el cue: si el efecto está apagado en la compuerta, no suena.</item>
    /// </list>
    /// </summary>
    public sealed class Lg03BajaController : ControllerBase
    {
        private readonly Lg03BajaSettings _settings;

        public Lg03BajaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Lg03BajaSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<KillConfirmed>(OnKillConfirmed);
        }

        /// <summary>Ajustes efectivos (ya corregidos).</summary>
        public Lg03BajaSettings Settings => _settings;

        /// <summary>Cuántos <see cref="KillConfirmCue"/> publicó (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>
        /// Número que muestra el puntaje flotante y si son metros. Puro: lo prueban los tests sin escena.
        /// </summary>
        public static int ValueFor(int points, float distance, in Lg03BajaSettings settings, out bool isMeters)
        {
            int max = settings.MaxValue > 0 ? settings.MaxValue : 999;
            if (settings.PreferPoints && points > 0)
            {
                isMeters = false;
                return points < max ? points : max;
            }

            isMeters = true;
            if (!(distance > 0f) || float.IsInfinity(distance))
            {
                return 0;
            }

            int meters = Mathf.RoundToInt(distance);
            return meters < max ? meters : max;
        }

        private void OnKillConfirmed(in KillConfirmed fact)
        {
            bool headshot = fact.Zone == HitZone.Head;
            int value = ValueFor(fact.Points, fact.Distance, in _settings, out bool meters);
            var cue = new KillConfirmCue(fact.Position, value, meters, headshot);
            PublishedCount++;
            Cues.Publish(in cue);

            if (_settings.PlaySound && _settings.Volume01 > 0f)
            {
                var sound = new SoundCue(SoundId.KillConfirm, fact.Position, _settings.Volume01,
                    headshot ? _settings.HeadshotPitch : _settings.Pitch);
                Cues.Publish(in sound);
            }
        }
    }
}
