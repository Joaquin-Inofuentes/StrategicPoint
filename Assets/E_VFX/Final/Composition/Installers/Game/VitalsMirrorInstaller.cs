// VFXFinal · WP-11 · contrato v2-SP
using DaVinci.VFXFinal.Model.Mirror;

namespace DaVinci.VFXFinal.Composition.Installers.Game
{
    /// <summary>
    /// Instala <see cref="VitalsMirrorModel"/>: la vida y la muerte que decide el juego (reemplaza a VitalsModel y SoldierLifecycleModel).
    /// Instalador por código (lo usan <see cref="VitalsMirrorModelInstaller"/>, <see cref="GameInstallers"/> y las
    /// pruebas); una sola vez por ámbito.
    /// Marca también las claves de los simuladores que reemplaza (Vitals, SoldierLifecycle): instalado antes que ellos
    /// (orden 9), un simulador en la misma lista ya no se instala (regla I-10).
    /// </summary>
    public sealed class VitalsMirrorInstaller : IInstaller
    {
        /// <summary>Clave del modelo en el ámbito.</summary>
        public const string ModelKey = "VitalsMirror";

        /// <summary>Orden de instalación (modelos: 0..99).</summary>
        public const int InstallOrder = 9;

        private readonly VitalsMirrorSettings _settings;

        public VitalsMirrorInstaller(VitalsMirrorSettings settings)
        {
            _settings = settings;
        }

        /// <summary>Con los ajustes por defecto.</summary>
        public VitalsMirrorInstaller()
            : this(VitalsMirrorSettings.CreateDefault())
        {
        }

        /// <summary>Ajustes que recibe el modelo (sin resolver).</summary>
        public VitalsMirrorSettings Settings => _settings;

        public string Key => ModelKey;

        public int Order => InstallOrder;

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(ModelKey))
            {
                return;
            }

            GameInstallSupport.ClaimSimulatorKeys(context, ModelKey, "Vitals", "SoldierLifecycle");
            var model = new VitalsMirrorModel(context.Domain, context.Scheduler, context.Clock, _settings);
            context.Own(model);
        }
    }
}
