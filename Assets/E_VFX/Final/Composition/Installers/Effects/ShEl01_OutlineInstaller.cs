// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-EL-01 (<c>OutlineStateChanged</c> -> <c>OutlineStateCue</c>). El modelo
    /// (<c>OutlineModel</c>) viene por su <c>OutlineModelInstaller</c> en la lista del ámbito. Lo reutiliza EC-04.
    /// </summary>
    public sealed class ShEl01_OutlineInstaller : EffectInstallerAsset
    {
        public ShEl01_OutlineControllerSettings Settings = ShEl01_OutlineControllerSettings.CreateDefault();

        public override string Key => "ShEl01_Outline";

        public override int Order => 100;

        public override string EffectCode => "SH-EL-01";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShEl01_OutlineController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
