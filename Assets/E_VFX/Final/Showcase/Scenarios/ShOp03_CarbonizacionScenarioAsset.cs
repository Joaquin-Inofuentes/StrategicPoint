// VFXFinal · A1 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset que fabrica el escenario de SH-OP-03 (en su propio archivo: Unity necesita archivo = clase).</summary>
    public sealed class ShOp03_CarbonizacionScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-OP-03";

        public override IShowcaseScenario Create()
        {
            return new ShOp03_CarbonizacionScenario();
        }
    }
}
