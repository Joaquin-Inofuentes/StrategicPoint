// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Trazadora de un disparo.</summary>
    public readonly struct TracerSpawned : IDomainEvent
    {
        /// <summary>Inicio (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Fin (mundo).</summary>
        public readonly Vector3 End;

        /// <summary>Velocidad (m/s).</summary>
        public readonly float Speed;

        public TracerSpawned(Vector3 origin, Vector3 end, float speed)
        {
            Origin = origin;
            End = end;
            Speed = speed;
        }
    }
}
