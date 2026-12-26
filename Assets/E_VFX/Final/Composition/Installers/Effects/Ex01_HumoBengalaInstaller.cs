// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador del humo de bengala (EX-01): crea <see cref="Ex01_HumoBengalaController"/>. SignalSmokeModel llega por su
    /// instalador; el viento, por WindModel + WindCueInstaller (la estación suma WindModelInstaller para el cambio de viento).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-01 Humo de bengala", fileName = "Ex01_HumoBengalaInstaller")]
    public sealed class Ex01_HumoBengalaInstaller : EffectInstallerAsset
    {
        public override string Key => "Ex01_HumoBengala";

        public override int Order => 100;

        public override string EffectCode => "EX-01";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ex01_HumoBengalaController(context.Domain, context.Cues, context.Clock, context.Log));
        }
    }
}
