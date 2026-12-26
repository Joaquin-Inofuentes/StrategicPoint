// VFXFinal · Fase Coherencia · variantes de los efectos (7.D) · contrato v2-SP (aditivo)
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Último paso de la compuerta: recibe el cue que un efecto publica (ya escalado) y publica en
    /// <paramref name="target"/> su variante (uno o más cues). Con intensidad 0 es un cierre de efecto apagado.
    /// </summary>
    public interface ICueVariator
    {
        void Publish<T>(string effectCode, float intensity, in T cue, ICueBus target) where T : struct, ICue;
    }

    /// <summary>Instalador que trae un <see cref="ICueVariator"/>; <see cref="ScopeBuilder"/> se lo da a las compuertas.</summary>
    public interface ICueVariatorSource
    {
        ICueVariator Variator { get; }
    }
}
