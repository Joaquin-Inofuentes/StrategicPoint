// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Ajustes de <see cref="PickupModel"/>. Un campo numérico en 0, negativo o NaN se reemplaza por su valor por
    /// defecto (<see cref="Resolved"/>).
    /// </summary>
    [Serializable]
    public struct PickupSettings
    {
        public const float DefaultDedupeSeconds = 0.3f;
        public const float DefaultDedupeDistance = 1f;

        [Tooltip("El mismo tipo levantado por el mismo soldado a menos de esta ventana (s) y distancia es el mismo (evento del arma + sonda).")]
        [Min(0.001f)]
        public float DedupeSeconds;

        [Tooltip("Distancia (m) para considerar dos avisos el mismo objeto.")]
        [Min(0.001f)]
        public float DedupeDistance;

        [Tooltip("true = también lo que levantan otros soldados (por defecto sólo el jugador, si se sabe quién es).")]
        public bool IncludeOtherCollectors;

        /// <summary>Ventana de 0,3 s y 1 m; sólo el jugador.</summary>
        public static PickupSettings CreateDefault()
        {
            return new PickupSettings
            {
                DedupeSeconds = DefaultDedupeSeconds,
                DedupeDistance = DefaultDedupeDistance,
                IncludeOtherCollectors = false,
            };
        }

        /// <summary>Copia con los campos numéricos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public PickupSettings Resolved()
        {
            PickupSettings result = this;
            result.DedupeSeconds = MirrorMath.PositiveOr(DedupeSeconds, DefaultDedupeSeconds);
            result.DedupeDistance = MirrorMath.PositiveOr(DedupeDistance, DefaultDedupeDistance);
            return result;
        }
    }
}
