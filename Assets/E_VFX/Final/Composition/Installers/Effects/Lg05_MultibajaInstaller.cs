// VFXFinal · WP-21 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador de la multibaja (LG-05): crea <see cref="Lg05MultibajaController"/> con los ajustes serializados acá.
    /// No crea modelos: <c>StreakMirrorModel</c> (publica <c>MultiKill</c>) y <c>HitAttributionModel</c> (publica
    /// <c>KillConfirmed</c>, de donde salen los orígenes de las estelas) llegan por sus instaladores. Compuerta "LG-05".
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/LG-05 Multibaja", fileName = "Lg05_MultibajaInstaller")]
    public sealed class Lg05_MultibajaInstaller : EffectInstallerAsset, IEffectInstaller
    {
        /// <summary>Código del efecto en el catálogo y en <c>EffectRoster</c>.</summary>
        public const string Code = "LG-05";

        /// <summary>Clave en el ámbito.</summary>
        public const string InstallerKey = "Lg05_Multibaja";

        [Tooltip("Ajustes del controller (memoria de bajas, tope de estelas, sonido).")]
        public Lg05MultibajaSettings Settings = Lg05MultibajaSettings.CreateDefault();

        public override string Key => InstallerKey;

        public override int Order => 100;

        public override string EffectCode => Code;

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Lg05MultibajaController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
