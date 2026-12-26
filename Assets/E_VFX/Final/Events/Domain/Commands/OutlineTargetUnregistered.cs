// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Baja de un objetivo con contorno.</summary>
    public readonly struct OutlineTargetUnregistered : IDomainCommand
    {
        /// <summary>Entidad que deja de tener contorno.</summary>
        public readonly EntityId Id;

        public OutlineTargetUnregistered(EntityId id)
        {
            Id = id;
        }
    }
}
