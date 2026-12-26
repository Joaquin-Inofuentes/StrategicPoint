// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="SoldierLifecycleModel"/> como asset. Ciclo de vida del soldado (SoldierLifecycleModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "SoldierLifecycleSettings", menuName = "VFXFinal/Gameplay/SoldierLifecycle")]
    public sealed class SoldierLifecycleSettingsAsset : ScriptableObject
    {
        public SoldierLifecycleSettings Settings = SoldierLifecycleSettings.CreateDefault();
    }
}
