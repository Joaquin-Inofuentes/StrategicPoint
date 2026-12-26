// VFXFinal · WP-20 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-02 (<c>Data/Scenarios/Lg02_DestelloCabezaScenario.asset</c>).</summary>
    public sealed class Lg02_DestelloCabezaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-02";

        public override IShowcaseScenario Create()
        {
            return new Lg02_DestelloCabezaScenario();
        }
    }
}
