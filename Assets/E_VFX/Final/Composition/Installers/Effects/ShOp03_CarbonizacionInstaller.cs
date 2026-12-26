// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala el controller de SH-OP-03 (Quemado y carbonización). CombustionModel llega por su instalador.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-OP-03 Carbonización", fileName = "ShOp03_CarbonizacionInstaller")]
    public sealed class ShOp03_CarbonizacionInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public ShOp03_CarbonizacionControllerSettings Settings = ShOp03_CarbonizacionControllerSettings.CreateDefault();

        public override string Key => "ShOp03_Carbonizacion";

        public override int Order => 100;

        public override string EffectCode => "SH-OP-03";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShOp03_CarbonizacionController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
