// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Logros ya desbloqueados en el perfil del jugador (al armar el ámbito, desde IAchievementStore). Comando del
    /// contrato v2-SP: lo publica sólo el puente (instalador de logros (WP-11)).
    /// </summary>
    public readonly struct AchievementProfileLoaded : IDomainCommand
    {
        /// <summary>Bit i encendido = AchievementId i desbloqueado.</summary>
        public readonly int UnlockedMask;

        public AchievementProfileLoaded(int unlockedMask)
        {
            UnlockedMask = unlockedMask;
        }
    }
}
