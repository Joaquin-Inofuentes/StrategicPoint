// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Algo levantado, validado (sin contar dos veces). Lo publica PickupModel. Hecho del contrato v2-SP: un solo
    /// dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct ItemPickedUp : IDomainEvent
    {
        /// <summary>Quién lo levantó.</summary>
        public readonly EntityId Collector;

        /// <summary>Qué levantó.</summary>
        public readonly PickupKind Kind;

        /// <summary>Cantidad.</summary>
        public readonly int Amount;

        /// <summary>Dónde estaba (mundo).</summary>
        public readonly Vector3 Position;

        public ItemPickedUp(EntityId collector, PickupKind kind, int amount, Vector3 position)
        {
            Collector = collector;
            Kind = kind;
            Amount = amount;
            Position = position;
        }
    }
}
