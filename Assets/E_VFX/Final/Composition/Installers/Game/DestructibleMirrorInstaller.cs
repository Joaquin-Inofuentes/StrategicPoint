// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="DestructibleMirrorModel"/>: los destruibles del juego (reemplaza a DestructibleModel).
    /// Instalador por código (lo usan <see cref="DestructibleMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Marca también las claves de los simuladores que reemplaza (Destructible): instalado antes que ellos
    /// (orden 19), un simulador en la misma lista ya no se instala (regla I-10).
    /// </summary>
    public sealed class DestructibleMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "DestructibleMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 19;

        private readonly DestructibleMirrorSettings _settings;

        public DestructibleMirrorInstaller(DestructibleMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public DestructibleMirrorInstaller()
            : this(DestructibleMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public DestructibleMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            GameInstallSupport.ClaimSimulatorKeys(context, ModelKey, "Destructible");
            var model = new DestructibleMirrorModel(context.Domain, _settings);
            context.Own(model);
        }
    }
}
