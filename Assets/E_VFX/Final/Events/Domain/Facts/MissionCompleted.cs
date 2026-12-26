// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Terminó una misión. Lo publica ObjectiveMirrorModel con los datos del juego. Hecho del contrato v2-SP: un solo
    /// dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct MissionCompleted : IDomainEvent
    {
        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Duración, en segundos (EstadisticasDeMision).</summary>
        public readonly float Seconds;

        /// <summary>Bajas del jugador.</summary>
        public readonly int Kills;

        /// <summary>Tiros a la cabeza del jugador.</summary>
        public readonly int Headshots;

        /// <summary>Mejor racha en la misión.</summary>
        public readonly int BestStreak;

        /// <summary>Puntaje (0 sin puntaje instalado).</summary>
        public readonly int Score;

        public MissionCompleted(int missionId, float seconds, int kills, int headshots, int bestStreak, int score)
        {
            MissionId = missionId;
            Seconds = seconds;
            Kills = kills;
            Headshots = headshots;
            BestStreak = bestStreak;
            Score = score;
        }
    }
}
