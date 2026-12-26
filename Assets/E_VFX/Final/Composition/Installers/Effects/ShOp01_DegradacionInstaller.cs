// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-OP-01 (Degradación de destruibles). No crea modelos: DestructibleModel y
    /// CombustionModel llegan por sus instaladores en la lista de la estación.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-OP-01 Degradación", fileName = "ShOp01_DegradacionInstaller")]
    public sealed class ShOp01_DegradacionInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller (radios de las marcas y paso mínimo).")]
        public ShOp01_DegradacionControllerSettings Settings = ShOp01_DegradacionControllerSettings.CreateDefault();

        public override string Key => "ShOp01_Degradacion";

        public override int Order => 100;

        public override string EffectCode => "SH-OP-01";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShOp01_DegradacionController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
