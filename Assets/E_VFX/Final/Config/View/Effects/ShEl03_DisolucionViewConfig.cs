// VFXFinal · A2 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de SH-EL-03 (disolución del soldado caído). Ver <see cref="ShEl03_DisolucionCurves"/> para las
    /// curvas (puras, testeables sin Unity).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-EL-03 Disolución", fileName = "ShEl03_DisolucionViewConfig")]
    public sealed class ShEl03_DisolucionViewConfig : ScriptableObject
    {
        [Tooltip("Potencia de la curva de avance: Disolución = t ^ Ease (1 = lineal; 1,4 arranca lento y acelera).")]
        [Min(0.1f)]
        public float Ease = ShEl03_DisolucionCurves.DefaultEase;

        [Tooltip("Avance (0..1) a partir del cual el cuerpo deja de proyectar sombra.")]
        [Range(0f, 1f)]
        public float DisableShadowsAt = ShEl03_DisolucionCurves.DefaultDisableShadowsAt;

        [Tooltip("Duración a usar si el cue llega con 0 segundos.")]
        [Min(0.01f)]
        public float FallbackSeconds = ShEl03_DisolucionCurves.DefaultFallbackSeconds;

        [Tooltip("Cambio mínimo de Disolución para volver a escribir el bloque (ahorra escrituras).")]
        [Min(0f)]
        public float MinWriteStep = ShEl03_DisolucionCurves.DefaultMinWriteStep;
    }

    /// <summary>Curvas de SH-EL-03 (sin estado; las usan la vista y los tests).</summary>
    public static class ShEl03_DisolucionCurves
    {
        /// <summary>Potencia por defecto de la curva (ficha 11: 1,4).</summary>
        public const float DefaultEase = 1.4f;

        /// <summary>Avance desde el que se apagan las sombras (ficha 11: 0,9).</summary>
        public const float DefaultDisableShadowsAt = 0.9f;

        /// <summary>Duración si el cue no trae una válida (la de SoldierLifecycle por defecto).</summary>
        public const float DefaultFallbackSeconds = 3f;

        /// <summary>Paso mínimo de escritura.</summary>
        public const float DefaultMinWriteStep = 0.002f;

        /// <summary>
        /// Avance 0..1 de la disolución a <paramref name="elapsed"/> segundos del cue: <c>clamp01(elapsed / duración) ^ ease</c>.
        /// Duración no positiva = ya terminó.
        /// </summary>
        public static float Progress01(float elapsed, float durationSeconds, float ease)
        {
            if (!(durationSeconds > 0f))
            {
                return 1f;
            }

            float t = Mathf.Clamp01(elapsed / durationSeconds);
            float power = ease > 0.01f ? ease : 1f;
            return t <= 0f ? 0f : (t >= 1f ? 1f : Mathf.Pow(t, power));
        }

        /// <summary>Valor de <c>_Disolucion</c> para un avance: el avance, o 1 - avance si el cue es inverso (rematerializar).</summary>
        public static float Dissolve01(float progress01, bool reverse)
        {
            float p = Mathf.Clamp01(progress01);
            return reverse ? 1f - p : p;
        }

        /// <summary>true si con esa disolución el cuerpo todavía proyecta sombra.</summary>
        public static bool CastsShadows(float dissolve01, float disableShadowsAt)
        {
            return dissolve01 < disableShadowsAt;
        }

        /// <summary>true si con esa disolución queda algo visible (en 1 se apagan los renderers).</summary>
        public static bool Visible(float dissolve01)
        {
            return dissolve01 < 1f;
        }
    }
}
