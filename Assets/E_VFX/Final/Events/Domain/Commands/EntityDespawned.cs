// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Baja de una entidad: los modelos olvidan su estado.</summary>
    public readonly struct EntityDespawned : IDomainCommand
    {
        /// <summary>Entidad que se da de baja.</summary>
        public readonly EntityId Id;

        public EntityDespawned(EntityId id)
        {
            Id = id;
        }
    }
}
