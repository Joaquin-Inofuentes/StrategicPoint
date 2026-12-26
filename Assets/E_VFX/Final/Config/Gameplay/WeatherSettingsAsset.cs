// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.Gameplay
{
    /// <summary>Ajustes de WeatherModel como asset (los usa WeatherModelInstaller si se le asigna uno).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Gameplay/Clima", fileName = "WeatherSettings")]
    public sealed class WeatherSettingsAsset : ScriptableObject
    {
        [Tooltip("Ajustes del modelo de clima. Los campos en 0 toman el valor por defecto.")]
        public WeatherSettings Settings = WeatherSettings.CreateDefault();
    }
}
