// VFXFinal · A3 · contrato v1
using System.Collections.Generic;
using System.Linq;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// EX-02 sin Unity: controller (FireSpread -> arco subido 1,5 m), grilla de la estación, escenario, y la cadena
    /// escenario -> WindModel + CombustionModel -> controllers con los criterios de aceptación de la ficha 25
    /// (a sotavento 3 veces más, sin viento parejo, radio respetado, un arco por contagio, topes, determinismo).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ex02_PropagacionFuegoTests
    {
        private const float Dt = 1f / 60f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<FireSpreadCue> _arcs;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _arcs = new List<FireSpreadCue>();
            _subscription = _cues.Subscribe<FireSpreadCue>((in FireSpreadCue c) => _arcs.Add(c));
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_FireSpread_PublishesArcLiftedOneAndAHalfMeters()
        {
            using var controller = NewController();
            var from = new Vector3(-3f, 0.05f, 1f);
            var to = new Vector3(-0.6f, 0.05f, 1.3f);

            _domain.Publish(new FireSpread(new EntityId(1), new EntityId(2), from, to));

            Assert.That(_arcs.Count, Is.EqualTo(1));
            Assert.That(_arcs[0].From, Is.EqualTo(from + new Vector3(0f, 1.5f, 0f)));
            Assert.That(_arcs[0].To, Is.EqualTo(to + new Vector3(0f, 1.5f, 0f)));
            Assert.That(controller.ArcCount, Is.EqualTo(1));
        }

        [Test]
        public void Controller_DegenerateSpread_IsIgnored()
        {
            using var controller = NewController();

            _domain.Publish(new FireSpread(new EntityId(1), new EntityId(2), Vector3.one, Vector3.one));

            Assert.That(_arcs, Is.Empty);
            Assert.That(controller.ArcCount, Is.EqualTo(0));
        }

        [Test]
        public void Controller_Dispose_StopsListening()
        {
            Ex02_PropagacionFuegoController controller = NewController();
            controller.Dispose();

            _domain.Publish(new FireSpread(new EntityId(1), new EntityId(2), Vector3.zero, Vector3.right * 2f));

            Assert.That(_arcs, Is.Empty);
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Settings_ZeroesTakeDefaults()
        {
            Ex02_PropagacionFuegoControllerSettings resolved = default(Ex02_PropagacionFuegoControllerSettings).WithDefaults();
            Ex02_PropagacionFuegoControllerSettings d = Ex02_PropagacionFuegoControllerSettings.CreateDefault();

            Assert.That(resolved.ArcLift, Is.EqualTo(d.ArcLift));
            Assert.That(resolved.MinDistance, Is.EqualTo(d.MinDistance));
            Assert.That(d.ArcLift, Is.EqualTo(1.5f), "ficha 25: posiciones elevadas 1,5 m");
        }

        [Test]
        public void Assets_TrunkCharsToTheTop_AndForestFogIsLight()
        {
            // Ola 5 (REV-B §25): con Quemado 1 el frente de SH-OP-03 tiene que cubrir todo el tronco. Malla de 2,4 de alto
            // con pivote en la base; el origen (punto de encendido) puede estar hasta NodeRadius de costado, en unidades de
            // malla dividido por la escala mínima de las coníferas (1,15 en el builder); más ruido (0,4) y ancho (0,25).
            double side = Ex02_PropagacionFuegoScenario.NodeRadius / 1.15;
            double height = Editor.Shared.MeshForge.ConiferHeight;
            double farthest = System.Math.Sqrt(height * height + side * side);
            float radius = Editor.Effects.Ex02_PropagacionFuegoAssets.TrunkMaxRadius;

            Assert.That(radius, Is.GreaterThanOrEqualTo(farthest + 0.4 + 0.25), "todo el tronco llega a carbón");
            Assert.That(radius, Is.LessThanOrEqualTo(4.5f), "y el frente no se adelanta tanto que el tronco se carbonice de golpe");
            Assert.That(Editor.Effects.Ex02_PropagacionFuegoAssets.ForestDensity, Is.InRange(0.05f, 0.12f), "niebla de bosque liviana");
        }

        // ------------------------------------------------------------------ estación y escenario

        [Test]
        public void Layout_ThirtyNodes_InsideDoubleArena_NeighborsOnlyContiguous()
        {
            int trees = 0, bushes = 0, grass = 0;
            float radius = CombustionSettings.CreateDefault().SpreadRadius;
            for (int i = 0; i < Ex02_PropagacionFuegoScenario.NodeCount; i++)
            {
                switch (Ex02_PropagacionFuegoScenario.KindOf(i))
                {
                    case Ex02_PropagacionFuegoScenario.NodeKind.Tree: trees++; break;
                    case Ex02_PropagacionFuegoScenario.NodeKind.Bush: bushes++; break;
                    default: grass++; break;
                }

                Vector3 p = Ex02_PropagacionFuegoScenario.NodeLocal(i);
                Assert.That(Mathf.Abs(p.x), Is.LessThan(12f - 0.6f), "dentro de la arena de 24 m");
                Assert.That(Mathf.Abs(p.z), Is.LessThan(6f - 0.6f), "dentro de la arena de 12 m");
                Assert.That(p.y, Is.EqualTo(0f));

                int neighbors = 0;
                for (int j = 0; j < Ex02_PropagacionFuegoScenario.NodeCount; j++)
                {
                    if (j == i || Vector3.Distance(p, Ex02_PropagacionFuegoScenario.NodeLocal(j)) > radius)
                    {
                        continue;
                    }

                    neighbors++;
                    int columns = Mathf.Abs(Ex02_PropagacionFuegoScenario.ColumnOf(i) - Ex02_PropagacionFuegoScenario.ColumnOf(j));
                    int rows = Mathf.Abs(Ex02_PropagacionFuegoScenario.RowOf(i) - Ex02_PropagacionFuegoScenario.RowOf(j));
                    Assert.That(columns <= 1 && rows <= 1, Is.True, "el fuego salta sólo a nodos contiguos: " + i + " y " + j);
                }

                Assert.That(neighbors, Is.GreaterThanOrEqualTo(2), "cada nodo tiene vecinos dentro del radio de contagio");
            }

            Assert.That(trees, Is.EqualTo(14), "ficha 25: 14 árboles");
            Assert.That(bushes, Is.EqualTo(8));
            Assert.That(grass, Is.EqualTo(8));
            Assert.That(Ex02_PropagacionFuegoScenario.KindOf(Ex02_PropagacionFuegoScenario.IgnitionNode),
                Is.EqualTo(Ex02_PropagacionFuegoScenario.NodeKind.Tree), "1,0 enciende un árbol");
            Assert.That(Ex02_PropagacionFuegoScenario.ColumnOf(Ex02_PropagacionFuegoScenario.IgnitionNode), Is.EqualTo(0),
                "del borde de barlovento");
        }

        [Test]
        public void Scenario_RegistersWindAndIgnition_OnTime_AndFitsInLoop()
        {
            using var rig = new ModelTestRig();
            FactRecorder<FlammableRegistered> registered = rig.Record<FlammableRegistered>();
            FactRecorder<WindChangeRequested> winds = rig.Record<WindChangeRequested>();
            FactRecorder<IgniteRequested> ignitions = rig.Record<IgniteRequested>();
            FactRecorder<WeatherChangeRequested> weather = rig.Record<WeatherChangeRequested>();
            var world = new ShTr01_VegetacionVientoTests.FakeWorld();
            Ex02_PropagacionFuegoScenario scenario = BeginScenario(rig, world, Vector3.zero);

            RunScenario(rig, scenario, 20f);

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ex02_PropagacionFuegoScenario.WindTurnSeconds));
            Assert.That(world.Added.Count, Is.EqualTo(30));
            Assert.That(world.Added[7], Is.EqualTo("Nodo_07"));
            Assert.That(weather.Count, Is.EqualTo(1));
            Assert.That(weather.First.Theme, Is.EqualTo(LevelTheme.Forest));

            Assert.That(registered.Count, Is.EqualTo(30));
            Assert.That(registered.Times.All(t => Mathf.Abs(t - 0.5f) <= Dt + 1e-4f), Is.True);
            Assert.That(registered.Items[4].Position, Is.EqualTo(Ex02_PropagacionFuegoScenario.NodeLocal(4)));
            Assert.That(registered.Items.All(r => r.Radius == 0.6f && r.Fuel == 1f && r.IgnitionThreshold == 0.2f), Is.True);

            Assert.That(winds.Count, Is.EqualTo(2));
            Assert.That(winds.First.Direction, Is.EqualTo(Vector3.right), "viento hacia +X de la estación");
            Assert.That(winds.First.Speed, Is.EqualTo(3f));
            Assert.That(winds.Times[1], Is.EqualTo(14f).Within(Dt + 1e-4f));

            Assert.That(ignitions.Count, Is.EqualTo(1));
            Assert.That(ignitions.Times[0], Is.EqualTo(1f).Within(Dt + 1e-4f));
            Assert.That(ignitions.First.Target, Is.EqualTo(scenario.IdOf(Ex02_PropagacionFuegoScenario.IgnitionNode)));
        }

        [Test]
        public void Scenario_Interaction_IgnitesFarNodesInTurn()
        {
            using var rig = new ModelTestRig();
            FactRecorder<IgniteRequested> ignitions = rig.Record<IgniteRequested>();
            Ex02_PropagacionFuegoScenario scenario = BeginScenario(rig, new ShTr01_VegetacionVientoTests.FakeWorld(), Vector3.zero);

            for (int i = 0; i < 4; i++)
            {
                scenario.TriggerInteraction();
            }

            int[] expected = Ex02_PropagacionFuegoScenario.InteractionNodes;
            Assert.That(ignitions.Count, Is.EqualTo(4));
            for (int i = 0; i < 4; i++)
            {
                Assert.That(ignitions.Items[i].Target, Is.EqualTo(scenario.IdOf(expected[i % expected.Length])));
            }
        }

        // ------------------------------------------------------------------ cadena (criterios de la ficha 25)

        [Test]
        public void Chain_Station_FireAdvancesDownwind_OneArcPerSpread_WithinBudgets()
        {
            StationRun run = RunStation(2026, 10f);

            Assert.That(run.Ignited.Count, Is.GreaterThanOrEqualTo(10), "a los 10 s el fuego avanzó: " + run.Ignited.Count);
            Assert.That(run.MaxIgnitedX, Is.GreaterThan(0f), "pasó la mitad de la arena a favor del viento");
            float origin = Ex02_PropagacionFuegoScenario.NodeLocal(Ex02_PropagacionFuegoScenario.IgnitionNode).x;
            int downwind = run.Ignited.Count(p => p.x > origin + 0.1f);
            int upwind = run.Ignited.Count(p => p.x < origin - 0.1f);
            Assert.That(downwind, Is.GreaterThanOrEqualTo(3 * upwind), "(a) " + downwind + " a sotavento, " + upwind + " a barlovento");

            Assert.That(run.Spreads.Count, Is.GreaterThan(0));
            Assert.That(run.Arcs.Count, Is.EqualTo(run.Spreads.Count), "(d) un arco por contagio");
            float radius = CombustionSettings.CreateDefault().SpreadRadius;
            for (int i = 0; i < run.Spreads.Count; i++)
            {
                FireSpread spread = run.Spreads[i];
                Assert.That(Vector3.Distance(spread.FromPosition, spread.ToPosition), Is.LessThanOrEqualTo(radius + 1e-4f), "(c) radio de contagio");
                Assert.That(run.Arcs[i].From.y - spread.FromPosition.y, Is.EqualTo(1.5f).Within(1e-4f));
            }

            Assert.That(run.PeakBurning, Is.LessThanOrEqualTo(12), "(e) nunca más de 12 nodos ardiendo");
            Assert.That(run.PeakFireEmitters, Is.LessThanOrEqualTo(12), "(e) nunca más de 12 emisores de fuego (PS-03)");
            Assert.That(run.PeakFlames, Is.LessThanOrEqualTo(32), "(e) nunca más de 32 llamas (SH-TR-03)");
            Assert.That(run.Errors, Is.Empty);
        }

        [Test]
        public void Chain_Station_IsDeterministicBySeed()
        {
            StationRun a = RunStation(7, 12f);
            StationRun b = RunStation(7, 12f);

            Assert.That(a.IgnitionOrder, Is.EqualTo(b.IgnitionOrder), "(f) misma semilla, mismo incendio");
            Assert.That(a.Arcs.Count, Is.EqualTo(b.Arcs.Count));
        }

        [Test]
        public void Spread_FromCenter_FavorsDownwind_ThreeToOne()
        {
            (int downwind, int upwind) = CenterIgnition(2026, true, 10f);

            Assert.That(downwind, Is.GreaterThanOrEqualTo(3 * Mathf.Max(1, upwind)),
                "(a) con viento +X: " + downwind + " a sotavento contra " + upwind + " a barlovento");
        }

        [Test]
        public void Spread_FromCenter_WithoutWind_IsBalanced()
        {
            (int right, int left) = CenterIgnition(2026, false, 10f);

            Assert.That(left, Is.GreaterThan(0));
            float ratio = right / (float)left;
            Assert.That(ratio, Is.InRange(0.5f, 2f), "(b) sin viento: " + right + " a la derecha, " + left + " a la izquierda");
        }

        // ------------------------------------------------------------------ ayudas

        private Ex02_PropagacionFuegoController NewController()
        {
            return new Ex02_PropagacionFuegoController(_domain, _cues, _clock, _log, Ex02_PropagacionFuegoControllerSettings.CreateDefault());
        }

        private static ShTr01_VegetacionVientoTests.FakeAnchors NodeAnchors(Vector3 origin)
        {
            var anchors = new ShTr01_VegetacionVientoTests.FakeAnchors();
            for (int i = 0; i < Ex02_PropagacionFuegoScenario.NodeCount; i++)
            {
                anchors.Set(Ex02_PropagacionFuegoScenario.KeyOf(i), origin + Ex02_PropagacionFuegoScenario.NodeLocal(i));
            }

            return anchors;
        }

        private static Ex02_PropagacionFuegoScenario BeginScenario(ModelTestRig rig, IMockWorld world, Vector3 origin)
        {
            var scenario = new Ex02_PropagacionFuegoScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, NodeAnchors(origin), world, 20f));
            return scenario;
        }

        private static void RunScenario(ModelTestRig rig, Ex02_PropagacionFuegoScenario scenario, float until, System.Action perStep = null)
        {
            while (rig.Clock.Time < until - 1e-5f)
            {
                scenario.Tick(rig.Clock.Time, Dt);
                rig.Step(Dt);
                perStep?.Invoke();
            }
        }

        private static StationRun RunStation(int seed, float seconds)
        {
            using var rig = new ModelTestRig(seed);
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            CombustionModel model = rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, CombustionSettings.CreateDefault()));
            var cues = new CueBus(rig.Log);
            var run = new StationRun();
            using ISubscription arcs = cues.Subscribe<FireSpreadCue>((in FireSpreadCue c) => run.Arcs.Add(c));
            using var controller = new Ex02_PropagacionFuegoController(rig.Bus, cues, rig.Clock, rig.Log,
                Ex02_PropagacionFuegoControllerSettings.CreateDefault());
            using var flames = new ShTr03_LlamasController(rig.Bus, cues, rig.Clock, rig.Log, rig.Random,
                ShTr03_LlamasControllerSettings.CreateDefault());
            Ps03_FuegoChispasController fire = rig.Own(new Ps03_FuegoChispasController(rig.Bus, cues, rig.Clock, rig.Log,
                Ps03_FuegoChispasControllerSettings.CreateDefault()));
            FactRecorder<FireSpread> spreads = rig.Record<FireSpread>();
            FactRecorder<IgnitionStarted> ignitions = rig.Record<IgnitionStarted>();
            Ex02_PropagacionFuegoScenario scenario = BeginScenario(rig, new ShTr01_VegetacionVientoTests.FakeWorld(), Vector3.zero);

            RunScenario(rig, scenario, seconds, () =>
            {
                run.PeakBurning = Mathf.Max(run.PeakBurning, model.BurningCount);
                run.PeakFlames = Mathf.Max(run.PeakFlames, flames.ActiveFlames);
                run.PeakFireEmitters = Mathf.Max(run.PeakFireEmitters, fire.ActiveFireCount);
            });

            run.MaxIgnitedX = -100f;
            for (int i = 0; i < Ex02_PropagacionFuegoScenario.NodeCount; i++)
            {
                if (model.HasIgnited(scenario.IdOf(i)))
                {
                    Vector3 p = scenario.PositionOf(i);
                    run.Ignited.Add(p);
                    run.MaxIgnitedX = Mathf.Max(run.MaxIgnitedX, p.x);
                }
            }

            run.Spreads.AddRange(spreads.Items);
            run.IgnitionOrder.AddRange(ignitions.Items.Select(x => x.Id.Value));
            run.Errors.AddRange(rig.Log.Errors);
            return run;
        }

        /// <summary>Misma grilla, encendido en el centro (columna 4, fila del medio) y viento +X a 3 m/s o nada.</summary>
        private static (int downwind, int upwind) CenterIgnition(int seed, bool wind, float seconds)
        {
            using var rig = new ModelTestRig(seed);
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            CombustionModel model = rig.Own(new CombustionModel(rig.Bus, rig.Clock, rig.Random, CombustionSettings.CreateDefault()));
            var ids = new EntityId[Ex02_PropagacionFuegoScenario.NodeCount];
            for (int i = 0; i < ids.Length; i++)
            {
                ids[i] = new EntityId(i + 1);
                rig.Bus.Publish(new FlammableRegistered(ids[i], Ex02_PropagacionFuegoScenario.NodeLocal(i),
                    Ex02_PropagacionFuegoScenario.NodeRadius, Ex02_PropagacionFuegoScenario.NodeFuel, Ex02_PropagacionFuegoScenario.NodeThreshold));
            }

            if (wind)
            {
                rig.At(0.5f, () => rig.Bus.Publish(new WindChangeRequested(Vector3.right, Ex02_PropagacionFuegoScenario.WindSpeed,
                    Ex02_PropagacionFuegoScenario.WindGustiness)));
            }

            int center = Ex02_PropagacionFuegoScenario.IndexOf(4, 1);
            Vector3 origin = Ex02_PropagacionFuegoScenario.NodeLocal(center);
            rig.At(1f, () => rig.Bus.Publish(new IgniteRequested(ids[center], origin, 0f, 1f)));
            rig.RunTo(seconds, Dt);

            int downwind = 0, upwind = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                if (!model.HasIgnited(ids[i]))
                {
                    continue;
                }

                float x = Ex02_PropagacionFuegoScenario.NodeLocal(i).x;
                if (x > origin.x + 0.1f) downwind++;
                else if (x < origin.x - 0.1f) upwind++;
            }

            return (downwind, upwind);
        }

        private sealed class StationRun
        {
            public readonly List<Vector3> Ignited = new List<Vector3>();
            public readonly List<FireSpread> Spreads = new List<FireSpread>();
            public readonly List<FireSpreadCue> Arcs = new List<FireSpreadCue>();
            public readonly List<int> IgnitionOrder = new List<int>();
            public readonly List<string> Errors = new List<string>();
            public float MaxIgnitedX;
            public int PeakBurning;
            public int PeakFlames;
            public int PeakFireEmitters;
        }
    }
}
