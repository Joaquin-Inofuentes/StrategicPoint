// VFXFinal · WP-21 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-05 (<c>Data/Scenarios/Lg05_MultibajaScenario.asset</c>).</summary>
    public sealed class Lg05_MultibajaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-05";

        public override IShowcaseScenario Create()
        {
            return new Lg05_MultibajaScenario();
        }
    }
}
