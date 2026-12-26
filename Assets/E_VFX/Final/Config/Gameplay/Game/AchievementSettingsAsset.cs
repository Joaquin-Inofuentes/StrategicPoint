// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="AchievementModel"/> como asset (los doce logros (LG-09)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "AchievementSettings", menuName = "VFXFinal/Gameplay/Juego/Logros")]
    public sealed class AchievementSettingsAsset : ScriptableObject
    {
        public AchievementSettings Settings = AchievementSettings.CreateDefault();
    }
}
