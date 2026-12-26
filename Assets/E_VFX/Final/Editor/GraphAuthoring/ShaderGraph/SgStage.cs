// VFXFinal · WP-16 · contrato v1
namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Contexto de vértice o de fragmento. <c>Set("NombreDelBloque", valor)</c> conecta a un bloque; los atajos
    /// tipados hacen lo mismo. Un bloque que el target no tiene activo lanza (ej. Alpha en un Lit opaco sin AlphaClip).
    /// </summary>
    public sealed class SgStage
    {
        internal readonly SgGraph Graph;
        internal readonly bool IsVertex;

        internal SgStage(SgGraph graph, bool isVertex)
        {
            Graph = graph;
            IsVertex = isVertex;
        }

        /// <summary>Conecta a un bloque por nombre: vértice Position, Normal, Tangent; fragmento BaseColor, NormalTS,
        /// Metallic, Smoothness, Emission, Occlusion, Alpha, AlphaClipThreshold (Decal: además NormalAlpha, MAOSAlpha).</summary>
        public SgStage Set(string blockName, SgPort value)
        {
            Graph.ConnectBlock(IsVertex, blockName, value);
            return this;
        }

        // Vértice
        public SgStage Position(SgPort value) { return Set("Position", value); }

        /// <summary>En vértice, la normal del objeto; en fragmento, la normal en espacio tangente (bloque NormalTS).</summary>
        public SgStage Normal(SgPort value) { return Set(IsVertex ? "Normal" : "NormalTS", value); }
        public SgStage Tangent(SgPort value) { return Set("Tangent", value); }

        // Fragmento
        public SgStage BaseColor(SgPort value) { return Set("BaseColor", value); }
        public SgStage NormalTS(SgPort value) { return Set("NormalTS", value); }
        public SgStage Metallic(SgPort value) { return Set("Metallic", value); }
        public SgStage Smoothness(SgPort value) { return Set("Smoothness", value); }
        public SgStage Emission(SgPort value) { return Set("Emission", value); }
        public SgStage Occlusion(SgPort value) { return Set("Occlusion", value); }
        public SgStage Alpha(SgPort value) { return Set("Alpha", value); }
        public SgStage AlphaClipThreshold(SgPort value) { return Set("AlphaClipThreshold", value); }
    }
}
