// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="VitalsModel"/> como asset. Vida de las entidades (VitalsModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "VitalsSettings", menuName = "VFXFinal/Gameplay/Vitals")]
    public sealed class VitalsSettingsAsset : ScriptableObject
    {
        public VitalsSettings Settings = VitalsSettings.CreateDefault();
    }
}
