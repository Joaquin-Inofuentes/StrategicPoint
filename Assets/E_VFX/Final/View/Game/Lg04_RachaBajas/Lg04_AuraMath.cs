// VFXFinal · WP-22 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Cuentas puras de <see cref="Lg04_RachaBajasView"/> (sin escena, se prueban fuera de Unity): seguimiento
    /// exponencial, caída del latido, vaivén de la furia con frecuencia limitada y reajuste por intensidad.
    /// </summary>
    public static class Lg04_AuraMath
    {
        /// <summary>Intensidad efectiva por debajo de la cual el vaivén usa la frecuencia y la profundidad "calmas".</summary>
        public const float CalmIntensity = 0.5f;

        /// <summary>Factor de seguimiento exponencial para avanzar <paramref name="delta"/> segundos con constante <paramref name="seconds"/>.</summary>
        public static float FollowFactor(float delta, float seconds)
        {
            if (delta <= 0f)
            {
                return 0f;
            }

            return 1f - Mathf.Exp(-delta / Mathf.Max(0.01f, seconds));
        }

        /// <summary>Latido que vale <paramref name="peak"/> al empezar y 0 a los <paramref name="seconds"/>.</summary>
        public static float Pulse(float peak, float elapsed, float seconds, float exponent)
        {
            if (peak <= 0f || elapsed < 0f)
            {
                return 0f;
            }

            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds));
            return peak * Mathf.Pow(1f - t, Mathf.Max(0.1f, exponent));
        }

        /// <summary>
        /// 0 con intensidad efectiva <see cref="CalmIntensity"/> o menos, 1 con intensidad 1 o más: cuánto del vaivén
        /// "normal" se usa. "Reducir destellos" topea la intensidad en 0,5, así que con esa opción el vaivén queda calmo.
        /// </summary>
        public static float Liveliness(float intensity)
        {
            return Mathf.Clamp01((intensity - CalmIntensity) / (1f - CalmIntensity));
        }

        /// <summary>Ciclos por segundo del vaivén de la furia para esa intensidad efectiva (siempre menor a 3).</summary>
        public static float FuryBeatsPerSecond(float intensity, float normalHz, float calmHz)
        {
            float hz = Mathf.Lerp(calmHz, normalHz, Liveliness(intensity));
            return Mathf.Clamp(hz, 0f, 2.9f);
        }

        /// <summary>Profundidad del vaivén (0..1) para esa intensidad efectiva.</summary>
        public static float FuryDepth(float intensity, float calmDepth)
        {
            return Mathf.Lerp(Mathf.Clamp01(calmDepth), 1f, Liveliness(intensity));
        }

        /// <summary>
        /// Vaivén de la furia para una fase en radianes: entre 1 - profundidad x (1 - piso) y 1. Con profundidad 0 vale 1
        /// siempre (sin parpadeo).
        /// </summary>
        public static float FuryWave(float phaseRadians, float floor, float depth)
        {
            float oscillation = 0.5f + 0.5f * Mathf.Sin(phaseRadians);
            float dip = Mathf.Clamp01(depth) * (1f - Mathf.Clamp01(floor));
            return 1f - dip * (1f - oscillation);
        }

        /// <summary>
        /// Reajuste de un valor que ya pasó por la compuerta con <paramref name="intensityAtCue"/> cuando la intensidad
        /// actual es <paramref name="intensityNow"/> (clase Pantalla: lo que ya está a la vista sigue al ajuste). Limitado
        /// a 0..1. Sin intensidad conocida (≤ 0 o NaN) devuelve el valor tal cual.
        /// </summary>
        public static float Rebase(float value, float intensityAtCue, float intensityNow)
        {
            if (!(intensityAtCue > 0f) || float.IsNaN(intensityNow))
            {
                return Mathf.Clamp01(value);
            }

            return Mathf.Clamp01(value * Mathf.Max(0f, intensityNow) / intensityAtCue);
        }
    }
}
