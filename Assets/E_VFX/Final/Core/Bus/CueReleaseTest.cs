// VFXFinal · WP-10 · contrato v2-SP
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// true si la cue cierra algo que quedó encendido (un loop que se apaga, un aura que termina): esas pasan aunque el
    /// efecto esté apagado, para que nada quede prendido. Para <see cref="CueScalerTable"/>.
    /// </summary>
    public delegate bool CueReleaseTest<T>(in T cue) where T : struct, ICue;
}
