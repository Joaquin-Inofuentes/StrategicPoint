// VFXFinal · WP-24 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Config.View
{
    /// <summary>
    /// Vuelo de una bengala de LG-10, puro: sale de <see cref="Launch"/> a los <see cref="LaunchTime"/> segundos del cue,
    /// sube en tiro vertical y llega a <see cref="Apex"/> (velocidad vertical 0) en <see cref="FlightSeconds"/>, donde
    /// estalla. La gravedad sale de la altura y el tiempo (g = 2 H / T²): todas tardan lo mismo aunque suban distinto, así
    /// el controller puede agendar los sonidos sin conocer las posiciones. En lo horizontal avanza lineal (deriva hacia
    /// afuera). Coordenadas locales del monumento (y = 0 en el piso).
    /// </summary>
    public readonly struct Lg10_FlarePlan
    {
        public readonly int Index;
        public readonly float LaunchTime;
        public readonly float FlightSeconds;
        public readonly Vector3 Launch;
        public readonly Vector3 Apex;

        public Lg10_FlarePlan(int index, float launchTime, float flightSeconds, Vector3 launch, Vector3 apex)
        {
            Index = index;
            LaunchTime = launchTime > 0f ? launchTime : 0f;
            FlightSeconds = flightSeconds > 0.05f ? flightSeconds : 0.05f;
            Launch = launch;
            Apex = apex;
        }

        /// <summary>Segundos del cue en que estalla.</summary>
        public float BurstTime => LaunchTime + FlightSeconds;

        /// <summary>Altura que sube (m).</summary>
        public float Rise => Apex.y - Launch.y;

        /// <summary>Gravedad del tiro (m/s²) para llegar arriba justo en <see cref="FlightSeconds"/>.</summary>
        public float Gravity => 2f * Rise / (FlightSeconds * FlightSeconds);

        /// <summary>Velocidad vertical de salida (m/s).</summary>
        public float LaunchSpeed => Gravity * FlightSeconds;

        /// <summary>true si a los <paramref name="t"/> segundos del cue la bengala está subiendo.</summary>
        public bool IsFlying(float t)
        {
            return t >= LaunchTime && t < BurstTime;
        }

        /// <summary>Posición de la cabeza a los <paramref name="t"/> segundos del cue (antes de salir: el punto de salida; después: el estallido).</summary>
        public Vector3 HeadAt(float t)
        {
            if (t <= LaunchTime)
            {
                return Launch;
            }

            if (t >= BurstTime)
            {
                return Apex;
            }

            float s = t - LaunchTime;
            float y = Launch.y + LaunchSpeed * s - 0.5f * Gravity * s * s;
            float k = s / FlightSeconds;
            return new Vector3(Mathf.Lerp(Launch.x, Apex.x, k), y, Mathf.Lerp(Launch.z, Apex.z, k));
        }
    }
}
