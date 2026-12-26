// VFXFinal · WP-19 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.GraphAuthoring;

namespace DaVinci.VFXFinal.Editor
{
    /// <summary>
    /// Lo que recibe un <see cref="IEffectGraphBuilder"/> (anexo B 11.1). Todas las rutas son relativas a
    /// <c>Assets/E_VFX/Final/</c>: <c>"Shaders/SH-OP-01_Degradacion.shadergraph"</c>.
    /// </summary>
    public interface IGraphBuildContext
    {
        /// <summary>Grafo nuevo (o que sobrescribe el existente, conservando el .meta) en <c>Shaders/</c>.</summary>
        SgGraph ShaderGraph(string relativePath, SgTarget target);

        /// <summary>Subgraph nuevo en <c>Shaders/</c> (por convención <c>Shaders/SubGraphs/SGS_*.shadersubgraph</c>).</summary>
        SgGraph SubGraph(string relativePath);

        /// <summary>Grafo de VFX nuevo en <c>VFXGraphs/</c>.</summary>
        VfxGraph VfxGraph(string relativePath);

        /// <summary>
        /// Ruta completa (<c>Assets/E_VFX/Final/...</c>) de un subgraph compartido: <c>"SGS_RampaCalor"</c> o
        /// <c>"VFXS_DireccionCono"</c>. Lanza con un mensaje claro si todavía no existe.
        /// </summary>
        string SharedSubGraph(string name);

        ILog Log { get; }
    }
}
