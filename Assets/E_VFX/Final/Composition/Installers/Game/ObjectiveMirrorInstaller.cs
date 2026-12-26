// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="ObjectiveMirrorModel"/>: objetivos y misiones del guion del juego.
    /// Instalador por código (lo usan <see cref="ObjectiveMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// </summary>
    public sealed class ObjectiveMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "ObjectiveMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 71;

        private readonly ObjectiveMirrorSettings _settings;

        public ObjectiveMirrorInstaller(ObjectiveMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public ObjectiveMirrorInstaller()
            : this(ObjectiveMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public ObjectiveMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            var model = new ObjectiveMirrorModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
