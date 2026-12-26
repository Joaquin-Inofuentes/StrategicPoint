// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-EL-03 (disolución del soldado caído). El ciclo de vida
    /// (<c>SoldierLifecycleModel</c>) y la vida (<c>VitalsModel</c>, que decide la muerte) vienen por sus instaladores.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-EL-03 Disolución", fileName = "ShEl03_DisolucionInstaller")]
    public sealed class ShEl03_DisolucionInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (dirección de la disolución, duración de respaldo).")]
        public ShEl03_DisolucionControllerSettings Settings = ShEl03_DisolucionControllerSettings.CreateDefault();

        public override string Key => "ShEl03_Disolucion";

        public override int Order => 100;

        public override string EffectCode => "SH-EL-03";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShEl03_DisolucionController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
