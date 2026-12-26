// VFXFinal · A4 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>Ajustes de la cinemática de una pieza (los arma la vista desde su config).</summary>
    public struct FallingPieceSettings
    {
        public float Gravity;
        public float Bounce;
        public float Friction;
        public float SettleSpeed;
        public float SettleSeconds;
        public float MaxSeconds;
        public float FloorHeight;

        public static FallingPieceSettings CreateDefault(float floorHeight)
        {
            return new FallingPieceSettings
            {
                Gravity = 9.81f,
                Bounce = 0.25f,
                Friction = 0.55f,
                SettleSpeed = 0.7f,
                SettleSeconds = 0.3f,
                MaxSeconds = 2.5f,
                FloorHeight = floorHeight,
            };
        }
    }

    /// <summary>
    /// Cinemática propia de una pieza del muro prefracturado (EC-03), sin <c>Rigidbody</c>: balística + giro + rebote en el
    /// plano del piso y, al frenar, se acuesta sobre una cara y queda quieta. Avanza en pasos fijos de
    /// <see cref="StepSeconds"/> hasta el tiempo pedido: el resultado sólo depende del tiempo transcurrido (determinista,
    /// no del ritmo de cuadros). C# puro (sin llamadas nativas de Unity): se prueba en EditMode sin Unity.
    /// La pieza se modela como una caja orientada (centro y semiejes de los bounds locales de su malla).
    /// </summary>
    public sealed class FallingPiece
    {
        /// <summary>Paso fijo de la simulación (s).</summary>
        public const float StepSeconds = 1f / 120f;

        private const int MaxStepsPerAdvance = 1200;

        public FallingPiece(int index, int stage, Vector3 startPosition, Quaternion startRotation, Vector3 boundsCenter, Vector3 boundsExtents)
        {
            Index = index;
            Stage = stage;
            StartPosition = startPosition;
            StartRotation = startRotation;
            BoundsCenter = boundsCenter;
            BoundsExtents = new Vector3(Mathf.Abs(boundsExtents.x), Mathf.Abs(boundsExtents.y), Mathf.Abs(boundsExtents.z));
            Reset();
        }

        public int Index { get; }

        /// <summary>Etapa en que se suelta (1..3 en el muro de la forja).</summary>
        public int Stage { get; }

        public Vector3 StartPosition { get; }

        public Quaternion StartRotation { get; }

        /// <summary>Centro de los bounds en el espacio local de la pieza (ya escalado).</summary>
        public Vector3 BoundsCenter { get; }

        /// <summary>Semiejes de los bounds en el espacio local de la pieza (ya escalados).</summary>
        public Vector3 BoundsExtents { get; }

        public Vector3 Position { get; private set; }

        public Quaternion Rotation { get; private set; }

        public Vector3 Velocity { get; private set; }

        public bool Released { get; private set; }

        public bool Resting { get; private set; }

        public float Delay { get; private set; }

        /// <summary>Segundos simulados desde que empezó a caer (sin la demora).</summary>
        public float SimulatedSeconds { get; private set; }

        public int Bounces { get; private set; }

        private Vector3 _spinAxis = Vector3.right;
        private float _spinDegrees;
        private bool _settling;
        private float _settleTime;
        private Quaternion _settleFrom = Quaternion.identity;
        private Quaternion _settleTo = Quaternion.identity;

        /// <summary>Vuelve a la pose inicial, sin soltar.</summary>
        public void Reset()
        {
            Position = StartPosition;
            Rotation = StartRotation;
            Velocity = Vector3.zero;
            Released = false;
            Resting = false;
            Delay = 0f;
            SimulatedSeconds = 0f;
            Bounces = 0;
            _spinDegrees = 0f;
            _settling = false;
            _settleTime = 0f;
        }

        /// <summary>Suelta la pieza: empieza a caer <paramref name="delay"/> segundos después.</summary>
        public void Release(Vector3 velocity, Vector3 spinAxis, float spinDegreesPerSecond, float delay)
        {
            if (Released)
            {
                return;
            }

            Released = true;
            Velocity = velocity;
            _spinAxis = spinAxis.sqrMagnitude > 1e-8f ? spinAxis.normalized : Vector3.right;
            _spinDegrees = spinDegreesPerSecond;
            Delay = Mathf.Max(0f, delay);
        }

        /// <summary>Avanza hasta <paramref name="elapsedSinceRelease"/> segundos desde que se soltó (incluye la demora).</summary>
        public void AdvanceTo(float elapsedSinceRelease, in FallingPieceSettings settings)
        {
            if (!Released || Resting)
            {
                return;
            }

            float target = elapsedSinceRelease - Delay;
            int steps = 0;
            while (SimulatedSeconds + StepSeconds <= target + 1e-6f && steps < MaxStepsPerAdvance && !Resting)
            {
                Step(StepSeconds, settings);
                SimulatedSeconds += StepSeconds;
                steps++;
            }

            if (!Resting && SimulatedSeconds >= settings.MaxSeconds)
            {
                ForceRest(settings);
            }
        }

        /// <summary>Altura (mundo) del punto más bajo de la caja orientada.</summary>
        public float BottomHeight()
        {
            return BottomHeight(Position, Rotation);
        }

        /// <summary>Centro (mundo) de los bounds.</summary>
        public Vector3 WorldCenter()
        {
            return Position + Rotation * BoundsCenter;
        }

        private float BottomHeight(Vector3 position, Quaternion rotation)
        {
            return position.y + (rotation * BoundsCenter).y - Support(rotation);
        }

        /// <summary>Media altura de la caja orientada sobre el eje vertical.</summary>
        private float Support(Quaternion rotation)
        {
            Vector3 ex = rotation * Vector3.right;
            Vector3 ey = rotation * Vector3.up;
            Vector3 ez = rotation * Vector3.forward;
            return Mathf.Abs(ex.y) * BoundsExtents.x + Mathf.Abs(ey.y) * BoundsExtents.y + Mathf.Abs(ez.y) * BoundsExtents.z;
        }

        private void Step(float dt, in FallingPieceSettings s)
        {
            if (_settling)
            {
                _settleTime += dt;
                float t = Mathf.Clamp01(_settleTime / Mathf.Max(0.01f, s.SettleSeconds));
                float smooth = t * t * (3f - 2f * t);
                Rotation = FallingPieceMath.NLerp(_settleFrom, _settleTo, smooth);
                Position = OnFloor(Position, Rotation, s.FloorHeight);
                if (t >= 1f)
                {
                    Rotation = _settleTo;
                    Position = OnFloor(Position, Rotation, s.FloorHeight);
                    Resting = true;
                }

                return;
            }

            Vector3 v = Velocity;
            v.y -= s.Gravity * dt;
            Position += v * dt;
            if (_spinDegrees != 0f)
            {
                Rotation = FallingPieceMath.Normalize(FallingPieceMath.AngleAxis(_spinDegrees * dt, _spinAxis) * Rotation);
            }

            float bottom = BottomHeight(Position, Rotation);
            if (bottom < s.FloorHeight)
            {
                Position += new Vector3(0f, s.FloorHeight - bottom, 0f);
                if (v.y < 0f)
                {
                    v.y = -v.y * s.Bounce;
                    v.x *= s.Friction;
                    v.z *= s.Friction;
                    _spinDegrees *= s.Friction;
                    Bounces++;
                    if (v.magnitude < s.SettleSpeed)
                    {
                        Velocity = Vector3.zero;
                        BeginSettle();
                        return;
                    }
                }
            }

            Velocity = v;
            if (SimulatedSeconds + dt >= s.MaxSeconds - s.SettleSeconds && !_settling)
            {
                Velocity = Vector3.zero;
                BeginSettle();
            }
        }

        private void BeginSettle()
        {
            _settling = true;
            _settleTime = 0f;
            _settleFrom = Rotation;
            _settleTo = FallingPieceMath.LayFlat(Rotation);
        }

        private void ForceRest(in FallingPieceSettings s)
        {
            if (!_settling)
            {
                BeginSettle();
            }

            Rotation = _settleTo;
            Position = OnFloor(Position, Rotation, s.FloorHeight);
            Velocity = Vector3.zero;
            Resting = true;
        }

        private Vector3 OnFloor(Vector3 position, Quaternion rotation, float floor)
        {
            float bottom = BottomHeight(position, rotation);
            return new Vector3(position.x, position.y + (floor - bottom), position.z);
        }
    }

    /// <summary>Cuentas de rotación en C# puro (sin las llamadas nativas de <c>Quaternion</c>) y azar por pieza.</summary>
    public static class FallingPieceMath
    {
        /// <summary>Rotación de <paramref name="degrees"/> grados alrededor de <paramref name="axis"/>.</summary>
        public static Quaternion AngleAxis(float degrees, Vector3 axis)
        {
            Vector3 n = axis.sqrMagnitude > 1e-12f ? axis.normalized : Vector3.right;
            float half = degrees * Mathf.Deg2Rad * 0.5f;
            float s = Mathf.Sin(half);
            return new Quaternion(n.x * s, n.y * s, n.z * s, Mathf.Cos(half));
        }

        public static Quaternion Normalize(Quaternion q)
        {
            float m = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w);
            return m > 1e-8f ? new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m) : Quaternion.identity;
        }

        /// <summary>Interpolación normalizada por el camino corto.</summary>
        public static Quaternion NLerp(Quaternion a, Quaternion b, float t)
        {
            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
            float sign = dot < 0f ? -1f : 1f;
            float u = 1f - t;
            return Normalize(new Quaternion(
                u * a.x + t * sign * b.x,
                u * a.y + t * sign * b.y,
                u * a.z + t * sign * b.z,
                u * a.w + t * sign * b.w));
        }

        /// <summary>Rotación mínima que lleva la dirección <paramref name="from"/> a <paramref name="to"/>.</summary>
        public static Quaternion FromTo(Vector3 from, Vector3 to)
        {
            Vector3 a = from.normalized;
            Vector3 b = to.normalized;
            float dot = Mathf.Clamp(Vector3.Dot(a, b), -1f, 1f);
            if (dot > 0.99999f)
            {
                return Quaternion.identity;
            }

            if (dot < -0.99999f)
            {
                Vector3 axis = Vector3.Cross(a, Vector3.right);
                if (axis.sqrMagnitude < 1e-6f)
                {
                    axis = Vector3.Cross(a, Vector3.forward);
                }

                return AngleAxis(180f, axis);
            }

            return AngleAxis(Mathf.Acos(dot) * Mathf.Rad2Deg, Vector3.Cross(a, b));
        }

        /// <summary>La rotación más cercana con la cara grande de la pieza (eje Z local, el espesor) hacia arriba o abajo.</summary>
        public static Quaternion LayFlat(Quaternion rotation)
        {
            Vector3 z = rotation * Vector3.forward;
            Vector3 target = z.y >= 0f ? Vector3.up : Vector3.down;
            return Normalize(FromTo(z, target) * rotation);
        }

        /// <summary>Número en [0, 1) fijo para (semilla, pieza, canal): mismo dato, mismo número en cualquier máquina.</summary>
        public static float Hash01(int seed, int index, int channel)
        {
            unchecked
            {
                uint h = (uint)seed * 0x9E3779B1u ^ (uint)(index + 1) * 0x85EBCA77u ^ (uint)(channel + 7) * 0xC2B2AE3Du;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h & 0x00FFFFFFu) / 16777216f;
            }
        }
    }
}
