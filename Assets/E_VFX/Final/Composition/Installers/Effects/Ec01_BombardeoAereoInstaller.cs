// VFXFinal · A8 · contrato v1
using System;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Events.Domain.Ports;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de EC-01 (silbido, marca en el piso, sacudida). Los modelos (Bombardment, Explosion,
    /// SignalSmoke, Destructible, Crater) y los controllers de los atómicos vienen por sus propios instaladores en la
    /// lista del ámbito. El observador sale del puerto <see cref="IViewerProbe"/>; si el ámbito no lo tiene, la
    /// sacudida no se atenúa por distancia (se avisa).
    /// </summary>
    public sealed class Ec01_BombardeoAereoInstaller : EffectInstallerAsset
    {
        public Ec01_BombardeoAereoControllerSettings Settings = Ec01_BombardeoAereoControllerSettings.CreateDefault();

        public override string Key => "Ec01_BombardeoAereo";

        public override int Order => 150;

        public override string EffectCode => "EC-01";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            IViewerProbe viewer = null;
            try
            {
                viewer = context.Port<IViewerProbe>();
            }
            catch (InvalidOperationException)
            {
                context.Log.Warn("Ec01_BombardeoAereoInstaller: el ámbito no tiene IViewerProbe; la sacudida no se atenúa por distancia.");
            }

            context.Own(new Ec01_BombardeoAereoController(context.Domain, context.Cues, context.Clock, context.Log, viewer, Settings));
        }
    }
}
