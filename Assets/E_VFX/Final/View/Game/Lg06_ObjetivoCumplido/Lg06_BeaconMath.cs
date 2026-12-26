// VFXFinal · WP-22 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Curvas puras de <see cref="Lg06_ObjetivoCumplidoView"/> (sin escena, se prueban fuera de Unity): aparición,
    /// colapso con destello al final, desvanecido y onda del suelo. Todo en función del tiempo transcurrido.
    /// </summary>
    public static class Lg06_BeaconMath
    {
        /// <summary>Visibilidad al aparecer: 0 a 1 en <paramref name="seconds"/> con Smoothstep.</summary>
        public static float Appear(float elapsed, float seconds)
        {
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds));
            return t * t * (3f - 2f * t);
        }

        /// <summary>Avance del colapso (0..1) en <paramref name="seconds"/>.</summary>
        public static float Collapse(float elapsed, float seconds)
        {
            return Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds));
        }

        /// <summary>
        /// Visibilidad durante el colapso: 1 hasta <c>1 - fadePortion</c> del avance y después cae a 0 exacto en 1.
        /// </summary>
        public static float CollapseVisibility(float collapse01, float fadePortion)
        {
            float portion = Mathf.Clamp(fadePortion, 0.01f, 1f);
            float start = 1f - portion;
            if (collapse01 <= start)
            {
                return 1f;
            }

            float t = Mathf.Clamp01((collapse01 - start) / portion);
            return 1f - t * t * (3f - 2f * t);
        }

        /// <summary>
        /// Destello del colapso: triángulo de ancho <paramref name="flashSeconds"/> que termina justo en
        /// <paramref name="collapseSeconds"/> (pico medio destello antes). 0 fuera de esa ventana.
        /// </summary>
        public static float Flash(float elapsed, float collapseSeconds, float flashSeconds)
        {
            float half = Mathf.Max(0.005f, flashSeconds * 0.5f);
            float center = collapseSeconds - half;
            return Mathf.Clamp01(1f - Mathf.Abs(elapsed - center) / half);
        }

        /// <summary>Desvanecido lineal desde <paramref name="from"/> hasta 0 en <paramref name="seconds"/>.</summary>
        public static float Fade(float elapsed, float seconds, float from)
        {
            return Mathf.Clamp01(from) * (1f - Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds)));
        }

        /// <summary>Avance de la onda del suelo (0..1).</summary>
        public static float RingProgress(float elapsed, float seconds)
        {
            return Mathf.Clamp01(elapsed / Mathf.Max(0.01f, seconds));
        }

        /// <summary>Radio de la onda: sale rápido y frena (1 - (1 - t)^2).</summary>
        public static float RingRadius(float progress01, float startRadius, float endRadius)
        {
            float t = Mathf.Clamp01(progress01);
            float eased = 1f - (1f - t) * (1f - t);
            return Mathf.Lerp(startRadius, endRadius, eased);
        }
    }
}
