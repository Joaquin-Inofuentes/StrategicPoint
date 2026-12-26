// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Cartel de misión (LG-08). Sin cámara lenta: nadie nuestro escribe Time.timeScale.</summary>
    public readonly struct MissionBannerCue : ICue
    {
        /// <summary>Inicio, cumplida o fallida.</summary>
        public readonly BannerKind Kind;

        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Duración, en segundos.</summary>
        public readonly float Seconds;

        /// <summary>Bajas.</summary>
        public readonly int Kills;

        /// <summary>Tiros a la cabeza.</summary>
        public readonly int Headshots;

        /// <summary>Puntaje (0 sin puntaje instalado).</summary>
        public readonly int Score;

        public MissionBannerCue(BannerKind kind, int missionId, float seconds, int kills, int headshots, int score)
        {
            Kind = kind;
            MissionId = missionId;
            Seconds = seconds;
            Kills = kills;
            Headshots = headshots;
            Score = score;
        }
    }
}
