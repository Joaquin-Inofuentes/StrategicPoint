// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="CombustionMirrorModel"/>. Un campo en 0, negativo o NaN se reemplaza por su valor por
    /// defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct CombustionMirrorSettings
    {
        public const float DefaultProgressStep01 = 0.05f;
        public const float DefaultAreaSecondsValue = 8f;

        [Tooltip("Cambio mínimo de quemado o de calor (0..1) para publicar BurnProgressChanged (la sonda muestrea a 5 Hz).")]
        [Range(0.001f, 1f)]
        public float ProgressStep01;

        [Tooltip("Duración (s) que se informa en FireAreaStarted cuando el juego no la da.")]
        [Min(0.1f)]
        public float DefaultAreaSeconds;

        /// <summary>Paso de 0,05; áreas de 8 s si el juego no dice cuánto duran.</summary>
        public static CombustionMirrorSettings CreateDefault()
        {
            return new CombustionMirrorSettings
            {
                ProgressStep01 = DefaultProgressStep01,
                DefaultAreaSeconds = DefaultAreaSecondsValue,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public CombustionMirrorSettings Resolved()
        {
            CombustionMirrorSettings result = this;
            result.ProgressStep01 = Mathf.Min(1f, MirrorMath.PositiveOr(ProgressStep01, DefaultProgressStep01));
            result.DefaultAreaSeconds = MirrorMath.PositiveOr(DefaultAreaSeconds, DefaultAreaSecondsValue);
            return result;
        }
    }
}
