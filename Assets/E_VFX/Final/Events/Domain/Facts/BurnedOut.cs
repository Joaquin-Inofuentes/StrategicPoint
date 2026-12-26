// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Un nodo terminó de quemarse.</summary>
    public readonly struct BurnedOut : IDomainEvent
    {
        /// <summary>Nodo consumido.</summary>
        public readonly EntityId Id;

        public BurnedOut(EntityId id)
        {
            Id = id;
        }
    }
}
