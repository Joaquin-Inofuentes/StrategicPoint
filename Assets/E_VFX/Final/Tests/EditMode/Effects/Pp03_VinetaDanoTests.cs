// VFXFinal · A5 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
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
    /// PP-03 · Viñeta roja de daño: controller (C# puro), escenario de punta a punta con VitalsModel real y, si el
    /// grafo ya fue generado (sólo en Unity), su contenido. Corre sin Unity salvo los casos marcados.
    /// </summary>
    [Category("Effects")]
    public sealed class Pp03_VinetaDanoTests
    {
        private const string GraphFile = "Assets/E_VFX/Final/Shaders/PP-03_VinetaDano.shadergraph";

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

        [TestCase(15f, 0.375f)]
        [TestCase(40f, 1f)]
        [TestCase(80f, 1f)]
        public void Controller_HitIsAmountOverMaxHit(float amount, float expected)
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            PublishDamage(EntityKind.Player, amount, 1f, 0.9f, DamageKind.Bullet, Vector3.right);

            Assert.That(spy.Received.Count, Is.EqualTo(1));
            Assert.That(spy.Last.Hit01, Is.EqualTo(expected).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_IgnoresNonPlayer()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            PublishDamage(EntityKind.Soldier, 30f, 1f, 0.7f, DamageKind.Bullet, Vector3.right);
            PublishDamage(EntityKind.Destructible, 30f, 1f, 0.7f, DamageKind.Fire, Vector3.right);
            PublishDamage(EntityKind.Enemy, 30f, 1f, 0.7f, DamageKind.Explosion, Vector3.right);

            Assert.That(spy.Received.Count, Is.EqualTo(0));
            Assert.That(controller.IsBurning, Is.False, "el fuego sobre otros no quema al jugador");
            spy.Dispose();
        }

        [TestCase(0.8f, 0f)]
        [TestCase(0.5f, 0f)]
        [TestCase(0.25f, 0.5f)]
        [TestCase(0f, 1f)]
        public void Controller_LowHealthUsesThreshold(float healthAfter, float expected)
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            PublishDamage(EntityKind.Player, 10f, 1f, healthAfter, DamageKind.Bullet, Vector3.right);

            Assert.That(spy.Last.LowHealth01, Is.EqualTo(expected).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_DirectionPointsToWhereTheHitCameFrom()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            // Viaja hacia +X (de izquierda a derecha): vino de -X.
            PublishDamage(EntityKind.Player, 10f, 1f, 0.9f, DamageKind.Bullet, new Vector3(3f, 0f, 0f));

            Assert.That(spy.Last.WorldDirection.x, Is.EqualTo(-1f).Within(1e-5f));
            Assert.That(spy.Last.WorldDirection.magnitude, Is.EqualTo(1f).Within(1e-5f));
            spy.Dispose();
        }

        [Test]
        public void Controller_BurningClearsAfterOneSecond()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            Step(1f, controller);
            PublishDamage(EntityKind.Player, 2f, 0.5f, 0.48f, DamageKind.Fire, Vector3.down);
            Assert.That(spy.Last.Burning01, Is.EqualTo(1f));
            Assert.That(controller.IsBurning, Is.True);

            Step(0.5f, controller);
            PublishDamage(EntityKind.Player, 2f, 0.48f, 0.46f, DamageKind.Fire, Vector3.down);   // renueva el segundo
            Step(0.9f, controller);
            Assert.That(controller.IsBurning, Is.True, "todavía no pasó un segundo desde el último fuego");
            int before = spy.Received.Count;

            Step(0.15f, controller);
            Assert.That(controller.IsBurning, Is.False);
            Assert.That(spy.Received.Count, Is.EqualTo(before + 1), "publica el cue de fin de quemadura");
            Assert.That(spy.Last.Burning01, Is.EqualTo(0f));
            Assert.That(spy.Last.Hit01, Is.EqualTo(0f), "el fin de quemadura no es un golpe");
            Assert.That(spy.Last.LowHealth01, Is.GreaterThan(0f), "conserva la vida baja");

            Step(2f, controller);
            Assert.That(spy.Received.Count, Is.EqualTo(before + 1), "no lo repite");
            spy.Dispose();
        }

        [Test]
        public void Controller_NonFireDamageDoesNotBurn()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            PublishDamage(EntityKind.Player, 20f, 1f, 0.8f, DamageKind.Explosion, Vector3.forward);

            Assert.That(spy.Last.Burning01, Is.EqualTo(0f));
            Assert.That(controller.IsBurning, Is.False);
            spy.Dispose();
        }

        [Test]
        public void Controller_EveryHitIsPublished()
        {
            using var controller = NewController();
            var spy = new Collector(_cues);

            PublishDamage(EntityKind.Player, 10f, 1f, 1f, DamageKind.Bullet, Vector3.right);
            PublishDamage(EntityKind.Player, 10f, 1f, 1f, DamageKind.Bullet, Vector3.right);

            Assert.That(spy.Received.Count, Is.EqualTo(2), "dos golpes iguales son dos eventos");
            spy.Dispose();
        }

        [Test]
        public void Controller_InvalidSettings_FallBackToDefaults()
        {
            using var controller = new Pp03_VinetaDanoController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.MaxHit, Is.EqualTo(Pp03_VinetaDanoControllerSettings.DefaultMaxHit));
            Assert.That(controller.Settings.LowHealthThreshold, Is.EqualTo(Pp03_VinetaDanoControllerSettings.DefaultLowHealthThreshold));
            Assert.That(controller.Settings.BurningHoldSeconds, Is.EqualTo(Pp03_VinetaDanoControllerSettings.DefaultBurningHoldSeconds));
            Assert.That(_log.Warnings.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            var controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.GreaterThan(0));

            controller.Dispose();
            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new Pp03_VinetaDanoScenario();
            scenario.Begin(NewScenarioContext());

            Assert.That(scenario.LastCueSeconds, Is.LessThan(6f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueSeconds(0), Is.EqualTo(0.5f));
            Assert.That(scenario.CueSeconds(1), Is.EqualTo(1.5f));
        }

        [Test]
        public void Scenario_EndToEnd_ProducesTheTimelineOfTheFicha()
        {
            using var vitals = new VitalsModel(_domain, VitalsSettings.CreateDefault());
            using var controller = NewController();
            var spy = new Collector(_cues);
            var scenario = new Pp03_VinetaDanoScenario();
            scenario.Begin(NewScenarioContext());

            var timeline = new List<(float time, DamageVignetteCue cue)>();
            const float dt = 1f / 30f;
            for (float t = 0f; t < 5.9f; t += dt)   // la quemadura termina recién al cerrar el loop (5 s + 1 s)
            {
                _clock.Advance(dt);
                scenario.Tick(_clock.Time, dt);
                controller.Tick(dt);
                while (timeline.Count < spy.Received.Count)
                {
                    timeline.Add((_clock.Time, spy.Received[timeline.Count]));
                }
            }

            Assert.That(timeline.Count, Is.GreaterThanOrEqualTo(4));
            DamageVignetteCue first = timeline[0].cue;
            DamageVignetteCue second = timeline[1].cue;
            Assert.That(timeline[0].time, Is.EqualTo(0.5f).Within(dt + 1e-4f));
            Assert.That(first.Hit01, Is.EqualTo(15f / 40f).Within(1e-4f));
            Assert.That(first.WorldDirection.x, Is.LessThan(-0.9f), "el primero viene de la izquierda (-X)");
            Assert.That(second.WorldDirection.x, Is.GreaterThan(0.9f), "el segundo viene de la derecha (+X)");
            Assert.That(second.Hit01, Is.EqualTo(0.75f).Within(1e-4f));

            DamageVignetteCue third = timeline[2].cue;
            Assert.That(third.LowHealth01, Is.EqualTo(0.5f).Within(1e-4f), "vida 25 %: vida baja 0,5");

            bool burned = false;
            for (int i = 3; i < timeline.Count; i++)
            {
                burned |= timeline[i].time >= 4f && timeline[i].cue.Burning01 > 0.99f;
            }

            Assert.That(burned, Is.True, "desde 4 s hay quemadura");
            Assert.That(controller.IsBurning, Is.True, "el fuego dura hasta el final del loop");
            Assert.That(vitals.Health01Of(new EntityId(1)), Is.EqualTo(0.15f).Within(1e-4f));
            Assert.That(_log.Errors, Is.Empty);
            spy.Dispose();
        }

        // ---------------------------------------------------------------- grafo (sólo con el asset generado, en Unity)

        [Test]
        public void Graph_HasDynamicGlobals_AndNoColorRead()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), GraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + GraphFile + "): este caso corre en Unity tras GenerateOnly.");
            }

            string text = File.ReadAllText(path);
            foreach (string global in new[] { "_VFX_VinetaGolpe", "_VFX_VinetaVidaBaja", "_VFX_VinetaQuemando", "_VFX_VinetaDireccion" })
            {
                StringAssert.Contains(global, text, "falta el global " + global);
            }

            Assert.That(CountNodes(text, "UniversalSampleBufferNode"), Is.EqualTo(0),
                "la feature PP-03 no pide copia de color: el grafo no debe leer URP Sample Buffer");
            Assert.That(CountNodes(text, "SineNode"), Is.GreaterThanOrEqualTo(2), "latido doble con Sine");
            Assert.That(CountNodes(text, "DotProductNode"), Is.GreaterThanOrEqualTo(1));
            Assert.That(CountNodes(text, "NormalizeNode"), Is.GreaterThanOrEqualTo(1));
            StringAssert.Contains("SGS_MascaraRadial", text);
            StringAssert.Contains("SGS_Parpadeo", text);
        }

        // ---------------------------------------------------------------- utilidades

        private Pp03_VinetaDanoController NewController()
        {
            return new Pp03_VinetaDanoController(_domain, _cues, _clock, _log, Pp03_VinetaDanoControllerSettings.CreateDefault());
        }

        private void PublishDamage(EntityKind kind, float amount, float before, float after, DamageKind damage, Vector3 direction)
        {
            _domain.Publish(new DamageApplied(new EntityId(1), kind, amount, before, after, damage, Vector3.zero, direction));
        }

        private void Step(float seconds, Pp03_VinetaDanoController controller)
        {
            _clock.Advance(seconds);
            controller.Tick(seconds);
        }

        private ScenarioContext NewScenarioContext()
        {
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(15),
                new FakeAnchors(), new FakeWorld(), 6f);
        }

        private static int CountNodes(string text, string nodeClass)
        {
            return Regex.Matches(text, "\"m_Type\"\\s*:\\s*\"[^\"]*\\." + nodeClass + "\"").Count;
        }

        private sealed class Collector : IDisposable
        {
            private readonly ISubscription _subscription;

            public Collector(ICueBus bus)
            {
                _subscription = bus.Subscribe<DamageVignetteCue>(OnCue);
            }

            public List<DamageVignetteCue> Received { get; } = new List<DamageVignetteCue>();

            public DamageVignetteCue Last => Received[Received.Count - 1];

            public void Dispose()
            {
                _subscription.Dispose();
            }

            private void OnCue(in DamageVignetteCue cue)
            {
                Received.Add(cue);
            }
        }

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName) => new Vector3(0f, 1.7f, -7f);

            public bool Has(string anchorName) => true;
        }

        private sealed class FakeWorld : IMockWorld
        {
            private int _next;

            public EntityId AddEntity(EntityKind kind, string anchorName, float radius) => new EntityId(++_next);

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
                _next = 0;
            }
        }
    }
}
