// VFXFinal · WP-12 · contrato v1 · categoría Logro: WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>
    /// Categoría de la consigna a la que responde un efecto (define el color de la banda de la ficha).
    /// <see cref="Logro"/> (v2-SP, al final para no mover los valores de Fase 1): los diez efectos de logro, 30 a 39.
    /// </summary>
    public enum EffectCategory
    {
        ShaderOpaco,
        ShaderTransparente,
        ShaderEleccion,
        PostProceso,
        Particulas,
        Complejo,
        Extra,
        Logro,
    }

    /// <summary>Método de construcción del efecto. Los nombres coinciden con los del seed (plan, 7.1).</summary>
    public enum EffectMethod
    {
        ShaderGraphLit,
        ShaderGraphUnlit,
        ShaderGraphDecal,
        FullscreenShaderGraph,
        VfxGraph,
        Shuriken,
        Compuesto,
    }

    /// <summary>Respuesta de un chequeo de la consigna: No = 0, Yes = 1, NA = 2 (no aplica).</summary>
    public enum TriState
    {
        No = 0,
        Yes = 1,
        NA = 2,
    }

    /// <summary>Qué mueve las variables dinámicas del efecto.</summary>
    public enum DynamicDriver
    {
        Ninguno,
        Codigo,
        Animacion,
        CodigoYAnimacion,
    }

    /// <summary>Tipo de estación del showcase donde se muestra el efecto.</summary>
    public enum StationKind
    {
        Tarima,
        Arena,
        Monitor,
    }
}
