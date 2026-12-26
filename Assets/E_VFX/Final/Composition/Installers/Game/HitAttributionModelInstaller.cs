// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Config.Gameplay.Game;
using DaVinci.VFXFinal.Model.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="HitAttributionModel"/> desde un asset (golpes y bajas del jugador (LG-01 a LG-03)). Los ajustes salen de <see cref="SettingsAsset"/> si está
    /// asignado y, si no, de los embebidos; la instalación la hace <see cref="HitAttributionInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Juego/Atribución de golpes", fileName = "HitAttributionModelInstaller")]
    public sealed class HitAttributionModelInstaller : ModelInstallerAsset
    {
        [Tooltip("Asset de ajustes opcional; si está vacío se usan los ajustes de abajo.")]
        public HitAttributionSettingsAsset SettingsAsset;

        [Tooltip("Ajustes propios del instalador (se usan cuando no hay asset).")]
        [SerializeField]
        private HitAttributionSettings settings = HitAttributionSettings.CreateDefault();

        /// <summary>Ajustes efectivos: los del asset si hay uno; si no, los propios. El set escribe los propios.</summary>
        public HitAttributionSettings Settings
        {
            get => SettingsAsset != null ? SettingsAsset.Settings : settings;
            set => settings = value;
        }

        public override string Key => HitAttributionInstaller.ModelKey;

        public override int Order => HitAttributionInstaller.InstallOrder;

        public override void Install(IInstallContext context)
        {
            new HitAttributionInstaller(Settings).Install(context);
        }
    }
}
