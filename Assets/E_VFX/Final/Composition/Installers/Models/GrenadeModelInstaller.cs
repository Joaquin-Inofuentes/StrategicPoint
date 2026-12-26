// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala GrenadeModel en el ámbito (una sola vez, aunque aparezca en varias listas).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Modelos/Granada", fileName = "GrenadeModelInstaller")]
    public sealed class GrenadeModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public GrenadeSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private GrenadeSettings settings = GrenadeSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public GrenadeSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Grenade";

        public override int Order => 36;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new GrenadeModel(context.Domain, context.Clock, context.Scheduler, context.Port<ISurfaceProbe>(), Settings);
            context.Own(model);
            context.AddTickable(model);
        }
    }
}
