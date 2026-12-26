// VFXFinal · WP-20 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-01 (<c>Data/Scenarios/Lg01_MarcadorImpactoScenario.asset</c>).</summary>
    public sealed class Lg01_MarcadorImpactoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-01";

        public override IShowcaseScenario Create()
        {
            return new Lg01_MarcadorImpactoScenario();
        }
    }
}
