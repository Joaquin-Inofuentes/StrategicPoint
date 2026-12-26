// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="GrenadeMirrorModel"/> desde un asset (las granadas de mano del juego (reemplaza a GrenadeModel)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="GrenadeMirrorInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Espejo de granadas", fileName = "GrenadeMirrorModelInstaller")]
    public sealed class GrenadeMirrorModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public GrenadeMirrorSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private GrenadeMirrorSettings settings = GrenadeMirrorSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public GrenadeMirrorSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => GrenadeMirrorInstaller.ModelKey;

        public override int Order => GrenadeMirrorInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new GrenadeMirrorInstaller(Settings).Install(context);
        }
    }
}
