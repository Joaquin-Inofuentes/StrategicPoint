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
    /// SH-TR-03 sin Unity: reparto de llamas en un área, llamas de nodos que siguen el calor, determinismo, escenario y
    /// la cadena escenario -> GrenadeModel (incendiaria) -> controller (llamas de 0,3 a 4,8 s).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr03_LlamasTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<FlameCue> _flames;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _flames = new List<FlameCue>();
            _subscription = _cues.Subscribe<FlameCue>((in FlameCue c) => _flames.Add(c));
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        [Test]
        public void Controller_DistributesFlamesInArea()
        {
            using var controller = NewController(1);
            var center = new Vector3(2f, 0.3f, -1f);
            ShTr03_LlamasControllerSettings s = controller.Settings;

            _domain.Publish(new FireAreaStarted(7, center, 1.2f, 4.5f));

            int ring = ShTr03_LlamasController.RingCount(1.2f, s);
            Assert.That(ring, Is.EqualTo(5));
            Assert.That(_flames.Count, Is.EqualTo(1 + ring));
            Assert.That(_flames.All(f => f.Active), Is.True);
            Assert.That(_flames.Select(f => f.FlameId).Distinct().Count(), Is.EqualTo(_flames.Count), "ids distintos");
            Assert.That(_flames.All(f => f.FlameId >= ShTr03_LlamasController.AreaFlameIdBase), Is.True);
            Assert.That(_flames[0].Position, Is.EqualTo(center), "la central en el centro");
            Assert.That(_flames[0].Size, Is.EqualTo(1.2f * s.CenterSizeScale).Within(1e-5f));
            for (int i = 1; i < _flames.Count; i++)
            {
                Vector3 offset = _flames[i].Position - center;
                Assert.That(offset.y, Is.EqualTo(0f).Within(1e-5f));
                Assert.That(offset.magnitude, Is.InRange(1.2f * s.RingRadiusMin - 1e-4f, 1.2f * s.RingRadiusMax + 1e-4f));
                Assert.That(_flames[i].Size, Is.LessThan(_flames[0].Size));
                Assert.That(_flames[i].Intensity01, Is.InRange(s.RingIntensityMin, s.RingIntensityMax));
            }

            // Repartidas alrededor: ningún semicírculo vacío (los ángulos están espaciados con desorden acotado).
            float[] angles = _flames.Skip(1).Select(f => Mathf.Atan2(f.Position.z - center.z, f.Position.x - center.x)).OrderBy(a => a).ToArray();
            float maxGap = 0f;
            for (int i = 0; i < angles.Length; i++)
            {
                float next = i + 1 < angles.Length ? angles[i + 1] : angles[0] + Mathf.PI * 2f;
                maxGap = Mathf.Max(maxGap, next - angles[i]);
            }

            Assert.That(maxGap, Is.LessThan(Mathf.PI));

            int[] ids = _flames.Select(f => f.FlameId).ToArray();
            _flames.Clear();
            _domain.Publish(new FireAreaEnded(7, center));
            Assert.That(_flames.Count, Is.EqualTo(ids.Length));
            Assert.That(_flames.All(f => !f.Active), Is.True);
            Assert.That(_flames.Select(f => f.FlameId).ToArray(), Is.EquivalentTo(ids));
            Assert.That(controller.ActiveFlames, Is.EqualTo(0));
        }

        [Test]
        public void Controller_RingCount_ScalesWithRadius_AndIsClamped()
        {
            ShTr03_LlamasControllerSettings s = ShTr03_LlamasControllerSettings.CreateDefault();
            Assert.That(ShTr03_LlamasController.RingCount(0.1f, s), Is.EqualTo(s.RingMin));
            Assert.That(ShTr03_LlamasController.RingCount(2f, s), Is.EqualTo(8));
            Assert.That(ShTr03_LlamasController.RingCount(50f, s), Is.EqualTo(s.RingMax));
        }

        [Test]
        public void Controller_SameSeed_SameFlames()
        {
            using (var a = NewController(42))
            {
                _domain.Publish(new FireAreaStarted(1, Vector3.zero, 2.5f, 7f));
            }

            Vector3[] first = _flames.Select(f => f.Position).ToArray();
            _flames.Clear();
            using (var b = NewController(42))
            {
                _domain.Publish(new FireAreaStarted(1, Vector3.zero, 2.5f, 7f));
            }

            Assert.That(_flames.Select(f => f.Position).ToArray(), Is.EqualTo(first));
        }

        [Test]
        public void Controller_RestartedArea_TurnsOldFlamesOff()
        {
            using var controller = NewController(1);
            _domain.Publish(new FireAreaStarted(3, Vector3.zero, 1f, 4f));
            int first = _flames.Count;
            _flames.Clear();

            _domain.Publish(new FireAreaStarted(3, Vector3.one, 1f, 4f));

            Assert.That(_flames.Take(first).All(f => !f.Active), Is.True, "primero se apagan las viejas");
            Assert.That(_flames.Skip(first).All(f => f.Active), Is.True);
            Assert.That(controller.ActiveFlames, Is.EqualTo(_flames.Count - first));
        }

        [Test]
        public void Controller_EntityFlame_FollowsHeat_AndGoesOut()
        {
            using var controller = NewController(1);
            var node = new EntityId(3);
            var position = new Vector3(1f, 0f, 2f);
            ShTr03_LlamasControllerSettings s = controller.Settings;

            _domain.Publish(new FlammableRegistered(node, position, 0.6f, 1f, 0.2f));
            _domain.Publish(new BurnProgressChanged(node, 0.1f, 0.5f));          // sin encender: nada
            _domain.Publish(new IgnitionStarted(node, position + Vector3.up));
            _domain.Publish(new BurnProgressChanged(node, 0.2f, 0.36f));         // cambio menor al paso: nada
            _domain.Publish(new BurnProgressChanged(node, 0.4f, 0.8f));
            _domain.Publish(new BurnProgressChanged(node, 1f, 0.01f));           // consumido y frío: se apaga
            _domain.Publish(new BurnedOut(node));                                // ya apagada: nada

            Assert.That(_flames.Count, Is.EqualTo(3));
            Assert.That(_flames[0].FlameId, Is.EqualTo(3));
            Assert.That(_flames[0].Position, Is.EqualTo(position), "la llama va sobre el nodo registrado");
            Assert.That(_flames[0].Size, Is.EqualTo(0.6f * s.EntitySizeScale).Within(1e-5f));
            Assert.That(_flames[0].Intensity01, Is.EqualTo(s.IgnitionIntensity).Within(1e-5f));
            Assert.That(_flames[1].Intensity01, Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(_flames[2].Active, Is.False);
            Assert.That(controller.ActiveFlames, Is.EqualTo(0));
        }

        [Test]
        public void Controller_UnregisteredNode_UsesIgnitionPoint_AndBurnedOutTurnsOff()
        {
            using var controller = NewController(1);
            var node = new EntityId(9);
            var point = new Vector3(0f, 0.5f, 0f);

            _domain.Publish(new IgnitionStarted(node, point));
            _domain.Publish(new BurnedOut(node));

            Assert.That(_flames.Count, Is.EqualTo(2));
            Assert.That(_flames[0].Position, Is.EqualTo(point));
            Assert.That(_flames[0].Size, Is.EqualTo(controller.Settings.DefaultEntitySize));
            Assert.That(_flames[1].Active, Is.False);
        }

        [Test]
        public void Settings_ZeroesTakeDefaults()
        {
            ShTr03_LlamasControllerSettings resolved = default(ShTr03_LlamasControllerSettings).WithDefaults();
            ShTr03_LlamasControllerSettings d = ShTr03_LlamasControllerSettings.CreateDefault();

            Assert.That(resolved.CenterSizeScale, Is.EqualTo(d.CenterSizeScale));
            Assert.That(resolved.RingMin, Is.EqualTo(d.RingMin));
            Assert.That(resolved.RingMax, Is.EqualTo(d.RingMax));
            Assert.That(resolved.RingRadiusMax, Is.EqualTo(d.RingRadiusMax));
            Assert.That(resolved.OffHeat, Is.EqualTo(d.OffHeat));
        }

        [Test]
        public void Scenario_FitsInLoop_AndFollowsTheFicha()
        {
            var scenario = new ShTr03_LlamasScenario();
            var anchors = new ShTr01_VegetacionVientoTests.FakeAnchors();
            var fire = new Vector3(0f, 0.32f, 0.3f);
            anchors.Set(ShTr03_LlamasScenario.FireAnchor, fire);
            var winds = new List<(float time, WindChangeRequested wind)>();
            var grenades = new List<(float time, GrenadeThrown grenade)>();
            using ISubscription a = _domain.Subscribe<WindChangeRequested>((in WindChangeRequested c) => winds.Add((_clock.Time, c)));
            using ISubscription b = _domain.Subscribe<GrenadeThrown>((in GrenadeThrown c) => grenades.Add((_clock.Time, c)));
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), anchors,
                new ShTr01_VegetacionVientoTests.FakeWorld(), ShTr03_LlamasScenario.LoopSeconds));

            const float dt = 0.05f;
            while (_clock.Time < ShTr03_LlamasScenario.LoopSeconds)
            {
                scenario.Tick(_clock.Time, dt);
                _clock.Advance(dt);
            }

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(grenades.Count, Is.EqualTo(1));
            Assert.That(grenades[0].grenade.Kind, Is.EqualTo(GrenadeKind.Incendiary));
            Assert.That(grenades[0].grenade.Origin, Is.EqualTo(fire));
            Assert.That(grenades[0].time + grenades[0].grenade.FuseSeconds, Is.EqualTo(0.3f).Within(dt + 1e-4f));
            Assert.That(winds.Count, Is.EqualTo(2));
            Assert.That(winds[0].wind.Speed, Is.EqualTo(0f));
            Assert.That(winds[1].time, Is.EqualTo(2.5f).Within(dt + 1e-4f));
            Assert.That(winds[1].wind.Speed, Is.GreaterThan(0f));
            Assert.That(Mathf.Abs(Vector3.Dot(winds[1].wind.Direction, Vector3.forward)), Is.LessThan(1e-4f), "lateral a la cámara");
        }

        [Test]
        public void Chain_IncendiaryArea_FlamesFromPoint3To4Point8()
        {
            using var rig = new ModelTestRig();
            GrenadeSettings grenadeSettings = GrenadeSettings.CreateDefault();
            grenadeSettings.FireRadius = 1.2f;
            grenadeSettings.FireSeconds = 4.5f;
            rig.Own(new GrenadeModel(rig.Bus, rig.Clock, rig.Scheduler, new FlatGroundFake(0.3f, SurfaceKind.Dirt), grenadeSettings));
            var cues = new CueBus(rig.Log);
            var on = new List<float>();
            var off = new List<float>();
            using ISubscription s = cues.Subscribe<FlameCue>((in FlameCue c) => (c.Active ? on : off).Add(rig.Clock.Time));
            using var controller = new ShTr03_LlamasController(rig.Bus, cues, rig.Clock, rig.Log, rig.Random,
                ShTr03_LlamasControllerSettings.CreateDefault());
            var anchors = new ShTr01_VegetacionVientoTests.FakeAnchors();
            anchors.Set(ShTr03_LlamasScenario.FireAnchor, new Vector3(0f, 0.32f, 0.3f));
            var scenario = new ShTr03_LlamasScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, anchors, new ShTr01_VegetacionVientoTests.FakeWorld(), 6f));

            const float dt = 1f / 60f;
            while (rig.Clock.Time < 6f)
            {
                scenario.Tick(rig.Clock.Time, dt);
                rig.Step(dt);
            }

            Assert.That(on.Count, Is.EqualTo(6), string.Join(" | ", rig.Log.Errors));
            Assert.That(on.Min(), Is.EqualTo(0.3f).Within(0.05f));
            Assert.That(off.Count, Is.EqualTo(6));
            Assert.That(off.Min(), Is.EqualTo(4.8f).Within(0.05f));
            Assert.That(rig.Log.Errors, Is.Empty);
        }

        private ShTr03_LlamasController NewController(int seed)
        {
            return new ShTr03_LlamasController(_domain, _cues, _clock, _log, new XorShiftRandom(seed),
                ShTr03_LlamasControllerSettings.CreateDefault());
        }
    }

    /// <summary>SH-TR-03 con Unity (lee el .shadergraph generado; el runner en sombra los excluye con <c>--exclude Unity</c>).</summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Unity")]
    public sealed class ShTr03_LlamasGraphTests
    {
        private const string GraphPath = "Assets/E_VFX/Final/Shaders/SH-TR-03_Llamas.shadergraph";

        private static SgReport Inspect()
        {
            if (!File.Exists(GraphPath))
            {
                Assert.Ignore("Falta el grafo generado de SH-TR-03 (correr GenerateOnly -vfxOnly SH-TR-03).");
            }

            return Sg.Inspect(GraphPath);
        }

        [Test]
        public void Graph_VertexPositionConnected()
        {
            SgReport r = Inspect();
            Assert.That(r.Errors, Is.EqualTo(0), string.Join(" | ", r.ErrorMessages));
            Assert.That(r.VertexPositionConnected, Is.True);
        }

        [Test]
        public void Graph_ChecksAndSubgraphs()
        {
            SgReport r = Inspect();
            Assert.That(r.NodeTypes, Does.Contain("SineNode"));
            Assert.That(r.NodeTypes, Does.Contain("DotProductNode"));
            Assert.That(r.NodeTypes, Does.Contain("NormalizeNode"));
            Assert.That(r.SubGraphs, Is.GreaterThanOrEqualTo(5));
            Assert.That(r.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(r.NamingViolations, Is.Empty);
            Assert.That(r.PropertyReferences, Does.Contain("_Intensidad"));
            Assert.That(r.PropertyReferences, Does.Contain("_Fase"));
        }
    }
}
