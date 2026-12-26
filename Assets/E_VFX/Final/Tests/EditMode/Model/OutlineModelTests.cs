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
    /// OutlineModel con un DomainBus real y un espía de hechos propio. Una prueba por regla de la tabla del anexo B
    /// (sección 5) y por cada necesidad de la estación SH-EL-01.
    /// </summary>
    [Category("Model")]
    public sealed class OutlineModelTests
    {
        private static readonly EntityId Enemy = new EntityId(1);
        private static readonly EntityId Weapon = new EntityId(2);

        private ListLog _log;
        private DomainBus _bus;
        private OutlineModel _model;
        private Spy<OutlineStateChanged> _states;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            Build(OutlineSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _states.Dispose();
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus registró errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- registro

        [Test]
        public void Register_PublishesAnEnabledStateWithoutHighlight_WithTheCategory()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));

            Assert.That(_states.Received.Count, Is.EqualTo(1));
            OutlineStateChanged fact = _states.Last;
            Assert.That(fact.Id, Is.EqualTo(Enemy));
            Assert.That(fact.Category, Is.EqualTo(OutlineCategory.Enemy));
            Assert.That(fact.Enabled, Is.True);
            Assert.That(fact.Boost01, Is.EqualTo(0f));
            Assert.That(_model.IsRegistered(Enemy), Is.True);
            Assert.That(_model.PriorityOf(Enemy), Is.EqualTo(5));
        }

        [TestCase(OutlineCategory.Ally)]
        [TestCase(OutlineCategory.Item)]
        [TestCase(OutlineCategory.Weapon)]
        [TestCase(OutlineCategory.Objective)]
        [TestCase(OutlineCategory.Enemy)]
        [TestCase(OutlineCategory.EnemyElite)]
        public void Register_EveryCategory_IsKept(OutlineCategory category)
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, category, 0));

            Assert.That(_states.Last.Category, Is.EqualTo(category));
        }

        [Test]
        public void Register_WithCategoryNone_IsIgnored()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.None, 1));

            Assert.That(_states.Received.Count, Is.EqualTo(0));
            Assert.That(_model.IsRegistered(Enemy), Is.False);
        }

        [Test]
        public void Register_WithNoneId_IsIgnored()
        {
            _bus.Publish(new OutlineTargetRegistered(EntityId.None, OutlineCategory.Enemy, 1));

            Assert.That(_model.Count, Is.EqualTo(0));
            Assert.That(_states.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Register_AgainWithTheSameId_UpdatesCategoryAndPriority_KeepingTheHighlight()
        {
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));
            _bus.Publish(new OutlineHighlightRequested(Weapon, true));

            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Objective, 9));

            Assert.That(_model.Count, Is.EqualTo(1));
            Assert.That(_states.Last.Category, Is.EqualTo(OutlineCategory.Objective));
            Assert.That(_states.Last.Boost01, Is.EqualTo(1f));
            Assert.That(_model.PriorityOf(Weapon), Is.EqualTo(9));
        }

        [Test]
        public void Register_BeyondMaxTargets_IsIgnored_ButUpdatingAKnownOneStillWorks()
        {
            OutlineSettings settings = OutlineSettings.CreateDefault();
            settings.MaxTargets = 3;
            Rebuild(settings);
            for (int i = 1; i <= 5; i++)
            {
                _bus.Publish(new OutlineTargetRegistered(new EntityId(i), OutlineCategory.Item, i));
            }

            Assert.That(_model.Count, Is.EqualTo(3));
            Assert.That(_model.IsRegistered(new EntityId(4)), Is.False);
            Assert.That(_states.Received.Count, Is.EqualTo(3));

            _bus.Publish(new OutlineTargetRegistered(new EntityId(2), OutlineCategory.Weapon, 7));
            Assert.That(_states.Received.Count, Is.EqualTo(4));
        }

        // ---------------------------------------------------------------- realce on/off (0 o 1)

        [Test]
        public void Highlight_On_PublishesBoostOne_AndOff_PublishesBoostZero()
        {
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));
            _states.Clear();

            _bus.Publish(new OutlineHighlightRequested(Weapon, true));
            _bus.Publish(new OutlineHighlightRequested(Weapon, false));

            Assert.That(_states.Received.Count, Is.EqualTo(2));
            Assert.That(_states.Received[0].Boost01, Is.EqualTo(1f));
            Assert.That(_states.Received[0].Enabled, Is.True);
            Assert.That(_states.Received[0].Category, Is.EqualTo(OutlineCategory.Weapon));
            Assert.That(_states.Received[1].Boost01, Is.EqualTo(0f));
        }

        [Test]
        public void Highlight_RepeatedRequestWithTheSameValue_DoesNotRepublish()
        {
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));
            _states.Clear();

            _bus.Publish(new OutlineHighlightRequested(Weapon, true));
            _bus.Publish(new OutlineHighlightRequested(Weapon, true));
            _bus.Publish(new OutlineHighlightRequested(Weapon, false));
            _bus.Publish(new OutlineHighlightRequested(Weapon, false));

            Assert.That(_states.Received.Count, Is.EqualTo(2));
        }

        [Test]
        public void Highlight_OnAnUnknownTarget_IsIgnored()
        {
            _bus.Publish(new OutlineHighlightRequested(new EntityId(42), true));

            Assert.That(_states.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Highlight_TheBoostIsAlwaysZeroOrOne_UnderRandomRequests()
        {
            var random = new XorShiftRandom(77);
            for (int i = 1; i <= 6; i++)
            {
                _bus.Publish(new OutlineTargetRegistered(new EntityId(i), (OutlineCategory)i, i));
            }

            for (int step = 0; step < 300; step++)
            {
                var id = new EntityId(random.Range(1, 7));
                _bus.Publish(new OutlineHighlightRequested(id, random.Value01() < 0.5f));
            }

            foreach (OutlineStateChanged fact in _states.Received)
            {
                Assert.That(fact.Boost01 == 0f || fact.Boost01 == 1f, Is.True, "realce " + fact.Boost01);
            }
        }

        [Test]
        public void Highlight_UsesTheConfiguredBoost()
        {
            OutlineSettings settings = OutlineSettings.CreateDefault();
            settings.HighlightBoost01 = 0.5f;
            Rebuild(settings);
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));

            _bus.Publish(new OutlineHighlightRequested(Weapon, true));

            Assert.That(_states.Last.Boost01, Is.EqualTo(0.5f));
            Assert.That(_model.BoostOf(Weapon), Is.EqualTo(0.5f));
        }

        // ---------------------------------------------------------------- se deshabilita al morir la entidad

        [Test]
        public void Death_OfARegisteredEntity_DisablesItsOutline()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _states.Clear();

            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.forward));

            Assert.That(_states.Received.Count, Is.EqualTo(1));
            Assert.That(_states.Last.Id, Is.EqualTo(Enemy));
            Assert.That(_states.Last.Enabled, Is.False);
            Assert.That(_states.Last.Boost01, Is.EqualTo(0f));
            Assert.That(_states.Last.Category, Is.EqualTo(OutlineCategory.Enemy));
            Assert.That(_model.IsEnabled(Enemy), Is.False);
        }

        [Test]
        public void Death_ClearsAnActiveHighlight()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _bus.Publish(new OutlineHighlightRequested(Enemy, true));

            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Fire, Vector3.zero, Vector3.zero));

            Assert.That(_model.BoostOf(Enemy), Is.EqualTo(0f));
            Assert.That(_states.Last.Boost01, Is.EqualTo(0f));
        }

        [Test]
        public void Death_OfAnEntityWithoutOutline_PublishesNothing()
        {
            _bus.Publish(new EntityDied(new EntityId(50), EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));

            Assert.That(_states.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Death_Twice_DisablesOnlyOnce()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _states.Clear();

            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));
            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));

            Assert.That(_states.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Death_ADisabledTargetNoLongerAcceptsHighlight()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));
            _states.Clear();

            _bus.Publish(new OutlineHighlightRequested(Enemy, true));

            Assert.That(_states.Received.Count, Is.EqualTo(0));
            Assert.That(_model.BoostOf(Enemy), Is.EqualTo(0f));
        }

        [Test]
        public void Death_OnlyTheDeadEntityIsDisabled()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));

            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));

            Assert.That(_model.IsEnabled(Enemy), Is.False);
            Assert.That(_model.IsEnabled(Weapon), Is.True);
        }

        // ---------------------------------------------------------------- baja

        [Test]
        public void Unregister_PublishesDisabled_AndFreesTheSlot()
        {
            _bus.Publish(new OutlineTargetRegistered(Weapon, OutlineCategory.Weapon, 1));
            _bus.Publish(new OutlineHighlightRequested(Weapon, true));
            _states.Clear();

            _bus.Publish(new OutlineTargetUnregistered(Weapon));

            Assert.That(_states.Received.Count, Is.EqualTo(1));
            Assert.That(_states.Last.Enabled, Is.False);
            Assert.That(_states.Last.Boost01, Is.EqualTo(0f));
            Assert.That(_model.IsRegistered(Weapon), Is.False);

            _bus.Publish(new OutlineHighlightRequested(Weapon, true));
            Assert.That(_states.Received.Count, Is.EqualTo(1), "ya no se puede realzar");
        }

        [Test]
        public void Unregister_OfAnUnknownTarget_IsIgnored()
        {
            _bus.Publish(new OutlineTargetUnregistered(new EntityId(9)));

            Assert.That(_states.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void Unregister_ThenRegisterAgain_StartsClean()
        {
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 5));
            _bus.Publish(new EntityDied(Enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));
            _bus.Publish(new OutlineTargetUnregistered(Enemy));
            _states.Clear();

            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.EnemyElite, 8));

            Assert.That(_states.Last.Enabled, Is.True);
            Assert.That(_states.Last.Boost01, Is.EqualTo(0f));
            Assert.That(_states.Last.Category, Is.EqualTo(OutlineCategory.EnemyElite));
        }

        // ---------------------------------------------------------------- ajustes

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new OutlineModel(new DomainBus(_log), default(OutlineSettings));

            Assert.That(model.Settings.MaxTargets, Is.EqualTo(OutlineSettings.DefaultMaxTargets));
            Assert.That(model.Settings.HighlightBoost01, Is.EqualTo(1f));
        }

        // ---------------------------------------------------------------- estación SH-EL-01

        [Test]
        public void Station_ShEl01_SixCategories_HoverOnTheWeapon_AndTheEnemyDies()
        {
            // 0,3 registra los 6; 4,0 realce sobre el arma (hover simulado); 5,5 muere el enemigo.
            var ally = new EntityId(10);
            var item = new EntityId(11);
            var weapon = new EntityId(12);
            var objective = new EntityId(13);
            var enemy = new EntityId(14);
            var elite = new EntityId(15);
            _bus.Publish(new OutlineTargetRegistered(ally, OutlineCategory.Ally, 2));
            _bus.Publish(new OutlineTargetRegistered(item, OutlineCategory.Item, 1));
            _bus.Publish(new OutlineTargetRegistered(weapon, OutlineCategory.Weapon, 3));
            _bus.Publish(new OutlineTargetRegistered(objective, OutlineCategory.Objective, 4));
            _bus.Publish(new OutlineTargetRegistered(enemy, OutlineCategory.Enemy, 5));
            _bus.Publish(new OutlineTargetRegistered(elite, OutlineCategory.EnemyElite, 6));
            Assert.That(_states.Received.Count, Is.EqualTo(6));
            for (int i = 0; i < 6; i++)
            {
                Assert.That(_states.Received[i].Enabled, Is.True);
                Assert.That(_states.Received[i].Category, Is.EqualTo((OutlineCategory)(i + 1)));
            }

            _bus.Publish(new OutlineHighlightRequested(weapon, true));
            Assert.That(_states.Last.Id, Is.EqualTo(weapon));
            Assert.That(_states.Last.Boost01, Is.EqualTo(1f));

            _bus.Publish(new EntityDied(enemy, EntityKind.Enemy, DamageKind.Bullet, Vector3.zero, Vector3.zero));
            Assert.That(_states.Last.Id, Is.EqualTo(enemy));
            Assert.That(_states.Last.Enabled, Is.False);
            Assert.That(_model.IsEnabled(weapon), Is.True);
            Assert.That(_model.BoostOf(weapon), Is.EqualTo(1f));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_ReleasesEverySubscription_AndStopsReacting()
        {
            int withModel = _bus.SubscriptionCount;

            _model.Dispose();
            _bus.Publish(new OutlineTargetRegistered(Enemy, OutlineCategory.Enemy, 1));

            Assert.That(withModel - _bus.SubscriptionCount, Is.EqualTo(4));
            Assert.That(_states.Received.Count, Is.EqualTo(0));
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
            Assert.Throws<ArgumentNullException>(() => new OutlineModel(null, OutlineSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Build(OutlineSettings settings)
        {
            _bus = new DomainBus(_log);
            _model = new OutlineModel(_bus, settings);
            _states = new Spy<OutlineStateChanged>(_bus);
        }

        private void Rebuild(OutlineSettings settings)
        {
            _states.Dispose();
            _model.Dispose();
            Build(settings);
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

            public void Clear()
            {
                Received.Clear();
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
    }
}
