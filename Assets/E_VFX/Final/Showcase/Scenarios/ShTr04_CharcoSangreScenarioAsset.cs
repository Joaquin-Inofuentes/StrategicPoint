// VFXFinal · A2 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de SH-TR-04 (<c>Data/Scenarios/ShTr04_CharcoSangreScenario.asset</c>).</summary>
    public sealed class ShTr04_CharcoSangreScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-TR-04";

        public override IShowcaseScenario Create()
        {
            return new ShTr04_CharcoSangreScenario();
        }
    }
}
