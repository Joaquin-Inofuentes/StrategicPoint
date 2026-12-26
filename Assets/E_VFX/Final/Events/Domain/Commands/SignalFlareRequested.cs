// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de bengala de humo de señal (lo escucha SignalSmokeModel).</summary>
    public readonly struct SignalFlareRequested : IDomainCommand
    {
        /// <summary>Posición de la bengala (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Color del humo.</summary>
        public readonly SignalColor Color;

        /// <summary>Duración del humo.</summary>
        public readonly float DurationSeconds;

        public SignalFlareRequested(Vector3 position, SignalColor color, float durationSeconds)
        {
            Position = position;
            Color = color;
            DurationSeconds = durationSeconds;
        }
    }
}
