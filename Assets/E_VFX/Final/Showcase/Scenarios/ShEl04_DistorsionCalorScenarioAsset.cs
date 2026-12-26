// VFXFinal · A3 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de SH-EL-04 (en su propio archivo: Unity necesita archivo = nombre de la clase).</summary>
    public sealed class ShEl04_DistorsionCalorScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-EL-04";

        public override IShowcaseScenario Create() => new ShEl04_DistorsionCalorScenario();
    }
}
