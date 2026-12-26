// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de CombustionModel como asset (los usa CombustionModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Combustión", fileName = "CombustionSettings")]
    public sealed class CombustionSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de combustión. Los campos en 0 toman el valor por defecto.")]
        public CombustionSettings Settings = CombustionSettings.CreateDefault();
    }
}
