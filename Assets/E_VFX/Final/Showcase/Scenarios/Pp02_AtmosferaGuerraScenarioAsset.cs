// VFXFinal · A5 · contrato v1
namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Asset del escenario de PP-02 (<c>Data/Scenarios/Pp02_AtmosferaGuerraScenario.asset</c>). En su propio archivo:
    /// un ScriptableObject en un archivo de otro nombre queda con el script perdido (LECCIONES L1).
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PP-02";

        public override IShowcaseScenario Create() => new Pp02_AtmosferaGuerraScenario();
    }
}
