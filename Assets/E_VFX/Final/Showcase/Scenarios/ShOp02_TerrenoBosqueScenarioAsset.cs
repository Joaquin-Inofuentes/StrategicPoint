// VFXFinal · A1 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset que fabrica el escenario de SH-OP-02 (en su propio archivo: Unity necesita archivo = clase).</summary>
    public sealed class ShOp02_TerrenoBosqueScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-OP-02";

        public override IShowcaseScenario Create()
        {
            return new ShOp02_TerrenoBosqueScenario();
        }
    }
}
