// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador por código del marcador de impacto (LG-01): crea <see cref="Lg01_MarcadorImpactoController"/>. Lo usan el
    /// asset (<see cref="Lg01_MarcadorImpactoInstaller"/>), la composición por código del puente y las pruebas. Al ser
    /// <see cref="IEffectInstaller"/>, <c>ScopeBuilder</c> le da un bus con la compuerta del efecto cuando hay ajustes.
    /// No crea modelos: <c>HitAttributionModel</c> (WP-11) llega por su propio instalador.
    /// </summary>
    public sealed class Lg01_MarcadorImpactoEffectInstaller : IEffectInstaller
    {
        public const string InstallerKey = "Lg01_MarcadorImpacto";
        public const string Code = "LG-01";
        public const int InstallOrder = 130;

        private readonly Lg01_MarcadorImpactoControllerSettings _settings;

        public Lg01_MarcadorImpactoEffectInstaller(Lg01_MarcadorImpactoControllerSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public Lg01_MarcadorImpactoEffectInstaller()
            : this(Lg01_MarcadorImpactoControllerSettings.CreateDefault())
        {
        }

        public string Key => InstallerKey;

        public int Order => InstallOrder;

        public string EffectCode => Code;

        public void Install(IInstallContext context)
        {
            InstallInto(context, _settings);
        }

        /// <summary>Lo comparten el instalador por código y el asset: una sola vez por ámbito.</summary>
        public static void InstallInto(IInstallContext context, Lg01_MarcadorImpactoControllerSettings settings)
        {
            if (context == null || !context.TryMarkInstalled(InstallerKey))
            {
                return;
            }

            context.Own(new Lg01_MarcadorImpactoController(context.Domain, context.Cues, context.Clock, context.Log, settings));
        }
    }
}
