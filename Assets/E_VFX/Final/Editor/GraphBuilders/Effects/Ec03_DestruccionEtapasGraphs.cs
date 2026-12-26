// VFXFinal · A4 · contrato v1
namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EC-03 no tiene grafos propios (el seed declara "graphs": []): es un complejo que reutiliza los grafos, materiales y
    /// prefabs de vista de SH-OP-01, SH-OP-03, SH-TR-02, SH-EL-02 y PS-02 (no los duplica). Su artefacto propio es la malla
    /// prefracturada de la forja y la cinemática de las piezas. El builder existe para que la rebanada esté completa.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasGraphs : IEffectGraphBuilder
    {
        public string EffectCode => "EC-03";

        public void Build(IGraphBuildContext context)
        {
            context.Log.Info("EC-03: sin grafos propios (compone SH-OP-01, SH-OP-03, SH-TR-02, SH-EL-02 y PS-02).");
        }
    }
}
