// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo de la vida del juego (anexo D SP, 5.1). Reemplaza a <c>VitalsModel</c> y <c>SoldierLifecycleModel</c>:
    /// no resta vida ni decide muertes, publica lo que el juego ya decidió. Reglas:
    /// <list type="bullet">
    /// <item><see cref="DamageObserved"/> -> <see cref="DamageApplied"/> con los valores del juego (vida 0..1
    /// saneada). Una entidad que el modelo no conocía se registra al vuelo: el juego no avisa altas.</item>
    /// <item><see cref="DeathObserved"/> -> <see cref="EntityDied"/>, una sola vez por vida. Un daño letal no publica
    /// la muerte: la espera del juego.</item>
    /// <item>Soldados (Soldier, Enemy, Ally, Player): <see cref="SoldierStateChanged"/> Golpeado -> Vivo ante un daño
    /// que no mata y Cayendo -> Muerto -> Disolviendo -> Retirado al morir, con los tiempos del reloj del ámbito. No
    /// publica <c>EntityDespawned</c>: el juego es dueño de sus soldados.</item>
    /// <item>Orden invertido (la muerte antes que su daño): el daño letal que llega dentro de
    /// <c>LateDamageSeconds</c> se informa igual (para el marcador de impacto), sin segunda muerte.</item>
    /// <item>Un daño letal a una entidad muerta fuera de esa ventana se descarta (duplicado tardío).</item>
    /// <item>Reanimación: un daño que deja vida sobre una entidad muerta, o <see cref="SubObjectiveObserved"/>
    /// (<see cref="SubObjectiveKind.Revive"/>, completado) sobre ella, la vuelve a la vida (estado Vivo).</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte (<see cref="ResyncPolicy"/>): olvida todo sin publicar.</item>
    /// </list>
    /// </summary>
    public sealed class VitalsMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IScheduler _scheduler;
        private readonly IClock _clock;
        private readonly VitalsMirrorSettings _settings;
        private readonly Dictionary<EntityId, Entry> _entries = new Dictionary<EntityId, Entry>();
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private bool _disposed;

        public VitalsMirrorModel(IDomainBus domain, IScheduler scheduler, IClock clock, VitalsMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<DamageObserved>(OnDamageObserved));
            _subscriptions.Add(_domain.Subscribe<DeathObserved>(OnDeathObserved));
            _subscriptions.Add(_domain.Subscribe<SubObjectiveObserved>(OnSubObjectiveObserved));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public VitalsMirrorSettings Settings => _settings;

        /// <summary>Entidades vistas desde el último reinicio.</summary>
        public int Count => _entries.Count;

        /// <summary>true si el juego avisó su muerte y no volvió a la vida.</summary>
        public bool IsDead(EntityId id)
        {
            return _entries.TryGetValue(id, out Entry entry) && entry.Dead;
        }

        /// <summary>Estado de presentación de un soldado; false si no es un soldado conocido.</summary>
        public bool TryGetState(EntityId id, out SoldierState state)
        {
            if (_entries.TryGetValue(id, out Entry entry) && IsSoldierKind(entry.Kind))
            {
                state = entry.State;
                return true;
            }

            state = SoldierState.Gone;
            return false;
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

        /// <summary>Soldier, Enemy, Ally y Player tienen cadena de estados.</summary>
        public static bool IsSoldierKind(EntityKind kind)
        {
            return kind == EntityKind.Soldier || kind == EntityKind.Enemy || kind == EntityKind.Ally
                || kind == EntityKind.Player;
        }

        private Entry GetOrAdd(EntityId id, EntityKind kind)
        {
            if (!_entries.TryGetValue(id, out Entry entry))
            {
                entry = new Entry(kind);
                _entries.Add(id, entry);
            }
            else if (entry.Kind == EntityKind.Unknown && kind != EntityKind.Unknown)
            {
                entry.Kind = kind;
            }

            return entry;
        }

        private void OnDamageObserved(in DamageObserved observed)
        {
            if (observed.Target.IsNone || !(observed.Amount > 0f) || float.IsInfinity(observed.Amount))
            {
                return;
            }

            Entry entry = GetOrAdd(observed.Target, observed.TargetKind);
            float before = MirrorMath.Clamp01(observed.Health01Before, 1f);
            float after = MirrorMath.Clamp01(observed.Health01After, before);
            if (after > before)
            {
                after = before;   // un daño nunca sube la vida
            }

            if (entry.Dead)
            {
                bool lateLethal = !(after > 0f) && _clock.Time - entry.DeathTime <= _settings.LateDamageSeconds;
                if (lateLethal)
                {
                    if (!entry.LateDamageReported)
                    {
                        entry.LateDamageReported = true;
                        PublishDamage(observed, entry, before, after);
                    }

                    return;   // orden invertido: la muerte ya se publicó
                }

                if (!(after > 0f))
                {
                    return;   // daño letal a un muerto fuera de la ventana: duplicado tardío
                }

                Revive(observed.Target, entry);   // el juego dice que le queda vida: lo reanimaron
            }

            PublishDamage(observed, entry, before, after);
            entry.Position = observed.Point;
            entry.Direction = observed.Direction;
            entry.Cause = observed.Kind;

            if (after > 0f && IsSoldierKind(entry.Kind) && !_settings.SkipSoldierStates
                && (entry.State == SoldierState.Alive || entry.State == SoldierState.Hit))
            {
                EntityId id = observed.Target;
                entry.CancelPending();
                SetState(id, entry, SoldierState.Hit, _settings.HitSeconds);
                entry.Pending = _scheduler.After(_settings.HitSeconds, () => Advance(id, SoldierState.Hit));
            }
        }

        private void PublishDamage(in DamageObserved observed, Entry entry, float before, float after)
        {
            _domain.Publish(new DamageApplied(
                observed.Target, entry.Kind, observed.Amount, before, after, observed.Kind, observed.Point,
                observed.Direction));
        }

        private void OnDeathObserved(in DeathObserved observed)
        {
            if (observed.Id.IsNone)
            {
                return;
            }

            Entry entry = GetOrAdd(observed.Id, observed.Kind);
            if (entry.Dead)
            {
                return;   // el juego (o el puente) avisó dos veces
            }

            entry.Dead = true;
            entry.DeathTime = _clock.Time;
            entry.LateDamageReported = false;
            entry.Position = observed.Position;
            entry.Direction = observed.Direction;
            entry.Cause = observed.Cause;
            _domain.Publish(new EntityDied(observed.Id, entry.Kind, observed.Cause, observed.Position, observed.Direction));

            if (IsSoldierKind(entry.Kind) && !_settings.SkipSoldierStates)
            {
                EntityId id = observed.Id;
                entry.CancelPending();
                SetState(id, entry, SoldierState.Falling, _settings.FallSeconds);
                entry.Pending = _scheduler.After(_settings.FallSeconds, () => Advance(id, SoldierState.Falling));
            }
        }

        private void OnSubObjectiveObserved(in SubObjectiveObserved observed)
        {
            if (observed.Kind != SubObjectiveKind.Revive || observed.Stage != SubObjectiveStage.Completed)
            {
                return;
            }

            if (_entries.TryGetValue(observed.Subject, out Entry entry) && entry.Dead)
            {
                Revive(observed.Subject, entry);
            }
        }

        private void Revive(EntityId id, Entry entry)
        {
            entry.CancelPending();
            entry.Dead = false;
            entry.LateDamageReported = false;
            if (IsSoldierKind(entry.Kind) && !_settings.SkipSoldierStates)
            {
                SetState(id, entry, SoldierState.Alive, 0f);
            }
            else
            {
                entry.State = SoldierState.Alive;
            }
        }

        private void Advance(EntityId id, SoldierState expected)
        {
            if (_disposed || !_entries.TryGetValue(id, out Entry entry) || entry.State != expected)
            {
                return;
            }

            entry.Pending = null;
            switch (expected)
            {
                case SoldierState.Hit:
                    SetState(id, entry, SoldierState.Alive, 0f);
                    break;
                case SoldierState.Falling:
                    SetState(id, entry, SoldierState.Dead, _settings.BleedSeconds);
                    entry.Pending = _scheduler.After(_settings.BleedSeconds, () => Advance(id, SoldierState.Dead));
                    break;
                case SoldierState.Dead:
                    SetState(id, entry, SoldierState.Dissolving, _settings.DissolveSeconds);
                    entry.Pending = _scheduler.After(_settings.DissolveSeconds, () => Advance(id, SoldierState.Dissolving));
                    break;
                case SoldierState.Dissolving:
                    SetState(id, entry, SoldierState.Gone, 0f);
                    break;
            }
        }

        private void SetState(EntityId id, Entry entry, SoldierState state, float seconds)
        {
            entry.State = state;
            _domain.Publish(new SoldierStateChanged(id, state, seconds, entry.Position, entry.Direction, entry.Cause));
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
            foreach (KeyValuePair<EntityId, Entry> pair in _entries)
            {
                pair.Value.CancelPending();
            }

            _entries.Clear();
        }

        private sealed class Entry
        {
            public EntityKind Kind;
            public SoldierState State = SoldierState.Alive;
            public bool Dead;
            public bool LateDamageReported;
            public float DeathTime;
            public Vector3 Position;
            public Vector3 Direction;
            public DamageKind Cause;
            public IScheduledCall Pending;

            public Entry(EntityKind kind)
            {
                Kind = kind;
            }

            public void CancelPending()
            {
                if (Pending != null)
                {
                    Pending.Cancel();
                    Pending = null;
                }
            }
        }
    }
}
