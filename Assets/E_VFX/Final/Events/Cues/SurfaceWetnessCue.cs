// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Humedad y ceniza del terreno (SH-OP-02).</summary>
    public readonly struct SurfaceWetnessCue : ICue
    {
        /// <summary>Humedad (0..1).</summary>
        public readonly float Wetness01;

        /// <summary>Cobertura de ceniza (0..1).</summary>
        public readonly float AshCover01;

        /// <summary>Intensidad de la lluvia (0..1).</summary>
        public readonly float RainIntensity01;

        public SurfaceWetnessCue(float wetness01, float ashCover01, float rainIntensity01)
        {
            Wetness01 = wetness01;
            AshCover01 = ashCover01;
            RainIntensity01 = rainIntensity01;
        }
    }
}
