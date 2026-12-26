// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Medalla de logro (LG-09).</summary>
    public readonly struct MedalToastCue : ICue
    {
        /// <summary>Qué logro (decide el emblema).</summary>
        public readonly AchievementId Id;

        /// <summary>Bronce, plata u oro.</summary>
        public readonly MedalTier Tier;

        public MedalToastCue(AchievementId id, MedalTier tier)
        {
            Id = id;
            Tier = tier;
        }
    }
}
