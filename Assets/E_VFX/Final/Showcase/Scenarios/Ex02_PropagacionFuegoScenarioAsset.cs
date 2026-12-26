// VFXFinal · A3 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de EX-02 (en su propio archivo: Unity necesita archivo = nombre de la clase).</summary>
    public sealed class Ex02_PropagacionFuegoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-02";

        public override IShowcaseScenario Create() => new Ex02_PropagacionFuegoScenario();
    }
}
