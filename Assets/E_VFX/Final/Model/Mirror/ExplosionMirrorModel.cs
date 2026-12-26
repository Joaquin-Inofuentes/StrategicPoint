// VFXFinal · WP-11 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo de las explosiones del juego (anexo D SP, 5.1). Reemplaza a <c>ExplosionModel</c>: no calcula daño ni
    /// alcance. Reglas:
    /// <list type="bullet">
    /// <item><see cref="ExplosionObserved"/> -> <see cref="ExplosionOccurred"/> con radio, fuerza y normal saneados
    /// (radio por defecto si falta, fuerza 0..1 con NaN = 1, normal cero = arriba). Una posición no finita se
    /// descarta.</item>
    /// <item>Respaldo del <c>ExplosionDeduper</c> del puente: dos avisos del mismo origen a menos de
    /// <c>DedupeDistance</c> y <c>DedupeSeconds</c> publican una sola vez.</item>
    /// <item><c>Source</c>, <c>Instigator</c> y <c>Emitter</c> no viajan en el hecho v1; los logros leen el comando.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida la memoria de duplicados.</item>
    /// </list>
    /// </summary>
    public sealed class ExplosionMirrorModel : IDisposable
    {
        private const int Memory = 8;

        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly ExplosionMirrorSettings _settings;
        private readonly Recent[] _recent = new Recent[Memory];
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private int _next;
        private bool _disposed;

        public ExplosionMirrorModel(IDomainBus domain, IClock clock, ExplosionMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();
            Forget();

            _subscriptions.Add(_domain.Subscribe<ExplosionObserved>(OnExplosionObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public ExplosionMirrorSettings Settings => _settings;

        /// <summary>Explosiones publicadas desde que existe el modelo.</summary>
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

        private void OnExplosionObserved(in ExplosionObserved observed)
        {
            if (!MirrorMath.IsFinite(observed.Position))
            {
                return;
            }

            float now = _clock.Time;
            if (IsDuplicate(observed.Source, observed.Position, now))
            {
                return;
            }

            _recent[_next] = new Recent(true, observed.Source, observed.Position, now);
            _next = (_next + 1) % Memory;

            float radius = MirrorMath.PositiveOr(observed.Radius, _settings.DefaultRadius);
            float power = MirrorMath.Clamp01(observed.Power01, 1f);
            Vector3 normal = MirrorMath.NormalOrUp(observed.Normal);
            PublishedCount++;
            _domain.Publish(new ExplosionOccurred(observed.Kind, observed.Position, normal, radius, power, observed.Surface));
        }

        private bool IsDuplicate(ExplosionSource source, Vector3 position, float now)
        {
            float maxSq = _settings.DedupeDistance * _settings.DedupeDistance;
            for (int i = 0; i < Memory; i++)
            {
                Recent recent = _recent[i];
                if (recent.Used && recent.Source == source && now - recent.Time <= _settings.DedupeSeconds
                    && now >= recent.Time && (recent.Position - position).sqrMagnitude <= maxSq)
                {
                    return true;
                }
            }

            return false;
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
            for (int i = 0; i < Memory; i++)
            {
                _recent[i] = default;
            }

            _next = 0;
        }

        private readonly struct Recent
        {
            public readonly bool Used;
            public readonly ExplosionSource Source;
            public readonly Vector3 Position;
            public readonly float Time;

            public Recent(bool used, ExplosionSource source, Vector3 position, float time)
            {
                Used = used;
                Source = source;
                Position = position;
                Time = time;
            }
        }
    }
}
