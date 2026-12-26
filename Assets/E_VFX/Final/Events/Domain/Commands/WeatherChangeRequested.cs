// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de cambio de clima (lo escucha WeatherModel).</summary>
    public readonly struct WeatherChangeRequested : IDomainCommand
    {
        /// <summary>Tema del nivel.</summary>
        public readonly LevelTheme Theme;

        /// <summary>Precipitación pedida.</summary>
        public readonly PrecipitationKind Kind;

        /// <summary>Intensidad de la precipitación (0..1).</summary>
        public readonly float Intensity01;

        /// <summary>Tiempo de mezcla hacia el clima pedido.</summary>
        public readonly float BlendSeconds;

        public WeatherChangeRequested(LevelTheme theme, PrecipitationKind kind, float intensity01, float blendSeconds)
        {
            Theme = theme;
            Kind = kind;
            Intensity01 = intensity01;
            BlendSeconds = blendSeconds;
        }
    }
}
