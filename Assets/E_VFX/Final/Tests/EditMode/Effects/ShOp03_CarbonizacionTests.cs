// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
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
    /// SH-OP-03 · Quemado y carbonización: controller (origen por entidad, extremos, frecuencia) y escenario con el
    /// CombustionModel real. C# puro: corre en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp03_CarbonizacionTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<BurnVisualCue> _seen;
        private ISubscription _spy;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _seen = new List<BurnVisualCue>();
            _spy = _cues.Subscribe<BurnVisualCue>(Record);
        }

        [TearDown]
        public void TearDown()
        {
            _spy.Dispose();
        }

        private void Record(in BurnVisualCue cue)
        {
            _seen.Add(cue);
        }

        private ShOp03_CarbonizacionController NewController()
        {
            return new ShOp03_CarbonizacionController(_domain, _cues, _clock, _log, ShOp03_CarbonizacionControllerSettings.CreateDefault());
        }

        [Test]
        public void Controller_KeepsOriginPerEntity()
        {
            using ShOp03_CarbonizacionController controller = NewController();
            var panel = new EntityId(1);
            var crate = new EntityId(2);
            var panelOrigin = new Vector3(-1f, 0.5f, 2f);
            var crateOrigin = new Vector3(3f, 0.4f, 1f);

            _domain.Publish(new IgnitionStarted(panel, panelOrigin));
            _domain.Publish(new IgnitionStarted(crate, crateOrigin));
            _domain.Publish(new IgnitionStarted(panel, Vector3.zero));   // un segundo encendido no mueve el origen
            _domain.Publish(new BurnProgressChanged(panel, 0.3f, 1f));
            _domain.Publish(new BurnProgressChanged(crate, 0.1f, 0.5f));

            Assert.That(controller.TryGetOrigin(panel, out Vector3 a), Is.True);
            Assert.That(a, Is.EqualTo(panelOrigin));
            Assert.That(controller.TryGetOrigin(crate, out Vector3 b), Is.True);
            Assert.That(b, Is.EqualTo(crateOrigin));
            BurnVisualCue lastPanel = _seen.Last(c => c.Target == panel);
            BurnVisualCue lastCrate = _seen.Last(c => c.Target == crate);
            Assert.That(lastPanel.WorldOrigin, Is.EqualTo(panelOrigin));
            Assert.That(lastPanel.Burn01, Is.EqualTo(0.3f).Within(1e-5f));
            Assert.That(lastPanel.Heat01, Is.EqualTo(1f));
            Assert.That(lastCrate.WorldOrigin, Is.EqualTo(crateOrigin));
            Assert.That(lastCrate.Heat01, Is.EqualTo(0.5f).Within(1e-5f));
        }

        [Test]
        public void Controller_IgnitionPublishesTheOrigin_ProgressWithoutIgnitionIsIgnored()
        {
            using ShOp03_CarbonizacionController controller = NewController();
            var id = new EntityId(4);

            _domain.Publish(new BurnProgressChanged(id, 0.5f, 1f));
            Assert.That(_seen, Is.Empty, "sin encendido no hay frente");

            _domain.Publish(new IgnitionStarted(id, Vector3.one));
            Assert.That(_seen.Count, Is.EqualTo(1));
            Assert.That(_seen[0].WorldOrigin, Is.EqualTo(Vector3.one));
            Assert.That(_seen[0].Burn01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_BurnedOut_PublishesBurn1_KeepingTheHeat()
        {
            using ShOp03_CarbonizacionController controller = NewController();
            var id = new EntityId(1);
            _domain.Publish(new IgnitionStarted(id, Vector3.zero));
            _domain.Publish(new BurnProgressChanged(id, 0.97f, 1f));

            _domain.Publish(new BurnedOut(id));

            BurnVisualCue last = _seen[_seen.Count - 1];
            Assert.That(last.Burn01, Is.EqualTo(1f));
            Assert.That(last.Heat01, Is.EqualTo(1f));
            int count = _seen.Count;
            _domain.Publish(new BurnedOut(id));
            Assert.That(_seen.Count, Is.EqualTo(count), "no se repite");
        }

        [Test]
        public void Controller_SmallChanges_AreNotRepeated_ButExtremesAre()
        {
            using ShOp03_CarbonizacionController controller = NewController();
            var id = new EntityId(1);
            _domain.Publish(new IgnitionStarted(id, Vector3.zero));
            _domain.Publish(new BurnProgressChanged(id, 0.500f, 0.995f));
            int count = _seen.Count;

            _domain.Publish(new BurnProgressChanged(id, 0.505f, 0.995f));
            Assert.That(_seen.Count, Is.EqualTo(count), "cambio menor a 0,01");

            _domain.Publish(new BurnProgressChanged(id, 0.505f, 1f));
            Assert.That(_seen.Count, Is.EqualTo(count + 1), "calor 1 es un extremo: se publica");
        }

        [Test]
        public void Controller_Dispose_ReleasesItsSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            ShOp03_CarbonizacionController controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 3));
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new ShOp03_CarbonizacionScenario();
            scenario.Begin(NewContext(new XorShiftRandom(1003)));

            Assert.That(scenario.LastCueSeconds, Is.LessThan(10f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Scenario_WithCombustion_PanelBurnsFromTheCorner_CrateCatches_AndEmbersCool()
        {
            var random = new XorShiftRandom(1003);
            using var combustion = new CombustionModel(_domain, _clock, random, CombustionSettings.CreateDefault());
            using ShOp03_CarbonizacionController controller = NewController();
            var scenario = new ShOp03_CarbonizacionScenario();
            IScenarioContext context = NewContext(random);
            scenario.Begin(context);

            float panelBurnAtCapture = -1f;
            float crateIgnitedAt = -1f;
            float panelBurnedOutAt = -1f;
            const float dt = 1f / 30f;
            while (_clock.Time < 10f - 1e-4f)
            {
                _clock.Advance(dt);
                combustion.Tick(dt);
                scenario.Tick(_clock.Time, dt);
                if (panelBurnAtCapture < 0f && _clock.Time >= 5.5f)
                {
                    panelBurnAtCapture = combustion.Burn01Of(scenario.Panel);
                }

                if (crateIgnitedAt < 0f && combustion.HasIgnited(scenario.Crate))
                {
                    crateIgnitedAt = _clock.Time;
                }

                if (panelBurnedOutAt < 0f && combustion.Burn01Of(scenario.Panel) >= 1f)
                {
                    panelBurnedOutAt = _clock.Time;
                }
            }

            Vector3 corner = context.Anchors.Position(ShOp03_CarbonizacionScenario.PanelKey)
                + Vector3.right * ShOp03_CarbonizacionScenario.IgnitionOffset.x
                + Vector3.up * ShOp03_CarbonizacionScenario.IgnitionOffset.y;
            BurnVisualCue firstPanel = _seen.First(c => c.Target == scenario.Panel);
            Assert.That(Vector3.Distance(firstPanel.WorldOrigin, corner), Is.LessThan(1e-4f), "el frente nace en la esquina");
            Assert.That(panelBurnAtCapture, Is.InRange(0.4f, 0.85f), "a 5,5 s el frente va por la mitad o más");
            Assert.That(crateIgnitedAt, Is.InRange(1.5f, 6.5f), "el cajón se contagia durante el loop");
            Assert.That(panelBurnedOutAt, Is.InRange(7f, 8f), "el panel se consume cerca de 7,5 s");
            BurnVisualCue lastPanel = _seen.Last(c => c.Target == scenario.Panel);
            Assert.That(lastPanel.Burn01, Is.EqualTo(1f));
            Assert.That(lastPanel.Heat01, Is.EqualTo(0f), "las brasas del panel se enfrían antes del final");
            Assert.That(_log.Errors, Is.Empty);
        }

        private IScenarioContext NewContext(IRandom random)
        {
            var anchors = new FakeAnchors(new Vector3(0f, 0f, 0f));
            anchors.Set(ShOp03_CarbonizacionScenario.PanelKey, new Vector3(-0.9f, 1.4f, 0.8f));
            anchors.Set(ShOp03_CarbonizacionScenario.CrateKey, new Vector3(1.45f, 0.675f, 0.2f));
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), random, anchors, new FakeWorld(anchors), 10f);
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _points = new Dictionary<string, Vector3>();

            public FakeAnchors(Vector3 center)
            {
                Center = center;
            }

            public Vector3 Center { get; }

            public Vector3 Forward => Vector3.forward;

            public void Set(string name, Vector3 position)
            {
                _points[name] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _points.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _points.ContainsKey(anchorName);
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            private readonly FakeAnchors _anchors;
            private readonly Dictionary<EntityId, Vector3> _positions = new Dictionary<EntityId, Vector3>();
            private int _next;

            public FakeWorld(FakeAnchors anchors)
            {
                _anchors = anchors;
            }

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                var id = new EntityId(++_next);
                _positions[id] = _anchors.Position(anchorName);
                return id;
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
            }

            public Vector3 PositionOf(EntityId id)
            {
                return _positions.TryGetValue(id, out Vector3 p) ? p : Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
                _positions[id] = worldPosition;
            }

            public void Clear()
            {
                _positions.Clear();
                _next = 0;
            }
        }
    }

    /// <summary>SH-OP-03 · grafo generado (necesita Unity y el grafo generado): fuera de Unity se ignora.</summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp03_CarbonizacionGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShOp03_CarbonizacionGraphs.GraphPath;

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
        public void Graph_MatchesTheDeclaredChecks()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            Assert.That(_report.VertexPositionConnected, Is.False, "vertexDisplacement: No");
            Assert.That(_report.NodeTypes, Has.Member("SineNode"), "trigonometry: Yes (a nivel del grafo)");
            Assert.That(_report.NodeTypes, Has.Member("DistanceNode"), "vectorOps: Yes");
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(5));
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(4));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[] { "_Quemado", "_Calor", "_OrigenQuemado" }));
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
