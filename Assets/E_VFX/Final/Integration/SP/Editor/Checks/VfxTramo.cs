// VFXFinal · WP-18 · contrato v2-SP
namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Tramo del nivel en el que se disparó un cue (anexo B SP: Bosque = objetivos 1 a 3, Ruta = 4, Ciudad = 5 y 6).
    /// Los valores son índices de arreglo del registrador: no se renumeran.
    /// </summary>
    public enum VfxTramo
    {
        Ninguno = 0,
        Bosque = 1,
        Ruta = 2,
        Ciudad = 3,
    }
}
