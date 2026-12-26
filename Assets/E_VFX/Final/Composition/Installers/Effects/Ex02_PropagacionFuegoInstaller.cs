// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller propio de EX-02 (arcos de chispas del contagio). No crea modelos: CombustionModel y
    /// WindModel vienen por sus instaladores de modelo, y cada atómico compuesto trae el suyo de efecto.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/EX-02 Fuego que se propaga", fileName = "Ex02_PropagacionFuegoInstaller")]
    public sealed class Ex02_PropagacionFuegoInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes de presentación del controller.")]
        public Ex02_PropagacionFuegoControllerSettings Settings = Ex02_PropagacionFuegoControllerSettings.CreateDefault();

        public override string Key => "Ex02";

        public override int Order => 100;

        public override string EffectCode => "EX-02";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ex02_PropagacionFuegoController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
