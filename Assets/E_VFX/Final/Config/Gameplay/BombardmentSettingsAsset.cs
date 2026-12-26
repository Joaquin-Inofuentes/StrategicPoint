// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de BombardmentModel como asset (los usa BombardmentModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Bombardeo", fileName = "BombardmentSettings")]
    public sealed class BombardmentSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de bombardeo. Los campos en 0 toman el valor por defecto.")]
        public BombardmentSettings Settings = BombardmentSettings.CreateDefault();
    }
}
