// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// La racha cambió de nivel o de furia. Lo publica StreakMirrorModel. Hecho del contrato v2-SP: un solo dueño por
    /// ámbito (regla I-10).
    /// </summary>
    public readonly struct StreakChanged : IDomainEvent
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Bajas seguidas.</summary>
        public readonly int Level;

        /// <summary>Mejor racha de la partida.</summary>
        public readonly int Best;

        /// <summary>Furia del juego activa.</summary>
        public readonly bool FuryActive;

        /// <summary>Segundos de furia que quedan (0 sin furia).</summary>
        public readonly float SecondsLeft;

        public StreakChanged(EntityId player, int level, int best, bool furyActive, float secondsLeft)
        {
            Player = player;
            Level = level;
            Best = best;
            FuryActive = furyActive;
            SecondsLeft = secondsLeft;
        }
    }
}
