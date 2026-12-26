// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Clima vigente, ya mezclado (lo publica WeatherModel).</summary>
    public readonly struct WeatherChanged : IDomainEvent
    {
        /// <summary>Tema del nivel.</summary>
        public readonly LevelTheme Theme;

        /// <summary>Precipitación.</summary>
        public readonly PrecipitationKind Kind;

        /// <summary>Intensidad de la precipitación (0..1).</summary>
        public readonly float Intensity01;

        /// <summary>Humedad acumulada del suelo (0..1).</summary>
        public readonly float Wetness01;

        public WeatherChanged(LevelTheme theme, PrecipitationKind kind, float intensity01, float wetness01)
        {
            Theme = theme;
            Kind = kind;
            Intensity01 = intensity01;
            Wetness01 = wetness01;
        }
    }
}
