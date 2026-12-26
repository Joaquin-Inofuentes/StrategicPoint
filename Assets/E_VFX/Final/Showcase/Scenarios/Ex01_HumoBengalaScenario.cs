// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EX-01 (loop de 10 s, tarima con una vara de 4 m). 0,5 s: bengala roja en A (6 s). 3,0 s: bengala verde
    /// en B (5 s). 5,0 s: cambia el viento (hacia +X, 3 m/s, ráfagas 0,3): las dos columnas se inclinan. E o clic: una
    /// bengala amarilla o violeta entre las dos. Sólo publica comandos de dominio (SignalSmokeModel y WindModel).
    /// </summary>
    public sealed class Ex01_HumoBengalaScenario : TimelineScenario
    {
        public const string FlareA = "BengalaA";
        public const string FlareB = "BengalaB";

        public const float RedSeconds = 0.5f;
        public const float RedDuration = 6f;
        public const float GreenSeconds = 3f;
        public const float GreenDuration = 5f;
        public const float WindSeconds = 5f;
        public const float WindSpeed = 3f;
        public const float WindGust = 0.3f;

        /// <summary>Dirección del viento a los 5 s (en la estación: x a la derecha, z hacia el fondo).</summary>
        public static readonly Vector3 WindDirection = new Vector3(1f, 0f, 0.25f);

        private int _interactions;

        protected override void Build()
        {
            _interactions = 0;
            At(RedSeconds, () => Flare(FlareA, SignalColor.Red, RedDuration));
            At(GreenSeconds, () => Flare(FlareB, SignalColor.Green, GreenDuration));
            At(WindSeconds, ChangeWind);
        }

        protected override void OnInteraction()
        {
            Vector3 a = Context.Anchors.Position(FlareA);
            Vector3 b = Context.Anchors.Position(FlareB);
            SignalColor color = (_interactions++ & 1) == 0 ? SignalColor.Yellow : SignalColor.Violet;
            Context.Domain.Publish(new SignalFlareRequested((a + b) * 0.5f, color, 4f));
        }

        private void Flare(string anchor, SignalColor color, float duration)
        {
            Context.Domain.Publish(new SignalFlareRequested(Context.Anchors.Position(anchor), color, duration));
        }

        private void ChangeWind()
        {
            Context.Domain.Publish(new WindChangeRequested(WindDirection, WindSpeed, WindGust));
        }
    }
}
