// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de cambio de viento (lo escucha WindModel).</summary>
    public readonly struct WindChangeRequested : IDomainCommand
    {
        /// <summary>Dirección del viento (mundo).</summary>
        public readonly Vector3 Direction;

        /// <summary>Velocidad del viento (m/s).</summary>
        public readonly float Speed;

        /// <summary>Cuánto varían las ráfagas (0..1).</summary>
        public readonly float Gustiness01;

        public WindChangeRequested(Vector3 direction, float speed, float gustiness01)
        {
            Direction = direction;
            Speed = speed;
            Gustiness01 = gustiness01;
        }
    }
}
