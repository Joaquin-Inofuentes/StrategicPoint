// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Empezó una bengala de humo de señal.</summary>
    public readonly struct SignalFlareStarted : IDomainEvent
    {
        /// <summary>Identificador de la bengala.</summary>
        public readonly int FlareId;

        /// <summary>Posición (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Color del humo.</summary>
        public readonly SignalColor Color;

        /// <summary>Duración.</summary>
        public readonly float DurationSeconds;

        public SignalFlareStarted(int flareId, Vector3 position, SignalColor color, float durationSeconds)
        {
            FlareId = flareId;
            Position = position;
            Color = color;
            DurationSeconds = durationSeconds;
        }
    }
}
