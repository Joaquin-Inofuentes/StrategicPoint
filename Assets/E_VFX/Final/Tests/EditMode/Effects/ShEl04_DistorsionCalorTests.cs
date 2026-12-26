// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-EL-04 sin Unity: áreas de fuego, distorsión pasajera de explosión que se apaga sola (y se cancela al liberar),
    /// nodos encendidos, escenario y la cadena escenario -> GrenadeModel -> controller.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl04_DistorsionCalorTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private Scheduler _scheduler;
        private List<HeatHazeCue> _hazes;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _scheduler = new Scheduler(_clock, _log);
            _hazes = new List<HeatHazeCue>();
            _subscription = _cues.Subscribe<HeatHazeCue>((in HeatHazeCue c) => _hazes.Add(c));
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        [Test]
        public void Controller_FireArea_TurnsHazeOnAndOff()
        {
            using var controller = NewController();
            var center = new Vector3(1f, 0.3f, 0.2f);

            _domain.Publish(new FireAreaStarted(4, center, 0.7f, 4.5f));
            _domain.Publish(new FireAreaEnded(4, center));

            Assert.That(_hazes.Count, Is.EqualTo(2));
            Assert.That(_hazes[0].Active, Is.True);
            Assert.That(_hazes[0].SourceId, Is.EqualTo(ShEl04_DistorsionCalorController.AreaSourceBase + 4));
            Assert.That(_hazes[0].Position, Is.EqualTo(center));
            Assert.That(_hazes[0].Radius, Is.EqualTo(0.7f).Within(1e-5f));
            Assert.That(_hazes[0].Strength01, Is.EqualTo(1f));
            Assert.That(_hazes[1].Active, Is.False);
            Assert.That(_hazes[1].SourceId, Is.EqualTo(_hazes[0].SourceId));
        }

        [Test]
        public void Controller_TransientHazeEndsItself()
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.one, Vector3.up, 4f, 0.8f, SurfaceKind.Dirt));
            Assert.That(_hazes.Count, Is.EqualTo(1));
            Assert.That(_hazes[0].Active, Is.True);
            Assert.That(_hazes[0].Radius, Is.EqualTo(4f * controller.Settings.ExplosionRadiusScale).Within(1e-5f));
            Assert.That(_hazes[0].Strength01, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(controller.PendingTransients, Is.EqualTo(1));

            Run(controller.Settings.TransientSeconds - 0.1f);
            Assert.That(_hazes.Count, Is.EqualTo(1), "todavía no");
            Run(0.2f);
            Assert.That(_hazes.Count, Is.EqualTo(2));
            Assert.That(_hazes[1].Active, Is.False);
            Assert.That(_hazes[1].SourceId, Is.EqualTo(_hazes[0].SourceId));
            Assert.That(controller.PendingTransients, Is.EqualTo(0));
        }

        [Test]
        public void Controller_TwoExplosions_HaveDistinctSources()
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.zero, Vector3.up, 3f, 0.5f, SurfaceKind.Dirt));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.one, Vector3.up, 3f, 0.5f, SurfaceKind.Dirt));

            Assert.That(_hazes[0].SourceId, Is.Not.EqualTo(_hazes[1].SourceId));
            Assert.That(_hazes.All(h => h.SourceId >= ShEl04_DistorsionCalorController.TransientSourceBase), Is.True);
        }

        [Test]
        public void Controller_Dispose_CancelsPendingTransient()
        {
            ShEl04_DistorsionCalorController controller = NewController();
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 4f, 0.8f, SurfaceKind.Dirt));
            controller.Dispose();

            Run(3f);

            Assert.That(_hazes.Count, Is.EqualTo(1), "liberado, no publica el apagado");
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Controller_WeakExplosion_IsIgnored()
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 4f, 0.05f, SurfaceKind.Dirt));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 0f, 1f, SurfaceKind.Dirt));

            Assert.That(_hazes, Is.Empty);
        }

        [Test]
        public void Controller_BurningNode_HazeOnRegisteredPosition()
        {
            using var controller = NewController();
            var node = new EntityId(6);
            var position = new Vector3(-2f, 0f, 1f);

            _domain.Publish(new FlammableRegistered(node, position, 0.6f, 1f, 0.2f));
            _domain.Publish(new IgnitionStarted(node, position + Vector3.up));
            _domain.Publish(new BurnedOut(node));

            Assert.That(_hazes.Count, Is.EqualTo(2));
            Assert.That(_hazes[0].SourceId, Is.EqualTo(6));
            Assert.That(_hazes[0].Position, Is.EqualTo(position));
            Assert.That(_hazes[0].Radius, Is.EqualTo(0.6f * controller.Settings.EntityRadiusScale).Within(1e-5f));
            Assert.That(_hazes[0].Strength01, Is.EqualTo(controller.Settings.EntityStrength));
            Assert.That(_hazes[1].Active, Is.False);
        }

        [Test]
        public void Settings_ZeroesTakeDefaults()
        {
            ShEl04_DistorsionCalorControllerSettings resolved = default(ShEl04_DistorsionCalorControllerSettings).WithDefaults();
            ShEl04_DistorsionCalorControllerSettings d = ShEl04_DistorsionCalorControllerSettings.CreateDefault();

            Assert.That(resolved.TransientSeconds, Is.EqualTo(d.TransientSeconds));
            Assert.That(resolved.AreaRadiusScale, Is.EqualTo(d.AreaRadiusScale));
            Assert.That(resolved.EntityStrength, Is.EqualTo(d.EntityStrength));
        }

        [Test]
        public void Scenario_FitsInLoop_AndIgnitesAtHalfSecond()
        {
            var scenario = new ShEl04_DistorsionCalorScenario();
            var anchors = new ShTr01_VegetacionVientoTests.FakeAnchors();
            var barrel = new Vector3(0f, 0.35f, 0.2f);
            anchors.Set(ShEl04_DistorsionCalorScenario.FireAnchor, barrel);
            var grenades = new List<(float time, GrenadeThrown grenade)>();
            using ISubscription b = _domain.Subscribe<GrenadeThrown>((in GrenadeThrown c) => grenades.Add((_clock.Time, c)));
            scenario.Begin(new ScenarioContext(_domain, _clock, _scheduler, new XorShiftRandom(1), anchors,
                new ShTr01_VegetacionVientoTests.FakeWorld(), ShEl04_DistorsionCalorScenario.LoopSeconds));

            const float dt = 0.05f;
            while (_clock.Time < ShEl04_DistorsionCalorScenario.LoopSeconds)
            {
                scenario.Tick(_clock.Time, dt);
                _clock.Advance(dt);
            }

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(grenades.Count, Is.EqualTo(1));
            Assert.That(grenades[0].grenade.Kind, Is.EqualTo(GrenadeKind.Incendiary));
            Assert.That(grenades[0].grenade.Origin, Is.EqualTo(barrel));
            Assert.That(grenades[0].time + grenades[0].grenade.FuseSeconds, Is.EqualTo(0.5f).Within(dt + 1e-4f));
        }

        [Test]
        public void Chain_IncendiaryArea_HazeFromHalfSecondToFive_PlusTransient()
        {
            using var rig = new ModelTestRig();
            GrenadeSettings grenadeSettings = GrenadeSettings.CreateDefault();
            grenadeSettings.FireRadius = 0.7f;
            grenadeSettings.FireSeconds = 4.5f;
            rig.Own(new GrenadeModel(rig.Bus, rig.Clock, rig.Scheduler, new FlatGroundFake(0.3f, SurfaceKind.Concrete), grenadeSettings));
            var cues = new CueBus(rig.Log);
            var events = new List<(float time, HeatHazeCue cue)>();
            using ISubscription s = cues.Subscribe<HeatHazeCue>((in HeatHazeCue c) => events.Add((rig.Clock.Time, c)));
            using var controller = new ShEl04_DistorsionCalorController(rig.Bus, cues, rig.Clock, rig.Log, rig.Scheduler,
                ShEl04_DistorsionCalorControllerSettings.CreateDefault());
            var anchors = new ShTr01_VegetacionVientoTests.FakeAnchors();
            anchors.Set(ShEl04_DistorsionCalorScenario.FireAnchor, new Vector3(0f, 0.35f, 0.2f));
            var scenario = new ShEl04_DistorsionCalorScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, anchors, new ShTr01_VegetacionVientoTests.FakeWorld(), 6f));

            const float dt = 1f / 60f;
            while (rig.Clock.Time < 6f)
            {
                scenario.Tick(rig.Clock.Time, dt);
                rig.Step(dt);
            }

            var area = events.Where(e => e.cue.SourceId >= ShEl04_DistorsionCalorController.AreaSourceBase
                && e.cue.SourceId < ShEl04_DistorsionCalorController.TransientSourceBase).ToList();
            Assert.That(area.Count, Is.EqualTo(2), string.Join(" | ", rig.Log.Errors));
            Assert.That(area[0].cue.Active, Is.True);
            Assert.That(area[0].time, Is.EqualTo(0.5f).Within(0.05f));
            Assert.That(area[0].cue.Position.y, Is.EqualTo(0.3f).Within(1e-4f), "el área va en el suelo");
            Assert.That(area[1].cue.Active, Is.False);
            Assert.That(area[1].time, Is.EqualTo(5f).Within(0.05f));
            var transient = events.Where(e => e.cue.SourceId >= ShEl04_DistorsionCalorController.TransientSourceBase).ToList();
            Assert.That(transient.Count, Is.EqualTo(2), "la incendiaria también estalla: distorsión pasajera");
            Assert.That(transient[1].time - transient[0].time, Is.EqualTo(controller.Settings.TransientSeconds).Within(0.05f));
            Assert.That(rig.Log.Errors, Is.Empty);
        }

        private ShEl04_DistorsionCalorController NewController()
        {
            return new ShEl04_DistorsionCalorController(_domain, _cues, _clock, _log, _scheduler,
                ShEl04_DistorsionCalorControllerSettings.CreateDefault());
        }

        private void Run(float seconds)
        {
            const float dt = 0.02f;
            float end = _clock.Time + seconds;
            while (_clock.Time < end - 1e-5f)
            {
                float step = Mathf.Min(dt, end - _clock.Time);
                _clock.Advance(step);
                _scheduler.Tick(step);
            }
        }
    }

    /// <summary>SH-EL-04 con Unity (lee el .shadergraph generado; el runner en sombra los excluye con <c>--exclude Unity</c>).</summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Unity")]
    public sealed class ShEl04_DistorsionCalorGraphTests
    {
        private const string GraphPath = "Assets/E_VFX/Final/Shaders/SH-EL-04_DistorsionCalor.shadergraph";

        private static readonly string[] Trig = { "SineNode", "CosineNode", "TangentNode", "Arctangent2Node", "PolarCoordinatesNode" };

        private static readonly string[] VectorOps =
        {
            "DotProductNode", "CrossProductNode", "NormalizeNode", "DistanceNode", "LengthNode", "ReflectionNode", "FresnelNode",
            "RotateAboutAxisNode",
        };

        private static SgReport Inspect()
        {
            if (!File.Exists(GraphPath))
            {
                Assert.Ignore("Falta el grafo generado de SH-EL-04 (correr GenerateOnly -vfxOnly SH-EL-04).");
            }

            return Sg.Inspect(GraphPath);
        }

        [Test]
        public void Graph_MatchesSeedChecks()
        {
            SgReport r = Inspect();
            Assert.That(r.Errors, Is.EqualTo(0), string.Join(" | ", r.ErrorMessages));
            Assert.That(r.VertexPositionConnected, Is.False, "seed: vertexDisplacement No");
            Assert.That(r.NodeTypes.Intersect(Trig), Is.Empty, "seed: trigonometry No");
            Assert.That(r.NodeTypes.Intersect(VectorOps), Is.Empty, "seed: vectorOps No");
            Assert.That(r.SubGraphs, Is.GreaterThanOrEqualTo(3));
            Assert.That(r.NodeTypes, Does.Contain("SceneColorNode"));
            Assert.That(r.PropertyReferences, Does.Contain("_Intensidad"));
            Assert.That(r.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(r.NamingViolations, Is.Empty);
        }
    }
}
