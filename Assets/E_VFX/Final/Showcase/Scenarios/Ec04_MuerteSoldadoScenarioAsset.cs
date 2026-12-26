// VFXFinal · A2 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de EC-04 (<c>Data/Scenarios/Ec04_MuerteSoldadoScenario.asset</c>).</summary>
    public sealed class Ec04_MuerteSoldadoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EC-04";

        public override IShowcaseScenario Create()
        {
            return new Ec04_MuerteSoldadoScenario();
        }
    }
}
