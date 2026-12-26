// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="ExplosionMirrorModel"/>: las explosiones del juego (reemplaza a ExplosionModel).
    /// Instalador por código (lo usan <see cref="ExplosionMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Marca también las claves de los simuladores que reemplaza (Explosion): instalado antes que ellos
    /// (orden 24), un simulador en la misma lista ya no se instala (regla I-10).
    /// </summary>
    public sealed class ExplosionMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "ExplosionMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 24;

        private readonly ExplosionMirrorSettings _settings;

        public ExplosionMirrorInstaller(ExplosionMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public ExplosionMirrorInstaller()
            : this(ExplosionMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public ExplosionMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            GameInstallSupport.ClaimSimulatorKeys(context, ModelKey, "Explosion");
            var model = new ExplosionMirrorModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
