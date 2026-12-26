// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador (asset) del destello de tiro a la cabeza (LG-02): los ajustes del controller quedan serializados acá
    /// (<c>Data/Installers/Effects/Lg02_DestelloCabezaInstaller.asset</c>). Instala lo mismo que
    /// <see cref="Lg02_DestelloCabezaEffectInstaller"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-02 Destello de tiro a la cabeza", fileName = "Lg02_DestelloCabezaInstaller")]
    public sealed class Lg02_DestelloCabezaInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (volumen, intervalo mínimo y si incluye los golpes no letales).")]
        public Lg02_DestelloCabezaControllerSettings Settings = Lg02_DestelloCabezaControllerSettings.CreateDefault();

        public override string Key => Lg02_DestelloCabezaEffectInstaller.InstallerKey;

        public override int Order => Lg02_DestelloCabezaEffectInstaller.InstallOrder;

        public override string EffectCode => Lg02_DestelloCabezaEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            Lg02_DestelloCabezaEffectInstaller.InstallInto(context, Settings);
        }
    }
}
