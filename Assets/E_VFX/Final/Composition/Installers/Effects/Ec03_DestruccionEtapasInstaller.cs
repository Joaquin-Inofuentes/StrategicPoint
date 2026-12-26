// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador del complejo EC-03 (orden 150): crea su controller de etapas. Los controllers de los atómicos que
    /// compone (SH-OP-01, SH-OP-03, SH-TR-02, SH-EL-02, PS-02) llegan por sus propios instaladores en la estación.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasInstaller : EffectInstallerAsset
    {
        public Ec03_DestruccionEtapasControllerSettings Settings = Ec03_DestruccionEtapasControllerSettings.CreateDefault();

        public override string Key => "Ec03_DestruccionEtapas";

        public override int Order => 150;

        public override string EffectCode => "EC-03";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ec03_DestruccionEtapasController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
