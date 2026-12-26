// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Reloj del ámbito. Modelos, controllers y vistas lo usan en lugar de <c>UnityEngine.Time</c>: así se puede
    /// testear, pausar por estación y reproducir.
    /// </summary>
    public interface IClock
    {
        /// <summary>Segundos desde el inicio del ámbito.</summary>
        float Time { get; }

        /// <summary>Duración del último avance, en segundos.</summary>
        float DeltaTime { get; }

        /// <summary>Cantidad de avances desde el inicio del ámbito.</summary>
        int Frame { get; }
    }
}
