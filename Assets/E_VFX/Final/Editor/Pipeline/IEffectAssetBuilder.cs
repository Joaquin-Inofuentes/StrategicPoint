// VFXFinal · WP-19 · contrato v1
namespace DaVinci.VFXFinal.Editor
{
    /// <summary>
    /// Contribución de una rebanada a los assets (anexo B 11.1): materiales, configs, instalador de efecto, escenario,
    /// prefab de vista y prefab de estación. El pipeline la llama después de los grafos y de los instaladores de
    /// modelos, ordenada por <see cref="Order"/> y después por <see cref="EffectCode"/>.
    /// </summary>
    public interface IEffectAssetBuilder
    {
        /// <summary>Código del efecto ("SH-OP-01"). Filtra <c>-vfxOnly</c>.</summary>
        string EffectCode { get; }

        /// <summary>0 compartidos, 100 atómicos, 200 complejos (los complejos usan assets de sus atómicos).</summary>
        int Order { get; }

        /// <summary>Carga o crea los assets del efecto. Nunca borra y recrea: se perdería el GUID.</summary>
        void Build(IAssetBuildContext context);
    }
}
