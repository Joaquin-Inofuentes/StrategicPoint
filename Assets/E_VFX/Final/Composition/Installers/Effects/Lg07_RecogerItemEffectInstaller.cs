// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador por código de LG-07 (<see cref="IEffectInstaller"/>): lo usan las pruebas sin Unity y la composición por
    /// código del juego; <see cref="Lg07_RecogerItemInstaller"/> (asset) delega acá. Instala sólo el controller: el modelo
    /// (<c>PickupModel</c>, WP-11) viene por su instalador. Con ajustes en el ámbito, el controller recibe un
    /// <c>GatedCueBus</c> atado a "LG-07" (contrato v2-SP, 5): apagado no publica ni el efecto ni su sonido.
    /// </summary>
    public sealed class Lg07_RecogerItemEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg07_RecogerItem";
        public const string Code = "LG-07";
        public const int InstallOrder = 136;

        private readonly Lg07_RecogerItemControllerSettings _settings;

        public Lg07_RecogerItemEffectInstaller(Lg07_RecogerItemControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg07_RecogerItemEffectInstaller()
            : this(Lg07_RecogerItemControllerSettings.CreateDefault())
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
        public static void InstallInto(IInstallContext context, Lg07_RecogerItemControllerSettings settings)
        {
            if (context == null || !context.TryMarkInstalled(InstallKey))
            {
                return;
            }

            context.Own(new Lg07_RecogerItemController(context.Domain, context.Cues, context.Clock, context.Log, settings));
        }
    }
}
