// VFXFinal · A3 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de SH-TR-01 (en su propio archivo: Unity necesita archivo = nombre de la clase).</summary>
    public sealed class ShTr01_VegetacionVientoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-TR-01";

        public override IShowcaseScenario Create() => new ShTr01_VegetacionVientoScenario();
    }
}