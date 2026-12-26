// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>
    /// Ajustes de <see cref="CraterModel"/> como asset. Cráteres de las explosiones (CraterModel). El instalador lo referencia; si no hay asset, el
    /// instalador usa los ajustes embebidos en él.
    /// </summary>
    [CreateAssetMenu(fileName = "CraterSettings", menuName = "VFXFinal/Gameplay/Crater")]
    public sealed class CraterSettingsAsset : ScriptableObject
    {
        public CraterSettings Settings = CraterSettings.CreateDefault();
    }
}
