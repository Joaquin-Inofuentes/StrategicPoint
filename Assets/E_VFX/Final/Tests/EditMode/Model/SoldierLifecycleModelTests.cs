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
    /// SoldierLifecycleModel con un DomainBus real, un ManualClock y un Scheduler real. Una prueba por regla de la
    /// tabla del anexo B (sección 5) y por cada necesidad de estación (SH-EL-03, SH-TR-04, EC-04, SH-OP-04).
    /// </summary>
    [Category("Model")]
    public sealed class SoldierLifecycleModelTests
    {
        private static readonly EntityId Soldier = new EntityId(1);
        private static readonly EntityId Other = new EntityId(2);
        private const float Step = 0.01f;

        private ListLog _log;
        private DomainBus _bus;
        private ManualClock _clock;
        private Scheduler _scheduler;
        private SoldierLifecycleModel _model;
        private StateSpy _states;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _bus = new DomainBus(_log);
            _clock = new ManualClock();
            _scheduler = new Scheduler(_clock, _log);
            _model = new SoldierLifecycleModel(_bus, _scheduler, SoldierLifecycleSettings.CreateDefault());
            _states = new StateSpy(_bus, _clock);
        }

        [TearDown]
        public void TearDown()
        {
            _states.Dispose();
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus o el planificador registraron errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- Vivo -> Golpeado -> Vivo

        [Test]
        public void Hit_AliveSoldierTakingANonLethalHit_GoesToHit_ThenBackToAlive()
        {
            Spawn(Soldier);

            ApplyDamage(Soldier, 0.6f);
            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit" }));
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Hit));

            Advance(SoldierLifecycleSettings.DefaultHitSeconds - 0.05f);
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Hit), "todavía golpeado");

            Advance(0.1f);
            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit", "Alive" }));
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Alive));
        }

        [Test]
        public void Hit_ReportsItsDuration_AndTheDirectionAndCauseOfTheDamage()
        {
            Spawn(Soldier, new Vector3(3f, 0f, 4f));
            var direction = new Vector3(0f, 0f, 1f);

            _bus.Publish(new DamageApplied(Soldier, EntityKind.Soldier, 30f, 1f, 0.7f, DamageKind.Bullet, Vector3.one, direction));

            SoldierStateChanged fact = _states.Facts[0];
            Assert.That(fact.Id, Is.EqualTo(Soldier));
            Assert.That(fact.State, Is.EqualTo(SoldierState.Hit));
            Assert.That(fact.StateSeconds, Is.EqualTo(SoldierLifecycleSettings.DefaultHitSeconds));
            Assert.That(fact.Direction, Is.EqualTo(direction));
            Assert.That(fact.Cause, Is.EqualTo(DamageKind.Bullet));
            Assert.That(fact.Position, Is.EqualTo(new Vector3(3f, 0f, 4f)));
        }

        [Test]
        public void Hit_ASecondHitWhileHit_RestartsTheHitTimer()
        {
            Spawn(Soldier);
            ApplyDamage(Soldier, 0.8f);
            Advance(0.15f);

            ApplyDamage(Soldier, 0.6f);   // segundo golpe a 0,15 s
            Advance(0.15f);               // 0,30 s: el primer golpe ya habría terminado, el segundo no

            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit", "Hit" }));
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Hit));

            Advance(0.15f);               // 0,45 s > 0,15 + 0,25
            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit", "Hit", "Alive" }));
        }

        [Test]
        public void Hit_ALethalDamageDoesNotPassThroughHit()
        {
            Spawn(Soldier);

            ApplyDamage(Soldier, 0f);   // Health01After = 0

            Assert.That(_states.Names.Count, Is.EqualTo(0));
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Alive));
        }

        [Test]
        public void Hit_DoesNotRepeatAnAliveEventWhenTheHitTimerWasCancelledByDeath()
        {
            Spawn(Soldier);
            ApplyDamage(Soldier, 0.5f);
            Advance(0.1f);

            Die(Soldier);
            Advance(10f);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit", "Falling", "Dead", "Dissolving", "Gone" }));
        }

        // ---------------------------------------------------------------- muerte: Cayendo -> Muerto -> Disolviendo -> Retirado

        [Test]
        public void Death_FollowsFalling_Dead_Dissolving_Gone_WithTheConfiguredDurations()
        {
            Rebuild(new SoldierLifecycleSettings { HitSeconds = 0.2f, FallSeconds = 0.8f, BleedSeconds = 0.8f, DissolveSeconds = 3f });
            Spawn(Soldier);
            Advance(0.6f);

            Die(Soldier);
            Advance(6f);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Falling", "Dead", "Dissolving", "Gone" }));
            Assert.That(_states.Facts[0].StateSeconds, Is.EqualTo(0.8f));
            Assert.That(_states.Facts[1].StateSeconds, Is.EqualTo(0.8f));
            Assert.That(_states.Facts[2].StateSeconds, Is.EqualTo(3f));
            Assert.That(_states.Facts[3].StateSeconds, Is.EqualTo(0f));
            // SH-EL-03: muerte a 0,6 s; la disolución va de 2,2 a 5,2 s.
            Assert.That(_states.Times[0], Is.EqualTo(0.6f).Within(Step + 1e-4f));
            Assert.That(_states.Times[1], Is.EqualTo(1.4f).Within(Step + 1e-4f));
            Assert.That(_states.Times[2], Is.EqualTo(2.2f).Within(Step + 1e-4f));
            Assert.That(_states.Times[3], Is.EqualTo(5.2f).Within(Step + 1e-4f));
        }

        [Test]
        public void Death_WithDefaultSettings_MatchesTheEc04Timeline()
        {
            // EC-04: disparo letal a 2,2 s; cae 0,9 s; muere a 3,1 s; disolución de 6,5 a 9,5 s.
            Spawn(Soldier);
            Advance(2.2f);

            Die(Soldier);
            Advance(8f);

            Assert.That(_states.Times[0], Is.EqualTo(2.2f).Within(Step + 1e-4f));
            Assert.That(_states.Times[1], Is.EqualTo(3.1f).Within(Step + 1e-4f));
            Assert.That(_states.Times[2], Is.EqualTo(6.5f).Within(Step + 1e-4f));
            Assert.That(_states.Times[3], Is.EqualTo(9.5f).Within(Step + 1e-4f));
        }

        [Test]
        public void Death_EachStateCarriesPositionDirectionAndCauseOfTheDeath()
        {
            Spawn(Soldier, new Vector3(1f, 0f, 1f));
            var position = new Vector3(2f, 0f, 5f);
            var direction = new Vector3(0f, 0f, -1f);

            _bus.Publish(new EntityDied(Soldier, EntityKind.Soldier, DamageKind.Explosion, position, direction));
            Advance(10f);

            Assert.That(_states.Facts.Count, Is.EqualTo(4));
            foreach (SoldierStateChanged fact in _states.Facts)
            {
                Assert.That(fact.Position, Is.EqualTo(position), fact.State.ToString());
                Assert.That(fact.Direction, Is.EqualTo(direction), fact.State.ToString());
                Assert.That(fact.Cause, Is.EqualTo(DamageKind.Explosion), fact.State.ToString());
                Assert.That(fact.Id, Is.EqualTo(Soldier));
            }
        }

        [Test]
        public void Death_FallingIsPublishedImmediately_NotAfterADelay()
        {
            Spawn(Soldier);

            Die(Soldier);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Falling" }));
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Falling));
        }

        [Test]
        public void Death_GonePublishesEntityDespawned_ExactlyOnce_AndStopsTrackingTheSoldier()
        {
            Spawn(Soldier);
            using var despawned = new Spy<EntityDespawned>(_bus);

            Die(Soldier);
            Advance(2f);
            Assert.That(despawned.Received.Count, Is.EqualTo(0), "todavía no se retiró");
            Advance(10f);

            Assert.That(despawned.Received.Count, Is.EqualTo(1));
            Assert.That(despawned.Received[0].Id, Is.EqualTo(Soldier));
            Assert.That(_model.TryGetState(Soldier, out _), Is.False);
            Assert.That(_model.Count, Is.EqualTo(0));
        }

        [Test]
        public void Death_AfterAStalledFrame_TheNextFramesCatchUpEveryStateInOrder()
        {
            // El planificador no encadena dos acciones nuevas en el mismo Tick: tras un cuadro larguísimo, los cuadros
            // normales siguientes ponen al día el ciclo, siempre en orden y sin saltear estados.
            Spawn(Soldier);
            Die(Soldier);

            _clock.Advance(30f);
            _scheduler.Tick(30f);
            for (int i = 0; i < 5; i++)
            {
                _clock.Advance(1f / 60f);
                _scheduler.Tick(1f / 60f);
            }

            Assert.That(_states.Names, Is.EqualTo(new[] { "Falling", "Dead", "Dissolving", "Gone" }));
        }

        [Test]
        public void Death_ASecondEntityDiedForTheSameSoldier_IsIgnored()
        {
            Spawn(Soldier);

            Die(Soldier);
            Die(Soldier);
            Advance(10f);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Falling", "Dead", "Dissolving", "Gone" }));
        }

        // ---------------------------------------------------------------- un soldado muerto ignora daño

        [TestCase(0.0f)]
        [TestCase(0.5f)]
        [TestCase(2.0f)]
        [TestCase(5.0f)]
        public void DeadSoldier_IgnoresDamageInEveryStageOfTheDeath(float secondsAfterDeath)
        {
            Spawn(Soldier);
            Die(Soldier);
            Advance(secondsAfterDeath);
            int before = _states.Facts.Count;

            ApplyDamage(Soldier, 0.5f);
            ApplyDamage(Soldier, 0.0f);

            Assert.That(_states.Facts.Count, Is.EqualTo(before));
        }

        [Test]
        public void DeadSoldier_AfterGone_IgnoresDamageToo()
        {
            Spawn(Soldier);
            Die(Soldier);
            Advance(20f);
            int before = _states.Facts.Count;

            ApplyDamage(Soldier, 0.5f);

            Assert.That(_states.Facts.Count, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- qué entidades sigue

        [TestCase(EntityKind.Soldier, true)]
        [TestCase(EntityKind.Enemy, true)]
        [TestCase(EntityKind.Ally, true)]
        [TestCase(EntityKind.Player, false)]
        [TestCase(EntityKind.Prop, false)]
        [TestCase(EntityKind.Destructible, false)]
        [TestCase(EntityKind.Flammable, false)]
        [TestCase(EntityKind.Unknown, false)]
        public void Tracking_OnlySoldiersEnemiesAndAlliesHaveALifecycle(EntityKind kind, bool tracked)
        {
            _bus.Publish(new EntitySpawned(Other, kind, 100f, Vector3.zero));

            Assert.That(_model.TryGetState(Other, out _), Is.EqualTo(tracked));
            ApplyDamage(Other, 0.5f);
            Assert.That(_states.Facts.Count, Is.EqualTo(tracked ? 1 : 0));
        }

        [Test]
        public void Tracking_UnknownEntities_AreIgnored()
        {
            ApplyDamage(new EntityId(50), 0.5f);
            Die(new EntityId(50));
            Advance(10f);

            Assert.That(_states.Facts.Count, Is.EqualTo(0));
        }

        [Test]
        public void Tracking_SoldiersAreIndependent()
        {
            Spawn(Soldier);
            Spawn(Other);

            Die(Soldier);
            Advance(1.2f);

            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Dead));
            Assert.That(State(Other), Is.EqualTo(SoldierState.Alive));
        }

        [Test]
        public void Tracking_SpawnPublishesNothing()
        {
            Spawn(Soldier);

            Assert.That(_states.Facts.Count, Is.EqualTo(0));
            Assert.That(_model.Count, Is.EqualTo(1));
        }

        [Test]
        public void Tracking_RespawnWithTheSameId_CancelsTheOldChain()
        {
            Spawn(Soldier);
            Die(Soldier);
            Advance(0.3f);

            Spawn(Soldier);
            _states.Clear();
            Advance(20f);

            Assert.That(_states.Facts.Count, Is.EqualTo(0), "la cadena vieja no debe seguir corriendo");
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Alive));
        }

        // ---------------------------------------------------------------- baja desde afuera

        [Test]
        public void Despawn_FromOutside_CancelsThePendingStates_AndPublishesNoDespawnOfItsOwn()
        {
            Spawn(Soldier);
            Die(Soldier);
            Advance(0.5f);
            using var despawned = new Spy<EntityDespawned>(_bus);

            _bus.Publish(new EntityDespawned(Soldier));
            int facts = _states.Facts.Count;
            Advance(20f);

            Assert.That(_states.Facts.Count, Is.EqualTo(facts));
            Assert.That(despawned.Received.Count, Is.EqualTo(1), "sólo el pedido de afuera");
            Assert.That(_model.TryGetState(Soldier, out _), Is.False);
        }

        // ---------------------------------------------------------------- ajustes

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new SoldierLifecycleModel(new DomainBus(_log), _scheduler, default(SoldierLifecycleSettings));

            Assert.That(model.Settings.HitSeconds, Is.EqualTo(SoldierLifecycleSettings.DefaultHitSeconds));
            Assert.That(model.Settings.FallSeconds, Is.EqualTo(SoldierLifecycleSettings.DefaultFallSeconds));
            Assert.That(model.Settings.BleedSeconds, Is.EqualTo(SoldierLifecycleSettings.DefaultBleedSeconds));
            Assert.That(model.Settings.DissolveSeconds, Is.EqualTo(SoldierLifecycleSettings.DefaultDissolveSeconds));
        }

        [Test]
        public void Settings_AllowEveryDurationToBeTuned()
        {
            Rebuild(new SoldierLifecycleSettings { HitSeconds = 0.5f, FallSeconds = 2f, BleedSeconds = 4f, DissolveSeconds = 1f });
            Spawn(Soldier);

            Die(Soldier);
            Advance(2.05f);
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Dead));
            Advance(4f);
            Assert.That(State(Soldier), Is.EqualTo(SoldierState.Dissolving));
            Advance(1f);
            Assert.That(_model.TryGetState(Soldier, out _), Is.False);
        }

        // ---------------------------------------------------------------- junto con VitalsModel (estaciones)

        [Test]
        public void Integration_WithVitals_Ec04_NonLethalShotThenLethalShot()
        {
            // EC-04: 1,2 s disparo de 30 (golpe); 2,2 s disparo letal (cae, muere, se disuelve).
            using var vitals = new VitalsModel(_bus, VitalsSettings.CreateDefault());
            _bus.Publish(new EntitySpawned(Soldier, EntityKind.Enemy, 50f, new Vector3(0f, 0f, 2f)));
            Advance(1.2f);

            Shoot(Soldier, 30f);
            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit" }));
            Advance(1f);
            Shoot(Soldier, 30f);
            Advance(8f);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Hit", "Alive", "Falling", "Dead", "Dissolving", "Gone" }));
            Assert.That(_states.Facts[2].Position, Is.EqualTo(new Vector3(0f, 0f, 2f)));
            Assert.That(_states.Facts[2].Cause, Is.EqualTo(DamageKind.Bullet));
        }

        [Test]
        public void Integration_WithVitals_ShotsAfterDeathProduceNoNewState()
        {
            using var vitals = new VitalsModel(_bus, VitalsSettings.CreateDefault());
            _bus.Publish(new EntitySpawned(Soldier, EntityKind.Soldier, 20f, Vector3.zero));
            Shoot(Soldier, 20f);
            Advance(1.5f);
            int before = _states.Facts.Count;

            Shoot(Soldier, 20f);
            Shoot(Soldier, 20f);

            Assert.That(_states.Facts.Count, Is.EqualTo(before));
        }

        [Test]
        public void Station_ShEl03_FallBleedAndDissolveDurationsOfTheStation()
        {
            Rebuild(new SoldierLifecycleSettings { HitSeconds = 0.2f, FallSeconds = 0.8f, BleedSeconds = 0.8f, DissolveSeconds = 3.0f });
            using var vitals = new VitalsModel(_bus, VitalsSettings.CreateDefault());
            _bus.Publish(new EntitySpawned(Soldier, EntityKind.Soldier, 100f, Vector3.zero));   // 0,3 alta
            Advance(0.6f);

            Shoot(Soldier, 500f);   // 0,6 daño letal
            Advance(6f);

            Assert.That(_states.Names, Is.EqualTo(new[] { "Falling", "Dead", "Dissolving", "Gone" }));
            Assert.That(_states.Times[2], Is.EqualTo(2.2f).Within(Step + 1e-4f));
            Assert.That(_states.Times[3] - _states.Times[2], Is.EqualTo(3f).Within(Step + 1e-4f));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_CancelsEveryPendingStateChange_AndReleasesTheSubscriptions()
        {
            Spawn(Soldier);
            Die(Soldier);
            int facts = _states.Facts.Count;
            int withModel = _bus.SubscriptionCount;

            _model.Dispose();
            Advance(20f);

            Assert.That(_states.Facts.Count, Is.EqualTo(facts));
            Assert.That(withModel - _bus.SubscriptionCount, Is.EqualTo(4));
            Assert.That(_scheduler.PendingCount, Is.EqualTo(0));
        }

        [Test]
        public void Dispose_IsIdempotent()
        {
            _model.Dispose();
            Assert.DoesNotThrow(() => _model.Dispose());
        }

        [Test]
        public void Constructor_RejectsNullDependencies()
        {
            Assert.Throws<ArgumentNullException>(() => new SoldierLifecycleModel(null, _scheduler, SoldierLifecycleSettings.CreateDefault()));
            Assert.Throws<ArgumentNullException>(() => new SoldierLifecycleModel(_bus, null, SoldierLifecycleSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Rebuild(SoldierLifecycleSettings settings)
        {
            _states.Dispose();
            _model.Dispose();
            _model = new SoldierLifecycleModel(_bus, _scheduler, settings);
            _states = new StateSpy(_bus, _clock);
        }

        private void Spawn(EntityId id, Vector3 position = default)
        {
            _bus.Publish(new EntitySpawned(id, EntityKind.Soldier, 100f, position));
        }

        private void ApplyDamage(EntityId id, float health01After)
        {
            _bus.Publish(new DamageApplied(
                id, EntityKind.Soldier, 10f, 1f, health01After, DamageKind.Bullet, Vector3.zero, Vector3.forward));
        }

        private void Die(EntityId id)
        {
            _bus.Publish(new EntityDied(id, EntityKind.Soldier, DamageKind.Bullet, Vector3.zero, Vector3.forward));
        }

        private void Shoot(EntityId id, float amount)
        {
            _bus.Publish(new DamageRequested(
                id, amount, DamageKind.Bullet, Vector3.zero, Vector3.forward, Vector3.zero, EntityId.None));
        }

        private SoldierState State(EntityId id)
        {
            Assert.That(_model.TryGetState(id, out SoldierState state), Is.True, "el soldado debería seguir en seguimiento");
            return state;
        }

        /// <summary>Avanza el reloj en pasos de 10 ms, como cuadros reales, y ejecuta el planificador.</summary>
        private void Advance(float seconds)
        {
            int steps = Mathf.RoundToInt(seconds / Step);
            for (int i = 0; i < steps; i++)
            {
                _clock.Advance(Step);
                _scheduler.Tick(Step);
            }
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

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnMessage(in T message)
            {
                Received.Add(message);
            }
        }

        /// <summary>Espía de SoldierStateChanged con el instante del reloj en que llegó cada uno.</summary>
        private sealed class StateSpy : IDisposable
        {
            public readonly List<SoldierStateChanged> Facts = new List<SoldierStateChanged>();
            public readonly List<string> Names = new List<string>();
            public readonly List<float> Times = new List<float>();
            private readonly ManualClock _clock;
            private readonly ISubscription _subscription;

            public StateSpy(IDomainBus bus, ManualClock clock)
            {
                _clock = clock;
                _subscription = bus.Subscribe<SoldierStateChanged>(OnState);
            }

            public void Clear()
            {
                Facts.Clear();
                Names.Clear();
                Times.Clear();
            }

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnState(in SoldierStateChanged fact)
            {
                Facts.Add(fact);
                Names.Add(fact.State.ToString());
                Times.Add(_clock.Time);
            }
        }
    }
}
