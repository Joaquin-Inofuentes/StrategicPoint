// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>
    /// Ajustes de <see cref="SignalSmokeModel"/>. Para valores iniciales usar <see cref="CreateDefault"/>. Un campo
    /// que llega en 0 (o negativo, o NaN) se reemplaza por su valor por defecto al construir el modelo.
    /// </summary>
    [Serializable]
    public struct SignalSmokeSettings
    {
        public const int DefaultMaxSimultaneous = 4;
        public const float DefaultDurationSeconds = 8f;
        public const float DefaultMaxDurationSeconds = 60f;

        [Tooltip("Bengalas encendidas a la vez. Si llega un pedido con el tope lleno, la más vieja se apaga para dejarle lugar.")]
        [Min(1)]
        public int MaxSimultaneous;

        [Tooltip("Duración (s) de una bengala cuyo pedido llega con duración 0 o negativa.")]
        [Min(0.1f)]
        public float DefaultDuration;

        [Tooltip("Duración máxima (s) de una bengala; los pedidos más largos se recortan.")]
        [Min(0.1f)]
        public float MaxDuration;

        /// <summary>Hasta 4 bengalas a la vez; duración por defecto 8 s; máximo 60 s.</summary>
        public static SignalSmokeSettings CreateDefault()
        {
            return new SignalSmokeSettings
            {
                MaxSimultaneous = DefaultMaxSimultaneous,
                DefaultDuration = DefaultDurationSeconds,
                MaxDuration = DefaultMaxDurationSeconds,
            };
        }

        /// <summary>Copia con los campos en 0, negativos o NaN reemplazados por el valor por defecto.</summary>
        public SignalSmokeSettings Resolved()
        {
            SignalSmokeSettings result = this;
            if (result.MaxSimultaneous < 1) { result.MaxSimultaneous = DefaultMaxSimultaneous; }
            if (!IsPositive(result.DefaultDuration)) { result.DefaultDuration = DefaultDurationSeconds; }
            if (!IsPositive(result.MaxDuration)) { result.MaxDuration = DefaultMaxDurationSeconds; }
            if (result.DefaultDuration > result.MaxDuration) { result.DefaultDuration = result.MaxDuration; }
            return result;
        }

        private static bool IsPositive(float value)
        {
            return value > 0f && !float.IsInfinity(value);
        }
    }

    /// <summary>
    /// Bengalas de humo de señal. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Cada <see cref="SignalFlareRequested"/> enciende una bengala (<see cref="SignalFlareStarted"/>, con id
    /// 1, 2, 3... que no se reutiliza) y agenda su apagado con el <see cref="IScheduler"/>
    /// (<see cref="SignalFlareEnded"/>) a los segundos pedidos.</item>
    /// <item>La duración es la del pedido; si llega 0 o negativa se usa <c>DefaultDuration</c>, y nunca pasa de
    /// <c>MaxDuration</c>. <see cref="SignalFlareStarted"/> informa la duración efectiva.</item>
    /// <item>Hay un tope de bengalas simultáneas (4 por defecto): con el tope lleno, la bengala más vieja se apaga
    /// (publica <see cref="SignalFlareEnded"/>, y no vuelve a hacerlo cuando le tocaba) y la nueva ocupa su lugar,
    /// así nunca hay más del tope y el último pedido siempre se ve.</item>
    /// </list>
    /// </summary>
    public sealed class SignalSmokeModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IScheduler _scheduler;
        private readonly SignalSmokeSettings _settings;
        private readonly List<Flare> _active = new List<Flare>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private int _nextId = 1;
        private bool _disposed;

        public SignalSmokeModel(IDomainBus domain, IScheduler scheduler, SignalSmokeSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<SignalFlareRequested>(OnRequested));
        }

        /// <summary>Ajustes efectivos (con los ceros ya reemplazados por los valores por defecto).</summary>
        public SignalSmokeSettings Settings => _settings;

        /// <summary>Bengalas encendidas ahora.</summary>
        public int ActiveCount => _active.Count;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            for (int i = 0; i < _active.Count; i++)
            {
                _active[i].Pending.Cancel();
            }

            _active.Clear();
        }

        private void OnRequested(in SignalFlareRequested request)
        {
            float duration = request.DurationSeconds > 0f && !float.IsInfinity(request.DurationSeconds)
                ? request.DurationSeconds
                : _settings.DefaultDuration;
            duration = Mathf.Min(duration, _settings.MaxDuration);

            if (_active.Count >= _settings.MaxSimultaneous)
            {
                Flare oldest = _active[0];
                oldest.Pending.Cancel();
                _active.RemoveAt(0);
                _domain.Publish(new SignalFlareEnded(oldest.Id));
            }

            int id = _nextId++;
            var flare = new Flare(id);
            _active.Add(flare);
            flare.Pending = _scheduler.After(duration, () => OnExpired(flare));
            _domain.Publish(new SignalFlareStarted(id, request.Position, request.Color, duration));
        }

        private void OnExpired(Flare flare)
        {
            if (!_active.Remove(flare))
            {
                return;
            }

            _domain.Publish(new SignalFlareEnded(flare.Id));
        }

        private sealed class Flare
        {
            public readonly int Id;
            public IScheduledCall Pending;

            public Flare(int id)
            {
                Id = id;
            }
        }
    }
}
