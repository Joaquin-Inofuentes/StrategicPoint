// VFXFinal · A2 · contrato v1
using System;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller de SH-TR-04 (charco de sangre). El ciclo de vida (<c>SoldierLifecycleModel</c>) y la vida
    /// (<c>VitalsModel</c>) vienen por sus instaladores. Pide <see cref="ISpatialQuery"/> para bajar el charco al piso; si
    /// el ámbito no lo tiene, avisa y usa la altura de la posición del soldado.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/SH-TR-04 Charco de sangre", fileName = "ShTr04_CharcoSangreInstaller")]
    public sealed class ShTr04_CharcoSangreInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (radio, azar, crecimiento, centro del cuerpo, permanencia).")]
        public ShTr04_CharcoSangreControllerSettings Settings = ShTr04_CharcoSangreControllerSettings.CreateDefault();

        public override string Key => "ShTr04_CharcoSangre";

        public override int Order => 100;

        public override string EffectCode => "SH-TR-04";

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
                context.Log.Warn("SH-TR-04: el ámbito no tiene ISpatialQuery; el charco va a la altura del soldado.");
            }

            context.Own(new ShTr04_CharcoSangreController(context.Domain, context.Cues, context.Clock, context.Log,
                context.Scheduler, context.Random, spatial, Settings));
        }
    }
}
