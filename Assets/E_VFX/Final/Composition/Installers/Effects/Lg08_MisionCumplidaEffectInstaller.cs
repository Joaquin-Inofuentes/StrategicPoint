// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-08 · Misión cumplida, instalador por código (<see cref="IEffectInstaller"/>): lo usan
    /// <see cref="Lg08_MisionCumplidaInstaller"/> (el asset), las pruebas sin Unity y la composición del juego. Crea
    /// <see cref="Lg08_MisionCumplidaController"/> con el planificador del ámbito (apagado de la bengala verde). No crea
    /// modelos: <c>ObjectiveMirrorModel</c> llega por su instalador (WP-11). Con ajustes en el ámbito,
    /// <c>context.Cues</c> ya es la compuerta de "LG-08".
    /// </summary>
    public sealed class Lg08_MisionCumplidaEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg08_MisionCumplida";
        public const int InstallOrder = 150;   // efectos compuestos (como EC-01..EC-03 en Fase 1)
        public const string Code = "LG-08";

        private readonly Lg08_MisionCumplidaControllerSettings _settings;

        public Lg08_MisionCumplidaEffectInstaller(Lg08_MisionCumplidaControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg08_MisionCumplidaEffectInstaller()
            : this(Lg08_MisionCumplidaControllerSettings.CreateDefault())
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

            var controller = new Lg08_MisionCumplidaController(context.Domain, context.Cues, context.Clock, context.Log,
                context.Scheduler, _settings);
            context.Own(controller);
        }
    }
}
