// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-10 · Victoria: asset del instalador (lista de la estación y perfil del juego). Delega en
    /// <see cref="Lg10_VictoriaEffectInstaller"/> con los ajustes serializados.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/LG-10 Victoria", fileName = "Lg10_VictoriaInstaller")]
    public sealed class Lg10_VictoriaInstaller : EffectInstallerAsset
    {
        public Lg10_VictoriaControllerSettings Settings = Lg10_VictoriaControllerSettings.CreateDefault();

        public override string Key => Lg10_VictoriaEffectInstaller.InstallKey;

        public override int Order => Lg10_VictoriaEffectInstaller.InstallOrder;

        public override string EffectCode => Lg10_VictoriaEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            new Lg10_VictoriaEffectInstaller(Settings).Install(context);
        }
    }
}
