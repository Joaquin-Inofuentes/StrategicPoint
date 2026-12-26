// VFXFinal · WP-24 · contrato v2-SP
using System.Globalization;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Cuentas puras de LG-10: el plan de las bengalas (dónde salen, hasta dónde suben, cuándo estallan), la orientación
    /// del monumento hacia la cámara, los textos y el tamaño del cuadro de pantalla. Las posiciones salen de una tabla
    /// determinista por índice y una semilla; los TIEMPOS no dependen de la semilla (los repite el controller para los
    /// sonidos: salida i = primera + i x intervalo; estallido = salida + vuelo).
    /// </summary>
    public static class Lg10_VictoriaMath
    {
        /// <summary>Tope de bengalas (instancias de VFX en el prefab).</summary>
        public const int MaxFlares = 8;

        /// <summary>Altura total de la malla M_Mastil de WP-17 (base, caño y esfera).</summary>
        public const float MastHeight = 7.18f;

        /// <summary>Alto de la malla M_Estandarte de WP-17 (1,5 x 1 m, pivote abajo a la izquierda).</summary>
        public const float StandardHeight = 1f;

        /// <summary>Ancho de la malla M_Estandarte.</summary>
        public const float StandardWidth = 1.5f;

        /// <summary>Segundos del cue en que sale la bengala <paramref name="index"/>.</summary>
        public static float LaunchTime(int index, float firstLaunchSeconds, float launchIntervalSeconds)
        {
            return Mathf.Max(0f, firstLaunchSeconds) + Mathf.Max(0, index) * Mathf.Max(0f, launchIntervalSeconds);
        }

        /// <summary>
        /// Plan de <paramref name="count"/> bengalas (1..<see cref="MaxFlares"/>): salen de un anillo de radio
        /// <paramref name="ringRadius"/> alrededor del mástil, repartidas en ángulo, suben entre <paramref name="apexMin"/> y
        /// <paramref name="apexMax"/> y derivan hacia afuera entre <paramref name="driftMin"/> y <paramref name="driftMax"/>.
        /// </summary>
        public static Lg10_FlarePlan[] BuildPlans(int count, float firstLaunchSeconds, float launchIntervalSeconds, float flightSeconds,
            float ringRadius, float apexMin, float apexMax, float driftMin, float driftMax, int seed)
        {
            int n = Mathf.Clamp(count, 1, MaxFlares);
            var plans = new Lg10_FlarePlan[n];
            float lowApex = Mathf.Min(apexMin, apexMax);
            float highApex = Mathf.Max(apexMin, apexMax);
            for (int i = 0; i < n; i++)
            {
                // Orden de salida alternado (no en ronda): 0, 2, 4, ... y después 1, 3, ... para que no "giren".
                float slot = (i * 2 + (i * 2 >= n ? 1 - (n % 2) : 0)) % n;
                float angle = (slot + 0.5f + (Hash(i, seed, 1) - 0.5f) * 0.5f) / n * Mathf.PI * 2f;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 launch = direction * Mathf.Max(0f, ringRadius) + new Vector3(0f, 0.1f, 0f);
                float apex = Mathf.Lerp(lowApex, highApex, Hash(i, seed, 2));
                float drift = Mathf.Lerp(Mathf.Min(driftMin, driftMax), Mathf.Max(driftMin, driftMax), Hash(i, seed, 3));
                Vector3 top = launch + direction * drift + new Vector3(0f, apex, 0f);
                plans[i] = new Lg10_FlarePlan(i, LaunchTime(i, firstLaunchSeconds, launchIntervalSeconds), flightSeconds, launch, top);
            }

            return plans;
        }

        /// <summary>Último estallido del plan (segundos del cue).</summary>
        public static float LastBurst(Lg10_FlarePlan[] plans)
        {
            float last = 0f;
            if (plans == null)
            {
                return last;
            }

            for (int i = 0; i < plans.Length; i++)
            {
                last = Mathf.Max(last, plans[i].BurstTime);
            }

            return last;
        }

        /// <summary>
        /// Giro del monumento para que el frente del estandarte (-Z de la malla) mire a la cámara: el +Z local apunta lejos
        /// de la cámara, sólo en el plano (giro alrededor de Y; lo mismo que <c>Quaternion.LookRotation</c> con un vector
        /// horizontal, pero sin código nativo). Sin dirección útil, la identidad.
        /// </summary>
        public static Quaternion FacingCamera(Vector3 monumentPosition, Vector3 cameraPosition)
        {
            float x = monumentPosition.x - cameraPosition.x;
            float z = monumentPosition.z - cameraPosition.z;
            if (x * x + z * z <= 0.0001f)
            {
                return Quaternion.identity;
            }

            float half = Mathf.Atan2(x, z) * 0.5f;
            return new Quaternion(0f, Mathf.Sin(half), 0f, Mathf.Cos(half));
        }

        /// <summary>Altura del estandarte (borde de abajo) sobre el piso para un izado 0..1.</summary>
        public static float StandardHeightAt(float hoist01, float bottom, float top)
        {
            return Mathf.Lerp(bottom, top, Mathf.Clamp01(hoist01));
        }

        /// <summary>Partículas de un estallido con la intensidad del efecto (0..1,5), al menos 1.</summary>
        public static float ScaledCount(float count, float intensity)
        {
            float k = float.IsNaN(intensity) ? 1f : Mathf.Clamp(intensity, 0f, 1.5f);
            return Mathf.Max(1f, Mathf.Round(Mathf.Max(0f, count) * k));
        }

        /// <summary>Texto del puntaje ("PUNTAJE 5000"); vacío con puntaje 0 (sin puntaje instalado).</summary>
        public static string ScoreText(int score, string format)
        {
            if (score <= 0)
            {
                return string.Empty;
            }

            string f = string.IsNullOrEmpty(format) ? "PUNTAJE {0}" : format;
            try
            {
                return string.Format(CultureInfo.InvariantCulture, f, score);
            }
            catch (System.FormatException)
            {
                return "PUNTAJE " + score.ToString(CultureInfo.InvariantCulture);
            }
        }

        /// <summary>Distancia de la superposición: la pedida, pero al menos 1,5 x el plano cercano y dentro del lejano.</summary>
        public static float SafeDistance(float wanted, float nearClip, float farClip)
        {
            float near = Mathf.Max(0.0001f, nearClip);
            float far = Mathf.Max(near * 2f, farClip);
            return Mathf.Clamp(Mathf.Max(wanted, near * 1.5f), near * 1.5f, far * 0.9f);
        }

        /// <summary>Alto del cuadro visible a <paramref name="distance"/> metros de la cámara.</summary>
        public static float FrustumHeight(float distance, float verticalFovDegrees, bool orthographic, float orthographicSize)
        {
            if (orthographic)
            {
                return Mathf.Max(0.0001f, 2f * orthographicSize);
            }

            float fov = Mathf.Clamp(verticalFovDegrees, 1f, 179f);
            return Mathf.Max(0.0001f, 2f * Mathf.Max(distance, 0f) * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
        }

        /// <summary>Número pseudoaleatorio 0..1 determinista por bengala, semilla y canal.</summary>
        public static float Hash(int index, int seed, int channel)
        {
            float x = Mathf.Sin(index * 12.9898f + seed * 78.233f + channel * 37.719f) * 43758.5453f;
            return x - Mathf.Floor(x);
        }
    }
}
