// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Lluvia o ceniza (EX-06).</summary>
    public readonly struct PrecipitationCue : ICue
    {
        /// <summary>Precipitación.</summary>
        public readonly PrecipitationKind Kind;

        /// <summary>Intensidad (0..1).</summary>
        public readonly float Intensity01;

        /// <summary>Viento listo para inclinar la precipitación: dirección por fuerza normalizada (largo 0..1).</summary>
        public readonly Vector3 Wind;

        public PrecipitationCue(PrecipitationKind kind, float intensity01, Vector3 wind)
        {
            Kind = kind;
            Intensity01 = intensity01;
            Wind = wind;
        }
    }
}
