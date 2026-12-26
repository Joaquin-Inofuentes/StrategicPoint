// VFXFinal · WP-13A · contrato v1
using DaVinci.VFXFinal.Config.Gameplay;
using DaVinci.VFXFinal.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala <see cref="OutlineModel"/> en el ámbito (una sola vez por ámbito, idempotente por <see cref="Key"/>).
    /// Los ajustes salen de <see cref="SettingsAsset"/> si está asignado y, si no, de los ajustes embebidos.
    /// </summary>
    public sealed class OutlineModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes (opcional). Si está vacío se usan los ajustes embebidos de abajo.")]
        public OutlineSettingsAsset SettingsAsset;

        [SerializeField]
        private OutlineSettings settings = OutlineSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si está asignado; si no, los embebidos. El set escribe los embebidos.</summary>
        public OutlineSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => "Outline";

        public override int Order => 40;

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            var model = new OutlineModel(context.Domain, Settings);
            context.Own(model);
        }
    }
}
