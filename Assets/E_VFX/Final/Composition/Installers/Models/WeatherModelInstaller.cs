// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala WeatherModel en el ámbito (una sola vez, aunque aparezca en varias listas).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Modelos/Clima", fileName = "WeatherModelInstaller")]
    public sealed class WeatherModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public WeatherSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private WeatherSettings settings = WeatherSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public WeatherSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Weather";

        public override int Order => 6;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new WeatherModel(context.Domain, context.Clock, Settings);
            context.Own(model);
            context.AddTickable(model);
        }
    }
}
