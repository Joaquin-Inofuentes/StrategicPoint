// VFXFinal · A6 · contrato v1
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode.Effects
{
    /// <summary>
    /// PS-04 Salpicadura de sangre: controller, cálculo del plan de la vista y escenario, sin Unity (corren en
    /// VfxTestRunner). Los que leen los grafos generados (<c>[Category("Unity")]</c>) se ignoran fuera del Editor.
    /// </summary>
    [TestFixture]
    [Category("Ps04_SalpicaduraSangre")]
    public sealed class Ps04_SalpicaduraSangreTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
        }

        // ---------------------------------------------------------------- controller

        [TestCase(20f, 0.3333333f)]
        [TestCase(30f, 0.5f)]
        [TestCase(60f, 1f)]
        [TestCase(150f, 1f)]
        [TestCase(3f, 0.1f)]
        public void Controller_AmountFromDamage(float damage, float expected)
        {
            using var controller = NewController();
            var received = Record();

            PublishDamage(EntityKind.Soldier, damage, DamageKind.Bullet, new Vector3(0f, 0f, 2f));

            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Amount01, Is.EqualTo(expected).Within(1e-4f));
        }

        [TestCase(EntityKind.Player)]
        [TestCase(EntityKind.Soldier)]
        [TestCase(EntityKind.Enemy)]
        public void Controller_BleedingTargets_Publish(EntityKind kind)
        {
            using var controller = NewController();
            var received = Record();

            PublishDamage(kind, 20f, DamageKind.Explosion, Vector3.forward);

            Assert.That(received.Count, Is.EqualTo(1));
        }

        [TestCase(EntityKind.Destructible)]
        [TestCase(EntityKind.Flammable)]
        [TestCase(EntityKind.Prop)]
        [TestCase(EntityKind.Ally)]
        public void Controller_NonBleedingTargets_AreIgnored(EntityKind kind)
        {
            using var controller = NewController();
            var received = Record();

            PublishDamage(kind, 40f, DamageKind.Bullet, Vector3.forward);

            Assert.That(received, Is.Empty);
        }

        [TestCase(DamageKind.Fire)]
        [TestCase(DamageKind.Fall)]
        public void Controller_FireAndFall_DoNotSplash(DamageKind kind)
        {
            using var controller = NewController();
            var received = Record();

            PublishDamage(EntityKind.Soldier, 40f, kind, Vector3.forward);

            Assert.That(received, Is.Empty);
        }

        [Test]
        public void Controller_CueCarriesPointAndNormalizedDirection()
        {
            using var controller = NewController();
            var received = Record();
            var point = new Vector3(1f, 1.5f, 2f);

            _domain.Publish(new DamageApplied(new EntityId(3), EntityKind.Enemy, 25f, 1f, 0.75f, DamageKind.Bullet, point, new Vector3(0f, 0f, 5f)));

            Assert.That(received[0].Position, Is.EqualTo(point));
            Assert.That(received[0].Direction.z, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(received[0].Direction.sqrMagnitude, Is.EqualTo(1f).Within(1e-4f));
        }

        [Test]
        public void Controller_ZeroDirection_FallsBackToForward()
        {
            using var controller = NewController();
            var received = Record();

            PublishDamage(EntityKind.Soldier, 25f, DamageKind.Melee, Vector3.zero);

            Assert.That(received[0].Direction, Is.EqualTo(new Vector3(0f, 0f, 1f)));
        }

        [Test]
        public void Controller_FleshImpactWithoutEntity_Publishes()
        {
            using var controller = NewController();
            var received = Record();

            _domain.Publish(new BulletImpactResolved(new Vector3(0f, 1f, 0f), Vector3.back, SurfaceKind.Flesh, EntityId.None, Vector3.forward));

            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Amount01, Is.EqualTo(Ps04_SalpicaduraSangreControllerSettings.CreateDefault().FleshImpactAmount01));
        }

        [Test]
        public void Controller_FleshImpactWithEntity_IsNotDuplicated()
        {
            using var controller = NewController();
            var received = Record();

            _domain.Publish(new BulletImpactResolved(Vector3.zero, Vector3.back, SurfaceKind.Flesh, new EntityId(7), Vector3.forward));

            Assert.That(received, Is.Empty, "con entidad el golpe llega como DamageApplied");
        }

        [Test]
        public void Controller_NonFleshImpact_IsIgnored()
        {
            using var controller = NewController();
            var received = Record();

            _domain.Publish(new BulletImpactResolved(Vector3.zero, Vector3.back, SurfaceKind.Concrete, EntityId.None, Vector3.forward));

            Assert.That(received, Is.Empty);
        }

        [Test]
        public void Controller_InvalidSettings_AreResolved()
        {
            using var controller = new Ps04_SalpicaduraSangreController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.MaxDamage, Is.EqualTo(60f));
            Assert.That(controller.Settings.FleshImpactAmount01, Is.EqualTo(0.5f));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            var controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 2));

            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- plan de la vista

        [TestCase(0f, 0f, 1f)]
        [TestCase(1f, 0.2f, 0f)]
        [TestCase(-0.7f, 0.3f, 0.6f)]
        [TestCase(0.3f, -0.5f, -0.8f)]
        public void Plan_VelocityBoxIsCenteredOnTheDirection(float x, float y, float z)
        {
            var direction = new Vector3(x, y, z);
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.5f, 0f), direction, 0.5f, 0.3f);

            Vector3 mid = (plan.VelocityMin + plan.VelocityMax) * 0.5f;
            float cos = Vector3.Dot(mid.normalized, direction.normalized);
            Assert.That(cos, Is.GreaterThan(Mathf.Cos(1f * Mathf.Deg2Rad)), "el centroide de las velocidades va en la dirección del cue");
            Assert.That(plan.VelocityMin.x, Is.LessThanOrEqualTo(plan.VelocityMax.x));
            Assert.That(plan.VelocityMin.y, Is.LessThanOrEqualTo(plan.VelocityMax.y));
            Assert.That(plan.VelocityMin.z, Is.LessThanOrEqualTo(plan.VelocityMax.z));
        }

        [Test]
        public void Plan_EmitterSitsOnTheGroundBelowTheCue()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(2f, 1.6f, -1f), Vector3.forward, 0.5f, 0.3f);

            Assert.That(plan.EmitterPosition, Is.EqualTo(new Vector3(2f, 0.3f, -1f)));
            Assert.That(plan.Origin.y, Is.EqualTo(1.3f).Within(1e-5f));
            Assert.That(plan.Origin.x, Is.EqualTo(0f));
            Assert.That(plan.Origin.z, Is.EqualTo(0f));
        }

        [Test]
        public void Plan_CueBelowGround_ClampsHeightToZero()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, -1f, 0f), Vector3.forward, 0.5f, 0f);

            Assert.That(plan.Origin.y, Is.EqualTo(0f));
        }

        [Test]
        public void Plan_StainsLandAheadInTheDirection()
        {
            var direction = new Vector3(-0.75f, 0.25f, 0.6f);
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.55f, 0f), direction, 0.8f, 0.3f);

            var flat = new Vector2(plan.StainCenter.x, plan.StainCenter.z);
            var dirFlat = new Vector2(direction.x, direction.z).normalized;
            Assert.That(flat.magnitude, Is.GreaterThan(0.5f), "las manchas caen lejos del pie del maniquí");
            Assert.That(Vector2.Dot(flat.normalized, dirFlat), Is.GreaterThan(Mathf.Cos(25f * Mathf.Deg2Rad)));
            Assert.That(plan.StainCenter.y, Is.EqualTo(Ps04_SalpicaduraSangrePlan.Tuning.CreateDefault().StainLift).Within(1e-6f));
            Assert.That(plan.StainScale.y, Is.LessThan(0.01f), "la elipse de manchas está aplastada sobre el piso");
            Assert.That(plan.StainScale.x, Is.GreaterThanOrEqualTo(Ps04_SalpicaduraSangrePlan.MinStainRadius));
            Assert.That(plan.StainScale.z, Is.GreaterThanOrEqualTo(Ps04_SalpicaduraSangrePlan.MinStainRadius));
        }

        [Test]
        public void Plan_StainDelayIsTheMeanFlightTime()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.55f, 0f), Vector3.forward, 0.5f, 0.3f);

            // Velocidad media horizontal: sin componente vertical, cae desde 1,25 m: t = sqrt(2h/g) = 0,505 s.
            Assert.That(plan.StainDelay, Is.EqualTo(Mathf.Sqrt(2f * 1.25f / 9.81f)).Within(0.01f));
        }

        [Test]
        public void Plan_StainDelayIsClampedToTheConfiguredRange()
        {
            Ps04_SalpicaduraSangrePlan.Tuning t = Ps04_SalpicaduraSangrePlan.Tuning.CreateDefault();
            Ps04_SplatterPlan low = Ps04_SalpicaduraSangrePlan.Compute(new Vector3(0f, 0.01f, 0f), Vector3.forward, 0.5f, 0f, in t);
            Ps04_SplatterPlan high = Ps04_SalpicaduraSangrePlan.Compute(new Vector3(0f, 20f, 0f), Vector3.up, 1f, 0f, in t);

            Assert.That(low.StainDelay, Is.EqualTo(t.StainDelayMin).Within(1e-5f));
            Assert.That(high.StainDelay, Is.EqualTo(t.StainDelayMax).Within(1e-5f));
        }

        [Test]
        public void Plan_FinishesAfterTheStainsFade()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.5f, 0f), Vector3.forward, 0.5f, 0.3f);

            Assert.That(plan.FinishSeconds, Is.GreaterThan(plan.StainDelay + plan.StainSeconds));
            Assert.That(plan.FinishSeconds, Is.GreaterThan(Ps04_SalpicaduraSangrePlan.Tuning.CreateDefault().DropLifetimeMax));
        }

        [Test]
        public void Plan_AmountOneDoublesTheBloodOfAmountPointThree()
        {
            Ps04_SplatterPlan small = Compute(new Vector3(0f, 1.5f, 0f), Vector3.forward, 0.3f, 0.3f);
            Ps04_SplatterPlan big = Compute(new Vector3(0f, 1.5f, 0f), Vector3.forward, 1f, 0.3f);

            Assert.That(big.Drops, Is.GreaterThanOrEqualTo(2 * small.Drops));
            Assert.That(big.Stains, Is.GreaterThanOrEqualTo(2 * small.Stains));
            Assert.That(small.Stains, Is.GreaterThanOrEqualTo(6), "aceptación (c): 6 manchas o más con un disparo de 20");
        }

        [Test]
        public void Plan_ZeroDirection_GoesTowardsTheBack()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.5f, 0f), Vector3.zero, 0.5f, 0.3f);

            Assert.That(plan.Direction, Is.EqualTo(new Vector3(0f, 0f, 1f)));
        }

        [Test]
        public void Plan_GravityPointsDown()
        {
            Ps04_SplatterPlan plan = Compute(new Vector3(0f, 1.5f, 0f), Vector3.forward, 0.5f, 0.3f);

            Assert.That(plan.GravityVector, Is.EqualTo(new Vector3(0f, -9.81f, 0f)));
        }

        [TestCase(1.25f, 0f, 9.81f, 0.5048f)]
        [TestCase(0f, 2f, 9.81f, 0.4077f)]
        [TestCase(1f, 0f, 0f, 0f)]
        public void Plan_FlightTime(float height, float vy, float g, float expected)
        {
            Assert.That(Ps04_SalpicaduraSangrePlan.FlightTime(height, vy, g), Is.EqualTo(expected).Within(1e-3f));
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_LastCueFitsInTheLoop()
        {
            var scenario = new Ps04_SalpicaduraSangreScenario();
            scenario.Begin(NewScenarioContext(out _));

            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ps04_SalpicaduraSangreScenario.SecondShotSeconds));
            Assert.That(scenario.LastCueSeconds, Is.LessThan(4f));
            Assert.That(scenario.CueCount, Is.EqualTo(2));
        }

        [Test]
        public void Scenario_WithVitals_ProducesTwoSplattersWithTheirAmounts()
        {
            var vitals = new VitalsModel(_domain, VitalsSettings.CreateDefault());
            using var controller = NewController();
            var received = Record();
            var scenario = new Ps04_SalpicaduraSangreScenario();
            scenario.Begin(NewScenarioContext(out FakeWorld world));

            Assert.That(world.Added, Is.EqualTo(1), "registra el maniquí");
            scenario.Tick(0.4f, 0.4f);
            Assert.That(received, Is.Empty);
            scenario.Tick(1f, 0.6f);
            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Amount01, Is.EqualTo(20f / 60f).Within(1e-4f));
            Assert.That(received[0].Direction.z, Is.GreaterThan(0.9f), "el primer disparo va hacia el fondo");
            scenario.Tick(3f, 2f);
            Assert.That(received.Count, Is.EqualTo(2));
            Assert.That(received[1].Amount01, Is.EqualTo(50f / 60f).Within(1e-4f));
            Assert.That(received[1].Direction.x, Is.LessThan(-0.5f), "el segundo va en diagonal hacia la izquierda");
            Assert.That(vitals.IsAlive(new EntityId(1)), Is.True, "el maniquí no muere");

            scenario.TriggerInteraction();
            Assert.That(received.Count, Is.EqualTo(3));
            vitals.Dispose();
        }

        // ---------------------------------------------------------------- grafos (sólo en Unity)

        [Test]
        [Category("Unity")]
        public void Graph_HasThreeSystems()
        {
            RequireUnity();
            UnityChecks.HasThreeSystems();
        }

        [Test]
        [Category("Unity")]
        public void Graph_UsesOwnShaderGraph()
        {
            RequireUnity();
            UnityChecks.UsesOwnShaderGraph();
        }

        [Test]
        [Category("Unity")]
        public void Shader_HasVectorOpsAndSubgraphButNoTrigonometry()
        {
            RequireUnity();
            UnityChecks.ShaderChecks();
        }

        // ---------------------------------------------------------------- ayudas

        private Ps04_SalpicaduraSangreController NewController()
        {
            return new Ps04_SalpicaduraSangreController(_domain, _cues, _clock, _log, Ps04_SalpicaduraSangreControllerSettings.CreateDefault());
        }

        private List<BloodSplatterCue> Record()
        {
            var list = new List<BloodSplatterCue>();
            _cues.Subscribe<BloodSplatterCue>((in BloodSplatterCue cue) => list.Add(cue));
            return list;
        }

        private void PublishDamage(EntityKind kind, float amount, DamageKind damageKind, Vector3 direction)
        {
            _domain.Publish(new DamageApplied(new EntityId(1), kind, amount, 1f, 0.5f, damageKind, new Vector3(0f, 1.5f, 0f), direction));
        }

        private static Ps04_SplatterPlan Compute(Vector3 position, Vector3 direction, float amount, float ground)
        {
            Ps04_SalpicaduraSangrePlan.Tuning tuning = Ps04_SalpicaduraSangrePlan.Tuning.CreateDefault();
            return Ps04_SalpicaduraSangrePlan.Compute(position, direction, amount, ground, in tuning);
        }

        private IScenarioContext NewScenarioContext(out FakeWorld world)
        {
            world = new FakeWorld();
            var anchors = new FakeAnchors();
            anchors.Set(Ps04_SalpicaduraSangreScenario.ChestAnchor, new Vector3(0f, 1.55f, 0.09f));
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1019), anchors, world, 4f);
        }

        private static void RequireUnity()
        {
            try
            {
                UnityChecks.Probe();
            }
            catch (Exception)
            {
                Assert.Ignore("Necesita el Editor de Unity: lee los grafos generados.");
            }
        }

        /// <summary>Lo que llama a APIs nativas va acá, sin inlining: fuera de Unity ni siquiera se compila.</summary>
        private static class UnityChecks
        {
            private const string VfxPath = "Assets/E_VFX/Final/VFXGraphs/PS-04_SalpicaduraSangre.vfx";
            private const string ShaderPath = "Assets/E_VFX/Final/Shaders/VFX_Sangre2.shadergraph";

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void Probe()
            {
                if (string.IsNullOrEmpty(Application.dataPath))
                {
                    throw new InvalidOperationException("sin dataPath");
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void HasThreeSystems()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.Systems, Is.EqualTo(3));
                Assert.That(report.Groups, Is.EqualTo(3));
                Assert.That(report.StickyNotes, Is.EqualTo(3));
                CollectionAssert.Contains(report.Events, Ps04_SalpicaduraSangreView.SplashEvent);
                CollectionAssert.Contains(report.Events, Ps04_SalpicaduraSangreView.StainEvent);
                CollectionAssert.Contains(report.ExposedProperties, Ps04_SalpicaduraSangreView.BloodColorProperty);
                CollectionAssert.Contains(report.ExposedProperties, Ps04_SalpicaduraSangreView.StainSecondsProperty);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void UsesOwnShaderGraph()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.OutputsShaderGraphs, Is.Not.Empty);
                foreach (string sg in report.OutputsShaderGraphs)
                {
                    StringAssert.EndsWith("VFX_Sangre2.shadergraph", sg);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void ShaderChecks()
            {
                SgReport report = Sg.Inspect(ShaderPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.SupportsVfx, Is.True);
                Assert.That(report.SubGraphs, Is.GreaterThan(0));
                CollectionAssert.Contains(report.NodeTypes, "NormalizeNode");
                CollectionAssert.Contains(report.NodeTypes, "DotProductNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "SineNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "CosineNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "PolarCoordinatesNode");
                Assert.That(report.NonCursadaNodesWithoutNote, Is.Empty);
                Assert.That(report.NamingViolations, Is.Empty);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _positions = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public void Set(string name, Vector3 position)
            {
                _positions[name] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _positions.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _positions.ContainsKey(anchorName);
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            public int Added { get; private set; }

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                Added++;
                return new EntityId(Added);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
            }
        }
    }
}
