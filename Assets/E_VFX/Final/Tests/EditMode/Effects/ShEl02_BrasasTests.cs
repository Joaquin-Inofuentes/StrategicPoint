// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using System.IO;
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
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-EL-02 · Brasas: controller (causas que dejan brasas, BurnedOut), curva de enfriado de la vista y escenario con
    /// los modelos reales. C# puro: corre en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl02_BrasasTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<HeatGlowCue> _seen;
        private List<float> _seenAt;
        private ISubscription _spy;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _seen = new List<HeatGlowCue>();
            _seenAt = new List<float>();
            _spy = _cues.Subscribe<HeatGlowCue>(Record);
        }

        [TearDown]
        public void TearDown()
        {
            _spy.Dispose();
        }

        private void Record(in HeatGlowCue cue)
        {
            _seen.Add(cue);
            _seenAt.Add(_clock.Time);
        }

        private ShEl02_BrasasController NewController()
        {
            return new ShEl02_BrasasController(_domain, _cues, _clock, _log, ShEl02_BrasasControllerSettings.CreateDefault());
        }

        private static DestructibleStageChanged Stage(EntityId id, DamageKind cause)
        {
            return new DestructibleStageChanged(id, 1, 4, 0.5f, SurfaceKind.Concrete, Vector3.zero, Vector3.forward, cause);
        }

        [Test]
        public void Controller_ExplosionAndFireLeaveEmbers_OtherCausesDoNot()
        {
            using ShEl02_BrasasController controller = NewController();
            var id = new EntityId(3);

            _domain.Publish(Stage(id, DamageKind.Bullet));
            _domain.Publish(Stage(id, DamageKind.Melee));
            _domain.Publish(Stage(id, DamageKind.Fall));
            Assert.That(_seen, Is.Empty, "bala, golpe y caída no dejan brasas");

            _domain.Publish(Stage(id, DamageKind.Explosion));
            _domain.Publish(Stage(id, DamageKind.Fire));
            Assert.That(_seen.Count, Is.EqualTo(2));
            Assert.That(_seen[0].Target, Is.EqualTo(id));
            Assert.That(_seen[0].Heat01, Is.EqualTo(1f));
            Assert.That(_seen[0].CoolSeconds, Is.EqualTo(6f));
            Assert.That(_seen[1].Heat01, Is.EqualTo(0.8f).Within(1e-5f));
        }

        [Test]
        public void Controller_BurnedOut_GlowsAtFullHeat_WithTheSettingsCooling()
        {
            ShEl02_BrasasControllerSettings settings = ShEl02_BrasasControllerSettings.CreateDefault();
            settings.CoolSeconds = 4f;
            using var controller = new ShEl02_BrasasController(_domain, _cues, _clock, _log, settings);

            _domain.Publish(new BurnedOut(new EntityId(9)));
            _domain.Publish(new BurnedOut(EntityId.None));

            Assert.That(_seen.Count, Is.EqualTo(1), "EntityId.None se ignora");
            Assert.That(_seen[0].Heat01, Is.EqualTo(1f));
            Assert.That(_seen[0].CoolSeconds, Is.EqualTo(4f));
        }

        [Test]
        public void Controller_Settings_ResolveInvalidValues()
        {
            var bad = new ShEl02_BrasasControllerSettings { CoolSeconds = float.NaN, ExplosionHeat = 3f, FireHeat = -1f, BurnedOutHeat = 0f };
            ShEl02_BrasasControllerSettings s = bad.Resolved();

            Assert.That(s.CoolSeconds, Is.EqualTo(6f));
            Assert.That(s.ExplosionHeat, Is.EqualTo(1f), "se recorta a 1");
            Assert.That(s.FireHeat, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(s.BurnedOutHeat, Is.EqualTo(1f));
        }

        [Test]
        public void Controller_Dispose_ReleasesItsSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            ShEl02_BrasasController controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 2));
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        [Test]
        public void Cooling_FollowsThePowerCurve_AndReachesZero()
        {
            const float power = 1.6f;
            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 0f, 6f, power), Is.EqualTo(1f));
            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 3f, 6f, power), Is.EqualTo(Mathf.Pow(0.5f, power)).Within(1e-5f));
            Assert.That(ShEl02_BrasasCooling.HeatAt(0.8f, 3f, 6f, power), Is.EqualTo(0.8f * Mathf.Pow(0.5f, power)).Within(1e-5f));
            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 6f, 6f, power), Is.EqualTo(0f));
            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 9f, 6f, power), Is.EqualTo(0f));
            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 1f, 0f, power), Is.EqualTo(0f), "sin duración: frío");

            float previous = 2f;
            for (int i = 0; i <= 60; i++)
            {
                float heat = ShEl02_BrasasCooling.HeatAt(1f, i * 0.1f, 6f, power);
                Assert.That(heat, Is.LessThanOrEqualTo(previous), "nunca sube mientras enfría");
                previous = heat;
            }

            Assert.That(ShEl02_BrasasCooling.HeatAt(1f, 1.5f, 6f, power), Is.LessThan(1f - 1.5f / 6f), "potencia > 1: cae más rápido que lineal al principio");
        }

        [Test]
        public void Cooling_ShouldWrite_OnlyOnRealChanges()
        {
            Assert.That(ShEl02_BrasasCooling.ShouldWrite(-1f, 0.7f, 0.005f), Is.True, "primera escritura");
            Assert.That(ShEl02_BrasasCooling.ShouldWrite(0.700f, 0.698f, 0.005f), Is.False, "menos que el paso");
            Assert.That(ShEl02_BrasasCooling.ShouldWrite(0.700f, 0.694f, 0.005f), Is.True);
            Assert.That(ShEl02_BrasasCooling.ShouldWrite(0.003f, 0f, 0.005f), Is.True, "llegar a 0 siempre se escribe");
            Assert.That(ShEl02_BrasasCooling.ShouldWrite(0f, 0f, 0.005f), Is.False, "frío: no escribe más");
        }

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new ShEl02_BrasasScenario();
            scenario.Begin(NewContext(new XorShiftRandom(1010)));

            Assert.That(scenario.LastCueSeconds, Is.LessThan(8f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Scenario_WithRealModels_ExplosionLeavesTheRubbleGlowing_AndItCoolsInsideTheLoop()
        {
            var random = new XorShiftRandom(1010);
            using var destructible = new DestructibleModel(_domain, DestructibleSettings.CreateDefault());
            using var combustion = new CombustionModel(_domain, _clock, random, CombustionSettings.CreateDefault());
            using ShEl02_BrasasController controller = NewController();
            var scenario = new ShEl02_BrasasScenario();
            scenario.Begin(NewContext(random));

            const float dt = 1f / 30f;
            while (_clock.Time < 8f - 1e-4f)
            {
                _clock.Advance(dt);
                combustion.Tick(dt);
                scenario.Tick(_clock.Time, dt);
            }

            Assert.That(_seen.Count, Is.EqualTo(1), "una explosión, un cue");
            Assert.That(_seen[0].Target, Is.EqualTo(scenario.Pile));
            Assert.That(_seen[0].Heat01, Is.EqualTo(1f));
            Assert.That(_seenAt[0], Is.InRange(0.45f, 0.6f), "llega a 0,5 s, antes de la captura (1,0 s)");
            Assert.That(_seenAt[0] + _seen[0].CoolSeconds, Is.LessThan(8f), "se enfría antes del reinicio");
            Assert.That(destructible.IsDestroyed(scenario.Pile), Is.False, "la pila queda en pie (es la etapa, no la destrucción)");
            float heatAtCapture = ShEl02_BrasasCooling.HeatAt(_seen[0].Heat01, 1.0f - _seenAt[0], _seen[0].CoolSeconds, 1.6f);
            Assert.That(heatAtCapture, Is.GreaterThan(0.8f), "en la captura sigue al rojo");
            Assert.That(_log.Errors, Is.Empty);
        }

        private IScenarioContext NewContext(IRandom random)
        {
            var anchors = new FakeAnchors(Vector3.zero);
            anchors.Set(ShEl02_BrasasScenario.PileKey, new Vector3(0f, 0.75f, 0.3f));
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), random, anchors, new FakeWorld(anchors), 8f);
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

    /// <summary>SH-EL-02 · grafo generado (necesita Unity y el grafo generado): fuera de Unity se ignora.</summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl02_BrasasGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShEl02_BrasasGraphs.GraphPath;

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
        public void Graph_SupportsVfx()
        {
            Assert.That(_report.SupportsVfx, Is.True, "lo usa la salida de malla de PS-02");
        }

        [Test]
        public void Graph_MatchesTheDeclaredChecks()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            Assert.That(_report.VertexPositionConnected, Is.False, "vertexDisplacement: No");
            Assert.That(_report.NodeTypes, Has.Member("SineNode"), "trigonometry: Yes (a nivel del grafo)");
            Assert.That(_report.NodeTypes, Has.No.Member("DistanceNode"), "vectorOps: No");
            Assert.That(_report.NodeTypes, Has.No.Member("DotProductNode"), "vectorOps: No");
            Assert.That(_report.NodeTypes, Has.No.Member("NormalizeNode"), "vectorOps: No");
            Assert.That(_report.NodeTypes, Has.No.Member("LengthNode"), "vectorOps: No");
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(5));
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(3));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[]
            {
                "_ColorBase", "_IntensidadEmision", "_DensidadGrietas", "_VelocidadParpadeo", "_Calor",
            }), "PS-02 busca _ColorBase y _Calor");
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
