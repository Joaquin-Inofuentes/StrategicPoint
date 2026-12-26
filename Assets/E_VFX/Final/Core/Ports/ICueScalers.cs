// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Escaladores de intensidad por tipo de cue, y qué cues "cierran" algo. Lo implementa la tabla de escaladores del
    /// servicio de ajustes (<c>Settings/CueScalerTable</c>, WP-14) y lo usa la compuerta. Sin implementación registrada
    /// la compuerta sólo enciende y apaga. Los métodos son genéricos para no encajonar el cue: no deben asignar memoria.
    /// </summary>
    public interface ICueScalers
    {
        /// <summary>
        /// Devuelve en <paramref name="scaled"/> el cue con la intensidad aplicada (1 = sin cambio). false si ese tipo
        /// de cue no se escala: la compuerta lo publica tal cual.
        /// </summary>
        bool TryScale<T>(in T cue, float intensity, out T scaled) where T : struct, ICue;

        /// <summary>
        /// true si el cue apaga o cierra algo que el efecto dejó encendido (un bucle con On = false, una baliza que se
        /// oculta, un aura con nivel 0): pasa aunque el efecto esté apagado, para que nada quede colgado.
        /// </summary>
        bool IsRelease<T>(in T cue) where T : struct, ICue;
    }
}
