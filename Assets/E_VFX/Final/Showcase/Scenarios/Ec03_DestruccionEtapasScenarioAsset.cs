// VFXFinal · A4 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de EC-03 (en su propio archivo: L1).</summary>
    public sealed class Ec03_DestruccionEtapasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EC-03";

        public override IShowcaseScenario Create() => new Ec03_DestruccionEtapasScenario();
    }
}
