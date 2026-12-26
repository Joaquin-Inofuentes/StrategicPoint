// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala <see cref="CraterModel"/> en el ámbito (una sola vez por ámbito, idempotente por <see cref="Key"/>).
    /// Los ajustes salen de <see cref="SettingsAsset"/> si está asignado y, si no, de los ajustes embebidos.
    /// </summary>
    public sealed class CraterModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes (opcional). Si está vacío se usan los ajustes embebidos de abajo.")]
        public CraterSettingsAsset SettingsAsset;

        [SerializeField]
        private CraterSettings settings = CraterSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si está asignado; si no, los embebidos. El set escribe los embebidos.</summary>
        public CraterSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Crater";

        public override int Order => 50;

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new CraterModel(context.Domain, Settings);
            context.Own(model);
        }
    }
}
