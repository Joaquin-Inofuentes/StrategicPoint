// VFXFinal · A2 · contrato v1
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Desvío de cada articulación del maniquí respecto de su reposo, en grados de Euler LOCALES (el maniquí mira a +Z
    /// local, +X a su izquierda, +Y arriba; ver Docs/FORJAS.md). Lo que no se nombra queda en reposo.
    /// </summary>
    [Serializable]
    public struct Ec04_JointPose
    {
        public Vector3 Torso;
        public Vector3 Cabeza;
        public Vector3 BrazoIzq;
        public Vector3 AntebrazoIzq;
        public Vector3 BrazoDer;
        public Vector3 AntebrazoDer;
        public Vector3 MusloIzq;
        public Vector3 PiernaIzq;
        public Vector3 MusloDer;
        public Vector3 PiernaDer;

        /// <summary>Cantidad de articulaciones (orden: el de <see cref="Get"/>).</summary>
        public const int Count = 10;

        /// <summary>Desvío de la articulación <paramref name="index"/> (0 Torso ... 9 PiernaDer).</summary>
        public Vector3 Get(int index)
        {
            switch (index)
            {
                case 0: return Torso;
                case 1: return Cabeza;
                case 2: return BrazoIzq;
                case 3: return AntebrazoIzq;
                case 4: return BrazoDer;
                case 5: return AntebrazoDer;
                case 6: return MusloIzq;
                case 7: return PiernaIzq;
                case 8: return MusloDer;
                case 9: return PiernaDer;
                default: return Vector3.zero;
            }
        }

        /// <summary>Interpolación lineal articulación por articulación (sin saltos: t se satura).</summary>
        public static Ec04_JointPose Lerp(in Ec04_JointPose a, in Ec04_JointPose b, float t)
        {
            float k = Mathf.Clamp01(t);
            return new Ec04_JointPose
            {
                Torso = Vector3.Lerp(a.Torso, b.Torso, k),
                Cabeza = Vector3.Lerp(a.Cabeza, b.Cabeza, k),
                BrazoIzq = Vector3.Lerp(a.BrazoIzq, b.BrazoIzq, k),
                AntebrazoIzq = Vector3.Lerp(a.AntebrazoIzq, b.AntebrazoIzq, k),
                BrazoDer = Vector3.Lerp(a.BrazoDer, b.BrazoDer, k),
                AntebrazoDer = Vector3.Lerp(a.AntebrazoDer, b.AntebrazoDer, k),
                MusloIzq = Vector3.Lerp(a.MusloIzq, b.MusloIzq, k),
                PiernaIzq = Vector3.Lerp(a.PiernaIzq, b.PiernaIzq, k),
                MusloDer = Vector3.Lerp(a.MusloDer, b.MusloDer, k),
                PiernaDer = Vector3.Lerp(a.PiernaDer, b.PiernaDer, k),
            };
        }
    }

    /// <summary>
    /// Juego de poses de EC-04 (muerte del soldado): golpe, caído y los tiempos/ángulos de la caída. Clase serializable
    /// (vive dentro de <see cref="Ec04_MuerteSoldadoViewConfig"/>).
    /// </summary>
    [Serializable]
    public sealed class Ec04_SoldierPoseSet
    {
        [Tooltip("Pose del golpe (se suma con un pulso corto).")]
        public Ec04_JointPose Golpe;

        [Tooltip("Pose del cuerpo tendido (brazos abiertos, piernas flojas, cabeza de lado).")]
        public Ec04_JointPose Caido;

        [Tooltip("Inclinación extra del torso hacia donde empuja el golpe, en grados.")]
        public float HitLeanDegrees = 12f;

        [Tooltip("Duración del pulso del golpe, en segundos.")]
        [Min(0.01f)]
        public float HitSeconds = 0.3f;

        [Tooltip("Ángulo de la caída (90 = tendido en el piso).")]
        public float FallDegrees = 90f;

        [Tooltip("Cuánto se levanta la raíz al quedar tendido (media profundidad del torso), en metros.")]
        public float LyingLift = 0.11f;

        [Tooltip("Rebote al tocar el piso, en grados.")]
        public float BounceDegrees = 4f;

        [Tooltip("Duración del rebote, en segundos.")]
        [Min(0.01f)]
        public float BounceSeconds = 0.35f;

        /// <summary>Juego por defecto (valores del plan de EC-04).</summary>
        public static Ec04_SoldierPoseSet CreateDefault()
        {
            return new Ec04_SoldierPoseSet
            {
                Golpe = new Ec04_JointPose
                {
                    Torso = new Vector3(-8f, 0f, 0f),
                    Cabeza = new Vector3(-10f, 0f, 0f),
                    BrazoIzq = new Vector3(-10f, 0f, 14f),
                    BrazoDer = new Vector3(-10f, 0f, -14f),
                    AntebrazoIzq = new Vector3(-20f, 0f, 0f),
                    AntebrazoDer = new Vector3(-20f, 0f, 0f),
                },
                Caido = new Ec04_JointPose
                {
                    Cabeza = new Vector3(0f, 25f, 0f),
                    BrazoIzq = new Vector3(0f, 0f, 60f),
                    BrazoDer = new Vector3(0f, 0f, -60f),
                    AntebrazoIzq = new Vector3(-15f, 0f, 0f),
                    AntebrazoDer = new Vector3(-10f, 0f, 0f),
                    MusloIzq = new Vector3(0f, 0f, 8f),
                    MusloDer = new Vector3(0f, 0f, -8f),
                    PiernaIzq = new Vector3(15f, 0f, 0f),
                    PiernaDer = new Vector3(10f, 0f, 0f),
                },
                HitLeanDegrees = 12f,
                HitSeconds = 0.3f,
                FallDegrees = 90f,
                LyingLift = 0.11f,
                BounceDegrees = 4f,
                BounceSeconds = 0.35f,
            };
        }
    }

    /// <summary>Cuentas puras de las poses de EC-04 (las usan la vista y los tests).</summary>
    public static class Ec04_PoseMath
    {
        /// <summary>Pulso del golpe 0..1: sube en el primer 25 % y baja lineal hasta 0; fuera de rango, 0.</summary>
        public static float HitPulse01(float elapsed, float seconds)
        {
            if (!(seconds > 0f) || elapsed < 0f || elapsed >= seconds)
            {
                return 0f;
            }

            float t = elapsed / seconds;
            return t < 0.25f ? t / 0.25f : 1f - (t - 0.25f) / 0.75f;
        }

        /// <summary>Avance de la caída 0..1, acelerado (t²): el cuerpo se desploma cada vez más rápido.</summary>
        public static float Fall01(float elapsed, float seconds)
        {
            if (!(seconds > 0f))
            {
                return 1f;
            }

            float t = Mathf.Clamp01(elapsed / seconds);
            return t * t;
        }

        /// <summary>Rebote al tocar el piso, en grados (se resta al ángulo de caída): media onda amortiguada.</summary>
        public static float BounceDegrees(float elapsedSinceLanding, float seconds, float amplitude)
        {
            if (!(seconds > 0f) || elapsedSinceLanding <= 0f || elapsedSinceLanding >= seconds)
            {
                return 0f;
            }

            float u = elapsedSinceLanding / seconds;
            return amplitude * (1f - u) * Mathf.Sin(u * Mathf.PI);
        }

        /// <summary>
        /// Eje de la caída (mundo): el cuerpo se tumba hacia <paramref name="direction"/> (horizontal). Sin dirección
        /// usable, hacia atrás del soldado (<paramref name="facing"/>).
        /// </summary>
        public static Vector3 FallAxis(Vector3 direction, Vector3 facing)
        {
            var h = new Vector3(direction.x, 0f, direction.z);
            if (h.sqrMagnitude < 1e-6f)
            {
                h = new Vector3(-facing.x, 0f, -facing.z);
            }

            if (h.sqrMagnitude < 1e-6f)
            {
                h = Vector3.back;
            }

            return Vector3.Cross(Vector3.up, h.normalized).normalized;
        }
    }
}
