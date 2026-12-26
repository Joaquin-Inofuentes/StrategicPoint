// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="GrenadeMirrorModel"/>: las granadas de mano del juego (reemplaza a GrenadeModel).
    /// Instalador por código (lo usan <see cref="GrenadeMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Marca también las claves de los simuladores que reemplaza (Grenade): instalado antes que ellos
    /// (orden 34), un simulador en la misma lista ya no se instala (regla I-10).
    /// </summary>
    public sealed class GrenadeMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "GrenadeMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 34;

        private readonly GrenadeMirrorSettings _settings;

        public GrenadeMirrorInstaller(GrenadeMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public GrenadeMirrorInstaller()
            : this(GrenadeMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public GrenadeMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            GameInstallSupport.ClaimSimulatorKeys(context, ModelKey, "Grenade");
            var model = new GrenadeMirrorModel(context.Domain, context.Clock, _settings);
            context.Own(model);
        }
    }
}
