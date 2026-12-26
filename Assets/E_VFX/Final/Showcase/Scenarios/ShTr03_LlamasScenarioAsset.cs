// VFXFinal · A3 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de SH-TR-03 (en su propio archivo: Unity necesita archivo = nombre de la clase).</summary>
    public sealed class ShTr03_LlamasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-TR-03";

        public override IShowcaseScenario Create() => new ShTr03_LlamasScenario();
    }
}
