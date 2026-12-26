// VFXFinal · A1 · contrato v1
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Editor.Effects;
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
    /// SH-OP-01 · Degradación de destruibles: controller, anillo de impactos, rampa de la vista y escenario con los
    /// modelos reales (DestructibleModel con PublishOnEveryHit + CombustionModel). C# puro: corre en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp01_DegradacionTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<SurfaceDamageCue> _seen;
        private ISubscription _spy;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _seen = new List<SurfaceDamageCue>();
            _spy = _cues.Subscribe<SurfaceDamageCue>(Record);
        }

        [TearDown]
        public void TearDown()
        {
            _spy.Dispose();
        }

        private void Record(in SurfaceDamageCue cue)
        {
            _seen.Add(cue);
        }

        private ShOp01_DegradacionController NewController()
        {
            return new ShOp01_DegradacionController(_domain, _cues, _clock, _log, ShOp01_DegradacionControllerSettings.CreateDefault());
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_MapsStageToCue()
        {
            using ShOp01_DegradacionController controller = NewController();
            var wall = new EntityId(3);
            var point = new Vector3(1f, 2f, 3f);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 100f, 4, Vector3.zero));

            _domain.Publish(new DestructibleStageChanged(wall, 1, 4, 0.64f, SurfaceKind.Concrete, point, Vector3.forward, DamageKind.Bullet));

            Assert.That(_seen.Count, Is.EqualTo(1));
            SurfaceDamageCue cue = _seen[0];
            Assert.That(cue.Target, Is.EqualTo(wall));
            Assert.That(cue.Integrity01, Is.EqualTo(0.64f).Within(1e-5f));
            Assert.That(cue.Stage, Is.EqualTo(1));
            Assert.That(cue.WorldPoint, Is.EqualTo(point));
            Assert.That(cue.Radius, Is.EqualTo(controller.Settings.BulletRadius).Within(1e-5f));
            Assert.That(cue.Burn01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_RadiusDependsOnCause_FireLeavesNoMark()
        {
            using ShOp01_DegradacionController controller = NewController();
            var wall = new EntityId(1);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 100f, 4, Vector3.zero));

            _domain.Publish(new DestructibleStageChanged(wall, 1, 4, 0.5f, SurfaceKind.Concrete, Vector3.one, Vector3.forward, DamageKind.Explosion));
            _domain.Publish(new DestructibleStageChanged(wall, 2, 4, 0.3f, SurfaceKind.Concrete, Vector3.up, Vector3.up, DamageKind.Fire));

            Assert.That(_seen.Count, Is.EqualTo(2));
            Assert.That(_seen[0].Radius, Is.EqualTo(controller.Settings.ExplosionRadius).Within(1e-5f));
            Assert.That(_seen[1].Radius, Is.EqualTo(0f), "el fuego no deja marca nueva");
            Assert.That(_seen[1].WorldPoint, Is.EqualTo(Vector3.one), "sin marca nueva se repite el último punto");
        }

        [Test]
        public void Controller_BurnOfDestructible_UpdatesBurn01_AndIgnoresOthers()
        {
            using ShOp01_DegradacionController controller = NewController();
            var wall = new EntityId(1);
            var crate = new EntityId(2);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 100f, 4, Vector3.zero));

            _domain.Publish(new BurnProgressChanged(crate, 0.5f, 1f));
            Assert.That(_seen, Is.Empty, "un inflamable que no es destruible no es asunto de SH-OP-01");

            _domain.Publish(new BurnProgressChanged(wall, 0.4f, 1f));
            Assert.That(_seen.Count, Is.EqualTo(1));
            Assert.That(_seen[0].Burn01, Is.EqualTo(0.4f).Within(1e-5f));
            Assert.That(_seen[0].Integrity01, Is.EqualTo(1f));
            Assert.That(_seen[0].Radius, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_SmallChangeWithoutMark_IsNotRepeated()
        {
            using ShOp01_DegradacionController controller = NewController();
            var wall = new EntityId(1);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 100f, 4, Vector3.zero));
            _domain.Publish(new BurnProgressChanged(wall, 0.300f, 1f));
            _domain.Publish(new BurnProgressChanged(wall, 0.305f, 1f));
            _domain.Publish(new DestructibleStageChanged(wall, 0, 4, 0.995f, SurfaceKind.Concrete, Vector3.zero, Vector3.up, DamageKind.Fire));

            Assert.That(_seen.Count, Is.EqualTo(1), "cambios menores a 0,01 sin golpe nuevo no se publican");
        }

        [Test]
        public void Controller_EveryBulletPublishes_EvenWithoutStageChange()
        {
            using ShOp01_DegradacionController controller = NewController();
            var wall = new EntityId(1);
            _domain.Publish(new DestructibleRegistered(wall, SurfaceKind.Concrete, 100f, 4, Vector3.zero));

            _domain.Publish(new DestructibleStageChanged(wall, 0, 4, 0.995f, SurfaceKind.Concrete, Vector3.left, Vector3.forward, DamageKind.Bullet));
            _domain.Publish(new DestructibleStageChanged(wall, 0, 4, 0.990f, SurfaceKind.Concrete, Vector3.right, Vector3.forward, DamageKind.Bullet));

            Assert.That(_seen.Count, Is.EqualTo(2), "cada golpe trae una marca nueva");
        }

        [Test]
        public void Controller_Dispose_ReleasesItsSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            ShOp01_DegradacionController controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 3));

            controller.Dispose();
            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        [Test]
        public void Settings_Resolved_ReplacesZeros()
        {
            ShOp01_DegradacionControllerSettings resolved = default(ShOp01_DegradacionControllerSettings).Resolved();
            ShOp01_DegradacionControllerSettings defaults = ShOp01_DegradacionControllerSettings.CreateDefault();

            Assert.That(resolved.BulletRadius, Is.EqualTo(defaults.BulletRadius));
            Assert.That(resolved.ExplosionRadius, Is.EqualTo(defaults.ExplosionRadius));
            Assert.That(resolved.DefaultRadius, Is.EqualTo(defaults.DefaultRadius));
            Assert.That(resolved.MinDamageStep, Is.EqualTo(defaults.MinDamageStep));
        }

        // ------------------------------------------------------------------ lógica pura de la vista

        [Test]
        public void Impacts_RingBufferKeepsLastFour()
        {
            var ring = new ShOp01_DegradacionImpactRing(4);
            for (int i = 0; i < 6; i++)
            {
                ring.Add(new Vector3(i, 0f, 0f), 0.5f, i);
            }

            Assert.That(ring.Count, Is.EqualTo(4));
            Assert.That(ring.Contains(new Vector3(0f, 0f, 0f)), Is.False, "la más vieja se pisó");
            Assert.That(ring.Contains(new Vector3(1f, 0f, 0f)), Is.False);
            for (int i = 2; i < 6; i++)
            {
                Assert.That(ring.Contains(new Vector3(i, 0f, 0f)), Is.True, "queda la marca " + i);
            }

            Assert.That(ring.Newest, Is.EqualTo(new Vector3(5f, 0f, 0f)));
        }

        [Test]
        public void Impacts_OpenFromZeroToTheirRadius_AndZeroRadiusIsIgnored()
        {
            var ring = new ShOp01_DegradacionImpactRing(4);
            ring.Add(Vector3.one, 0f, 0f);
            Assert.That(ring.Count, Is.EqualTo(0), "radio 0 = sin marca");

            ring.Add(Vector3.one, 0.8f, 1f);
            Assert.That(ring.TryGet(0, 1f, 0.25f, out _, out float atStart), Is.True);
            Assert.That(ring.TryGet(0, 1.125f, 0.25f, out _, out float half), Is.True);
            Assert.That(ring.TryGet(0, 2f, 0.25f, out Vector3 point, out float open), Is.True);
            Assert.That(atStart, Is.EqualTo(0f).Within(1e-5f));
            Assert.That(half, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(open, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(point, Is.EqualTo(Vector3.one));
            Assert.That(ring.TryGet(1, 2f, 0.25f, out _, out _), Is.False, "lugar vacío");
            Assert.That(ring.IsOpening(1.1f, 0.25f), Is.True);
            Assert.That(ring.IsOpening(2f, 0.25f), Is.False);

            ring.Clear();
            Assert.That(ring.Count, Is.EqualTo(0));
        }

        [Test]
        public void Ramp_StartsFromTheVisibleValue_WithoutJumps()
        {
            ShOp01_DegradacionRamp ramp = ShOp01_DegradacionRamp.At(1f);
            ramp.StartTo(0.5f, 10f, 1f);
            Assert.That(ramp.ValueAt(10.5f, 1f), Is.EqualTo(0.75f).Within(1e-5f));

            ramp.StartTo(0f, 10.5f, 1f);
            Assert.That(ramp.ValueAt(10.5f, 1f), Is.EqualTo(0.75f).Within(1e-5f), "el nuevo tramo arranca donde estaba");
            Assert.That(ramp.ValueAt(12f, 1f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(ramp.IsMoving(11f, 1f), Is.True);
            Assert.That(ramp.IsMoving(12f, 1f), Is.False);
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new ShOp01_DegradacionScenario();
            scenario.Begin(NewContext(new XorShiftRandom(1001)));

            Assert.That(scenario.LastCueSeconds, Is.LessThan(8f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(7));
        }

        [Test]
        public void Scenario_WithRealModels_DegradesBurnsAndDestroysTheWall()
        {
            DestructibleSettings destructibleSettings = DestructibleSettings.CreateDefault();
            destructibleSettings.PublishOnEveryHit = true;
            var random = new XorShiftRandom(1001);
            using var destructible = new DestructibleModel(_domain, destructibleSettings);
            using var combustion = new CombustionModel(_domain, _clock, random, CombustionSettings.CreateDefault());
            using ShOp01_DegradacionController controller = NewController();
            var scenario = new ShOp01_DegradacionScenario();
            scenario.Begin(NewContext(random));

            float captureIntegrity = -1f;
            RunLoop(scenario, combustion, 8f, 5.5f, () => captureIntegrity = LastIntegrity());

            SurfaceDamageCue[] marks = _seen.Where(c => c.Radius > 0f).ToArray();
            Assert.That(marks.Length, Is.EqualTo(5), "3 balas + explosión + golpe final");
            Assert.That(marks[0].Radius, Is.EqualTo(controller.Settings.BulletRadius).Within(1e-5f));
            Assert.That(marks[3].Radius, Is.EqualTo(controller.Settings.ExplosionRadius).Within(1e-5f));
            Assert.That(captureIntegrity, Is.InRange(0.05f, 0.3f), "en la captura (5,5 s) el muro está muy dañado pero en pie");
            SurfaceDamageCue last = _seen[_seen.Count - 1];
            Assert.That(last.Integrity01, Is.EqualTo(0f), "el golpe de 6 s lo destruye");
            Assert.That(last.Stage, Is.EqualTo(3));
            Assert.That(last.Burn01, Is.GreaterThan(0.3f), "sigue quemándose hasta el final del loop");
            Assert.That(destructible.IsDestroyed(scenario.Wall), Is.True);
            Assert.That(_log.Errors, Is.Empty);
        }

        private float LastIntegrity()
        {
            return _seen.Count > 0 ? _seen[_seen.Count - 1].Integrity01 : 1f;
        }

        private void RunLoop(TimelineScenario scenario, CombustionModel combustion, float loop, float captureAt, System.Action onCapture)
        {
            const float dt = 1f / 30f;
            bool captured = false;
            while (_clock.Time < loop - 1e-4f)
            {
                _clock.Advance(dt);
                combustion.Tick(dt);
                scenario.Tick(_clock.Time, dt);
                if (!captured && _clock.Time >= captureAt)
                {
                    captured = true;
                    onCapture();
                }
            }
        }

        private IScenarioContext NewContext(IRandom random)
        {
            var anchors = new FakeAnchors(new Vector3(10f, 0f, 20f));
            anchors.Set(ShOp01_DegradacionScenario.WallKey, new Vector3(10f, 1.4f, 20.6f));
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), random, anchors, new FakeWorld(anchors), 8f);
        }

        /// <summary>Anclas en memoria (estación sin rotar).</summary>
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

        /// <summary>Mundo en memoria: entidades en la posición de su ancla.</summary>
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

    /// <summary>
    /// SH-OP-01 · grafo generado (necesita Unity y el grafo ya generado por GenerateOnly -vfxOnly SH-OP-01): fuera de
    /// Unity se ignora.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp01_DegradacionGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShOp01_DegradacionGraphs.GraphPath;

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
        public void Graph_VertexPositionConnected()
        {
            Assert.That(_report.VertexPositionConnected, Is.True);
        }

        [Test]
        public void Graph_AlphaClipEnabled()
        {
            StringAssert.Contains("AlphaClip", _report.Target);
            StringAssert.Contains("DosCaras", _report.Target);
        }

        [Test]
        public void Graph_MatchesTheDeclaredChecks()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(2));
            Assert.That(_report.NodeTypes, Has.Member("DistanceNode"), "vectorOps: Yes");
            string[] trig = { "SineNode", "CosineNode", "TangentNode", "Arctangent2Node", "PolarCoordinatesNode" };
            Assert.That(_report.NodeTypes.Intersect(trig), Is.Empty, "trigonometry: No");
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(6));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[] { "_Integridad", "_Quemado", "_Impacto0", "_Impacto3" }));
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
