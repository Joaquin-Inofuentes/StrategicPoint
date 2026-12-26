// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// La racha se cortó. Lo publica StreakMirrorModel. Hecho del contrato v2-SP: un solo dueño por ámbito (regla
    /// I-10).
    /// </summary>
    public readonly struct StreakEnded : IDomainEvent
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Nivel que tenía al cortarse.</summary>
        public readonly int Level;

        public StreakEnded(EntityId player, int level)
        {
            Player = player;
            Level = level;
        }
    }
}
