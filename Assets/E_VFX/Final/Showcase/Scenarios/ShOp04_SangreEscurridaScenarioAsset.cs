// VFXFinal · A2 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de SH-OP-04 (<c>Data/Scenarios/ShOp04_SangreEscurridaScenario.asset</c>).</summary>
    public sealed class ShOp04_SangreEscurridaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-OP-04";

        public override IShowcaseScenario Create()
        {
            return new ShOp04_SangreEscurridaScenario();
        }
    }
}
