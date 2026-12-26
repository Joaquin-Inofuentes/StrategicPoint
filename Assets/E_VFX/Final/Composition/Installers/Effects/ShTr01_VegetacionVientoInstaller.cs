// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-TR-01 (vegetación con viento). No crea modelos: el viento (WindModel), la combustión
    /// (CombustionModel) y, en el showcase, la granada que hace la explosión vienen por sus propios instaladores; el
    /// WindCue lo publica el WindCueInstaller compartido.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-TR-01 Vegetación con viento", fileName = "ShTr01_VegetacionVientoInstaller")]
    public sealed class ShTr01_VegetacionVientoInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public ShTr01_VegetacionVientoControllerSettings Settings = ShTr01_VegetacionVientoControllerSettings.CreateDefault();

        public override string Key => "ShTr01";

        public override int Order => 100;

        public override string EffectCode => "SH-TR-01";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShTr01_VegetacionVientoController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
