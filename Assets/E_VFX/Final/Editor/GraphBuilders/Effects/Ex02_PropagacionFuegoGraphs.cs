// VFXFinal · A3 · contrato v1
namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// EX-02 · grafos: ninguno propio (el seed declara <c>graphs: []</c>). El complejo reutiliza los grafos de sus
    /// atómicos (SH-OP-03, SH-TR-01, SH-TR-03, SH-EL-02, SH-EL-04, PP-02) a través de sus materiales y prefabs, y el arco
    /// de chispas usa el <c>Shaders/PS_Fuego.shadergraph</c> de PS-03 (Shuriken con AgePercent en UV0.z y el color de
    /// vértice). Se deja el builder para que la rebanada tenga sus 9 archivos y el log del pipeline lo diga.
    /// </summary>
    public sealed class Ex02_PropagacionFuegoGraphs : IEffectGraphBuilder
    {
        public string EffectCode => "EX-02";

        public void Build(IGraphBuildContext context)
        {
            context?.Log.Info("EX-02: sin grafos propios (compone los de SH-OP-03, SH-TR-01, SH-TR-03, SH-EL-02, SH-EL-04, PP-02 y PS_Fuego).");
        }
    }
}
