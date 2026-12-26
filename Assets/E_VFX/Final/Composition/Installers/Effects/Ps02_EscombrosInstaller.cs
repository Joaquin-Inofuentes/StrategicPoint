// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instalador de escombros (PS-02): crea su controller. El modelo Destructible viene por su propio instalador.</summary>
    public sealed class Ps02_EscombrosInstaller : EffectInstallerAsset
    {
        public Ps02_EscombrosControllerSettings Settings = Ps02_EscombrosControllerSettings.CreateDefault();

        public override string Key => "Ps02_Escombros";

        public override int Order => 100;

        public override string EffectCode => "PS-02";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ps02_EscombrosController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
