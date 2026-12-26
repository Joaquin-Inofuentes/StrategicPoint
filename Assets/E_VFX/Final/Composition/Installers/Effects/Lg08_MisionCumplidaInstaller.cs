// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-08 · Misión cumplida: asset del instalador (lista de la estación y perfil del juego). Delega en
    /// <see cref="Lg08_MisionCumplidaEffectInstaller"/> con los ajustes serializados.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/LG-08 Mision cumplida", fileName = "Lg08_MisionCumplidaInstaller")]
    public sealed class Lg08_MisionCumplidaInstaller : EffectInstallerAsset
    {
        public Lg08_MisionCumplidaControllerSettings Settings = Lg08_MisionCumplidaControllerSettings.CreateDefault();

        public override string Key => Lg08_MisionCumplidaEffectInstaller.InstallKey;

        public override int Order => Lg08_MisionCumplidaEffectInstaller.InstallOrder;

        public override string EffectCode => Lg08_MisionCumplidaEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            new Lg08_MisionCumplidaEffectInstaller(Settings).Install(context);
        }
    }
}
