// VFXFinal · A9 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Fábrica del escenario de EC-02 (Data/Scenarios/Ec02_GranadaIncendiariaScenario.asset). En su propio archivo: un
    /// ScriptableObject tiene que vivir en un archivo con su nombre (así lo integró el INT en EX-04).
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EC-02";

        public override IShowcaseScenario Create()
        {
            return new Ec02_GranadaIncendiariaScenario();
        }
    }
}
