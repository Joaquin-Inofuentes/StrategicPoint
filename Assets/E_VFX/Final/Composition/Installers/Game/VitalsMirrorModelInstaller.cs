// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="VitalsMirrorModel"/> desde un asset (la vida y la muerte que decide el juego (reemplaza a VitalsModel y SoldierLifecycleModel)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="VitalsMirrorInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Espejo de vida", fileName = "VitalsMirrorModelInstaller")]
    public sealed class VitalsMirrorModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public VitalsMirrorSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private VitalsMirrorSettings settings = VitalsMirrorSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public VitalsMirrorSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => VitalsMirrorInstaller.ModelKey;

        public override int Order => VitalsMirrorInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new VitalsMirrorInstaller(Settings).Install(context);
        }
    }
}
