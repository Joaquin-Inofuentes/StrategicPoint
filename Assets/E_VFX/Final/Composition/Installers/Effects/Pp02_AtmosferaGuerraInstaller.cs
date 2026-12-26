// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra: instala <see cref="Pp02_AtmosferaGuerraController"/> con sus ajustes. No
    /// crea modelos: WeatherModel y WindModel llegan por sus instaladores (el viento llega a la vista como WindCue, por
    /// el WindCueInstaller compartido que la estación agrega siempre).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/PP-02 Atmósfera de guerra", fileName = "Pp02_AtmosferaGuerraInstaller")]
    public sealed class Pp02_AtmosferaGuerraInstaller : EffectInstallerAsset
    {
        public Pp02_AtmosferaGuerraControllerSettings Settings = Pp02_AtmosferaGuerraControllerSettings.CreateDefault();

        public override string Key => "Pp02_AtmosferaGuerra";

        public override int Order => 100;

        public override string EffectCode => "PP-02";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Pp02_AtmosferaGuerraController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
