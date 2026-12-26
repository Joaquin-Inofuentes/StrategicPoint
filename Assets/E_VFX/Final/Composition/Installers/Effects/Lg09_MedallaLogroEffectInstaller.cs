// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador por código de LG-09 (<see cref="IEffectInstaller"/>): lo usan las pruebas sin Unity y la composición por
    /// código del juego; <see cref="Lg09_MedallaLogroInstaller"/> (asset) delega acá. Instala el controller y lo agrega
    /// como tickable (la cola de medallas avanza con el reloj del ámbito). El modelo (<c>AchievementModel</c>, WP-11) y
    /// los espejos que lo alimentan vienen por sus instaladores. Con ajustes en el ámbito, el controller recibe un
    /// <c>GatedCueBus</c> atado a "LG-09".
    /// </summary>
    public sealed class Lg09_MedallaLogroEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg09_MedallaLogro";
        public const string Code = "LG-09";
        public const int InstallOrder = 138;

        private readonly Lg09_MedallaLogroControllerSettings _settings;

        public Lg09_MedallaLogroEffectInstaller(Lg09_MedallaLogroControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg09_MedallaLogroEffectInstaller()
            : this(Lg09_MedallaLogroControllerSettings.CreateDefault())
        {
        }

        public string Key => InstallKey;

        public int Order => InstallOrder;

        public string EffectCode => Code;

        public void Install(IInstallContext context)
        {
            InstallInto(context, _settings);
        }

        /// <summary>Lo que hacen los dos instaladores (código y asset).</summary>
        public static void InstallInto(IInstallContext context, Lg09_MedallaLogroControllerSettings settings)
        {
            if (context == null || !context.TryMarkInstalled(InstallKey))
            {
                return;
            }

            var controller = new Lg09_MedallaLogroController(context.Domain, context.Cues, context.Clock, context.Log, settings);
            context.Own(controller);
            context.AddTickable(controller);
        }
    }
}
