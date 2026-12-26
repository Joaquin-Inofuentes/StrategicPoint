// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Se desbloqueó un logro (una sola vez por perfil). Lo publica AchievementModel. Hecho del contrato v2-SP: un
    /// solo dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct AchievementUnlocked : IDomainEvent
    {
        /// <summary>Qué logro.</summary>
        public readonly AchievementId Id;

        /// <summary>Nivel de la medalla.</summary>
        public readonly MedalTier Tier;

        public AchievementUnlocked(AchievementId id, MedalTier tier)
        {
            Id = id;
            Tier = tier;
        }
    }
}
