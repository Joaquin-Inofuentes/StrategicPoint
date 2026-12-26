// VFXFinal · WP-22 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class Lg06_ObjetivoCumplidoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-06";

        public override IShowcaseScenario Create() => new Lg06_ObjetivoCumplidoScenario();
    }
}
