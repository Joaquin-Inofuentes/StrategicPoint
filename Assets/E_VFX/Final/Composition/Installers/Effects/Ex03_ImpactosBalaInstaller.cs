// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador de impactos de bala (EX-03): crea <see cref="Ex03_ImpactosBalaController"/>. Los impactos los resuelve
    /// BallisticsModel (su instalador lo suma la estación) en modo Hitscan contra el MockWorld.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-03 Impactos de bala", fileName = "Ex03_ImpactosBalaInstaller")]
    public sealed class Ex03_ImpactosBalaInstaller : EffectInstallerAsset
    {
        public override string Key => "Ex03_ImpactosBala";

        public override int Order => 100;

        public override string EffectCode => "EX-03";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ex03_ImpactosBalaController(context.Domain, context.Cues, context.Clock, context.Log));
        }
    }
}
