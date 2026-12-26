// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="ObjectiveMirrorModel"/>. Un campo numérico en 0, negativo o NaN se reemplaza por su
    /// valor por defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct ObjectiveMirrorSettings
    {
        public const float DefaultResyncAdoptSeconds = 2f;
        public const float DefaultRepeatableDedupeSeconds = 1f;

        [Tooltip("Después de un reinicio fuerte, la primera fase que llega dentro de esta ventana (s) se adopta sin festejar (sin carteles ni objetivo cumplido).")]
        [Min(0.01f)]
        public float ResyncAdoptSeconds;

        [Tooltip("Ventana (s) para descartar el mismo sub-objetivo repetible (reanimación) avisado dos veces.")]
        [Min(0.01f)]
        public float RepeatableDedupeSeconds;

        [Tooltip("true = también traduce el guion del tutorial (por defecto se ignora: ahí LG-06, LG-08 y LG-10 van apagados).")]
        public bool IncludeTutorial;

        [Tooltip("true = la primera fase de la escena nunca anuncia la misión (por defecto, si es el primer objetivo, sí: arranque de partida).")]
        public bool SkipSceneStartAnnouncement;

        [Tooltip("Motivo que se informa en MissionFailed cuando la fase entra en derrota.")]
        public MissionFailReason DefeatReason;

        /// <summary>Ventana de adopción 2 s, repetibles 1 s, sin tutorial, derrota = jugador muerto.</summary>
        public static ObjectiveMirrorSettings CreateDefault()
        {
            return new ObjectiveMirrorSettings
            {
                ResyncAdoptSeconds = DefaultResyncAdoptSeconds,
                RepeatableDedupeSeconds = DefaultRepeatableDedupeSeconds,
                IncludeTutorial = false,
                SkipSceneStartAnnouncement = false,
                DefeatReason = MissionFailReason.PlayerDead,
            };
        }

        /// <summary>Copia con los campos numéricos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public ObjectiveMirrorSettings Resolved()
        {
            ObjectiveMirrorSettings result = this;
            result.ResyncAdoptSeconds = MirrorMath.PositiveOr(ResyncAdoptSeconds, DefaultResyncAdoptSeconds);
            result.RepeatableDedupeSeconds = MirrorMath.PositiveOr(RepeatableDedupeSeconds, DefaultRepeatableDedupeSeconds);
            return result;
        }
    }
}
