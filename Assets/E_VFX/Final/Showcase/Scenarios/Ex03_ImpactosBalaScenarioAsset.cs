// VFXFinal · A6 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de EX-03 (<c>Data/Scenarios/Ex03_ImpactosBalaScenario.asset</c>).</summary>
    public sealed class Ex03_ImpactosBalaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-03";

        public override IShowcaseScenario Create()
        {
            return new Ex03_ImpactosBalaScenario();
        }
    }
}
