// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador (asset) de LG-07, recoger arma o ítem. Delega en <see cref="Lg07_RecogerItemEffectInstaller"/>. El
    /// modelo (<c>PickupModel</c>) va en la lista del ámbito por su propio instalador (<c>PickupModelInstaller</c>).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-07 Recoger arma o ítem", fileName = "Lg07_RecogerItemInstaller")]
    public sealed class Lg07_RecogerItemInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (tipos que disparan, sonido).")]
        public Lg07_RecogerItemControllerSettings Settings = Lg07_RecogerItemControllerSettings.CreateDefault();

        public override string Key => Lg07_RecogerItemEffectInstaller.InstallKey;

        public override int Order => Lg07_RecogerItemEffectInstaller.InstallOrder;

        public override string EffectCode => Lg07_RecogerItemEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            Lg07_RecogerItemEffectInstaller.InstallInto(context, Settings);
        }
    }
}
