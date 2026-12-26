// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Controller.Game;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// LG-10 · Victoria, instalador por código (<see cref="IEffectInstaller"/>): lo usan <see cref="Lg10_VictoriaInstaller"/>
    /// (el asset), las pruebas sin Unity y la composición del juego. Crea <see cref="Lg10_VictoriaController"/> con el
    /// planificador del ámbito (sonidos de las bengalas). No crea modelos: <c>ObjectiveMirrorModel</c> llega por su
    /// instalador (WP-11). Con ajustes en el ámbito, <c>context.Cues</c> ya es la compuerta de "LG-10".
    /// </summary>
    public sealed class Lg10_VictoriaEffectInstaller : IEffectInstaller
    {
        public const string InstallKey = "Lg10_Victoria";
        public const int InstallOrder = 150;   // efectos compuestos (como EC-01..EC-03 en Fase 1)
        public const string Code = "LG-10";

        private readonly Lg10_VictoriaControllerSettings _settings;

        public Lg10_VictoriaEffectInstaller(Lg10_VictoriaControllerSettings settings)
        {
            _settings = settings;
        }

        public Lg10_VictoriaEffectInstaller()
            : this(Lg10_VictoriaControllerSettings.CreateDefault())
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

            var controller = new Lg10_VictoriaController(context.Domain, context.Cues, context.Clock, context.Log, context.Scheduler,
                _settings);
            context.Own(controller);
        }
    }
}
