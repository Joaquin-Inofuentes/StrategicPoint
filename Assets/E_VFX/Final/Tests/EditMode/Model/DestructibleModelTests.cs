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
    /// DestructibleModel con un DomainBus real y un espía de hechos propio. Una prueba por regla de la tabla del
    /// anexo B (sección 5) y por cada necesidad de estación (SH-OP-01, SH-TR-02, EC-03, EC-01).
    /// </summary>
    [Category("Model")]
    public sealed class DestructibleModelTests
    {
        private static readonly EntityId Wall = new EntityId(10);
        private static readonly EntityId Window = new EntityId(11);

        private ListLog _log;
        private DomainBus _bus;
        private DestructibleModel _model;
        private Spy<DestructibleStageChanged> _stages;
        private Spy<DestructibleDestroyed> _destroyed;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            Build(DestructibleSettings.CreateDefault());
        }

        [TearDown]
        public void TearDown()
        {
            _stages.Dispose();
            _destroyed.Dispose();
            _model.Dispose();
            Assert.That(_log.Errors.Count, Is.EqualTo(0), "el bus registró errores: " + string.Join(" | ", _log.Errors));
        }

        // ---------------------------------------------------------------- etapa = función de la integridad por umbrales

        [TestCase(0f, 0)]
        [TestCase(33f, 0)]
        [TestCase(34f, 1)]
        [TestCase(66f, 1)]
        [TestCase(67f, 2)]
        [TestCase(99f, 2)]
        [TestCase(100f, 3)]
        public void Stage_WithFourStages_FollowsTheThresholds_1_066_033_0(float damage, int expectedStage)
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            if (damage > 0f)
            {
                Damage(Wall, damage, DamageKind.Bullet);
            }

            Assert.That(_model.StageOf(Wall), Is.EqualTo(expectedStage));
        }

        [TestCase(3, 10f, 0)]
        [TestCase(3, 20f, 1)]
        [TestCase(3, 30f, 2)]
        [TestCase(2, 99f, 0)]
        [TestCase(2, 100f, 1)]
        [TestCase(6, 19f, 0)]
        [TestCase(6, 21f, 1)]
        [TestCase(6, 41f, 2)]
        [TestCase(6, 61f, 3)]
        [TestCase(6, 81f, 4)]
        [TestCase(6, 100f, 5)]
        public void Stage_IsGeneralizedToAnyStageCount_WithEvenThresholds(int stageCount, float damage, int expectedStage)
        {
            Register(Wall, SurfaceKind.Concrete, stageCount == 3 ? 30f : 100f, stageCount);

            Damage(Wall, damage, DamageKind.Bullet);

            Assert.That(_model.StageOf(Wall), Is.EqualTo(expectedStage));
        }

        [Test]
        public void Stage_StartsAtZero_AndRegisteringPublishesNothing()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Assert.That(_model.StageOf(Wall), Is.EqualTo(0));
            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(1f));
            Assert.That(_stages.Received.Count, Is.EqualTo(0));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void StageChanged_IsPublishedOnlyWhenTheStageChanges()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(Wall, 12f, DamageKind.Bullet);   // .88
            Damage(Wall, 12f, DamageKind.Bullet);   // .76
            Assert.That(_stages.Received.Count, Is.EqualTo(0));
            Damage(Wall, 12f, DamageKind.Bullet);   // .64 -> etapa 1

            Assert.That(_stages.Received.Count, Is.EqualTo(1));
            Assert.That(_stages.Last.Stage, Is.EqualTo(1));
            Assert.That(_stages.Last.StageCount, Is.EqualTo(4));
            Assert.That(_stages.Last.Integrity01, Is.EqualTo(0.64f).Within(1e-5f));
        }

        [Test]
        public void StageChanged_CanBePublishedOnEveryHit_KeepingTheStage()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.PublishOnEveryHit = true;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(Wall, 12f, DamageKind.Bullet);
            Damage(Wall, 12f, DamageKind.Bullet);
            Damage(Wall, 12f, DamageKind.Bullet);

            Assert.That(_stages.Received.Count, Is.EqualTo(3));
            Assert.That(_stages.Received[0].Stage, Is.EqualTo(0));
            Assert.That(_stages.Received[0].Integrity01, Is.EqualTo(0.88f).Within(1e-5f));
            Assert.That(_stages.Received[1].Stage, Is.EqualTo(0));
            Assert.That(_stages.Received[2].Stage, Is.EqualTo(1));
        }

        [Test]
        public void StageChanged_EveryHit_DoesNotPublishForADamageThatChangesNothing()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.PublishOnEveryHit = true;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(Wall, 0f, DamageKind.Bullet);
            Damage(Wall, -4f, DamageKind.Bullet);

            Assert.That(_stages.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void StageChanged_AJumpOverSeveralStages_PublishesOneEventWithTheFinalStage()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(Wall, 80f, DamageKind.Explosion);   // .2 -> de la etapa 0 a la 2

            Assert.That(_stages.Received.Count, Is.EqualTo(1));
            Assert.That(_stages.Last.Stage, Is.EqualTo(2));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(0));
        }

        [Test]
        public void StageChanged_CarriesThePointDirectionAndCauseOfTheDamageThatCausedIt()
        {
            Register(Wall, SurfaceKind.Wood, 100f, 4);
            var point = new Vector3(0.5f, 1.25f, -2f);
            var direction = new Vector3(0f, 0f, 1f);

            _bus.Publish(new DamageRequested(Wall, 40f, DamageKind.Explosion, point, direction, Vector3.zero, EntityId.None));

            DestructibleStageChanged fact = _stages.Last;
            Assert.That(fact.Id, Is.EqualTo(Wall));
            Assert.That(fact.Material, Is.EqualTo(SurfaceKind.Wood));
            Assert.That(fact.Point, Is.EqualTo(point));
            Assert.That(fact.Direction, Is.EqualTo(direction));
            Assert.That(fact.Cause, Is.EqualTo(DamageKind.Explosion));
        }

        [Test]
        public void StageChanged_SequentialStages_ComeInOrder_1_2_3_WithoutSkipping()
        {
            // EC-03: etapas 0 -> 1 (daño) -> 2 (quemado) -> 3 (colapso), en orden.
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(Wall, 34f, DamageKind.Bullet);
            Damage(Wall, 33f, DamageKind.Fire);
            Damage(Wall, 33f, DamageKind.Explosion);

            Assert.That(StageNumbers(_stages.Received), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(_stages.Received[1].Cause, Is.EqualTo(DamageKind.Fire));
        }

        // ---------------------------------------------------------------- no retrocede

        [Test]
        public void Stage_NeverGoesBack_UnderRandomDamageAndBurn()
        {
            var random = new XorShiftRandom(20260101);
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.PublishOnEveryHit = true;
            Rebuild(settings);
            for (int run = 0; run < 20; run++)
            {
                var id = new EntityId(100 + run);
                Register(id, SurfaceKind.Concrete, 100f, 4);
                int lastStage = 0;
                float lastIntegrity = 1f;
                for (int step = 0; step < 40 && !_model.IsDestroyed(id); step++)
                {
                    if (random.Value01() < 0.5f)
                    {
                        Damage(id, random.Range(0f, 12f), (DamageKind)random.Range(0, 5));
                    }
                    else
                    {
                        _bus.Publish(new BurnProgressChanged(id, random.Range(0f, 1f), 0.5f));
                    }

                    Assert.That(_model.StageOf(id), Is.GreaterThanOrEqualTo(lastStage), "etapa en la corrida " + run);
                    Assert.That(_model.Integrity01Of(id), Is.LessThanOrEqualTo(lastIntegrity + 1e-6f), "integridad en la corrida " + run);
                    lastStage = _model.StageOf(id);
                    lastIntegrity = _model.Integrity01Of(id);
                }
            }

            var perEntity = new Dictionary<int, int>();
            foreach (DestructibleStageChanged fact in _stages.Received)
            {
                if (perEntity.TryGetValue(fact.Id.Value, out int previous))
                {
                    Assert.That(fact.Stage, Is.GreaterThanOrEqualTo(previous), "etapas publicadas de " + fact.Id);
                }

                perEntity[fact.Id.Value] = fact.Stage;
            }
        }

        [Test]
        public void Stage_NegativeOrZeroDamage_DoesNotHealOrChangeAnything()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            Damage(Wall, 50f, DamageKind.Bullet);
            float before = _model.Integrity01Of(Wall);

            Damage(Wall, -30f, DamageKind.Bullet);
            Damage(Wall, 0f, DamageKind.Bullet);

            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- destruido

        [Test]
        public void Destroyed_IsPublishedOnceWhenIntegrityReachesZero_AfterTheFinalStage()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            var order = new List<string>();
            using (_bus.Subscribe<DestructibleStageChanged>((in DestructibleStageChanged f) => order.Add("Stage" + f.Stage)))
            using (_bus.Subscribe<DestructibleDestroyed>((in DestructibleDestroyed f) => order.Add("Destroyed")))
            {
                Damage(Wall, 100f, DamageKind.Explosion);
                Damage(Wall, 100f, DamageKind.Explosion);
            }

            Assert.That(order, Is.EqualTo(new[] { "Stage3", "Destroyed" }));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
            Assert.That(_destroyed.Last.Id, Is.EqualTo(Wall));
            Assert.That(_destroyed.Last.Cause, Is.EqualTo(DamageKind.Explosion));
            Assert.That(_destroyed.Last.Material, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_stages.Last.Integrity01, Is.EqualTo(0f));
            Assert.That(_model.IsDestroyed(Wall), Is.True);
        }

        [Test]
        public void Destroyed_PositionIsTheRegisteredOne_OrTheLatestTargetPosition()
        {
            var registered = new Vector3(4f, 0f, 1f);
            _bus.Publish(new DestructibleRegistered(Wall, SurfaceKind.Concrete, 100f, 4, registered));

            Damage(Wall, 100f, DamageKind.Bullet);

            Assert.That(_destroyed.Last.Position, Is.EqualTo(registered));
        }

        [Test]
        public void Destroyed_IgnoresAnyFurtherDamageOrBurn()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            Damage(Wall, 100f, DamageKind.Bullet);
            int stages = _stages.Received.Count;

            Damage(Wall, 50f, DamageKind.Bullet);
            _bus.Publish(new BurnProgressChanged(Wall, 1f, 1f));

            Assert.That(_stages.Received.Count, Is.EqualTo(stages));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Destroyed_StageEqualsStageCountMinusOne_ForAnyStageCount()
        {
            Register(Wall, SurfaceKind.Glass, 30f, 3);

            Damage(Wall, 30f, DamageKind.Explosion);

            Assert.That(_stages.Last.Stage, Is.EqualTo(2));
            Assert.That(_stages.Last.StageCount, Is.EqualTo(3));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- multiplicadores por material y tipo de daño

        [TestCase(SurfaceKind.Dirt)]
        [TestCase(SurfaceKind.Grass)]
        [TestCase(SurfaceKind.Wood)]
        [TestCase(SurfaceKind.Concrete)]
        [TestCase(SurfaceKind.Metal)]
        [TestCase(SurfaceKind.Glass)]
        [TestCase(SurfaceKind.Flesh)]
        [TestCase(SurfaceKind.Water)]
        [TestCase(SurfaceKind.Snow)]
        public void MaterialMultiplier_ScalesOnlyThatMaterial(SurfaceKind scaled)
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.DirtMultiplier = scaled == SurfaceKind.Dirt ? 2f : 1f;
            settings.GrassMultiplier = scaled == SurfaceKind.Grass ? 2f : 1f;
            settings.WoodMultiplier = scaled == SurfaceKind.Wood ? 2f : 1f;
            settings.ConcreteMultiplier = scaled == SurfaceKind.Concrete ? 2f : 1f;
            settings.MetalMultiplier = scaled == SurfaceKind.Metal ? 2f : 1f;
            settings.GlassMultiplier = scaled == SurfaceKind.Glass ? 2f : 1f;
            settings.FleshMultiplier = scaled == SurfaceKind.Flesh ? 2f : 1f;
            settings.WaterMultiplier = scaled == SurfaceKind.Water ? 2f : 1f;
            settings.SnowMultiplier = scaled == SurfaceKind.Snow ? 2f : 1f;
            Rebuild(settings);

            foreach (SurfaceKind material in (SurfaceKind[])Enum.GetValues(typeof(SurfaceKind)))
            {
                var id = new EntityId(200 + (int)material);
                Register(id, material, 100f, 4);
                Damage(id, 10f, DamageKind.Bullet);
                float expected = material == scaled ? 0.8f : 0.9f;
                Assert.That(_model.Integrity01Of(id), Is.EqualTo(expected).Within(1e-5f), material.ToString());
            }
        }

        [TestCase(DamageKind.Bullet)]
        [TestCase(DamageKind.Explosion)]
        [TestCase(DamageKind.Fire)]
        [TestCase(DamageKind.Melee)]
        [TestCase(DamageKind.Fall)]
        public void DamageKindMultiplier_ScalesOnlyThatKind(DamageKind scaled)
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BulletMultiplier = scaled == DamageKind.Bullet ? 3f : 1f;
            settings.ExplosionMultiplier = scaled == DamageKind.Explosion ? 3f : 1f;
            settings.FireMultiplier = scaled == DamageKind.Fire ? 3f : 1f;
            settings.MeleeMultiplier = scaled == DamageKind.Melee ? 3f : 1f;
            settings.FallMultiplier = scaled == DamageKind.Fall ? 3f : 1f;
            Rebuild(settings);

            foreach (DamageKind kind in (DamageKind[])Enum.GetValues(typeof(DamageKind)))
            {
                var id = new EntityId(300 + (int)kind);
                Register(id, SurfaceKind.Concrete, 100f, 4);
                Damage(id, 10f, kind);
                float expected = kind == scaled ? 0.7f : 0.9f;
                Assert.That(_model.Integrity01Of(id), Is.EqualTo(expected).Within(1e-5f), kind.ToString());
            }
        }

        [Test]
        public void Multipliers_Compose_MaterialTimesDamageKind()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.GlassMultiplier = 2f;
            settings.BulletMultiplier = 0.5f;
            Rebuild(settings);
            Register(Window, SurfaceKind.Glass, 100f, 4);

            Damage(Window, 20f, DamageKind.Bullet);   // 20 x 0,5 x 2 = 20

            Assert.That(_model.Integrity01Of(Window), Is.EqualTo(0.8f).Within(1e-5f));
        }

        // ---------------------------------------------------------------- el fuego baja la integridad

        [Test]
        public void Burn_LowersIntegrity_ByBurnIntegrityLossTimesBurn()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BurnIntegrityLoss = 0.6f;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Wood, 100f, 4);

            _bus.Publish(new BurnProgressChanged(Wall, 0.5f, 0.4f));

            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(0.7f).Within(1e-5f));
        }

        [Test]
        public void Burn_CanChangeTheStage_WithCauseFireAtTheDestructiblePosition()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BurnIntegrityLoss = 1f;
            Rebuild(settings);
            var position = new Vector3(1f, 0f, 2f);
            _bus.Publish(new DestructibleRegistered(Wall, SurfaceKind.Wood, 100f, 4, position));

            _bus.Publish(new BurnProgressChanged(Wall, 0.5f, 0.5f));   // .5 -> etapa 1

            Assert.That(_stages.Received.Count, Is.EqualTo(1));
            Assert.That(_stages.Last.Stage, Is.EqualTo(1));
            Assert.That(_stages.Last.Cause, Is.EqualTo(DamageKind.Fire));
            Assert.That(_stages.Last.Point, Is.EqualTo(position));
            Assert.That(_stages.Last.Direction, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Burn_FullyBurnedWithTotalLoss_DestroysTheDestructible()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BurnIntegrityLoss = 1f;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Wood, 100f, 4);

            _bus.Publish(new BurnProgressChanged(Wall, 1f, 1f));

            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
            Assert.That(_destroyed.Last.Cause, Is.EqualTo(DamageKind.Fire));
        }

        [Test]
        public void Burn_OnlyCountsIncreases_ADecreasingBurnDoesNotHealNorCountTwice()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BurnIntegrityLoss = 0.5f;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Wood, 100f, 4);

            _bus.Publish(new BurnProgressChanged(Wall, 0.8f, 0.8f));
            float afterPeak = _model.Integrity01Of(Wall);
            _bus.Publish(new BurnProgressChanged(Wall, 0.3f, 0.2f));
            _bus.Publish(new BurnProgressChanged(Wall, 0.8f, 0.8f));

            Assert.That(afterPeak, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(afterPeak));
        }

        [Test]
        public void Burn_StacksWithFireDamage()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.BurnIntegrityLoss = 0.4f;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Wood, 100f, 4);

            Damage(Wall, 20f, DamageKind.Fire);
            _bus.Publish(new BurnProgressChanged(Wall, 0.5f, 0.5f));

            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(0.6f).Within(1e-5f));
        }

        [Test]
        public void Burn_OnUnknownId_IsIgnored()
        {
            _bus.Publish(new BurnProgressChanged(new EntityId(999), 1f, 1f));

            Assert.That(_stages.Received.Count, Is.EqualTo(0));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- registro

        [Test]
        public void Damage_OnUnknownEntity_IsIgnored()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);

            Damage(new EntityId(77), 500f, DamageKind.Explosion);
            Damage(EntityId.None, 500f, DamageKind.Explosion);

            Assert.That(_stages.Received.Count, Is.EqualTo(0));
            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(1f));
        }

        [Test]
        public void Register_AgainWithTheSameId_ResetsIntegrityAndStage()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            Damage(Wall, 100f, DamageKind.Bullet);
            Assert.That(_model.IsDestroyed(Wall), Is.True);

            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            Damage(Wall, 40f, DamageKind.Bullet);

            Assert.That(_model.IsDestroyed(Wall), Is.False);
            Assert.That(_model.StageOf(Wall), Is.EqualTo(1));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(-3)]
        public void Register_WithLessThanTwoStages_UsesTheDefaultStageCount(int stageCount)
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.DefaultStageCount = 5;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Concrete, 100f, stageCount);

            Damage(Wall, 100f, DamageKind.Bullet);

            Assert.That(_stages.Last.StageCount, Is.EqualTo(5));
            Assert.That(_stages.Last.Stage, Is.EqualTo(4));
        }

        [Test]
        public void Register_WithoutMaxHealth_UsesTheDefaultMaxHealth()
        {
            DestructibleSettings settings = DestructibleSettings.CreateDefault();
            settings.DefaultMaxHealth = 50f;
            Rebuild(settings);
            Register(Wall, SurfaceKind.Concrete, 0f, 4);

            Damage(Wall, 25f, DamageKind.Bullet);

            Assert.That(_model.Integrity01Of(Wall), Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void Register_WithNoneId_IsIgnored()
        {
            Register(EntityId.None, SurfaceKind.Concrete, 100f, 4);

            Assert.That(_model.Count, Is.EqualTo(0));
        }

        [Test]
        public void Settings_ZeroFields_FallBackToDefaults()
        {
            using var model = new DestructibleModel(new DomainBus(_log), default(DestructibleSettings));

            Assert.That(model.Settings.DefaultMaxHealth, Is.EqualTo(100f));
            Assert.That(model.Settings.DefaultStageCount, Is.EqualTo(4));
            Assert.That(model.Settings.BurnIntegrityLoss, Is.EqualTo(0.3f).Within(1e-6f));
            Assert.That(model.Settings.BulletMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.GlassMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.SnowMultiplier, Is.EqualTo(1f));
            Assert.That(model.Settings.PublishOnEveryHit, Is.False);
        }

        // ---------------------------------------------------------------- estaciones

        [Test]
        public void Station_ShOp01_ConcreteWall_BulletsExplosionFireAndTheFinalHit()
        {
            // SH-OP-01: 0,5 registro (Concrete, 100, 4 etapas); 3 balas de 12; explosión de 45; encendido; daño de 40.
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            Damage(Wall, 12f, DamageKind.Bullet);
            Damage(Wall, 12f, DamageKind.Bullet);
            Damage(Wall, 12f, DamageKind.Bullet);
            Assert.That(_model.StageOf(Wall), Is.EqualTo(1));
            Damage(Wall, 45f, DamageKind.Explosion);
            Assert.That(_model.StageOf(Wall), Is.EqualTo(2));
            _bus.Publish(new BurnProgressChanged(Wall, 0.3f, 0.6f));
            Assert.That(_model.StageOf(Wall), Is.EqualTo(2));
            Assert.That(_model.IsDestroyed(Wall), Is.False);

            Damage(Wall, 40f, DamageKind.Bullet);

            Assert.That(StageNumbers(_stages.Received), Is.EqualTo(new[] { 1, 2, 3 }));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Station_ShTr02_GlassPane_ThreeStages_TwoBulletsThenTheExplosionShatters()
        {
            // SH-TR-02: vidrio de 30, 3 etapas; balas de 10 (1,0 y 2,2 s) y explosión de 30 (3,5 s).
            Register(Window, SurfaceKind.Glass, 30f, 3);

            Damage(Window, 10f, DamageKind.Bullet);
            Assert.That(_stages.Received.Count, Is.EqualTo(0));
            Damage(Window, 10f, DamageKind.Bullet);
            Assert.That(_stages.Received.Count, Is.EqualTo(1));
            Assert.That(_stages.Last.Stage, Is.EqualTo(1));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(0));
            Damage(Window, 30f, DamageKind.Explosion);

            Assert.That(_stages.Last.Stage, Is.EqualTo(2));
            Assert.That(_destroyed.Received.Count, Is.EqualTo(1));
            Assert.That(_destroyed.Last.Material, Is.EqualTo(SurfaceKind.Glass));
        }

        [Test]
        public void Station_Ec01_SeveralWallsReactIndependently_ToTheSameExplosionDamage()
        {
            // EC-01: dos muros destruibles dentro del radio reciben daño propio y cada uno cambia de etapa.
            var wallA = new EntityId(1);
            var wallB = new EntityId(2);
            Register(wallA, SurfaceKind.Concrete, 100f, 4);
            Register(wallB, SurfaceKind.Concrete, 100f, 4);

            Damage(wallA, 50f, DamageKind.Explosion);
            Damage(wallB, 70f, DamageKind.Explosion);

            Assert.That(_model.StageOf(wallA), Is.EqualTo(1));
            Assert.That(_model.StageOf(wallB), Is.EqualTo(2));
            Assert.That(_stages.Received.Count, Is.EqualTo(2));
            Assert.That(_stages.Received[0].Id, Is.EqualTo(wallA));
            Assert.That(_stages.Received[1].Id, Is.EqualTo(wallB));
        }

        // ---------------------------------------------------------------- ciclo de vida del modelo

        [Test]
        public void Dispose_ReleasesEverySubscription_AndStopsReacting()
        {
            Register(Wall, SurfaceKind.Concrete, 100f, 4);
            int withModel = _bus.SubscriptionCount;

            _model.Dispose();
            Damage(Wall, 100f, DamageKind.Bullet);

            Assert.That(withModel - _bus.SubscriptionCount, Is.EqualTo(3));
            Assert.That(_stages.Received.Count, Is.EqualTo(0));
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
            Assert.Throws<ArgumentNullException>(() => new DestructibleModel(null, DestructibleSettings.CreateDefault()));
        }

        // ---------------------------------------------------------------- ayudas

        private void Build(DestructibleSettings settings)
        {
            _bus = new DomainBus(_log);
            _model = new DestructibleModel(_bus, settings);
            _stages = new Spy<DestructibleStageChanged>(_bus);
            _destroyed = new Spy<DestructibleDestroyed>(_bus);
        }

        private void Rebuild(DestructibleSettings settings)
        {
            _stages.Dispose();
            _destroyed.Dispose();
            _model.Dispose();
            Build(settings);
        }

        private void Register(EntityId id, SurfaceKind material, float maxHealth, int stageCount)
        {
            _bus.Publish(new DestructibleRegistered(id, material, maxHealth, stageCount, Vector3.zero));
        }

        private void Damage(EntityId target, float amount, DamageKind kind)
        {
            _bus.Publish(new DamageRequested(target, amount, kind, Vector3.zero, Vector3.forward, Vector3.zero, EntityId.None));
        }

        private static int[] StageNumbers(List<DestructibleStageChanged> facts)
        {
            var numbers = new int[facts.Count];
            for (int i = 0; i < facts.Count; i++)
            {
                numbers[i] = facts[i].Stage;
            }

            return numbers;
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
    }
}
