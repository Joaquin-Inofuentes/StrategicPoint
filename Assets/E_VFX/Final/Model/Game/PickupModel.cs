// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Objetos levantados, sin contar dos veces (anexo D SP, 5.3; LG-07). Reglas:
    /// <list type="bullet">
    /// <item><see cref="PickupCollected"/> -> <see cref="ItemPickedUp"/>; cantidad 0 o negativa cuenta como 1.</item>
    /// <item>El mismo tipo levantado por el mismo soldado a menos de <c>DedupeDistance</c> y <c>DedupeSeconds</c> es
    /// el mismo objeto (el juego avisa el arma por evento y la sonda la ve desaparecer).</item>
    /// <item>Sin quien lo levantó, o una posición no finita: se descarta. Si se sabe quién es el jugador, sólo cuenta lo
    /// suyo (salvo <c>IncludeOtherCollectors</c>); si todavía no se sabe, cuenta todo.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida la memoria de duplicados.</item>
    /// </list>
    /// </summary>
    public sealed class PickupModel : IDisposable
    {
        private const int Memory = 8;

        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly PickupSettings _settings;
        private readonly Recent[] _recent = new Recent[Memory];
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private EntityId _player;
        private int _next;
        private bool _disposed;

        public PickupModel(IDomainBus domain, IClock clock, PickupSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<PlayerEntityChanged>(OnPlayerChanged));
            _subscriptions.Add(_domain.Subscribe<PickupCollected>(OnPickupCollected));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public PickupSettings Settings => _settings;

        /// <summary>Levantados publicados.</summary>
        public int PublishedCount { get; private set; }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        private void OnPlayerChanged(in PlayerEntityChanged command)
        {
            _player = command.Current;
        }

        private void OnPickupCollected(in PickupCollected command)
        {
            if (command.Collector.IsNone || !MirrorMath.IsFinite(command.Position))
            {
                return;
            }

            if (!_settings.IncludeOtherCollectors && !_player.IsNone && command.Collector != _player)
            {
                return;
            }

            float now = _clock.Time;
            float maxSq = _settings.DedupeDistance * _settings.DedupeDistance;
            for (int i = 0; i < Memory; i++)
            {
                Recent recent = _recent[i];
                if (recent.Used && recent.Collector == command.Collector && recent.Kind == command.Kind
                    && now - recent.Time <= _settings.DedupeSeconds && (recent.Position - command.Position).sqrMagnitude <= maxSq)
                {
                    return;
                }
            }

            _recent[_next] = new Recent(true, command.Collector, command.Kind, command.Position, now);
            _next = (_next + 1) % Memory;
            PublishedCount++;
            _domain.Publish(new ItemPickedUp(command.Collector, command.Kind, Math.Max(1, command.Amount), command.Position));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (!ResyncPolicy.IsHard(request.Reason))
            {
                return;
            }

            for (int i = 0; i < Memory; i++)
            {
                _recent[i] = default;
            }

            _next = 0;
        }

        private readonly struct Recent
        {
            public readonly bool Used;
            public readonly EntityId Collector;
            public readonly PickupKind Kind;
            public readonly Vector3 Position;
            public readonly float Time;

            public Recent(bool used, EntityId collector, PickupKind kind, Vector3 position, float time)
            {
                Used = used;
                Collector = collector;
                Kind = kind;
                Position = position;
                Time = time;
            }
        }
    }
}
