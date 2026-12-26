// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="StreakMirrorModel"/>: la racha y la furia del juego.
    /// Instalador por código (lo usan <see cref="StreakMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// </summary>
    public sealed class StreakMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "StreakMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 70;

        private readonly StreakMirrorSettings _settings;

        public StreakMirrorInstaller(StreakMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public StreakMirrorInstaller()
            : this(StreakMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public StreakMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new StreakMirrorModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
