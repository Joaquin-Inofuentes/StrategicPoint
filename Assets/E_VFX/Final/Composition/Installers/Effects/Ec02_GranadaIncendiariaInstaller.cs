// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de EC-02 (granada, charco de fuego, sacudida y quemado de los soldados). Los modelos
    /// (Grenade, Explosion, Combustion, Vitals, SoldierLifecycle) y los atómicos que compone vienen por sus propios
    /// instaladores en la estación.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EC-02 Granada incendiaria", fileName = "Ec02_GranadaIncendiariaInstaller")]
    public sealed class Ec02_GranadaIncendiariaInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller (la gravedad tiene que coincidir con la del GrenadeModel).")]
        public Ec02_GranadaIncendiariaControllerSettings Settings = Ec02_GranadaIncendiariaControllerSettings.CreateDefault();

        public override string Key => "Ec02_GranadaIncendiaria";

        public override int Order => 150;

        public override string EffectCode => "EC-02";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new Ec02_GranadaIncendiariaController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
            context.AddTickable(controller);
        }
    }
}
