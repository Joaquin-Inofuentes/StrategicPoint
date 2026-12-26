// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Muerte de una entidad. Se publica una sola vez por entidad.</summary>
    public readonly struct EntityDied : IDomainEvent
    {
        /// <summary>Entidad que murió.</summary>
        public readonly EntityId Id;

        /// <summary>Tipo de la entidad.</summary>
        public readonly EntityKind Kind;

        /// <summary>Tipo del daño que la mató.</summary>
        public readonly DamageKind Cause;

        /// <summary>Posición al morir (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección del golpe final (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        public EntityDied(EntityId id, EntityKind kind, DamageKind cause, Vector3 position, Vector3 direction)
        {
            Id = id;
            Kind = kind;
            Cause = cause;
            Position = position;
            Direction = direction;
        }
    }
}
