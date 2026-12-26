// VFXFinal · WP-14 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Va EN la cámara. Acumula las sacudidas que le piden (<see cref="AddShake"/>) y, en <c>LateUpdate</c>, suma a la
    /// pose local un desplazamiento y una rotación que decaen con el tiempo, con ruido suave propio y determinista
    /// (misma semilla, misma sacudida).
    /// <list type="bullet">
    /// <item>Cada cuadro primero deshace el desplazamiento del cuadro anterior (sólo si nadie pisó la pose desde
    /// entonces) y después aplica el nuevo, así que no pelea con quien mueva la cámara en <c>Update</c> (director,
    /// rig): la pose base es siempre la que dejó el otro.</item>
    /// <item>Al terminar la sacudida, al <see cref="ClearShakes"/> o al desactivarse, la cámara vuelve exactamente a su
    /// pose base.</item>
    /// <item>Es infraestructura (no vista de efecto): usa <c>Time.deltaTime</c>. Para tests, <see cref="Step"/>
    /// avanza a mano.</item>
    /// </list>
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CameraShakeReceiver : MonoBehaviour
    {
        private const int MaxShakes = 8;

        [Tooltip("Desplazamiento máximo (m) con fuerza 1.")]
        [Min(0f)]
        [SerializeField]
        private float maxOffsetMeters = 0.12f;

        [Tooltip("Rotación máxima (grados) con fuerza 1.")]
        [Min(0f)]
        [SerializeField]
        private float maxRotationDegrees = 2.5f;

        [Tooltip("Frecuencia del ruido (Hz).")]
        [Min(0.1f)]
        [SerializeField]
        private float frequency = 16f;

        [Tooltip("Exponente del decaimiento de cada sacudida (1 = lineal, 2 = cuadrático).")]
        [Min(0.1f)]
        [SerializeField]
        private float decayExponent = 2f;

        [Tooltip("Semilla del ruido.")]
        [SerializeField]
        private int seed = 7;

        private readonly Shake[] _shakes = new Shake[MaxShakes];
        private int _count;
        private float _time;
        private Vector3 _appliedOffset;
        private Quaternion _appliedRotation = Quaternion.identity;
        private Vector3 _writtenPosition;
        private Quaternion _writtenRotation = Quaternion.identity;
        private bool _hasApplied;

        /// <summary>Sacudidas en curso.</summary>
        public int ActiveShakeCount => _count;

        /// <summary>true mientras haya alguna sacudida en curso.</summary>
        public bool IsShaking => _count > 0;

        /// <summary>Amplitud total del último cuadro (0..1).</summary>
        public float CurrentAmplitude01 { get; private set; }

        /// <summary>Desplazamiento local aplicado ahora (cero si no hay sacudida).</summary>
        public Vector3 AppliedOffset => _appliedOffset;

        /// <summary>
        /// Pide una sacudida. <paramref name="strength01"/> se recorta a 0..1; fuerza o duración &lt;= 0 no hacen nada.
        /// Con 8 en curso, reemplaza a la de menor fuerza restante si la nueva es mayor.
        /// </summary>
        public void AddShake(float strength01, float durationSeconds)
        {
            if (!(strength01 > 0f) || !(durationSeconds > 0f) || float.IsInfinity(durationSeconds))
            {
                return;
            }

            var shake = new Shake(strength01 < 1f ? strength01 : 1f, durationSeconds);
            if (_count < MaxShakes)
            {
                _shakes[_count++] = shake;
                return;
            }

            int weakest = 0;
            for (int i = 1; i < _count; i++)
            {
                if (_shakes[i].Remaining01(decayExponent) < _shakes[weakest].Remaining01(decayExponent))
                {
                    weakest = i;
                }
            }

            if (_shakes[weakest].Remaining01(decayExponent) < shake.Strength01)
            {
                _shakes[weakest] = shake;
            }
        }

        /// <summary>Corta todas las sacudidas y devuelve la cámara a su pose base.</summary>
        public void ClearShakes()
        {
            _count = 0;
            CurrentAmplitude01 = 0f;
            Restore();
        }

        /// <summary>Avanza <paramref name="deltaTime"/> segundos y aplica la sacudida (lo llama LateUpdate).</summary>
        public void Step(float deltaTime)
        {
            Restore();
            if (_count == 0)
            {
                CurrentAmplitude01 = 0f;
                return;
            }

            float dt = deltaTime > 0f && !float.IsInfinity(deltaTime) ? deltaTime : 0f;
            _time += dt;

            float amplitude = 0f;
            int write = 0;
            for (int read = 0; read < _count; read++)
            {
                Shake shake = _shakes[read];
                shake.Elapsed += dt;
                if (shake.Elapsed >= shake.Duration)
                {
                    continue;
                }

                amplitude += shake.Remaining01(decayExponent);
                _shakes[write++] = shake;
            }

            _count = write;
            amplitude = amplitude < 1f ? amplitude : 1f;
            CurrentAmplitude01 = amplitude;
            if (_count == 0 || amplitude <= 0f)
            {
                return;
            }

            float t = _time * frequency;
            var offset = new Vector3(Noise(t, 0), Noise(t, 1), Noise(t, 2) * 0.5f) * (maxOffsetMeters * amplitude);
            Quaternion rotation = Quaternion.Euler(
                Noise(t, 3) * maxRotationDegrees * amplitude,
                Noise(t, 4) * maxRotationDegrees * amplitude,
                Noise(t, 5) * maxRotationDegrees * amplitude * 0.5f);

            Transform target = transform;
            target.localPosition += offset;
            target.localRotation *= rotation;
            _writtenPosition = target.localPosition;
            _writtenRotation = target.localRotation;
            _appliedOffset = offset;
            _appliedRotation = rotation;
            _hasApplied = true;
        }

        private void LateUpdate()
        {
            if (_count == 0 && !_hasApplied)
            {
                return;
            }

            Step(Time.deltaTime);
        }

        private void OnDisable()
        {
            _count = 0;
            CurrentAmplitude01 = 0f;
            Restore();
        }

        private void Restore()
        {
            if (!_hasApplied)
            {
                return;
            }

            // Si alguien escribió la pose después de nosotros, esa es la nueva base: no hay nada que deshacer.
            Transform target = transform;
            if (target.localRotation == _writtenRotation)
            {
                target.localRotation *= Quaternion.Inverse(_appliedRotation);
            }

            if (target.localPosition == _writtenPosition)
            {
                target.localPosition -= _appliedOffset;
            }

            _appliedOffset = Vector3.zero;
            _appliedRotation = Quaternion.identity;
            _hasApplied = false;
        }

        /// <summary>Ruido de valor suave en -1..1 (interpolación cúbica entre enteros con hash), un canal por eje.</summary>
        private float Noise(float t, int channel)
        {
            int i0 = Mathf.FloorToInt(t);
            float f = t - i0;
            float a = Hash01(i0, channel);
            float b = Hash01(i0 + 1, channel);
            float s = f * f * (3f - 2f * f);
            return (a + (b - a) * s) * 2f - 1f;
        }

        private float Hash01(int i, int channel)
        {
            unchecked
            {
                uint h = (uint)i * 0x9E3779B1u ^ (uint)(channel + 1) * 0x85EBCA77u ^ (uint)seed * 0xC2B2AE3Du;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return (h >> 8) * (1f / 16777216f);
            }
        }

        private struct Shake
        {
            public readonly float Strength01;
            public readonly float Duration;
            public float Elapsed;

            public Shake(float strength01, float duration)
            {
                Strength01 = strength01;
                Duration = duration;
                Elapsed = 0f;
            }

            public float Remaining01(float exponent)
            {
                float left = 1f - Elapsed / Duration;
                return left > 0f ? Strength01 * Mathf.Pow(left, exponent) : 0f;
            }
        }
    }
}
