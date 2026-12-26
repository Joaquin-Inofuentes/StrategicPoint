// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="PickupModel"/> como asset (objetos levantados sin contar dos veces (LG-07)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "PickupSettings", menuName = "VFXFinal/Gameplay/Juego/Objetos levantados")]
    public sealed class PickupSettingsAsset : ScriptableObject
    {
        public PickupSettings Settings = PickupSettings.CreateDefault();
    }
}
