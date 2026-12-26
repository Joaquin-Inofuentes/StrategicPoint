// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instalador del vidrio roto (SH-TR-02): crea su controller. El modelo Destructible viene por su propio instalador.</summary>
    public sealed class ShTr02_VidrioRotoInstaller : EffectInstallerAsset
    {
        public ShTr02_VidrioRotoControllerSettings Settings = ShTr02_VidrioRotoControllerSettings.CreateDefault();

        public override string Key => "ShTr02_VidrioRoto";

        public override int Order => 100;

        public override string EffectCode => "SH-TR-02";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShTr02_VidrioRotoController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
