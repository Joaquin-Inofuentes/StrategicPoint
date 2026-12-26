// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="OutlineModel"/> como asset. Registro de contornos (OutlineModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "OutlineSettings", menuName = "VFXFinal/Gameplay/Outline")]
    public sealed class OutlineSettingsAsset : ScriptableObject
    {
        public OutlineSettings Settings = OutlineSettings.CreateDefault();
    }
}
