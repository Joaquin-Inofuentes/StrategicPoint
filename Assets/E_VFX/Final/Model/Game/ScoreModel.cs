// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Mirror;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Puntaje para mostrar (anexo D SP, 5.3, P1); no afecta al juego. Reglas:
    /// <list type="bullet">
    /// <item><see cref="KillConfirmed"/>: suma sus <c>Points</c>; si llegan en 0, <c>KillPoints</c> (+
    /// <c>HeadshotBonus</c> en la cabeza).</item>
    /// <item><see cref="ObjectiveCompleted"/>: suma <c>ObjectivePoints</c>.</item>
    /// <item>Cada suma publica <see cref="ScoreChanged"/> con el total y lo sumado. El jugador es el asesino de la
    /// baja o el último <see cref="PlayerEntityChanged"/>.</item>
    /// <item>No hay duplicados que filtrar: los hechos que escucha ya llegan una vez por suceso.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: el puntaje sigue (salvo <c>ResetOnResync</c>, que lo vuelve a 0
    /// sin publicar).</item>
    /// </list>
    /// </summary>
    public sealed class ScoreModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly ScoreSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private EntityId _player;
        private bool _disposed;

        public ScoreModel(IDomainBus domain, ScoreSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<PlayerEntityChanged>(OnPlayerChanged));
            _subscriptions.Add(_domain.Subscribe<KillConfirmed>(OnKillConfirmed));
            _subscriptions.Add(_domain.Subscribe<ObjectiveCompleted>(OnObjectiveCompleted));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public ScoreSettings Settings => _settings;

        /// <summary>Puntaje total.</summary>
        public int Total { get; private set; }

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

        private void OnKillConfirmed(in KillConfirmed fact)
        {
            int points = fact.Points > 0
                ? fact.Points
                : _settings.KillPoints + (fact.Zone == HitZone.Head ? _settings.HeadshotBonus : 0);
            Add(fact.Killer.IsNone ? _player : fact.Killer, points);
        }

        private void OnObjectiveCompleted(in ObjectiveCompleted fact)
        {
            Add(_player, _settings.ObjectivePoints);
        }

        private void Add(EntityId player, int delta)
        {
            Total += delta;
            _domain.Publish(new ScoreChanged(player, Total, delta));
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (_settings.ResetOnResync && ResyncPolicy.IsHard(request.Reason))
            {
                Total = 0;
            }
        }
    }
}
