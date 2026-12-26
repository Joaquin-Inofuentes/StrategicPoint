// VFXFinal · A9 · contrato v1
using System.Collections.Generic;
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
    /// EC-02 · Granada incendiaria: controller, cuentas puras de las vistas (parábola, estela, charco), escenario y la
    /// secuencia completa con los modelos reales (Grenade, Explosion, Combustion, Vitals, SoldierLifecycle) sobre un
    /// mundo de esferas con la disposición de la estación. Corren sin Unity, en VfxTestRunner.
    /// </summary>
    [TestFixture]
    [Category("Ec02_GranadaIncendiaria")]
    public sealed class Ec02_GranadaIncendiariaTests
    {
        private const float Loop = 14f;
        private const float Dt = 1f / 60f;

        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private readonly List<string> _sequence = new List<string>();
        private readonly List<GrenadeFlightCue> _flights = new List<GrenadeFlightCue>();
        private readonly List<float> _flightTimes = new List<float>();
        private readonly List<FirePoolCue> _pools = new List<FirePoolCue>();
        private readonly List<float> _poolTimes = new List<float>();
        private readonly List<BurnVisualCue> _burns = new List<BurnVisualCue>();
        private readonly List<CameraShakeCue> _shakes = new List<CameraShakeCue>();
        private readonly List<SoundCue> _sounds = new List<SoundCue>();
        private readonly List<ISubscription> _spies = new List<ISubscription>();

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _sequence.Clear();
            _flights.Clear();
            _flightTimes.Clear();
            _pools.Clear();
            _poolTimes.Clear();
            _burns.Clear();
            _shakes.Clear();
            _sounds.Clear();
            _spies.Add(_cues.Subscribe<GrenadeFlightCue>(OnFlight));
            _spies.Add(_cues.Subscribe<FirePoolCue>(OnPool));
            _spies.Add(_cues.Subscribe<BurnVisualCue>(OnBurn));
            _spies.Add(_cues.Subscribe<CameraShakeCue>(OnShake));
            _spies.Add(_cues.Subscribe<SoundCue>(OnSound));
        }

        [TearDown]
        public void TearDown()
        {
            for (int i = 0; i < _spies.Count; i++)
            {
                _spies[i].Dispose();
            }

            _spies.Clear();
        }

        private void OnFlight(in GrenadeFlightCue cue)
        {
            _flights.Add(cue);
            _flightTimes.Add(_clock.Time);
            _sequence.Add(cue.Active ? "Granada+" : "Granada-");
        }

        private void OnPool(in FirePoolCue cue)
        {
            _pools.Add(cue);
            _poolTimes.Add(_clock.Time);
            _sequence.Add(cue.Active ? "Charco+" : "Charco-");
        }

        private void OnBurn(in BurnVisualCue cue)
        {
            _burns.Add(cue);
            _sequence.Add("Quemado");
        }

        private void OnShake(in CameraShakeCue cue)
        {
            _shakes.Add(cue);
        }

        private void OnSound(in SoundCue cue)
        {
            _sounds.Add(cue);
        }

        private Ec02_GranadaIncendiariaController NewController()
        {
            return new Ec02_GranadaIncendiariaController(_domain, _cues, _clock, _log,
                Ec02_GranadaIncendiariaControllerSettings.CreateDefault());
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_FlightStarted_PublishesActiveCueWithModelGravity()
        {
            using (NewController())
            {
                _domain.Publish(new GrenadeFlightStarted(7, new Vector3(1f, 1.5f, 0f), new Vector3(3f, 6f, 1f), 1.6f, GrenadeKind.Incendiary));
                _domain.Publish(new GrenadeFlightStarted(8, Vector3.zero, Vector3.one, 2f, GrenadeKind.Fragmentation));
            }

            Assert.That(_flights.Count, Is.EqualTo(1), "sólo las incendiarias");
            GrenadeFlightCue cue = _flights[0];
            Assert.That(cue.Active, Is.True);
            Assert.That(cue.GrenadeId, Is.EqualTo(7));
            Assert.That(cue.Origin, Is.EqualTo(new Vector3(1f, 1.5f, 0f)));
            Assert.That(cue.Velocity, Is.EqualTo(new Vector3(3f, 6f, 1f)));
            Assert.That(cue.FuseSeconds, Is.EqualTo(1.6f).Within(1e-5f));
            Assert.That(cue.Gravity, Is.EqualTo(GrenadeSettings.CreateDefault().Gravity).Within(1e-5f), "misma gravedad que el modelo");
        }

        [Test]
        public void Controller_Explosion_RetiresClosestGrenade_AndShakesLightly()
        {
            using (Ec02_GranadaIncendiariaController controller = NewController())
            {
                _domain.Publish(new GrenadeFlightStarted(1, new Vector3(-5f, 1.5f, 0f), new Vector3(3f, 7f, 0f), 3f, GrenadeKind.Incendiary));
                _domain.Publish(new GrenadeFlightStarted(2, new Vector3(5f, 1.5f, 0f), new Vector3(-3f, 7f, 0f), 3f, GrenadeKind.Incendiary));
                _clock.Advance(1f);
                Vector3 nearSecond = controller.PositionAt(new Vector3(5f, 1.5f, 0f), new Vector3(-3f, 7f, 0f), 1f);
                _domain.Publish(new ExplosionOccurred(ExplosionKind.Incendiary, nearSecond, Vector3.up, 2.5f, 0.5f, SurfaceKind.Dirt));
                Assert.That(controller.FlyingCount, Is.EqualTo(1));
                _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, nearSecond, Vector3.up, 4f, 0.8f, SurfaceKind.Dirt));
                Assert.That(controller.FlyingCount, Is.EqualTo(1), "una de fragmentación no retira incendiarias");
            }

            Assert.That(_flights.Count, Is.EqualTo(3));
            Assert.That(_flights[2].Active, Is.False);
            Assert.That(_flights[2].GrenadeId, Is.EqualTo(2), "retira la granada en vuelo más cercana al estallido");
            Assert.That(_shakes.Count, Is.EqualTo(1));
            Assert.That(_shakes[0].Strength01, Is.LessThanOrEqualTo(0.5f), "sacudida leve");
            Assert.That(_shakes[0].DurationSeconds, Is.GreaterThan(0f));
        }

        [Test]
        public void Controller_FireArea_StartAndEnd_PublishPoolCues_AndFireSound()
        {
            using (NewController())
            {
                _domain.Publish(new FireAreaStarted(3, new Vector3(1f, 0f, 2f), 2.5f, 7f));
                _domain.Publish(new FireAreaEnded(3, new Vector3(1f, 0f, 2f)));
            }

            Assert.That(_pools.Count, Is.EqualTo(2));
            Assert.That(_pools[0].Active, Is.True);
            Assert.That(_pools[0].AreaId, Is.EqualTo(3));
            Assert.That(_pools[0].Radius, Is.EqualTo(2.5f));
            Assert.That(_pools[0].DurationSeconds, Is.EqualTo(7f));
            Assert.That(_pools[1].Active, Is.False);
            Assert.That(_pools[1].AreaId, Is.EqualTo(3));
            Assert.That(_pools[1].Radius, Is.EqualTo(2.5f), "el inactivo lleva el radio del área");
            Assert.That(_sounds.Count, Is.EqualTo(1));
            Assert.That(_sounds[0].Id, Is.EqualTo(SoundId.FireLoop));
        }

        [Test]
        public void Controller_FireDamageOnSoldier_PublishesGrowingBurn_IgnoresOthers()
        {
            var soldier = new EntityId(4);
            using (Ec02_GranadaIncendiariaController controller = NewController())
            {
                _domain.Publish(new DamageApplied(soldier, EntityKind.Enemy, 5f, 1f, 0.9f, DamageKind.Fire, new Vector3(0f, 0.95f, 0f), Vector3.up));
                _clock.Advance(0.5f);
                _domain.Publish(new DamageApplied(soldier, EntityKind.Enemy, 5f, 0.9f, 0.8f, DamageKind.Fire, new Vector3(0f, 0.95f, 0f), Vector3.up));
                _domain.Publish(new DamageApplied(soldier, EntityKind.Enemy, 5f, 0.8f, 0.7f, DamageKind.Bullet, Vector3.zero, Vector3.up));
                _domain.Publish(new DamageApplied(new EntityId(9), EntityKind.Player, 5f, 1f, 0.9f, DamageKind.Fire, Vector3.zero, Vector3.up));
                Assert.That(controller.BurnOf(soldier), Is.EqualTo(0.2f).Within(1e-4f));
                Assert.That(controller.HeatOf(soldier), Is.EqualTo(1f));
            }

            Assert.That(_burns.Count, Is.EqualTo(2), "sólo fuego sobre soldados");
            Assert.That(_burns[0].Target, Is.EqualTo(soldier));
            Assert.That(_burns[1].Burn01, Is.GreaterThan(_burns[0].Burn01), "el quemado crece");
            Assert.That(_burns[0].WorldOrigin.y, Is.EqualTo(0.05f).Within(1e-4f), "el quemado nace en los pies");
        }

        [Test]
        public void Controller_HeatCoolsWithoutFire_AndDeathByFireKeepsBurn()
        {
            var soldier = new EntityId(4);
            using (Ec02_GranadaIncendiariaController controller = NewController())
            {
                _domain.Publish(new DamageApplied(soldier, EntityKind.Soldier, 5f, 0.3f, 0f, DamageKind.Fire, Vector3.one, Vector3.up));
                _domain.Publish(new EntityDied(soldier, EntityKind.Soldier, DamageKind.Fire, Vector3.one, Vector3.up));
                Assert.That(controller.BurnOf(soldier), Is.GreaterThanOrEqualTo(controller.Settings.DeathBurn01), "muere quemado");
                for (int i = 0; i < 240; i++)
                {
                    _clock.Advance(Dt);
                    controller.Tick(Dt);
                }

                Assert.That(controller.HeatOf(soldier), Is.EqualTo(0f), "sin fuego el calor baja a 0");
                Assert.That(controller.BurnOf(soldier), Is.GreaterThanOrEqualTo(controller.Settings.DeathBurn01), "el quemado no vuelve atrás");
            }

            Assert.That(_burns[_burns.Count - 1].Heat01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_ZeroSettings_UseDefaults_AndDisposeReleases()
        {
            int before = _domain.SubscriptionCount;
            Ec02_GranadaIncendiariaController controller = new Ec02_GranadaIncendiariaController(_domain, _cues, _clock, _log, default);
            Assert.That(controller.Settings.Gravity, Is.EqualTo(9.81f).Within(1e-5f));
            Assert.That(controller.Settings.HeatCoolSeconds, Is.GreaterThan(0f));
            Assert.That(_domain.SubscriptionCount, Is.GreaterThan(before));
            controller.Dispose();
            controller.Dispose();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
            _domain.Publish(new FireAreaStarted(1, Vector3.zero, 2f, 3f));
            Assert.That(_pools, Is.Empty);
        }

        // ------------------------------------------------------------------ cuentas puras de las vistas

        [Test]
        public void View_ParabolaMatchesModel()
        {
            var surface = new World(new Anchors());
            var scheduler = new Scheduler(_clock, _log);
            using (var model = new GrenadeModel(_domain, _clock, scheduler, surface, GrenadeSettings.CreateDefault()))
            {
                Vector3 origin = new Vector3(-4.8f, 1.5f, -0.6f);
                Vector3 velocity = new Vector3(3.2f, 6.9f, 0.9f);
                for (float t = 0f; t <= 1.6f; t += 0.1f)
                {
                    Vector3 expected = model.PositionAt(origin, velocity, t);
                    Vector3 actual = GrenadeProjectileView.PositionAt(origin, velocity, model.Settings.Gravity, t);
                    Assert.That(Vector3.Distance(expected, actual), Is.LessThan(1e-4f), "t = " + t);
                }
            }

            // Aceptación (a): con la secuencia real, la granada visual está en el punto del estallido (0,15 m).
            Run(Loop, out Recorder record);
            Assert.That(record.Explosions.Count, Is.EqualTo(1));
            GrenadeFlightCue launch = _flights[0];
            float retireAt = _flightTimes[1];
            Vector3 visual = GrenadeProjectileView.PositionAt(launch.Origin, launch.Velocity, launch.Gravity, retireAt - _flightTimes[0]);
            Assert.That(Vector3.Distance(visual, record.Explosions[0]), Is.LessThan(0.15f), "la granada visual llega al estallido");
            Assert.That(Vector3.Distance(record.Explosions[0], Ec02_GranadaIncendiariaAssets.TargetLocal), Is.LessThan(0.15f),
                "y estalla sobre el objetivo");
        }

        [Test]
        public void Trail_FadesAfterRetire()
        {
            Assert.That(GrenadeProjectileView.TrailFade(-1f, 0.45f), Is.EqualTo(1f));
            Assert.That(GrenadeProjectileView.TrailFade(0.225f, 0.45f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(GrenadeProjectileView.TrailFade(0.5f, 0.45f), Is.EqualTo(0f));
        }

        [Test]
        public void FirePool_GrowsInPointThree_AndShrinksInOneSecond()
        {
            Assert.That(FirePoolQuadView.Evaluate(0f, -1f, 0.3f, 1f, out float g0), Is.False);
            Assert.That(g0, Is.EqualTo(0f));
            FirePoolQuadView.Evaluate(0.15f, -1f, 0.3f, 1f, out float half);
            Assert.That(half, Is.GreaterThan(0.5f).And.LessThan(1f), "salida suave: a mitad del crecimiento ya pasó la mitad");
            FirePoolQuadView.Evaluate(0.3f, -1f, 0.3f, 1f, out float grown);
            Assert.That(grown, Is.EqualTo(1f).Within(1e-5f), "crece en 0,3 s");
            Assert.That(FirePoolQuadView.Evaluate(5f, -1f, 0.3f, 1f, out float burning), Is.False);
            Assert.That(burning, Is.EqualTo(1f), "arde sin achicarse mientras el área sigue");

            Assert.That(FirePoolQuadView.Evaluate(7.5f, 7f, 0.3f, 1f, out float shrinking), Is.False);
            Assert.That(shrinking, Is.LessThan(1f).And.GreaterThan(0f));
            Assert.That(FirePoolQuadView.Evaluate(8.0001f, 7f, 0.3f, 1f, out float gone), Is.True, "se achica en 1 s y termina");
            Assert.That(gone, Is.EqualTo(0f));

            FirePoolQuadView.Evaluate(0.2f, 0.1f, 0.3f, 1f, out float early);
            FirePoolQuadView.Evaluate(0.1f, -1f, 0.3f, 1f, out float atEnd);
            Assert.That(early, Is.LessThanOrEqualTo(atEnd), "si el área termina mientras crece, se achica desde ahí");
        }

        [Test]
        public void FirePool_EndsWithArea()
        {
            Run(Loop, out Recorder record);
            Assert.That(_pools.Count, Is.EqualTo(2));
            Assert.That(_pools[0].Active, Is.True);
            Assert.That(_pools[1].Active, Is.False);
            Assert.That(_pools[1].AreaId, Is.EqualTo(_pools[0].AreaId), "el inactivo es del mismo área");
            Assert.That(_poolTimes[0], Is.EqualTo(2.1f).Within(0.05f), "el área arranca con el estallido (2,1 s)");
            Assert.That(_poolTimes[1], Is.EqualTo(9.1f).Within(0.05f), "y termina a los 7 s (9,1 s)");

            // Con el achique de la vista (1 s), el charco ya no existe al reiniciar.
            float since = _poolTimes[1] - _poolTimes[0];
            Assert.That(FirePoolQuadView.Evaluate(Loop - _poolTimes[0], since, 0.3f, 1f, out _), Is.True);
            Assert.That(record.Errors, Is.Zero);
        }

        // ------------------------------------------------------------------ escenario y secuencia completa

        [Test]
        public void Scenario_LastCueFitsLoop_AndAutomaticThrowLandsOnTargetAtFuse()
        {
            var anchors = new Anchors();
            var scenario = new Ec02_GranadaIncendiariaScenario();
            var thrown = new List<GrenadeThrown>();
            using (_domain.Subscribe<GrenadeThrown>((in GrenadeThrown g) => thrown.Add(g)))
            {
                scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(1021), anchors,
                    new World(anchors), Loop));
                Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ec02_GranadaIncendiariaScenario.ThrowAt));
                Assert.That(scenario.FitsInLoop, Is.True);
                scenario.Tick(1f, 1f);
            }

            Assert.That(thrown.Count, Is.EqualTo(1));
            GrenadeThrown g0 = thrown[0];
            Assert.That(g0.Kind, Is.EqualTo(GrenadeKind.Incendiary));
            Assert.That(g0.FuseSeconds, Is.EqualTo(1.6f));
            Vector3 landing = GrenadeProjectileView.PositionAt(g0.Origin, g0.Velocity, 9.81f, 1.6f);
            Assert.That(Vector3.Distance(landing, Ec02_GranadaIncendiariaAssets.TargetLocal), Is.LessThan(0.01f));
        }

        [Test]
        public void Scenario_Interaction_ThrowsAt45Degrees_AndExplodesNearTheTarget()
        {
            Vector3 origin = Ec02_GranadaIncendiariaAssets.LauncherLocal;
            Vector3 aim = Ec02_GranadaIncendiariaAssets.TargetLocal + new Vector3(0.5f, 0f, -0.4f);
            Vector3 v = Ec02_GranadaIncendiariaScenario.VelocityForArc(origin, aim, 45f, 9.81f, out float flight);
            float horizontal = new Vector2(v.x, v.z).magnitude;
            Assert.That(Mathf.Atan2(v.y, horizontal) * Mathf.Rad2Deg, Is.EqualTo(45f).Within(0.01f));
            Vector3 landing = GrenadeProjectileView.PositionAt(origin, v, 9.81f, flight);
            Assert.That(Vector3.Distance(landing, aim), Is.LessThan(0.01f));
            Assert.That(flight, Is.LessThan(Ec02_GranadaIncendiariaScenario.InteractionFuseSeconds), "estalla al tocar, antes de la mecha");

            // Aceptación (f): E durante la vuelta lanza otra incendiaria que estalla cerca del objetivo.
            Run(Loop, out Recorder record, interactAt: 11f);
            Assert.That(record.Explosions.Count, Is.EqualTo(2));
            Assert.That(Vector3.Distance(record.Explosions[1], Ec02_GranadaIncendiariaAssets.TargetLocal),
                Is.LessThan(Ec02_GranadaIncendiariaScenario.InteractionJitterMeters * 1.5f + 0.1f));
            Assert.That(_flights.FindAll(f => f.Active).Count, Is.EqualTo(2));
        }

        [Test]
        public void Sequence_FlightBurstFire()
        {
            Run(Loop, out Recorder record);

            // (b) granada activa -> estallido -> charco activo -> quemado creciente -> charco inactivo.
            int flight = _sequence.IndexOf("Granada+");
            int retire = _sequence.IndexOf("Granada-");
            int poolOn = _sequence.IndexOf("Charco+");
            int burn = _sequence.IndexOf("Quemado");
            int poolOff = _sequence.IndexOf("Charco-");
            Assert.That(flight, Is.GreaterThanOrEqualTo(0));
            Assert.That(retire, Is.GreaterThan(flight));
            Assert.That(poolOn, Is.GreaterThan(retire), "el charco sale después del estallido");
            Assert.That(burn, Is.GreaterThan(poolOn));
            Assert.That(poolOff, Is.GreaterThan(burn));
            Assert.That(record.FirstExplosionTime, Is.EqualTo(2.1f).Within(0.05f), "estalla a 2,1 s");

            // (e) el soldado A recibe daño de fuego, muere quemado y se disuelve antes del reinicio.
            Assert.That(record.FireDamageOnSoldierA, Is.GreaterThan(0));
            Assert.That(record.SoldierADeathTime, Is.GreaterThan(3f).And.LessThan(9f), "muere quemado mientras el área arde");
            Assert.That(record.SoldierADissolveTime, Is.GreaterThan(record.SoldierADeathTime).And.LessThan(Loop - 3f),
                "la disolución (3 s) termina antes del reinicio");
            Assert.That(record.SoldierBDied, Is.False, "el B sólo se chamusca");
            Assert.That(record.FireDamageOnSoldierB, Is.GreaterThan(0), "el B se chamusca con la mata grande");
            float burnA = LastBurnOf(record.SoldierA);
            Assert.That(burnA, Is.GreaterThanOrEqualTo(0.9f), "el A termina negro");
            float burnB = LastBurnOf(record.SoldierB);
            Assert.That(burnB, Is.GreaterThan(0.05f).And.LessThan(burnA));

            // (d) lo que está dentro del área termina con quemado de 0,6 o más; el cajón E (más allá del contagio), en 0.
            string[] inside = { "Cajon_A", "Cajon_B", "Cajon_C", "Mata_1", "Mata_2", "Mata_3", "Arbusto_1" };
            for (int i = 0; i < inside.Length; i++)
            {
                Assert.That(record.BurnOf(inside[i]), Is.GreaterThanOrEqualTo(0.6f), inside[i]);
            }

            Assert.That(record.BurnOf("Cajon_D"), Is.GreaterThan(0f), "el cajón D se prende por contagio");
            Assert.That(record.BurnOf("Arbusto_2"), Is.GreaterThan(0f), "el arbusto grande se prende por contagio");
            Assert.That(record.BurnOf("Cajon_E"), Is.EqualTo(0f), "el cajón E queda intacto");
            Assert.That(record.MaxBurning, Is.LessThanOrEqualTo(12), "tope de nodos ardiendo (costo de la ficha)");

            // El jugador del borde recibe fuego (viñeta de PP-03) y no muere.
            Assert.That(record.FireDamageOnPlayer, Is.GreaterThan(0));
            Assert.That(record.PlayerDied, Is.False);

            // A la captura (4,5 s): charco activo, soldado A vivo y quemándose.
            Assert.That(record.SoldierADeathTime, Is.GreaterThan(4.5f), "a 4,5 s el soldado A todavía arde de pie");
            Assert.That(record.Errors, Is.Zero);
        }

        [Test]
        public void Layout_FitsArena_AndSeparatesContagion()
        {
            Vector3 target = Ec02_GranadaIncendiariaAssets.TargetLocal;
            GrenadeSettings grenade = GrenadeSettings.CreateDefault();
            CombustionSettings combustion = CombustionSettings.CreateDefault();
            Vector3 e = Ec02_GranadaIncendiariaAssets.AnchorLocal("Cajon_E");
            for (int i = 0; i < Ec02_GranadaIncendiariaScenario.Flammables.Length; i++)
            {
                string key = Ec02_GranadaIncendiariaScenario.Flammables[i].Key;
                Vector3 p = Ec02_GranadaIncendiariaAssets.AnchorLocal(key);
                Assert.That(Mathf.Abs(p.x), Is.LessThan(6f), key);
                Assert.That(Mathf.Abs(p.z), Is.LessThan(6f), key);
                if (key != "Cajon_E")
                {
                    Assert.That(Vector3.Distance(p, e), Is.GreaterThan(combustion.SpreadRadius), key + " lejos del cajón E");
                }
            }

            Assert.That(Vector3.Distance(Ec02_GranadaIncendiariaAssets.AnchorLocal("Cajon_D"), target),
                Is.GreaterThan(grenade.FireRadius + 0.55f), "el cajón D queda fuera del área");
            Vector3 soldierA = Ec02_GranadaIncendiariaAssets.AnchorLocal(Ec02_GranadaIncendiariaScenario.SoldierAAnchor);
            Assert.That(Vector3.Distance(soldierA, target), Is.LessThan(grenade.FireRadius), "el soldado A queda dentro del área");
            // La ficha se ubica sola respecto del ancla "Camara" (al frente y a la derecha): nada que mirar detrás de ella.
            Vector3 eye = Ec02_GranadaIncendiariaAssets.CameraLocal;
            Vector3 look = Ec02_GranadaIncendiariaAssets.CameraTargetLocal - eye;
            Vector3 flat = new Vector3(look.x, 0f, look.z).normalized;
            float rad = FichaLayout.BearingDegrees * Mathf.Deg2Rad;   // giro en Y a la derecha (sin Quaternion: corre sin Unity)
            Vector3 bearing = new Vector3(flat.x * Mathf.Cos(rad) + flat.z * Mathf.Sin(rad), 0f, -flat.x * Mathf.Sin(rad) + flat.z * Mathf.Cos(rad));
            Vector3 plate = eye + bearing * FichaLayout.DistanceFromCamera;
            plate.y = FichaLayout.PlateCenterHeight;
            string[] watched = { Ec02_GranadaIncendiariaScenario.SoldierAAnchor, Ec02_GranadaIncendiariaScenario.SoldierBAnchor,
                Ec02_GranadaIncendiariaScenario.LauncherAnchor, Ec02_GranadaIncendiariaScenario.TargetAnchor, "Cajon_D", "Mata_3", "Arbusto_2" };
            for (int i = 0; i < watched.Length; i++)
            {
                Vector3 p = Ec02_GranadaIncendiariaAssets.AnchorLocal(watched[i]);
                float angle = Vector3.Angle(p - eye, plate - eye);
                Assert.That(angle, Is.GreaterThan(11f), watched[i] + " no queda detrás de la ficha");
            }

            Assert.That(new Ec02_GranadaIncendiariaAssets().Order, Is.EqualTo(200));
            Assert.That(new Ec02_GranadaIncendiariaGraphs().EffectCode, Is.EqualTo("EC-02"));
            Assert.That(Ec02_GranadaIncendiariaGraphs.TrailGraphPath, Is.EqualTo("Shaders/EC-02_EstelaGranada.shadergraph"));
            Assert.That(Ec02_GranadaIncendiariaGraphs.PoolGraphPath, Is.EqualTo("Shaders/EC-02_CharcoFuego.shadergraph"));
            Assert.That(Ec02_GranadaIncendiariaAssets.ComposedSlugs.Length, Is.EqualTo(9));
        }

        // ------------------------------------------------------------------ arnés de la secuencia

        private float LastBurnOf(EntityId id)
        {
            float last = 0f;
            for (int i = 0; i < _burns.Count; i++)
            {
                if (_burns[i].Target == id)
                {
                    last = _burns[i].Burn01;
                }
            }

            return last;
        }

        /// <summary>
        /// Corre la vuelta entera con los modelos reales, el controller y el escenario, sobre el mundo de esferas con
        /// la disposición de la estación (mismo orden de Tick que el ámbito: reloj, planificador, escenario, modelos,
        /// controller).
        /// </summary>
        private void Run(float seconds, out Recorder record, float interactAt = -1f)
        {
            var anchors = new Anchors();
            var world = new World(anchors);
            var scheduler = new Scheduler(_clock, _log);
            var random = new XorShiftRandom(1021);
            SoldierLifecycleSettings lifecycle = SoldierLifecycleSettings.CreateDefault();
            lifecycle.FallSeconds = 0.3f;
            lifecycle.BleedSeconds = 0.5f;
            lifecycle.DissolveSeconds = 3f;
            record = new Recorder(_domain, world, _clock);
            Recorder r = record;
            using (var grenade = new GrenadeModel(_domain, _clock, scheduler, world, GrenadeSettings.CreateDefault()))
            using (new ExplosionModel(_domain, world, ExplosionSettings.CreateDefault()))
            using (var combustion = new CombustionModel(_domain, _clock, random, world, CombustionSettings.CreateDefault()))
            using (new VitalsModel(_domain, VitalsSettings.CreateDefault()))
            using (new SoldierLifecycleModel(_domain, scheduler, lifecycle))
            using (Ec02_GranadaIncendiariaController controller = NewController())
            {
                var scenario = new Ec02_GranadaIncendiariaScenario();
                scenario.Begin(new ScenarioContext(_domain, _clock, scheduler, new XorShiftRandom(1021), anchors, world, Loop));
                r.Bind(scenario);
                bool interacted = false;
                for (float t = 0f; t < seconds; t += Dt)
                {
                    _clock.Advance(Dt);
                    scheduler.Tick(Dt);
                    scenario.Tick(_clock.Time, Dt);
                    if (!interacted && interactAt >= 0f && _clock.Time >= interactAt)
                    {
                        interacted = true;
                        scenario.TriggerInteraction();
                    }

                    grenade.Tick(Dt);
                    combustion.Tick(Dt);
                    controller.Tick(Dt);
                    r.Sample();
                }

                r.Dispose();
            }

            record.Errors = _log.Errors.Count;
        }

        /// <summary>Hechos de dominio de la vuelta, resumidos para las aserciones.</summary>
        private sealed class Recorder
        {
            private readonly IClock _time;
            private readonly World _world;
            private readonly List<ISubscription> _subscriptions = new List<ISubscription>();
            private readonly Dictionary<int, float> _burnById = new Dictionary<int, float>();
            private readonly HashSet<int> _burning = new HashSet<int>();

            public Recorder(DomainBus domain, World world, IClock clock)
            {
                _world = world;
                _time = clock;
                _subscriptions.Add(domain.Subscribe<ExplosionOccurred>(OnExplosion));
                _subscriptions.Add(domain.Subscribe<DamageApplied>(OnDamage));
                _subscriptions.Add(domain.Subscribe<EntityDied>(OnDied));
                _subscriptions.Add(domain.Subscribe<SoldierStateChanged>(OnSoldierState));
                _subscriptions.Add(domain.Subscribe<BurnProgressChanged>(OnBurnProgress));
                _subscriptions.Add(domain.Subscribe<IgnitionStarted>(OnIgnition));
                _subscriptions.Add(domain.Subscribe<BurnedOut>(OnBurnedOut));
            }

            public readonly List<Vector3> Explosions = new List<Vector3>();
            public float FirstExplosionTime = -1f;
            public EntityId SoldierA;
            public EntityId SoldierB;
            public EntityId Player;
            public int FireDamageOnSoldierA;
            public int FireDamageOnSoldierB;
            public int FireDamageOnPlayer;
            public float SoldierADeathTime = -1f;
            public float SoldierADissolveTime = -1f;
            public bool SoldierBDied;
            public bool PlayerDied;
            public int MaxBurning;
            public int Errors;

            public void Bind(Ec02_GranadaIncendiariaScenario scenario)
            {
                SoldierA = scenario.SoldierA;
                SoldierB = scenario.SoldierB;
                Player = scenario.Player;
            }

            public void Sample()
            {
                if (_burning.Count > MaxBurning)
                {
                    MaxBurning = _burning.Count;
                }
            }

            public float BurnOf(string key)
            {
                EntityId id = _world.IdOf(key);
                return _burnById.TryGetValue(id.Value, out float burn) ? burn : 0f;
            }

            public void Dispose()
            {
                for (int i = 0; i < _subscriptions.Count; i++)
                {
                    _subscriptions[i].Dispose();
                }

                _subscriptions.Clear();
            }

            private void OnExplosion(in ExplosionOccurred fact)
            {
                if (FirstExplosionTime < 0f)
                {
                    FirstExplosionTime = _time.Time;
                }

                Explosions.Add(fact.Position);
            }

            private void OnDamage(in DamageApplied fact)
            {
                if (fact.Kind != DamageKind.Fire)
                {
                    return;
                }

                if (fact.Target == SoldierA) FireDamageOnSoldierA++;
                if (fact.Target == SoldierB) FireDamageOnSoldierB++;
                if (fact.Target == Player) FireDamageOnPlayer++;
            }

            private void OnDied(in EntityDied fact)
            {
                if (fact.Id == SoldierA) SoldierADeathTime = _time.Time;
                if (fact.Id == SoldierB) SoldierBDied = true;
                if (fact.Id == Player) PlayerDied = true;
            }

            private void OnSoldierState(in SoldierStateChanged fact)
            {
                if (fact.Id == SoldierA && fact.State == SoldierState.Dissolving)
                {
                    SoldierADissolveTime = _time.Time;
                }
            }

            private void OnBurnProgress(in BurnProgressChanged fact)
            {
                _burnById[fact.Id.Value] = fact.Burn01;
            }

            private void OnIgnition(in IgnitionStarted fact)
            {
                _burning.Add(fact.Id.Value);
            }

            private void OnBurnedOut(in BurnedOut fact)
            {
                _burning.Remove(fact.Id.Value);
            }
        }

        // ------------------------------------------------------------------ dobles

        /// <summary>Anclas de la estación de EC-02 (mundo = local: arena en el origen, piso en 0).</summary>
        private sealed class Anchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                return Ec02_GranadaIncendiariaAssets.AnchorLocal(anchorName);
            }

            public bool Has(string anchorName)
            {
                return Position(anchorName) != Vector3.zero;
            }
        }

        /// <summary>Mundo de esferas en las anclas, con suelo plano en 0 (como MockWorld).</summary>
        private sealed class World : IMockWorld, ISpatialQuery, ISurfaceProbe
        {
            private readonly Anchors _anchors;
            private readonly List<Entity> _entities = new List<Entity>();

            public World(Anchors anchors)
            {
                _anchors = anchors;
            }

            public EntityId IdOf(string key)
            {
                for (int i = 0; i < _entities.Count; i++)
                {
                    if (_entities[i].Key == key)
                    {
                        return _entities[i].Id;
                    }
                }

                return EntityId.None;
            }

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                var id = new EntityId(_entities.Count + 1);
                _entities.Add(new Entity(id, kind, anchorName, _anchors.Position(anchorName), radius));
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
                for (int i = 0; i < _entities.Count; i++)
                {
                    if (_entities[i].Id == id)
                    {
                        return _entities[i].Position;
                    }
                }

                return Vector3.zero;
            }

            public void SetPosition(EntityId id, Vector3 worldPosition)
            {
            }

            public void Clear()
            {
                _entities.Clear();
            }

            public int OverlapSphere(Vector3 center, float radius, SpatialHit[] buffer)
            {
                int count = 0;
                for (int i = 0; i < _entities.Count && count < buffer.Length; i++)
                {
                    Entity entity = _entities[i];
                    float distance = Vector3.Distance(center, entity.Position);
                    if (distance <= radius + entity.Radius)
                    {
                        buffer[count++] = new SpatialHit(entity.Id, entity.Kind, entity.Position, distance);
                    }
                }

                return count;
            }

            public RayHit Raycast(Vector3 origin, Vector3 direction, float maxDistance)
            {
                return default;
            }

            public SurfaceKind SurfaceAt(Vector3 point)
            {
                return SurfaceKind.Dirt;
            }

            public float GroundHeightAt(Vector3 point)
            {
                return 0f;
            }

            private readonly struct Entity
            {
                public readonly EntityId Id;
                public readonly EntityKind Kind;
                public readonly string Key;
                public readonly Vector3 Position;
                public readonly float Radius;

                public Entity(EntityId id, EntityKind kind, string key, Vector3 position, float radius)
                {
                    Id = id;
                    Kind = kind;
                    Key = key;
                    Position = position;
                    Radius = radius;
                }
            }
        }
    }
}
