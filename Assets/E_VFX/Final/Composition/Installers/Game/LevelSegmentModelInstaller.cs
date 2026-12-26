// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="LevelSegmentModel"/> desde un asset (el tramo del nivel y su clima). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="LevelSegmentInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Tramo del nivel", fileName = "LevelSegmentModelInstaller")]
    public sealed class LevelSegmentModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public LevelSegmentSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private LevelSegmentSettings settings = LevelSegmentSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public LevelSegmentSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => LevelSegmentInstaller.ModelKey;

        public override int Order => LevelSegmentInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new LevelSegmentInstaller(Settings).Install(context);
        }
    }
}
