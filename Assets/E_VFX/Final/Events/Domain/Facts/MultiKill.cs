// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Multibaja. Lo publica StreakMirrorModel. Hecho del contrato v2-SP: un solo dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct MultiKill : IDomainEvent
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Bajas dentro de la ventana.</summary>
        public readonly int Count;

        /// <summary>Dónde cayó la última (mundo).</summary>
        public readonly Vector3 Position;

        public MultiKill(EntityId player, int count, Vector3 position)
        {
            Player = player;
            Count = count;
            Position = position;
        }
    }
}
