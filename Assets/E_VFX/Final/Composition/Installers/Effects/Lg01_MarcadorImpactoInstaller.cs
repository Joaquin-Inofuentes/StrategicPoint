// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador (asset) del marcador de impacto (LG-01): los ajustes del controller quedan serializados acá
    /// (<c>Data/Installers/Effects/Lg01_MarcadorImpactoInstaller.asset</c>). Instala lo mismo que
    /// <see cref="Lg01_MarcadorImpactoEffectInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-01 Marcador de impacto", fileName = "Lg01_MarcadorImpactoInstaller")]
    public sealed class Lg01_MarcadorImpactoInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (daño de referencia, tamaño mínimo y sonido).")]
        public Lg01_MarcadorImpactoControllerSettings Settings = Lg01_MarcadorImpactoControllerSettings.CreateDefault();

        public override string Key => Lg01_MarcadorImpactoEffectInstaller.InstallerKey;

        public override int Order => Lg01_MarcadorImpactoEffectInstaller.InstallOrder;

        public override string EffectCode => Lg01_MarcadorImpactoEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            Lg01_MarcadorImpactoEffectInstaller.InstallInto(context, Settings);
        }
    }
}
