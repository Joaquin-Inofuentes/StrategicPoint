// VFXFinal · cursada dentro del juego (G-D) · reglas puras de los puestos (modelo)
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>Lugar ocupado por una estación ya puesta.</summary>
    public readonly struct CursadaSpot
    {
        public readonly Vector3 Position;
        public readonly float Radius;

        public CursadaSpot(Vector3 position, float radius)
        {
            Position = position;
            Radius = radius;
        }
    }

    /// <summary>Busca lugar libre para una estación: el pedido y, si está ocupado, anillos cada vez más grandes.</summary>
    public static class CursadaPlacement
    {
        public const float RingStep = 2.5f;
        private const int Directions = 12;

        /// <param name="isFree">Dice si el escenario tiene libre ese lugar (posición, radio).</param>
        /// <returns>false si no hubo lugar: <paramref name="result"/> queda en el pedido.</returns>
        public static bool TryFind(
            Vector3 desired, float radius, float searchRadius, IReadOnlyList<CursadaSpot> taken,
            Func<Vector3, float, bool> isFree, out Vector3 result)
        {
            if (Accepts(desired, radius, taken, isFree))
            {
                result = desired;
                return true;
            }

            for (float ring = RingStep; ring <= searchRadius; ring += RingStep)
            {
                for (int i = 0; i < Directions; i++)
                {
                    float a = i * Mathf.PI * 2f / Directions;
                    Vector3 p = desired + new Vector3(Mathf.Sin(a) * ring, 0f, Mathf.Cos(a) * ring);
                    if (Accepts(p, radius, taken, isFree))
                    {
                        result = p;
                        return true;
                    }
                }
            }

            result = desired;
            return false;
        }

        private static bool Accepts(Vector3 p, float radius, IReadOnlyList<CursadaSpot> taken, Func<Vector3, float, bool> isFree)
        {
            for (int i = 0; taken != null && i < taken.Count; i++)
            {
                Vector3 d = taken[i].Position - p;
                d.y = 0f;
                float min = taken[i].Radius + radius;
                if (d.sqrMagnitude < min * min)
                {
                    return false;
                }
            }

            return isFree == null || isFree(p, radius);
        }
    }

    /// <summary>Destello alternado del patrullero: dos pulsos cortos de un lado y después dos del otro.</summary>
    public static class CursadaPatrolBlink
    {
        /// <summary>Nivel mínimo de la luz apagada: nunca queda negra.</summary>
        public const float Floor = 0.15f;

        public static float Level(float seconds, float hz, bool secondSide)
        {
            float cycle = Mathf.Repeat(seconds * Mathf.Max(0.01f, hz) + (secondSide ? 0.5f : 0f), 1f);
            if (cycle >= 0.5f)
            {
                return Floor;
            }

            return Mathf.Repeat(cycle * 4f, 1f) < 0.65f ? 1f : Floor;
        }
    }

    /// <summary>"Al apuntar": el objeto está cerca del centro de la mira.</summary>
    public static class CursadaAim
    {
        public static bool IsAimed(Vector3 eye, Vector3 forward, Vector3 target, float maxAngle, float maxDistance)
        {
            Vector3 to = target - eye;
            float distance = to.magnitude;
            if (distance > maxDistance || distance < 1e-3f)
            {
                return false;
            }

            return Vector3.Angle(forward, to) <= maxAngle;
        }
    }
}
