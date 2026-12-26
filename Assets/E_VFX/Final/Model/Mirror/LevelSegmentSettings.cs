// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Ajustes de <see cref="LevelSegmentModel"/>: un perfil de clima y viento por tramo (anexo B SP, 2) y la mezcla.
    /// Los valores por defecto siguen la tabla: Bosque con lluvia fina y viento medio con ráfagas, Ruta sin
    /// precipitación ni viento, Ciudad con ceniza y viento bajo; mezcla de 4 s.
    /// </summary>
    [Serializable]
    public struct LevelSegmentSettings
    {
        public const float DefaultBlendSecondsValue = 4f;
        public const float DefaultAdoptSeconds = 2f;

        [Tooltip("Tramo Bosque (LevelTheme.Forest).")]
        public SegmentProfile Forest;

        [Tooltip("Tramo Ruta (LevelTheme.Road).")]
        public SegmentProfile Road;

        [Tooltip("Tramo Ciudad (LevelTheme.City).")]
        public SegmentProfile City;

        [Tooltip("Segundos de mezcla del clima al cambiar de tramo.")]
        [Min(0.01f)]
        public float BlendSeconds;

        [Tooltip("Después de un reinicio fuerte, el primer cambio de tramo dentro de esta ventana (s) se marca como salto hacia atrás.")]
        [Min(0.01f)]
        public float ResyncAdoptSeconds;

        /// <summary>Tabla del anexo B SP, 2.</summary>
        public static LevelSegmentSettings CreateDefault()
        {
            return new LevelSegmentSettings
            {
                Forest = new SegmentProfile(PrecipitationKind.Rain, 0.35f, new Vector3(0.8f, 0f, 0.6f), 5f, 0.6f),
                Road = new SegmentProfile(PrecipitationKind.None, 0f, new Vector3(1f, 0f, 0f), 0f, 0f),
                City = new SegmentProfile(PrecipitationKind.Ash, 0.45f, new Vector3(0.6f, 0f, -0.8f), 2f, 0.2f),
                BlendSeconds = DefaultBlendSecondsValue,
                ResyncAdoptSeconds = DefaultAdoptSeconds,
            };
        }

        /// <summary>Copia con los perfiles saneados y los tiempos en 0, negativos o NaN con su valor por defecto.</summary>
        public LevelSegmentSettings Resolved()
        {
            LevelSegmentSettings result = this;
            result.Forest = Forest.Resolved();
            result.Road = Road.Resolved();
            result.City = City.Resolved();
            result.BlendSeconds = MirrorMath.PositiveOr(BlendSeconds, DefaultBlendSecondsValue);
            result.ResyncAdoptSeconds = MirrorMath.PositiveOr(ResyncAdoptSeconds, DefaultAdoptSeconds);
            return result;
        }

        /// <summary>Perfil del tramo (los valores desconocidos usan el de Bosque).</summary>
        public SegmentProfile ProfileOf(LevelTheme theme)
        {
            switch (theme)
            {
                case LevelTheme.Road: return Road;
                case LevelTheme.City: return City;
                default: return Forest;
            }
        }
    }
}
