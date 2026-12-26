// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador de la salpicadura de sangre (PS-04): crea <see cref="Ps04_SalpicaduraSangreController"/> con los
    /// ajustes serializados acá. No crea modelos: VitalsModel y BallisticsModel llegan por sus propios instaladores.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/PS-04 Salpicadura de sangre", fileName = "Ps04_SalpicaduraSangreInstaller")]
    public sealed class Ps04_SalpicaduraSangreInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (daño de referencia y cantidades).")]
        public Ps04_SalpicaduraSangreControllerSettings Settings = Ps04_SalpicaduraSangreControllerSettings.CreateDefault();

        public override string Key => "Ps04_SalpicaduraSangre";

        public override int Order => 100;

        public override string EffectCode => "PS-04";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ps04_SalpicaduraSangreController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
