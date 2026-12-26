// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="CombustionMirrorModel"/>: el fuego del juego (reemplaza a CombustionModel).
    /// Instalador por código (lo usan <see cref="CombustionMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Marca también las claves de los simuladores que reemplaza (Combustion): instalado antes que ellos
    /// (orden 14), un simulador en la misma lista ya no se instala (regla I-10).
    /// </summary>
    public sealed class CombustionMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "CombustionMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 14;

        private readonly CombustionMirrorSettings _settings;

        public CombustionMirrorInstaller(CombustionMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public CombustionMirrorInstaller()
            : this(CombustionMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public CombustionMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            GameInstallSupport.ClaimSimulatorKeys(context, ModelKey, "Combustion");
            var model = new CombustionMirrorModel(context.Domain, _settings);
            context.Own(model);
        }
    }
}
