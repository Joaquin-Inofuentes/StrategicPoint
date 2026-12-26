// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="PickupModel"/>: objetos levantados sin contar dos veces (LG-07).
    /// Instalador por código (lo usan <see cref="PickupModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// </summary>
    public sealed class PickupInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "Pickup";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 74;

        private readonly PickupSettings _settings;

        public PickupInstaller(PickupSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public PickupInstaller()
            : this(PickupSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public PickupSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new PickupModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
