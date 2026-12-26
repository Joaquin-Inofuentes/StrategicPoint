// VFXFinal · WP-19 · contrato v1
namespace DaVinci.VFXFinal.Editor
{
    /// <summary>
    /// Contribución de una rebanada a los grafos (anexo B 11.1). El pipeline la descubre por <c>TypeCache</c>, la crea
    /// con su constructor vacío y la llama una vez por corrida, en orden de <see cref="EffectCode"/>.
    /// Reglas: idempotente (crea o sobrescribe el mismo archivo, nunca borra), escribe sólo bajo <c>Shaders/</c> y
    /// <c>VFXGraphs/</c>, no lee la escena abierta, no usa <c>Selection</c>, no abre ventanas.
    /// </summary>
    public interface IEffectGraphBuilder
    {
        /// <summary>Código del efecto ("SH-OP-01"). Ordena la ejecución y filtra <c>-vfxOnly</c>.</summary>
        string EffectCode { get; }

        /// <summary>Crea o sobrescribe los <c>.shadergraph</c>, <c>.shadersubgraph</c> y <c>.vfx</c> del efecto.</summary>
        void Build(IGraphBuildContext context);
    }
}
