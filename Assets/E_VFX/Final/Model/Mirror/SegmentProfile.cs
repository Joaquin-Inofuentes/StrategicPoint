// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Clima y viento de un tramo (anexo B SP, 2): lo que <see cref="LevelSegmentModel"/> pide al entrar en él.
    /// </summary>
    [Serializable]
    public struct SegmentProfile
    {
        [Tooltip("Precipitación del tramo (EX-06).")]
        public PrecipitationKind Precipitation;

        [Tooltip("Intensidad de la precipitación (0..1).")]
        [Range(0f, 1f)]
        public float Intensity01;

        [Tooltip("Dirección del viento (mundo; se normaliza).")]
        public Vector3 WindDirection;

        [Tooltip("Velocidad del viento en m/s (0 = sin viento).")]
        [Min(0f)]
        public float WindSpeed;

        [Tooltip("Rafagosidad (0..1).")]
        [Range(0f, 1f)]
        public float Gustiness01;

        public SegmentProfile(PrecipitationKind precipitation, float intensity01, Vector3 windDirection, float windSpeed,
            float gustiness01)
        {
            Precipitation = precipitation;
            Intensity01 = intensity01;
            WindDirection = windDirection;
            WindSpeed = windSpeed;
            Gustiness01 = gustiness01;
        }

        /// <summary>Copia con intensidades en 0..1, velocidad no negativa y dirección finita (x si no hay).</summary>
        public SegmentProfile Resolved()
        {
            SegmentProfile result = this;
            result.Intensity01 = MirrorMath.Clamp01(Intensity01, 0f);
            result.Gustiness01 = MirrorMath.Clamp01(Gustiness01, 0f);
            result.WindSpeed = MirrorMath.NonNegative(WindSpeed);
            result.WindDirection = MirrorMath.IsFinite(WindDirection) && WindDirection.sqrMagnitude > 1e-8f
                ? WindDirection.normalized
                : Vector3.right;
            return result;
        }
    }
}
