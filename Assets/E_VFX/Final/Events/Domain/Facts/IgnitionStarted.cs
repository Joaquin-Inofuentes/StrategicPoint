// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Un nodo inflamable se encendió.</summary>
    public readonly struct IgnitionStarted : IDomainEvent
    {
        /// <summary>Nodo encendido.</summary>
        public readonly EntityId Id;

        /// <summary>Punto donde empezó el fuego (mundo).</summary>
        public readonly Vector3 Point;

        public IgnitionStarted(EntityId id, Vector3 point)
        {
            Id = id;
            Point = point;
        }
    }
}
