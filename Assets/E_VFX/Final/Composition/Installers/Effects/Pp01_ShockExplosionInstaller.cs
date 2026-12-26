// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// PP-01 · Shock de explosión: instala <see cref="Pp01_ShockExplosionController"/> con el observador del puerto
    /// <see cref="IViewerProbe"/> (en el showcase, la primera cámara del ámbito). No crea modelos: las explosiones
    /// llegan de BombardmentModel y GrenadeModel por sus instaladores.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/PP-01 Shock de explosión", fileName = "Pp01_ShockExplosionInstaller")]
    public sealed class Pp01_ShockExplosionInstaller : EffectInstallerAsset
    {
        public Pp01_ShockExplosionControllerSettings Settings = Pp01_ShockExplosionControllerSettings.CreateDefault();

        public override string Key => "Pp01_ShockExplosion";

        public override int Order => 100;

        public override string EffectCode => "PP-01";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Pp01_ShockExplosionController(context.Domain, context.Cues, context.Clock, context.Log,
                context.Port<IViewerProbe>(), Settings));
        }
    }
}
