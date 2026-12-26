// VFXFinal · A2 · contrato v1
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-EL-03 (disolución del soldado caído): controller, curvas de la vista y escenario con los modelos reales, sin
    /// Unity (corren en VfxTestRunner).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl03_DisolucionTests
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

        [TestCase(SoldierState.Alive)]
        [TestCase(SoldierState.Hit)]
        [TestCase(SoldierState.Falling)]
        [TestCase(SoldierState.Dead)]
        [TestCase(SoldierState.Gone)]
        public void Controller_OnlyOnDissolvingState(SoldierState state)
        {
            var received = new List<DissolveCue>();
            using var controller = NewController(ShEl03_DisolucionControllerSettings.CreateDefault());
            using ISubscription sub = _cues.Subscribe<DissolveCue>((in DissolveCue c) => received.Add(c));

            _domain.Publish(new SoldierStateChanged(new EntityId(3), state, 2f, Vector3.zero, Vector3.forward, DamageKind.Bullet));
            Assert.That(received, Is.Empty, state + " no disuelve");

            _domain.Publish(new SoldierStateChanged(new EntityId(3), SoldierState.Dissolving, 2.5f, Vector3.zero, Vector3.forward, DamageKind.Bullet));
            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].Target, Is.EqualTo(new EntityId(3)));
            Assert.That(received[0].DurationSeconds, Is.EqualTo(2.5f), "duración = segundos del estado");
            Assert.That(received[0].Reverse, Is.False);
        }

        [Test]
        public void Controller_DirectionUpByDefault_OrHorizontalDeathDirection()
        {
            Assert.That(ShEl03_DisolucionController.DirectionFor(new Vector3(1f, -1f, 0f), false), Is.EqualTo(Vector3.up));
            Vector3 dir = ShEl03_DisolucionController.DirectionFor(new Vector3(3f, -2f, 4f), true);
            Assert.That(dir.y, Is.EqualTo(0f));
            Assert.That(dir.magnitude, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(dir.x, Is.EqualTo(0.6f).Within(1e-5f));
            Assert.That(ShEl03_DisolucionController.DirectionFor(Vector3.down, true), Is.EqualTo(Vector3.up), "vertical pura: arriba");
            Assert.That(ShEl03_DisolucionController.DirectionFor(Vector3.zero, true), Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Controller_UsesDeathDirectionWhenAsked()
        {
            var settings = ShEl03_DisolucionControllerSettings.CreateDefault();
            settings.UseDeathDirection = true;
            var received = new List<DissolveCue>();
            using var controller = NewController(settings);
            using ISubscription sub = _cues.Subscribe<DissolveCue>((in DissolveCue c) => received.Add(c));

            _domain.Publish(new SoldierStateChanged(new EntityId(4), SoldierState.Dissolving, 3f, Vector3.zero, new Vector3(0f, 0f, 2f), DamageKind.Bullet));
            Assert.That(received[0].Direction, Is.EqualTo(Vector3.forward));
        }

        [Test]
        public void Controller_ZeroSeconds_UsesFallback_AndIgnoresNone()
        {
            var settings = ShEl03_DisolucionControllerSettings.CreateDefault();
            settings.FallbackSeconds = 0f;   // inválido: vuelve al defecto
            var received = new List<DissolveCue>();
            using var controller = NewController(settings);
            using ISubscription sub = _cues.Subscribe<DissolveCue>((in DissolveCue c) => received.Add(c));

            Assert.That(controller.Settings.FallbackSeconds, Is.EqualTo(ShEl03_DisolucionControllerSettings.DefaultFallbackSeconds));
            _domain.Publish(new SoldierStateChanged(EntityId.None, SoldierState.Dissolving, 3f, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            Assert.That(received, Is.Empty);
            _domain.Publish(new SoldierStateChanged(new EntityId(2), SoldierState.Dissolving, 0f, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            Assert.That(received[0].DurationSeconds, Is.EqualTo(ShEl03_DisolucionControllerSettings.DefaultFallbackSeconds));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            var received = new List<DissolveCue>();
            var controller = NewController(ShEl03_DisolucionControllerSettings.CreateDefault());
            using ISubscription sub = _cues.Subscribe<DissolveCue>((in DissolveCue c) => received.Add(c));
            controller.Dispose();
            _domain.Publish(new SoldierStateChanged(new EntityId(2), SoldierState.Dissolving, 3f, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            Assert.That(received, Is.Empty);
        }

        // ---------------------------------------------------------------- curvas de la vista

        [Test]
        public void View_ProgressEasesAndClamps()
        {
            Assert.That(ShEl03_DisolucionCurves.Progress01(-1f, 3f, 1.4f), Is.EqualTo(0f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(0f, 3f, 1.4f), Is.EqualTo(0f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(1.5f, 3f, 1.4f), Is.EqualTo(Mathf.Pow(0.5f, 1.4f)).Within(1e-5f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(1.5f, 3f, 1f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(3f, 3f, 1.4f), Is.EqualTo(1f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(9f, 3f, 1.4f), Is.EqualTo(1f));
            Assert.That(ShEl03_DisolucionCurves.Progress01(0f, 0f, 1.4f), Is.EqualTo(1f), "sin duración: terminado");
            float previous = 0f;
            for (int i = 1; i <= 30; i++)
            {
                float p = ShEl03_DisolucionCurves.Progress01(i * 0.1f, 3f, 1.4f);
                Assert.That(p, Is.GreaterThanOrEqualTo(previous), "monótona");
                previous = p;
            }
        }

        [Test]
        public void View_ReverseRematerializes()
        {
            Assert.That(ShEl03_DisolucionCurves.Dissolve01(0f, true), Is.EqualTo(1f));
            Assert.That(ShEl03_DisolucionCurves.Dissolve01(1f, true), Is.EqualTo(0f));
            Assert.That(ShEl03_DisolucionCurves.Dissolve01(0.25f, false), Is.EqualTo(0.25f));
        }

        [Test]
        public void View_ShadowsOffFromThreshold_RenderersOffAtOne()
        {
            Assert.That(ShEl03_DisolucionCurves.CastsShadows(0.89f, 0.9f), Is.True);
            Assert.That(ShEl03_DisolucionCurves.CastsShadows(0.9f, 0.9f), Is.False);
            Assert.That(ShEl03_DisolucionCurves.Visible(0.999f), Is.True);
            Assert.That(ShEl03_DisolucionCurves.Visible(1f), Is.False);
        }

        // ---------------------------------------------------------------- escenario

        [Test]
        public void Scenario_FitsInLoop()
        {
            using var harness = ForShEl03();
            var scenario = new ShEl03_DisolucionScenario();
            harness.Begin(scenario, 6f);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(6f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(ShEl03_DisolucionScenario.DissolveStartsAt, Is.EqualTo(2.2f).Within(1e-5f));
        }

        [Test]
        public void Scenario_DissolvesFrom2_2To5_2_WithStationLifecycle()
        {
            using var harness = ForShEl03();
            SoldierLifecycleSettings life = SoldierLifecycleSettings.CreateDefault();
            life.FallSeconds = ShEl03_DisolucionScenario.FallSeconds;
            life.BleedSeconds = ShEl03_DisolucionScenario.BleedSeconds;
            life.DissolveSeconds = ShEl03_DisolucionScenario.DissolveSeconds;
            harness.Install(h => new VitalsModel(h.Domain, VitalsSettings.CreateDefault()));
            harness.Install(h => new SoldierLifecycleModel(h.Domain, h.Scheduler, life));
            harness.Install(h => new ShEl03_DisolucionController(h.Domain, h.Cues, h.Clock, h.Log,
                ShEl03_DisolucionControllerSettings.CreateDefault()));
            var cues = new List<(float time, DissolveCue cue)>();
            var gone = new List<(float time, EntityId id)>();
            using ISubscription sub = harness.Cues.Subscribe<DissolveCue>((in DissolveCue c) => cues.Add((harness.Clock.Time, c)));
            using ISubscription subGone = harness.Domain.Subscribe<SoldierStateChanged>((in SoldierStateChanged f) =>
            {
                if (f.State == SoldierState.Gone)
                {
                    gone.Add((harness.Clock.Time, f.Id));
                }
            });

            var scenario = new ShEl03_DisolucionScenario();
            harness.Begin(scenario, 6f);
            harness.RunUntil(scenario, 5.9f);

            Assert.That(cues.Count, Is.EqualTo(3), "una disolución por soldado");
            (float time, DissolveCue cue) center = cues.First(c => c.cue.Target == scenario.Soldier);
            Assert.That(center.time, Is.EqualTo(2.2f).Within(0.05f));
            Assert.That(center.cue.DurationSeconds, Is.EqualTo(3f));
            Assert.That(center.cue.Direction, Is.EqualTo(Vector3.up));
            Assert.That(cues.First(c => c.cue.Target == scenario.LeftSoldier).time, Is.EqualTo(2.1f).Within(0.05f));
            Assert.That(cues.First(c => c.cue.Target == scenario.RightSoldier).time, Is.EqualTo(2.3f).Within(0.05f));
            Assert.That(gone.Count, Is.EqualTo(3), "los tres se retiran antes del reinicio");
            Assert.That(gone.Max(g => g.time), Is.LessThan(6f));
            Assert.That(harness.Log.Errors, Is.Empty);
        }

        private ShEl03_DisolucionController NewController(ShEl03_DisolucionControllerSettings settings)
        {
            return new ShEl03_DisolucionController(_domain, _cues, _clock, _log, settings);
        }

        /// <summary>Anclas de la estación de SH-EL-03 tal como las arma su builder (tarima: piso a 0,3; cuerpos a z 0,2).</summary>
        internal static A2Harness ForShEl03()
        {
            var anchors = new A2FakeAnchors().Set("Centro", new Vector3(0f, 0.3f, 0f));
            float[] xs = { -0.75f, 0f, 0.75f };
            string[] bodies = { ShEl03_DisolucionScenario.LeftSoldierAnchor, ShEl03_DisolucionScenario.SoldierAnchor, ShEl03_DisolucionScenario.RightSoldierAnchor };
            string[] chests = { ShEl03_DisolucionScenario.LeftChestAnchor, ShEl03_DisolucionScenario.ChestAnchor, ShEl03_DisolucionScenario.RightChestAnchor };
            for (int i = 0; i < 3; i++)
            {
                var chest = new Vector3(xs[i], 1.6f, 0.2f);
                anchors.Set(bodies[i], chest).Set(chests[i], chest + new Vector3(-0.03f, 0.02f, -0.11f));
            }

            var harness = new A2Harness(anchors);
            harness.World.GroundY = 0.3f;
            return harness;
        }
    }

    /// <summary>
    /// SH-EL-03 · grafo generado (necesita Unity y el grafo ya generado por GenerateOnly -vfxOnly SH-EL-03): fuera de
    /// Unity se ignora.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl03_DisolucionGraphTests
    {
        private const string FullPath = "Assets/E_VFX/Final/" + ShEl03_DisolucionGraphs.GraphPath;

        private SgReport _report;

        [OneTimeSetUp]
        public void LoadReport()
        {
            if (!UnityAvailable())
            {
                Assert.Ignore("Necesita Unity (lee el grafo importado).");
            }

            _report = Inspect();
        }

        [Test]
        public void Graph_VertexPositionConnected()
        {
            Assert.That(_report.VertexPositionConnected, Is.True);
        }

        [Test]
        public void Graph_AlphaClipTwoSided()
        {
            StringAssert.Contains("AlphaClip", _report.Target);
            StringAssert.Contains("DosCaras", _report.Target);
        }

        [Test]
        public void Graph_MatchesTheDeclaredChecks()
        {
            Assert.That(_report.Errors, Is.EqualTo(0), string.Join(" | ", _report.ErrorMessages));
            Assert.That(_report.SubGraphs, Is.GreaterThanOrEqualTo(4), "CapaSangre, RuidoFBM, BordeIncandescente, RampaCalor");
            Assert.That(_report.NodeTypes, Has.Member("DotProductNode"), "vectorOps: Yes");
            string[] trig = { "SineNode", "CosineNode", "TangentNode", "Arctangent2Node", "PolarCoordinatesNode" };
            Assert.That(_report.NodeTypes.Intersect(trig), Is.Empty, "trigonometry: No");
            Assert.That(_report.NamingViolations, Is.Empty);
            Assert.That(_report.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(_report.Groups, Is.EqualTo(6));
            Assert.That(_report.PropertyReferences, Is.SupersetOf(new[]
            {
                "_Disolucion", "_DireccionDisolucion", "_CentroDisolucion", "_Quemado", "_PuntoImpacto", "_Escurrido", "_Secado", "_Cantidad",
            }));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SgReport Inspect()
        {
            if (!File.Exists(FullPath))
            {
                Assert.Ignore("Todavía no se generó " + FullPath + ".");
            }

            return Sg.Inspect(FullPath);
        }

        private static bool UnityAvailable()
        {
            try
            {
                return ProbeUnity();
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool ProbeUnity()
        {
            return !string.IsNullOrEmpty(Application.unityVersion);
        }
    }
}
