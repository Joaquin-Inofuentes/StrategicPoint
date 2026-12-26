// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="ExplosionMirrorModel"/>. Un campo en 0, negativo o NaN se reemplaza por su valor por
    /// defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct ExplosionMirrorSettings
    {
        public const float DefaultRadiusValue = 5f;
        public const float DefaultDedupeSeconds = 0.1f;
        public const float DefaultDedupeDistance = 0.75f;

        [Tooltip("Radio (m) que se usa cuando el juego no lo da (0, negativo o NaN).")]
        [Min(0.1f)]
        public float DefaultRadius;

        [Tooltip("Dos avisos del mismo origen a menos de esta distancia y de este tiempo son la misma explosión (respaldo del ExplosionDeduper del puente).")]
        [Min(0.001f)]
        public float DedupeSeconds;

        [Tooltip("Distancia (m) para considerar dos avisos la misma explosión.")]
        [Min(0.01f)]
        public float DedupeDistance;

        /// <summary>Radio 5 m; dos avisos a menos de 0,75 m y 0,1 s son uno.</summary>
        public static ExplosionMirrorSettings CreateDefault()
        {
            return new ExplosionMirrorSettings
            {
                DefaultRadius = DefaultRadiusValue,
                DedupeSeconds = DefaultDedupeSeconds,
                DedupeDistance = DefaultDedupeDistance,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public ExplosionMirrorSettings Resolved()
        {
            ExplosionMirrorSettings result = this;
            result.DefaultRadius = MirrorMath.PositiveOr(DefaultRadius, DefaultRadiusValue);
            result.DedupeSeconds = MirrorMath.PositiveOr(DedupeSeconds, DefaultDedupeSeconds);
            result.DedupeDistance = MirrorMath.PositiveOr(DedupeDistance, DefaultDedupeDistance);
            return result;
        }
    }
}
