// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de BallisticsModel como asset (los usa BallisticsModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Balística", fileName = "BallisticsSettings")]
    public sealed class BallisticsSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de balística. Los campos en 0 toman el valor por defecto.")]
        public BallisticsSettings Settings = BallisticsSettings.CreateDefault();
    }
}
