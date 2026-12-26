// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using System.Linq;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// EC-04 (muerte de soldado, complejo): controller de poses, cuentas de las poses y la secuencia completa con los
    /// modelos y los controllers reales de los atómicos de A2 (sin Unity; corren en VfxTestRunner). PS-04 y SH-EL-01 no
    /// entran acá: son de otros agentes y tienen sus propios tests.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ec04_MuerteSoldadoTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
        }

        // ---------------------------------------------------------------- controller

        [TestCase(SoldierState.Hit)]
        [TestCase(SoldierState.Alive)]
        [TestCase(SoldierState.Falling)]
        [TestCase(SoldierState.Dead)]
        [TestCase(SoldierState.Dissolving)]
        [TestCase(SoldierState.Gone)]
        public void Controller_MapsEveryStateToAPose(SoldierState state)
        {
            var received = new List<SoldierPoseCue>();
            using var controller = new Ec04_MuerteSoldadoController(_domain, _cues, _clock, _log);
            using ISubscription sub = _cues.Subscribe<SoldierPoseCue>((in SoldierPoseCue c) => received.Add(c));

            var dir = new Vector3(0.3f, -0.2f, 0.9f);
            _domain.Publish(new SoldierStateChanged(new EntityId(8), state, 0.9f, Vector3.one, dir, DamageKind.Fire));

            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Target, Is.EqualTo(new EntityId(8)));
            Assert.That(received[0].State, Is.EqualTo(state));
            Assert.That(received[0].Direction, Is.EqualTo(dir));
            Assert.That(received[0].DurationSeconds, Is.EqualTo(0.9f));
            Assert.That(received[0].Cause, Is.EqualTo(DamageKind.Fire));
        }

        [Test]
        public void Controller_IgnoresNone_AndDisposes()
        {
            var received = new List<SoldierPoseCue>();
            var controller = new Ec04_MuerteSoldadoController(_domain, _cues, _clock, _log);
            using ISubscription sub = _cues.Subscribe<SoldierPoseCue>((in SoldierPoseCue c) => received.Add(c));
            _domain.Publish(new SoldierStateChanged(EntityId.None, SoldierState.Dead, 1f, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            Assert.That(received, Is.Empty);
            controller.Dispose();
            _domain.Publish(new SoldierStateChanged(new EntityId(2), SoldierState.Dead, 1f, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            Assert.That(received, Is.Empty);
        }

        // ---------------------------------------------------------------- poses

        [Test]
        public void Poses_InterpolateWithoutSnapping()
        {
            Ec04_SoldierPoseSet set = Ec04_SoldierPoseSet.CreateDefault();
            Ec04_JointPose previous = Ec04_JointPose.Lerp(set.Golpe, set.Caido, 0f);
            for (int i = 1; i <= 50; i++)
            {
                Ec04_JointPose current = Ec04_JointPose.Lerp(set.Golpe, set.Caido, i / 50f);
                for (int j = 0; j < Ec04_JointPose.Count; j++)
                {
                    Assert.That((current.Get(j) - previous.Get(j)).magnitude, Is.LessThan(3f), "sin saltos entre cuadros (articulación " + j + ")");
                }

                previous = current;
            }

            Assert.That(Ec04_JointPose.Lerp(set.Golpe, set.Caido, 1f).BrazoIzq, Is.EqualTo(set.Caido.BrazoIzq));
            Assert.That(Ec04_JointPose.Lerp(set.Golpe, set.Caido, 7f).BrazoIzq, Is.EqualTo(set.Caido.BrazoIzq), "t saturado");
        }

        [Test]
        public void Poses_FallAccelerates_PulseAndBounceAreShort()
        {
            Assert.That(Ec04_PoseMath.Fall01(0f, 0.9f), Is.EqualTo(0f));
            Assert.That(Ec04_PoseMath.Fall01(0.45f, 0.9f), Is.EqualTo(0.25f).Within(1e-5f), "t²: a mitad de tiempo, un cuarto del ángulo");
            Assert.That(Ec04_PoseMath.Fall01(0.9f, 0.9f), Is.EqualTo(1f));
            Assert.That(Ec04_PoseMath.Fall01(0f, 0f), Is.EqualTo(1f));

            Assert.That(Ec04_PoseMath.HitPulse01(-0.1f, 0.3f), Is.EqualTo(0f));
            Assert.That(Ec04_PoseMath.HitPulse01(0.075f, 0.3f), Is.EqualTo(1f).Within(1e-5f), "pico al 25 %");
            Assert.That(Ec04_PoseMath.HitPulse01(0.3f, 0.3f), Is.EqualTo(0f));

            Assert.That(Ec04_PoseMath.BounceDegrees(0f, 0.35f, 4f), Is.EqualTo(0f));
            Assert.That(Ec04_PoseMath.BounceDegrees(0.35f, 0.35f, 4f), Is.EqualTo(0f));
            float mid = Ec04_PoseMath.BounceDegrees(0.1f, 0.35f, 4f);
            Assert.That(mid, Is.GreaterThan(0f).And.LessThan(4f));
        }

        [Test]
        public void Poses_FallAxisTipsTowardTheShot()
        {
            Vector3 axis = Ec04_PoseMath.FallAxis(new Vector3(0f, -0.5f, 2f), Vector3.back);
            Assert.That(axis, Is.EqualTo(Vector3.right), "tumbarse hacia +Z = girar alrededor de +X");
            Vector3 fallback = Ec04_PoseMath.FallAxis(Vector3.down, Vector3.back);
            Assert.That(fallback, Is.EqualTo(Vector3.right), "sin dirección horizontal: hacia atrás del que mira a -Z");
            Assert.That(Ec04_PoseMath.FallAxis(Vector3.zero, Vector3.zero).sqrMagnitude, Is.EqualTo(1f).Within(1e-5f));
        }

        // ---------------------------------------------------------------- escenario y secuencia

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var harness = ForEc04();
            var scenario = new Ec04_MuerteSoldadoScenario();
            harness.Begin(scenario, 12f);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(12f));
            Assert.That(scenario.FitsInLoop, Is.True);
        }

        [Test]
        public void Sequence_DeathOrder()
        {
            using var harness = ForEc04();
            var log = new List<(float time, string what)>();
            InstallComposite(harness);
            using ISubscription s1 = harness.Cues.Subscribe<SoldierPoseCue>((in SoldierPoseCue c) => log.Add((harness.Clock.Time, "Pose." + c.State)));
            using ISubscription s2 = harness.Cues.Subscribe<BloodDripCue>((in BloodDripCue c) => log.Add((harness.Clock.Time, "Drip")));
            using ISubscription s3 = harness.Cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => log.Add((harness.Clock.Time, c.Active ? "Pool" : "PoolOff")));
            using ISubscription s4 = harness.Cues.Subscribe<DissolveCue>((in DissolveCue c) => log.Add((harness.Clock.Time, "Dissolve")));
            using ISubscription s5 = harness.Domain.Subscribe<OutlineStateChanged>((in OutlineStateChanged f) =>
            {
                if (!f.Enabled)
                {
                    log.Add((harness.Clock.Time, "OutlineOff"));
                }
            });

            var scenario = new Ec04_MuerteSoldadoScenario();
            harness.Begin(scenario, 12f);
            harness.RunUntil(scenario, 11.9f);

            string[] expected =
            {
                // 1,2: la sangre sale con DamageApplied (pecho + pared); la pose, con el hecho encolado del ciclo de vida
                // (regla B2 del bus: en anchura). 1,45 vuelve al reposo.
                "Drip", "Drip", "Pose.Hit", "Pose.Alive",
                // 2,2: muere (la bala letal va al piso: sólo el pecho), se desploma y se apaga el contorno.
                "Drip", "Pose.Falling", "OutlineOff",
                "Pose.Dead", "Pool",                          // 3,1: tendido, charco
                "Pose.Dissolving", "Dissolve",                // 6,5
                "Pose.Gone",                                  // 9,5 (el charco se apaga a los 15,5: fuera del loop)
            };
            Assert.That(log.Select(e => e.what).ToArray(), Is.EqualTo(expected), string.Join(", ", log.Select(e => e.time.ToString("0.00") + " " + e.what)));
            Assert.That(log.First(e => e.what == "Pose.Hit").time, Is.EqualTo(1.2f).Within(0.05f));
            Assert.That(log.First(e => e.what == "Pose.Falling").time, Is.EqualTo(2.2f).Within(0.05f));
            Assert.That(log.First(e => e.what == "Pool").time, Is.EqualTo(3.1f).Within(0.05f));
            Assert.That(log.First(e => e.what == "Dissolve").time, Is.EqualTo(6.5f).Within(0.05f));
            Assert.That(log.First(e => e.what == "Pose.Gone").time, Is.EqualTo(9.5f).Within(0.05f));
            Assert.That(harness.Log.Errors, Is.Empty);
        }

        [Test]
        public void Sequence_PoolUnderBody_DissolveTowardDeathDirection()
        {
            using var harness = ForEc04();
            InstallComposite(harness);
            var pools = new List<BloodPoolCue>();
            var dissolves = new List<DissolveCue>();
            using ISubscription s1 = harness.Cues.Subscribe<BloodPoolCue>((in BloodPoolCue c) => pools.Add(c));
            using ISubscription s2 = harness.Cues.Subscribe<DissolveCue>((in DissolveCue c) => dissolves.Add(c));

            var scenario = new Ec04_MuerteSoldadoScenario();
            harness.Begin(scenario, 12f);
            harness.RunUntil(scenario, 7f);

            Vector3 h = new Vector3(Ec04_MuerteSoldadoScenario.LethalDirection.x, 0f, Ec04_MuerteSoldadoScenario.LethalDirection.z).normalized;
            Vector3 a = harness.Anchors.Position(Ec04_MuerteSoldadoScenario.SoldierAAnchor);
            Assert.That(pools.Count, Is.EqualTo(1));
            Assert.That(Vector3.Distance(pools[0].Position, new Vector3(a.x + h.x, 0f, a.z + h.z)), Is.LessThan(1e-3f), "1 m hacia la caída, en el piso");
            Assert.That(pools[0].GrowSeconds, Is.EqualTo(3f));
            Assert.That(dissolves.Count, Is.EqualTo(1));
            Assert.That(Vector3.Distance(dissolves[0].Direction, h), Is.LessThan(1e-4f), "se disuelve en la dirección de la muerte");
            Assert.That(dissolves[0].DurationSeconds, Is.EqualTo(3f));
        }

        [Test]
        public void Interaction_ShootsTheNextLivingSoldier()
        {
            using var harness = ForEc04();
            InstallComposite(harness);
            var died = new List<EntityId>();
            using ISubscription sub = harness.Domain.Subscribe<EntityDied>((in EntityDied f) => died.Add(f.Id));

            var scenario = new Ec04_MuerteSoldadoScenario();
            harness.Begin(scenario, 12f);
            harness.RunUntil(scenario, 3f);
            Assert.That(died, Is.EqualTo(new[] { scenario.SoldierA }));
            for (int i = 0; i < 3; i++)
            {
                scenario.TriggerInteraction();
                harness.Step(scenario, 0.05f);
            }

            Assert.That(died, Is.EqualTo(new[] { scenario.SoldierA, scenario.SoldierB }), "tres balas de 35 matan al aliado");
        }

        /// <summary>Modelos y controllers como los instala la estación (orden de Order y clave del ScopeBuilder).</summary>
        private static void InstallComposite(A2Harness harness)
        {
            harness.Install(h => new VitalsModel(h.Domain, VitalsSettings.CreateDefault()));
            harness.Install(h => new SoldierLifecycleModel(h.Domain, h.Scheduler, SoldierLifecycleSettings.CreateDefault()));
            harness.Install(h => new OutlineModel(h.Domain, OutlineSettings.CreateDefault()));
            harness.Install(h => new Ec04_MuerteSoldadoController(h.Domain, h.Cues, h.Clock, h.Log));
            ShEl03_DisolucionControllerSettings dissolve = ShEl03_DisolucionControllerSettings.CreateDefault();
            dissolve.UseDeathDirection = true;
            harness.Install(h => new ShEl03_DisolucionController(h.Domain, h.Cues, h.Clock, h.Log, dissolve));
            harness.Install(h => new ShOp04_SangreEscurridaController(h.Domain, h.Cues, h.Clock, h.Log, h.World,
                ShOp04_SangreEscurridaControllerSettings.CreateDefault()));
            ShTr04_CharcoSangreControllerSettings pool = ShTr04_CharcoSangreControllerSettings.CreateDefault();
            pool.GrowSeconds = 3f;
            harness.Install(h => new ShTr04_CharcoSangreController(h.Domain, h.Cues, h.Clock, h.Log, h.Scheduler, h.Random, h.World, pool));
        }

        /// <summary>Anclas de la estación de EC-04 tal como las arma su builder (arena: piso en 0).</summary>
        internal static A2Harness ForEc04()
        {
            var chestA = new Vector3(0f, 1.3f, 0.4f);
            var frontA = new Vector3(-0.03f, 1.32f, 0.29f);
            var chestB = new Vector3(-1.7f, 1.3f, 1.4f);
            var impact = new Vector3(frontA.x, frontA.y, 2.9f);
            var anchors = new A2FakeAnchors()
                .Set("Centro", Vector3.zero)
                .Set(Ec04_MuerteSoldadoScenario.SoldierAAnchor, chestA)
                .Set(Ec04_MuerteSoldadoScenario.ChestAAnchor, frontA)
                .Set(Ec04_MuerteSoldadoScenario.SoldierBAnchor, chestB)
                .Set(Ec04_MuerteSoldadoScenario.ChestBAnchor, chestB + new Vector3(0f, 0.02f, -0.11f))
                .Set(Ec04_MuerteSoldadoScenario.WallAnchor, impact + (impact - frontA).normalized * Ec04_MuerteSoldadoScenario.WallRadius);
            var harness = new A2Harness(anchors);
            harness.World.GroundY = 0f;
            return harness;
        }
    }
}
