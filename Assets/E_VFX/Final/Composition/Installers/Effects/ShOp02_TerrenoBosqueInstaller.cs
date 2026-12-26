// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>Instala el controller de SH-OP-02 (Terreno de bosque). WeatherModel llega por su instalador.</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-OP-02 Terreno de bosque", fileName = "ShOp02_TerrenoBosqueInstaller")]
    public sealed class ShOp02_TerrenoBosqueInstaller : EffectInstallerAsset
    {
        public override string Key => "ShOp02_TerrenoBosque";

        public override int Order => 100;

        public override string EffectCode => "SH-OP-02";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new ShOp02_TerrenoBosqueController(context.Domain, context.Cues, context.Clock, context.Log));
        }
    }
}
