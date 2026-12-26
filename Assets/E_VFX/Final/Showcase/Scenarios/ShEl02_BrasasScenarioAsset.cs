// VFXFinal · A1 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset que fabrica el escenario de SH-EL-02 (en su propio archivo: Unity necesita archivo = clase).</summary>
    public sealed class ShEl02_BrasasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-EL-02";

        public override IShowcaseScenario Create()
        {
            return new ShEl02_BrasasScenario();
        }
    }
}
