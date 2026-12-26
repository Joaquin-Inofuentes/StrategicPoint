// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Rebote de una granada contra una superficie.</summary>
    public readonly struct GrenadeBounced : IDomainEvent
    {
        /// <summary>Identificador de la granada.</summary>
        public readonly int GrenadeId;

        /// <summary>Punto del rebote (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Normal de la superficie.</summary>
        public readonly Vector3 Normal;

        public GrenadeBounced(int grenadeId, Vector3 point, Vector3 normal)
        {
            GrenadeId = grenadeId;
            Point = point;
            Normal = normal;
        }
    }
}
