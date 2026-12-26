// VFXFinal · A6 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de PS-01 (<c>Data/Scenarios/Ps01_ExplosionBombardeoScenario.asset</c>).</summary>
    public sealed class Ps01_ExplosionBombardeoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PS-01";

        public override IShowcaseScenario Create()
        {
            return new Ps01_ExplosionBombardeoScenario();
        }
    }
}
