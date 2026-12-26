// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala BallisticsModel en el ámbito (una sola vez, aunque aparezca en varias listas).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Modelos/Balística", fileName = "BallisticsModelInstaller")]
    public sealed class BallisticsModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public BallisticsSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private BallisticsSettings settings = BallisticsSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public BallisticsSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Ballistics";

        public override int Order => 37;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new BallisticsModel(context.Domain, context.Port<ISpatialQuery>(), Settings);
            context.Own(model);
        }
    }
}
