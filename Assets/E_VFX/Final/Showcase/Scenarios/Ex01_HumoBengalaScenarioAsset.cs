// VFXFinal · A6 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de EX-01 (<c>Data/Scenarios/Ex01_HumoBengalaScenario.asset</c>).</summary>
    public sealed class Ex01_HumoBengalaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-01";

        public override IShowcaseScenario Create()
        {
            return new Ex01_HumoBengalaScenario();
        }
    }
}
