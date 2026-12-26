// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// El jugador pasó a controlar otro soldado (PossessionChangedEvent). HitAttributionModel lo usa para saber qué
    /// cuenta como "el jugador". Comando del contrato v2-SP: lo publica sólo el puente (SpPlayerAdapter).
    /// </summary>
    public readonly struct PlayerEntityChanged : IDomainCommand
    {
        /// <summary>Soldado anterior (EntityId.None al arrancar).</summary>
        public readonly EntityId Previous;

        /// <summary>Soldado que controla ahora.</summary>
        public readonly EntityId Current;

        public PlayerEntityChanged(EntityId previous, EntityId current)
        {
            Previous = previous;
            Current = current;
        }
    }
}
