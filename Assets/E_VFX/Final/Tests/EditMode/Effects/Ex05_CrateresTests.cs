// VFXFinal · A7 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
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
    /// EX-05 · Cráteres del bombardeo: controller (CraterCreated/CraterRecycled -> CraterCue), escenario (dentro del loop
    /// y cadena completa con GrenadeModel y CraterModel reales: crear, fusionar, otro cráter), reciclado del número 17 y
    /// reglas puras de la vista (radio dibujado, enfriado). Sin Unity.
    /// </summary>
    [TestFixture]
    [Category("Ex05_Crateres")]
    public sealed class Ex05_CrateresTests
    {
        private const float Loop = 8f;

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_Created_PublishesActiveCueWithModelRadius()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new CraterCreated(1, new Vector3(1f, 0.3f, 2f), new Vector3(0f, 2f, 0f), 2f, SurfaceKind.Dirt));

            Assert.That(rig.Craters.Count, Is.EqualTo(1));
            CraterCue cue = rig.Craters[0];
            Assert.That(cue.Active, Is.True);
            Assert.That(cue.CraterId, Is.EqualTo(1));
            Assert.That(cue.Radius, Is.EqualTo(2f), "el radio sale con escala 1: la vista aplica su factor (WP-13A)");
            Assert.That(cue.Position, Is.EqualTo(new Vector3(1f, 0.3f, 2f)));
            Assert.That(cue.Normal, Is.EqualTo(Vector3.up), "normal normalizada");
            Assert.That(cue.Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(rig.Controller.LiveCount, Is.EqualTo(1));
        }

        [Test]
        public void Controller_Merge_RepublishesSameId()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new CraterCreated(4, Vector3.zero, Vector3.up, 2f, SurfaceKind.Dirt));
            rig.Domain.Publish(new CraterCreated(4, Vector3.zero, Vector3.up, 2.45f, SurfaceKind.Dirt));
            Assert.That(rig.Craters.Count, Is.EqualTo(2));
            Assert.That(rig.Craters[1].CraterId, Is.EqualTo(4));
            Assert.That(rig.Craters[1].Radius, Is.EqualTo(2.45f));
            Assert.That(rig.Controller.LiveCount, Is.EqualTo(1));

            Ex05_CrateresControllerSettings settings = Ex05_CrateresControllerSettings.CreateDefault();
            settings.PublishMerges = false;
            using var quiet = new ControllerRig(settings);
            quiet.Domain.Publish(new CraterCreated(4, Vector3.zero, Vector3.up, 2f, SurfaceKind.Dirt));
            quiet.Domain.Publish(new CraterCreated(4, Vector3.zero, Vector3.up, 2.45f, SurfaceKind.Dirt));
            Assert.That(quiet.Craters.Count, Is.EqualTo(1), "sin fusiones no se republica");
        }

        [Test]
        public void Controller_Recycled_PublishesInactiveWithLastData()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new CraterRecycled(9));
            Assert.That(rig.Craters, Is.Empty, "un id desconocido no publica");

            rig.Domain.Publish(new CraterCreated(2, new Vector3(3f, 0f, 1f), Vector3.up, 1.5f, SurfaceKind.Grass));
            rig.Domain.Publish(new CraterRecycled(2));
            rig.Domain.Publish(new CraterRecycled(2));
            Assert.That(rig.Craters.Count, Is.EqualTo(2));
            CraterCue off = rig.Craters[1];
            Assert.That(off.Active, Is.False);
            Assert.That(off.CraterId, Is.EqualTo(2));
            Assert.That(off.Position, Is.EqualTo(new Vector3(3f, 0f, 1f)));
            Assert.That(off.Radius, Is.EqualTo(1.5f));
            Assert.That(off.Surface, Is.EqualTo(SurfaceKind.Grass));
            Assert.That(rig.Controller.LiveCount, Is.EqualTo(0));
        }

        [Test]
        public void Controller_TinyRadius_IsIgnored()
        {
            using var rig = new ControllerRig();
            rig.Domain.Publish(new CraterCreated(1, Vector3.zero, Vector3.up, 0.01f, SurfaceKind.Dirt));
            rig.Domain.Publish(new CraterCreated(2, Vector3.zero, Vector3.zero, 1f, SurfaceKind.Dirt));
            Assert.That(rig.Craters.Count, Is.EqualTo(1));
            Assert.That(rig.Craters[0].CraterId, Is.EqualTo(2));
            Assert.That(rig.Craters[0].Normal, Is.EqualTo(Vector3.up), "sin normal se usa +Y");
        }

        [Test]
        public void Controller_Dispose_ReleasesDomainSubscriptions()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var controller = new Ex05_CrateresController(domain, cues, new ManualClock(), log, Ex05_CrateresControllerSettings.CreateDefault());
            Assert.That(domain.SubscriptionCount, Is.EqualTo(2));
            controller.Dispose();
            controller.Dispose();
            Assert.That(domain.SubscriptionCount, Is.EqualTo(0));
            Assert.That(log.Errors, Is.Empty);
        }

        [Test]
        public void Settings_Resolved_ReplacesInvalidValues()
        {
            Ex05_CrateresControllerSettings resolved = default(Ex05_CrateresControllerSettings).Resolved();
            Assert.That(resolved.MinRadius, Is.EqualTo(Ex05_CrateresControllerSettings.CreateDefault().MinRadius));
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ex05_CrateresScenario();
            scenario.Begin(station.Context);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(Loop));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(3));
        }

        [Test]
        public void Scenario_WithRealModels_CreatesMergesAndCreatesAnother()
        {
            using var station = new StationRig(Loop);
            var scenario = new Ex05_CrateresScenario();
            scenario.Begin(station.Context);
            station.Run(scenario, Loop - 0.05f);

            List<CraterCue> cues = station.Craters;
            Assert.That(cues.Count, Is.EqualTo(3), "crear, fusionar y crear otro");
            Assert.That(cues.TrueForAll(c => c.Active), Is.True, "nada se recicla en el loop");

            Assert.That(station.Times[0], Is.InRange(0.5f, 0.75f));
            Assert.That(cues[0].Radius, Is.EqualTo(2f).Within(1e-4f), "radio de la explosión de la estación, escala 1");
            AssertNear(cues[0].Position, StationRig.AnchorA, "aceptación (a): centrado en la explosión");

            Assert.That(station.Times[1], Is.InRange(2.5f, 2.75f));
            Assert.That(cues[1].CraterId, Is.EqualTo(cues[0].CraterId), "aceptación (b): sigue habiendo uno solo");
            Assert.That(cues[1].Radius, Is.EqualTo(Mathf.Sqrt(4f + 0.5f * 4f)).Within(1e-3f), "y creció");
            AssertNear(cues[1].Position, StationRig.AnchorA, "la fusión conserva el centro");

            Assert.That(station.Times[2], Is.InRange(4.5f, 4.75f));
            Assert.That(cues[2].CraterId, Is.Not.EqualTo(cues[0].CraterId));
            AssertNear(cues[2].Position, StationRig.AnchorB, "el tercero cae en otro lugar");
            Assert.That(cues[2].Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(station.Log.Errors, Is.Empty);

            float drawnA = Ex05_CrateresViewConfig.DrawRadiusAt(cues[1].Radius, 0.45f);
            float drawnB = Ex05_CrateresViewConfig.DrawRadiusAt(cues[2].Radius, 0.45f);
            float gap = Vector3.Distance(cues[1].Position, cues[2].Position) - drawnA - drawnB;
            Assert.That(gap, Is.GreaterThan(0.1f), "los dos cráteres dibujados no se pisan");
        }

        [Test]
        public void Model_SeventeenthExplosion_RecyclesTheOldest()
        {
            using var rig = new ControllerRig();
            using var model = new CraterModel(rig.Domain, CraterSettings.CreateDefault());
            for (int i = 0; i < 17; i++)
            {
                var position = new Vector3(i * 2f, 0f, 0f);
                rig.Domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, position, Vector3.up, 2f, 1f, SurfaceKind.Dirt));
            }

            Assert.That(rig.Craters.Count, Is.EqualTo(18), "16 activos, el reciclado del 1 y el 17");
            Assert.That(rig.Craters[16].Active, Is.False, "aceptación (e): primero se retira el más viejo");
            Assert.That(rig.Craters[16].CraterId, Is.EqualTo(1));
            Assert.That(rig.Craters[17].Active, Is.True);
            Assert.That(rig.Craters[17].CraterId, Is.EqualTo(17));
            Assert.That(rig.Controller.LiveCount, Is.EqualTo(16));
        }

        // ------------------------------------------------------------------ vista: reglas puras

        [Test]
        public void View_DrawRadiusAndCooling()
        {
            Assert.That(Ex05_CrateresViewConfig.DrawRadiusAt(2f, 0.45f), Is.EqualTo(0.9f).Within(1e-5f), "factor 0,45 (WP-13A)");
            Assert.That(Ex05_CrateresViewConfig.HeatAt(0.5f, 6f), Is.GreaterThan(0.9f), "aceptación (d): brasa a 0,5 s");
            Assert.That(Ex05_CrateresViewConfig.HeatAt(6f, 6f), Is.EqualTo(0f), "aceptación (d): nada a CoolSeconds");
            Assert.That(Ex05_CrateresViewConfig.HeatAt(-1f, 6f), Is.EqualTo(1f));
            Assert.That(Ex05_CrateresViewConfig.EaseOut(0f), Is.EqualTo(0f));
            Assert.That(Ex05_CrateresViewConfig.EaseOut(1f), Is.EqualTo(1f));
            Assert.That(Ex05_CrateresViewConfig.EaseOut(0.5f), Is.GreaterThan(0.5f), "aparece rápido y se asienta");
        }

        private static void AssertNear(Vector3 actual, Vector3 expected, string message)
        {
            Vector3 flat = actual - expected;
            flat.y = 0f;
            Assert.That(flat.magnitude, Is.LessThanOrEqualTo(0.05f), message + " (" + actual + " vs " + expected + ")");
            Assert.That(actual.y, Is.EqualTo(expected.y).Within(0.01f), message + ": a la altura del piso");
        }

        // ------------------------------------------------------------------ apoyo

        private sealed class ControllerRig : System.IDisposable
        {
            private readonly ISubscription _subscription;

            public ControllerRig() : this(Ex05_CrateresControllerSettings.CreateDefault())
            {
            }

            public ControllerRig(Ex05_CrateresControllerSettings settings)
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                Controller = new Ex05_CrateresController(Domain, Cues, new ManualClock(), Log, settings);
                _subscription = Cues.Subscribe<CraterCue>(OnCrater);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public Ex05_CrateresController Controller { get; }
            public List<CraterCue> Craters { get; } = new List<CraterCue>();

            public void Dispose()
            {
                _subscription.Dispose();
                Controller.Dispose();
            }

            private void OnCrater(in CraterCue cue)
            {
                Craters.Add(cue);
            }
        }

        /// <summary>Estación sin Unity: buses, reloj, planificador, GrenadeModel (radio 2) y CraterModel reales y el controller.</summary>
        private sealed class StationRig : System.IDisposable
        {
            public const float Floor = 0.3f;
            public static readonly Vector3 AnchorA = new Vector3(-0.9f, Floor, 0.4f);
            public static readonly Vector3 AnchorB = new Vector3(1.4f, Floor, -0.6f);

            private readonly List<ITickable> _tickables = new List<ITickable>();
            private readonly List<System.IDisposable> _owned = new List<System.IDisposable>();
            private readonly Scheduler _scheduler;
            private readonly ManualClock _clock;

            public StationRig(float loop)
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                _clock = new ManualClock();
                _scheduler = new Scheduler(_clock, Log);
                var random = new XorShiftRandom(1028);

                GrenadeSettings grenade = GrenadeSettings.CreateDefault();
                grenade.FragmentationRadius = 2f;
                Own(new GrenadeModel(Domain, _clock, _scheduler, new FlatGround(Floor), grenade));
                Own(new CraterModel(Domain, CraterSettings.CreateDefault()));
                Own(new Ex05_CrateresController(Domain, Cues, _clock, Log, Ex05_CrateresControllerSettings.CreateDefault()));
                _owned.Add(Cues.Subscribe<CraterCue>(OnCrater));

                var anchors = new FakeAnchors(new Vector3(0f, Floor, 0f));
                anchors.Add(Ex05_CrateresScenario.AnchorA, AnchorA);
                anchors.Add(Ex05_CrateresScenario.AnchorB, AnchorB);
                Context = new ScenarioContext(Domain, _clock, _scheduler, random, anchors, new FakeWorld(), loop);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public IScenarioContext Context { get; }
            public List<CraterCue> Craters { get; } = new List<CraterCue>();
            public List<float> Times { get; } = new List<float>();

            public void Run(IShowcaseScenario scenario, float until, float dt = 1f / 30f)
            {
                scenario.Tick(0f, 0f);
                while (_clock.Time < until - 1e-5f)
                {
                    float step = Mathf.Min(dt, until - _clock.Time);
                    _clock.Advance(step);
                    _scheduler.Tick(step);
                    for (int i = 0; i < _tickables.Count; i++)
                    {
                        _tickables[i].Tick(step);
                    }

                    scenario.Tick(_clock.Time, step);
                }
            }

            public void Dispose()
            {
                for (int i = _owned.Count - 1; i >= 0; i--)
                {
                    _owned[i].Dispose();
                }

                _owned.Clear();
                _tickables.Clear();
            }

            private void Own(System.IDisposable disposable)
            {
                _owned.Add(disposable);
                if (disposable is ITickable tickable)
                {
                    _tickables.Add(tickable);
                }
            }

            private void OnCrater(in CraterCue cue)
            {
                Craters.Add(cue);
                Times.Add(_clock.Time);
            }
        }

        private sealed class FlatGround : ISurfaceProbe
        {
            private readonly float _height;

            public FlatGround(float height)
            {
                _height = height;
            }

            public SurfaceKind SurfaceAt(Vector3 point)
            {
                return SurfaceKind.Dirt;
            }

            public float GroundHeightAt(Vector3 point)
            {
                return _height;
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _points = new Dictionary<string, Vector3>();

            public FakeAnchors(Vector3 center)
            {
                Center = center;
            }

            public Vector3 Center { get; }

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public void Add(string name, Vector3 position)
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
            private int _next = 1;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(_next++);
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
                _next = 1;
            }
        }
    }
}
