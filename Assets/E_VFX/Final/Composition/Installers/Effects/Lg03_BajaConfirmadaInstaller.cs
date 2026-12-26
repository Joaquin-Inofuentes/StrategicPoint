// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador de la baja confirmada (LG-03): crea <see cref="Lg03BajaController"/> con los ajustes serializados acá.
    /// No crea modelos: <c>HitAttributionModel</c> (y en el showcase <c>VitalsModel</c>) llegan por sus instaladores. Con
    /// ajustes por efecto en el ámbito, <c>ScopeBuilder</c> le da un bus con la compuerta de "LG-03" (por
    /// <see cref="EffectCode"/>): apagado no publica cues ni sonido.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-03 Baja confirmada", fileName = "Lg03_BajaConfirmadaInstaller")]
    public sealed class Lg03_BajaConfirmadaInstaller : EffectInstallerAsset, IEffectInstaller
    {
        /// <summary>Código del efecto en el catálogo y en <c>EffectRoster</c>.</summary>
        public const string Code = "LG-03";

        /// <summary>Clave en el ámbito.</summary>
        public const string InstallerKey = "Lg03_BajaConfirmada";

        [Tooltip("Ajustes del controller (puntos o metros, tope, sonido).")]
        public Lg03BajaSettings Settings = Lg03BajaSettings.CreateDefault();

        public override string Key => InstallerKey;

        public override int Order => 100;

        public override string EffectCode => Code;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Lg03BajaController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
