// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala el controller de SH-EL-02 (Brasas). CombustionModel y DestructibleModel llegan por sus instaladores.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-EL-02 Brasas", fileName = "ShEl02_BrasasInstaller")]
    public sealed class ShEl02_BrasasInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller (calor por causa y segundos de enfriado).")]
        public ShEl02_BrasasControllerSettings Settings = ShEl02_BrasasControllerSettings.CreateDefault();

        public override string Key => "ShEl02_Brasas";

        public override int Order => 100;

        public override string EffectCode => "SH-EL-02";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShEl02_BrasasController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
