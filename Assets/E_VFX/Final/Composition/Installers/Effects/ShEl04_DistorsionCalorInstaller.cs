// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-EL-04 (distorsión de calor). No crea modelos: el fuego (GrenadeModel con sus áreas,
    /// CombustionModel con sus nodos) viene por sus propios instaladores.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-EL-04 Distorsión de calor", fileName = "ShEl04_DistorsionCalorInstaller")]
    public sealed class ShEl04_DistorsionCalorInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public ShEl04_DistorsionCalorControllerSettings Settings = ShEl04_DistorsionCalorControllerSettings.CreateDefault();

        public override string Key => "ShEl04";

        public override int Order => 100;

        public override string EffectCode => "SH-EL-04";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShEl04_DistorsionCalorController(context.Domain, context.Cues, context.Clock, context.Log, context.Scheduler, Settings));
        }
    }
}
