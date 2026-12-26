// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala WindModel en el ámbito (una sola vez, aunque aparezca en varias listas).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Modelos/Viento", fileName = "WindModelInstaller")]
    public sealed class WindModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public WindSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private WindSettings settings = WindSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public WindSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Wind";

        public override int Order => 5;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new WindModel(context.Domain, context.Clock, context.Random, Settings);
            context.Own(model);
            context.AddTickable(model);
        }
    }
}
