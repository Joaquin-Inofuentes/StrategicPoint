// VFXFinal · WP-21 · contrato v2-SP
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de LG-03 (<c>Data/Scenarios/Lg03_BajaConfirmadaScenario.asset</c>).</summary>
    public sealed class Lg03_BajaConfirmadaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "LG-03";

        public override IShowcaseScenario Create()
        {
            return new Lg03_BajaConfirmadaScenario();
        }
    }
}
