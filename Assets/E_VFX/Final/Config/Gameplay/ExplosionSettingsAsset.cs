// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de ExplosionModel como asset (los usa ExplosionModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Explosión", fileName = "ExplosionSettings")]
    public sealed class ExplosionSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de explosión. Los campos en 0 toman el valor por defecto.")]
        public ExplosionSettings Settings = ExplosionSettings.CreateDefault();
    }
}
