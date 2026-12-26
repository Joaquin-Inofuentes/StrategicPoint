// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller
{
    /// <summary>
    /// Ajustes de presentación de <see cref="SoundCueController"/>. Lo serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct SoundCueControllerSettings
    {
        [Tooltip("Volumen de todos los sonidos de la tabla (0..1).")]
        [Range(0f, 1f)]
        public float Volume01;

        [Tooltip("Multiplicador de tono de todos los sonidos (1 = normal).")]
        [Min(0.01f)]
        public float Pitch;

        public SoundCueControllerSettings(float volume01, float pitch)
        {
            Volume01 = volume01;
            Pitch = pitch;
        }

        /// <summary>Volumen 1 y tono 1.</summary>
        public static SoundCueControllerSettings CreateDefault()
        {
            return new SoundCueControllerSettings(1f, 1f);
        }
    }

    /// <summary>
    /// Controller compartido de sonido: tabla fija de hechos de dominio a <see cref="SoundCue"/>.
    /// <list type="table">
    /// <item><term><see cref="ShellIncoming"/></term><description><see cref="SoundId.ShellWhistle"/>, en el punto de impacto.</description></item>
    /// <item><term><see cref="ExplosionOccurred"/></term><description><see cref="SoundId.ExplosionNear"/>, en el centro.</description></item>
    /// <item><term><see cref="GrenadeBounced"/></term><description><see cref="SoundId.GrenadeBounce"/>, en el punto del rebote.</description></item>
    /// <item><term><see cref="DestructibleDestroyed"/></term><description><see cref="SoundId.Collapse"/>, en la posición del destruible.</description></item>
    /// <item><term><see cref="SignalFlareStarted"/></term><description><see cref="SoundId.Flare"/>, en la posición de la bengala.</description></item>
    /// </list>
    /// Volumen y tono salen de los ajustes (por defecto 1 y 1). Cada hecho es un sonido: no hay limitación de frecuencia.
    /// </summary>
    public sealed class SoundCueController : ControllerBase
    {
        private readonly float _volume01;
        private readonly float _pitch;

        public SoundCueController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, SoundCueControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            if (settings.Volume01 == 0f && settings.Pitch == 0f)
            {
                SoundCueControllerSettings defaults = SoundCueControllerSettings.CreateDefault();
                _volume01 = defaults.Volume01;
                _pitch = defaults.Pitch;
                Log.Warn("SoundCueController: ajustes sin configurar (todo en cero); se usan volumen 1 y tono 1. "
                    + "Inicializar los ajustes con CreateDefault().");
            }
            else
            {
                _volume01 = settings.Volume01 > 0f ? (settings.Volume01 < 1f ? settings.Volume01 : 1f) : 0f;
                if (settings.Pitch > 0f && !float.IsInfinity(settings.Pitch))
                {
                    _pitch = settings.Pitch;
                }
                else
                {
                    _pitch = 1f;
                    Log.Warn("SoundCueController: tono inválido (" + settings.Pitch + "); se usa 1.");
                }
            }

            On<ShellIncoming>(OnShellIncoming);
            On<ExplosionOccurred>(OnExplosionOccurred);
            On<GrenadeBounced>(OnGrenadeBounced);
            On<DestructibleDestroyed>(OnDestructibleDestroyed);
            On<SignalFlareStarted>(OnSignalFlareStarted);
        }

        private void OnShellIncoming(in ShellIncoming fact)
        {
            Play(SoundId.ShellWhistle, fact.ImpactPoint);
        }

        private void OnExplosionOccurred(in ExplosionOccurred fact)
        {
            Play(SoundId.ExplosionNear, fact.Position);
        }

        private void OnGrenadeBounced(in GrenadeBounced fact)
        {
            Play(SoundId.GrenadeBounce, fact.Point);
        }

        private void OnDestructibleDestroyed(in DestructibleDestroyed fact)
        {
            Play(SoundId.Collapse, fact.Position);
        }

        private void OnSignalFlareStarted(in SignalFlareStarted fact)
        {
            Play(SoundId.Flare, fact.Position);
        }

        private void Play(SoundId id, Vector3 position)
        {
            var cue = new SoundCue(id, position, _volume01, _pitch);
            Cues.Publish(in cue);
        }
    }
}
