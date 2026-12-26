// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-06 · Objetivo cumplido: asset del instalador (lista de la estación y perfil del juego). Delega en
    /// <see cref="Lg06_ObjetivoCumplidoEffectInstaller"/> con los ajustes serializados.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/LG-06 Objetivo cumplido", fileName = "Lg06_ObjetivoCumplidoInstaller")]
    public sealed class Lg06_ObjetivoCumplidoInstaller : EffectInstallerAsset
    {
        public Lg06_ObjetivoCumplidoControllerSettings Settings = Lg06_ObjetivoCumplidoControllerSettings.CreateDefault();

        public override string Key => Lg06_ObjetivoCumplidoEffectInstaller.InstallKey;

        public override int Order => Lg06_ObjetivoCumplidoEffectInstaller.InstallOrder;

        public override string EffectCode => Lg06_ObjetivoCumplidoEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            new Lg06_ObjetivoCumplidoEffectInstaller(Settings).Install(context);
        }
    }
}
