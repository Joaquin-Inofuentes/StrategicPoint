// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// El juego contó una multibaja (cambió RachaDeBajas.Multikill, ventana VentanaMultikill). Se publica como
    /// MultiKill. Comando del contrato v2-SP: lo publica sólo el puente (SpStreakProbe).
    /// </summary>
    public readonly struct MultiKillObserved : IDomainCommand
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Bajas dentro de la ventana (2 o más).</summary>
        public readonly int Count;

        /// <summary>Dónde cayó la última (mundo).</summary>
        public readonly Vector3 Position;

        public MultiKillObserved(EntityId player, int count, Vector3 position)
        {
            Player = player;
            Count = count;
            Position = position;
        }
    }
}
