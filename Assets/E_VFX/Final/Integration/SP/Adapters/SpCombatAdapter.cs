// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Logic;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Combate de soldados → <c>HitZoneResolved</c>, <c>DamageObserved</c>, <c>DeathObserved</c> (anexo D SP, 4).
    /// <list type="bullet">
    /// <item><c>HeadshotEvent</c> (<c>Core/Events.cs:210</c>) sale antes que el daño (<c>Combat/Projectile.cs:376</c> y
    /// <c>:382</c>): la zona se publica en el acto (contrato v2-SP, 3). Un golpe de bala al cuerpo publica su zona al
    /// recibir el daño, también antes.</item>
    /// <item><c>DamageTakenEvent</c> y <c>EntityDiedEvent</c> (<c>Core/Events.cs:10</c>, <c>:42</c>; <c>Combat/Health.cs:240</c> y
    /// <c>:243</c>) se juntan y salen en <c>LateUpdate</c> del mismo cuadro, en orden, porque la clase de daño se sabe
    /// después (<c>MeleeAttackEvent</c> llega tras el golpe; la explosión se nota al final de <c>ExplodeAt</c>):
    /// <see cref="DamageKindRule"/>.</item>
    /// <item>Atacante y asesino del juego siempre que se conocen: <c>AttackerId</c> y <c>Health.LastAttackerId</c>
    /// (<c>Combat/Health.cs:50</c>, fijado en <c>:239</c> antes de publicar), PED-W11-05. Ids no positivos son "ninguno".</item>
    /// <item>Sólo soldados: los vehículos usan <c>Health</c> con id -1 (<c>Vehicles/Vehicle.cs</c>) y se ignoran acá.</item>
    /// </list>
    /// <c>HealedEvent</c> no se escucha: el contrato no tiene comando de curación y la vida previa sale del propio daño.
    /// </summary>
    public sealed class SpCombatAdapter : ISpFrameFlush, IDisposable
    {
        private readonly SpCommandPublisher _commands;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private readonly List<SpCombatRecord> _records = new List<SpCombatRecord>(64);
        private readonly List<int> _headshots = new List<int>(8);
        private readonly List<int> _melee = new List<int>(8);
        private int _bulletSerial;
        private int _explosionCounter;
        private int _lastTarget;
        private DamageKind _lastKind;
        private Vector3 _lastDirection;

        public SpCombatAdapter(SpCommandPublisher commands)
        {
            _commands = commands ?? throw new ArgumentNullException(nameof(commands));
            _bulletSerial = Projectile.SerieDeImpactosEnSoldado;
            _explosionCounter = SpSurfaceLookup.ExplosionCounter();
            _subs.Add(EventBus.Instance.Subscribe<HeadshotEvent>(OnHeadshot));
            _subs.Add(EventBus.Instance.Subscribe<DamageTakenEvent>(OnDamageTaken));
            _subs.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(OnEntityDied));
            _subs.Add(EventBus.Instance.Subscribe<MeleeAttackEvent>(OnMeleeAttack));
        }

        /// <summary>Avisos esperando el LateUpdate.</summary>
        public int PendingCount => _records.Count;

        public void Flush(float now)
        {
            int counter = SpSurfaceLookup.ExplosionCounter();
            bool explosion = counter != _explosionCounter;
            _explosionCounter = counter;
            for (int i = 0; i < _records.Count; i++)
            {
                SpCombatRecord record = _records[i];
                Soldier soldier = SpActors.Find(record.Target);
                if (soldier == null)
                {
                    continue;
                }

                if (record.IsDeath)
                {
                    PublishDeath(record, soldier);
                }
                else
                {
                    PublishDamage(record, soldier, explosion);
                }
            }

            _records.Clear();
            _headshots.Clear();
            _melee.Clear();
            _lastTarget = 0;
        }

        public void Dispose()
        {
            _subs.Dispose();
            _records.Clear();
        }

        private void OnHeadshot(HeadshotEvent evt)
        {
            _headshots.Add(evt.TargetId);
            PublishZone(evt.ShooterId, evt.TargetId, HitZone.Head, evt.Point);
        }

        private void OnDamageTaken(DamageTakenEvent evt)
        {
            int serial = Projectile.SerieDeImpactosEnSoldado;
            Soldier hit = Projectile.UltimoSoldadoImpactado;
            bool bullet = serial != _bulletSerial && hit != null && hit.Id == evt.TargetId;
            _bulletSerial = serial;
            Vector3 point = Projectile.UltimoImpactoEnSoldado;
            if (bullet && !_headshots.Contains(evt.TargetId))
            {
                PublishZone(evt.AttackerId, evt.TargetId, HitZone.Body, point);
            }

            _records.Add(new SpCombatRecord(false, evt.TargetId, evt.AttackerId, evt.Amount, evt.RemainingHealth, bullet, point));
        }

        private void OnEntityDied(EntityDiedEvent evt)
        {
            _records.Add(new SpCombatRecord(true, evt.ActorId, 0, 0, 0, false, Vector3.zero));
        }

        private void OnMeleeAttack(MeleeAttackEvent evt)
        {
            _melee.Add(evt.AttackerId);
        }

        private void PublishZone(int shooter, int target, HitZone zone, Vector3 point)
        {
            SpActors.TryShot(shooter, point, out Vector3 direction, out float distance);
            _commands.Publish(new HitZoneResolved(SpEntityIds.ForSoldier(shooter), SpEntityIds.ForSoldier(target), zone, point,
                direction, distance));
        }

        private void PublishDamage(in SpCombatRecord record, Soldier soldier, bool explosion)
        {
            DamageKind kind = DamageKindRule.Resolve(record.Bullet, _melee.Contains(record.Attacker),
                record.Attacker == record.Target, explosion);
            Vector3 point = record.Bullet ? record.BulletPoint : SpActors.Center(soldier);
            Vector3 direction = SpActors.ShotDirection(record.Attacker, point);
            int max = soldier.Health.MaxHealth;
            _lastTarget = record.Target;
            _lastKind = kind;
            _lastDirection = direction;
            _commands.Publish(new DamageObserved(SpEntityIds.ForSoldier(record.Target),
                SpPlayerLookup.KindOf(soldier, SpPlayerLookup.Possessed()), SpEntityIds.ForSoldier(record.Attacker), record.Amount,
                DamageKindRule.Ratio01(record.Remaining + record.Amount, max), DamageKindRule.Ratio01(record.Remaining, max), kind,
                point, direction));
        }

        private void PublishDeath(in SpCombatRecord record, Soldier soldier)
        {
            bool sameHit = _lastTarget == record.Target;
            DamageKind cause = sameHit ? _lastKind : DamageKind.Bullet;
            bool headshot = _headshots.Contains(record.Target) || soldier.Health.MurioPorLaCabeza;
            _commands.Publish(new DeathObserved(SpEntityIds.ForSoldier(record.Target),
                SpPlayerLookup.KindOf(soldier, SpPlayerLookup.Possessed()), SpEntityIds.ForSoldier(soldier.Health.LastAttackerId),
                cause, headshot, soldier.transform.position, sameHit ? _lastDirection : Vector3.zero));
        }
    }
}
