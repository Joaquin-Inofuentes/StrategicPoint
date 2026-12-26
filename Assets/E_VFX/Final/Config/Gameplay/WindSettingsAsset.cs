// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de WindModel como asset (los usa WindModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Viento", fileName = "WindSettings")]
    public sealed class WindSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de viento. Los campos en 0 toman el valor por defecto.")]
        public WindSettings Settings = WindSettings.CreateDefault();
    }
}
