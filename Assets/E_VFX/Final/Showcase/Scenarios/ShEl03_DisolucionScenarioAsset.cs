// VFXFinal · A2 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de SH-EL-03 (<c>Data/Scenarios/ShEl03_DisolucionScenario.asset</c>).</summary>
    public sealed class ShEl03_DisolucionScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-EL-03";

        public override IShowcaseScenario Create()
        {
            return new ShEl03_DisolucionScenario();
        }
    }
}
