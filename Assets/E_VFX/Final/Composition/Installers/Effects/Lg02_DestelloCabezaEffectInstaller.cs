// VFXFinal · WP-20 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador por código del destello de tiro a la cabeza (LG-02): crea <see cref="Lg02_DestelloCabezaController"/>.
    /// Lo usan el asset (<see cref="Lg02_DestelloCabezaInstaller"/>), la composición por código y las pruebas. Al ser
    /// <see cref="IEffectInstaller"/>, <c>ScopeBuilder</c> le da un bus con la compuerta del efecto cuando hay ajustes.
    /// No crea modelos: <c>HitAttributionModel</c> (WP-11) llega por su propio instalador.
    /// </summary>
    public sealed class Lg02_DestelloCabezaEffectInstaller : IEffectInstaller
    {
        public const string InstallerKey = "Lg02_DestelloCabeza";
        public const string Code = "LG-02";
        public const int InstallOrder = 131;

        private readonly Lg02_DestelloCabezaControllerSettings _settings;

        public Lg02_DestelloCabezaEffectInstaller(Lg02_DestelloCabezaControllerSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public Lg02_DestelloCabezaEffectInstaller()
            : this(Lg02_DestelloCabezaControllerSettings.CreateDefault())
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
        public static void InstallInto(IInstallContext context, Lg02_DestelloCabezaControllerSettings settings)
        {
            if (context == null || !context.TryMarkInstalled(InstallerKey))
            {
                return;
            }

            context.Own(new Lg02_DestelloCabezaController(context.Domain, context.Cues, context.Clock, context.Log, settings));
        }
    }
}
