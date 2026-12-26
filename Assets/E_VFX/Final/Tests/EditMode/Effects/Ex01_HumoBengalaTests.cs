// VFXFinal · A6 · contrato v1
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Controller;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode.Effects
{
    /// <summary>
    /// EX-01 Humo de bengala sin Unity: controller (inicio/fin con posición y color recordados), cálculos puros de la vista
    /// (viento, subida, color de chispa, parpadeo, edad del humo, desagote), capacidades del grafo y la cadena del escenario
    /// con SignalSmokeModel + WindModel + WindCueController. Los que leen los grafos generados se ignoran fuera del Editor.
    /// </summary>
    [TestFixture]
    [Category("Ex01_HumoBengala")]
    public sealed class Ex01_HumoBengalaTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<SignalSmokeCue> _received;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<SignalSmokeCue>();
            _cues.Subscribe<SignalSmokeCue>((in SignalSmokeCue cue) => _received.Add(cue));
        }

        // ---------------------------------------------------------------- controller

        [Test]
        public void Controller_StartedPublishesActiveCue()
        {
            using var controller = NewController();
            var point = new Vector3(-0.9f, 0.3f, 0.4f);

            _domain.Publish(new SignalFlareStarted(7, point, SignalColor.Green, 5f));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].FlareId, Is.EqualTo(7));
            Assert.That(_received[0].Position, Is.EqualTo(point));
            Assert.That(_received[0].Color, Is.EqualTo(SignalColor.Green));
            Assert.That(_received[0].Active, Is.True);
            Assert.That(controller.LitCount, Is.EqualTo(1));
        }

        [Test]
        public void Controller_EndedRepeatsPositionAndColor()
        {
            using var controller = NewController();
            var point = new Vector3(1f, 0.3f, 0f);
            _domain.Publish(new SignalFlareStarted(3, point, SignalColor.Violet, 4f));

            _domain.Publish(new SignalFlareEnded(3));

            Assert.That(_received.Count, Is.EqualTo(2));
            Assert.That(_received[1].FlareId, Is.EqualTo(3));
            Assert.That(_received[1].Active, Is.False);
            Assert.That(_received[1].Position, Is.EqualTo(point), "el fin sólo trae el id: la posición la recuerda el controller");
            Assert.That(_received[1].Color, Is.EqualTo(SignalColor.Violet));
            Assert.That(controller.LitCount, Is.EqualTo(0));
        }

        [Test]
        public void Controller_UnknownOrRepeatedEnd_DoesNotPublish()
        {
            using var controller = NewController();
            _domain.Publish(new SignalFlareEnded(99));
            _domain.Publish(new SignalFlareStarted(1, Vector3.zero, SignalColor.Red, 4f));
            _domain.Publish(new SignalFlareEnded(1));
            _domain.Publish(new SignalFlareEnded(1));

            Assert.That(_received.Count, Is.EqualTo(2));
            Assert.That(controller.PublishedCount, Is.EqualTo(2));
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Controller_TwoFlaresAreIndependent()
        {
            using var controller = NewController();
            _domain.Publish(new SignalFlareStarted(1, new Vector3(-1f, 0f, 0f), SignalColor.Red, 6f));
            _domain.Publish(new SignalFlareStarted(2, new Vector3(1f, 0f, 0f), SignalColor.Green, 5f));
            _domain.Publish(new SignalFlareEnded(1));

            Assert.That(controller.LitCount, Is.EqualTo(1));
            Assert.That(controller.TryGetPosition(2, out Vector3 p), Is.True);
            Assert.That(p.x, Is.EqualTo(1f));
            Assert.That(controller.TryGetPosition(1, out _), Is.False);
            Assert.That(_received[2].Color, Is.EqualTo(SignalColor.Red));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            int before = _domain.SubscriptionCount;
            var controller = NewController();
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before + 2));

            controller.Dispose();

            Assert.That(_domain.SubscriptionCount, Is.EqualTo(before));
        }

        // ---------------------------------------------------------------- cálculos de la vista

        [Test]
        public void Colors_FourDistinctWithoutHdr()
        {
            Color[] colors = Ex01_HumoBengalaViewConfigColors();
            Assert.That(colors.Length, Is.EqualTo(Enum.GetValues(typeof(SignalColor)).Length));
            for (int i = 0; i < colors.Length; i++)
            {
                Assert.That(Mathf.Max(colors[i].r, Mathf.Max(colors[i].g, colors[i].b)), Is.LessThanOrEqualTo(1.2f), "sin bloom: <= 1,2");
                Assert.That(colors[i].a, Is.InRange(0.5f, 1f));
                for (int j = i + 1; j < colors.Length; j++)
                {
                    float d = Mathf.Abs(colors[i].r - colors[j].r) + Mathf.Abs(colors[i].g - colors[j].g) + Mathf.Abs(colors[i].b - colors[j].b);
                    Assert.That(d, Is.GreaterThan(0.3f), "colores " + i + " y " + j + " distinguibles");
                }
            }

            Assert.That(colors[(int)SignalColor.Red].r, Is.GreaterThan(colors[(int)SignalColor.Red].g), "rojo");
            Assert.That(colors[(int)SignalColor.Green].g, Is.GreaterThan(colors[(int)SignalColor.Green].r), "verde");
        }

        [Test]
        public void SparkColor_MovesTowardWhite()
        {
            var red = new Color(0.88f, 0.12f, 0.1f, 0.9f);

            Color none = Ex01_HumoBengalaMath.SparkColor(red, 0f);
            Color half = Ex01_HumoBengalaMath.SparkColor(red, 0.5f);
            Color full = Ex01_HumoBengalaMath.SparkColor(red, 3f);

            Assert.That(none.r, Is.EqualTo(0.88f).Within(1e-5f));
            Assert.That(none.a, Is.EqualTo(1f));
            Assert.That(half.g, Is.EqualTo(0.56f).Within(1e-5f));
            Assert.That(full.r, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(full.b, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Wind_ScalesWithStrengthAndGust()
        {
            Vector3 calm = Ex01_HumoBengalaMath.WindVector(Vector3.right, 0f, 0f, 4f);
            Vector3 half = Ex01_HumoBengalaMath.WindVector(new Vector3(2f, 0f, 0f), 0.5f, 0f, 4f);
            Vector3 gust = Ex01_HumoBengalaMath.WindVector(Vector3.right, 1f, 1f, 4f);
            Vector3 none = Ex01_HumoBengalaMath.WindVector(Vector3.zero, 1f, 0f, 4f);
            Vector3 nan = Ex01_HumoBengalaMath.WindVector(new Vector3(float.NaN, 0f, 0f), 1f, 0f, 4f);

            Assert.That(calm, Is.EqualTo(Vector3.zero));
            Assert.That(half.x, Is.EqualTo(2f).Within(1e-5f));
            Assert.That(gust.x, Is.EqualTo(6f).Within(1e-5f));
            Assert.That(none, Is.EqualTo(Vector3.zero));
            Assert.That(nan, Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void SmokeForce_AddsTheRiseToTheWind()
        {
            Assert.That(Ex01_HumoBengalaMath.SmokeForce(new Vector3(1.2f, 0f, 0.3f), 1.6f), Is.EqualTo(new Vector3(1.2f, 1.6f, 0.3f)));
            Assert.That(Ex01_HumoBengalaMath.SmokeForce(Vector3.zero, -3f), Is.EqualTo(Vector3.zero), "subida negativa -> 0");
        }

        [Test]
        public void Flicker_StaysInRangeAndDiffersPerFlare()
        {
            float min = 2f;
            float max = -1f;
            float diff = 0f;
            for (int i = 0; i < 600; i++)
            {
                float t = i / 60f;
                float a = Ex01_HumoBengalaMath.Flicker(t, 1, 0.35f, 9f);
                float b = Ex01_HumoBengalaMath.Flicker(t, 2, 0.35f, 9f);
                min = Mathf.Min(min, a);
                max = Mathf.Max(max, a);
                diff += Mathf.Abs(a - b);
            }

            Assert.That(min, Is.GreaterThanOrEqualTo(0.65f - 1e-4f));
            Assert.That(max, Is.LessThanOrEqualTo(1f + 1e-4f));
            Assert.That(max - min, Is.GreaterThan(0.15f), "parpadea de verdad");
            Assert.That(diff / 600f, Is.GreaterThan(0.02f), "dos bengalas no parpadean igual");
            Assert.That(Ex01_HumoBengalaMath.Flicker(1.3f, 1, 0f, 9f), Is.EqualTo(1f), "sin parpadeo -> 1");
        }

        [Test]
        public void SmokeAge_RisesToOneAfterStop()
        {
            Assert.That(Ex01_HumoBengalaMath.SmokeAge(false, 5f, 0.2f, 7f), Is.EqualTo(0.2f).Within(1e-6f));
            Assert.That(Ex01_HumoBengalaMath.SmokeAge(true, 0f, 0.2f, 7f), Is.EqualTo(0.2f).Within(1e-6f));
            Assert.That(Ex01_HumoBengalaMath.SmokeAge(true, 3.5f, 0.2f, 7f), Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(Ex01_HumoBengalaMath.SmokeAge(true, 30f, 0.2f, 7f), Is.EqualTo(1f));
            Assert.That(Ex01_HumoBengalaMath.SmokeAge(true, 3.5f, 0.2f, 0f), Is.EqualTo(0.6f).Within(1e-5f), "vida inválida -> 7 s");
        }

        [Test]
        public void DrainSeconds_CoversTheLongestSmoke()
        {
            Assert.That(Ex01_HumoBengalaMath.DrainSeconds(7f), Is.EqualTo(7.5f).Within(1e-6f));
            Assert.That(Ex01_HumoBengalaMath.DrainSeconds(-1f), Is.EqualTo(7.5f).Within(1e-6f));
        }

        [Test]
        public void Capacity_SmokeAndSparksFitTheGraph()
        {
            // Humo: 30/s x densidad máxima 2 x vida máxima 7 s; chispas: 60/s x 0,5 s.
            Assert.That(30f * 2f * 7f, Is.LessThanOrEqualTo(Ex01_HumoBengalaGraphs.SmokeCapacity));
            Assert.That(60f * 0.5f, Is.LessThanOrEqualTo(Ex01_HumoBengalaGraphs.SparkCapacity));
            Assert.That(Ex01_HumoBengalaGraphs.GlowCapacity, Is.GreaterThanOrEqualTo(1));
        }

        [Test]
        public void Emitter_EventGoesOnTheSecondUpdate()
        {
            // Lección VFX en PlayMode: activar, esperar un cuadro, recién ahí SendEvent.
            Assert.That(SignalSmokeEmitterView.EventDelayUpdates, Is.GreaterThanOrEqualTo(2));
            Assert.That(SignalSmokeEmitterView.GlowFadeSeconds, Is.LessThan(Ex01_HumoBengalaMath.DrainSeconds(7f)));
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            var scenario = new Ex01_HumoBengalaScenario();
            scenario.Begin(new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(24), Anchors(), null, 10f));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.EqualTo(Ex01_HumoBengalaScenario.WindSeconds).Within(1e-5f));
            Assert.That(Ex01_HumoBengalaScenario.RedSeconds + Ex01_HumoBengalaScenario.RedDuration, Is.LessThan(10f));
            Assert.That(Ex01_HumoBengalaScenario.GreenSeconds + Ex01_HumoBengalaScenario.GreenDuration, Is.LessThan(10f));
        }

        [Test]
        public void Chain_TwoFlaresAndWindAcrossTheLoop()
        {
            using var rig = new ModelTestRig(24);
            var cues = new CueBus(rig.Log);
            var smoke = new List<SignalSmokeCue>();
            var times = new List<float>();
            var wind = new List<WindCue>();
            var windTimes = new List<float>();
            cues.Subscribe<SignalSmokeCue>((in SignalSmokeCue cue) =>
            {
                smoke.Add(cue);
                times.Add(rig.Clock.Time);
            });
            cues.Subscribe<WindCue>((in WindCue cue) =>
            {
                wind.Add(cue);
                windTimes.Add(rig.Clock.Time);
            });

            rig.Own(new SignalSmokeModel(rig.Bus, rig.Scheduler, SignalSmokeSettings.CreateDefault()));
            rig.Own(new WindModel(rig.Bus, rig.Clock, rig.Random, WindSettings.CreateDefault()));
            rig.Own(new Ex01_HumoBengalaController(rig.Bus, cues, rig.Clock, rig.Log));
            rig.Own(new WindCueController(rig.Bus, cues, rig.Clock, rig.Log, WindCueControllerSettings.CreateDefault()));

            var scenario = new Ex01_HumoBengalaScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, Anchors(), null, 10f));
            const float dt = 1f / 60f;
            int litAtCapture = -1;
            int lit = 0;
            int seen = 0;
            while (rig.Clock.Time < 10f - 1e-4f)
            {
                rig.Step(dt);
                scenario.Tick(rig.Clock.Time, dt);
                for (; seen < smoke.Count; seen++)
                {
                    lit += smoke[seen].Active ? 1 : -1;
                }

                if (litAtCapture < 0 && rig.Clock.Time >= 4.5f)
                {
                    litAtCapture = lit;
                }
            }

            Assert.That(smoke.Count, Is.EqualTo(4), "dos encendidas y dos apagadas");
            Assert.That(smoke[0].Active && smoke[0].Color == SignalColor.Red, Is.True);
            Assert.That(times[0], Is.EqualTo(0.5f).Within(0.02f));
            Assert.That(smoke[0].Position, Is.EqualTo(FlareA));
            Assert.That(smoke[1].Active && smoke[1].Color == SignalColor.Green, Is.True);
            Assert.That(times[1], Is.EqualTo(3f).Within(0.02f));
            Assert.That(smoke[1].Position, Is.EqualTo(FlareB));
            Assert.That(smoke[2].Active, Is.False);
            Assert.That(smoke[2].FlareId, Is.EqualTo(smoke[0].FlareId));
            Assert.That(times[2], Is.EqualTo(6.5f).Within(0.03f));
            Assert.That(smoke[3].Active, Is.False);
            Assert.That(smoke[3].FlareId, Is.EqualTo(smoke[1].FlareId));
            Assert.That(times[3], Is.EqualTo(8f).Within(0.03f));
            Assert.That(litAtCapture, Is.EqualTo(2), "a los 4,5 s (captura) las dos columnas están encendidas");

            Assert.That(wind.Count, Is.GreaterThan(1));
            Assert.That(wind[0].Strength01, Is.EqualTo(0f).Within(1e-4f), "calma hasta los 5 s");
            WindCue last = wind[wind.Count - 1];
            Assert.That(windTimes[windTimes.Count - 1], Is.GreaterThan(Ex01_HumoBengalaScenario.WindSeconds));
            Assert.That(last.Strength01, Is.InRange(0.15f, 0.5f), "3 m/s (más ráfaga) sobre 10 m/s");
            Vector3 expected = Ex01_HumoBengalaScenario.WindDirection.normalized;
            Assert.That(Vector3.Dot(last.Direction, expected), Is.GreaterThan(0.99f));
            Assert.That(rig.Log.Errors, Is.Empty);
        }

        [Test]
        public void Chain_InteractionAddsAFlareBetweenTheTwo()
        {
            using var rig = new ModelTestRig(24);
            var cues = new CueBus(rig.Log);
            var smoke = new List<SignalSmokeCue>();
            cues.Subscribe<SignalSmokeCue>((in SignalSmokeCue cue) => smoke.Add(cue));
            rig.Own(new SignalSmokeModel(rig.Bus, rig.Scheduler, SignalSmokeSettings.CreateDefault()));
            rig.Own(new Ex01_HumoBengalaController(rig.Bus, cues, rig.Clock, rig.Log));

            var scenario = new Ex01_HumoBengalaScenario();
            scenario.Begin(new ScenarioContext(rig.Bus, rig.Clock, rig.Scheduler, rig.Random, Anchors(), null, 10f));
            scenario.TriggerInteraction();
            scenario.TriggerInteraction();

            Assert.That(smoke.Count, Is.EqualTo(2));
            Assert.That(smoke[0].Color, Is.EqualTo(SignalColor.Yellow));
            Assert.That(smoke[1].Color, Is.EqualTo(SignalColor.Violet));
            Assert.That(smoke[0].Position, Is.EqualTo((FlareA + FlareB) * 0.5f));
        }

        // ---------------------------------------------------------------- grafos (sólo en Unity)

        [Test]
        [Category("Unity")]
        public void Graph_HasThreeSystemsInGroups()
        {
            RequireUnity();
            UnityChecks.HasThreeSystems();
        }

        [Test]
        [Category("Unity")]
        public void Graph_OutputsUseShaderGraphs()
        {
            RequireUnity();
            UnityChecks.OutputsUseShaderGraphs();
        }

        [Test]
        [Category("Unity")]
        public void GlowShader_HasVectorOpsAndNoTrigonometry()
        {
            RequireUnity();
            UnityChecks.GlowShader();
        }

        // ---------------------------------------------------------------- ayudas

        private static readonly Vector3 FlareA = new Vector3(-0.9f, 0.3f, 0.4f);
        private static readonly Vector3 FlareB = new Vector3(1f, 0.3f, 0f);

        private Ex01_HumoBengalaController NewController()
        {
            return new Ex01_HumoBengalaController(_domain, _cues, _clock, _log);
        }

        private static Color[] Ex01_HumoBengalaViewConfigColors()
        {
            return DaVinci.VFXFinal.Config.View.Ex01_HumoBengalaViewConfig.DefaultColors();
        }

        private static FakeAnchors Anchors()
        {
            var anchors = new FakeAnchors();
            anchors.Set(Ex01_HumoBengalaScenario.FlareA, FlareA);
            anchors.Set(Ex01_HumoBengalaScenario.FlareB, FlareB);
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
            private const string VfxPath = "Assets/E_VFX/Final/VFXGraphs/EX-01_HumoBengala.vfx";
            private const string GlowPath = "Assets/E_VFX/Final/Shaders/EX-01_Resplandor.shadergraph";

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void Probe()
            {
                if (string.IsNullOrEmpty(Application.dataPath))
                {
                    throw new InvalidOperationException("sin dataPath");
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void HasThreeSystems()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.Systems, Is.EqualTo(3));
                Assert.That(report.Groups, Is.EqualTo(3));
                Assert.That(report.StickyNotes, Is.EqualTo(3));
                CollectionAssert.Contains(report.Events, SignalSmokeEmitterView.IgniteEvent);
                CollectionAssert.Contains(report.ExposedProperties, SignalSmokeEmitterView.SmokeColorProperty);
                CollectionAssert.Contains(report.ExposedProperties, SignalSmokeEmitterView.DensityProperty);
                CollectionAssert.Contains(report.ExposedProperties, SignalSmokeEmitterView.WindProperty);
                CollectionAssert.Contains(report.ExposedProperties, SignalSmokeEmitterView.TopHeightProperty);
                Assert.That(report.NamingViolations, Is.Empty);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void OutputsUseShaderGraphs()
            {
                VfxReport report = Vfx.Inspect(VfxPath);
                Assert.That(report.OutputsShaderGraphs.Length, Is.EqualTo(3));
                string all = string.Join(";", report.OutputsShaderGraphs);
                StringAssert.Contains("VFX_Humo.shadergraph", all);
                StringAssert.Contains("VFX_Chispa.shadergraph", all);
                StringAssert.Contains("EX-01_Resplandor.shadergraph", all);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public static void GlowShader()
            {
                SgReport report = Sg.Inspect(GlowPath);
                Assert.That(report.Errors, Is.EqualTo(0), string.Join(" | ", report.ErrorMessages));
                Assert.That(report.SupportsVfx, Is.True);
                CollectionAssert.Contains(report.NodeTypes, "NormalizeNode");
                CollectionAssert.Contains(report.NodeTypes, "DotProductNode");
                CollectionAssert.Contains(report.NodeTypes, "LengthNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "SineNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "CosineNode");
                CollectionAssert.DoesNotContain(report.NodeTypes, "PolarCoordinatesNode");
                Assert.That(report.NonCursadaNodesWithoutNote, Is.Empty);
                Assert.That(report.NamingViolations, Is.Empty);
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
    }
}
