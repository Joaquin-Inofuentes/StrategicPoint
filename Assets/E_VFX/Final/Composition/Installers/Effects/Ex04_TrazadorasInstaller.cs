// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala el controller de EX-04 (TracerSpawned -> TracerCue). El modelo (Ballistics) viene por su instalador.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-04 Trazadoras", fileName = "Ex04_TrazadorasInstaller")]
    public sealed class Ex04_TrazadorasInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public Ex04_TrazadorasControllerSettings Settings = Ex04_TrazadorasControllerSettings.CreateDefault();

        public override string Key => "Ex04_Trazadoras";

        public override int Order => 100;

        public override string EffectCode => "EX-04";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ex04_TrazadorasController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
