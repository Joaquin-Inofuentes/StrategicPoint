// VFXFinal · A8 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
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
    /// EC-01 sin Unity: el orden por proyectil (silbido -> marca encendida -> marca apagada -> sacudida) con el
    /// BombardmentModel real, la anticipación de la marca, los puntos deterministas de la semilla elegida (y que dos
    /// caen junto a los muros), la sacudida por distancia, el emparejado marca-explosión, el escenario (cabe en el loop,
    /// la interacción pide otro bombardeo en el punto indicado) y las cuentas de las vistas.
    /// Ola 5: el cuadro héroe del seed (7,4 s) cae 0,4 s después del 4.º impacto, con la luz de destello ya apagada, la bola
    /// de fuego viva y los dos muros ya golpeados.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ec01_BombardeoAereo")]
    public sealed class Ec01_BombardeoAereoTests
    {
        /// <summary>captureAtSeconds del seed (ola 5; antes 5,5 s, justo en el 3.er impacto).</summary>
        private const float CaptureAtSeconds = 7.4f;

        /// <summary>LightSeconds por defecto de la config de PS-01: lo que dura la luz de destello de cada impacto.</summary>
        private const float FlashLightSeconds = 0.15f;

        private ModelTestRig _rig;
        private CueBus _cues;
        private List<string> _order;
        private List<GroundMarkerCue> _markers;
        private List<float> _markerTimes;
        private List<ShellWhistleCue> _whistles;
        private List<CameraShakeCue> _shakes;
        private List<ISubscription> _subscriptions;

        [SetUp]
        public void SetUp()
        {
            _rig = new ModelTestRig();
            _cues = new CueBus(_rig.Log);
            _order = new List<string>();
            _markers = new List<GroundMarkerCue>();
            _markerTimes = new List<float>();
            _whistles = new List<ShellWhistleCue>();
            _shakes = new List<CameraShakeCue>();
            _subscriptions = new List<ISubscription>
            {
                _cues.Subscribe<ShellWhistleCue>((in ShellWhistleCue c) => { _whistles.Add(c); _order.Add("silbido" + c.ShellIndex); }),
                _cues.Subscribe<GroundMarkerCue>((in GroundMarkerCue c) =>
                {
                    _markers.Add(c);
                    _markerTimes.Add(_rig.Clock.Time);
                    _order.Add((c.Active ? "marca+" : "marca-") + c.MarkerId);
                }),
                _cues.Subscribe<CameraShakeCue>((in CameraShakeCue c) => { _shakes.Add(c); _order.Add("sacudida"); }),
            };
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _subscriptions.Count; i++)
            {
                _subscriptions[i].Dispose();
            }

            _rig.Dispose();
        }

        // ------------------------------------------------------------------ secuencia

        [Test]
        public void Sequence_OrderPerShell()
        {
            NewBombardment();
            // Antes que el controller: así el registro ve la explosión antes que lo que el controller publica por ella.
            using ISubscription ex = _rig.Bus.Subscribe<ExplosionOccurred>((in ExplosionOccurred m) => _order.Add("explosion"));
            NewController(new FixedViewer(new Vector3(0f, 1.7f, -7f)));
            _rig.At(Ec01_BombardeoAereoScenario.RequestAt, RequestMain);

            _rig.RunTo(14f);

            Assert.That(_whistles.Count, Is.EqualTo(5));
            Assert.That(_shakes.Count, Is.EqualTo(5), "una sacudida por impacto");
            for (int shell = 0; shell < 5; shell++)
            {
                int whistle = _order.IndexOf("silbido" + shell);
                int on = _order.IndexOf("marca+" + shell);
                int off = _order.IndexOf("marca-" + shell);
                Assert.That(whistle, Is.GreaterThanOrEqualTo(0));
                Assert.That(on, Is.EqualTo(whistle + 1), "la marca se enciende junto al silbido");
                Assert.That(off, Is.GreaterThan(on), "se apaga recién en la explosión");
                Assert.That(_order[off - 1], Is.EqualTo("explosion"), "la explosión de ese punto la apaga");
                Assert.That(_order[off + 1], Is.EqualTo("sacudida"), "y después la sacudida");
            }
        }

        [Test]
        public void Marker_ActiveAtLeastWhistleLeadBeforeExplosion()
        {
            NewBombardment();
            NewController(null);
            FactRecorder<ExplosionOccurred> explosions = _rig.Record<ExplosionOccurred>();
            _rig.At(Ec01_BombardeoAereoScenario.RequestAt, RequestMain);

            _rig.RunTo(14f);

            float lead = Ec01_BombardeoAereoScenario.WhistleLeadSeconds;
            for (int shell = 0; shell < 5; shell++)
            {
                float on = TimeOf(shell, true);
                float off = TimeOf(shell, false);
                Assert.That(off - on, Is.GreaterThanOrEqualTo(lead - 0.1f), "anticipación de la marca, proyectil " + shell);
                Assert.That(off, Is.EqualTo(explosions.Times[shell]).Within(1e-4f));
            }

            Assert.That(_markers.FindAll(m => m.Active).Count, Is.EqualTo(_markers.FindAll(m => !m.Active).Count),
                "al final del loop no queda ninguna marca encendida");
        }

        [Test]
        public void Model_DeterministicBySeed()
        {
            var a = new List<Vector3>();
            var b = new List<Vector3>();
            BombardmentModel.ImpactPoints(Ec01_BombardeoAereoScenario.CenterOffset, Ec01_BombardeoAereoScenario.Radius,
                Ec01_BombardeoAereoScenario.Shells, Ec01_BombardeoAereoScenario.Seed, a);
            BombardmentModel.ImpactPoints(Ec01_BombardeoAereoScenario.CenterOffset, Ec01_BombardeoAereoScenario.Radius,
                Ec01_BombardeoAereoScenario.Shells, Ec01_BombardeoAereoScenario.Seed, b);

            Assert.That(b, Is.EqualTo(a));
            // Los valores con que se ubicaron los muros y los arbustos de la estación (ver la doc de EC-01).
            var expected = new[]
            {
                new Vector2(0.22f, 2.31f), new Vector2(-1.61f, -2.13f), new Vector2(-3.88f, 1.13f),
                new Vector2(3.06f, 4.06f), new Vector2(2.84f, -0.27f),
            };
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(a[i].x, Is.EqualTo(expected[i].x).Within(0.01f), "x del impacto " + i);
                Assert.That(a[i].z, Is.EqualTo(expected[i].y).Within(0.01f), "z del impacto " + i);
                Vector3 offset = a[i] - Ec01_BombardeoAereoScenario.CenterOffset;
                Assert.That(new Vector2(offset.x, offset.z).magnitude, Is.LessThanOrEqualTo(Ec01_BombardeoAereoScenario.Radius + 1e-4f));
            }
        }

        [Test]
        public void Station_EachWallChangesStage()
        {
            var world = new Ec01World();
            var spatial = new SphereWorldFake();
            NewBombardment();
            _rig.Own(new ExplosionModel(_rig.Bus, spatial, ExplosionSettings.CreateDefault()));
            _rig.Own(new DestructibleModel(_rig.Bus, DestructibleSettings.CreateDefault()));
            FactRecorder<DestructibleStageChanged> stages = _rig.Record<DestructibleStageChanged>();
            var scenario = new Ec01_BombardeoAereoScenario();
            var anchors = new Ec01Anchors();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), anchors, world, 14f));
            spatial.Add(scenario.LeftWall.Value, EntityKind.Destructible, anchors.Position(Ec01_BombardeoAereoScenario.LeftWallKey),
                Ec01_BombardeoAereoScenario.WallEntityRadius, SurfaceKind.Concrete);
            spatial.Add(scenario.RightWall.Value, EntityKind.Destructible, anchors.Position(Ec01_BombardeoAereoScenario.RightWallKey),
                Ec01_BombardeoAereoScenario.WallEntityRadius, SurfaceKind.Concrete);

            RunScenario(scenario, 14f);

            Assert.That(stages.Items.Exists(s => s.Id == scenario.LeftWall), Is.True, "el muro izquierdo cambia de etapa");
            Assert.That(stages.Items.Exists(s => s.Id == scenario.RightWall), Is.True, "el muro derecho cambia de etapa");
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_ShakeStrengthByDistance()
        {
            Ec01_BombardeoAereoControllerSettings s = Ec01_BombardeoAereoControllerSettings.CreateDefault();

            Assert.That(s.StrengthAt(0f, 1f), Is.EqualTo(s.ShakeStrength).Within(1e-5f));
            Assert.That(s.StrengthAt(s.ShakeNearMeters, 1f), Is.EqualTo(s.ShakeStrength).Within(1e-5f));
            Assert.That(s.StrengthAt(s.ShakeFarMeters, 1f), Is.EqualTo(0f));
            Assert.That(s.StrengthAt(17f, 1f), Is.LessThan(s.ShakeStrength).And.GreaterThan(0f));
            Assert.That(s.StrengthAt(5f, 0.5f), Is.EqualTo(s.StrengthAt(5f, 1f) * 0.5f).Within(1e-5f), "por la potencia");
        }

        [Test]
        public void Controller_FarViewer_NoShake_ButMarkerStillRetires()
        {
            NewController(new FixedViewer(new Vector3(0f, 0f, 500f)));
            _rig.Bus.Publish(new ShellIncoming(3, Vector3.zero, 1f, 2.5f));
            _rig.Run(1f);
            _rig.Bus.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.zero, Vector3.up, 2.5f, 1f, SurfaceKind.Dirt));

            Assert.That(_shakes, Is.Empty);
            Assert.That(_markers.Count, Is.EqualTo(2));
            Assert.That(_markers[1].Active, Is.False);
            Assert.That(_markers[1].MarkerId, Is.EqualTo(3));
        }

        [Test]
        public void Controller_IgnoresOtherExplosionKinds()
        {
            Ec01_BombardeoAereoController controller = NewController(null);
            _rig.Bus.Publish(new ShellIncoming(0, Vector3.zero, 1f, 2.5f));
            _rig.Bus.Publish(new ExplosionOccurred(ExplosionKind.Grenade, Vector3.zero, Vector3.up, 2f, 1f, SurfaceKind.Dirt));

            Assert.That(_shakes, Is.Empty);
            Assert.That(controller.PendingMarkers, Is.EqualTo(1), "la marca sigue esperando su proyectil");
        }

        [Test]
        public void Controller_MatchesMarkerByPosition_OutOfOrder()
        {
            Ec01_BombardeoAereoController controller = NewController(null);
            var a = new Vector3(-2f, 0f, 1f);
            var b = new Vector3(3f, 0f, 2f);
            _rig.Bus.Publish(new ShellIncoming(10, a, 1f, 2.5f));
            _rig.Bus.Publish(new ShellIncoming(11, b, 1f, 2.5f));
            _rig.Bus.Publish(new ExplosionOccurred(ExplosionKind.Shell, b + new Vector3(0.05f, 0.3f, 0f), Vector3.up, 2.5f, 1f, SurfaceKind.Dirt));

            Assert.That(_markers[2].Active, Is.False);
            Assert.That(_markers[2].MarkerId, Is.EqualTo(11), "apaga la del punto que explotó, no la más vieja");
            Assert.That(_markers[2].Radius, Is.EqualTo(2.5f * controller.Settings.MarkerRadiusScale).Within(1e-5f));
            Assert.That(controller.PendingMarkers, Is.EqualTo(1));
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_FitsInLoop_AndDeclaresTimeline()
        {
            var scenario = new Ec01_BombardeoAereoScenario();
            var world = new Ec01World();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), new Ec01Anchors(), world, 14f));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(3));
            Assert.That(scenario.CueSeconds(2), Is.EqualTo(Ec01_BombardeoAereoScenario.RequestAt));
            Assert.That(world.Added, Is.EqualTo(2 + Ec01_BombardeoAereoScenario.BushKeys.Length));
            float lastImpact = BombardmentSettings.CreateDefault().WithDefaults().FirstImpactDelaySeconds + Ec01_BombardeoAereoScenario.DurationSeconds;
            Assert.That(Ec01_BombardeoAereoScenario.RequestAt + lastImpact, Is.EqualTo(8.5f).Within(1e-4f), "último impacto a 8,5 s");
        }

        [Test]
        public void Scenario_WithModels_FlareFirst_FiveShells_NoMarkerLeft()
        {
            NewBombardment();
            Ec01_BombardeoAereoController controller = NewController(new FixedViewer(new Vector3(0f, 1.7f, -7f)));
            FactRecorder<SignalFlareRequested> flares = _rig.Record<SignalFlareRequested>();
            FactRecorder<BombardmentRequested> requests = _rig.Record<BombardmentRequested>();
            var scenario = new Ec01_BombardeoAereoScenario();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), new Ec01Anchors(), new Ec01World(), 14f));

            RunScenario(scenario, 14f);

            Assert.That(requests.Count, Is.EqualTo(1));
            Assert.That(requests.First.Center, Is.EqualTo(Ec01_BombardeoAereoScenario.CenterOffset));
            Assert.That(flares.Count, Is.EqualTo(1));
            Assert.That(flares.Times[0], Is.LessThan(_markerTimes[0]), "la bengala precede a todo");
            Assert.That(_whistles.Count, Is.EqualTo(5));
            Assert.That(controller.PendingMarkers, Is.EqualTo(0), "no quedan marcas encendidas al final del loop");
            Assert.That(_rig.Log.Errors, Is.Empty);
        }

        [Test]
        public void Scenario_AtCaptureTime_FourthFireballIsYoungAndFifthMarkerIsOn()
        {
            NewBombardment();
            NewController(null);
            FactRecorder<ExplosionOccurred> explosions = _rig.Record<ExplosionOccurred>();
            var scenario = new Ec01_BombardeoAereoScenario();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), new Ec01Anchors(), new Ec01World(), 14f));

            RunScenario(scenario, CaptureAtSeconds + 0.02f);

            Assert.That(explosions.Count, Is.EqualTo(4), "ya cayeron cuatro proyectiles");
            float age = CaptureAtSeconds - explosions.Times[3];
            Assert.That(age, Is.EqualTo(0.4f).Within(0.03f), "0,4 s después del 4.º impacto, como el héroe de PS-01 (criterio (c))");
            Assert.That(age, Is.GreaterThan(FlashLightSeconds + 0.1f), "la luz de destello ya se apagó: no quema el muro a blanco");
            Assert.That(age, Is.LessThan(Ps01_ExplosionBombardeoPlan.Tuning.CreateDefault().FireSeconds * 0.6f), "la bola de fuego está viva");
            Assert.That(CaptureAtSeconds - explosions.Times[2], Is.GreaterThan(1.5f), "el 3.er impacto (junto al muro izquierdo) quedó atrás");
            Assert.That(TimeOf(4, true), Is.EqualTo(6.5f).Within(0.02f), "la marca del 5.º proyectil ya está encendida");
            Assert.That(_markers.Exists(m => m.MarkerId == 4 && !m.Active), Is.False, "y todavía no cayó");
            Assert.That(_whistles[0].SecondsToImpact, Is.EqualTo(Ec01_BombardeoAereoScenario.WhistleLeadSeconds).Within(1e-4f));
        }

        [Test]
        public void Scenario_FourthImpactIsTheFarRightOne()
        {
            // El héroe muestra la bola del 4.º impacto (3,06; 4,06): a la derecha y al fondo, sin columnas más cercanas en la
            // misma dirección. Desde la cámara estándar (0; 1,7; -7) los impactos 1-3 quedan 13° o más a su izquierda.
            var points = new List<Vector3>();
            BombardmentModel.ImpactPoints(Ec01_BombardeoAereoScenario.CenterOffset, Ec01_BombardeoAereoScenario.Radius,
                Ec01_BombardeoAereoScenario.Shells, Ec01_BombardeoAereoScenario.Seed, points);
            var camera = new Vector3(0f, 1.7f, -7f);

            float fourth = Bearing(camera, points[3]);
            Assert.That(fourth, Is.InRange(10f, 20f), "a la derecha del centro, fuera de la ficha (que sube sobre el cielo)");
            for (int i = 0; i < 3; i++)
            {
                Assert.That(fourth - Bearing(camera, points[i]), Is.GreaterThan(13f), "el impacto " + (i + 1) + " queda a la izquierda");
            }
        }

        [Test]
        public void Station_AtCaptureTime_BothWallsAlreadyHit()
        {
            var world = new Ec01World();
            var spatial = new SphereWorldFake();
            NewBombardment();
            _rig.Own(new ExplosionModel(_rig.Bus, spatial, ExplosionSettings.CreateDefault()));
            _rig.Own(new DestructibleModel(_rig.Bus, DestructibleSettings.CreateDefault()));
            FactRecorder<DestructibleStageChanged> stages = _rig.Record<DestructibleStageChanged>();
            var scenario = new Ec01_BombardeoAereoScenario();
            var anchors = new Ec01Anchors();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), anchors, world, 14f));
            spatial.Add(scenario.LeftWall.Value, EntityKind.Destructible, anchors.Position(Ec01_BombardeoAereoScenario.LeftWallKey),
                Ec01_BombardeoAereoScenario.WallEntityRadius, SurfaceKind.Concrete);
            spatial.Add(scenario.RightWall.Value, EntityKind.Destructible, anchors.Position(Ec01_BombardeoAereoScenario.RightWallKey),
                Ec01_BombardeoAereoScenario.WallEntityRadius, SurfaceKind.Concrete);

            RunScenario(scenario, CaptureAtSeconds + 0.02f);

            int left = stages.Items.FindIndex(s => s.Id == scenario.LeftWall);
            int right = stages.Items.FindIndex(s => s.Id == scenario.RightWall);
            Assert.That(left, Is.GreaterThanOrEqualTo(0), "el muro izquierdo ya está degradado");
            Assert.That(right, Is.GreaterThanOrEqualTo(0), "el muro derecho ya recibió su golpe");
            Assert.That(stages.Times[left], Is.EqualTo(5.5f).Within(0.05f), "el izquierdo lo golpea el 3.er impacto");
            Assert.That(stages.Times[right], Is.EqualTo(7f).Within(0.05f), "el derecho, el 4.º: su polvo (PS-02) sube junto a la bola");
        }

        [Test]
        public void Scenario_Interaction_RequestsBombardmentAtIndicatedPoint()
        {
            FactRecorder<BombardmentRequested> requests = _rig.Record<BombardmentRequested>();
            var scenario = new Ec01_BombardeoAereoScenario();
            var anchors = new Ec01Anchors();
            scenario.Begin(new ScenarioContext(_rig.Bus, _rig.Clock, _rig.Scheduler, new XorShiftRandom(3), anchors, new Ec01World(), 14f));

            scenario.TriggerInteraction();

            Assert.That(requests.Count, Is.EqualTo(1));
            Assert.That(requests.First.Center, Is.EqualTo(anchors.Position(Ec01_BombardeoAereoScenario.InteractionAnchor)));
            Assert.That(requests.First.Shells, Is.EqualTo(Ec01_BombardeoAereoScenario.InteractionShells));
            Assert.That(scenario.InteractionCount, Is.EqualTo(1));
        }

        // ------------------------------------------------------------------ cuentas de las vistas

        [Test]
        public void ViewMath_MarkerProgressAndFade()
        {
            Assert.That(Ec01_BombardeoAereoMath.MarkerProgress(1f, 1f, 1f), Is.EqualTo(0f));
            Assert.That(Ec01_BombardeoAereoMath.MarkerProgress(1.5f, 1f, 1f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(Ec01_BombardeoAereoMath.MarkerProgress(3f, 1f, 1f), Is.EqualTo(1f));
            Assert.That(Ec01_BombardeoAereoMath.MarkerProgress(1f, 1f, 0f), Is.EqualTo(1f), "sin anticipación: ya completa");
            Assert.That(Ec01_BombardeoAereoMath.MarkerFade(2f, 2f, 0.3f), Is.EqualTo(1f));
            Assert.That(Ec01_BombardeoAereoMath.MarkerFade(2.3f, 2f, 0.3f), Is.EqualTo(0f).Within(1e-4f));
        }

        [Test]
        public void ViewMath_StreakArrivesExactlyAtImpact()
        {
            var from = new Vector3(-3f, 24f, 7f);
            var to = new Vector3(1f, 0f, 2f);
            Assert.That(Ec01_BombardeoAereoMath.StreakPosition(from, to, 5f, 5.4f, 5f), Is.EqualTo(from));
            Assert.That(Ec01_BombardeoAereoMath.StreakPosition(from, to, 5f, 5.4f, 5.4f), Is.EqualTo(to));
            Vector3 half = Ec01_BombardeoAereoMath.StreakPosition(from, to, 5f, 5.4f, 5.2f);
            Assert.That(half.y, Is.GreaterThan(12f), "acelera: a mitad de tiempo recorrió menos de la mitad");
        }

        [Test]
        public void Station_WallsAndBushesStayInsideArena()
        {
            Vector3[] positions = { Ec01_BombardeoAereoAssets.LeftWallBase, Ec01_BombardeoAereoAssets.RightWallBase };
            foreach (Vector3 p in positions)
            {
                Assert.That(Mathf.Abs(p.x), Is.LessThan(5.5f));
                Assert.That(Mathf.Abs(p.z), Is.LessThan(5.5f));
            }

            Assert.That(Ec01_BombardeoAereoAssets.BushPositions.Length, Is.EqualTo(Ec01_BombardeoAereoScenario.BushKeys.Length));
        }

        // ------------------------------------------------------------------ ayudas

        /// <summary>El BombardmentModel como lo instala la estación (aviso de 2 s).</summary>
        private void NewBombardment()
        {
            _rig.Own(new BombardmentModel(_rig.Bus, _rig.Scheduler, new FlatGroundFake(0f, SurfaceKind.Dirt), StationBombardment()));
        }

        private static BombardmentSettings StationBombardment()
        {
            BombardmentSettings s = BombardmentSettings.CreateDefault();
            s.WhistleLeadSeconds = Ec01_BombardeoAereoScenario.WhistleLeadSeconds;
            return s;
        }

        private Ec01_BombardeoAereoController NewController(IViewerProbe viewer)
        {
            return _rig.Own(new Ec01_BombardeoAereoController(_rig.Bus, _cues, _rig.Clock, _rig.Log, viewer,
                Ec01_BombardeoAereoControllerSettings.CreateDefault()));
        }

        private void RequestMain()
        {
            _rig.Bus.Publish(new BombardmentRequested(Ec01_BombardeoAereoScenario.CenterOffset, Ec01_BombardeoAereoScenario.Radius,
                Ec01_BombardeoAereoScenario.Shells, Ec01_BombardeoAereoScenario.DurationSeconds, Ec01_BombardeoAereoScenario.Seed));
        }

        private void RunScenario(Ec01_BombardeoAereoScenario scenario, float seconds)
        {
            const float dt = 1f / 60f;
            while (_rig.Clock.Time < seconds - 1e-5f)
            {
                _rig.Step(dt);
                scenario.Tick(_rig.Clock.Time, dt);
            }
        }

        private float TimeOf(int markerId, bool active)
        {
            for (int i = 0; i < _markers.Count; i++)
            {
                if (_markers[i].MarkerId == markerId && _markers[i].Active == active)
                {
                    return _markerTimes[i];
                }
            }

            Assert.Fail("no hubo marca " + markerId + (active ? " encendida" : " apagada"));
            return 0f;
        }

        /// <summary>Ángulo horizontal (grados) desde el frente de la cámara (+z) hacia la derecha (+x).</summary>
        private static float Bearing(Vector3 camera, Vector3 point)
        {
            return Mathf.Atan2(point.x - camera.x, point.z - camera.z) * Mathf.Rad2Deg;
        }

        private sealed class FixedViewer : IViewerProbe
        {
            public FixedViewer(Vector3 position)
            {
                Position = position;
            }

            public Vector3 Position { get; }

            public Vector3 Forward => Vector3.forward;
        }

        private sealed class Ec01World : IMockWorld
        {
            private int _next = 1;

            public int Added { get; private set; }

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                Added++;
                return new EntityId(_next++);
            }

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

        /// <summary>Anclas de la estación con el centro en el origen (sin girar), como las arma el builder.</summary>
        private sealed class Ec01Anchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                float wallMid = Ec01_BombardeoAereoAssets.WallHeight * Ec01_BombardeoAereoAssets.WallScale * 0.5f;
                switch (anchorName)
                {
                    case Ec01_BombardeoAereoScenario.LeftWallKey:
                        return Ec01_BombardeoAereoAssets.LeftWallBase + Vector3.up * wallMid;
                    case Ec01_BombardeoAereoScenario.RightWallKey:
                        return Ec01_BombardeoAereoAssets.RightWallBase + Vector3.up * wallMid;
                    case Ec01_BombardeoAereoScenario.InteractionAnchor:
                        return Ec01_BombardeoAereoAssets.InteractionPoint;
                    default:
                        return Vector3.zero;
                }
            }

            public bool Has(string anchorName) => true;
        }
    }
}
