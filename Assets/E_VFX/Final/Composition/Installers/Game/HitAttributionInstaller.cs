// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model.Game;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="HitAttributionModel"/>: golpes y bajas del jugador (LG-01 a LG-03).
    /// Instalador por código (lo usan <see cref="HitAttributionModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// <c>IEntityLocator</c> es opcional: sin él, la distancia sólo sale de <c>HitZoneResolved</c>.
    /// </summary>
    public sealed class HitAttributionInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "HitAttribution";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 73;

        private readonly HitAttributionSettings _settings;

        public HitAttributionInstaller(HitAttributionSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public HitAttributionInstaller()
            : this(HitAttributionSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public HitAttributionSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new HitAttributionModel(context.Domain, context.Clock, GameInstallSupport.OptionalPort<IEntityLocator>(context), _settings);
            context.Own(model);
        }
    }
}
