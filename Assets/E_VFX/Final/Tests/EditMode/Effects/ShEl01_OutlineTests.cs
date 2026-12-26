// VFXFinal · A8 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// SH-EL-01 sin Unity: controller (hecho -> cue, sin repetidos), cadena OutlineModel -> controller, presupuesto del
    /// rig (prioridad y después distancia, tope 24: OUT-7), estilo (pulso apagado = 1: OUT-9; paleta: OUT-5), costo
    /// cero en reposo (OUT-8, decisión pura de la feature) y el escenario (cabe en el loop, la muerte apaga el contorno).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl01_OutlineTests
    {
        private ListLog _log;
        private DomainBus _domain;
        private CueBus _cues;
        private ManualClock _clock;
        private List<OutlineStateCue> _received;
        private ISubscription _subscription;

        [SetUp]
        public void SetUp()
        {
            _log = new ListLog();
            _domain = new DomainBus(_log);
            _cues = new CueBus(_log);
            _clock = new ManualClock();
            _received = new List<OutlineStateCue>();
            _subscription = _cues.Subscribe<OutlineStateCue>(OnCue);
        }

        [TearDown]
        public void TearDown()
        {
            _subscription.Dispose();
        }

        // ------------------------------------------------------------------ controller

        [Test]
        public void Controller_ForwardsStateChangedAsCue()
        {
            using var controller = NewController();
            var id = new EntityId(7);

            _domain.Publish(new OutlineStateChanged(id, OutlineCategory.Enemy, true, 0f));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Target, Is.EqualTo(id));
            Assert.That(_received[0].Category, Is.EqualTo(OutlineCategory.Enemy));
            Assert.That(_received[0].Enabled, Is.True);
            Assert.That(_received[0].Boost01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_SkipsIdenticalStates_AndTinyBoostChanges()
        {
            using var controller = NewController();
            var id = new EntityId(3);

            _domain.Publish(new OutlineStateChanged(id, OutlineCategory.Weapon, true, 0f));
            _domain.Publish(new OutlineStateChanged(id, OutlineCategory.Weapon, true, 0f));
            _domain.Publish(new OutlineStateChanged(id, OutlineCategory.Weapon, true, 0.005f));
            _domain.Publish(new OutlineStateChanged(id, OutlineCategory.Weapon, true, 1f));

            Assert.That(_received.Count, Is.EqualTo(2), "repetido y cambio menor a 0,01 no se publican");
            Assert.That(_received[1].Boost01, Is.EqualTo(1f));
            Assert.That(controller.PublishedCount, Is.EqualTo(2));
        }

        [Test]
        public void Controller_DisabledState_HasNoBoost_AndIgnoresNoneId()
        {
            using var controller = NewController();

            _domain.Publish(new OutlineStateChanged(EntityId.None, OutlineCategory.Enemy, true, 0f));
            _domain.Publish(new OutlineStateChanged(new EntityId(2), OutlineCategory.Enemy, false, 1f));

            Assert.That(_received.Count, Is.EqualTo(1));
            Assert.That(_received[0].Enabled, Is.False);
            Assert.That(_received[0].Boost01, Is.EqualTo(0f));
        }

        [Test]
        public void Controller_Dispose_ReleasesSubscriptions()
        {
            var controller = NewController();
            controller.Dispose();
            controller.Dispose();

            _domain.Publish(new OutlineStateChanged(new EntityId(1), OutlineCategory.Ally, true, 0f));

            Assert.That(_received, Is.Empty);
            Assert.That(_domain.SubscriptionCount, Is.EqualTo(0));
        }

        [Test]
        public void ModelAndController_RegisterHighlightAndDeath_ProduceCuesInOrder()
        {
            using var model = new OutlineModel(_domain, OutlineSettings.CreateDefault());
            using var vitals = new VitalsModel(_domain, VitalsSettings.CreateDefault());
            using var controller = NewController();
            var enemy = new EntityId(5);
            _domain.Publish(new EntitySpawned(enemy, EntityKind.Enemy, 100f, Vector3.zero));

            _domain.Publish(new OutlineTargetRegistered(enemy, OutlineCategory.Enemy, 5));
            _domain.Publish(new OutlineHighlightRequested(enemy, true));
            _domain.Publish(new DamageRequested(enemy, 500f, DamageKind.Bullet, Vector3.zero, Vector3.forward, Vector3.zero, EntityId.None));

            Assert.That(_received.Count, Is.EqualTo(3));
            Assert.That(_received[0].Enabled && _received[0].Boost01 == 0f, Is.True, "alta habilitada sin realce");
            Assert.That(_received[1].Boost01, Is.EqualTo(1f), "realce");
            Assert.That(_received[2].Enabled, Is.False, "al morir se apaga");
        }

        // ------------------------------------------------------------------ presupuesto del rig

        [Test]
        public void Rig_BudgetByPriorityThenDistance()
        {
            int[] priorities = { 1, 5, 5, 3, 6, 2 };
            float[] distances = { 2f, 9f, 4f, 1f, 30f, 3f };
            var selected = new bool[6];
            var order = new int[6];

            int taken = OutlineBudget.Select(priorities, distances, 6, 3, 60f, selected, order);

            Assert.That(taken, Is.EqualTo(3));
            Assert.That(selected, Is.EqualTo(new[] { false, true, true, false, true, false }),
                "gana la categoría 6, después las dos de categoría 5 (la más cercana primero)");
            Assert.That(order[0], Is.EqualTo(4));
            Assert.That(order[1], Is.EqualTo(2));
            Assert.That(order[2], Is.EqualTo(1));
        }

        [Test]
        public void Rig_Budget_FortyTargets_DrawsExactlyTwentyFour()
        {
            const int count = 40;
            var priorities = new int[count];
            var distances = new float[count];
            for (int i = 0; i < count; i++)
            {
                priorities[i] = 1 + i % 6;
                distances[i] = 5f + i;
            }

            var selected = new bool[count];
            var order = new int[count];
            OutlineStyleConfig style = OutlineStyleConfig.CreateDefault();

            int taken = OutlineBudget.Select(priorities, distances, count, style.MaxTargets, style.MaxDistanceMeters, selected, order);

            Assert.That(taken, Is.EqualTo(24));
            int marked = 0;
            for (int i = 0; i < count; i++)
            {
                marked += selected[i] ? 1 : 0;
            }

            Assert.That(marked, Is.EqualTo(24));
        }

        [Test]
        public void Rig_Budget_SkipsBeyondMaxDistance_AndEmptyInput()
        {
            int[] priorities = { 6, 1 };
            float[] distances = { 61f, 10f };
            var selected = new bool[2];
            var order = new int[2];

            Assert.That(OutlineBudget.Select(priorities, distances, 2, 24, 60f, selected, order), Is.EqualTo(1));
            Assert.That(selected[0], Is.False);
            Assert.That(selected[1], Is.True);
            Assert.That(OutlineBudget.Select(priorities, distances, 0, 24, 60f, selected, order), Is.EqualTo(0));
        }

        // ------------------------------------------------------------------ estilo y datos del cuadro

        [Test]
        public void Style_PulseOff_IsExactlyOne()
        {
            OutlineStyleConfig style = OutlineStyleConfig.CreateDefault();
            style.PulseAmplitude = 0f;

            for (int i = 0; i < 120; i++)
            {
                Assert.That(style.PulseAt(i / 60f), Is.EqualTo(1f));
            }
        }

        [Test]
        public void Style_DefaultPulse_FollowsFormula()
        {
            OutlineStyleConfig style = OutlineStyleConfig.CreateDefault();

            Assert.That(style.PulseAt(0f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(style.PulseAt(0.3125f), Is.EqualTo(1.15f).Within(1e-4f), "cuarto de período a 0,8 Hz");
            Assert.That(style.PulseAt(0.9375f), Is.EqualTo(0.85f).Within(1e-4f));
        }

        [Test]
        public void Style_HighlightBoost_ScalesThickness()
        {
            OutlineStyleConfig style = OutlineStyleConfig.CreateDefault();

            Assert.That(style.ThicknessFor(0f), Is.EqualTo(3f).Within(1e-5f));
            Assert.That(style.ThicknessFor(1f), Is.EqualTo(4.5f).Within(1e-5f));
            Assert.That(style.ThicknessFor(0.5f), Is.EqualTo(3.75f).Within(1e-5f));
        }

        [Test]
        public void FrameData_UsesPlanValuesAndPalette()
        {
            OutlineStyleConfig style = OutlineStyleConfig.CreateDefault();

            OutlineFrameData data = ShEl01_OutlineView.BuildFrameData(in style, 1.1f, 0f);

            Assert.That(data.ThicknessPx, Is.EqualTo(3f));
            Assert.That(data.EdgeSoftnessPx, Is.EqualTo(1f));
            Assert.That(data.HiddenFillAlpha, Is.EqualTo(0.28f).Within(1e-6f));
            Assert.That(data.VisibleFillAlpha, Is.EqualTo(0.06f).Within(1e-6f));
            Assert.That(data.Pulse, Is.EqualTo(1.1f).Within(1e-6f));
            Assert.That(data.FadeStartMeters, Is.EqualTo(35f));
            Assert.That(data.FadeEndMeters, Is.EqualTo(60f));
            Assert.That(data.MaskMaxHeight, Is.EqualTo(1080));
            for (int k = 1; k <= 6; k++)
            {
                Assert.That(data.CategoryColor(k), Is.EqualTo(OutlineFrameData.DefaultCategoryColor(k)), "categoría " + k);
            }

            OutlineFrameData sanitized = data.Sanitized();
            Assert.That(sanitized.ThicknessPx, Is.EqualTo(data.ThicknessPx));
            Assert.That(sanitized.Pulse, Is.EqualTo(data.Pulse));
        }

        [Test]
        public void Feature_NoPassesWhenIdle()
        {
            Assert.That(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, true, 0, true), Is.False, "0 objetivos: 0 pasadas");
            Assert.That(SilhouetteOutlineFeature.ShouldEnqueue(CameraType.Game, true, 6, true), Is.True);
        }

        [Test]
        public void Categories_MapToRenderingLayerBits8To13()
        {
            for (int k = 1; k <= 6; k++)
            {
                Assert.That(OutlineCameraSettings.LayerMaskOf((int)(OutlineCategory)k), Is.EqualTo(1u << (7 + k)));
            }
        }

        [Test]
        public void PanelProgress_IsSmoothAndClamped()
        {
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(0f, 1.3f, 2f), Is.EqualTo(0f));
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(1.3f, 1.3f, 2f), Is.EqualTo(0f));
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(1.65f, 1.3f, 2f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(2f, 1.3f, 2f), Is.EqualTo(1f));
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(7f, 1.3f, 2f), Is.EqualTo(1f));
            Assert.That(ShEl01_OutlineViewConfig.SmoothProgress(1f, 2f, 2f), Is.EqualTo(0f), "tramo vacío: escalón");
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_FitsInLoop_AndDeclaresTimeline()
        {
            var scenario = new ShEl01_OutlineScenario();
            var world = new FakeWorld();
            scenario.Begin(NewScenarioContext(world));

            Assert.That(scenario.LastCueSeconds, Is.LessThan(8f));
            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.CueCount, Is.EqualTo(4));
            Assert.That(scenario.CueSeconds(0), Is.EqualTo(ShEl01_OutlineScenario.RegisterAt));
            Assert.That(world.Added, Is.EqualTo(6));
        }

        [Test]
        public void Scenario_WithModels_RegistersSix_HighlightsWeapon_KillsEnemy()
        {
            using var model = new OutlineModel(_domain, OutlineSettings.CreateDefault());
            using var vitals = new VitalsModel(_domain, VitalsSettings.CreateDefault());
            using var controller = NewController();
            var scenario = new ShEl01_OutlineScenario();
            scenario.Begin(NewScenarioContext(new FakeWorld()));

            scenario.Tick(0.3f, 0.3f);
            Assert.That(_received.Count, Is.EqualTo(6), "seis categorías registradas a 0,3 s");
            var categories = new HashSet<OutlineCategory>();
            foreach (OutlineStateCue cue in _received)
            {
                categories.Add(cue.Category);
            }

            Assert.That(categories.Count, Is.EqualTo(6));

            scenario.Tick(4f, 3.7f);
            Assert.That(_received[_received.Count - 1].Target, Is.EqualTo(scenario.Weapon));
            Assert.That(_received[_received.Count - 1].Boost01, Is.EqualTo(1f));

            scenario.Tick(5.5f, 1.5f);
            OutlineStateCue death = _received[_received.Count - 1];
            Assert.That(death.Target, Is.EqualTo(scenario.Enemy));
            Assert.That(death.Enabled, Is.False);

            scenario.Tick(7.9f, 2.4f);
            Assert.That(_received[_received.Count - 1].Boost01, Is.EqualTo(0f), "realce apagado a 6,5 s");
            Assert.That(_log.Errors, Is.Empty);
        }

        // ------------------------------------------------------------------ ayudas

        private ShEl01_OutlineController NewController()
        {
            return new ShEl01_OutlineController(_domain, _cues, _clock, _log, ShEl01_OutlineControllerSettings.CreateDefault());
        }

        private void OnCue(in OutlineStateCue cue)
        {
            _received.Add(cue);
        }

        private IScenarioContext NewScenarioContext(IMockWorld world)
        {
            return new ScenarioContext(_domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(9), new FakeAnchors(), world, 8f);
        }

        private sealed class FakeWorld : IMockWorld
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

        private sealed class FakeAnchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName) => new Vector3(0f, 1f, 1f);

            public bool Has(string anchorName) => true;
        }
    }
}
