// VFXFinal · A5 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// PP-01 · Shock de explosión: controller con un observador falso, escenario de punta a punta con BombardmentModel
    /// y GrenadeModel reales y, si el grafo ya fue generado (sólo en Unity), sus tres lecturas del buffer.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp01_ShockExplosionTests
    {
        private const string GraphFile = "Assets/E_VFX/Final/Shaders/PP-01_ShockExplosion.shadergraph";

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private FakeViewer _viewer;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _viewer = new FakeViewer { Position = Vector3.zero };
        }

        [TestCase(1f, 0f, 1f)]
        [TestCase(1f, 30f, 0.5f)]
        [TestCase(0.8f, 15f, 0.6f)]
        public void Controller_StrengthIsPowerTimesDistanceFalloff(float power, float distance, float expected)
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            Explode(new Vector3(0f, 0f, distance), power);

            Assert.That(spy.Received.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Strength01, Is.EqualTo(expected).Within(1e-5f));
            Assert.That(spy.Last.WorldPosition, Is.EqualTo(new Vector3(0f, 0f, distance)));
            spy.Dispose();
        }

        [Test]
        public void Controller_UsesTheViewerPosition()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);
            _viewer.Position = new Vector3(100f, 0f, 0f);

            Explode(new Vector3(70f, 0f, 0f), 1f);

            Assert.That(spy.Last.Strength01, Is.EqualTo(0.5f).Within(1e-5f), "30 m del observador");
            spy.Dispose();
        }

        [Test]
        public void Controller_DiscardsWeakOrFarExplosions()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            Explode(new Vector3(0f, 0f, 59f), 1f);    // 1 - 59/60 = 0,017 < 0,05
            Explode(new Vector3(0f, 0f, 80f), 1f);    // más lejos que MaxDistance
            Explode(Vector3.zero, 0.04f);              // potencia baja

            Assert.That(spy.Received.Count, Is.EqualTo(0));
            spy.Dispose();
        }

        [TestCase(1f, 1.2f)]
        [TestCase(0.5f, 0.9f)]
        public void Controller_DurationGrowsWithStrength(float power, float expectedDuration)
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            Explode(Vector3.zero, power);

            Assert.That(spy.Last.DurationSeconds, Is.EqualTo(expectedDuration).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_InvalidSettings_FallBackToDefaults()
        {
            using var controller = new Pp01_ShockExplosionController(_domain, _cues, _clock, _log, _viewer, default);

            Assert.That(controller.Settings.MaxDistance, Is.EqualTo(Pp01_ShockExplosionControllerSettings.DefaultMaxDistance));
            Assert.That(controller.Settings.MaxDuration, Is.EqualTo(Pp01_ShockExplosionControllerSettings.DefaultMaxDuration));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_NeedsAViewer()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Pp01_ShockExplosionController(_domain, _cues, _clock, _log, null, Pp01_ShockExplosionControllerSettings.CreateDefault()));
        }

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new Pp01_ShockExplosionScenario();
            scenario.Begin(NewScenarioContext());

            Assert.That(scenario.LastCueSeconds, Is.LessThan(4f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Scenario_EndToEnd_StrongAtHalfSecond_MediumAtTwoPointTwo()
        {
            var scheduler = new Scheduler(_clock, _log);
            BombardmentSettings bombardmentSettings = BombardmentSettings.CreateDefault();
            bombardmentSettings.FirstImpactDelaySeconds = 0.5f;
            bombardmentSettings.WhistleLeadSeconds = 0.4f;
            var ground = new FakeGround();
            using var bombardment = new BombardmentModel(_domain, scheduler, ground, bombardmentSettings);
            using var grenades = new GrenadeModel(_domain, _clock, scheduler, ground, GrenadeSettings.CreateDefault());
            _viewer.Position = new Vector3(0f, 1.7f, -7f);
            using var controller = NewController();
            var spy = new Collector(_cues);
            var scenario = new Pp01_ShockExplosionScenario();
            scenario.Begin(NewScenarioContext());

            var times = new List<float>();
            const float dt = 1f / 60f;
            for (float t = 0f; t < 4f; t += dt)
            {
                scenario.Tick(_clock.Time, dt);
                _clock.Advance(dt);
                scheduler.Tick(dt);
                grenades.Tick(dt);
                while (times.Count < spy.Received.Count)
                {
                    times.Add(_clock.Time);
                }
            }

            Assert.That(spy.Received.Count, Is.EqualTo(2), "dos explosiones, dos shocks");
            Assert.That(times[0], Is.EqualTo(0.5f).Within(0.05f));
            Assert.That(times[1], Is.EqualTo(2.2f).Within(0.05f));
            Assert.That(spy.Received[0].Strength01, Is.GreaterThan(0.75f), "la cercana es fuerte");
            Assert.That(spy.Received[1].Strength01, Is.LessThan(spy.Received[0].Strength01), "la lejana es media");
            Assert.That(spy.Received[1].Strength01, Is.GreaterThan(0.4f));
            Assert.That(_log.Errors, Is.Empty);
            spy.Dispose();
        }

        [Test]
        public void Graph_SamplesBufferThreeTimes()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), GraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + GraphFile + "): este caso corre en Unity tras GenerateOnly.");
            }

            string text = File.ReadAllText(path);
            Assert.That(CountNodes(text, "UniversalSampleBufferNode"), Is.EqualTo(3), "R, G y B: tres lecturas");
            Assert.That(CountNodes(text, "SubGraphNode"), Is.EqualTo(0), "el seed declara subgraphs = No");
            foreach (string global in new[] { "_VFX_ShockCenter", "_VFX_ShockProgress", "_VFX_ShockStrength" })
            {
                StringAssert.Contains(global, text);
            }
        }

        private Pp01_ShockExplosionController NewController()
        {
            return new Pp01_ShockExplosionController(_domain, _cues, _clock, _log, _viewer, Pp01_ShockExplosionControllerSettings.CreateDefault());
        }

        private void Explode(Vector3 position, float power)
        {
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, position, Vector3.up, 2.5f, power, SurfaceKind.Concrete));
        }

        private ScenarioContext NewScenarioContext()
        {
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(13),
                new FakeAnchors(), new FakeWorld(), 4f);
        }

        private static int CountNodes(string text, string nodeClass)
        {
            return Regex.Matches(text, "\"m_Type\"\\s*:\\s*\"[^\"]*\\." + nodeClass + "\"").Count;
        }

        private sealed class FakeViewer : IViewerProbe
        {
            public Vector3 Position { get; set; }

            public Vector3 Forward => Vector3.forward;
        }

        private sealed class FakeGround : ISurfaceProbe
        {
            public SurfaceKind SurfaceAt(Vector3 point) => SurfaceKind.Concrete;

            public float GroundHeightAt(Vector3 point) => 0f;
        }

        private sealed class Collector : IDisposable
        {
            private readonly ISubscription _subscription;

            public Collector(ICueBus bus)
            {
                _subscription = bus.Subscribe<ScreenShockCue>(OnCue);
            }

            public List<ScreenShockCue> Received { get; } = new List<ScreenShockCue>();

            public ScreenShockCue Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnCue(in ScreenShockCue cue)
            {
                Received.Add(cue);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                return anchorName == Pp01_ShockExplosionScenario.AnchorA ? new Vector3(-0.8f, 0f, 1f) : new Vector3(1.4f, 0f, 4.5f);
            }

            public bool Has(string anchorName) => true;
        }

        private sealed class FakeWorld : IMockWorld
        {
            public EntityId AddEntity(EntityKind kind, string anchorName, float radius) => new EntityId(1);

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id) => Vector3.zero;

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
            }
        }
    }
}
