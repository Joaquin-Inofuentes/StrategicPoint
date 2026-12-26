// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Un destruible llegó a integridad 0.</summary>
    public readonly struct DestructibleDestroyed : IDomainEvent
    {
        /// <summary>Destruible.</summary>
        public readonly EntityId Id;

        /// <summary>Material.</summary>
        public readonly SurfaceKind Material;

        /// <summary>Posición (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Tipo del daño final.</summary>
        public readonly DamageKind Cause;

        public DestructibleDestroyed(EntityId id, SurfaceKind material, Vector3 position, DamageKind cause)
        {
            Id = id;
            Material = material;
            Position = position;
            Cause = cause;
        }
    }
}
