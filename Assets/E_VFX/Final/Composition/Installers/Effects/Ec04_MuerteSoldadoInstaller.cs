// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller propio de EC-04 (poses del soldado). Los atómicos que compone (PS-04, SH-OP-04, SH-TR-04,
    /// SH-EL-03, SH-EL-01) y los modelos (Vitals, SoldierLifecycle, Outline) van con sus propios instaladores en la
    /// estación. Clave "Ec04_MuerteSoldado": con Order 100 se suscribe antes que los atómicos (orden por clave), así la
    /// pose de cada estado sale antes que el charco o la disolución del mismo estado.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EC-04 Muerte de soldado", fileName = "Ec04_MuerteSoldadoInstaller")]
    public sealed class Ec04_MuerteSoldadoInstaller : EffectInstallerAsset
    {
        public override string Key => "Ec04_MuerteSoldado";

        public override int Order => 100;

        public override string EffectCode => "EC-04";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ec04_MuerteSoldadoController(context.Domain, context.Cues, context.Clock, context.Log));
        }
    }
}
