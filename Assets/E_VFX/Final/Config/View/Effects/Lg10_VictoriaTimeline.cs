// VFXFinal · WP-24 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Línea de tiempo pura de LG-10 · Victoria, en segundos del ámbito desde el cue (el reloj del ámbito corre con el
    /// tiempo del juego: en la Operación la pantalla de resultado pone el juego a 0,35 y el final se ve en cámara lenta;
    /// con la pausa queda congelado). Mástil que crece, estandarte que sube, color cálido de pantalla que entra con un
    /// barrido cuando terminó la toma (espera configurable), texto, y al final todo baja y se apaga.
    /// </summary>
    public readonly struct Lg10_VictoriaTimeline
    {
        public readonly float MastRiseSeconds;
        public readonly float HoistDelaySeconds;
        public readonly float HoistSeconds;
        public readonly float ColorDelaySeconds;
        public readonly float ColorFadeInSeconds;
        public readonly float ColorSweepSeconds;
        public readonly float ColorFadeOutStart;
        public readonly float ColorFadeOutSeconds;
        public readonly float TextDelaySeconds;
        public readonly float FinaleSeconds;
        public readonly float RetreatSeconds;

        public Lg10_VictoriaTimeline(float mastRiseSeconds, float hoistDelaySeconds, float hoistSeconds, float colorDelaySeconds,
            float colorFadeInSeconds, float colorSweepSeconds, float colorFadeOutStart, float colorFadeOutSeconds, float textDelaySeconds,
            float finaleSeconds, float retreatSeconds)
        {
            MastRiseSeconds = NonNegative(mastRiseSeconds);
            HoistDelaySeconds = NonNegative(hoistDelaySeconds);
            HoistSeconds = NonNegative(hoistSeconds);
            ColorDelaySeconds = NonNegative(colorDelaySeconds);
            ColorFadeInSeconds = NonNegative(colorFadeInSeconds);
            ColorSweepSeconds = NonNegative(colorSweepSeconds);
            FinaleSeconds = Mathf.Max(NonNegative(finaleSeconds), 0.1f);
            ColorFadeOutStart = Mathf.Min(NonNegative(colorFadeOutStart), FinaleSeconds);
            ColorFadeOutSeconds = NonNegative(colorFadeOutSeconds);
            TextDelaySeconds = NonNegative(textDelaySeconds);
            RetreatSeconds = Mathf.Min(NonNegative(retreatSeconds), FinaleSeconds);
        }

        /// <summary>Altura del mástil 0..1 (sale del piso con salida suave y baja en la retirada).</summary>
        public float MastGrowth(float t)
        {
            float grow = 1f - Square(1f - Progress(t, 0f, MastRiseSeconds));
            return grow * (1f - Retreat(t));
        }

        /// <summary>Izado del estandarte 0..1 (suavizado; baja en la retirada).</summary>
        public float Hoist(float t)
        {
            return SmoothStep01(Progress(t, HoistDelaySeconds, HoistSeconds)) * (1f - Retreat(t));
        }

        /// <summary>Cambio de color de pantalla 0..1: espera, entra, se sostiene y sale antes del final.</summary>
        public float ColorAmount(float t)
        {
            float fadeIn = SmoothStep01(Progress(t, ColorDelaySeconds, ColorFadeInSeconds));
            float fadeOut = Progress(t, ColorFadeOutStart, ColorFadeOutSeconds);
            return fadeIn * (1f - fadeOut);
        }

        /// <summary>Barrido que acompaña la entrada del color 0..1 (0 y 1 = sin barrido).</summary>
        public float ColorSweep(float t)
        {
            return Progress(t, ColorDelaySeconds, ColorSweepSeconds);
        }

        /// <summary>Alfa del texto de victoria: entra un poco después del color y se va con él.</summary>
        public float TextAlpha(float t)
        {
            float appear = Progress(t, TextDelaySeconds, 0.5f);
            return appear * (1f - Progress(t, ColorFadeOutStart, ColorFadeOutSeconds));
        }

        /// <summary>Retirada final 0..1 (mástil y estandarte bajan en los últimos <see cref="RetreatSeconds"/>).</summary>
        public float Retreat(float t)
        {
            return Progress(t, FinaleSeconds - RetreatSeconds, RetreatSeconds);
        }

        /// <summary>true cuando terminó todo.</summary>
        public bool IsFinished(float t)
        {
            return t >= FinaleSeconds;
        }

        private static float Progress(float value, float start, float length)
        {
            if (length <= 0f)
            {
                return value >= start ? 1f : 0f;
            }

            return Mathf.Clamp01((value - start) / length);
        }

        private static float SmoothStep01(float x)
        {
            float t = Mathf.Clamp01(x);
            return t * t * (3f - 2f * t);
        }

        private static float Square(float x)
        {
            return x * x;
        }

        private static float NonNegative(float value)
        {
            return float.IsNaN(value) || float.IsInfinity(value) || value < 0f ? 0f : value;
        }
    }
}
