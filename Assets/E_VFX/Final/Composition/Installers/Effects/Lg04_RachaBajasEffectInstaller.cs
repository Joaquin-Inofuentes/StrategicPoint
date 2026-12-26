// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-04 · Racha de bajas, instalador por código (<see cref="IEffectInstaller"/>): lo usan
    /// <see cref="Lg04_RachaBajasInstaller"/> (el asset), las pruebas sin Unity y la composición del juego. Crea
    /// <see cref="Lg04_RachaBajasController"/>; no crea modelos (StreakMirrorModel llega por su instalador, WP-11). Con
    /// ajustes en el ámbito, <c>context.Cues</c> ya es la compuerta de "LG-04".
    /// </summary>
    public sealed class Lg04_RachaBajasEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg04_RachaBajas";
        public const int InstallOrder = 133;
        public const string Code = "LG-04";

        private readonly Lg04_RachaBajasControllerSettings _settings;

        public Lg04_RachaBajasEffectInstaller(Lg04_RachaBajasControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg04_RachaBajasEffectInstaller()
            : this(Lg04_RachaBajasControllerSettings.CreateDefault())
        {
        }

        public string Key => InstallKey;

        public int Order => InstallOrder;

        public string EffectCode => Code;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(InstallKey))
            {
                return;
            }

            var controller = new Lg04_RachaBajasController(context.Domain, context.Cues, context.Clock, context.Log, _settings);
            context.Own(controller);
        }
    }
}
