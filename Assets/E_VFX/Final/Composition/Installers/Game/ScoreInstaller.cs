// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Game;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="ScoreModel"/>: el puntaje para mostrar (P1).
    /// Instalador por código (lo usan <see cref="ScoreModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// </summary>
    public sealed class ScoreInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "Score";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 75;

        private readonly ScoreSettings _settings;

        public ScoreInstaller(ScoreSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public ScoreInstaller()
            : this(ScoreSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public ScoreSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new ScoreModel(context.Domain, _settings);
            context.Own(model);
        }
    }
}
