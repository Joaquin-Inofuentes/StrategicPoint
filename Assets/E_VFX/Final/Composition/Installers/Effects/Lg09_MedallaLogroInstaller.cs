// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador (asset) de LG-09, medalla de logro. Delega en <see cref="Lg09_MedallaLogroEffectInstaller"/>. El modelo
    /// (<c>AchievementModel</c>) va en la lista del ámbito por su propio instalador (<c>AchievementModelInstaller</c>).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-09 Medalla de logro", fileName = "Lg09_MedallaLogroInstaller")]
    public sealed class Lg09_MedallaLogroInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (turno entre medallas, cola, sonido).")]
        public Lg09_MedallaLogroControllerSettings Settings = Lg09_MedallaLogroControllerSettings.CreateDefault();

        public override string Key => Lg09_MedallaLogroEffectInstaller.InstallKey;

        public override int Order => Lg09_MedallaLogroEffectInstaller.InstallOrder;

        public override string EffectCode => Lg09_MedallaLogroEffectInstaller.Code;

        public override void Install(IInstallContext context)
        {
            Lg09_MedallaLogroEffectInstaller.InstallInto(context, Settings);
        }
    }
}
