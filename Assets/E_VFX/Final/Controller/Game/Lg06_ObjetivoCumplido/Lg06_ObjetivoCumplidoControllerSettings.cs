// VFXFinal · WP-22 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de <see cref="Lg06_ObjetivoCumplidoController"/> (LG-06 · Objetivo cumplido). Los serializa el instalador.
    /// Para valores iniciales usar <see cref="CreateDefault"/>: un struct en cero no es una configuración válida.
    /// </summary>
    [Serializable]
    public struct Lg06_ObjetivoCumplidoControllerSettings
    {
        public const float DefaultCompletedHoldSeconds = 1.2f;
        public const float DefaultRefreshSeconds = 2f;
        public const float DefaultObjectiveDoneVolume = 0.9f;
        public const float DefaultSubObjectiveVolume = 0.6f;
        public const float DefaultSubObjectivePitch = 1.15f;
        public const int DefaultSubObjectiveIndexBase = 1000;

        [Tooltip("Segundos entre 'cumplido' y 'oculto' (el colapso dura menos de 0,8 s; esto le da margen).")]
        [Range(0.8f, 5f)]
        public float CompletedHoldSeconds;

        [Tooltip("Cada cuánto se vuelve a avisar la baliza activa (clase Permanente: al volver a encender el efecto, "
            + "la baliza reaparece dentro de este tiempo aunque la compuerta haya tapado su activación).")]
        [Range(0.5f, 10f)]
        public float RefreshSeconds;

        [Tooltip("Festejar también los sub-objetivos (torres, generador, terminal, carga, helicóptero, tanque) con un colapso en su lugar.")]
        public bool CelebrateSubObjectives;

        [Tooltip("Festejar también la reanimación de aliados (por defecto no: es frecuente).")]
        public bool CelebrateRevive;

        [Tooltip("Al fallar la misión, la baliza activa se apaga en rojo.")]
        public bool FailOnMissionFailed;

        [Tooltip("Volumen de ObjectiveDone al cumplir un objetivo (0..1).")]
        [Range(0f, 1f)]
        public float ObjectiveDoneVolume;

        [Tooltip("Volumen de ObjectiveDone para un sub-objetivo (0..1).")]
        [Range(0f, 1f)]
        public float SubObjectiveVolume;

        [Tooltip("Tono de ObjectiveDone para un sub-objetivo (más agudo que el del objetivo).")]
        [Range(0.5f, 2f)]
        public float SubObjectivePitch;

        [Tooltip("Primer índice de baliza para los sub-objetivos (no chocan con los objetivos del guion, 0..99).")]
        [Min(100)]
        public int SubObjectiveIndexBase;

        public Lg06_ObjetivoCumplidoControllerSettings(float completedHoldSeconds, float refreshSeconds, bool celebrateSubObjectives,
            bool celebrateRevive, bool failOnMissionFailed, float objectiveDoneVolume, float subObjectiveVolume,
            float subObjectivePitch, int subObjectiveIndexBase)
        {
            CompletedHoldSeconds = completedHoldSeconds;
            RefreshSeconds = refreshSeconds;
            CelebrateSubObjectives = celebrateSubObjectives;
            CelebrateRevive = celebrateRevive;
            FailOnMissionFailed = failOnMissionFailed;
            ObjectiveDoneVolume = objectiveDoneVolume;
            SubObjectiveVolume = subObjectiveVolume;
            SubObjectivePitch = subObjectivePitch;
            SubObjectiveIndexBase = subObjectiveIndexBase;
        }

        /// <summary>Oculta 1,2 s después de cumplir, refresco cada 2 s, festeja sub-objetivos (sin reanimación), falla en rojo.</summary>
        public static Lg06_ObjetivoCumplidoControllerSettings CreateDefault()
        {
            return new Lg06_ObjetivoCumplidoControllerSettings(DefaultCompletedHoldSeconds, DefaultRefreshSeconds, true, false, true,
                DefaultObjectiveDoneVolume, DefaultSubObjectiveVolume, DefaultSubObjectivePitch, DefaultSubObjectiveIndexBase);
        }
    }
}
