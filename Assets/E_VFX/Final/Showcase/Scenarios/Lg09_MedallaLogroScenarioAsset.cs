// VFXFinal · WP-23 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-09 (<c>Data/Scenarios/Lg09_MedallaLogroScenario.asset</c>).</summary>
    public sealed class Lg09_MedallaLogroScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-09";

        public override IShowcaseScenario Create()
        {
            return new Lg09_MedallaLogroScenario();
        }
    }
}
