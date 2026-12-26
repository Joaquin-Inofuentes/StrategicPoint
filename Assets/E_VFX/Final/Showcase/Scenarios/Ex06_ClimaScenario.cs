// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EX-06 (loop de 12 s, ficha 29). Sólo publica comandos de dominio:
    /// <list type="bullet">
    /// <item>0,0 bosque con lluvia 0,8 (inmediato) y viento moderado hacia +X: la lluvia cae inclinada y la maqueta se
    /// moja.</item>
    /// <item>6,0 ciudad con ceniza 0,8 (el modelo cambia en 0,2 s; la vista funde los aparejos en ~1,6 s: a las 7,0 s
    /// conviven las últimas gotas y los primeros copos).</item>
    /// <item>9,0 ráfaga de viento hacia +X: la ceniza deriva de costado.</item>
    /// </list>
    /// </summary>
    public sealed class Ex06_ClimaScenario : TimelineScenario
    {
        public const float RainSeconds = 0f;
        public const float AshSeconds = 6f;
        public const float GustSeconds = 9f;

        public const float RainIntensity = 0.8f;
        public const float AshIntensity = 0.8f;
        public const float AshBlendSeconds = 0.2f;

        public static readonly Vector3 BreezeDirection = new Vector3(1f, 0f, 0.15f);
        public const float BreezeSpeed = 3.5f;
        public const float BreezeGustiness = 0.15f;

        public static readonly Vector3 GustDirection = new Vector3(1f, 0f, 0.25f);
        public const float GustSpeed = 8f;
        public const float GustGustiness = 0.6f;

        protected override void Build()
        {
            At(RainSeconds, Rain);
            At(AshSeconds, Ash);
            At(GustSeconds, Gust);
        }

        private void Rain()
        {
            Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.Rain, RainIntensity, 0f));
            Context.Domain.Publish(new WindChangeRequested(BreezeDirection, BreezeSpeed, BreezeGustiness));
        }

        private void Ash()
        {
            Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.City, PrecipitationKind.Ash, AshIntensity, AshBlendSeconds));
        }

        private void Gust()
        {
            Context.Domain.Publish(new WindChangeRequested(GustDirection, GustSpeed, GustGustiness));
        }
    }
}
