// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="LevelSegmentModel"/>: el tramo del nivel y su clima.
    /// Instalador por código (lo usan <see cref="LevelSegmentModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// </summary>
    public sealed class LevelSegmentInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "LevelSegment";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 72;

        private readonly LevelSegmentSettings _settings;

        public LevelSegmentInstaller(LevelSegmentSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public LevelSegmentInstaller()
            : this(LevelSegmentSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public LevelSegmentSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new LevelSegmentModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
