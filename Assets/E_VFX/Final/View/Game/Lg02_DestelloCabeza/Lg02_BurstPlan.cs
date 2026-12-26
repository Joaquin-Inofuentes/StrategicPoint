// VFXFinal · WP-20 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>Lo que el director le pasa a un emisor de LG-02 (todo en el espacio del emisor, que no rota).</summary>
    public readonly struct Lg02_BurstPlan
    {
        /// <summary>Dónde se alquila el emisor (mundo): el punto del impacto.</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección de salida de las chispas, normalizada (reflejo del disparo inclinado hacia arriba).</summary>
        public readonly Vector3 Direction;

        /// <summary>Enfoque del cono para el bloque Velocity from Direction del VFX (1 = todas en la dirección, 0 = esfera).</summary>
        public readonly float Focus;

        public readonly int SparkCount;
        public readonly float SpeedMin;
        public readonly float SpeedMax;
        public readonly Vector3 Gravity;
        public readonly float StarSeconds;
        public readonly float RingSeconds;
        public readonly float StarSize;
        public readonly float RingSize;
        public readonly float Scale;

        /// <summary>Cuándo terminó todo y el emisor puede volver al pool (s desde el disparo).</summary>
        public readonly float FinishSeconds;

        public Lg02_BurstPlan(Vector3 position, Vector3 direction, float focus, int sparkCount, float speedMin, float speedMax,
            Vector3 gravity, float starSeconds, float ringSeconds, float starSize, float ringSize, float scale, float finishSeconds)
        {
            Position = position;
            Direction = direction;
            Focus = focus;
            SparkCount = sparkCount;
            SpeedMin = speedMin;
            SpeedMax = speedMax;
            Gravity = gravity;
            StarSeconds = starSeconds;
            RingSeconds = ringSeconds;
            StarSize = starSize;
            RingSize = ringSize;
            Scale = scale;
            FinishSeconds = finishSeconds;
        }
    }

    /// <summary>Los números de la vista de LG-02 sin el ScriptableObject (los arman los tests sin Unity).</summary>
    public struct Lg02_BurstTuning
    {
        public int SparkCount;
        public float SpeedMin;
        public float SpeedMax;
        public float ConeDegrees;
        public float UpBias;
        public float SparkLifetimeMax;
        public float Gravity;
        public float StarSeconds;
        public float RingSeconds;
        public float StarSize;
        public float RingSize;
        public float Scale;

        /// <summary>Los mismos valores que la config por defecto.</summary>
        public static Lg02_BurstTuning CreateDefault()
        {
            return new Lg02_BurstTuning
            {
                SparkCount = 30,
                SpeedMin = 2.2f,
                SpeedMax = 5.5f,
                ConeDegrees = 70f,
                UpBias = 0.35f,
                SparkLifetimeMax = 0.6f,
                Gravity = 9.81f,
                StarSeconds = 0.12f,
                RingSeconds = 0.3f,
                StarSize = 0.45f,
                RingSize = 0.7f,
                Scale = 1f,
            };
        }
    }

    /// <summary>
    /// Cálculo puro de un destello (sin llamadas nativas de Unity: lo prueban los tests de EditMode fuera del Editor).
    /// <list type="bullet">
    /// <item>Normal del "golpe": la contraria al disparo, inclinada hacia arriba (<c>UpBias</c>).</item>
    /// <item>Dirección de salida: el disparo reflejado sobre esa normal (<c>d - 2 (d·n) n</c>): con UpBias 0 las chispas
    /// vuelven hacia el tirador; al subirlo, saltan hacia arriba y hacia atrás de la cabeza.</item>
    /// <item>El VFX mezcla esa dirección con una al azar según el enfoque: <c>1 - cono / 180</c>.</item>
    /// </list>
    /// </summary>
    public static class Lg02_BurstMath
    {
        /// <summary>Capacidad de chispas del grafo: la cantidad nunca pasa de acá.</summary>
        public const int SparkCapacity = 48;

        /// <summary>Margen después de la última partícula antes de devolver el emisor (s).</summary>
        public const float FinishMargin = 0.15f;

        public static Lg02_BurstPlan Compute(Vector3 point, Vector3 shotDirection, in Lg02_BurstTuning tuning)
        {
            Vector3 d = SafeNormalize(shotDirection, new Vector3(0f, 0f, 1f));
            Vector3 up = new Vector3(0f, 1f, 0f);
            float bias = Saturate(tuning.UpBias);
            Vector3 back = new Vector3(-d.x, -d.y, -d.z);
            Vector3 normal = SafeNormalize(Lerp(back, up, bias), up);
            Vector3 reflected = Reflect(d, normal);
            Vector3 direction = SafeNormalize(reflected, normal);

            float cone = Mathf.Clamp(tuning.ConeDegrees, 0f, 180f);
            float focus = 1f - cone / 180f;
            int count = Mathf.Clamp(tuning.SparkCount, 0, SparkCapacity);
            float speedMin = Mathf.Max(0f, Mathf.Min(tuning.SpeedMin, tuning.SpeedMax));
            float speedMax = Mathf.Max(speedMin, Mathf.Max(tuning.SpeedMin, tuning.SpeedMax));
            float gravity = tuning.Gravity > 0f ? tuning.Gravity : 0f;
            float star = Mathf.Max(0.02f, tuning.StarSeconds);
            float ring = Mathf.Max(0.02f, tuning.RingSeconds);
            float life = tuning.SparkLifetimeMax > 0f ? tuning.SparkLifetimeMax : 0.6f;
            float scale = tuning.Scale > 0f ? tuning.Scale : 1f;
            float finish = Mathf.Max(Mathf.Max(star, ring), count > 0 ? life : 0f) + FinishMargin;

            return new Lg02_BurstPlan(point, direction, focus, count, speedMin, speedMax, new Vector3(0f, -gravity, 0f),
                star, ring, Mathf.Max(0.01f, tuning.StarSize), Mathf.Max(0.01f, tuning.RingSize), scale, finish);
        }

        /// <summary>Reflejo de <paramref name="v"/> sobre la normal unitaria <paramref name="n"/>.</summary>
        public static Vector3 Reflect(Vector3 v, Vector3 n)
        {
            float dot2 = 2f * (v.x * n.x + v.y * n.y + v.z * n.z);
            return new Vector3(v.x - dot2 * n.x, v.y - dot2 * n.y, v.z - dot2 * n.z);
        }

        /// <summary>Vector normalizado; si es nulo o inválido, <paramref name="fallback"/>.</summary>
        public static Vector3 SafeNormalize(Vector3 v, Vector3 fallback)
        {
            float sq = v.x * v.x + v.y * v.y + v.z * v.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                return fallback;
            }

            float inv = 1f / Mathf.Sqrt(sq);
            return new Vector3(v.x * inv, v.y * inv, v.z * inv);
        }

        private static Vector3 Lerp(Vector3 a, Vector3 b, float t)
        {
            return new Vector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        private static float Saturate(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
