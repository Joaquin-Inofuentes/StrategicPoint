// VFXFinal · WP-23 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-07 (<c>Data/Scenarios/Lg07_RecogerItemScenario.asset</c>).</summary>
    public sealed class Lg07_RecogerItemScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-07";

        public override IShowcaseScenario Create()
        {
            return new Lg07_RecogerItemScenario();
        }
    }
}
