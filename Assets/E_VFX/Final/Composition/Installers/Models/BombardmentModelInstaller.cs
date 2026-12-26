// VFXFinal · WP-13B · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala BombardmentModel en el ámbito (una sola vez, aunque aparezca en varias listas).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Modelos/Bombardeo", fileName = "BombardmentModelInstaller")]
    public sealed class BombardmentModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public BombardmentSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private BombardmentSettings settings = BombardmentSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public BombardmentSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Bombardment";

        public override int Order => 35;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new BombardmentModel(context.Domain, context.Scheduler, context.Port<ISurfaceProbe>(), Settings);
            context.Own(model);
        }
    }
}
