// VFXFinal · WP-15 · contrato v1
using DaVinci.VFXFinal.Controller;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instala el controller compartido de sonido (<see cref="SoundCueController"/>: tabla de hechos -> <c>SoundCue</c>).
    /// Lo agrega siempre el StationBuilder (asset en <c>Data/Installers/Shared/</c>); lo ejecuta <c>SoundView</c>.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Compartidos/Sonido (cues)", fileName = "SoundCueInstaller")]
    public sealed class SoundCueInstaller : InstallerAsset
    {
        /// <summary>Clave del instalador.</summary>
        public const string InstallerKey = "SoundCue";

        /// <summary>Orden: capa de cues (100), igual que los efectos.</summary>
        public const int InstallerOrder = 100;

        [Tooltip("Volumen y tono de todos los sonidos.")]
        public SoundCueControllerSettings Settings = SoundCueControllerSettings.CreateDefault();

        public override string Key => InstallerKey;

        public override int Order => InstallerOrder;

        public override void Install(IInstallContext context)
        {
            if (!context.TryMarkInstalled(Key))
            {
                return;
            }

            var controller = new SoundCueController(context.Domain, context.Cues, context.Clock, context.Log, Settings);
            context.Own(controller);
        }
    }
}
