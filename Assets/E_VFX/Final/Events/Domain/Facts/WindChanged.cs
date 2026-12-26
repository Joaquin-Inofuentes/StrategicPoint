// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Viento vigente (WindModel lo publica como máximo 4 veces por segundo).</summary>
    public readonly struct WindChanged : IDomainEvent
    {
        /// <summary>Dirección (mundo).</summary>
        public readonly Vector3 Direction;

        /// <summary>Velocidad (m/s).</summary>
        public readonly float Speed;

        /// <summary>Ráfaga actual (0..1).</summary>
        public readonly float Gust01;

        public WindChanged(Vector3 direction, float speed, float gust01)
        {
            Direction = direction;
            Speed = speed;
            Gust01 = gust01;
        }
    }
}
