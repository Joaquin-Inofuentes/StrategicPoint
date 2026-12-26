// VFXFinal · WP-15 · contrato v1
using DaVinci.VFXFinal.Controller;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller compartido del viento (<see cref="WindCueController"/>: <c>WindChanged</c> -> <c>WindCue</c>).
    /// No crea el modelo: el viento lo publica <c>WindModel</c>, que viene por su propio instalador. Lo agrega siempre
    /// el StationBuilder (asset en <c>Data/Installers/Shared/</c>).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Compartidos/Viento (cues)", fileName = "WindCueInstaller")]
    public sealed class WindCueInstaller : InstallerAsset
    {
        /// <summary>Clave del instalador.</summary>
        public const string InstallerKey = "WindCue";

        /// <summary>Orden: capa de cues (100), igual que los efectos.</summary>
        public const int InstallerOrder = 100;

        [Tooltip("Ajustes de presentación del controller del viento.")]
        public WindCueControllerSettings Settings = WindCueControllerSettings.CreateDefault();

        public override string Key => InstallerKey;

        public override int Order => InstallerOrder;

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new WindCueController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
        }
    }
}
