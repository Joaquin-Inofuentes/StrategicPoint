// VFXFinal · A5 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Asset del escenario de PP-01 (<c>Data/Scenarios/Pp01_ShockExplosionScenario.asset</c>). En su propio archivo:
    /// un ScriptableObject en un archivo de otro nombre queda con el script perdido (LECCIONES L1).
    /// </summary>
    public sealed class Pp01_ShockExplosionScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PP-01";

        public override IShowcaseScenario Create() => new Pp01_ShockExplosionScenario();
    }
}
