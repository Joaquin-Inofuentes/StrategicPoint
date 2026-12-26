// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="ObjectiveMirrorModel"/> desde un asset (objetivos y misiones del guion del juego). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="ObjectiveMirrorInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Espejo de objetivos", fileName = "ObjectiveMirrorModelInstaller")]
    public sealed class ObjectiveMirrorModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public ObjectiveMirrorSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private ObjectiveMirrorSettings settings = ObjectiveMirrorSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public ObjectiveMirrorSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => ObjectiveMirrorInstaller.ModelKey;

        public override int Order => ObjectiveMirrorInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new ObjectiveMirrorInstaller(Settings).Install(context);
        }
    }
}
