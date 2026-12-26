// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Effects;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-06 · Objetivo cumplido, instalador por código (<see cref="IEffectInstaller"/>): lo usan
    /// <see cref="Lg06_ObjetivoCumplidoInstaller"/> (el asset), las pruebas sin Unity y la composición del juego. Crea
    /// <see cref="Lg06_ObjetivoCumplidoController"/> y lo agrega como tickable (oculta las balizas cumplidas y refresca
    /// la activa). No crea modelos: ObjectiveMirrorModel llega por su instalador (WP-11).
    /// </summary>
    public sealed class Lg06_ObjetivoCumplidoEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg06_ObjetivoCumplido";
        public const int InstallOrder = 135;
        public const string Code = "LG-06";

        private readonly Lg06_ObjetivoCumplidoControllerSettings _settings;

        public Lg06_ObjetivoCumplidoEffectInstaller(Lg06_ObjetivoCumplidoControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg06_ObjetivoCumplidoEffectInstaller()
            : this(Lg06_ObjetivoCumplidoControllerSettings.CreateDefault())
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

            var controller = new Lg06_ObjetivoCumplidoController(context.Domain, context.Cues, context.Clock, context.Log, _settings);
            context.Own(controller);
            context.AddTickable(controller);
        }
    }
}
