// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay.Game
{
    /// <summary>
    /// Ajustes de <see cref="VitalsMirrorModel"/> como asset (la vida y la muerte que decide el juego (reemplaza a VitalsModel y SoldierLifecycleModel)). El instalador lo referencia; si no hay asset, usa los
    /// ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "VitalsMirrorSettings", menuName = "VFXFinal/Gameplay/Juego/Espejo de vida")]
    public sealed class VitalsMirrorSettingsAsset : ScriptableObject
    {
        public VitalsMirrorSettings Settings = VitalsMirrorSettings.CreateDefault();
    }
}
