// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Alguien levantó algo (puente: WeaponPickedUpEvent, o un pickup de munición o de granadas que desapareció junto
    /// a un soldado: el juego no publica evento para la munición). Comando del contrato v2-SP: lo publica sólo el
    /// puente (SpPickupAdapter).
    /// </summary>
    public readonly struct PickupCollected : IDomainCommand
    {
        /// <summary>Quién lo levantó.</summary>
        public readonly EntityId Collector;

        /// <summary>Qué levantó.</summary>
        public readonly PickupKind Kind;

        /// <summary>Cantidad (balas, granadas; 1 para un arma).</summary>
        public readonly int Amount;

        /// <summary>Dónde estaba el objeto (mundo); si el juego no lo da, la posición de quien lo levantó.</summary>
        public readonly Vector3 Position;

        public PickupCollected(EntityId collector, PickupKind kind, int amount, Vector3 position)
        {
            Collector = collector;
            Kind = kind;
            Amount = amount;
            Position = position;
        }
    }
}
