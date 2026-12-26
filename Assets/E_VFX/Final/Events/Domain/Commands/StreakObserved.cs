// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Estado de la racha del juego (RachaDeBajas, sondeo a 10 Hz). StreakMirrorModel lo convierte en StreakChanged o
    /// StreakEnded. Comando del contrato v2-SP: lo publica sólo el puente (SpStreakProbe).
    /// </summary>
    public readonly struct StreakObserved : IDomainCommand
    {
        /// <summary>Soldado del jugador.</summary>
        public readonly EntityId Player;

        /// <summary>Bajas seguidas (Racha).</summary>
        public readonly int Level;

        /// <summary>Furia activa (FuriaActiva).</summary>
        public readonly bool FuryActive;

        /// <summary>Segundos de furia que quedan (FuriaRestante; 0 sin furia).</summary>
        public readonly float FurySecondsLeft;

        public StreakObserved(EntityId player, int level, bool furyActive, float furySecondsLeft)
        {
            Player = player;
            Level = level;
            FuryActive = furyActive;
            FurySecondsLeft = furySecondsLeft;
        }
    }
}
