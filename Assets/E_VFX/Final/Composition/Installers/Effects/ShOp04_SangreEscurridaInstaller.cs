// VFXFinal · A2 · contrato v1
using System;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-OP-04 (sangre escurrida). El modelo de vida (<c>VitalsModel</c>) viene por su propio
    /// instalador. Pide el puerto <see cref="ISpatialQuery"/> para buscar la superficie de atrás de la víctima; si el
    /// ámbito no lo tiene, avisa y sólo sangra la víctima.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-OP-04 Sangre escurrida", fileName = "ShOp04_SangreEscurridaInstaller")]
    public sealed class ShOp04_SangreEscurridaInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (rayo, daño de referencia, cantidades).")]
        public ShOp04_SangreEscurridaControllerSettings Settings = ShOp04_SangreEscurridaControllerSettings.CreateDefault();

        public override string Key => "ShOp04_SangreEscurrida";

        public override int Order => 100;

        public override string EffectCode => "SH-OP-04";

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            ISpatialQuery spatial = null;
            try
            {
                spatial = context.Port<ISpatialQuery>();
            }
            catch (InvalidOperationException)
            {
                context.Log.Warn("SH-OP-04: el ámbito no tiene ISpatialQuery; sólo sangra la víctima (sin pared manchada).");
            }

            context.Own(new ShOp04_SangreEscurridaController(context.Domain, context.Cues, context.Clock, context.Log, spatial, Settings));
        }
    }
}
