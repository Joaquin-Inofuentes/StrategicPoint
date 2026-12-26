// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="DestructibleModel"/> como asset. Integridad y etapas de destruibles (DestructibleModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "DestructibleSettings", menuName = "VFXFinal/Gameplay/Destructible")]
    public sealed class DestructibleSettingsAsset : ScriptableObject
    {
        public DestructibleSettings Settings = DestructibleSettings.CreateDefault();
    }
}
