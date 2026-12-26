// VFXFinal · WP-21 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>Estado visual de una baja confirmada en un instante (lo que la vista escribe en los materiales).</summary>
    public readonly struct Lg03BajaFrame
    {
        /// <summary>_Avance del anillo (0 a 1): se abre, ondula y se deshace.</summary>
        public readonly float RingProgress01;

        /// <summary>_Opacidad del anillo.</summary>
        public readonly float RingOpacity01;

        /// <summary>_Altura del puntaje (m sobre su base).</summary>
        public readonly float ScoreHeight;

        /// <summary>_Opacidad del puntaje.</summary>
        public readonly float ScoreOpacity01;

        /// <summary>true cuando las dos piezas terminaron.</summary>
        public readonly bool Finished;

        public Lg03BajaFrame(float ringProgress01, float ringOpacity01, float scoreHeight, float scoreOpacity01, bool finished)
        {
            RingProgress01 = ringProgress01;
            RingOpacity01 = ringOpacity01;
            ScoreHeight = scoreHeight;
            ScoreOpacity01 = scoreOpacity01;
            Finished = finished;
        }
    }

    /// <summary>Tiempos y medidas que usa <see cref="Lg03BajaPlan"/> (copiados de la config de la vista).</summary>
    public struct Lg03BajaTuning
    {
        public float RingSeconds;
        public float ScoreSeconds;
        public float ScoreRiseMeters;

        public static Lg03BajaTuning CreateDefault()
        {
            return new Lg03BajaTuning { RingSeconds = 0.9f, ScoreSeconds = 1.2f, ScoreRiseMeters = 1.2f };
        }
    }

    /// <summary>
    /// Cálculo puro de LG-03 (sin llamadas nativas de Unity: lo prueban los tests de EditMode también fuera del Editor):
    /// curvas de tiempo del anillo y del puntaje, cantidad de cifras y elección del punto de suelo entre los golpes de un
    /// rayo.
    /// </summary>
    public static class Lg03BajaPlan
    {
        /// <summary>Tope de lo que dibujan los tres dígitos de siete segmentos.</summary>
        public const int MaxShownValue = 999;

        /// <summary>Parte final del anillo en la que baja la opacidad (el shader además lo deshace con ruido).</summary>
        public const float RingFadeStart = 0.7f;

        /// <summary>Fracción de la vida del puntaje que tarda en aparecer.</summary>
        public const float ScoreFadeIn = 0.08f;

        /// <summary>Desde qué fracción de la vida del puntaje empieza a desvanecerse.</summary>
        public const float ScoreFadeOutStart = 0.6f;

        /// <summary>Estado a los <paramref name="seconds"/> de la baja.</summary>
        public static Lg03BajaFrame Evaluate(float seconds, in Lg03BajaTuning tuning)
        {
            float ringSeconds = tuning.RingSeconds > 0.01f ? tuning.RingSeconds : 0.01f;
            float scoreSeconds = tuning.ScoreSeconds > 0.01f ? tuning.ScoreSeconds : 0.01f;
            float t = seconds > 0f ? seconds : 0f;

            float ring = Saturate(t / ringSeconds);
            float ringOpacity = 1f - SmoothStep(RingFadeStart, 1f, ring);

            float s = Saturate(t / scoreSeconds);
            float rise = tuning.ScoreRiseMeters > 0f ? tuning.ScoreRiseMeters : 0f;
            float inv = 1f - s;
            float height = rise * (1f - inv * inv * inv);   // sale rápido y frena (ease-out cúbico)
            float fadeIn = SmoothStep(0f, ScoreFadeIn, s);
            float fadeOut = 1f - SmoothStep(ScoreFadeOutStart, 1f, s);
            float scoreOpacity = fadeIn * fadeOut;

            bool finished = t >= ringSeconds && t >= scoreSeconds;
            return new Lg03BajaFrame(ring, finished ? 0f : ringOpacity, height, finished ? 0f : scoreOpacity, finished);
        }

        /// <summary>Valor dentro de lo que se puede dibujar (0..999).</summary>
        public static int ClampValue(int value)
        {
            return value < 0 ? 0 : (value > MaxShownValue ? MaxShownValue : value);
        }

        /// <summary>Cifras de un valor ya acotado (1 a 3): el shader las cuenta igual para ubicar el signo.</summary>
        public static int DigitCount(int value)
        {
            int v = ClampValue(value);
            return v >= 100 ? 3 : (v >= 10 ? 2 : 1);
        }

        /// <summary>
        /// Elige el suelo entre los <paramref name="count"/> golpes de un rayo hacia abajo: el más cercano al punto de
        /// salida cuya normal no supere la pendiente (<paramref name="minUpDot"/> = cos de la pendiente máxima) y que no
        /// esté más arriba que <paramref name="maxAbove"/> respecto del cue (así un cuerpo o un techo no cuentan).
        /// </summary>
        public static bool PickGround(Vector3[] points, Vector3[] normals, float[] distances, int count, Vector3 cuePosition,
            float maxAbove, float minUpDot, out Vector3 point, out Vector3 normal)
        {
            point = cuePosition;
            normal = new Vector3(0f, 1f, 0f);
            if (points == null || normals == null || distances == null)
            {
                return false;
            }

            int n = count;
            if (n > points.Length) n = points.Length;
            if (n > normals.Length) n = normals.Length;
            if (n > distances.Length) n = distances.Length;

            int best = -1;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                Vector3 nrm = SafeNormal(normals[i]);
                if (nrm.y < minUpDot || points[i].y > cuePosition.y + maxAbove)
                {
                    continue;
                }

                if (distances[i] < bestDistance)
                {
                    bestDistance = distances[i];
                    best = i;
                }
            }

            if (best < 0)
            {
                return false;
            }

            point = points[best];
            normal = SafeNormal(normals[best]);
            return true;
        }

        /// <summary>Normal unitaria; si llega nula o inválida, +Y.</summary>
        public static Vector3 SafeNormal(Vector3 value)
        {
            float sq = value.x * value.x + value.y * value.y + value.z * value.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return new Vector3(0f, 1f, 0f);
            }

            float inv = 1f / Mathf.Sqrt(sq);
            return new Vector3(value.x * inv, value.y * inv, value.z * inv);
        }

        /// <summary>cos(grados) sin llamadas nativas.</summary>
        public static float CosDegrees(float degrees)
        {
            return (float)System.Math.Cos(degrees * (System.Math.PI / 180.0));
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            float t = Saturate((x - edge0) / (edge1 - edge0));
            return t * t * (3f - 2f * t);
        }
    }
}
