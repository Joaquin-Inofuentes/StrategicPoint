// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Escala una cue por la intensidad de su efecto (0 &lt; intensidad, 1 = sin cambio). Devuelve la cue nueva: las
    /// cues son inmutables. Para <see cref="CueScalerTable"/>.
    /// </summary>
    public delegate T CueScaler<T>(in T cue, float intensity) where T : struct, ICue;
}
