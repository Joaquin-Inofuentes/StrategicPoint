// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Ajustes por efecto que consulta la compuerta (<c>GatedCueBus</c>). Lo implementa el servicio de ajustes
    /// (assembly Settings, WP-14) y el arranque del juego lo registra como puerto del ámbito. Si no hay ninguno
    /// registrado (showcase y todas las pruebas de Fase 1), <c>ScopeBuilder</c> no crea compuertas y el comportamiento
    /// es exactamente el de Fase 1. Se consulta en cada cue publicado por un efecto: no debe asignar memoria.
    /// </summary>
    public interface IEffectTuning
    {
        /// <summary>true si el efecto (código "SH-OP-01", "LG-04"...) está encendido.</summary>
        bool IsEnabled(string effectCode);

        /// <summary>
        /// Intensidad del efecto: 1 = la de diseño, hasta 1,5. Con 0 o menos la compuerta lo trata como apagado; un valor
        /// que no es número (NaN) se trata como 1.
        /// </summary>
        float Intensity(string effectCode);
    }
}
