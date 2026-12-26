// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-TR-03 (llamas). No crea modelos: la combustión (CombustionModel) y la granada
    /// incendiaria (GrenadeModel, que publica FireAreaStarted/Ended) vienen por sus propios instaladores; el WindCue lo
    /// publica el WindCueInstaller compartido.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-TR-03 Llamas", fileName = "ShTr03_LlamasInstaller")]
    public sealed class ShTr03_LlamasInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public ShTr03_LlamasControllerSettings Settings = ShTr03_LlamasControllerSettings.CreateDefault();

        public override string Key => "ShTr03";

        public override int Order => 100;

        public override string EffectCode => "SH-TR-03";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShTr03_LlamasController(context.Domain, context.Cues, context.Clock, context.Log, context.Random, Settings));
        }
    }
}
