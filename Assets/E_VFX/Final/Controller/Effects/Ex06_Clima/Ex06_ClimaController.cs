// VFXFinal · A7 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Ex06_ClimaController"/>. Los serializa el instalador; para valores iniciales
    /// usar <see cref="CreateDefault"/> (un struct en cero no es una configuración válida).
    /// </summary>
    [Serializable]
    public struct Ex06_ClimaControllerSettings
    {
        [Tooltip("Velocidad de viento (m/s) que da fuerza 1 en el PrecipitationCue (fuerza = saturate(velocidad / este valor)).")]
        [Min(0.1f)]
        public float MaxWindSpeed;

        [Tooltip("Cambio mínimo (intensidad, humedad, ceniza o viento) para volver a publicar un cue.")]
        [Min(0.001f)]
        public float MinChange;

        [Tooltip("Publicar también SurfaceWetnessCue (humedad y ceniza del terreno de la maqueta).")]
        public bool PublishWetness;

        /// <summary>Viento de 10 m/s = fuerza 1; cambio mínimo 0,01; con humedad.</summary>
        public static Ex06_ClimaControllerSettings CreateDefault()
        {
            return new Ex06_ClimaControllerSettings
            {
                MaxWindSpeed = 10f,
                MinChange = 0.01f,
                PublishWetness = true,
            };
        }

        /// <summary>Copia con los valores inválidos (0, negativos, NaN) reemplazados por los de <see cref="CreateDefault"/>.</summary>
        public Ex06_ClimaControllerSettings Resolved()
        {
            Ex06_ClimaControllerSettings d = CreateDefault();
            Ex06_ClimaControllerSettings s = this;
            if (!(s.MaxWindSpeed > 0f) || float.IsInfinity(s.MaxWindSpeed)) s.MaxWindSpeed = d.MaxWindSpeed;
            if (!(s.MinChange > 0f)) s.MinChange = d.MinChange;
            return s;
        }
    }

    /// <summary>
    /// EX-06 · Lluvia o ceniza. Traduce clima y viento en cues (ficha 29):
    /// <list type="bullet">
    /// <item><see cref="WeatherChanged"/> -> <see cref="PrecipitationCue"/> (tipo, intensidad y el último viento) cuando
    /// cambia el tipo o la intensidad en <c>MinChange</c> o más.</item>
    /// <item><see cref="WindChanged"/> -> reemite el <see cref="PrecipitationCue"/> con el viento nuevo (dirección por
    /// fuerza, fuerza = saturate(velocidad / MaxWindSpeed)) cuando el vector cambia en <c>MinChange</c> o más.</item>
    /// <item><see cref="WeatherChanged"/> -> <see cref="SurfaceWetnessCue"/> (humedad; ceniza = intensidad si el tema es
    /// City y cae ceniza; lluvia = intensidad si llueve), con la misma regla que SH-OP-02 (anexo A1): si los dos
    /// efectos comparten ámbito publican el mismo valor.</item>
    /// </list>
    /// Sólo guarda el último estado publicado (presentación).
    /// </summary>
    public sealed class Ex06_ClimaController : ControllerBase
    {
        private readonly Ex06_ClimaControllerSettings _settings;

        private bool _hasWeather;
        private LevelTheme _theme;
        private PrecipitationKind _kind;
        private float _intensity;
        private float _wetness;
        private Vector3 _wind;

        private bool _precipitationPublished;
        private PrecipitationKind _lastKind;
        private float _lastIntensity;
        private Vector3 _lastWind;

        private bool _wetnessPublished;
        private float _lastWetness;
        private float _lastAsh;
        private float _lastRain;

        public Ex06_ClimaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Ex06_ClimaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = settings.Resolved();
            On<WeatherChanged>(OnWeatherChanged);
            On<WindChanged>(OnWindChanged);
        }

        /// <summary>Ajustes efectivos.</summary>
        public Ex06_ClimaControllerSettings Settings => _settings;

        /// <summary>Viento listo para la precipitación (último recibido).</summary>
        public Vector3 Wind => _wind;

        /// <summary>Viento de la precipitación: dirección normalizada por fuerza (saturate(velocidad / máximo)), largo 0..1.</summary>
        public static Vector3 PrecipitationWind(Vector3 direction, float speed, float maxSpeed)
        {
            float max = maxSpeed > 0f ? maxSpeed : 10f;
            float strength = Mathf.Clamp01(speed / max);
            Vector3 dir = direction.sqrMagnitude > 1e-8f ? direction.normalized : Vector3.zero;
            return dir * strength;
        }

        /// <summary>Cobertura de ceniza del terreno: la intensidad si es la ciudad con ceniza; si no, 0 (anexo A1, SH-OP-02).</summary>
        public static float AshCover(LevelTheme theme, PrecipitationKind kind, float intensity01)
        {
            return theme == LevelTheme.City && kind == PrecipitationKind.Ash ? Mathf.Clamp01(intensity01) : 0f;
        }

        /// <summary>Intensidad de la lluvia: la intensidad si llueve; si no, 0.</summary>
        public static float RainIntensity(PrecipitationKind kind, float intensity01)
        {
            return kind == PrecipitationKind.Rain ? Mathf.Clamp01(intensity01) : 0f;
        }

        private void OnWeatherChanged(in WeatherChanged fact)
        {
            _hasWeather = true;
            _theme = fact.Theme;
            _kind = fact.Kind;
            _intensity = fact.Kind == PrecipitationKind.None ? 0f : Mathf.Clamp01(fact.Intensity01);
            _wetness = Mathf.Clamp01(fact.Wetness01);
            PublishPrecipitation();
            PublishWetness();
        }

        private void OnWindChanged(in WindChanged fact)
        {
            _wind = PrecipitationWind(fact.Direction, fact.Speed, _settings.MaxWindSpeed);
            if (_hasWeather)
            {
                PublishPrecipitation();
            }
        }

        private void PublishPrecipitation()
        {
            float eps = _settings.MinChange;
            bool changed = !_precipitationPublished
                || _kind != _lastKind
                || Mathf.Abs(_intensity - _lastIntensity) >= eps
                || (_intensity == 0f && _lastIntensity != 0f)
                || (_wind - _lastWind).magnitude >= eps;
            if (!changed)
            {
                return;
            }

            _precipitationPublished = true;
            _lastKind = _kind;
            _lastIntensity = _intensity;
            _lastWind = _wind;
            Cues.Publish(new PrecipitationCue(_kind, _intensity, _wind));
        }

        private void PublishWetness()
        {
            if (!_settings.PublishWetness)
            {
                return;
            }

            float ash = AshCover(_theme, _kind, _intensity);
            float rain = RainIntensity(_kind, _intensity);
            float eps = _settings.MinChange;
            bool changed = !_wetnessPublished
                || Mathf.Abs(_wetness - _lastWetness) >= eps
                || Mathf.Abs(ash - _lastAsh) >= eps
                || Mathf.Abs(rain - _lastRain) >= eps
                || ((_wetness == 0f || _wetness == 1f) && _wetness != _lastWetness);
            if (!changed)
            {
                return;
            }

            _wetnessPublished = true;
            _lastWetness = _wetness;
            _lastAsh = ash;
            _lastRain = rain;
            Cues.Publish(new SurfaceWetnessCue(_wetness, ash, rain));
        }

        protected override void OnDispose()
        {
            _hasWeather = false;
            _precipitationPublished = false;
            _wetnessPublished = false;
        }
    }
}
