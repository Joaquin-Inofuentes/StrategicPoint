// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="StreakMirrorModel"/>. Un campo en 0, negativo o NaN se reemplaza por su valor por
    /// defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct StreakMirrorSettings
    {
        public const float DefaultMultiKillDedupeSeconds = 0.3f;

        [Tooltip("Una multibaja con el mismo conteo dentro de esta ventana (s) es la misma (la sonda la puede leer dos veces).")]
        [Min(0.01f)]
        public float MultiKillDedupeSeconds;

        [Tooltip("true = el reinicio fuerte (partida restaurada, salto de fase) también borra la mejor racha.")]
        public bool ResetBestOnResync;

        /// <summary>Ventana de 0,3 s; la mejor racha sobrevive al reinicio.</summary>
        public static StreakMirrorSettings CreateDefault()
        {
            return new StreakMirrorSettings
            {
                MultiKillDedupeSeconds = DefaultMultiKillDedupeSeconds,
                ResetBestOnResync = false,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public StreakMirrorSettings Resolved()
        {
            StreakMirrorSettings result = this;
            result.MultiKillDedupeSeconds = MirrorMath.PositiveOr(MultiKillDedupeSeconds, DefaultMultiKillDedupeSeconds);
            return result;
        }
    }
}
