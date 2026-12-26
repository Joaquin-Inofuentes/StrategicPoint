// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="DestructibleMirrorModel"/> desde un asset (los destruibles del juego (reemplaza a DestructibleModel)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="DestructibleMirrorInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Espejo de destruibles", fileName = "DestructibleMirrorModelInstaller")]
    public sealed class DestructibleMirrorModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public DestructibleMirrorSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private DestructibleMirrorSettings settings = DestructibleMirrorSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public DestructibleMirrorSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => DestructibleMirrorInstaller.ModelKey;

        public override int Order => DestructibleMirrorInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new DestructibleMirrorInstaller(Settings).Install(context);
        }
    }
}
