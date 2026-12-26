// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-TR-04 (charco de sangre): controller, curvas de la vista y escenario con los modelos reales, sin Unity (corren
    /// en VfxTestRunner).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr04_CharcoSangreTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private Scheduler _scheduler;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _scheduler = new Scheduler(_clock, _log);
        }

        // ---------------------------------------------------------------- controller

        [Test]
        public void Controller_Dead_PublishesPoolUnderTheBody_OnTheGround()
        {
            var world = new A2FakeWorld(new A2FakeAnchors()) { GroundY = 0.3f };
            EntityId soldier = world.AddEntityAt(EntityKind.Soldier, "Soldado", new Vector3(0f, 0.65f, 0f), 0.3f);
            var received = new List<BloodPoolCue>();
            using var controller = NewController(world, 7);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));

            _domain.Publish(new SoldierStateChanged(soldier, SoldierState.Dead, 20f, new Vector3(0f, 0.65f, 0f), new Vector3(2f, -1f, 0f), DamageKind.Bullet));

            Assert.That(received.Count, Is.EqualTo(1));
            BloodPoolCue cue = received[0];
            Assert.That(cue.PoolId, Is.EqualTo(soldier.Value));
            Assert.That(cue.Active, Is.True);
            Assert.That(cue.Position.x, Is.EqualTo(1f).Within(1e-4f), "centro del cuerpo: 1 m hacia donde cayó");
            Assert.That(cue.Position.y, Is.EqualTo(0.3f).Within(1e-4f), "bajado al piso con el rayo");
            Assert.That(cue.Normal, Is.EqualTo(Vector3.up));
            Assert.That(cue.Radius, Is.InRange(0.48f, 0.72f), "0,6 x (0,8 a 1,2)");
            Assert.That(cue.GrowSeconds, Is.EqualTo(4f));
        }

        [Test]
        public void Controller_RadiusJitter_StaysInRange_AndVaries()
        {
            var radii = new HashSet<float>();
            for (int seed = 1; seed <= 40; seed++)
            {
                var received = new List<BloodPoolCue>();
                using var controller = NewController(null, seed);
                using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));
                _domain.Publish(new SoldierStateChanged(new EntityId(3), SoldierState.Dead, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
                Assert.That(received[0].Radius, Is.InRange(0.48f, 0.72f));
                radii.Add(received[0].Radius);
            }

            Assert.That(radii.Count, Is.GreaterThan(10), "el azar cambia el radio");
        }

        [Test]
        public void Controller_NoSpatial_UsesBodyCenterAtSoldierHeight()
        {
            var received = new List<BloodPoolCue>();
            using var controller = NewController(null, 1);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));
            _domain.Publish(new SoldierStateChanged(new EntityId(3), SoldierState.Dead, 3f, new Vector3(0f, 0.4f, 0f), Vector3.forward, DamageKind.Bullet));
            Assert.That(received[0].Position, Is.EqualTo(new Vector3(0f, 0.4f, 1f)));
        }

        [TestCase(SoldierState.Alive)]
        [TestCase(SoldierState.Hit)]
        [TestCase(SoldierState.Falling)]
        [TestCase(SoldierState.Dissolving)]
        [TestCase(SoldierState.Gone)]
        public void Controller_OnlyDeadStartsAPool(SoldierState state)
        {
            var received = new List<BloodPoolCue>();
            using var controller = NewController(null, 1);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));
            _domain.Publish(new SoldierStateChanged(new EntityId(3), state, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            Assert.That(received, Is.Empty);
        }

        [Test]
        public void Controller_Gone_TurnsOffAfterLinger()
        {
            var received = new List<(float time, BloodPoolCue cue)>();
            using var controller = NewController(null, 1);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add((_clock.Time, c)));
            var id = new EntityId(5);
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Dead, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Dissolving, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Gone, 0f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            Assert.That(received.Count, Is.EqualTo(1), "Gone no apaga enseguida");

            Advance(5.9f);
            Assert.That(received.Count, Is.EqualTo(1));
            Advance(0.2f);
            Assert.That(received.Count, Is.EqualTo(2));
            Assert.That(received[1].cue.Active, Is.False);
            Assert.That(received[1].cue.PoolId, Is.EqualTo(5));
            Assert.That(received[1].cue.Position, Is.EqualTo(received[0].cue.Position));
            Assert.That(controller.ActiveCount, Is.EqualTo(0));
        }

        [Test]
        public void Controller_Respawn_CancelsPendingTurnOff()
        {
            var received = new List<BloodPoolCue>();
            using var controller = NewController(null, 1);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));
            var id = new EntityId(5);
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Dead, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Gone, 0f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            _domain.Publish(new EntitySpawned(id, EntityKind.Soldier, 100f, Vector3.zero));
            Advance(10f);
            Assert.That(received.Count, Is.EqualTo(1), "el apagado agendado del anterior no corre");
        }

        [Test]
        public void Controller_Dispose_CancelsAndUnsubscribes()
        {
            var received = new List<BloodPoolCue>();
            var controller = NewController(null, 1);
            using ISubscription sub = _cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => received.Add(c));
            var id = new EntityId(5);
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Dead, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            _domain.Publish(new SoldierStateChanged(id, SoldierState.Gone, 0f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            controller.Dispose();
            Advance(10f);
            _domain.Publish(new SoldierStateChanged(new EntityId(6), SoldierState.Dead, 3f, Vector3.zero, Vector3.right, DamageKind.Bullet));
            Assert.That(received.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_ZeroSettings_FallBackToDefaults()
        {
            ShTr04_CharcoSangreControllerSettings s = default(ShTr04_CharcoSangreControllerSettings).Resolved();
            Assert.That(s.Radius, Is.EqualTo(ShTr04_CharcoSangreControllerSettings.DefaultRadius));
            Assert.That(s.GrowSeconds, Is.EqualTo(ShTr04_CharcoSangreControllerSettings.DefaultGrowSeconds));
            Assert.That(s.RayDistance, Is.EqualTo(ShTr04_CharcoSangreControllerSettings.DefaultRayDistance));
        }

        // ---------------------------------------------------------------- curvas de la vista

        [Test]
        public void View_GrowEasesOut_AndAreaQuadruples()
        {
            Assert.That(ShTr04_CharcoSangreCurves.Grow01(0f, 4f), Is.EqualTo(0f));
            Assert.That(ShTr04_CharcoSangreCurves.Grow01(2f, 4f), Is.EqualTo(0.75f).Within(1e-5f), "salida suave: a mitad de tiempo, 75 %");
            Assert.That(ShTr04_CharcoSangreCurves.Grow01(4f, 4f), Is.EqualTo(1f));
            Assert.That(ShTr04_CharcoSangreCurves.Grow01(9f, 4f), Is.EqualTo(1f));
            float previous = -1f;
            for (int i = 0; i <= 40; i++)
            {
                float g = ShTr04_CharcoSangreCurves.Grow01(i * 0.1f, 4f);
                Assert.That(g, Is.GreaterThanOrEqualTo(previous), "aceptación (b): monótona");
                previous = g;
            }

            Assert.That(ShTr04_CharcoSangreCurves.RelativeArea(1f) / ShTr04_CharcoSangreCurves.RelativeArea(0.5f), Is.EqualTo(4f).Within(1e-4f));
        }

        [Test]
        public void View_DriesAfterGrowing_ThenFades()
        {
            Assert.That(ShTr04_CharcoSangreCurves.Dry01(3.9f, 4f, 2f), Is.EqualTo(0f));
            Assert.That(ShTr04_CharcoSangreCurves.Dry01(5f, 4f, 2f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(ShTr04_CharcoSangreCurves.Dry01(6f, 4f, 2f), Is.EqualTo(1f));
            Assert.That(ShTr04_CharcoSangreCurves.Fade01(0f, 1.5f), Is.EqualTo(1f));
            Assert.That(ShTr04_CharcoSangreCurves.Fade01(0.75f, 1.5f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(ShTr04_CharcoSangreCurves.Fade01(2f, 1.5f), Is.EqualTo(0f));
        }

        [Test]
        public void View_BoxCoversTheWholePool()
        {
            float size = ShTr04_CharcoSangreCurves.BoxSize(0.6f);
            Assert.That(size * 0.5f * ShTr04_CharcoSangreCurves.EdgeAtFullGrowth, Is.EqualTo(0.6f).Within(1e-5f));
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var harness = ForShTr04();
            var scenario = new ShTr04_CharcoSangreScenario();
            harness.Begin(scenario, 8f);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(8f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(ShTr04_CharcoSangreScenario.PoolStartsAt, Is.EqualTo(1.5f).Within(1e-5f));
        }

        [Test]
        public void Scenario_PoolGrowsFrom1_5_UnderTheLyingBody()
        {
            using var harness = ForShTr04();
            SoldierLifecycleSettings life = SoldierLifecycleSettings.CreateDefault();
            life.FallSeconds = ShTr04_CharcoSangreScenario.FallSeconds;
            life.BleedSeconds = ShTr04_CharcoSangreScenario.BleedSeconds;
            harness.Install(h => new VitalsModel(h.Domain, VitalsSettings.CreateDefault()));
            harness.Install(h => new SoldierLifecycleModel(h.Domain, h.Scheduler, life));
            harness.Install(h => new ShTr04_CharcoSangreController(h.Domain, h.Cues, h.Clock, h.Log, h.Scheduler, h.Random, h.World,
                ShTr04_CharcoSangreControllerSettings.CreateDefault()));
            var cues = new List<(float time, BloodPoolCue cue)>();
            using ISubscription sub = harness.Cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => cues.Add((harness.Clock.Time, c)));

            var scenario = new ShTr04_CharcoSangreScenario();
            harness.Begin(scenario, 8f);
            harness.RunUntil(scenario, 7.9f);

            Assert.That(cues.Count, Is.EqualTo(1), "un solo charco, que no se apaga dentro del loop");
            Assert.That(cues[0].time, Is.EqualTo(1.5f).Within(0.05f));
            Assert.That(cues[0].cue.PoolId, Is.EqualTo(scenario.Soldier.Value));
            Vector3 anchor = harness.Anchors.Position(ShTr04_CharcoSangreScenario.SoldierAnchor);
            Assert.That(cues[0].cue.Position.x, Is.EqualTo(anchor.x + 1f).Within(1e-3f), "bajo el torso del tendido (+X)");
            Assert.That(cues[0].cue.Position.y, Is.EqualTo(0.3f).Within(1e-3f), "sobre la tarima");
            Assert.That(harness.Log.Errors, Is.Empty);
        }

        private ShTr04_CharcoSangreController NewController(ISpatialQuery spatial, int seed)
        {
            return new ShTr04_CharcoSangreController(_domain, _cues, _clock, _log, _scheduler, new XorShiftRandom(seed), spatial,
                ShTr04_CharcoSangreControllerSettings.CreateDefault());
        }

        private void Advance(float seconds)
        {
            const float step = 0.05f;
            for (float t = 0f; t < seconds - 1e-5f; t += step)
            {
                float dt = Mathf.Min(step, seconds - t);
                _clock.Advance(dt);
                _scheduler.Tick(dt);
            }
        }

        /// <summary>Anclas de la estación de SH-TR-04 tal como las arma su builder (tarima: piso a 0,3).</summary>
        internal static A2Harness ForShTr04()
        {
            var feet = new Vector3(-0.75f, 0.3f, 0.1f);
            var anchors = new A2FakeAnchors()
                .Set("Centro", new Vector3(0f, 0.3f, 0f))
                .Set(ShTr04_CharcoSangreScenario.SoldierAnchor, feet + new Vector3(0.25f, 0.35f, 0f));
            var harness = new A2Harness(anchors);
            harness.World.GroundY = 0.3f;
            return harness;
        }
    }

    /// <summary>
    /// SH-TR-04 · grafo generado (necesita Unity y el grafo ya generado por GenerateOnly -vfxOnly SH-TR-04): fuera de
    /// Unity se ignora.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr04_CharcoSangreGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShTr04_CharcoSangreGraphs.GraphPath;

        private SgReport _report;

        [OneTimeSetUp]
        public void LoadReport()
        {
            if (!UnityAvailable())
            {
                Assert.Ignore("Necesita Unity (lee el grafo importado).");
            }

            _report = Inspect();
        }

        [Test]
        public void Graph_IsDecal_WithPolarAndNoVectorOps()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            StringAssert.Contains("Decal", _report.Target);
            Assert.That(_report.VertexPositionConnected, Is.False, "vertexDisplacement: No");
            Assert.That(_report.NodeTypes, Has.Member("PolarCoordinatesNode"), "trigonometry: Yes");
            string[] vectorOps = { "DotProductNode", "CrossProductNode", "NormalizeNode", "DistanceNode", "LengthNode",
                "ReflectionNode", "FresnelNode", "RotateAboutAxisNode" };
            Assert.That(_report.NodeTypes.Intersect(vectorOps), Is.Empty, "vectorOps: No");
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(1));
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(5));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[] { "_Crecimiento", "_Secado", "_Semilla", "_Irregularidad" }));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SgReport Inspect()
        {
            if (!File.Exists(FullPath))
            {
                Assert.Ignore("Todavía no se generó " + FullPath + ".");
            }

            return Sg.Inspect(FullPath);
        }

        private static bool UnityAvailable()
        {
            try
            {
                return ProbeUnity();
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ProbeUnity()
        {
            return !string.IsNullOrEmpty(Application.unityVersion);
        }
    }
}
