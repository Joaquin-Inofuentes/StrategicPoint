// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de EX-05 (Cráteres del bombardeo). El CraterModel viene por su propio instalador en la lista
    /// del ámbito. Lo reutiliza EC-01 (misma Key: se instala una sola vez).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-05 Cráteres", fileName = "Ex05_CrateresInstaller")]
    public sealed class Ex05_CrateresInstaller : EffectInstallerAsset
    {
        public Ex05_CrateresControllerSettings Settings = Ex05_CrateresControllerSettings.CreateDefault();

        public override string Key => "Ex05_Crateres";

        public override int Order => 100;

        public override string EffectCode => "EX-05";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new Ex05_CrateresController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
        }
    }
}
