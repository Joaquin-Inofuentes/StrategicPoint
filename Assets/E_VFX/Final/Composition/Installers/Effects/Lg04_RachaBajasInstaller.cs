// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-04 · Racha de bajas: asset del instalador (lista de la estación y perfil del juego). Delega en
    /// <see cref="Lg04_RachaBajasEffectInstaller"/> con los ajustes serializados.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/LG-04 Racha de bajas", fileName = "Lg04_RachaBajasInstaller")]
    public sealed class Lg04_RachaBajasInstaller : EffectInstallerAsset
    {
        public Lg04_RachaBajasControllerSettings Settings = Lg04_RachaBajasControllerSettings.CreateDefault();

        public override string Key => Lg04_RachaBajasEffectInstaller.InstallKey;

        public override int Order => Lg04_RachaBajasEffectInstaller.InstallOrder;

        public override string EffectCode => Lg04_RachaBajasEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            new Lg04_RachaBajasEffectInstaller(Settings).Install(context);
        }
    }
}
