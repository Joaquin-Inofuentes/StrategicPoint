// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// SH-OP-02 · Terreno de bosque. Traduce el clima vigente a <see cref="SurfaceWetnessCue"/>:
    /// <list type="bullet">
    /// <item>humedad = la humedad acumulada del suelo que publica el modelo;</item>
    /// <item>ceniza = intensidad, sólo si el tema es City y la precipitación es Ash (en el bosque la ceniza no cubre el
    /// suelo);</item>
    /// <item>lluvia = intensidad si la precipitación es Rain, si no 0.</item>
    /// </list>
    /// No repite un cue idéntico al anterior (el modelo ya publica sólo cuando algo cambia).
    /// </summary>
    public sealed class ShOp02_TerrenoBosqueController : ControllerBase
    {
        private bool _hasLast;
        private float _lastWetness;
        private float _lastAsh;
        private float _lastRain;

        public ShOp02_TerrenoBosqueController(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
            : base(domain, cues, clock, log)
        {
            On<WeatherChanged>(OnWeatherChanged);
        }

        /// <summary>Ceniza que corresponde a un clima (0 salvo City + Ash).</summary>
        public static float AshFor(LevelTheme theme, PrecipitationKind kind, float intensity01)
        {
            return theme == LevelTheme.City && kind == PrecipitationKind.Ash ? Mathf.Clamp01(intensity01) : 0f;
        }

        /// <summary>Lluvia que corresponde a un clima (0 salvo Rain).</summary>
        public static float RainFor(PrecipitationKind kind, float intensity01)
        {
            return kind == PrecipitationKind.Rain ? Mathf.Clamp01(intensity01) : 0f;
        }

        private void OnWeatherChanged(in WeatherChanged fact)
        {
            float wetness = Mathf.Clamp01(fact.Wetness01);
            float ash = AshFor(fact.Theme, fact.Kind, fact.Intensity01);
            float rain = RainFor(fact.Kind, fact.Intensity01);
            if (_hasLast && wetness == _lastWetness && ash == _lastAsh && rain == _lastRain)
            {
                return;
            }

            _hasLast = true;
            _lastWetness = wetness;
            _lastAsh = ash;
            _lastRain = rain;
            Cues.Publish(new SurfaceWetnessCue(wetness, ash, rain));
        }
    }
}
