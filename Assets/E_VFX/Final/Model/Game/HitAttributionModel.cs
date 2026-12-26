// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model.Mirror;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model.Game
{
    /// <summary>
    /// Atribución de golpes y bajas al jugador (anexo D SP, 5.3), sólo para presentación (LG-01, LG-02, LG-03).
    /// Reglas:
    /// <list type="bullet">
    /// <item>"El jugador" es el soldado del último <see cref="PlayerEntityChanged"/>; sin él no se confirma nada.</item>
    /// <item>La zona llega antes que el daño (<see cref="HitZoneResolved"/>, hallazgo de S01): se guarda por blanco y
    /// la consume el <see cref="DamageApplied"/> de ese blanco dentro de <c>ZoneWindowSeconds</c>. Sólo el daño de
    /// bala puede ser en la cabeza; sin zona, cuerpo.</item>
    /// <item>El atacante sale del comando del mismo golpe (<see cref="DamageObserved"/> en el juego,
    /// <see cref="DamageRequested"/> en el showcase), si no del tirador de la zona.</item>
    /// <item><see cref="HitConfirmed"/>: daño del jugador sobre un soldado enemigo (Enemy o Soldier; Ally sólo con
    /// <c>CountAllies</c>; nunca sobre sí mismo). Letal si la vida quedó en 0.</item>
    /// <item><see cref="KillConfirmed"/>: con <see cref="EntityDied"/> de un soldado contado cuyo asesino es el
    /// jugador (el de <see cref="DeathObserved"/>, o el autor del último golpe dentro de <c>KillWindowSeconds</c>).
    /// Cabeza si la muerte lo dice o el golpe final lo fue. Una sola baja por vida (un daño que deja vida a un muerto
    /// lo reanima).</item>
    /// <item>Distancia: la de la zona; si no, la del tirador al punto con <see cref="IEntityLocator"/> (opcional).
    /// Puntos: 0 salvo <c>AwardPoints</c>.</item>
    /// <item><see cref="WorldResyncRequested"/> fuerte: olvida todo menos quién es el jugador.</item>
    /// </list>
    /// </summary>
    public sealed class HitAttributionModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly IEntityLocator _locator;
        private readonly HitAttributionSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private readonly Dictionary<EntityId, PendingZone> _zones = new Dictionary<EntityId, PendingZone>();
        private readonly Dictionary<EntityId, Stamp> _attackers = new Dictionary<EntityId, Stamp>();
        private readonly Dictionary<EntityId, DeathInfo> _deaths = new Dictionary<EntityId, DeathInfo>();
        private readonly Dictionary<EntityId, LastHit> _lastHits = new Dictionary<EntityId, LastHit>();
        private readonly HashSet<EntityId> _killed = new HashSet<EntityId>();
        private EntityId _player;
        private bool _disposed;

        /// <param name="locator">Opcional: sin él, la distancia sólo sale de <see cref="HitZoneResolved"/>.</param>
        public HitAttributionModel(IDomainBus domain, IClock clock, IEntityLocator locator, HitAttributionSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _locator = locator;
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<PlayerEntityChanged>(OnPlayerChanged));
            _subscriptions.Add(_domain.Subscribe<HitZoneResolved>(OnHitZoneResolved));
            _subscriptions.Add(_domain.Subscribe<DamageObserved>(OnDamageObserved));
            _subscriptions.Add(_domain.Subscribe<DamageRequested>(OnDamageRequested));
            _subscriptions.Add(_domain.Subscribe<DeathObserved>(OnDeathObserved));
            _subscriptions.Add(_domain.Subscribe<DamageApplied>(OnDamageApplied));
            _subscriptions.Add(_domain.Subscribe<EntityDied>(OnEntityDied));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public HitAttributionSettings Settings => _settings;

        /// <summary>Soldado del jugador (None si todavía no se sabe).</summary>
        public EntityId Player => _player;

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

        private bool IsPlayer(EntityId id)
        {
            return !id.IsNone && id == _player;
        }

        private bool IsCounted(EntityKind kind)
        {
            return kind == EntityKind.Enemy || kind == EntityKind.Soldier || (_settings.CountAllies && kind == EntityKind.Ally);
        }

        private bool IsFresh(float time, float window)
        {
            return _clock.Time - time <= window;
        }

        private void OnPlayerChanged(in PlayerEntityChanged command)
        {
            _player = command.Current;
        }

        private void OnHitZoneResolved(in HitZoneResolved command)
        {
            if (command.Target.IsNone)
            {
                return;
            }

            _zones[command.Target] = new PendingZone(command.Shooter, command.Zone, command.Distance, _clock.Time);
        }

        private void OnDamageObserved(in DamageObserved command)
        {
            if (!command.Target.IsNone && !command.Attacker.IsNone)
            {
                _attackers[command.Target] = new Stamp(command.Attacker, _clock.Time);
            }
        }

        private void OnDamageRequested(in DamageRequested command)
        {
            if (!command.Target.IsNone && !command.Instigator.IsNone)
            {
                _attackers[command.Target] = new Stamp(command.Instigator, _clock.Time);
            }
        }

        private void OnDeathObserved(in DeathObserved command)
        {
            if (!command.Id.IsNone)
            {
                _deaths[command.Id] = new DeathInfo(command.Killer, command.Headshot, _clock.Time);
            }
        }

        private void OnDamageApplied(in DamageApplied fact)
        {
            EntityId target = fact.Target;
            bool hasZone = _zones.TryGetValue(target, out PendingZone zone);
            if (hasZone)
            {
                _zones.Remove(target);
                hasZone = IsFresh(zone.Time, _settings.ZoneWindowSeconds);
            }

            EntityId shooter = EntityId.None;
            if (_attackers.TryGetValue(target, out Stamp attacker) && IsFresh(attacker.Time, _settings.AttackerWindowSeconds))
            {
                shooter = attacker.Id;
            }
            else if (hasZone)
            {
                shooter = zone.Shooter;
            }

            HitZone hitZone = hasZone && fact.Kind == DamageKind.Bullet ? zone.Zone : HitZone.Body;
            float distance = hasZone && zone.Distance > 0f && !float.IsInfinity(zone.Distance)
                ? zone.Distance
                : DistanceFrom(shooter, fact.Point);

            if (fact.Health01After > 0f && _killed.Remove(target))
            {
                _deaths.Remove(target);   // le quedaba vida: lo reanimaron
            }

            _lastHits[target] = new LastHit(shooter, hitZone, distance, _clock.Time);
            if (IsPlayer(shooter) && target != _player && IsCounted(fact.TargetKind))
            {
                _domain.Publish(new HitConfirmed(
                    shooter, target, fact.TargetKind, hitZone, fact.Amount, !(fact.Health01After > 0f), fact.Point,
                    fact.Direction, distance));
            }
        }

        private void OnEntityDied(in EntityDied fact)
        {
            EntityId victim = fact.Id;
            bool hasDeath = _deaths.TryGetValue(victim, out DeathInfo death)
                && IsFresh(death.Time, _settings.KillWindowSeconds);
            bool hasHit = _lastHits.TryGetValue(victim, out LastHit hit) && IsFresh(hit.Time, _settings.KillWindowSeconds);
            _deaths.Remove(victim);
            _lastHits.Remove(victim);
            _attackers.Remove(victim);
            _zones.Remove(victim);

            if (!IsCounted(fact.Kind) || !_killed.Add(victim))
            {
                return;   // no cuenta, o ya se contó esta baja
            }

            EntityId killer = hasDeath && !death.Killer.IsNone ? death.Killer : hasHit ? hit.Shooter : EntityId.None;
            if (!IsPlayer(killer) || victim == _player)
            {
                return;
            }

            bool lastHitByKiller = hasHit && hit.Shooter == killer;
            bool headshot = (hasDeath && death.Headshot) || (lastHitByKiller && hit.Zone == HitZone.Head);
            float distance = lastHitByKiller && hit.Distance > 0f ? hit.Distance : DistanceFrom(killer, fact.Position);
            int points = _settings.AwardPoints ? _settings.PointsFor(headshot, distance) : 0;
            _domain.Publish(new KillConfirmed(
                killer, victim, fact.Kind, headshot ? HitZone.Head : HitZone.Body, fact.Cause, fact.Position, points, distance));
        }

        private float DistanceFrom(EntityId shooter, Vector3 point)
        {
            if (_locator == null || shooter.IsNone || !MirrorMath.IsFinite(point))
            {
                return 0f;
            }

            return _locator.TryGetPosition(shooter, out Vector3 position) && MirrorMath.IsFinite(position)
                ? Vector3.Distance(position, point)
                : 0f;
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
            _zones.Clear();
            _attackers.Clear();
            _deaths.Clear();
            _lastHits.Clear();
            _killed.Clear();
        }

        private readonly struct PendingZone
        {
            public readonly EntityId Shooter;
            public readonly HitZone Zone;
            public readonly float Distance;
            public readonly float Time;

            public PendingZone(EntityId shooter, HitZone zone, float distance, float time)
            {
                Shooter = shooter;
                Zone = zone;
                Distance = distance;
                Time = time;
            }
        }

        private readonly struct Stamp
        {
            public readonly EntityId Id;
            public readonly float Time;

            public Stamp(EntityId id, float time)
            {
                Id = id;
                Time = time;
            }
        }

        private readonly struct DeathInfo
        {
            public readonly EntityId Killer;
            public readonly bool Headshot;
            public readonly float Time;

            public DeathInfo(EntityId killer, bool headshot, float time)
            {
                Killer = killer;
                Headshot = headshot;
                Time = time;
            }
        }

        private readonly struct LastHit
        {
            public readonly EntityId Shooter;
            public readonly HitZone Zone;
            public readonly float Distance;
            public readonly float Time;

            public LastHit(EntityId shooter, HitZone zone, float distance, float time)
            {
                Shooter = shooter;
                Zone = zone;
                Distance = distance;
                Time = time;
            }
        }
    }
}
