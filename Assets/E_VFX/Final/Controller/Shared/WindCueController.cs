// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller
{
    /// <summary>
    /// Ajustes de presentación de <see cref="WindCueController"/>. Lo serializa el instalador; para valores
    /// iniciales usar <see cref="CreateDefault"/> (un struct en cero no es una configuración válida).
    /// </summary>
    [Serializable]
    public struct WindCueControllerSettings
    {
        /// <summary>Valor por defecto de <see cref="MaxSpeed"/> (m/s).</summary>
        public const float DefaultMaxSpeed = 10f;

        [Tooltip("Velocidad del viento (m/s) que equivale a fuerza 1 en el WindCue.")]
        [Min(0.01f)]
        public float MaxSpeed;

        public WindCueControllerSettings(float maxSpeed)
        {
            MaxSpeed = maxSpeed;
        }

        /// <summary>MaxSpeed = 10 m/s.</summary>
        public static WindCueControllerSettings CreateDefault()
        {
            return new WindCueControllerSettings(DefaultMaxSpeed);
        }
    }

    /// <summary>
    /// Controller compartido del viento: <see cref="WindChanged"/> -> <see cref="WindCue"/>.
    /// Fuerza = saturate(Speed / MaxSpeed); dirección normalizada; ráfaga recortada a 0..1.
    /// No republica si ningún valor normalizado (fuerza, ráfaga, componentes de la dirección) cambió 0,01 o más
    /// respecto del último cue enviado.
    /// </summary>
    public sealed class WindCueController : ControllerBase
    {
        /// <summary>Cambio mínimo de un valor normalizado para volver a publicar.</summary>
        public const float MinChange = 0.01f;

        private readonly float _maxSpeed;
        private bool _hasPublished;
        private WindCue _last;

        public WindCueController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, WindCueControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            if (settings.MaxSpeed > 0f && !float.IsInfinity(settings.MaxSpeed))
            {
                _maxSpeed = settings.MaxSpeed;
            }
            else
            {
                _maxSpeed = WindCueControllerSettings.DefaultMaxSpeed;
                Log.Warn("WindCueController: MaxSpeed inválido (" + settings.MaxSpeed + "); se usa "
                    + WindCueControllerSettings.DefaultMaxSpeed + " m/s. Inicializar los ajustes con CreateDefault().");
            }

            On<WindChanged>(OnWindChanged);
        }

        private void OnWindChanged(in WindChanged fact)
        {
            var cue = new WindCue(fact.Direction.normalized, Saturate(fact.Speed / _maxSpeed), Saturate(fact.Gust01));
            if (_hasPublished && !ChangedEnough(in _last, in cue))
            {
                return;
            }

            _hasPublished = true;
            _last = cue;
            Cues.Publish(in cue);
        }

        private static bool ChangedEnough(in WindCue previous, in WindCue next)
        {
            return Mathf.Abs(next.Strength01 - previous.Strength01) >= MinChange
                || Mathf.Abs(next.Gust01 - previous.Gust01) >= MinChange
                || Mathf.Abs(next.Direction.x - previous.Direction.x) >= MinChange
                || Mathf.Abs(next.Direction.y - previous.Direction.y) >= MinChange
                || Mathf.Abs(next.Direction.z - previous.Direction.z) >= MinChange;
        }

        private static float Saturate(float value)
        {
            // NaN cae en 0.
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
