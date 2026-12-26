// VFXFinal · A6 · contrato v1
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode.Effects
{
    /// <summary>
    /// PS-01 Explosión de bombardeo sin Unity: controller (escala por tipo y potencia), cálculo del plan (capacidades para 6
    /// explosiones superpuestas, viento, suelo, línea de tiempo), caída de la luz y la cadena completa del escenario con
    /// BombardmentModel y GrenadeModel. Los que leen los grafos generados se ignoran fuera del Editor.
    /// Ola 5: edad del humo sostenida, color del humo en lineal, columna de la granada en el final y viento de la estación.
    /// </summary>
    [TestFixture]
    [Category("Ps01_ExplosionBombardeo")]
    public sealed class Ps01_ExplosionBombardeoTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<ExplosionBurstCue> _received;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<ExplosionBurstCue>();
            _cues.Subscribe<ExplosionBurstCue>((in ExplosionBurstCue cue) => _received.Add(cue));
        }

        // ---------------------------------------------------------------- controller

        [TestCase(ExplosionKind.Shell, 1f, 1.2f)]
        [TestCase(ExplosionKind.Shell, 0f, 0.6f)]
        [TestCase(ExplosionKind.Grenade, 0.5f, 0.54f)]
        [TestCase(ExplosionKind.Grenade, 0.8f, 0.648f)]
        [TestCase(ExplosionKind.Incendiary, 0.5f, 0.45f)]
        [TestCase(ExplosionKind.Barrel, 1f, 0.96f)]
        public void Controller_ScaleIsKindTableTimesPowerLerp(ExplosionKind kind, float power, float expected)
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(kind, new Vector3(1f, 0.3f, 2f), Vector3.up, 3f, power, SurfaceKind.Dirt));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Scale, Is.EqualTo(expected).Within(1e-4f));
            Assert.That(_received[0].Kind, Is.EqualTo(kind));
        }

        [Test]
        public void Controller_PowerIsClamped()
        {
            using var controller = NewController();

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.zero, Vector3.up, 3f, 7f, SurfaceKind.Dirt));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Shell, Vector3.zero, Vector3.up, 3f, -2f, SurfaceKind.Dirt));

            Assert.That(_received[0].Scale, Is.EqualTo(1.2f).Within(1e-5f));
            Assert.That(_received[1].Scale, Is.EqualTo(0.6f).Within(1e-5f));
        }

        [Test]
        public void Controller_CopiesPositionSurfaceAndNormalizesNormal()
        {
            using var controller = NewController();
            var point = new Vector3(-0.4f, 0.3f, 0.4f);

            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, point, new Vector3(0f, 3f, 0f), 4f, 0.5f, SurfaceKind.Concrete));
            _domain.Publish(new ExplosionOccurred(ExplosionKind.Grenade, point, Vector3.zero, 4f, 0.5f, SurfaceKind.Snow));

            Assert.That(_received[0].Position, Is.EqualTo(point));
            Assert.That(_received[0].Surface, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(_received[0].Normal, Is.EqualTo(Vector3.up));
            Assert.That(_received[1].Normal, Is.EqualTo(Vector3.up), "normal nula -> arriba");
            Assert.That(_received[1].Surface, Is.EqualTo(SurfaceKind.Snow));
        }

        [Test]
        public void Controller_InvalidSettings_AreResolved()
        {
            Ps01_ExplosionBombardeoControllerSettings resolved = default(Ps01_ExplosionBombardeoControllerSettings).Resolved();
            Ps01_ExplosionBombardeoControllerSettings defaults = Ps01_ExplosionBombardeoControllerSettings.CreateDefault();

            Assert.That(resolved.ShellScale, Is.EqualTo(defaults.ShellScale));
            Assert.That(resolved.GrenadeScale, Is.EqualTo(defaults.GrenadeScale));
            Assert.That(resolved.PowerMin, Is.EqualTo(defaults.PowerMin));
            Assert.That(resolved.PowerMax, Is.EqualTo(defaults.PowerMax));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscription()
        {
            int before = _domain.SubscriptionCount;
            var controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 1));

            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- plan de la vista

        [Test]
        public void Capacity_SixOverlappingBursts()
        {
            // Aun con una escala enorme, 6 explosiones superpuestas entran en las capacidades del grafo.
            foreach (float scale in new[] { 0.2f, 1f, 1.2f, 3f, 50f })
            {
                Ps01_BurstPlan plan = Compute(Vector3.zero, scale, 0f, 2.5f, 3f, 4.5f, 2f, 2f);
                Assert.That(plan.FireCount * 6, Is.LessThanOrEqualTo(Ps01_ExplosionBombardeoPlan.FireCapacity), "fuego, escala " + scale);
                Assert.That(plan.DustCount * 6, Is.LessThanOrEqualTo(Ps01_ExplosionBombardeoPlan.DustCapacity), "polvo, escala " + scale);
                Assert.That(plan.SparkCount * 6, Is.LessThanOrEqualTo(Ps01_ExplosionBombardeoPlan.SparkCapacity), "chispas, escala " + scale);
                float smokeAlive = plan.SmokeRate * Mathf.Min(plan.SmokeSeconds, plan.SmokeLifeMax);
                Assert.That(smokeAlive * 6f, Is.LessThanOrEqualTo(Ps01_ExplosionBombardeoPlan.SmokeCapacity + 1f), "humo, escala " + scale);
            }
        }

        [Test]
        public void Plan_ScaleOneUsesTheBaseCounts()
        {
            Ps01_BurstPlan plan = Compute(Vector3.zero, 1f, 0f, 2f, 2.8f, 4.4f, 1f, 1f);

            Assert.That(plan.FireCount, Is.EqualTo(24));   // INT-4: bola de fuego compacta (D-INT-19)
            Assert.That(plan.DustCount, Is.EqualTo(24));
            Assert.That(plan.SparkCount, Is.EqualTo(40));
            Assert.That(plan.SmokeRate, Is.EqualTo(40f).Within(1e-4f));
            Assert.That(plan.FireballCenter, Is.EqualTo(new Vector3(0f, 0.5f, 0f)));
        }

        [Test]
        public void Plan_GrenadeIsSmallerThanShell()
        {
            Ps01_BurstPlan shell = ComputeKind(ExplosionKind.Shell, 1.2f);
            Ps01_BurstPlan grenade = ComputeKind(ExplosionKind.Grenade, 0.54f);

            Assert.That(grenade.FireCount, Is.LessThan(shell.FireCount));
            Assert.That(grenade.FireballRadius, Is.LessThan(shell.FireballRadius));
            Assert.That(grenade.SmokeRate, Is.LessThan(shell.SmokeRate));
            Assert.That(grenade.FinishSeconds, Is.LessThan(shell.FinishSeconds));
        }

        [TestCase(ExplosionKind.Shell, 1.2f)]
        [TestCase(ExplosionKind.Grenade, 0.54f)]
        [TestCase(ExplosionKind.Incendiary, 0.45f)]
        [TestCase(ExplosionKind.Barrel, 0.96f)]
        public void Plan_EachBurstIsOverWithin7_5sOfItsCue(ExplosionKind kind, float scale)
        {
            // Aceptación (e) de la ficha, medida como (b), (c) y (d): desde el cue (D-INT-19 mide (c) 0,4 s después del
            // impacto). A los 7,5 s de cada explosión no queda humo vivo: la última bocanada nace al cumplirse Duracion Humo
            // y vive como mucho la vida máxima. (Antes este test lo medía en el reloj del loop y obligaba a que la granada de
            // 4,5 s no dejara nada en el final de 7,8 s, que es justo lo que REV-B §16 pide ver.)
            Ps01_BurstPlan plan = ComputeKind(kind, scale);

            Assert.That(plan.SmokeSeconds + plan.SmokeLifeMax, Is.LessThanOrEqualTo(7.5f), kind.ToString());
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(7.5f, plan.SmokeSeconds, plan.SmokeLifeMin, plan.SmokeLifeMax),
                Is.EqualTo(1f), "la columna ya terminó de deshacerse");
        }

        [Test]
        public void Plan_GrenadeColumnStillRisesAtTheFinal()
        {
            // REV-B §16: en el final (loop 8 s del seed - 0,2 = 7,8 s) tiene que verse la columna. La granada explota a 4,5 s.
            const float finalSeconds = 7.8f;
            float t = finalSeconds - Ps01_ExplosionBombardeoScenario.GrenadeExplosionSeconds;   // 3,3 s
            Ps01_BurstPlan grenade = ComputeKind(ExplosionKind.Grenade, 0.54f);

            Assert.That(grenade.SmokeSeconds, Is.GreaterThanOrEqualTo(t - 0.2f),
                "sigue humeando hasta 0,2 s antes del final: la columna sale del piso");
            Assert.That(grenade.SmokeLifeMin, Is.GreaterThanOrEqualTo(2f), "las bocanadas viven 2 s o más: suben ~4 m");
            Assert.That(grenade.SmokeRate, Is.GreaterThanOrEqualTo(15f), "15 bocanadas por segundo o más");
            float shaderAge = Ps01_ExplosionBombardeoPlan.SmokeShaderAge(t, grenade.SmokeSeconds, grenade.SmokeLifeMin, grenade.SmokeLifeMax);
            Assert.That(shaderAge, Is.LessThanOrEqualTo(0.2f), "oscura y entera en el final, todavía sin erosión");
            // Vivas en el final (emisión uniforme): nacidas en [0; min(t, Duracion)] con vida > t - nacimiento.
            float alive = AliveFraction(t, grenade.SmokeSeconds, grenade.SmokeLifeMin, grenade.SmokeLifeMax) * grenade.SmokeRate
                * Mathf.Min(t, grenade.SmokeSeconds);
            Assert.That(alive, Is.GreaterThanOrEqualTo(30f), "una columna, no un par de bocanadas sueltas");
        }

        [Test]
        public void Plan_ShellSmokeStaysDarkUntilItPassesTheThreeMeterMark()
        {
            // Aceptación (d): a 2,5 s del impacto el humo pasó la marca de 3 m. Ahora además llega oscuro y denso.
            Ps01_BurstPlan shell = ComputeKind(ExplosionKind.Shell, 1.2f);
            Ps01_Timeline d = Ps01_ExplosionBombardeoPlan.Evaluate(in shell, 2.5f);

            Assert.That(d.SmokeShaderAge, Is.LessThanOrEqualTo(Ps01_ExplosionBombardeoPlan.SmokeHoldAge));
            Assert.That(d.SmokeAge, Is.GreaterThan(d.SmokeShaderAge), "la escala sigue la edad lineal; el shader, la sostenida");
        }

        [Test]
        public void Plan_GroundNeverAboveTheExplosion()
        {
            Ps01_BurstPlan onGround = Compute(new Vector3(0f, 0.3f, 0f), 1f, 0.3f, 2f, 3f, 4f, 1f, 1f);
            Ps01_BurstPlan inAir = Compute(new Vector3(0f, 2.3f, 0f), 1f, 0.3f, 2f, 3f, 4f, 1f, 1f);
            Ps01_BurstPlan below = Compute(new Vector3(0f, -1f, 0f), 1f, 0.3f, 2f, 3f, 4f, 1f, 1f);

            Assert.That(onGround.GroundHeight, Is.EqualTo(0f));
            Assert.That(inAir.GroundHeight, Is.EqualTo(-2f).Within(1e-5f));
            Assert.That(below.GroundHeight, Is.EqualTo(0f));
            Assert.That(inAir.EmitterPosition, Is.EqualTo(new Vector3(0f, 2.3f, 0f)));
        }

        [Test]
        public void Plan_InvalidScale_UsesTheMinimum()
        {
            Ps01_BurstPlan plan = Compute(Vector3.zero, -3f, 0f, 2f, 3f, 4f, 1f, 1f);

            Assert.That(plan.Scale, Is.EqualTo(Ps01_ExplosionBombardeoPlan.MinScale));
            Assert.That(plan.FireCount, Is.GreaterThanOrEqualTo(0));
        }

        [Test]
        public void Plan_SparksGoUpAndSpread()
        {
            Ps01_BurstPlan plan = Compute(Vector3.zero, 1f, 0f, 2f, 3f, 4f, 1f, 1f);

            Assert.That(plan.SparkVelocityMax.y, Is.EqualTo(20f).Within(1e-4f));
            Assert.That(plan.SparkVelocityMin.y, Is.GreaterThan(0f));
            Assert.That(plan.SparkVelocityMin.x, Is.EqualTo(-plan.SparkVelocityMax.x));
            Assert.That(plan.GravityVector, Is.EqualTo(new Vector3(0f, -9.81f, 0f)));
        }

        [Test]
        public void Timeline_AgesGrowAndSaturate()
        {
            Ps01_BurstPlan plan = Compute(Vector3.zero, 1.2f, 0f, 2f, 2.8f, 4.4f, 1f, 1f);
            Ps01_Timeline start = Ps01_ExplosionBombardeoPlan.Evaluate(in plan, 0f);
            Ps01_Timeline mid = Ps01_ExplosionBombardeoPlan.Evaluate(in plan, 0.4f);
            Ps01_Timeline end = Ps01_ExplosionBombardeoPlan.Evaluate(in plan, 30f);

            Assert.That(start.FlashAge, Is.EqualTo(0f));
            Assert.That(start.FireAge, Is.EqualTo(0f));
            Assert.That(mid.FlashAge, Is.EqualTo(1f), "el destello ya se apagó a los 0,4 s");
            Assert.That(mid.FireAge, Is.InRange(0.3f, 0.6f));
            Assert.That(mid.FireScale.x, Is.GreaterThan(start.FireScale.x), "tamaño creciente");
            Assert.That(end.SmokeAge, Is.EqualTo(1f));
            Assert.That(end.SmokeShaderAge, Is.EqualTo(1f));
            Assert.That(start.SmokeShaderAge, Is.EqualTo(0f));
            Assert.That(end.SparkAge, Is.EqualTo(1f));
            Assert.That(end.SmokeScale.x, Is.GreaterThan(start.SmokeScale.x));
            Assert.That(Ps01_ExplosionBombardeoPlan.Evaluate(in plan, -1f).FireAge, Is.EqualTo(0f));
        }

        [Test]
        public void Timeline_SmokeShaderAge_HoldsWhileTheColumnIsFed()
        {
            const float hold = Ps01_ExplosionBombardeoPlan.SmokeHoldAge;

            // Proyectil: 2 s de emisión, bocanadas de 2,8-4,4 s. Sostenida hasta 2,8 s (primera muerte), 1 a los 6,4 s.
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(0f, 2f, 2.8f, 4.4f), Is.EqualTo(0f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(0.4f, 2f, 2.8f, 4.4f), Is.EqualTo(hold * 0.4f / 2.8f).Within(1e-5f),
                "en el héroe (0,4 s) casi el color de la config");
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(2.8f, 2f, 2.8f, 4.4f), Is.EqualTo(hold).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(4.6f, 2f, 2.8f, 4.4f), Is.EqualTo(hold + (1f - hold) * 0.5f).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(6.4f, 2f, 2.8f, 4.4f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(float.PositiveInfinity, 2f, 2.8f, 4.4f), Is.EqualTo(1f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(float.NaN, 2f, 2.8f, 4.4f), Is.EqualTo(0f));

            // Granada (ola 5): la emisión (3,2 s) dura más que la vida mínima (2,2 s): sostenida hasta que deja de alimentarse.
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(3.2f, 3.2f, 2.2f, 3f), Is.EqualTo(hold).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeShaderAge(6.2f, 3.2f, 2.2f, 3f), Is.EqualTo(1f).Within(1e-5f));

            // Nunca baja y queda en 0..1, también con datos raros (vida mínima mayor que la máxima, sin emisión).
            float[][] cases = { new[] { 2f, 2.8f, 4.4f }, new[] { 3.2f, 2.2f, 3f }, new[] { 0f, 1f, 1f }, new[] { 1f, 3f, 2f }, new[] { 0f, 0f, 0f } };
            foreach (float[] c in cases)
            {
                float previous = 0f;
                for (float t = 0f; t <= 9f; t += 0.05f)
                {
                    float age = Ps01_ExplosionBombardeoPlan.SmokeShaderAge(t, c[0], c[1], c[2]);
                    Assert.That(age, Is.InRange(0f, 1f));
                    Assert.That(age, Is.GreaterThanOrEqualTo(previous - 1e-6f), "monótona; caso " + string.Join("/", c) + " t " + t);
                    previous = age;
                }
            }
        }

        [Test]
        public void View_SmokeColorGoesToTheShaderInLinear()
        {
            // L27: el Vector4 llega al VFX tal cual y VFX_Humo lo toma como lineal; la config guarda el color que se ve.
            Color linear = Ps01_ExplosionBombardeoPlan.ToLinear(new Color(0.16f, 0.15f, 0.14f, 0.85f));

            Assert.That(linear.r, Is.EqualTo(0.0220f).Within(2e-4f));
            Assert.That(linear.g, Is.EqualTo(0.0196f).Within(2e-4f));
            Assert.That(linear.b, Is.EqualTo(0.0174f).Within(2e-4f));
            Assert.That(linear.a, Is.EqualTo(0.85f), "el alfa (densidad) no cambia");
            Assert.That(Ps01_ExplosionBombardeoPlan.ToLinear(new Color(0.5f, 1f, 0f, 1f)).r, Is.EqualTo(0.2140f).Within(2e-4f));
            Assert.That(Ps01_ExplosionBombardeoPlan.ToLinear(new Color(0.5f, 1f, 0f, 1f)).g, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoPlan.ToLinear(new Color(0.03f, -1f, 0f, 1f)).r, Is.EqualTo(0.03f / 12.92f).Within(1e-6f));
            Assert.That(Ps01_ExplosionBombardeoPlan.ToLinear(new Color(0.03f, -1f, 0f, 1f)).g, Is.EqualTo(0f));
        }

        [Test]
        public void Wind_ScalesWithStrengthAndGust()
        {
            Vector3 calm = Ps01_ExplosionBombardeoPlan.WindVector(Vector3.right, 0f, 0f, 4f);
            Vector3 half = Ps01_ExplosionBombardeoPlan.WindVector(new Vector3(2f, 0f, 0f), 0.5f, 0f, 4f);
            Vector3 gust = Ps01_ExplosionBombardeoPlan.WindVector(Vector3.right, 1f, 1f, 4f);
            Vector3 none = Ps01_ExplosionBombardeoPlan.WindVector(Vector3.zero, 1f, 0f, 4f);

            Assert.That(calm, Is.EqualTo(Vector3.zero));
            Assert.That(half.x, Is.EqualTo(2f).Within(1e-5f));
            Assert.That(gust.x, Is.EqualTo(6f).Within(1e-5f));
            Assert.That(none, Is.EqualTo(Vector3.zero));
            Assert.That(Ps01_ExplosionBombardeoPlan.SmokeForce(half, 2f), Is.EqualTo(new Vector3(2f, 2f, 0f)));
        }

        [TestCase(0f, 0.15f, 1f)]
        [TestCase(0.075f, 0.15f, 0.25f)]
        [TestCase(0.15f, 0.15f, 0f)]
        [TestCase(0.5f, 0.15f, 0f)]
        [TestCase(0.1f, 0f, 0f)]
        public void Light_FallsOffQuadratically(float t, float seconds, float expected)
        {
            Assert.That(ExplosionLightView.Falloff(t, seconds), Is.EqualTo(expected).Within(1e-4f));
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            var scenario = new Ps01_ExplosionBombardeoScenario();
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(16), Anchors(), new FakeWorld(), 8f));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ps01_ExplosionBombardeoScenario.GrenadeDropSeconds).Within(1e-5f));
            Assert.That(Ps01_ExplosionBombardeoScenario.GrenadeDropSeconds, Is.EqualTo(4.15f).Within(0.01f));
        }

        [Test]
        public void Scenario_RequestsTheSameWindAsEc01()
        {
            using var rig = new ModelTestRig();
            FactRecorder<WindChangeRequested> wind = rig.Record<WindChangeRequested>();
            var scenario = new Ps01_ExplosionBombardeoScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, Anchors(), new FakeWorld(), 8f));

            RunScenario(rig, scenario, 1f);

            Assert.That(wind.Count, Is.EqualTo(1), "un solo pedido de viento");
            Assert.That(wind.Times[0], Is.EqualTo(Ps01_ExplosionBombardeoScenario.WindAt).Within(0.02f));
            Vector3 expected = new Vector3(1f, 0f, 0.3f).normalized;   // EC-01: (1; 0; 0,3), 3 m/s, ráfagas 0,3
            Vector3 direction = wind.First.Direction.normalized;
            Assert.That(Vector3.Dot(direction, expected), Is.GreaterThan(0.9999f), "a la derecha y un poco al fondo");
            Assert.That(wind.First.Speed, Is.EqualTo(3f));
            Assert.That(wind.First.Gustiness01, Is.EqualTo(0.3f));
        }

        [Test]
        public void Station_WindTiltsTheSmokeFromTheShellOn()
        {
            // La estación instala el WindModel compartido; el WindCueController es instalador compartido de toda estación.
            using var rig = new ModelTestRig();
            var cues = new CueBus(rig.Log);
            var winds = new List<WindCue>();
            var times = new List<float>();
            cues.Subscribe<WindCue>((in WindCue cue) =>
            {
                winds.Add(cue);
                times.Add(rig.Clock.Time);
            });
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            rig.Own(new WindCueController(rig.Bus, cues, rig.Clock, rig.Log, WindCueControllerSettings.CreateDefault()));
            var scenario = new Ps01_ExplosionBombardeoScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, Anchors(), new FakeWorld(), 8f));

            RunScenario(rig, scenario, Ps01_ExplosionBombardeoScenario.GrenadeExplosionSeconds);

            Assert.That(winds.Count, Is.GreaterThan(0));
            WindCue last = winds[winds.Count - 1];
            Vector3 smoke = Ps01_ExplosionBombardeoPlan.WindVector(last.Direction, last.Strength01, last.Gust01, WindSpeedMaxDefault);
            Assert.That(smoke.x, Is.GreaterThan(0.8f), "el humo corre a la derecha");
            Assert.That(smoke.magnitude, Is.InRange(0.9f, 2.2f), "~1,3 m/s contra 2 m/s de subida: la columna se inclina ~30°");
            for (int i = 0; i < winds.Count; i++)
            {
                if (times[i] >= Ps01_ExplosionBombardeoScenario.ShellImpactSeconds)
                {
                    Assert.That(winds[i].Direction.x, Is.GreaterThan(0.9f), "desde el proyectil siempre hacia el mismo lado");
                }
            }

            Assert.That(rig.Log.Errors, Is.Empty);
        }

        [Test]
        public void Chain_ShellAt08OnDirt_GrenadeAt45OnConcrete()
        {
            using var rig = new ModelTestRig();
            var cues = new CueBus(rig.Log);
            var received = new List<ExplosionBurstCue>();
            var times = new List<float>();
            cues.Subscribe<ExplosionBurstCue>((in ExplosionBurstCue cue) =>
            {
                received.Add(cue);
                times.Add(rig.Clock.Time);
            });

            var world = new FakeWorld();
            FakeAnchors anchors = Anchors();
            var probe = new ZoneProbe(StationFloor, SurfaceKind.Dirt, world, anchors);
            BombardmentSettings bombardment = BombardmentSettings.CreateDefault();
            bombardment.FirstImpactDelaySeconds = Ps01_ExplosionBombardeoScenario.ShellImpactSeconds;
            GrenadeSettings grenade = GrenadeSettings.CreateDefault();
            grenade.FragmentationPower01 = 0.5f;
            rig.Own(new BombardmentModel(rig.Bus, rig.Scheduler, probe, bombardment));
            rig.Own(new GrenadeModel(rig.Bus, rig.Clock, rig.Scheduler, probe, grenade));
            rig.Own(new Ps01_ExplosionBombardeoController(rig.Bus, cues, rig.Clock, rig.Log, Ps01_ExplosionBombardeoControllerSettings.CreateDefault()));

            var scenario = new Ps01_ExplosionBombardeoScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, anchors, world, 8f));
            const float dt = 1f / 60f;
            while (rig.Clock.Time < 8f - 1e-4f)
            {
                rig.Step(dt);
                scenario.Tick(rig.Clock.Time, dt);
            }

            Assert.That(received.Count, Is.EqualTo(2), "un proyectil y una granada");
            Assert.That(received[0].Kind, Is.EqualTo(ExplosionKind.Shell));
            Assert.That(times[0], Is.EqualTo(0.8f).Within(0.02f));
            Assert.That(received[0].Surface, Is.EqualTo(SurfaceKind.Dirt));
            Assert.That(received[0].Scale, Is.EqualTo(1.2f).Within(1e-4f));
            Assert.That(received[0].Position.x, Is.EqualTo(ImpactPoint.x).Within(0.02f));
            Assert.That(received[0].Position.y, Is.EqualTo(StationFloor).Within(1e-4f));

            Assert.That(received[1].Kind, Is.EqualTo(ExplosionKind.Grenade));
            Assert.That(times[1], Is.EqualTo(4.5f).Within(0.03f));
            Assert.That(received[1].Surface, Is.EqualTo(SurfaceKind.Concrete));
            Assert.That(received[1].Scale, Is.EqualTo(0.54f).Within(1e-4f));
            Assert.That(received[1].Position.x - received[0].Position.x, Is.EqualTo(1.5f).Within(0.05f), "corrida 1,5 m");
            Assert.That(rig.Log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- grafos (sólo en Unity)

        [Test]
        [Category("Unity")]
        public void Graph_HasFiveSystemsInGroups()
        {
            RequireUnity();
            UnityChecks.HasFiveSystems();
        }

        [Test]
        [Category("Unity")]
        public void Graph_OutputsUseOwnShaderGraphs()
        {
            RequireUnity();
            UnityChecks.OutputsUseShaderGraphs();
        }

        [Test]
        [Category("Unity")]
        public void FlashShader_HasVectorOpsAndNoTrigonometry()
        {
            RequireUnity();
            UnityChecks.FlashShader();
        }

        // ---------------------------------------------------------------- ayudas

        private const float StationFloor = 0.3f;
        private static readonly Vector3 ImpactPoint = new Vector3(-0.4f, StationFloor, 0.4f);
        private static readonly Vector3 GrenadePoint = new Vector3(1.1f, StationFloor, 0.1f);

        private Ps01_ExplosionBombardeoController NewController()
        {
            return new Ps01_ExplosionBombardeoController(_domain, _cues, _clock, _log, Ps01_ExplosionBombardeoControllerSettings.CreateDefault());
        }

        /// <summary>WindSpeedMax por defecto de la config de la vista (m/s con fuerza 1).</summary>
        private const float WindSpeedMaxDefault = 4f;

        private static Ps01_BurstPlan Compute(Vector3 position, float scale, float ground, float smokeSeconds, float lifeMin, float lifeMax,
            float smokeAmount, float sparkAmount)
        {
            Ps01_ExplosionBombardeoPlan.Tuning tuning = Ps01_ExplosionBombardeoPlan.Tuning.CreateDefault();
            return Ps01_ExplosionBombardeoPlan.Compute(position, scale, ground, in tuning, smokeSeconds, lifeMin, lifeMax, smokeAmount, sparkAmount);
        }

        /// <summary>Plan con el perfil por defecto de la config para ese tipo (sin crear el ScriptableObject).</summary>
        private static Ps01_BurstPlan ComputeKind(ExplosionKind kind, float scale)
        {
            Ps01_KindProfile p = Ps01_ExplosionBombardeoViewConfig.DefaultProfile(kind);
            return Compute(Vector3.zero, scale, 0f, p.SmokeSeconds, p.SmokeLifetime.x, p.SmokeLifetime.y, p.SmokeAmount, p.SparkAmount);
        }

        /// <summary>Fracción de las bocanadas emitidas (tasa pareja en [0; min(t, emisión)]) que siguen vivas a los t s.</summary>
        private static float AliveFraction(float t, float emission, float lifeMin, float lifeMax)
        {
            float born = Mathf.Min(t, emission);
            const int steps = 400;
            float sum = 0f;
            for (int i = 0; i < steps; i++)
            {
                float b = born * (i + 0.5f) / steps;
                float needed = t - b;
                float p = lifeMax > lifeMin ? Mathf.Clamp01((lifeMax - needed) / (lifeMax - lifeMin)) : (lifeMax > needed ? 1f : 0f);
                sum += p;
            }

            return sum / steps;
        }

        private static void RunScenario(ModelTestRig rig, Ps01_ExplosionBombardeoScenario scenario, float seconds)
        {
            const float dt = 1f / 60f;
            while (rig.Clock.Time < seconds - 1e-4f)
            {
                rig.Step(dt);
                scenario.Tick(rig.Clock.Time, dt);
            }
        }

        private static FakeAnchors Anchors()
        {
            var anchors = new FakeAnchors();
            anchors.Set(Ps01_ExplosionBombardeoScenario.ImpactAnchor, ImpactPoint);
            anchors.Set(Ps01_ExplosionBombardeoScenario.GrenadeAnchor, GrenadePoint);
            return anchors;
        }

        private static void RequireUnity()
        {
            try
            {
                UnityChecks.Probe();
            }
            catch (Exception)
            {
                Assert.Ignore("Necesita el Editor de Unity: lee los grafos generados.");
            }
        }

        private static class UnityChecks
        {
            private const string VfxPath = "Assets/E_VFX/Final/VFXGraphs/PS-01_ExplosionBombardeo.vfx";
            private const string FlashPath = "Assets/E_VFX/Final/Shaders/PS-01_Destello.shadergraph";

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void Probe()
            {
                if (string.IsNullOrEmpty(Application.dataPath))
                {
                    throw new InvalidOperationException("sin dataPath");
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void HasFiveSystems()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.Systems, Is.EqualTo(5));
                Assert.That(report.Groups, Is.EqualTo(5));
                Assert.That(report.StickyNotes, Is.EqualTo(5));
                CollectionAssert.Contains(report.Events, Ps01_ExplosionBombardeoView.ExplodeEvent);
                CollectionAssert.Contains(report.ExposedProperties, Ps01_ExplosionBombardeoView.WindProperty);
                CollectionAssert.Contains(report.ExposedProperties, Ps01_ExplosionBombardeoView.GroundHeightProperty);
                Assert.That(report.NamingViolations, Is.Empty);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void OutputsUseShaderGraphs()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.OutputsShaderGraphs.Length, Is.GreaterThanOrEqualTo(4));
                string all = string.Join(";", report.OutputsShaderGraphs);
                StringAssert.Contains("VFX_Fuego.shadergraph", all);
                StringAssert.Contains("VFX_Humo.shadergraph", all);
                StringAssert.Contains("VFX_Chispa.shadergraph", all);
                StringAssert.Contains("PS-01_Destello.shadergraph", all);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void FlashShader()
            {
                SgReport report = Sg.Inspect(FlashPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.SupportsVfx, Is.True);
                CollectionAssert.Contains(report.NodeTypes, "LengthNode");
                CollectionAssert.Contains(report.NodeTypes, "NormalizeNode");
                CollectionAssert.Contains(report.NodeTypes, "DotProductNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "SineNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "PolarCoordinatesNode");
                Assert.That(report.NonCursadaNodesWithoutNote, Is.Empty);
                Assert.That(report.NamingViolations, Is.Empty);
            }
        }

        /// <summary>Piso plano con zonas de superficie por ancla (radio 0,6 m), como el MockWorld.</summary>
        private sealed class ZoneProbe : ISurfaceProbe
        {
            private readonly float _height;
            private readonly SurfaceKind _ground;
            private readonly FakeWorld _world;
            private readonly FakeAnchors _anchors;

            public ZoneProbe(float height, SurfaceKind ground, FakeWorld world, FakeAnchors anchors)
            {
                _height = height;
                _ground = ground;
                _world = world;
                _anchors = anchors;
            }

            public SurfaceKind SurfaceAt(Vector3 point)
            {
                foreach (KeyValuePair<string, SurfaceKind> zone in _world.Zones)
                {
                    Vector3 center = _anchors.Position(zone.Key);
                    if ((new Vector2(point.x, point.z) - new Vector2(center.x, center.z)).magnitude <= 0.6f)
                    {
                        return zone.Value;
                    }
                }

                return _ground;
            }

            public float GroundHeightAt(Vector3 point)
            {
                return _height;
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            private readonly Dictionary<string, Vector3> _positions = new Dictionary<string, Vector3>(StringComparer.Ordinal);

            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => new Vector3(0f, 0f, 1f);

            public void Set(string name, Vector3 position)
            {
                _positions[name] = position;
            }

            public Vector3 Position(string anchorName)
            {
                return _positions.TryGetValue(anchorName, out Vector3 p) ? p : Center;
            }

            public bool Has(string anchorName)
            {
                return _positions.ContainsKey(anchorName);
            }
        }

        private sealed class FakeWorld : IMockWorld
        {
            public Dictionary<string, SurfaceKind> Zones { get; } = new Dictionary<string, SurfaceKind>(StringComparer.Ordinal);

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius)
            {
                return new EntityId(1);
            }

            public void SetGround(SurfaceKind surface, float height)
            {
            }

            public void SetSurfaceAt(string anchorName, SurfaceKind surface)
            {
                Zones[anchorName] = surface;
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
                Zones.Clear();
            }
        }
    }
}
