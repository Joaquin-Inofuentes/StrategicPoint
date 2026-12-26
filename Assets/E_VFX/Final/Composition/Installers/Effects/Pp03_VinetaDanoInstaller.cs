// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// PP-03 · Viñeta roja de daño: instala <see cref="Pp03_VinetaDanoController"/> con sus ajustes. El controller
    /// avanza en el tiempo (la quemadura vuelve a 0 tras un segundo sin fuego), así que también se agrega como tickable.
    /// No crea modelos: VitalsModel y CombustionModel llegan por sus instaladores en la lista de la estación.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/PP-03 Viñeta de daño", fileName = "Pp03_VinetaDanoInstaller")]
    public sealed class Pp03_VinetaDanoInstaller : EffectInstallerAsset
    {
        public Pp03_VinetaDanoControllerSettings Settings = Pp03_VinetaDanoControllerSettings.CreateDefault();

        public override string Key => "Pp03_VinetaDano";

        public override int Order => 100;

        public override string EffectCode => "PP-03";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new Pp03_VinetaDanoController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
            context.AddTickable(controller);
        }
    }
}
