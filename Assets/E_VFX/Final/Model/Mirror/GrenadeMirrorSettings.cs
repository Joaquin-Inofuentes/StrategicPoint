// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="GrenadeMirrorModel"/>. Un campo en 0, negativo o NaN se reemplaza por su valor por
    /// defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct GrenadeMirrorSettings
    {
        public const float DefaultMinBounceSeconds = 0.05f;
        public const float DefaultMinBounceDistance = 0.25f;
        public const int DefaultMaxTracked = 64;
        public const float DefaultMinFallSpeed = 0.5f;

        [Tooltip("Dos rebotes de la misma granada a menos de este tiempo y distancia son uno solo.")]
        [Min(0.001f)]
        public float MinBounceSeconds;

        [Tooltip("Distancia (m) para considerar dos rebotes el mismo.")]
        [Min(0.001f)]
        public float MinBounceDistance;

        [Tooltip("Máximo de granadas seguidas a la vez; al pasarlo se olvidan las más viejas.")]
        [Min(1)]
        public int MaxTracked;

        [Tooltip("true = un rebote de una granada que no se vio lanzar no publica el vuelo (se descarta).")]
        public bool IgnoreUnseenBounces;

        [Tooltip("true = no deducir rebotes de las muestras de vuelo (la sonda sólo avisa rebotes explícitos).")]
        public bool SkipBounceInference;

        [Tooltip("Velocidad de caída (m/s) a partir de la cual un cambio a velocidad vertical no negativa cuenta como rebote.")]
        [Min(0.01f)]
        public float MinFallSpeed;

        /// <summary>Rebotes a menos de 0,05 s y 0,25 m son uno; hasta 64 granadas a la vez.</summary>
        public static GrenadeMirrorSettings CreateDefault()
        {
            return new GrenadeMirrorSettings
            {
                MinBounceSeconds = DefaultMinBounceSeconds,
                MinBounceDistance = DefaultMinBounceDistance,
                MaxTracked = DefaultMaxTracked,
                IgnoreUnseenBounces = false,
                SkipBounceInference = false,
                MinFallSpeed = DefaultMinFallSpeed,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public GrenadeMirrorSettings Resolved()
        {
            GrenadeMirrorSettings result = this;
            result.MinBounceSeconds = MirrorMath.PositiveOr(MinBounceSeconds, DefaultMinBounceSeconds);
            result.MinBounceDistance = MirrorMath.PositiveOr(MinBounceDistance, DefaultMinBounceDistance);
            result.MaxTracked = MaxTracked > 0 ? MaxTracked : DefaultMaxTracked;
            result.MinFallSpeed = MirrorMath.PositiveOr(MinFallSpeed, DefaultMinFallSpeed);
            return result;
        }
    }
}
