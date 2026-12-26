// VFXFinal · WP-23 · contrato v2-SP
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Cuentas de LG-07 sin estado ni escena (las usan <c>Lg07_HologramaView</c> y las pruebas). La absorción de vértices
    /// replica en C# lo que hace <c>SGS_AbsorberHaciaPunto</c> (WP-17) dentro del shader: así la aceptación "al terminar,
    /// ningún vértice queda a más de 5 cm del destino" se puede medir sin GPU.
    /// </summary>
    public static class Lg07_RecogerItemMath
    {
        public const float DefaultMaterializeSeconds = 0.12f;
        public const float DefaultAbsorbSeconds = 0.45f;
        public const float DefaultDelay = 0.6f;
        public const float DefaultLineDensity = 14f;
        public const float DefaultLineSpeed = 1.5f;
        public const float DefaultShakeAmplitude = 0.012f;
        public const float DefaultFallbackLift = 1.3f;

        /// <summary>Tolerancia de la ficha: al terminar, cada vértice a 5 cm o menos del destino.</summary>
        public const float AcceptanceDistance = 0.05f;

        /// <summary>Desde qué absorción se desvanece la copia (se deshace al llegar).</summary>
        public const float FadeStart = 0.7f;

        /// <summary>La mano, en el espacio local de la cámara: abajo a la derecha, medio metro adelante.</summary>
        public static readonly Vector3 DefaultHandOffset = new Vector3(0.22f, -0.32f, 0.45f);

        /// <summary>Paleta de logros: blanco = acierto; el arma en dorado frío, curación en verde, explosivos en ámbar.</summary>
        public static readonly Color DefaultWeaponColor = new Color(0.55f, 0.85f, 1f, 1f);
        public static readonly Color DefaultGrenadesColor = new Color(1f, 0.62f, 0.25f, 1f);
        public static readonly Color DefaultFlaresColor = new Color(1f, 0.35f, 0.3f, 1f);
        public static readonly Color DefaultMedkitColor = new Color(0.4f, 1f, 0.55f, 1f);
        public static readonly Color DefaultAmmoColor = new Color(0.95f, 0.95f, 0.8f, 1f);

        /// <summary>Segundos totales del efecto (aparecer + absorber).</summary>
        public static float TotalSeconds(float materializeSeconds, float absorbSeconds)
        {
            return Mathf.Max(0f, materializeSeconds) + Mathf.Max(0.05f, absorbSeconds);
        }

        /// <summary>Valor de <c>_Absorcion</c> (0..1) a <paramref name="elapsed"/> segundos del cue.</summary>
        public static float Absorption01(float elapsed, float materializeSeconds, float absorbSeconds)
        {
            float wait = Mathf.Max(0f, materializeSeconds);
            if (!(elapsed > wait))
            {
                return 0f;
            }

            return Mathf.Clamp01((elapsed - wait) / Mathf.Max(0.05f, absorbSeconds));
        }

        /// <summary>
        /// Opacidad (0..1): sube en el tiempo de aparición, queda en 1 y se apaga desde <see cref="FadeStart"/> de
        /// absorción hasta 0 al llegar.
        /// </summary>
        public static float Opacity01(float elapsed, float materializeSeconds, float absorbSeconds)
        {
            if (!(elapsed > 0f))
            {
                return 0f;
            }

            float wait = Mathf.Max(0f, materializeSeconds);
            float fadeIn = wait > 0f ? Mathf.Clamp01(elapsed / wait) : 1f;
            float absorption = Absorption01(elapsed, materializeSeconds, absorbSeconds);
            float fadeOut = 1f - Smooth01((absorption - FadeStart) / (1f - FadeStart));
            return fadeIn * fadeOut;
        }

        /// <summary>true cuando el efecto terminó (la copia vuelve al pool).</summary>
        public static bool Finished(float elapsed, float materializeSeconds, float absorbSeconds)
        {
            return elapsed >= TotalSeconds(materializeSeconds, absorbSeconds);
        }

        /// <summary>Punto de la mano en el mundo: <paramref name="handOffset"/> en el espacio local de la cámara.</summary>
        public static Vector3 HandPoint(Vector3 cameraPosition, Quaternion cameraRotation, Vector3 handOffset)
        {
            return cameraPosition + cameraRotation * handOffset;
        }

        /// <summary>
        /// Radio de referencia del subgrafo: distancia del centro de la copia al destino más el tamaño de la copia, así la
        /// lejanía de los vértices queda repartida entre (d - e)/(d + e) y 1.
        /// </summary>
        public static float ReferenceRadius(float distanceToTarget, float meshExtent)
        {
            float r = Mathf.Abs(distanceToTarget) + Mathf.Abs(meshExtent);
            return r > 0.0001f ? r : 0.0001f;
        }

        /// <summary>
        /// Avance de un vértice (0..1), igual que <c>SGS_AbsorberHaciaPunto</c>: espera <c>Retraso x lejanía</c> y recorre
        /// su camino en el resto del tiempo, con Smoothstep.
        /// </summary>
        public static float VertexProgress01(float distanceToTarget, float absorption01, float delay, float referenceRadius)
        {
            float farness = Mathf.Clamp01(distanceToTarget / Mathf.Max(referenceRadius, 0.0001f));
            float d = Mathf.Clamp(delay, 0f, 0.9f);
            float wait = d * farness;
            float span = Mathf.Max(1f - d, 0.05f);
            float local = Mathf.Clamp01((Mathf.Clamp01(absorption01) - wait) / span);
            return local * local * (3f - 2f * local);
        }

        /// <summary>Posición absorbida de un vértice (mismo espacio que <paramref name="target"/>).</summary>
        public static Vector3 AbsorbVertex(Vector3 vertex, Vector3 target, float absorption01, float delay, float referenceRadius)
        {
            float progress = VertexProgress01(Vector3.Distance(vertex, target), absorption01, delay, referenceRadius);
            return Vector3.LerpUnclamped(vertex, target, progress);
        }

        /// <summary>Desplazamiento del temblor (metros, eje X del objeto): ruido por franja x seno, apagado al absorber.</summary>
        public static float Shake(float worldY, float time, float lineDensity, float amplitude, float absorption01)
        {
            float stripe = Mathf.Floor(worldY * Mathf.Max(0.5f, lineDensity));
            float hash = Fract(Mathf.Sin(stripe * 12.9898f) * 43758.547f);
            float wave = Mathf.Sin(time * 40f + hash * 6.2831853f);
            return (hash - 0.5f) * 2f * wave * amplitude * (1f - Mathf.Clamp01(absorption01));
        }

        /// <summary>Mayor distancia de un vértice absorbido al destino (en el espacio de los vértices).</summary>
        public static float MaxDistanceToTarget(IReadOnlyList<Vector3> vertices, Vector3 target, float absorption01, float delay, float referenceRadius)
        {
            float max = 0f;
            if (vertices == null)
            {
                return max;
            }

            for (int i = 0; i < vertices.Count; i++)
            {
                Vector3 p = AbsorbVertex(vertices[i], target, absorption01, delay, referenceRadius);
                float distance = Vector3.Distance(p, target);
                if (distance > max)
                {
                    max = distance;
                }
            }

            return max;
        }

        private static float Smooth01(float x)
        {
            float t = Mathf.Clamp01(x);
            return t * t * (3f - 2f * t);
        }

        private static float Fract(float x)
        {
            return x - Mathf.Floor(x);
        }
    }
}
