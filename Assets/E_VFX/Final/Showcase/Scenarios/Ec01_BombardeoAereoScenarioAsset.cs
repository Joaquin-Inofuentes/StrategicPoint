// VFXFinal · A8 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset que fabrica el escenario de EC-01 (en su propio archivo: Unity lo exige para un ScriptableObject).</summary>
    public sealed class Ec01_BombardeoAereoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EC-01";

        public override IShowcaseScenario Create() => new Ec01_BombardeoAereoScenario();
    }
}
