// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Un cráter salió del anillo de capacidad.</summary>
    public readonly struct CraterRecycled : IDomainEvent
    {
        /// <summary>Identificador del cráter reciclado.</summary>
        public readonly int CraterId;

        public CraterRecycled(int craterId)
        {
            CraterId = craterId;
        }
    }
}
