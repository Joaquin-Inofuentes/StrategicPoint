// VFXFinal · A3 · contrato v1
using System;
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
    /// SH-TR-01 sin Unity: controller (explosión -> empujón, quemado -> FoliageBurnCue con umbral), ajustes, escenario
    /// dentro del loop y la cadena completa escenario -> GrenadeModel -> controller (la explosión llega a los 5 s).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr01_VegetacionVientoTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<FoliageImpulseCue> _impulses;
        private List<FoliageBurnCue> _burns;
        private ISubscription _impulseSubscription;
        private ISubscription _burnSubscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _impulses = new List<FoliageImpulseCue>();
            _burns = new List<FoliageBurnCue>();
            _impulseSubscription = _cues.Subscribe<FoliageImpulseCue>(OnImpulse);
            _burnSubscription = _cues.Subscribe<FoliageBurnCue>(OnBurn);
        }

        [TearDown]
        public void TearDown()
        {
            _impulseSubscription.Dispose();
            _burnSubscription.Dispose();
        }

        [Test]
        public void Controller_ExplosionPublishesImpulse_WithScaledRadius()
        {
            using var controller = NewController();
            var position = new Vector3(-3f, 0.3f, 0.5f);

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, position, Vector3.up, 4f, 0.6f, SurfaceKind.Grass));

            Assert.That(_impulses.Count, Is.EqualTo(1));
            Assert.That(_impulses[0].Position, Is.EqualTo(position));
            Assert.That(_impulses[0].Radius, Is.EqualTo(8f).Within(1e-5f), "radio x ImpulseRadiusScale (2)");
            Assert.That(_impulses[0].Strength01, Is.EqualTo(0.6f).Within(1e-5f));
        }

        [Test]
        public void Controller_WeakOrPointlessExplosion_IsIgnored()
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 4f, 0.01f, SurfaceKind.Grass));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 0f, 1f, SurfaceKind.Grass));

            Assert.That(_impulses, Is.Empty);
        }

        [Test]
        public void Controller_StrengthIsSaturated()
        {
            ShTr01_VegetacionVientoControllerSettings settings = ShTr01_VegetacionVientoControllerSettings.CreateDefault();
            settings.ImpulsePowerScale = 3f;
            using var controller = NewController(settings);

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.zero, Vector3.up, 2f, 0.8f, SurfaceKind.Dirt));

            Assert.That(_impulses[0].Strength01, Is.EqualTo(1f));
        }

        [Test]
        public void Controller_BurnIsThrottled_ButAlwaysReachesOne()
        {
            using var controller = NewController();
            var plant = new EntityId(4);

            _domain.Publish(new BurnProgressChanged(plant, 0.1f, 0.5f));
            _domain.Publish(new BurnProgressChanged(plant, 0.105f, 0.5f));   // menos que MinBurnStep: no se publica
            _domain.Publish(new BurnProgressChanged(plant, 0.2f, 0.6f));
            _domain.Publish(new BurnProgressChanged(plant, 0.995f, 0.2f));
            _domain.Publish(new BurnProgressChanged(plant, 1f, 0f));        // llega a 1: se publica aunque el paso sea chico
            _domain.Publish(new BurnProgressChanged(plant, 1f, 0f));        // repetido: no
            _domain.Publish(new BurnProgressChanged(EntityId.None, 0.5f, 0.5f));

            Assert.That(_burns.Select(b => b.Burn01).ToArray(), Is.EqualTo(new[] { 0.1f, 0.2f, 0.995f, 1f }));
            Assert.That(_burns.All(b => b.Target == plant), Is.True);
        }

        [Test]
        public void Controller_BurnIsPerEntity()
        {
            using var controller = NewController();

            _domain.Publish(new BurnProgressChanged(new EntityId(1), 0.3f, 0.5f));
            _domain.Publish(new BurnProgressChanged(new EntityId(2), 0.3f, 0.5f));

            Assert.That(_burns.Count, Is.EqualTo(2));
        }

        [Test]
        public void Controller_AfterDispose_PublishesNothing()
        {
            ShTr01_VegetacionVientoController controller = NewController();
            controller.Dispose();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 4f, 0.6f, SurfaceKind.Grass));
            _domain.Publish(new BurnProgressChanged(new EntityId(1), 0.3f, 0.5f));

            Assert.That(_impulses, Is.Empty);
            Assert.That(_burns, Is.Empty);
        }

        [Test]
        public void Settings_ZeroesTakeDefaults()
        {
            ShTr01_VegetacionVientoControllerSettings resolved = default(ShTr01_VegetacionVientoControllerSettings).WithDefaults();
            ShTr01_VegetacionVientoControllerSettings defaults = ShTr01_VegetacionVientoControllerSettings.CreateDefault();

            Assert.That(resolved.ImpulseRadiusScale, Is.EqualTo(defaults.ImpulseRadiusScale));
            Assert.That(resolved.ImpulsePowerScale, Is.EqualTo(defaults.ImpulsePowerScale));
            Assert.That(resolved.MinImpulseStrength, Is.EqualTo(defaults.MinImpulseStrength));
            Assert.That(resolved.MinBurnStep, Is.EqualTo(defaults.MinBurnStep));
        }

        [Test]
        public void Scenario_FitsInLoop_AndFollowsTheFicha()
        {
            var scenario = new ShTr01_VegetacionVientoScenario();
            var anchors = new FakeAnchors();
            var explosion = new Vector3(-3.3f, 0.4f, 0.3f);
            anchors.Set(ShTr01_VegetacionVientoScenario.ExplosionAnchor, explosion);
            var winds = new List<WindChangeRequested>();
            var windTimes = new List<float>();
            var grenades = new List<GrenadeThrown>();
            var grenadeTimes = new List<float>();
            using ISubscription a = _domain.Subscribe<WindChangeRequested>((in WindChangeRequested c) => { winds.Add(c); windTimes.Add(_clock.Time); });
            using ISubscription b = _domain.Subscribe<GrenadeThrown>((in GrenadeThrown c) => { grenades.Add(c); grenadeTimes.Add(_clock.Time); });

            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), anchors, new FakeWorld(),
                ShTr01_VegetacionVientoScenario.LoopSeconds));
            const float dt = 0.05f;
            for (float t = 0f; t < ShTr01_VegetacionVientoScenario.LoopSeconds; t += dt)
            {
                scenario.Tick(_clock.Time, dt);
                _clock.Advance(dt);
            }

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(winds.Count, Is.EqualTo(3), "suave, ráfaga y calma");
            Assert.That(windTimes[0], Is.EqualTo(0f).Within(1e-4f));
            Assert.That(windTimes[1], Is.EqualTo(3f).Within(dt + 1e-4f));
            Assert.That(windTimes[2], Is.EqualTo(6.5f).Within(dt + 1e-4f));
            Assert.That(winds[1].Speed, Is.GreaterThan(winds[0].Speed));
            Assert.That(winds[2].Speed, Is.LessThan(winds[0].Speed));
            Assert.That(winds[0].Direction.magnitude, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(grenades.Count, Is.EqualTo(1));
            Assert.That(grenades[0].Origin, Is.EqualTo(explosion));
            Assert.That(grenades[0].Kind, Is.EqualTo(GrenadeKind.Fragmentation));
            Assert.That(grenadeTimes[0] + grenades[0].FuseSeconds, Is.EqualTo(5f).Within(dt + 1e-4f));
        }

        [Test]
        public void Scenario_Interaction_ThrowsAnotherExplosion()
        {
            var scenario = new ShTr01_VegetacionVientoScenario();
            int grenades = 0;
            using ISubscription b = _domain.Subscribe<GrenadeThrown>((in GrenadeThrown c) => grenades++);
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1), new FakeAnchors(), new FakeWorld(), 8f));

            scenario.TriggerInteraction();

            Assert.That(grenades, Is.EqualTo(1));
        }

        [Test]
        public void Chain_ScenarioGrenadeController_ImpulseArrivesAtFiveSeconds()
        {
            using var rig = new ModelTestRig();
            GrenadeSettings grenadeSettings = GrenadeSettings.CreateDefault();
            grenadeSettings.FragmentationPower01 = 0.6f;
            grenadeSettings.FragmentationRadius = 4f;
            rig.Own(new GrenadeModel(rig.Bus, rig.Clock, rig.Scheduler, new FlatGroundFake(0.3f, SurfaceKind.Grass), grenadeSettings));
            var cues = new CueBus(rig.Log);
            var impulses = new List<FoliageImpulseCue>();
            var impulseTimes = new List<float>();
            using ISubscription s = cues.Subscribe<FoliageImpulseCue>((in FoliageImpulseCue c) => { impulses.Add(c); impulseTimes.Add(rig.Clock.Time); });
            using var controller = new ShTr01_VegetacionVientoController(rig.Bus, cues, rig.Clock, rig.Log,
                ShTr01_VegetacionVientoControllerSettings.CreateDefault());
            var anchors = new FakeAnchors();
            anchors.Set(ShTr01_VegetacionVientoScenario.ExplosionAnchor, new Vector3(-3.3f, 0.4f, 0.3f));
            var scenario = new ShTr01_VegetacionVientoScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, anchors, new FakeWorld(), 8f));

            const float dt = 1f / 60f;
            while (rig.Clock.Time < 8f)
            {
                scenario.Tick(rig.Clock.Time, dt);
                rig.Step(dt);
            }

            Assert.That(impulses.Count, Is.EqualTo(1), string.Join(" | ", rig.Log.Errors));
            Assert.That(impulseTimes[0], Is.EqualTo(5f).Within(0.1f));
            Assert.That(impulses[0].Radius, Is.EqualTo(8f).Within(1e-4f));
            Assert.That(impulses[0].Strength01, Is.EqualTo(0.6f).Within(1e-4f));
            Assert.That(rig.Log.Errors, Is.Empty);
        }

        // ------------------------------------------------------------------ apoyo

        private ShTr01_VegetacionVientoController NewController()
        {
            return NewController(ShTr01_VegetacionVientoControllerSettings.CreateDefault());
        }

        private ShTr01_VegetacionVientoController NewController(ShTr01_VegetacionVientoControllerSettings settings)
        {
            return new ShTr01_VegetacionVientoController(_domain, _cues, _clock, _log, settings);
        }

        private void OnImpulse(in FoliageImpulseCue cue)
        {
            _impulses.Add(cue);
        }

        private void OnBurn(in FoliageBurnCue cue)
        {
            _burns.Add(cue);
        }

        /// <summary>Mundo mínimo: ids crecientes por clave.</summary>
        internal sealed class FakeWorld : IMockWorld
        {
            private readonly Dictionary<EntityId, Vector3> _positions = new Dictionary<EntityId, Vector3>();
            private int _next;

            public List<string> Added { get; } = new List<string>();

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                Added.Add(anchorName);
                var id = new EntityId(++_next);
                _positions[id] = Vector3.zero;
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
                Added.Clear();
            }
        }

        /// <summary>Anclas en memoria.</summary>
        internal sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _anchors = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public void Set(string anchorName, Vector3 position)
            {
                _anchors[anchorName] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _anchors.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _anchors.ContainsKey(anchorName);
            }
        }
    }

    /// <summary>
    /// SH-TR-01 con Unity (lee el .shadergraph generado; el runner en sombra los excluye con <c>--exclude Unity</c>):
    /// los tests extra de la ficha sobre el grafo.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Unity")]
    public sealed class ShTr01_VegetacionVientoGraphTests
    {
        private const string GraphPath = "Assets/E_VFX/Final/Shaders/SH-TR-01_VegetacionViento.shadergraph";

        private static SgReport Inspect()
        {
            if (!File.Exists(GraphPath))
            {
                Assert.Ignore("Falta el grafo generado de SH-TR-01 (correr GenerateOnly -vfxOnly SH-TR-01).");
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
        public void Graph_HasSineAndDot()
        {
            SgReport r = Inspect();
            Assert.That(r.NodeTypes, Does.Contain("SineNode"));
            Assert.That(r.NodeTypes, Does.Contain("DotProductNode"));
            Assert.That(r.NodeTypes, Does.Contain("DistanceNode"));
            Assert.That(r.NodeTypes, Does.Contain("MainLightDirectionNode"));
            Assert.That(r.NodeTypes, Does.Contain("VertexColorNode"));
            Assert.That(r.NodeTypes, Does.Contain("ExponentialNode"));
        }

        [Test]
        public void Graph_GroupsNotesAndGlobals()
        {
            SgReport r = Inspect();
            Assert.That(r.Groups, Is.GreaterThanOrEqualTo(6));
            Assert.That(r.StickyNotes, Is.GreaterThanOrEqualTo(r.Groups));
            Assert.That(r.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(r.NamingViolations, Is.Empty);
            Assert.That(r.SubGraphPaths.Any(p => p.Contains("SGS_VientoDesplazamiento")), Is.True);
            Assert.That(r.GlobalReferences, Is.SupersetOf(new[]
            {
                "_VFX_VientoDireccion", "_VFX_VientoFuerza", "_VFX_VientoRafaga", "_VFX_Empujador", "_VFX_ImpulsoOrigen", "_VFX_ImpulsoTiempo",
            }));
            Assert.That(r.PropertyReferences, Does.Contain("_Quemado"));
        }
    }
}
