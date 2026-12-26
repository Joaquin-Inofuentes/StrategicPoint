// VFXFinal · WP-13B · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="WindModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct WindSettings
    {
        [Tooltip("Constante de tiempo (s) con la que dirección, velocidad y rafagosidad se acercan al último pedido.")]
        public float BlendSeconds;

        [Tooltip("Paso del paseo aleatorio de la ráfaga, en unidades 0..1 por segundo.")]
        public float GustStepPerSecond;

        [Tooltip("Constante de tiempo (s) del suavizado de la ráfaga: más alto, ráfagas más lentas.")]
        public float GustSmoothSeconds;

        [Tooltip("Cuánto suma una ráfaga plena a la velocidad (0,6 = hasta 60 % más).")]
        public float GustSpeedFactor;

        [Tooltip("Tope de publicaciones de WindChanged por segundo (nunca más de 4).")]
        public float MaxPublishesPerSecond;

        [Tooltip("Cambio mínimo (m/s en velocidad, 0..1 en ráfaga y dirección) para volver a publicar.")]
        public float ChangeEpsilon;

        [Tooltip("Dirección inicial (se normaliza; cero = +X).")]
        public Vector3 InitialDirection;

        [Tooltip("Velocidad inicial en m/s (0 = calma).")]
        public float InitialSpeed;

        public static WindSettings CreateDefault()
        {
            return new WindSettings
            {
                BlendSeconds = 1.5f,
                GustStepPerSecond = 1.2f,
                GustSmoothSeconds = 0.6f,
                GustSpeedFactor = 0.6f,
                MaxPublishesPerSecond = 4f,
                ChangeEpsilon = 0.01f,
                InitialDirection = new Vector3(1f, 0f, 0f),
                InitialSpeed = 0f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public WindSettings WithDefaults()
        {
            WindSettings d = CreateDefault();
            WindSettings s = this;
            if (!(s.BlendSeconds > 0f)) s.BlendSeconds = d.BlendSeconds;
            if (!(s.GustStepPerSecond > 0f)) s.GustStepPerSecond = d.GustStepPerSecond;
            if (!(s.GustSmoothSeconds > 0f)) s.GustSmoothSeconds = d.GustSmoothSeconds;
            if (!(s.GustSpeedFactor > 0f)) s.GustSpeedFactor = d.GustSpeedFactor;
            if (!(s.MaxPublishesPerSecond > 0f) || s.MaxPublishesPerSecond > 4f) s.MaxPublishesPerSecond = d.MaxPublishesPerSecond;
            if (!(s.ChangeEpsilon > 0f)) s.ChangeEpsilon = d.ChangeEpsilon;
            if (s.InitialDirection.sqrMagnitude < 1e-8f) s.InitialDirection = d.InitialDirection;
            if (!(s.InitialSpeed >= 0f)) s.InitialSpeed = 0f;
            return s;
        }
    }

    /// <summary>
    /// Viento del ámbito. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Dirección, velocidad y rafagosidad se mezclan de forma suave (exponencial, <c>BlendSeconds</c>) hacia el
    /// último <see cref="WindChangeRequested"/>.</item>
    /// <item>La ráfaga es un paseo aleatorio en 0..1 (con rebote en los bordes) suavizado, escalado por la
    /// rafagosidad; el azar sale sólo de <see cref="IRandom"/>.</item>
    /// <item>Publica <see cref="WindChanged"/> como máximo 4 veces por segundo, sólo si algo cambió más que
    /// <c>ChangeEpsilon</c> (la primera vez siempre).</item>
    /// </list>
    /// La velocidad publicada es la base mezclada por <c>1 + GustSpeedFactor * ráfaga</c>.
    /// </summary>
    public sealed class WindModel : IDisposable, ITickable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly IRandom _random;
        private readonly WindSettings _settings;
        private readonly ISubscription _subscription;
        private readonly float _minInterval;

        private Vector3 _direction;
        private float _speed;
        private float _gustiness;
        private Vector3 _targetDirection;
        private float _targetSpeed;
        private float _targetGustiness;
        private float _walk;
        private float _gust;

        private bool _publishedOnce;
        private float _sincePublish;
        private Vector3 _lastDirection;
        private float _lastSpeed;
        private float _lastGust;
        private bool _disposed;

        public WindModel(IDomainBus domain, IClock clock, IRandom random, WindSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _settings = settings.WithDefaults();
            _minInterval = 1f / _settings.MaxPublishesPerSecond;

            _direction = _settings.InitialDirection.normalized;
            _targetDirection = _direction;
            _speed = _settings.InitialSpeed;
            _targetSpeed = _speed;
            _walk = 0.5f;
            _gust = 0.5f;
            _subscription = _domain.Subscribe<WindChangeRequested>(OnWindChangeRequested);
        }

        /// <summary>Ajustes efectivos (con los valores por defecto aplicados).</summary>
        public WindSettings Settings => _settings;

        /// <summary>Dirección actual (normalizada).</summary>
        public Vector3 Direction => _direction;

        /// <summary>Velocidad actual en m/s, con la ráfaga incluida.</summary>
        public float Speed => _speed * (1f + _settings.GustSpeedFactor * Gust01);

        /// <summary>Ráfaga actual 0..1 (ya escalada por la rafagosidad).</summary>
        public float Gust01 => Mathf.Clamp01(_gust * _gustiness);

        /// <summary>Segundos del reloj del ámbito en la última publicación.</summary>
        public float LastPublishTime { get; private set; }

        public void Tick(float deltaTime)
        {
            if (_disposed || !(deltaTime > 0f))
            {
                return;
            }

            float k = 1f - Mathf.Exp(-deltaTime / _settings.BlendSeconds);
            _speed += (_targetSpeed - _speed) * k;
            _gustiness += (_targetGustiness - _gustiness) * k;
            Vector3 mixed = Vector3.Lerp(_direction, _targetDirection, k);
            _direction = mixed.sqrMagnitude < 1e-6f ? _targetDirection : mixed.normalized;

            // Paseo aleatorio con rebote en [0, 1], suavizado.
            _walk += _random.Range(-1f, 1f) * _settings.GustStepPerSecond * deltaTime;
            if (_walk < 0f) _walk = -_walk;
            if (_walk > 1f) _walk = 2f - _walk;
            _walk = Mathf.Clamp01(_walk);
            _gust += (_walk - _gust) * (1f - Mathf.Exp(-deltaTime / _settings.GustSmoothSeconds));

            _sincePublish += deltaTime;
            if (_publishedOnce && _sincePublish + 1e-5f < _minInterval)
            {
                return;
            }

            Vector3 direction = _direction;
            float speed = Speed;
            float gust = Gust01;
            float eps = _settings.ChangeEpsilon;
            bool changed = !_publishedOnce
                || Mathf.Abs(speed - _lastSpeed) >= eps
                || Mathf.Abs(gust - _lastGust) >= eps
                || (direction - _lastDirection).sqrMagnitude >= eps * eps;
            if (!changed)
            {
                return;
            }

            _publishedOnce = true;
            _sincePublish = 0f;
            _lastDirection = direction;
            _lastSpeed = speed;
            _lastGust = gust;
            LastPublishTime = _clock.Time;
            _domain.Publish(new WindChanged(direction, speed, gust));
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

        private void OnWindChangeRequested(in WindChangeRequested request)
        {
            Vector3 direction = request.Direction;
            if (direction.sqrMagnitude > 1e-8f)
            {
                _targetDirection = direction.normalized;
            }

            _targetSpeed = request.Speed > 0f ? request.Speed : 0f;
            _targetGustiness = Mathf.Clamp01(request.Gustiness01);
        }
    }
}
