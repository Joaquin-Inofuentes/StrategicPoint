// VFXFinal · A2 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Ajustes de la vista de SH-TR-04 (charco de sangre con decal de URP). Las curvas están en
    /// <see cref="ShTr04_CharcoSangreCurves"/> (puras, testeables sin Unity).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-TR-04 Charco de sangre", fileName = "ShTr04_CharcoSangreViewConfig")]
    public sealed class ShTr04_CharcoSangreViewConfig : ScriptableObject
    {
        [Tooltip("Pool de decals (ficha 8: tope 12, recicla el más viejo).")]
        public PoolSettings Pool = new PoolSettings(4, ShTr04_CharcoSangreCurves.DefaultPoolMax, OverflowPolicy.RecycleOldest, 0f);

        [Tooltip("Segundos de secado después de crecer (ficha 8: 30; en el showcase 2).")]
        [Min(0.01f)]
        public float DrySeconds = ShTr04_CharcoSangreCurves.DefaultDrySeconds;

        [Tooltip("Profundidad de la caja del decal hacia abajo, en metros (ficha 8: 0,5).")]
        [Min(0.01f)]
        public float ProjectionDepth = ShTr04_CharcoSangreCurves.DefaultProjectionDepth;

        [Tooltip("Cuánto sobresale la caja por encima del piso (para cubrir escalones bajos), en metros.")]
        [Min(0f)]
        public float ProjectionAbove = ShTr04_CharcoSangreCurves.DefaultProjectionAbove;

        [Tooltip("Segundos del fundido final cuando el charco se apaga.")]
        [Min(0.01f)]
        public float FadeSeconds = ShTr04_CharcoSangreCurves.DefaultFadeSeconds;

        [Tooltip("Cambio mínimo de Crecimiento/Secado para volver a escribir el material.")]
        [Min(0f)]
        public float MinWriteStep = ShTr04_CharcoSangreCurves.DefaultMinWriteStep;
    }

    /// <summary>Curvas y tamaños de SH-TR-04 (sin estado; las usan las vistas y los tests).</summary>
    public static class ShTr04_CharcoSangreCurves
    {
        public const int DefaultPoolMax = 12;
        public const float DefaultDrySeconds = 30f;
        public const float DefaultProjectionDepth = 0.5f;
        public const float DefaultProjectionAbove = 0.08f;
        public const float DefaultFadeSeconds = 1.5f;
        public const float DefaultMinWriteStep = 0.002f;

        /// <summary>
        /// Radio del borde del charco (Crecimiento 1, sin irregularidad) en unidades de UV polar del decal: el grafo usa
        /// <c>borde = Crecimiento · 0,92 · (1 - Irregularidad · ruido)</c>. La caja mide <c>2 · radio / 0,92</c> de lado.
        /// </summary>
        public const float EdgeAtFullGrowth = 0.92f;

        /// <summary>Crecimiento 0..1 con salida suave (rápido al principio, se frena al final): <c>1 - (1 - t)^2</c>.</summary>
        public static float Grow01(float elapsed, float growSeconds)
        {
            if (!(growSeconds > 0f))
            {
                return 1f;
            }

            float t = Mathf.Clamp01(elapsed / growSeconds);
            float inv = 1f - t;
            return 1f - inv * inv;
        }

        /// <summary>Secado 0..1: empieza cuando terminó de crecer y sigue un smoothstep en <paramref name="drySeconds"/>.</summary>
        public static float Dry01(float elapsed, float growSeconds, float drySeconds)
        {
            float afterGrow = elapsed - Mathf.Max(0f, growSeconds);
            if (afterGrow <= 0f)
            {
                return 0f;
            }

            if (!(drySeconds > 0f))
            {
                return 1f;
            }

            float t = Mathf.Clamp01(afterGrow / drySeconds);
            return t * t * (3f - 2f * t);
        }

        /// <summary>Factor de fundido del decal (1 visible, 0 apagado) a <paramref name="elapsed"/> segundos del apagado.</summary>
        public static float Fade01(float elapsed, float fadeSeconds)
        {
            if (!(fadeSeconds > 0f))
            {
                return 0f;
            }

            return 1f - Mathf.Clamp01(elapsed / fadeSeconds);
        }

        /// <summary>Lado de la caja del decal para un charco de radio <paramref name="radius"/> (metros).</summary>
        public static float BoxSize(float radius)
        {
            return 2f * Mathf.Max(0.01f, radius) / EdgeAtFullGrowth;
        }

        /// <summary>
        /// Área relativa del charco (proporcional a Crecimiento^2 porque el borde es lineal en Crecimiento): la ficha pide
        /// área(1) / área(0,5) = 4.
        /// </summary>
        public static float RelativeArea(float grow01)
        {
            float g = Mathf.Clamp01(grow01);
            return g * g;
        }
    }
}
