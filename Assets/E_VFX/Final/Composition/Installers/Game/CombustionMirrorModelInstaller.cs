// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="CombustionMirrorModel"/> desde un asset (el fuego del juego (reemplaza a CombustionModel)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="CombustionMirrorInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Espejo de fuego", fileName = "CombustionMirrorModelInstaller")]
    public sealed class CombustionMirrorModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public CombustionMirrorSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private CombustionMirrorSettings settings = CombustionMirrorSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public CombustionMirrorSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => CombustionMirrorInstaller.ModelKey;

        public override int Order => CombustionMirrorInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new CombustionMirrorInstaller(Settings).Install(context);
        }
    }
}
