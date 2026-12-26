// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="LevelSegmentModel"/> como asset (el tramo del nivel y su clima). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelSegmentSettings", menuName = "VFXFinal/Gameplay/Juego/Tramo del nivel")]
    public sealed class LevelSegmentSettingsAsset : ScriptableObject
    {
        public LevelSegmentSettings Settings = LevelSegmentSettings.CreateDefault();
    }
}
