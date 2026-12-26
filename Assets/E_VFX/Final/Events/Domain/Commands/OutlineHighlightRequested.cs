// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de realce del contorno (por ejemplo, cuando el jugador le apunta).</summary>
    public readonly struct OutlineHighlightRequested : IDomainCommand
    {
        /// <summary>Entidad a realzar.</summary>
        public readonly EntityId Id;

        /// <summary>true = realzar; false = volver al contorno normal.</summary>
        public readonly bool On;

        public OutlineHighlightRequested(EntityId id, bool on)
        {
            Id = id;
            On = on;
        }
    }
}
