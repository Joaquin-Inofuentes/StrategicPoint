// VFXFinal · WP-22 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// LG-06 · Objetivo cumplido, sin escena (corre en VfxTestRunner salvo el caso del grafo): controller, curvas de la
    /// vista, cadena real con ObjectiveMirrorModel (WP-11: fases y sub-objetivos), ámbito con la compuerta y los ajustes
    /// reales (WP-14: clase Permanente, nada queda a la vista apagado y la baliza vuelve al encender), instalador y
    /// escenario del showcase.
    /// </summary>
    [Category("LogroEffects")]
    public sealed class Lg06_ObjetivoCumplidoTests
    {
        private const string BeaconGraphFile = "Assets/E_VFX/Final/Shaders/LG-06_BalizaObjetivo.shadergraph";
        private static readonly Vector3 A = new Vector3(10f, 0f, 5f);
        private static readonly Vector3 B = new Vector3(-4f, 0f, 20f);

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

        [Test]
        public void Controller_Activated_PublishesActiveBeaconAtThePosition()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Activated(0, A, ObjectiveKind.Reach);

            Assert.That(spy.Beacons.Count, Is.EqualTo(1));
            Assert.That(spy.Beacons[0].State, Is.EqualTo(ObjectiveState.Active));
            Assert.That(spy.Beacons[0].Position, Is.EqualTo(A));
            Assert.That(spy.Beacons[0].Kind, Is.EqualTo(ObjectiveKind.Reach));
            Assert.That(controller.ActiveIndex, Is.EqualTo(0));
            Assert.That(spy.Sounds, Is.Empty, "activar no suena");
        }

        [Test]
        public void Controller_NeverTwoActive_ThePreviousIsHiddenFirst()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Activated(0, A, ObjectiveKind.Reach);
            Activated(1, B, ObjectiveKind.Destroy);   // sin "cumplido" en el medio (adopción tras un salto)

            Assert.That(spy.Beacons.Count, Is.EqualTo(3));
            Assert.That(spy.Beacons[1].Index, Is.EqualTo(0));
            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Hidden));
            Assert.That(spy.Beacons[2].Index, Is.EqualTo(1));
            Assert.That(spy.Beacons[2].State, Is.EqualTo(ObjectiveState.Active));
            Assert.That(controller.ActiveIndex, Is.EqualTo(1));
        }

        [Test]
        public void Controller_RepeatedActivation_IsNotRepublished()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Activated(0, A, ObjectiveKind.Reach);
            Activated(0, A, ObjectiveKind.Reach);

            Assert.That(spy.Beacons.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_ActivatedWithoutPosition_NoBeacon_AndHidesThePrevious()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(0, A, ObjectiveKind.Reach);

            _domain.Publish(new ObjectiveActivated(1, 1, ObjectiveKind.Survive, Vector3.zero, false));

            Assert.That(spy.Beacons.Count, Is.EqualTo(2));
            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Hidden));
            Assert.That(controller.HasActiveBeacon, Is.False);
        }

        [Test]
        public void Controller_Completed_CollapsesWithSound_ThenHidesAfterTheHold()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(0, A, ObjectiveKind.Reach);

            _domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, A, true));

            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Completed));
            Assert.That(spy.Beacons[1].Position, Is.EqualTo(A));
            Assert.That(spy.Sounds.Count, Is.EqualTo(1));
            Assert.That(spy.Sounds[0].Id, Is.EqualTo(SoundId.ObjectiveDone));
            Assert.That(spy.Sounds[0].Position, Is.EqualTo(A));
            Assert.That(controller.HasActiveBeacon, Is.False);

            Step(controller, Lg06_ObjetivoCumplidoControllerSettings.DefaultCompletedHoldSeconds - 0.1f);
            Assert.That(spy.Beacons.Count, Is.EqualTo(2), "todavía colapsando");
            Step(controller, 0.15f);
            Assert.That(spy.Beacons.Count, Is.EqualTo(3));
            Assert.That(spy.Beacons[2].State, Is.EqualTo(ObjectiveState.Hidden));
            Assert.That(controller.PendingReleases, Is.EqualTo(0));
        }

        [Test]
        public void Controller_CompletedWithoutPosition_UsesTheActiveBeacon()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(2, B, ObjectiveKind.Destroy);

            _domain.Publish(new ObjectiveCompleted(1, 2, ObjectiveKind.Destroy, Vector3.zero, false));

            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Completed));
            Assert.That(spy.Beacons[1].Position, Is.EqualTo(B));
        }

        [Test]
        public void Controller_CompletedWithNoPositionAtAll_OnlySounds()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            _domain.Publish(new ObjectiveCompleted(1, 4, ObjectiveKind.Survive, Vector3.zero, false));

            Assert.That(spy.Beacons, Is.Empty);
            Assert.That(spy.Sounds.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_SubObjective_CollapsesInPlace_WithOwnIndexAndSofterSound()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(0, A, ObjectiveKind.Reach);

            SubObjective(SubObjectiveKind.Tower, B);
            SubObjective(SubObjectiveKind.Generator, B + Vector3.right);

            Assert.That(spy.Beacons.Count, Is.EqualTo(3));
            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Completed));
            Assert.That(spy.Beacons[1].Index, Is.GreaterThanOrEqualTo(Lg06_ObjetivoCumplidoControllerSettings.DefaultSubObjectiveIndexBase));
            Assert.That(spy.Beacons[2].Index, Is.Not.EqualTo(spy.Beacons[1].Index), "cada sub-objetivo tiene su índice");
            Assert.That(controller.ActiveIndex, Is.EqualTo(0), "la baliza del objetivo sigue activa");
            Assert.That(spy.Sounds[0].Volume01, Is.LessThan(Lg06_ObjetivoCumplidoControllerSettings.DefaultObjectiveDoneVolume));
            Assert.That(spy.Sounds[0].Pitch, Is.GreaterThan(1f));
        }

        [Test]
        public void Controller_Revive_IsNotCelebratedByDefault()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            SubObjective(SubObjectiveKind.Revive, A);

            Assert.That(spy.Beacons, Is.Empty);
            Assert.That(spy.Sounds, Is.Empty);
        }

        [Test]
        public void Controller_MissionFailed_ActiveBeaconFailsThenHides()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(3, A, ObjectiveKind.Defend);

            _domain.Publish(new MissionFailed(1, MissionFailReason.PlayerDead));
            Step(controller, 2f);

            Assert.That(spy.Beacons[1].State, Is.EqualTo(ObjectiveState.Failed));
            Assert.That(spy.Beacons[2].State, Is.EqualTo(ObjectiveState.Hidden));
            Assert.That(spy.Sounds, Is.Empty, "fallar no toca ObjectiveDone");
        }

        [Test]
        public void Controller_RefreshesTheActiveBeacon_ForThePersistentClass()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(0, A, ObjectiveKind.Reach);

            for (int i = 0; i < 50; i++)
            {
                Step(controller, 0.1f);   // 5 s
            }

            int actives = ActiveCount(spy.Beacons);
            Assert.That(actives, Is.EqualTo(1 + 2), "un aviso + uno cada 2 s");
        }

        [Test]
        public void Controller_ReleaseDoesNotHideAReactivatedIndex()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Activated(0, A, ObjectiveKind.Reach);
            _domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, A, true));
            Activated(0, B, ObjectiveKind.Reach);   // misión nueva que reutiliza el índice 0

            Step(controller, 2f);

            ObjectiveBeaconCue last = spy.Beacons[spy.Beacons.Count - 1];
            Assert.That(last.State, Is.EqualTo(ObjectiveState.Active), "el ocultar programado no apaga la baliza nueva");
            Assert.That(controller.ActiveIndex, Is.EqualTo(0));
        }

        [Test]
        public void Controller_InvalidSettings_FallBackToDefaults()
        {
            using var controller = new Lg06_ObjetivoCumplidoController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.CompletedHoldSeconds, Is.EqualTo(Lg06_ObjetivoCumplidoControllerSettings.DefaultCompletedHoldSeconds));
            Assert.That(controller.Settings.RefreshSeconds, Is.EqualTo(Lg06_ObjetivoCumplidoControllerSettings.DefaultRefreshSeconds));
            Assert.That(controller.Settings.SubObjectiveIndexBase, Is.EqualTo(Lg06_ObjetivoCumplidoControllerSettings.DefaultSubObjectiveIndexBase));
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

        // ---------------------------------------------------------------- curvas de la vista

        [Test]
        public void BeaconMath_CollapseEndsUnder08Seconds_WithFlashAtTheEnd()
        {
            const float collapse = 0.6f;
            const float flash = 0.18f;

            Assert.That(Lg06_BeaconMath.Collapse(collapse, collapse), Is.EqualTo(1f));
            Assert.That(Lg06_BeaconMath.CollapseVisibility(1f, 0.35f), Is.EqualTo(0f).Within(1e-6f), "apagada al terminar");
            Assert.That(Lg06_BeaconMath.CollapseVisibility(0.5f, 0.35f), Is.EqualTo(1f), "entera hasta el último tramo");
            Assert.That(Lg06_BeaconMath.Flash(0.1f, collapse, flash), Is.EqualTo(0f), "sin destello al principio");
            Assert.That(Lg06_BeaconMath.Flash(collapse - flash * 0.5f, collapse, flash), Is.EqualTo(1f).Within(1e-5f), "pico al final");
            Assert.That(Lg06_BeaconMath.Flash(collapse + 0.01f, collapse, flash), Is.EqualTo(0f), "terminado con el colapso");
            Assert.That(collapse, Is.LessThan(0.8f), "aceptación de la ficha");
        }

        [Test]
        public void BeaconMath_AppearFadeAndRing_AreMonotonic()
        {
            float previous = -1f;
            for (float t = 0f; t <= 0.4f; t += 0.02f)
            {
                float v = Lg06_BeaconMath.Appear(t, 0.35f);
                Assert.That(v, Is.GreaterThanOrEqualTo(previous));
                previous = v;
            }

            Assert.That(Lg06_BeaconMath.Appear(0.35f, 0.35f), Is.EqualTo(1f));
            Assert.That(Lg06_BeaconMath.Fade(0.25f, 0.25f, 0.8f), Is.EqualTo(0f));
            Assert.That(Lg06_BeaconMath.RingRadius(0f, 1f, 7f), Is.EqualTo(1f));
            Assert.That(Lg06_BeaconMath.RingRadius(1f, 1f, 7f), Is.EqualTo(7f));
            Assert.That(Lg06_BeaconMath.RingRadius(0.5f, 1f, 7f), Is.GreaterThan(4f), "sale rápido y frena");
        }

        // ---------------------------------------------------------------- cadena real con ObjectiveMirrorModel

        [Test]
        public void Chain_Phases_ThroughMirrorModel_ActivateCompleteAndActivate()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Phase(0, -1, 0, A, ObjectiveKind.Reach);
            Phase(1, 0, 1, B, ObjectiveKind.Destroy);

            Assert.That(States(spy.Beacons), Is.EqualTo(new[] { "0:Active", "0:Completed", "1:Active" }));
            Assert.That(spy.Beacons[1].Position, Is.EqualTo(A), "colapsa donde estaba");
            Assert.That(spy.Sounds.Count, Is.EqualTo(1));
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Chain_TowerFalls_ThroughMirrorModel_CelebratesOnce()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);

            var observed = new SubObjectiveObserved(SubObjectiveKind.Tower, SubObjectiveStage.Completed, new EntityId(7),
                EntityId.None, 0, B);
            _domain.Publish(observed);
            _domain.Publish(observed);   // el juego avisa dos veces la misma torre

            Assert.That(spy.Beacons.Count, Is.EqualTo(1));
            Assert.That(spy.Beacons[0].State, Is.EqualTo(ObjectiveState.Completed));
            Assert.That(spy.Beacons[0].Position, Is.EqualTo(B));
        }

        // ---------------------------------------------------------------- ámbito con compuerta y ajustes reales

        [Test]
        public void Scope_Disabled_NothingVisibleIsPublished_HiddenStillPasses()
        {
            SettingsService settings = NewSettings();
            settings.SetEnabled("LG-06", false);
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            using var spy = new Spy(scope.Cues);

            scope.Domain.Publish(Phase(0, -1, 0, A, ObjectiveKind.Reach, publish: false));
            scope.Domain.Publish(Phase(1, 0, 1, B, ObjectiveKind.Destroy, publish: false));
            for (int i = 0; i < 30; i++)
            {
                scope.Tick(0.1f);
            }

            foreach (ObjectiveBeaconCue cue in spy.Beacons)
            {
                Assert.That(cue.State, Is.EqualTo(ObjectiveState.Hidden), "apagado sólo pasan los cierres");
            }

            Assert.That(spy.Sounds, Is.Empty, "ObjectiveDone obedece la compuerta");
        }

        [Test]
        public void Scope_ReEnabled_TheActiveBeaconComesBackWithinTheRefresh()
        {
            SettingsService settings = NewSettings();
            settings.SetEnabled("LG-06", false);
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            using var spy = new Spy(scope.Cues);
            scope.Domain.Publish(Phase(0, -1, 0, A, ObjectiveKind.Reach, publish: false));
            scope.Tick(0.1f);
            Assert.That(ActiveCount(spy.Beacons), Is.EqualTo(0));

            settings.SetEnabled("LG-06", true);
            for (int i = 0; i < 25; i++)
            {
                scope.Tick(0.1f);
            }

            Assert.That(ActiveCount(spy.Beacons), Is.GreaterThanOrEqualTo(1), "vuelve sola (refresco de clase Permanente)");
            Assert.That(spy.Beacons[spy.Beacons.Count - 1].Position, Is.EqualTo(A));
        }

        [Test]
        public void Scope_PersistentClass_PublishesEffectTuningCueOnChange()
        {
            SettingsService settings = NewSettings();
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            settings.AttachBus(scope.Cues);
            var tuning = new List<EffectTuningCue>();
            using ISubscription sub = scope.Cues.Subscribe((in EffectTuningCue cue) => tuning.Add(cue));

            settings.SetIntensity("LG-06", 0.5f);

            Assert.That(EffectRoster.TryFind("LG-06", out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Persistent));
            Assert.That(tuning.Exists(c => c.EffectNumber == entry.Number && Mathf.Abs(c.Intensity - 0.5f) < 1e-4f), Is.True);
        }

        // ---------------------------------------------------------------- instalador

        [Test]
        public void Installer_IsAnEffectInstaller_AddsTheControllerAsTickable()
        {
            var installer = new Lg06_ObjetivoCumplidoEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-06"));
            Assert.That(installer.Order, Is.InRange(100, 199));

            using Scope scope = ScopeBuilder.Build(new IInstaller[] { installer }, (IPortSource)null, 1, _log);

            Assert.That(scope.InstalledKeys, Has.Member(Lg06_ObjetivoCumplidoEffectInstaller.InstallKey));
            Assert.That(scope.TickableCount, Is.GreaterThanOrEqualTo(1));
        }

        // ---------------------------------------------------------------- escenario del showcase

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new Lg06_ObjetivoCumplidoScenario();
            scenario.Begin(NewScenarioContext(_domain));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(12f));
        }

        [Test]
        public void Scenario_EndToEnd_OneActiveAtATime_CollapsesAndTower()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);
            var scenario = new Lg06_ObjetivoCumplidoScenario();
            scenario.Begin(NewScenarioContext(_domain));

            int maxActive = 0;
            var active = new HashSet<int>();
            const float dt = 1f / 30f;
            int seen = 0;
            for (float t = 0f; t < 11.9f; t += dt)
            {
                _clock.Advance(dt);
                scenario.Tick(_clock.Time, dt);
                controller.Tick(dt);
                for (; seen < spy.Beacons.Count; seen++)
                {
                    ObjectiveBeaconCue cue = spy.Beacons[seen];
                    if (cue.State == ObjectiveState.Active)
                    {
                        active.Add(cue.Index);
                    }
                    else
                    {
                        active.Remove(cue.Index);
                    }

                    maxActive = Mathf.Max(maxActive, active.Count);
                }
            }

            Assert.That(maxActive, Is.EqualTo(1), "nunca dos balizas activas a la vez");
            int completed = 0;
            foreach (ObjectiveBeaconCue cue in spy.Beacons)
            {
                completed += cue.State == ObjectiveState.Completed ? 1 : 0;
            }

            Assert.That(completed, Is.EqualTo(3), "objetivo 0, torre y objetivo 1");
            Assert.That(spy.Sounds.Count, Is.EqualTo(3));
            Assert.That(_log.Errors, Is.Empty);
        }

        [Test]
        public void Scenario_Interaction_CompletesTheActiveObjective()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.ObjectiveMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);
            var scenario = new Lg06_ObjetivoCumplidoScenario();
            scenario.Begin(NewScenarioContext(_domain));
            _clock.Advance(0.5f);
            scenario.Tick(_clock.Time, 0.5f);

            scenario.TriggerInteraction();

            Assert.That(spy.Beacons.Exists(c => c.Index == 0 && c.State == ObjectiveState.Completed), Is.True);
            Assert.That(controller.ActiveIndex, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- grafo (sólo con el asset generado, en Unity)

        [Test]
        public void Graph_DisplacesVerticesAndUsesTheScanLines()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), BeaconGraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + BeaconGraphFile + "): corre en Unity tras F2Forja y GenerateOnly LG-06.");
            }

            string text = File.ReadAllText(path);
            foreach (string property in new[] { "_Estado", "_Colapso", "_ColorObjetivo", "_Altura" })
            {
                StringAssert.Contains(property, text, "falta la propiedad " + property);
            }

            StringAssert.Contains("SGS_LineasEscaneo", text);
            StringAssert.Contains("PositionNode", text);
            StringAssert.Contains("SineNode", text);
            StringAssert.Contains("DotProductNode", text);
        }

        // ---------------------------------------------------------------- utilidades

        private Lg06_ObjetivoCumplidoController NewController()
        {
            return new Lg06_ObjetivoCumplidoController(_domain, _cues, _clock, _log, Lg06_ObjetivoCumplidoControllerSettings.CreateDefault());
        }

        private void Activated(int index, Vector3 position, ObjectiveKind kind)
        {
            _domain.Publish(new ObjectiveActivated(1, index, kind, position, true));
        }

        private void SubObjective(SubObjectiveKind kind, Vector3 position)
        {
            _domain.Publish(new SubObjectiveCompleted(kind, new EntityId(9), EntityId.None, 0, position));
        }

        private ObjectivePhaseObserved Phase(int phase, int previous, int objective, Vector3 position, ObjectiveKind kind,
            bool publish = true)
        {
            var observed = new ObjectivePhaseObserved(MissionTrack.Operation, phase, previous, 1, objective, kind,
                PhaseOutcome.InProgress, LevelTheme.Forest, false, position, true, 0, 0, _clock.Time);
            if (publish)
            {
                _domain.Publish(observed);
            }

            return observed;
        }

        private void Step(Lg06_ObjetivoCumplidoController controller, float seconds)
        {
            _clock.Advance(seconds);
            controller.Tick(seconds);
        }

        private static int ActiveCount(List<ObjectiveBeaconCue> beacons)
        {
            int count = 0;
            foreach (ObjectiveBeaconCue cue in beacons)
            {
                count += cue.State == ObjectiveState.Active ? 1 : 0;
            }

            return count;
        }

        private static string[] States(List<ObjectiveBeaconCue> beacons)
        {
            var states = new string[beacons.Count];
            for (int i = 0; i < beacons.Count; i++)
            {
                states[i] = beacons[i].Index + ":" + beacons[i].State;
            }

            return states;
        }

        private static IInstaller[] Installers()
        {
            return new IInstaller[] { new ObjectiveMirrorInstaller(), new Lg06_ObjetivoCumplidoEffectInstaller() };
        }

        private static SettingsService NewSettings()
        {
            return SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
        }

        private static IPortSource Ports(SettingsService settings)
        {
            return new Lg22Ports(settings);
        }

        private ScenarioContext NewScenarioContext(IDomainBus domain)
        {
            return new ScenarioContext(domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(35),
                new Lg22Anchors(), new Lg22World(), 12f);
        }

        private sealed class Spy : IDisposable
        {
            private readonly CompositeSubscription _subscriptions = new CompositeSubscription();

            public Spy(ICueBus bus)
            {
                _subscriptions.Add(bus.Subscribe<ObjectiveBeaconCue>(OnBeacon));
                _subscriptions.Add(bus.Subscribe<SoundCue>(OnSound));
            }

            public List<ObjectiveBeaconCue> Beacons { get; } = new List<ObjectiveBeaconCue>();

            public List<SoundCue> Sounds { get; } = new List<SoundCue>();

            public void Dispose()
            {
                _subscriptions.Dispose();
            }

            private void OnBeacon(in ObjectiveBeaconCue cue)
            {
                Beacons.Add(cue);
            }

            private void OnSound(in SoundCue cue)
            {
                Sounds.Add(cue);
            }
        }

        private sealed class Lg22Ports : IPortSource
        {
            private readonly SettingsService _settings;

            public Lg22Ports(SettingsService settings)
            {
                _settings = settings;
            }

            public void Register(IPortRegistry registry)
            {
                registry.Register<IEffectTuning>(_settings);
                registry.Register<ICueScalers>(_settings);
            }
        }

        private sealed class Lg22Anchors : IStationAnchors
        {
            public Vector3 Center => Vector3.zero;

            public Vector3 Forward => Vector3.forward;

            public Vector3 Position(string anchorName)
            {
                switch (anchorName)
                {
                    case Lg06_ObjetivoCumplidoScenario.CircleA: return Lg06_ObjetivoCumplidoScenario.OffsetA;
                    case Lg06_ObjetivoCumplidoScenario.CircleB: return Lg06_ObjetivoCumplidoScenario.OffsetB;
                    default: return Lg06_ObjetivoCumplidoScenario.OffsetTower;
                }
            }

            public bool Has(string anchorName) => true;
        }

        private sealed class Lg22World : IMockWorld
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
