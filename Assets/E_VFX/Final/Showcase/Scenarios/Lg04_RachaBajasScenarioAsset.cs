// VFXFinal · WP-22 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class Lg04_RachaBajasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-04";

        public override IShowcaseScenario Create() => new Lg04_RachaBajasScenario();
    }
}
