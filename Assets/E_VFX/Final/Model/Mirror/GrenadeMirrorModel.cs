// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo de las granadas de mano del juego (anexo D SP, 5.1). Reemplaza a <c>GrenadeModel</c>: no simula vuelo,
    /// mecha ni explosión (la explosión llega aparte, por <see cref="ExplosionObserved"/>). Reglas:
    /// <list type="bullet">
    /// <item><see cref="GrenadeStage.Thrown"/> -> <see cref="GrenadeFlightStarted"/>, una vez por granada
    /// (<c>GrenadeId</c> = valor de la identidad del puente).</item>
    /// <item><see cref="GrenadeStage.Bounced"/> -> <see cref="GrenadeBounced"/> (normal cero = arriba); dos rebotes
    /// a menos de <c>MinBounceSeconds</c> y <c>MinBounceDistance</c> son uno.</item>
    /// <item>Orden invertido: un rebote de una granada que no se vio lanzar publica primero el vuelo (desde el punto
    /// del rebote) y después el rebote; el lanzamiento que llega tarde se descarta.</item>
    /// <item>Rastreo de granadas (el <c>GrenadeTracker</c> del anexo D SP, 4, sin motor): la sonda puede mandar cada
    /// muestra de vuelo como <see cref="GrenadeStage.Thrown"/> con la velocidad actual; el primero inicia el vuelo y los
    /// siguientes son muestras. Si la velocidad vertical pasa de caer (más de <c>MinFallSpeed</c>) a no negativa, es
    /// un rebote en esa posición (salvo <c>SkipBounceInference</c>).</item>
    /// <item><see cref="GrenadeStage.Gone"/> la olvida; lo que llegue después de esa granada se descarta.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida todas sin publicar.</item>
    /// </list>
    /// </summary>
    public sealed class GrenadeMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly GrenadeMirrorSettings _settings;
        private readonly Dictionary<int, Track> _tracked = new Dictionary<int, Track>();
        private readonly List<int> _order = new List<int>();
        private readonly HashSet<int> _gone = new HashSet<int>();
        private readonly Queue<int> _goneOrder = new Queue<int>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public GrenadeMirrorModel(IDomainBus domain, IClock clock, GrenadeMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<GrenadeObserved>(OnGrenadeObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public GrenadeMirrorSettings Settings => _settings;

        /// <summary>Granadas en vuelo seguidas.</summary>
        public int TrackedCount => _tracked.Count;

        /// <summary>true si la granada está en vuelo según el juego.</summary>
        public bool IsTracked(int grenadeId)
        {
            return _tracked.ContainsKey(grenadeId);
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            Forget();
        }

        private void OnGrenadeObserved(in GrenadeObserved observed)
        {
            if (observed.GrenadeId.IsNone || !MirrorMath.IsFinite(observed.Position))
            {
                return;
            }

            int id = observed.GrenadeId.Value;
            if (_gone.Contains(id))
            {
                return;   // ya no está: lo que llega es tarde
            }

            switch (observed.Stage)
            {
                case GrenadeStage.Thrown:
                    if (!_tracked.TryGetValue(id, out Track sampled))
                    {
                        StartFlight(id, observed);
                    }
                    else
                    {
                        Sample(id, sampled, observed);
                    }

                    break;
                case GrenadeStage.Bounced:
                    Bounce(id, observed);
                    break;
                case GrenadeStage.Gone:
                    MarkGone(id);
                    break;
            }
        }

        private void StartFlight(int id, in GrenadeObserved observed)
        {
            while (_tracked.Count >= _settings.MaxTracked && _order.Count > 0)
            {
                _tracked.Remove(_order[0]);
                _order.RemoveAt(0);
            }

            _tracked.Add(id, new Track { LastVelocityY = SafeVerticalSpeed(observed.Velocity) });
            _order.Add(id);
            _domain.Publish(new GrenadeFlightStarted(
                id, observed.Position, MirrorMath.FiniteOrZero(observed.Velocity), MirrorMath.NonNegative(observed.FuseSeconds),
                observed.Kind));
        }

        private static float SafeVerticalSpeed(Vector3 velocity)
        {
            return MirrorMath.IsFinite(velocity.y) ? velocity.y : 0f;
        }

        private void Sample(int id, Track track, in GrenadeObserved observed)
        {
            float vy = SafeVerticalSpeed(observed.Velocity);
            bool bounced = !_settings.SkipBounceInference && track.LastVelocityY < -_settings.MinFallSpeed && vy >= 0f;
            track.LastVelocityY = vy;
            if (bounced)
            {
                Bounce(id, observed);
            }
        }

        private void Bounce(int id, in GrenadeObserved observed)
        {
            if (!_tracked.TryGetValue(id, out Track track))
            {
                if (_settings.IgnoreUnseenBounces)
                {
                    return;
                }

                StartFlight(id, observed);   // no se vio el lanzamiento: el vuelo empieza acá
                track = _tracked[id];
            }

            float now = _clock.Time;
            if (track.Bounced && now - track.LastBounceTime <= _settings.MinBounceSeconds
                && (track.LastBouncePoint - observed.Position).sqrMagnitude
                    <= _settings.MinBounceDistance * _settings.MinBounceDistance)
            {
                return;   // el mismo rebote, avisado dos veces
            }

            track.Bounced = true;
            track.LastBounceTime = now;
            track.LastBouncePoint = observed.Position;
            _domain.Publish(new GrenadeBounced(id, observed.Position, MirrorMath.NormalOrUp(observed.Normal)));
        }

        private void MarkGone(int id)
        {
            if (_tracked.Remove(id))
            {
                _order.Remove(id);
            }

            if (_gone.Add(id))
            {
                _goneOrder.Enqueue(id);
                while (_goneOrder.Count > _settings.MaxTracked * 4)
                {
                    _gone.Remove(_goneOrder.Dequeue());
                }
            }
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (ResyncPolicy.IsHard(request.Reason))
            {
                Forget();
            }
        }

        private void Forget()
        {
            _tracked.Clear();
            _order.Clear();
            _gone.Clear();
            _goneOrder.Clear();
        }

        private sealed class Track
        {
            public bool Bounced;
            public float LastVelocityY;
            public float LastBounceTime;
            public Vector3 LastBouncePoint;
        }
    }
}
