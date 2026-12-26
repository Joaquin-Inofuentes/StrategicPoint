// VFXFinal · WP-21 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>Cabeza de una estela de LG-05: dónde está, a qué velocidad va y si ya llegó.</summary>
    public struct Lg05TrailState
    {
        public Vector3 Position;
        public Vector3 Velocity;
        public float Age;
        public bool Arrived;
        public float ArrivedAge;
    }

    /// <summary>Parámetros del vuelo (copiados de la config de la vista).</summary>
    public struct Lg05TrailTuning
    {
        public float AttractionStart;
        public float AttractionEnd;
        public float Damping;
        public float MaxFlightSeconds;
        public float ArriveRadius;

        public static Lg05TrailTuning CreateDefault()
        {
            return new Lg05TrailTuning
            {
                AttractionStart = 30f,
                AttractionEnd = 220f,
                Damping = 2.5f,
                MaxFlightSeconds = 0.7f,
                ArriveRadius = 0.12f,
            };
        }
    }

    /// <summary>
    /// Cálculo puro de LG-05 (sin llamadas nativas: lo prueban los tests también fuera del Editor).
    /// <list type="bullet">
    /// <item><b>Atracción</b> (plan2 anexo D, LG-05): cada paso, aceleración = normalizar(destino - posición) x fuerza, con
    /// la fuerza creciendo con el cuadrado del tiempo de vuelo, más un freno. El destino se vuelve a leer en cada paso (el
    /// contador sigue a la cámara aunque gire).</item>
    /// <item><b>Llegada garantizada</b>: en el último 30 % del tope de vuelo la cabeza se mezcla con el destino y, al
    /// cumplirse el tope, queda en el destino. Así toda estela llega antes de <c>MaxFlightSeconds</c> (≤ 0,8 s).</item>
    /// <item>Pasos internos de 1/120 s: el resultado casi no depende de los cuadros por segundo.</item>
    /// </list>
    /// </summary>
    public static class Lg05MultibajaPlan
    {
        /// <summary>Paso interno máximo de la integración (s).</summary>
        public const float MaxSubStep = 1f / 120f;

        /// <summary>Desde qué fracción del tope de vuelo empieza la mezcla con el destino.</summary>
        public const float HomingStart = 0.7f;

        /// <summary>Velocidad máxima de la cabeza (m/s).</summary>
        public const float MaxSpeed = 60f;

        /// <summary>Arranca una estela en <paramref name="from"/> con la velocidad inicial dada.</summary>
        public static Lg05TrailState Begin(Vector3 from, Vector3 launchVelocity)
        {
            return new Lg05TrailState { Position = from, Velocity = launchVelocity, Age = 0f, Arrived = false, ArrivedAge = 0f };
        }

        /// <summary>Velocidad de salida: hacia arriba con un poco de costado (<paramref name="side01"/> en -1..1).</summary>
        public static Vector3 LaunchVelocity(float speed, float up01, Vector3 side, float side01)
        {
            float up = up01 < 0f ? 0f : (up01 > 1f ? 1f : up01);
            float lateral = 1f - up;
            Vector3 dir = new Vector3(side.x * lateral * side01, up + side.y * lateral * side01, side.z * lateral * side01);
            float len = Mathf.Sqrt(dir.x * dir.x + dir.y * dir.y + dir.z * dir.z);
            if (len < 1e-6f)
            {
                dir = new Vector3(0f, 1f, 0f);
                len = 1f;
            }

            float s = speed > 0f ? speed : 0f;
            return new Vector3(dir.x / len * s, dir.y / len * s, dir.z / len * s);
        }

        /// <summary>
        /// Avanza <paramref name="deltaTime"/> segundos hacia <paramref name="target"/>. Devuelve true en el paso en que
        /// llega (una sola vez).
        /// </summary>
        public static bool Step(ref Lg05TrailState state, Vector3 target, float deltaTime, in Lg05TrailTuning tuning)
        {
            if (state.Arrived)
            {
                state.Position = target;
                state.Age += deltaTime > 0f ? deltaTime : 0f;
                return false;
            }

            float remaining = deltaTime > 0f && !float.IsInfinity(deltaTime) ? deltaTime : 0f;
            float maxFlight = tuning.MaxFlightSeconds > 0.05f ? tuning.MaxFlightSeconds : 0.05f;
            float arrive = tuning.ArriveRadius > 0f ? tuning.ArriveRadius : 0f;
            while (remaining > 0f)
            {
                float dt = remaining < MaxSubStep ? remaining : MaxSubStep;
                float left = maxFlight - state.Age;
                if (dt >= left)
                {
                    // El tope de vuelo cae dentro de este paso: llega justo en el tope, ni un paso después.
                    state.Age = maxFlight;
                    return ArriveNow(ref state, target);
                }

                remaining -= dt;
                state.Age += dt;
                float s = state.Age / maxFlight;

                Vector3 to = target - state.Position;
                float distance = Mathf.Sqrt(to.x * to.x + to.y * to.y + to.z * to.z);
                if (distance <= arrive)
                {
                    return ArriveNow(ref state, target);
                }

                float force = tuning.AttractionStart + (tuning.AttractionEnd - tuning.AttractionStart) * (s * s);
                float inv = 1f / distance;
                state.Velocity += new Vector3(to.x * inv, to.y * inv, to.z * inv) * (force * dt);
                state.Velocity *= 1f / (1f + (tuning.Damping > 0f ? tuning.Damping : 0f) * dt);
                float speed = state.Velocity.magnitude;
                if (speed > MaxSpeed)
                {
                    state.Velocity *= MaxSpeed / speed;
                }

                state.Position += state.Velocity * dt;

                if (s > HomingStart)
                {
                    float h = (s - HomingStart) / (1f - HomingStart);
                    float pull = h * h * dt / (maxFlight * (1f - HomingStart)) * 4f;
                    pull = pull > 1f ? 1f : pull;
                    state.Position = Vector3.LerpUnclamped(state.Position, target, pull);
                }
            }

            return false;
        }

        /// <summary>
        /// Punto del contador en el mundo: el de la pantalla <paramref name="viewport"/> (0..1) a
        /// <paramref name="depth"/> metros delante de una cámara en perspectiva (lo mismo que
        /// <c>Camera.ViewportToWorldPoint</c>, sin llamadas nativas).
        /// </summary>
        public static Vector3 CounterPoint(Vector3 cameraPosition, Vector3 forward, Vector3 right, Vector3 up,
            float verticalFovDegrees, float aspect, Vector2 viewport, float depth)
        {
            float halfHeight = depth * (float)System.Math.Tan(verticalFovDegrees * 0.5 * System.Math.PI / 180.0);
            float halfWidth = halfHeight * (aspect > 0f ? aspect : 1f);
            float x = (viewport.x - 0.5f) * 2f * halfWidth;
            float y = (viewport.y - 0.5f) * 2f * halfHeight;
            return cameraPosition + forward * depth + right * x + up * y;
        }

        /// <summary>Texto del cartel para una multibaja de <paramref name="count"/>.</summary>
        public static string BannerText(int count, string doubleText, string tripleText, string manyText)
        {
            if (count <= 2)
            {
                return doubleText ?? string.Empty;
            }

            if (count == 3)
            {
                return tripleText ?? string.Empty;
            }

            string format = string.IsNullOrEmpty(manyText) ? "x{0}" : manyText;
            return format.IndexOf("{0}", System.StringComparison.Ordinal) >= 0 ? format.Replace("{0}", count.ToString()) : format;
        }

        /// <summary>Escala del contador: 1 + pulso que cae con el tiempo desde la última llegada.</summary>
        public static float PulseScale(float secondsSinceArrival, float pulse)
        {
            if (!(secondsSinceArrival >= 0f) || pulse <= 0f)
            {
                return 1f;
            }

            return 1f + pulse * (float)System.Math.Exp(-secondsSinceArrival * 9.0);
        }

        private static bool ArriveNow(ref Lg05TrailState state, Vector3 target)
        {
            state.Position = target;
            state.Velocity = Vector3.zero;
            state.Arrived = true;
            state.ArrivedAge = state.Age;
            return true;
        }
    }
}
