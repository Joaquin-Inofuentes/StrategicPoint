// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="StreakMirrorModel"/> como asset (la racha y la furia del juego). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "StreakMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de racha")]
    public sealed class StreakMirrorSettingsAsset : ScriptableObject
    {
        public StreakMirrorSettings Settings = StreakMirrorSettings.CreateDefault();
    }
}
