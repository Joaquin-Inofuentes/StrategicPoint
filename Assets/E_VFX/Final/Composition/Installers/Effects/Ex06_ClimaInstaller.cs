// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de EX-06 (Lluvia o ceniza). Los modelos (Weather, Wind) vienen por sus propios instaladores
    /// en la lista del ámbito.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-06 Lluvia o ceniza", fileName = "Ex06_ClimaInstaller")]
    public sealed class Ex06_ClimaInstaller : EffectInstallerAsset
    {
        public Ex06_ClimaControllerSettings Settings = Ex06_ClimaControllerSettings.CreateDefault();

        public override string Key => "Ex06_Clima";

        public override int Order => 100;

        public override string EffectCode => "EX-06";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new Ex06_ClimaController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
        }
    }
}
