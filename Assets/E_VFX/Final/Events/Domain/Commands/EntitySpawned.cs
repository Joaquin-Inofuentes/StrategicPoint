// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Alta de una entidad con vida (jugador, soldado, enemigo, aliado). La escuchan VitalsModel y SoldierLifecycleModel.</summary>
    public readonly struct EntitySpawned : IDomainCommand
    {
        /// <summary>Identificador de la entidad.</summary>
        public readonly EntityId Id;

        /// <summary>Tipo de entidad.</summary>
        public readonly EntityKind Kind;

        /// <summary>Vida máxima; la entidad arranca con esta vida.</summary>
        public readonly float MaxHealth;

        /// <summary>Posición de mundo al aparecer.</summary>
        public readonly Vector3 Position;

        public EntitySpawned(EntityId id, EntityKind kind, float maxHealth, Vector3 position)
        {
            Id = id;
            Kind = kind;
            MaxHealth = maxHealth;
            Position = position;
        }
    }
}
