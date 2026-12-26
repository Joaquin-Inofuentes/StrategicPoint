// VFXFinal · WP-11 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Saneado de los números que llegan del juego (pueden venir NaN, infinitos o fuera de rango). Funciones puras,
    /// sin estado.
    /// </summary>
    public static class MirrorMath
    {
        /// <summary>true si no es NaN ni infinito.</summary>
        public static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        /// <summary>true si las tres componentes son finitas.</summary>
        public static bool IsFinite(Vector3 value)
        {
            return IsFinite(value.x) && IsFinite(value.y) && IsFinite(value.z);
        }

        /// <summary>El valor limitado a 0..1; NaN o infinito dan <paramref name="fallback"/>.</summary>
        public static float Clamp01(float value, float fallback)
        {
            return IsFinite(value) ? Mathf.Clamp01(value) : Mathf.Clamp01(fallback);
        }

        /// <summary>El valor si es positivo y finito; si no, <paramref name="fallback"/>.</summary>
        public static float PositiveOr(float value, float fallback)
        {
            return value > 0f && !float.IsInfinity(value) ? value : fallback;
        }

        /// <summary>El valor si es cero o positivo y finito; si no, 0.</summary>
        public static float NonNegative(float value)
        {
            return value > 0f && !float.IsInfinity(value) ? value : 0f;
        }

        /// <summary>La normal normalizada; si es cero o no finita, <see cref="Vector3.up"/>.</summary>
        public static Vector3 NormalOrUp(Vector3 normal)
        {
            return IsFinite(normal) && normal.sqrMagnitude > 1e-8f ? normal.normalized : Vector3.up;
        }

        /// <summary>El vector si es finito; si no, cero.</summary>
        public static Vector3 FiniteOrZero(Vector3 value)
        {
            return IsFinite(value) ? value : Vector3.zero;
        }
    }
}
