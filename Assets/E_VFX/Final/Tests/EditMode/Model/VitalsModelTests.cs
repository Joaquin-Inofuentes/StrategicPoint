// VFXFinal · WP-13A · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// VitalsModel con un DomainBus real y un espía de hechos propio. Una prueba por regla de la tabla del anexo B
    /// (sección 5) y por cada necesidad de estación de las fichas (PP-03, PS-04, EC-04, SH-OP-04).
    /// </summary>
    [Category("Model")]
    public sealed class VitalsModelTests
    {
        private static readonly EntityId Soldier = new EntityId(1);
        private static readonly EntityId Other = new EntityId(2);

        private ListLog _log;
        private DomainBus _bus;
        private VitalsModel _model;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _bus = new DomainBus(_log);
            _model = new VitalsModel(_bus, VitalsSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus registró errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- resta y después evalúa la muerte

        [Test]
        public void Damage_SubtractsFirst_ThenEvaluatesDeath_SoALethalHitKillsInThatSameHit()
        {
            Spawn(Soldier, 100f);
            var order = new Order(_bus);

            Damage(Soldier, 100f, DamageKind.Bullet);   // justo la vida entera

            Assert.That(order.Names, Is.EqualTo(new[] { "DamageApplied", "EntityDied" }));
            Assert.That(_model.IsAlive(Soldier), Is.False);
            Assert.That(_model.Health01Of(Soldier), Is.EqualTo(0f));
            order.Dispose();
        }

        [Test]
        public void Damage_ReportsHealthBeforeAndAfter_AlreadySubtracted()
        {
            Spawn(Soldier, 100f);
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(Soldier, 30f, DamageKind.Bullet);
            Damage(Soldier, 20f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(2));
            Assert.That(applied.Received[0].Health01Before, Is.EqualTo(1f).Within(1e-6f));
            Assert.That(applied.Received[0].Health01After, Is.EqualTo(0.7f).Within(1e-6f));
            Assert.That(applied.Received[1].Health01Before, Is.EqualTo(0.7f).Within(1e-6f));
            Assert.That(applied.Received[1].Health01After, Is.EqualTo(0.5f).Within(1e-6f));
            Assert.That(_model.Health01Of(Soldier), Is.EqualTo(0.5f).Within(1e-6f));
        }

        [Test]
        public void Damage_BeyondTheRemainingHealth_ClampsHealthToZero_NeverNegative()
        {
            Spawn(Soldier, 40f);
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(Soldier, 500f, DamageKind.Explosion);

            Assert.That(applied.Last.Health01After, Is.EqualTo(0f));
            Assert.That(applied.Last.Amount, Is.EqualTo(500f), "Amount informa el daño efectivo, no el recortado");
        }

        [Test]
        public void Damage_CarriesTargetKindPointDirectionAndCause()
        {
            Spawn(Soldier, 100f, EntityKind.Player);
            using var applied = new Spy<DamageApplied>(_bus);
            var point = new Vector3(1f, 2f, 3f);
            var direction = new Vector3(0f, 0f, 1f);

            _bus.Publish(new DamageRequested(Soldier, 15f, DamageKind.Melee, point, direction, Vector3.zero, Other));

            DamageApplied fact = applied.Last;
            Assert.That(fact.Target, Is.EqualTo(Soldier));
            Assert.That(fact.TargetKind, Is.EqualTo(EntityKind.Player));
            Assert.That(fact.Kind, Is.EqualTo(DamageKind.Melee));
            Assert.That(fact.Point, Is.EqualTo(point));
            Assert.That(fact.Direction, Is.EqualTo(direction));
        }

        // ---------------------------------------------------------------- entidades desconocidas o muertas

        [Test]
        public void Damage_OnUnknownEntity_IsIgnored()
        {
            using var applied = new Spy<DamageApplied>(_bus);
            using var died = new Spy<EntityDied>(_bus);

            Damage(new EntityId(99), 50f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
            Assert.That(died.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Damage_OnNoneTarget_IsIgnored()
        {
            Spawn(Soldier, 100f);
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(EntityId.None, 50f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Damage_OnDeadEntity_IsIgnored_NoNewFacts()
        {
            Spawn(Soldier, 20f);
            Damage(Soldier, 20f, DamageKind.Bullet);   // muere
            using var applied = new Spy<DamageApplied>(_bus);
            using var died = new Spy<EntityDied>(_bus);

            Damage(Soldier, 50f, DamageKind.Bullet);
            Damage(Soldier, 50f, DamageKind.Fire);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
            Assert.That(died.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Damage_AfterDespawn_IsIgnored()
        {
            Spawn(Soldier, 100f);
            _bus.Publish(new EntityDespawned(Soldier));
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(Soldier, 10f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
            Assert.That(_model.IsKnown(Soldier), Is.False);
        }

        [TestCase(0f)]
        [TestCase(-5f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void Damage_WithAnInvalidAmount_IsIgnored(float amount)
        {
            Spawn(Soldier, 100f);
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(Soldier, amount, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
            Assert.That(_model.Health01Of(Soldier), Is.EqualTo(1f));
        }

        // ---------------------------------------------------------------- un solo EntityDied

        [Test]
        public void Death_PublishesExactlyOneEntityDied_EvenWithManyLethalHits()
        {
            Spawn(Soldier, 30f);
            using var died = new Spy<EntityDied>(_bus);

            Damage(Soldier, 30f, DamageKind.Bullet);
            Damage(Soldier, 30f, DamageKind.Bullet);
            Damage(Soldier, 30f, DamageKind.Explosion);

            Assert.That(died.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Death_NestedLethalRequestsFromAHandler_StillPublishOneEntityDied()
        {
            Spawn(Soldier, 30f);
            using var died = new Spy<EntityDied>(_bus);
            // Un oyente que, al ver el daño, pide otro daño letal (el bus lo encola y no reentra).
            ISubscription reaction = _bus.Subscribe<DamageApplied>(
                (in DamageApplied fact) => Damage(Soldier, 99f, DamageKind.Fire));

            Damage(Soldier, 30f, DamageKind.Bullet);
            reaction.Dispose();

            Assert.That(died.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Death_CarriesCauseKindPositionAndDirection()
        {
            Spawn(Soldier, 10f, EntityKind.Enemy, new Vector3(5f, 0f, 5f));
            using var died = new Spy<EntityDied>(_bus);
            var targetPosition = new Vector3(6f, 0f, 7f);
            var direction = new Vector3(1f, 0f, 0f);

            _bus.Publish(new DamageRequested(
                Soldier, 10f, DamageKind.Explosion, Vector3.one, direction, targetPosition, EntityId.None));

            EntityDied fact = died.Last;
            Assert.That(fact.Id, Is.EqualTo(Soldier));
            Assert.That(fact.Kind, Is.EqualTo(EntityKind.Enemy));
            Assert.That(fact.Cause, Is.EqualTo(DamageKind.Explosion));
            Assert.That(fact.Position, Is.EqualTo(targetPosition));
            Assert.That(fact.Direction, Is.EqualTo(direction));
        }

        [Test]
        public void Death_WithoutTargetPosition_UsesTheSpawnPosition()
        {
            var spawn = new Vector3(2f, 0f, 3f);
            Spawn(Soldier, 10f, EntityKind.Soldier, spawn);
            using var died = new Spy<EntityDied>(_bus);

            Damage(Soldier, 10f, DamageKind.Bullet);   // TargetPosition = cero

            Assert.That(died.Last.Position, Is.EqualTo(spawn));
        }

        // ---------------------------------------------------------------- multiplicadores por DamageKind

        [TestCase(DamageKind.Bullet)]
        [TestCase(DamageKind.Explosion)]
        [TestCase(DamageKind.Fire)]
        [TestCase(DamageKind.Melee)]
        [TestCase(DamageKind.Fall)]
        public void Multiplier_ScalesOnlyItsOwnDamageKind(DamageKind scaled)
        {
            VitalsSettings settings = VitalsSettings.CreateDefault();
            settings.BulletMultiplier = scaled == DamageKind.Bullet ? 2f : 1f;
            settings.ExplosionMultiplier = scaled == DamageKind.Explosion ? 2f : 1f;
            settings.FireMultiplier = scaled == DamageKind.Fire ? 2f : 1f;
            settings.MeleeMultiplier = scaled == DamageKind.Melee ? 2f : 1f;
            settings.FallMultiplier = scaled == DamageKind.Fall ? 2f : 1f;
            // Un modelo aparte con su propio bus, para no mezclarse con el de SetUp.
            DomainBus bus = new DomainBus(_log);
            using var scaledModel = new VitalsModel(bus, settings);
            using var applied = new Spy<DamageApplied>(bus);
            bus.Publish(new EntitySpawned(Soldier, EntityKind.Soldier, 100f, Vector3.zero));

            foreach (DamageKind kind in new[]
                { DamageKind.Bullet, DamageKind.Explosion, DamageKind.Fire, DamageKind.Melee, DamageKind.Fall })
            {
                bus.Publish(new DamageRequested(Soldier, 5f, kind, Vector3.zero, Vector3.forward, Vector3.zero, EntityId.None));
            }

            Assert.That(applied.Received.Count, Is.EqualTo(5));
            for (int i = 0; i < applied.Received.Count; i++)
            {
                float expected = applied.Received[i].Kind == scaled ? 10f : 5f;
                Assert.That(applied.Received[i].Amount, Is.EqualTo(expected).Within(1e-5f), applied.Received[i].Kind.ToString());
            }
        }

        [Test]
        public void Multiplier_ChangesTheHealthActuallyLost()
        {
            VitalsSettings settings = VitalsSettings.CreateDefault();
            settings.FireMultiplier = 0.5f;
            DomainBus bus = new DomainBus(_log);
            using var model = new VitalsModel(bus, settings);
            bus.Publish(new EntitySpawned(Soldier, EntityKind.Soldier, 100f, Vector3.zero));

            bus.Publish(new DamageRequested(Soldier, 40f, DamageKind.Fire, Vector3.zero, Vector3.zero, Vector3.zero, EntityId.None));

            Assert.That(model.Health01Of(Soldier), Is.EqualTo(0.8f).Within(1e-6f));
        }

        // ---------------------------------------------------------------- ajustes y registro

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new VitalsModel(new DomainBus(_log), default(VitalsSettings));
            VitalsSettings defaults = VitalsSettings.CreateDefault();

            Assert.That(model.Settings.DefaultMaxHealth, Is.EqualTo(defaults.DefaultMaxHealth));
            Assert.That(model.Settings.BulletMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.ExplosionMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.FireMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.MeleeMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.FallMultiplier, Is.EqualTo(1f));
        }

        [Test]
        public void Settings_CreateDefault_HasAHundredHealthAndNeutralMultipliers()
        {
            VitalsSettings defaults = VitalsSettings.CreateDefault();

            Assert.That(defaults.DefaultMaxHealth, Is.EqualTo(100f));
            Assert.That(defaults.BulletMultiplier, Is.EqualTo(1f));
            Assert.That(defaults.FallMultiplier, Is.EqualTo(1f));
        }

        [TestCase(0f)]
        [TestCase(-10f)]
        public void Spawn_WithoutMaxHealth_UsesTheDefaultMaxHealth(float maxHealth)
        {
            VitalsSettings settings = VitalsSettings.CreateDefault();
            settings.DefaultMaxHealth = 50f;
            DomainBus bus = new DomainBus(_log);
            using var model = new VitalsModel(bus, settings);
            using var applied = new Spy<DamageApplied>(bus);
            bus.Publish(new EntitySpawned(Soldier, EntityKind.Soldier, maxHealth, Vector3.zero));

            bus.Publish(new DamageRequested(Soldier, 25f, DamageKind.Bullet, Vector3.zero, Vector3.zero, Vector3.zero, EntityId.None));

            Assert.That(applied.Last.Health01After, Is.EqualTo(0.5f).Within(1e-6f));
        }

        [Test]
        public void Spawn_AgainWithTheSameId_ResetsHealthAndRevives()
        {
            Spawn(Soldier, 10f);
            Damage(Soldier, 10f, DamageKind.Bullet);
            Assert.That(_model.IsAlive(Soldier), Is.False);
            using var died = new Spy<EntityDied>(_bus);

            Spawn(Soldier, 10f);
            Damage(Soldier, 10f, DamageKind.Bullet);

            Assert.That(_model.Health01Of(Soldier), Is.EqualTo(0f));
            Assert.That(died.Received.Count, Is.EqualTo(1), "la segunda vida también muere una sola vez");
        }

        [Test]
        public void Spawn_WithNoneId_IsIgnored()
        {
            _bus.Publish(new EntitySpawned(EntityId.None, EntityKind.Soldier, 100f, Vector3.zero));

            Assert.That(_model.Count, Is.EqualTo(0));
        }

        [Test]
        public void Entities_AreIndependent()
        {
            Spawn(Soldier, 100f);
            Spawn(Other, 100f);

            Damage(Soldier, 100f, DamageKind.Bullet);

            Assert.That(_model.IsAlive(Soldier), Is.False);
            Assert.That(_model.IsAlive(Other), Is.True);
            Assert.That(_model.Health01Of(Other), Is.EqualTo(1f));
        }

        // ---------------------------------------------------------------- necesidades de estación

        [Test]
        public void Station_Pp03_PlayerHitsReportTheirAmountForTheVignette()
        {
            // PP-03: golpe de 15 y golpe de 30 sobre el jugador; el controller necesita Amount y TargetKind == Player.
            Spawn(Soldier, 100f, EntityKind.Player);
            using var applied = new Spy<DamageApplied>(_bus);

            Damage(Soldier, 15f, DamageKind.Bullet);
            Damage(Soldier, 30f, DamageKind.Bullet);
            Damage(Soldier, 3f, DamageKind.Fire);

            Assert.That(applied.Received.Count, Is.EqualTo(3));
            Assert.That(applied.Received[0].Amount, Is.EqualTo(15f));
            Assert.That(applied.Received[1].Amount, Is.EqualTo(30f));
            Assert.That(applied.Received[2].Kind, Is.EqualTo(DamageKind.Fire));
            Assert.That(applied.Received[2].TargetKind, Is.EqualTo(EntityKind.Player));
            Assert.That(applied.Received[2].Health01After, Is.EqualTo(0.52f).Within(1e-5f), "vida baja visible para la viñeta");
        }

        [Test]
        public void Station_Ec04_ANonLethalShotThenALethalOne_KillsWithOneEntityDied()
        {
            // EC-04: disparo de 30 (no mata) y después disparo letal; vida de 50.
            Spawn(Soldier, 50f);
            using var applied = new Spy<DamageApplied>(_bus);
            using var died = new Spy<EntityDied>(_bus);

            Damage(Soldier, 30f, DamageKind.Bullet);
            Assert.That(died.Received.Count, Is.EqualTo(0));
            Damage(Soldier, 30f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(2));
            Assert.That(applied.Received[0].Health01After, Is.EqualTo(0.4f).Within(1e-6f));
            Assert.That(applied.Received[1].Health01After, Is.EqualTo(0f));
            Assert.That(died.Received.Count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_ReleasesEverySubscription_AndStopsReacting()
        {
            Assert.That(_bus.SubscriptionCount, Is.EqualTo(3));
            Spawn(Soldier, 100f);
            using var applied = new Spy<DamageApplied>(_bus);

            _model.Dispose();
            Damage(Soldier, 10f, DamageKind.Bullet);

            Assert.That(applied.Received.Count, Is.EqualTo(0));
            Assert.That(_bus.SubscriptionCount, Is.EqualTo(1), "sólo queda la del espía");
        }

        [Test]
        public void Dispose_IsIdempotent()
        {
            _model.Dispose();
            Assert.DoesNotThrow(() => _model.Dispose());
        }

        [Test]
        public void Constructor_RejectsANullBus()
        {
            Assert.Throws<ArgumentNullException>(() => new VitalsModel(null, VitalsSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Spawn(EntityId id, float maxHealth, EntityKind kind = EntityKind.Soldier, Vector3 position = default)
        {
            _bus.Publish(new EntitySpawned(id, kind, maxHealth, position));
        }

        private void Damage(EntityId target, float amount, DamageKind kind)
        {
            _bus.Publish(new DamageRequested(target, amount, kind, Vector3.zero, Vector3.forward, Vector3.zero, EntityId.None));
        }

        /// <summary>Espía de hechos de un tipo.</summary>
        private sealed class Spy<T> : IDisposable where T : struct, IDomainMessage
        {
            public readonly List<T> Received = new List<T>();
            private readonly ISubscription _subscription;

            public Spy(IDomainBus bus)
            {
                _subscription = bus.Subscribe<T>(OnMessage);
            }

            public T Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnMessage(in T message)
            {
                Received.Add(message);
            }
        }

        /// <summary>Anota el orden en que llegan DamageApplied y EntityDied.</summary>
        private sealed class Order : IDisposable
        {
            public readonly List<string> Names = new List<string>();
            private readonly ISubscription _applied;
            private readonly ISubscription _died;

            public Order(IDomainBus bus)
            {
                _applied = bus.Subscribe<DamageApplied>((in DamageApplied fact) => Names.Add("DamageApplied"));
                _died = bus.Subscribe<EntityDied>((in EntityDied fact) => Names.Add("EntityDied"));
            }

            public void Dispose()
            {
                _applied.Dispose();
                _died.Dispose();
            }
        }
    }
}
