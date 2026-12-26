// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Controller.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition.Installers
{
    /// <summary>
    /// Instalador de la explosión de bombardeo (PS-01): crea <see cref="Ps01_ExplosionBombardeoController"/> con los
    /// ajustes serializados acá. Los modelos (BombardmentModel, GrenadeModel) llegan por sus instaladores; la estación usa
    /// copias propias (primer impacto a 0,8 s, granada de potencia 0,5).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Instaladores/Efectos/PS-01 Explosión de bombardeo", fileName = "Ps01_ExplosionBombardeoInstaller")]
    public sealed class Ps01_ExplosionBombardeoInstaller : EffectInstallerAsset
    {
        [Tooltip("Ajustes del controller (escala por tipo y rango de potencia).")]
        public Ps01_ExplosionBombardeoControllerSettings Settings = Ps01_ExplosionBombardeoControllerSettings.CreateDefault();

        public override string Key => "Ps01_ExplosionBombardeo";

        public override int Order => 100;

        public override string EffectCode => "PS-01";

        public override void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key))
            {
                return;
            }

            context.Own(new Ps01_ExplosionBombardeoController(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        }
    }
}
