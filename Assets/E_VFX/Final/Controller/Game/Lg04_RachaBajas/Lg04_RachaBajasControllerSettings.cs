// VFXFinal · WP-22 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de <see cref="Lg04_RachaBajasController"/> (LG-04 · Racha de bajas). Los serializa el instalador. Para
    /// valores iniciales usar <see cref="CreateDefault"/>: un struct en cero no es una configuración válida.
    /// </summary>
    [Serializable]
    public struct Lg04_RachaBajasControllerSettings
    {
        public const int DefaultMinLevel = 2;
        public const int DefaultMaxLevel = 10;
        public const float DefaultMinLevel01 = 0.25f;
        public const float DefaultLevelCurve = 1f;
        public const float DefaultMinSecondsBetweenPulses = 0.34f;
        public const float DefaultStreakUpVolume = 0.8f;
        public const float DefaultStreakLostVolume = 0.6f;
        public const float DefaultPitchStepPerLevel = 0.06f;
        public const float DefaultMaxPitch = 1.6f;

        [Tooltip("Racha mínima que enciende el aura (la ficha: 2 bajas seguidas).")]
        [Min(1)]
        public int MinLevel;

        [Tooltip("Racha con la que el aura llega a su máximo (Level01 = 1).")]
        [Min(2)]
        public int MaxLevel;

        [Tooltip("Level01 en el nivel mínimo: el aura tiene que verse desde la primera racha.")]
        [Range(0.05f, 1f)]
        public float MinLevel01;

        [Tooltip("Curva de intensidad por nivel: exponente del avance entre el mínimo y el máximo (1 = lineal, < 1 sube rápido).")]
        [Range(0.25f, 4f)]
        public float LevelCurve;

        [Tooltip("Dar un latido cuando el juego entra en furia (además del de cada baja nueva).")]
        public bool PulseOnFuryStart;

        [Tooltip("Separación mínima entre dos latidos (segundos). 0,34 s deja menos de 3 destellos por segundo (WCAG 2.3.1).")]
        [Range(0.1f, 2f)]
        public float MinSecondsBetweenPulses;

        [Tooltip("Mostrar el aura mientras dura la furia del juego aunque la racha esté por debajo del mínimo.")]
        public bool ShowFuryBelowMinLevel;

        [Tooltip("Volumen de StreakUp (0..1).")]
        [Range(0f, 1f)]
        public float StreakUpVolume;

        [Tooltip("Volumen de StreakLost (0..1).")]
        [Range(0f, 1f)]
        public float StreakLostVolume;

        [Tooltip("Cuánto sube el tono de StreakUp por cada nivel sobre el mínimo.")]
        [Range(0f, 0.25f)]
        public float PitchStepPerLevel;

        [Tooltip("Tope del tono de StreakUp.")]
        [Range(1f, 3f)]
        public float MaxPitch;

        public Lg04_RachaBajasControllerSettings(int minLevel, int maxLevel, float minLevel01, float levelCurve,
            bool pulseOnFuryStart, float minSecondsBetweenPulses, bool showFuryBelowMinLevel, float streakUpVolume,
            float streakLostVolume, float pitchStepPerLevel, float maxPitch)
        {
            MinLevel = minLevel;
            MaxLevel = maxLevel;
            MinLevel01 = minLevel01;
            LevelCurve = levelCurve;
            PulseOnFuryStart = pulseOnFuryStart;
            MinSecondsBetweenPulses = minSecondsBetweenPulses;
            ShowFuryBelowMinLevel = showFuryBelowMinLevel;
            StreakUpVolume = streakUpVolume;
            StreakLostVolume = streakLostVolume;
            PitchStepPerLevel = pitchStepPerLevel;
            MaxPitch = maxPitch;
        }

        /// <summary>Mínimo 2, máximo 10, Level01 0,25 en el mínimo, curva lineal, latido al entrar en furia, 0,34 s entre latidos.</summary>
        public static Lg04_RachaBajasControllerSettings CreateDefault()
        {
            return new Lg04_RachaBajasControllerSettings(DefaultMinLevel, DefaultMaxLevel, DefaultMinLevel01, DefaultLevelCurve,
                true, DefaultMinSecondsBetweenPulses, true, DefaultStreakUpVolume, DefaultStreakLostVolume,
                DefaultPitchStepPerLevel, DefaultMaxPitch);
        }
    }
}
