// VFXFinal · A2 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Parámetros de <c>ShOp04_SangreEscurridaView</c> (SH-OP-04): cuánto tarda en escurrir la sangre, cuánto en secarse y
    /// cuándo un golpe nuevo se suma a la mancha que ya está. Valores de la ficha: escurrido 6 s, secado 20 s (el
    /// showcase usa 4 y 2 para que el secado entre en el loop de 8 s; lo fija el builder de assets).
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Vistas/SH-OP-04 Sangre escurrida", fileName = "ShOp04_SangreEscurridaViewConfig")]
    public sealed class ShOp04_SangreEscurridaViewConfig : ScriptableObject
    {
        [Tooltip("Segundos en que los chorros van de largo 0 a su largo final (Escurrido 0 -> 1).")]
        [Min(0.05f)]
        public float DripSeconds = ShOp04_SangreEscurridaCurves.DefaultDripSeconds;

        [Tooltip("Segundos de secado (Secado 0 -> 1); empieza cuando termina el escurrido.")]
        [Min(0.05f)]
        public float DrySeconds = ShOp04_SangreEscurridaCurves.DefaultDrySeconds;

        [Tooltip("Un golpe nuevo a menos de esta distancia (m) del anterior sobre el mismo objeto se suma a la mancha (no la reinicia).")]
        [Min(0f)]
        public float MergeRadius = ShOp04_SangreEscurridaCurves.DefaultMergeRadius;

        [Tooltip("Cambio mínimo de Escurrido o Secado para volver a escribir el MaterialPropertyBlock.")]
        [Min(0f)]
        public float MinWriteStep = ShOp04_SangreEscurridaCurves.DefaultMinWriteStep;
    }

    /// <summary>
    /// Curvas puras de la vista de SH-OP-04 (sin Unity: las prueban los tests de EditMode en el runner sombra).
    /// </summary>
    public static class ShOp04_SangreEscurridaCurves
    {
        /// <summary>Escurrido de la ficha (s).</summary>
        public const float DefaultDripSeconds = 6f;

        /// <summary>Secado de la ficha (s).</summary>
        public const float DefaultDrySeconds = 20f;

        /// <summary>Radio de fusión de golpes (m).</summary>
        public const float DefaultMergeRadius = 0.25f;

        /// <summary>Paso mínimo de escritura.</summary>
        public const float DefaultMinWriteStep = 0.002f;

        /// <summary>
        /// Escurrido 0..1 a <paramref name="elapsed"/> segundos del golpe: lineal (la gota baja a velocidad constante,
        /// como un hilo viscoso). Lineal también es lo que pide la aceptación (a): a 1 s de 6 s, 17 %; a 5 s, 83 %.
        /// </summary>
        public static float Drip01(float elapsed, float dripSeconds)
        {
            if (!(elapsed > 0f))
            {
                return 0f;
            }

            float duration = dripSeconds > 1e-4f ? dripSeconds : 1e-4f;
            float t = elapsed / duration;
            return t >= 1f ? 1f : t;
        }

        /// <summary>Secado 0..1: empieza cuando termina el escurrido y sube con salida suave (smoothstep).</summary>
        public static float Dry01(float elapsed, float dripSeconds, float drySeconds)
        {
            float since = elapsed - (dripSeconds > 0f ? dripSeconds : 0f);
            if (!(since > 0f))
            {
                return 0f;
            }

            float duration = drySeconds > 1e-4f ? drySeconds : 1e-4f;
            float t = since / duration;
            if (t >= 1f)
            {
                return 1f;
            }

            return t * t * (3f - 2f * t);
        }

        /// <summary>true si un golpe nuevo en <paramref name="distance"/> metros del anterior se suma a la mancha.</summary>
        public static bool Merges(float distance, float mergeRadius)
        {
            return distance <= mergeRadius;
        }
    }
}
