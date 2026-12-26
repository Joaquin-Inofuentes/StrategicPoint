// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de PS-03 (Fuego y chispas). Los modelos (Combustion, Grenade) vienen por sus propios
    /// instaladores en la lista del ámbito. Lo reutilizan EX-02 y EC-02 (misma Key: se instala una sola vez).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/PS-03 Fuego y chispas", fileName = "Ps03_FuegoChispasInstaller")]
    public sealed class Ps03_FuegoChispasInstaller : EffectInstallerAsset
    {
        public Ps03_FuegoChispasControllerSettings Settings = Ps03_FuegoChispasControllerSettings.CreateDefault();

        public override string Key => "Ps03_FuegoChispas";

        public override int Order => 100;

        public override string EffectCode => "PS-03";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new Ps03_FuegoChispasController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
            context.AddTickable(controller);
        }
    }
}
