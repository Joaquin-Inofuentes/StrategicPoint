// VFXFinal · WP-13B · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="WeatherModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct WeatherSettings
    {
        [Tooltip("Tema con el que arranca el ámbito.")]
        public LevelTheme InitialTheme;

        [Tooltip("Precipitación con la que arranca el ámbito.")]
        public PrecipitationKind InitialKind;

        [Tooltip("Intensidad inicial de la precipitación (0..1).")]
        [Range(0f, 1f)]
        public float InitialIntensity01;

        [Tooltip("Cuánto se moja por segundo con lluvia de intensidad 1 (la humedad integra la lluvia).")]
        public float WetRatePerSecond;

        [Tooltip("Cuánto se seca por segundo sin lluvia (con lluvia parcial, en proporción a lo que falta).")]
        public float DryRatePerSecond;

        [Tooltip("Cambio mínimo de intensidad o de humedad para volver a publicar WeatherChanged.")]
        public float ChangeEpsilon;

        public static WeatherSettings CreateDefault()
        {
            return new WeatherSettings
            {
                InitialTheme = LevelTheme.Forest,
                InitialKind = PrecipitationKind.None,
                InitialIntensity01 = 0f,
                WetRatePerSecond = 0.35f,
                DryRatePerSecond = 0.08f,
                ChangeEpsilon = 0.01f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public WeatherSettings WithDefaults()
        {
            WeatherSettings d = CreateDefault();
            WeatherSettings s = this;
            if (!(s.WetRatePerSecond > 0f)) s.WetRatePerSecond = d.WetRatePerSecond;
            if (!(s.DryRatePerSecond > 0f)) s.DryRatePerSecond = d.DryRatePerSecond;
            if (!(s.ChangeEpsilon > 0f)) s.ChangeEpsilon = d.ChangeEpsilon;
            s.InitialIntensity01 = Mathf.Clamp01(s.InitialIntensity01);
            if (s.InitialKind == PrecipitationKind.None) s.InitialIntensity01 = 0f;
            return s;
        }
    }

    /// <summary>
    /// Clima del ámbito. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Cada <see cref="WeatherChangeRequested"/> se mezcla en sus <c>BlendSeconds</c> (0 = inmediato).
    /// Con la misma precipitación, la intensidad va lineal del valor actual al pedido. Si cambia la precipitación,
    /// la actual baja a 0 en la primera mitad y la nueva sube en la segunda (en el medio cambian tipo y tema);
    /// desde "sin precipitación" sube directo, y hacia "sin precipitación" baja en todo el tramo.</item>
    /// <item>El tema cambia en el mismo momento que el tipo (con el mismo tipo, a la mitad de la mezcla).</item>
    /// <item>La humedad integra la lluvia: <c>dW = (lluvia * WetRate - (1 - lluvia) * DryRate) * dt</c>, en 0..1;
    /// sin lluvia se seca sola. La ceniza no moja.</item>
    /// <item>Publica <see cref="WeatherChanged"/> en el primer Tick y cuando algo cambia más que <c>ChangeEpsilon</c>
    /// (o cambia el tipo o el tema, o llega al valor final de la mezcla, o la humedad toca 0 o 1).</item>
    /// </list>
    /// </summary>
    public sealed class WeatherModel : IDisposable, ITickable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly WeatherSettings _settings;
        private readonly ISubscription _subscription;

        private LevelTheme _theme;
        private PrecipitationKind _kind;
        private float _intensity;
        private float _wetness;

        private bool _blending;
        private float _blendStart;
        private float _blendSeconds;
        private float _switchFraction;
        private LevelTheme _fromTheme;
        private PrecipitationKind _fromKind;
        private float _fromIntensity;
        private LevelTheme _toTheme;
        private PrecipitationKind _toKind;
        private float _toIntensity;

        private bool _publishedOnce;
        private LevelTheme _lastTheme;
        private PrecipitationKind _lastKind;
        private float _lastIntensity;
        private float _lastWetness;
        private bool _disposed;

        public WeatherModel(IDomainBus domain, IClock clock, WeatherSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.WithDefaults();
            _theme = _settings.InitialTheme;
            _kind = _settings.InitialKind;
            _intensity = _settings.InitialIntensity01;
            _subscription = _domain.Subscribe<WeatherChangeRequested>(OnWeatherChangeRequested);
        }

        public WeatherSettings Settings => _settings;

        public LevelTheme Theme => _theme;

        public PrecipitationKind Kind => _kind;

        public float Intensity01 => _intensity;

        public float Wetness01 => _wetness;

        public void Tick(float deltaTime)
        {
            if (_disposed)
            {
                return;
            }

            if (_blending)
            {
                UpdateBlend();
            }

            if (deltaTime > 0f)
            {
                float rain = _kind == PrecipitationKind.Rain ? _intensity : 0f;
                float rate = rain * _settings.WetRatePerSecond - (1f - rain) * _settings.DryRatePerSecond;
                _wetness = Mathf.Clamp01(_wetness + rate * deltaTime);
            }

            PublishIfChanged();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscription.Dispose();
        }

        private void OnWeatherChangeRequested(in WeatherChangeRequested request)
        {
            _fromTheme = _theme;
            _fromKind = _kind;
            _fromIntensity = _intensity;
            _toTheme = request.Theme;
            _toKind = request.Kind;
            _toIntensity = request.Kind == PrecipitationKind.None ? 0f : Mathf.Clamp01(request.Intensity01);

            if (_fromKind == _toKind)
            {
                _switchFraction = 0.5f;
            }
            else if (_fromKind == PrecipitationKind.None || _fromIntensity <= 1e-4f)
            {
                _switchFraction = 0f;
            }
            else if (_toKind == PrecipitationKind.None)
            {
                _switchFraction = 1f;
            }
            else
            {
                _switchFraction = 0.5f;
            }

            _blendStart = _clock.Time;
            _blendSeconds = request.BlendSeconds > 0f ? request.BlendSeconds : 0f;
            _blending = true;
            UpdateBlend();
        }

        private void UpdateBlend()
        {
            float t = _blendSeconds > 0f ? Mathf.Clamp01((_clock.Time - _blendStart) / _blendSeconds) : 1f;
            bool switched = t >= _switchFraction;
            _theme = switched ? _toTheme : _fromTheme;

            if (_fromKind == _toKind)
            {
                _kind = _toKind;
                _intensity = Mathf.Lerp(_fromIntensity, _toIntensity, t);
            }
            else if (!switched)
            {
                _kind = _fromKind;
                _intensity = _switchFraction > 0f ? _fromIntensity * (1f - t / _switchFraction) : 0f;
            }
            else
            {
                // Hacia "sin precipitación" el tipo cambia recién al final, con intensidad 0.
                _kind = _toKind;
                _intensity = _switchFraction < 1f ? _toIntensity * ((t - _switchFraction) / (1f - _switchFraction)) : 0f;
            }

            if (t >= 1f)
            {
                _theme = _toTheme;
                _kind = _toKind;
                _intensity = _toIntensity;
                _blending = false;
            }
        }

        private void PublishIfChanged()
        {
            float eps = _settings.ChangeEpsilon;
            bool changed = !_publishedOnce
                || _theme != _lastTheme
                || _kind != _lastKind
                || Mathf.Abs(_intensity - _lastIntensity) >= eps
                || Mathf.Abs(_wetness - _lastWetness) >= eps
                || (!_blending && _intensity != _lastIntensity)
                || ((_wetness == 0f || _wetness == 1f) && _wetness != _lastWetness);
            if (!changed)
            {
                return;
            }

            _publishedOnce = true;
            _lastTheme = _theme;
            _lastKind = _kind;
            _lastIntensity = _intensity;
            _lastWetness = _wetness;
            _domain.Publish(new WeatherChanged(_theme, _kind, _intensity, _wetness));
        }
    }
}
