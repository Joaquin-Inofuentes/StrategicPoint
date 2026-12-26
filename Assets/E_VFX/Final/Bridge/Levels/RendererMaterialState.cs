// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Cómo están hoy los <c>sharedMaterials</c> de un renderer respecto de lo que guardó el intercambiador: con copias
    /// transparentes de <c>TransparenciaDeOclusores</c>, con los nuestros, con los originales, o con otra cosa.
    /// </summary>
    public readonly struct RendererMaterialState
    {
        public readonly bool ShowsOcclusionCopies;
        public readonly bool ShowsOurs;
        public readonly bool ShowsOriginals;

        public RendererMaterialState(bool showsOcclusionCopies, bool showsOurs, bool showsOriginals)
        {
            ShowsOcclusionCopies = showsOcclusionCopies;
            ShowsOurs = showsOurs;
            ShowsOriginals = showsOriginals;
        }
    }
}
