// VFXFinal · WP-24 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Ajustes de <see cref="Lg10_VictoriaController"/> (LG-10 · Victoria). Los serializa el instalador. Los tiempos de las
    /// bengalas son los de la vista (<c>Lg10_VictoriaViewConfig</c>: primera salida, intervalo y vuelo) porque el controller
    /// agenda los sonidos de salida y estallido; los valores por defecto coinciden (lo controla una prueba). Para valores
    /// iniciales usar <see cref="CreateDefault"/>. <see cref="Sanitized"/> corrige lo que no tiene sentido (0 bengalas,
    /// vuelo 0, NaN, fuera de rango); un volumen 0 es válido (silencio).
    /// </summary>
    [Serializable]
    public struct Lg10_VictoriaControllerSettings
    {
        public const int MaxFlares = 8;
        public const int DefaultFlareCount = 5;
        public const float DefaultFirstLaunchSeconds = 0.6f;
        public const float DefaultLaunchIntervalSeconds = 0.55f;
        public const float DefaultFlightSeconds = 1.6f;
        public const float DefaultBurstHeight = 14f;
        public const float DefaultVictoryVolume = 1f;
        public const float DefaultLaunchVolume = 0.7f;
        public const float DefaultBurstVolume = 0.9f;
        public const float DefaultPitchSpread = 0.08f;

        [Tooltip("Bengalas (igual que en la config de la vista).")]
        [Range(1, MaxFlares)]
        public int FlareCount;

        [Tooltip("Segundos desde el cue hasta la primera salida (igual que en la vista).")]
        [Min(0f)]
        public float FirstLaunchSeconds;

        [Tooltip("Segundos entre salidas (igual que en la vista).")]
        [Min(0f)]
        public float LaunchIntervalSeconds;

        [Tooltip("Segundos de vuelo hasta el estallido (igual que en la vista).")]
        [Min(0.05f)]
        public float FlightSeconds;

        [Tooltip("Altura del sonido de estallido sobre el punto del cue (m; la vista los hace estallar entre 12 y 16).")]
        [Min(0f)]
        public float BurstHeight;

        [Range(0f, 1f)] public float VictoryVolume;
        [Range(0f, 1f)] public float LaunchVolume;
        [Range(0f, 1f)] public float BurstVolume;

        [Tooltip("Variación de tono entre bengalas (determinista por índice).")]
        [Range(0f, 0.3f)]
        public float PitchSpread;

        public Lg10_VictoriaControllerSettings(int flareCount, float firstLaunchSeconds, float launchIntervalSeconds, float flightSeconds,
            float burstHeight, float victoryVolume, float launchVolume, float burstVolume, float pitchSpread)
        {
            FlareCount = flareCount;
            FirstLaunchSeconds = firstLaunchSeconds;
            LaunchIntervalSeconds = launchIntervalSeconds;
            FlightSeconds = flightSeconds;
            BurstHeight = burstHeight;
            VictoryVolume = victoryVolume;
            LaunchVolume = launchVolume;
            BurstVolume = burstVolume;
            PitchSpread = pitchSpread;
        }

        /// <summary>Cinco bengalas, los tiempos de la vista y los volúmenes de la ficha.</summary>
        public static Lg10_VictoriaControllerSettings CreateDefault()
        {
            return new Lg10_VictoriaControllerSettings(DefaultFlareCount, DefaultFirstLaunchSeconds, DefaultLaunchIntervalSeconds,
                DefaultFlightSeconds, DefaultBurstHeight, DefaultVictoryVolume, DefaultLaunchVolume, DefaultBurstVolume, DefaultPitchSpread);
        }

        /// <summary>Copia con todo dentro de rango (NaN, 0 bengalas o vuelo 0: el valor por defecto de ese campo).</summary>
        public Lg10_VictoriaControllerSettings Sanitized()
        {
            return new Lg10_VictoriaControllerSettings(
                FlareCount >= 1 ? Math.Min(FlareCount, MaxFlares) : DefaultFlareCount,
                InRange(FirstLaunchSeconds, 0f, 30f, DefaultFirstLaunchSeconds),
                InRange(LaunchIntervalSeconds, 0f, 10f, DefaultLaunchIntervalSeconds),
                FlightSeconds > 0f ? InRange(FlightSeconds, 0.05f, 10f, DefaultFlightSeconds) : DefaultFlightSeconds,
                InRange(BurstHeight, 0f, 100f, DefaultBurstHeight),
                InRange(VictoryVolume, 0f, 1f, DefaultVictoryVolume),
                InRange(LaunchVolume, 0f, 1f, DefaultLaunchVolume),
                InRange(BurstVolume, 0f, 1f, DefaultBurstVolume),
                InRange(PitchSpread, 0f, 0.3f, DefaultPitchSpread));
        }

        /// <summary>Segundos del cue en que sale la bengala <paramref name="index"/>.</summary>
        public float LaunchTime(int index)
        {
            return FirstLaunchSeconds + Math.Max(0, index) * LaunchIntervalSeconds;
        }

        /// <summary>Segundos del cue en que estalla la bengala <paramref name="index"/>.</summary>
        public float BurstTime(int index)
        {
            return LaunchTime(index) + FlightSeconds;
        }

        /// <summary>Tono de la bengala <paramref name="index"/> (1 ± PitchSpread, determinista).</summary>
        public float PitchFor(int index)
        {
            float golden = Math.Max(0, index) * 0.618034f;
            float frac = golden - (float)Math.Floor(golden);
            return 1f + PitchSpread * (frac * 2f - 1f);
        }

        private static float InRange(float value, float min, float max, float fallback)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return fallback;
            }

            return value < min ? min : (value > max ? max : value);
        }
    }
}
