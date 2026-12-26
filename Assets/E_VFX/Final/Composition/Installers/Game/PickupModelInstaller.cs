// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="PickupModel"/> desde un asset (objetos levantados sin contar dos veces (LG-07)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="PickupInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Objetos levantados", fileName = "PickupModelInstaller")]
    public sealed class PickupModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public PickupSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private PickupSettings settings = PickupSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public PickupSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => PickupInstaller.ModelKey;

        public override int Order => PickupInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new PickupInstaller(Settings).Install(context);
        }
    }
}
