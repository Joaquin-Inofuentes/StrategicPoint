// VFXFinal · WP-25 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Tramos de la Operación como banderas (anexo B SP, 1): <c>Bosque</c> = <c>SC_Operacion_Cuarteles</c> (Infiltrar,
    /// Puestos, CentroDeDatos), <c>Ruta</c> = <c>SC_Operacion_Ruta</c> (Huir), <c>Ciudad</c> = <c>SC_Operacion_Ciudad</c>
    /// (Resistir, Extraer). Son los mismos nombres de <c>Seeds/Shared/uso_en_juego.json</c>.
    /// </summary>
    [Flags]
    public enum SegmentMask
    {
        None = 0,
        Bosque = 1,
        Ruta = 2,
        Ciudad = 4,
        Todos = Bosque | Ruta | Ciudad,
    }
}
