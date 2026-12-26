// VFXFinal · A5 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="Pp02_AtmosferaGuerraController"/> (los serializa el instalador). Para valores
    /// iniciales usar <see cref="CreateDefault"/>. Las densidades base por tema la ficha las pone en la ViewConfig, pero
    /// las decide el controller (la vista no ve al controller): por eso viven acá.
    /// </summary>
    [Serializable]
    public struct Pp02_AtmosferaGuerraControllerSettings
    {
        [Tooltip("Densidad base de la niebla en el bosque (0..1).")]
        [Range(0f, 1f)]
        public float ForestDensity;

        [Tooltip("Densidad base de la niebla en la ciudad (0..1).")]
        [Range(0f, 1f)]
        public float CityDensity;

        [Tooltip("Densidad que suma la precipitación de intensidad 1 (lluvia o ceniza).")]
        [Range(0f, 1f)]
        public float PrecipitationDensity;

        [Tooltip("Polvo por unidad de potencia de una explosión (pico = potencia x este valor).")]
        [Range(0f, 1f)]
        public float DustPerPower;

        [Tooltip("Densidad que suma cada área de fuego activa.")]
        [Range(0f, 1f)]
        public float FireDensityBoost;

        [Tooltip("Segundos en que la vista mezcla tema y densidad hacia los valores nuevos.")]
        [Min(0f)]
        public float BlendSeconds;

        [Tooltip("Cambio mínimo de densidad para volver a publicar un cue de clima.")]
        [Range(0f, 0.2f)]
        public float MinChange;

        /// <summary>Bosque 0,55, ciudad 0,5, precipitación +0,3, polvo 0,4 x potencia, fuego +0,1, mezcla 2 s.</summary>
        public static Pp02_AtmosferaGuerraControllerSettings CreateDefault()
        {
            return new Pp02_AtmosferaGuerraControllerSettings
            {
                ForestDensity = 0.55f,
                CityDensity = 0.5f,
                PrecipitationDensity = 0.3f,
                DustPerPower = 0.4f,
                FireDensityBoost = 0.1f,
                BlendSeconds = 2f,
                MinChange = 0.01f,
            };
        }
    }

    /// <summary>
    /// PP-02 · Humo, polvo y niebla de guerra. Traduce clima, explosiones y fuego en <see cref="AtmosphereCue"/>:
    /// <list type="bullet">
    /// <item><see cref="WeatherChanged"/>: tema + densidad base del tema + precipitación x <c>PrecipitationDensity</c>
    /// (+ áreas de fuego activas). Se publica si cambió el tema o la densidad cambió <c>MinChange</c> o más.</item>
    /// <item><see cref="ExplosionOccurred"/>: pico de polvo = potencia x <c>DustPerPower</c> (con el clima vigente);
    /// la vista lo hace decaer.</item>
    /// <item><see cref="FireAreaStarted"/> / <see cref="FireAreaEnded"/>: suben o bajan la densidad un poco.</item>
    /// </list>
    /// Sin clima recibido todavía, la densidad es 0 (sólo el polvo de las explosiones).
    /// </summary>
    public sealed class Pp02_AtmosferaGuerraController : ControllerBase
    {
        private readonly Pp02_AtmosferaGuerraControllerSettings _settings;
        private bool _hasWeather;
        private LevelTheme _theme;
        private float _precipitation;
        private int _activeFires;
        private bool _hasPublished;
        private LevelTheme _lastTheme;
        private float _lastDensity;

        public Pp02_AtmosferaGuerraController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, Pp02_AtmosferaGuerraControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _settings = Resolve(settings, log);
            On<WeatherChanged>(OnWeather);
            On<ExplosionOccurred>(OnExplosion);
            On<FireAreaStarted>(OnFireStarted);
            On<FireAreaEnded>(OnFireEnded);
        }

        public Pp02_AtmosferaGuerraControllerSettings Settings => _settings;

        /// <summary>Densidad que publicaría ahora (0..1).</summary>
        public float CurrentDensity
        {
            get
            {
                float density = _hasWeather
                    ? BaseDensity(_theme) + _precipitation * _settings.PrecipitationDensity
                    : 0f;
                density += _activeFires * _settings.FireDensityBoost;
                return Mathf.Clamp01(density);
            }
        }

        private void OnWeather(in WeatherChanged fact)
        {
            _hasWeather = true;
            _theme = fact.Theme;
            _precipitation = fact.Kind == PrecipitationKind.None ? 0f : Mathf.Clamp01(fact.Intensity01);
            PublishClimate();
        }

        private void OnExplosion(in ExplosionOccurred fact)
        {
            float dust = Mathf.Clamp01(fact.Power01 * _settings.DustPerPower);
            if (dust < _settings.MinChange)
            {
                return;
            }

            Publish(new AtmosphereCue(_theme, CurrentDensity, dust, _settings.BlendSeconds));
        }

        private void OnFireStarted(in FireAreaStarted fact)
        {
            _activeFires++;
            PublishClimate();
        }

        private void OnFireEnded(in FireAreaEnded fact)
        {
            if (_activeFires > 0)
            {
                _activeFires--;
            }

            PublishClimate();
        }

        private void PublishClimate()
        {
            float density = CurrentDensity;
            if (_hasPublished && _lastTheme == _theme && Mathf.Abs(density - _lastDensity) < _settings.MinChange)
            {
                return;
            }

            Publish(new AtmosphereCue(_theme, density, 0f, _settings.BlendSeconds));
        }

        private void Publish(AtmosphereCue cue)
        {
            _hasPublished = true;
            _lastTheme = cue.Theme;
            _lastDensity = cue.Density01;
            Cues.Publish(in cue);
        }

        private float BaseDensity(LevelTheme theme)
        {
            return theme == LevelTheme.City ? _settings.CityDensity : _settings.ForestDensity;
        }

        private static Pp02_AtmosferaGuerraControllerSettings Resolve(Pp02_AtmosferaGuerraControllerSettings settings, ILog log)
        {
            Pp02_AtmosferaGuerraControllerSettings result = settings;
            bool allZero = settings.ForestDensity <= 0f && settings.CityDensity <= 0f && settings.DustPerPower <= 0f
                && settings.BlendSeconds <= 0f;
            if (allZero)
            {
                log.Warn("Pp02_AtmosferaGuerraController: ajustes sin inicializar; se usan los valores por defecto. Inicializar con CreateDefault().");
                return Pp02_AtmosferaGuerraControllerSettings.CreateDefault();
            }

            result.ForestDensity = Clamp01OrZero(result.ForestDensity);
            result.CityDensity = Clamp01OrZero(result.CityDensity);
            result.PrecipitationDensity = Clamp01OrZero(result.PrecipitationDensity);
            result.DustPerPower = Clamp01OrZero(result.DustPerPower);
            result.FireDensityBoost = Clamp01OrZero(result.FireDensityBoost);
            result.BlendSeconds = result.BlendSeconds > 0f && !float.IsInfinity(result.BlendSeconds) ? result.BlendSeconds : 0f;
            result.MinChange = Clamp01OrZero(result.MinChange);
            return result;
        }

        private static float Clamp01OrZero(float value)
        {
            return value > 0f ? (value < 1f ? value : 1f) : 0f;
        }
    }
}
