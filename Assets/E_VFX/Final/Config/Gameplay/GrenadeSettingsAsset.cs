// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de GrenadeModel como asset (los usa GrenadeModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Granada", fileName = "GrenadeSettings")]
    public sealed class GrenadeSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de granada. Los campos en 0 toman el valor por defecto.")]
        public GrenadeSettings Settings = GrenadeSettings.CreateDefault();
    }
}
