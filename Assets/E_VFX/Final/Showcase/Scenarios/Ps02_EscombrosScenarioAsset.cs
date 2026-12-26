// VFXFinal · A4 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de PS-02 (en su propio archivo: L1, si no Unity pierde el script del .asset).</summary>
    public sealed class Ps02_EscombrosScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PS-02";

        public override IShowcaseScenario Create() => new Ps02_EscombrosScenario();
    }
}
