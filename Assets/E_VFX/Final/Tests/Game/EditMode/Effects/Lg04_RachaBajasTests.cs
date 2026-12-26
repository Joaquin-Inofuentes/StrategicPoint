// VFXFinal · WP-22 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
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
    /// LG-04 · Racha de bajas, sin escena (corre en VfxTestRunner salvo el caso del grafo): controller, cuentas de la
    /// vista, cadena real con StreakMirrorModel (WP-11), ámbito con la compuerta y el servicio de ajustes real (WP-14:
    /// apagado, intensidad y "reducir destellos"), instalador y escenario del showcase.
    /// </summary>
    [Category("LogroEffects")]
    public sealed class Lg04_RachaBajasTests
    {
        private const string GraphFile = "Assets/E_VFX/Final/Shaders/LG-04_AuraRacha.shadergraph";
        private static readonly EntityId Player = new EntityId(1);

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
        public void Controller_BelowMinLevel_PublishesNothing()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Changed(1);

            Assert.That(spy.Auras, Is.Empty);
            Assert.That(spy.Sounds, Is.Empty);
            Assert.That(controller.IsAuraOn, Is.False);
        }

        [Test]
        public void Controller_MinLevel_TurnsAuraOnWithPulseAndStreakUp()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Changed(2);

            Assert.That(spy.Auras.Count, Is.EqualTo(1));
            StreakAuraCue cue = spy.Auras[0];
            Assert.That(cue.Level, Is.EqualTo(2));
            Assert.That(cue.Level01, Is.EqualTo(Lg04_RachaBajasControllerSettings.DefaultMinLevel01).Within(1e-5f));
            Assert.That(cue.Pulse01, Is.EqualTo(1f));
            Assert.That(cue.Fury, Is.False);
            Assert.That(spy.Sounds.Count, Is.EqualTo(1));
            Assert.That(spy.Sounds[0].Id, Is.EqualTo(SoundId.StreakUp));
            Assert.That(spy.Sounds[0].Pitch, Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void Controller_Level01_GrowsWithLevel_2_5_10()
        {
            using var controller = NewController();

            float l2 = controller.Level01Of(2);
            float l5 = controller.Level01Of(5);
            float l10 = controller.Level01Of(10);
            float l20 = controller.Level01Of(20);

            Assert.That(l2, Is.LessThan(l5));
            Assert.That(l5, Is.LessThan(l10));
            Assert.That(l10, Is.EqualTo(1f).Within(1e-5f));
            Assert.That(l20, Is.EqualTo(1f).Within(1e-5f), "por encima del máximo queda en 1");
            Assert.That(controller.Level01Of(1), Is.EqualTo(0f));
        }

        [Test]
        public void Controller_StreakUpPitch_RisesPerLevel_AndIsCapped()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            for (int level = 2; level <= 20; level++)
            {
                Step(0.5f);
                Changed(level);
            }

            Assert.That(spy.Sounds.Count, Is.EqualTo(19));
            for (int i = 1; i < spy.Sounds.Count; i++)
            {
                Assert.That(spy.Sounds[i].Pitch, Is.GreaterThanOrEqualTo(spy.Sounds[i - 1].Pitch));
            }

            Assert.That(spy.Sounds[1].Pitch, Is.GreaterThan(spy.Sounds[0].Pitch), "más agudo en cada nivel");
            Assert.That(spy.Sounds[spy.Sounds.Count - 1].Pitch, Is.EqualTo(Lg04_RachaBajasControllerSettings.DefaultMaxPitch).Within(1e-5f));
        }

        [Test]
        public void Controller_PulsesAreAtLeastMinGapApart_UnderThreeFlashesPerSecond()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues, _clock);

            // 10 bajas en un segundo (una cada 0,1 s).
            for (int level = 2; level < 12; level++)
            {
                Changed(level);
                Step(0.1f);
            }

            var pulseTimes = new List<float>();
            for (int i = 0; i < spy.Auras.Count; i++)
            {
                if (spy.Auras[i].Pulse01 > 0f)
                {
                    pulseTimes.Add(spy.AuraTimes[i]);
                }
            }

            Assert.That(spy.Auras.Count, Is.EqualTo(10), "el nivel se sigue publicando aunque no haya latido");
            Assert.That(pulseTimes.Count, Is.LessThanOrEqualTo(3), "a lo sumo 3 latidos en un segundo");
            for (int i = 1; i < pulseTimes.Count; i++)
            {
                Assert.That(pulseTimes[i] - pulseTimes[i - 1], Is.GreaterThanOrEqualTo(Lg04_RachaBajasControllerSettings.DefaultMinSecondsBetweenPulses - 1e-4f));
            }
        }

        [Test]
        public void Controller_Fury_KeepsAuraOnBelowMin_PulsesOnStart_NoSound()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Changed(1, fury: true);

            Assert.That(spy.Auras.Count, Is.EqualTo(1));
            Assert.That(spy.Auras[0].Fury, Is.True);
            Assert.That(spy.Auras[0].Level01, Is.GreaterThan(0f));
            Assert.That(spy.Auras[0].Pulse01, Is.EqualTo(1f), "latido al entrar en furia");
            Assert.That(spy.Sounds, Is.Empty, "la furia no es una baja: sin StreakUp");

            Step(1f);
            Changed(1, fury: false);
            Assert.That(spy.Auras[spy.Auras.Count - 1].Level, Is.EqualTo(0), "termina la furia con racha 1: se apaga");
        }

        [Test]
        public void Controller_FuryToggleAtSameLevel_RepublishesWithoutPulse()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Changed(4);
            Step(0.1f);

            Changed(4, fury: true);   // entra en furia 0,1 s después: el latido se descarta por la separación mínima

            Assert.That(spy.Auras.Count, Is.EqualTo(2));
            Assert.That(spy.Auras[1].Fury, Is.True);
            Assert.That(spy.Auras[1].Pulse01, Is.EqualTo(0f));
            Assert.That(spy.Sounds.Count, Is.EqualTo(1), "sólo el StreakUp de la baja");
        }

        [Test]
        public void Controller_StreakEnded_TurnsOffWithLevelZero_AndPlaysStreakLost()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Changed(5);

            _domain.Publish(new StreakEnded(Player, 5));

            StreakAuraCue last = spy.Auras[spy.Auras.Count - 1];
            Assert.That(last.Level, Is.EqualTo(0));
            Assert.That(last.Level01, Is.EqualTo(0f));
            Assert.That(controller.IsAuraOn, Is.False);
            Assert.That(spy.Sounds[spy.Sounds.Count - 1].Id, Is.EqualTo(SoundId.StreakLost));
        }

        [Test]
        public void Controller_StreakEndedBelowMin_IsSilent()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Changed(1);

            _domain.Publish(new StreakEnded(Player, 1));

            Assert.That(spy.Auras, Is.Empty);
            Assert.That(spy.Sounds, Is.Empty);
        }

        [Test]
        public void Controller_CutAndKillBetweenSamples_EndsThenStartsAgain()
        {
            using var controller = NewController();
            using var spy = new Spy(_cues);
            Changed(6);
            Step(1f);

            _domain.Publish(new StreakEnded(Player, 6));
            Changed(2);

            Assert.That(spy.Auras.Count, Is.EqualTo(3));
            Assert.That(spy.Auras[1].Level, Is.EqualTo(0));
            Assert.That(spy.Auras[2].Level, Is.EqualTo(2));
            Assert.That(spy.Auras[2].Pulse01, Is.EqualTo(1f), "la racha nueva arranca con latido");
            Assert.That(spy.Sounds[1].Id, Is.EqualTo(SoundId.StreakLost));
            Assert.That(spy.Sounds[2].Id, Is.EqualTo(SoundId.StreakUp));
        }

        [Test]
        public void Controller_InvalidSettings_FallBackToDefaults()
        {
            using var controller = new Lg04_RachaBajasController(_domain, _cues, _clock, _log, default);

            Assert.That(controller.Settings.MinLevel, Is.EqualTo(Lg04_RachaBajasControllerSettings.DefaultMinLevel));
            Assert.That(controller.Settings.MaxLevel, Is.EqualTo(Lg04_RachaBajasControllerSettings.DefaultMaxLevel));
            Assert.That(controller.Settings.MinSecondsBetweenPulses, Is.EqualTo(Lg04_RachaBajasControllerSettings.DefaultMinSecondsBetweenPulses));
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

        // ---------------------------------------------------------------- cuentas de la vista

        [Test]
        public void AuraMath_FuryFrequency_StaysUnderThreeHz_AndIsCalmWithReducedFlashes()
        {
            float normal = Lg04_AuraMath.FuryBeatsPerSecond(1f, 1.6f, 0.7f);
            float reduced = Lg04_AuraMath.FuryBeatsPerSecond(SettingsLimits.FlashCap, 1.6f, 0.7f);
            float boosted = Lg04_AuraMath.FuryBeatsPerSecond(1.5f, 2.9f, 0.7f);

            Assert.That(normal, Is.EqualTo(1.6f).Within(1e-5f));
            Assert.That(reduced, Is.EqualTo(0.7f).Within(1e-5f), "con 'reducir destellos' (tope 0,5) el vaivén es el calmo");
            Assert.That(boosted, Is.LessThan(3f));
            Assert.That(Lg04_AuraMath.FuryDepth(SettingsLimits.FlashCap, 0.4f), Is.EqualTo(0.4f).Within(1e-5f));
            Assert.That(Lg04_AuraMath.FuryDepth(1f, 0.4f), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void AuraMath_FuryWave_StaysBetweenFloorAndOne()
        {
            for (float phase = 0f; phase < 7f; phase += 0.1f)
            {
                float wave = Lg04_AuraMath.FuryWave(phase, 0.45f, 1f);
                Assert.That(wave, Is.InRange(0.45f - 1e-5f, 1f + 1e-5f));
                Assert.That(Lg04_AuraMath.FuryWave(phase, 0.45f, 0f), Is.EqualTo(1f).Within(1e-6f), "sin profundidad no parpadea");
            }
        }

        [Test]
        public void AuraMath_PulseDecaysToZero()
        {
            Assert.That(Lg04_AuraMath.Pulse(1f, 0f, 0.45f, 2f), Is.EqualTo(1f));
            Assert.That(Lg04_AuraMath.Pulse(1f, 0.225f, 0.45f, 2f), Is.EqualTo(0.25f).Within(1e-5f));
            Assert.That(Lg04_AuraMath.Pulse(1f, 0.45f, 0.45f, 2f), Is.EqualTo(0f));
            Assert.That(Lg04_AuraMath.Pulse(1f, 3f, 0.45f, 2f), Is.EqualTo(0f));
        }

        [Test]
        public void AuraMath_Rebase_FollowsTheNewIntensity()
        {
            Assert.That(Lg04_AuraMath.Rebase(0.3f, 0.5f, 1f), Is.EqualTo(0.6f).Within(1e-5f), "lo que entró a 0,5 se ve a 1");
            Assert.That(Lg04_AuraMath.Rebase(0.6f, 1f, 0.5f), Is.EqualTo(0.3f).Within(1e-5f));
            Assert.That(Lg04_AuraMath.Rebase(0.8f, 1f, 1.5f), Is.EqualTo(1f), "limitado a 1");
            Assert.That(Lg04_AuraMath.Rebase(0.4f, 0f, 1f), Is.EqualTo(0.4f), "sin intensidad conocida queda igual");
        }

        // ---------------------------------------------------------------- cadena real: sonda -> espejo -> controller

        [Test]
        public void Chain_StreakObserved_ThroughMirrorModel_ProducesTheAura()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.StreakMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.StreakMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);

            Observe(1);
            Observe(2);
            Observe(2);            // la sonda repite muestras a 10 Hz: no cambia nada
            Observe(3, true, 8f);
            Observe(0);            // se corta la racha (la furia también terminó)

            Assert.That(spy.Auras.Count, Is.EqualTo(3));
            Assert.That(spy.Auras[0].Level, Is.EqualTo(2));
            Assert.That(spy.Auras[1].Level, Is.EqualTo(3));
            Assert.That(spy.Auras[1].Fury, Is.True);
            Assert.That(spy.Auras[2].Level, Is.EqualTo(0));
            Assert.That(Names(spy.Sounds), Is.EqualTo(new[] { "StreakUp", "StreakUp", "StreakLost" }));
            Assert.That(_log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- ámbito con compuerta y ajustes reales

        [Test]
        public void Scope_WithoutSettings_TheAuraPasses()
        {
            using Scope scope = ScopeBuilder.Build(Installers(), (IPortSource)null, 1, _log);
            using var spy = new Spy(scope.Cues);

            scope.Domain.Publish(new StreakObserved(Player, 3, false, 0f));

            Assert.That(spy.Auras.Count, Is.EqualTo(1));
            Assert.That(spy.Auras[0].Level01, Is.EqualTo(Lg04Level01(3)).Within(1e-5f));
        }

        [Test]
        public void Scope_EffectDisabled_ZeroCues_ButTheCloseStillPasses()
        {
            SettingsService settings = NewSettings();
            settings.SetEnabled("LG-04", false);
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            using var spy = new Spy(scope.Cues);

            scope.Domain.Publish(new StreakObserved(Player, 2, false, 0f));
            scope.Domain.Publish(new StreakObserved(Player, 5, true, 6f));

            Assert.That(spy.Auras, Is.Empty, "apagado: ni aura ni latidos");
            Assert.That(spy.Sounds, Is.Empty, "el sonido propio también obedece la compuerta");

            scope.Domain.Publish(new StreakObserved(Player, 0, false, 0f));
            Assert.That(spy.Auras.Count, Is.EqualTo(1), "el cierre (Level 0) pasa siempre: nada queda prendido");
            Assert.That(spy.Auras[0].Level, Is.EqualTo(0));
        }

        [Test]
        public void Scope_Intensity_ScalesLevelAndPulse()
        {
            SettingsService settings = NewSettings();
            settings.SetIntensity("LG-04", 0.4f);
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            using var spy = new Spy(scope.Cues);

            scope.Domain.Publish(new StreakObserved(Player, 10, false, 0f));

            Assert.That(spy.Auras.Count, Is.EqualTo(1));
            Assert.That(spy.Auras[0].Level01, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(spy.Auras[0].Pulse01, Is.EqualTo(0.4f).Within(1e-4f));
            Assert.That(spy.Auras[0].Level, Is.EqualTo(10), "el nivel discreto no se escala");
        }

        [Test]
        public void Scope_ReduceFlashes_CapsBrightnessAtHalf_EvenAt150Percent()
        {
            SettingsService settings = NewSettings();
            settings.SetIntensity("LG-04", 1.5f);
            settings.SetReduceFlashes(true);
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            using var spy = new Spy(scope.Cues);

            scope.Domain.Publish(new StreakObserved(Player, 10, true, 8f));

            Assert.That(spy.Auras.Count, Is.EqualTo(1));
            Assert.That(spy.Auras[0].Level01, Is.LessThanOrEqualTo(SettingsLimits.FlashCap + 1e-4f));
            Assert.That(spy.Auras[0].Pulse01, Is.LessThanOrEqualTo(SettingsLimits.FlashCap + 1e-4f));
            Assert.That(settings.UserIntensity("LG-04"), Is.EqualTo(1.5f).Within(1e-4f), "la elección del jugador no se pisa");
        }

        [Test]
        public void Scope_TuningChange_PublishesEffectTuningCueForTheScreenView()
        {
            SettingsService settings = NewSettings();
            using Scope scope = ScopeBuilder.Build(Installers(), Ports(settings), 1, _log);
            settings.AttachBus(scope.Cues);
            var tuning = new List<EffectTuningCue>();
            using ISubscription sub = scope.Cues.Subscribe((in EffectTuningCue cue) => tuning.Add(cue));

            settings.SetEnabled("LG-04", false);
            settings.SetReduceFlashes(true);

            Assert.That(EffectRoster.TryFind("LG-04", out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Screen));
            Assert.That(tuning.Exists(c => c.EffectNumber == entry.Number && !c.Enabled), Is.True, "apagar avisa a la vista de pantalla");
        }

        // ---------------------------------------------------------------- instalador

        [Test]
        public void Installer_IsAnEffectInstallerWithItsCode_AndInstallsOnce()
        {
            var installer = new Lg04_RachaBajasEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-04"));
            Assert.That(installer.Order, Is.InRange(100, 199), "efectos: 100..199");

            using Scope scope = ScopeBuilder.Build(new IInstaller[] { installer, new Lg04_RachaBajasEffectInstaller() },
                (IPortSource)null, 1, _log);

            Assert.That(scope.InstalledKeys, Has.Member(Lg04_RachaBajasEffectInstaller.InstallKey));
            int count = 0;
            foreach (string key in scope.InstalledKeys)
            {
                count += key == Lg04_RachaBajasEffectInstaller.InstallKey ? 1 : 0;
            }

            Assert.That(count, Is.EqualTo(1));
        }

        // ---------------------------------------------------------------- escenario del showcase

        [Test]
        public void Scenario_LastActionFitsInLoop()
        {
            var scenario = new Lg04_RachaBajasScenario();
            scenario.Begin(NewScenarioContext(_domain));

            Assert.That(scenario.FitsInLoop, Is.True);
            Assert.That(scenario.LastCueSeconds, Is.LessThan(12f));
            Assert.That(scenario.CueCount, Is.EqualTo(Lg04_RachaBajasScenario.Timeline.Count));
        }

        [Test]
        public void Scenario_EndToEnd_AuraGrows_FuryAtCapture_EndsBeforeLoop()
        {
            using var model = new DaVinci.VFXFinal.Model.Mirror.StreakMirrorModel(_domain, _clock,
                DaVinci.VFXFinal.Model.Mirror.StreakMirrorSettings.CreateDefault());
            using var controller = NewController();
            using var spy = new Spy(_cues);
            var scenario = new Lg04_RachaBajasScenario();
            scenario.Begin(NewScenarioContext(_domain));

            StreakAuraCue atCapture = default;
            const float dt = 1f / 30f;
            for (float t = 0f; t < 11.9f; t += dt)
            {
                _clock.Advance(dt);
                scenario.Tick(_clock.Time, dt);
                if (_clock.Time <= 6f && spy.Auras.Count > 0)
                {
                    atCapture = spy.Auras[spy.Auras.Count - 1];
                }
            }

            Assert.That(atCapture.Level, Is.EqualTo(6), "a los 6 s se ve la racha 6");
            Assert.That(atCapture.Fury, Is.True, "y la furia");
            float previous = 0f;
            for (int i = 0; i < spy.Auras.Count && spy.Auras[i].Level > 0 && spy.Auras[i].Level <= 6; i++)
            {
                Assert.That(spy.Auras[i].Level01, Is.GreaterThanOrEqualTo(previous), "crece con la racha");
                previous = spy.Auras[i].Level01;
            }

            Assert.That(spy.Auras[spy.Auras.Count - 1].Level, Is.EqualTo(0), "el loop termina con el aura apagada");
            Assert.That(controller.IsAuraOn, Is.False);
            Assert.That(spy.Sounds.Exists(s => s.Id == SoundId.StreakLost), Is.True);
            Assert.That(_log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- grafo (sólo con el asset generado, en Unity)

        [Test]
        public void Graph_HasTheDynamicGlobals_NoColorRead_AndThePolarSubgraph()
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), GraphFile);
            if (!File.Exists(path))
            {
                Assert.Ignore("El grafo todavía no se generó (" + GraphFile + "): corre en Unity tras F2Forja y GenerateOnly LG-04.");
            }

            string text = File.ReadAllText(path);
            foreach (string global in new[] { "_VFX_RachaIntensidad", "_VFX_RachaPulso", "_VFX_RachaFuria" })
            {
                StringAssert.Contains(global, text, "falta el global " + global);
            }

            Assert.That(Regex.Matches(text, "UniversalSampleBufferNode").Count, Is.EqualTo(0), "no lee el color de la cámara");
            StringAssert.Contains("SGS_Polar", text);
            StringAssert.Contains("SineNode", text);
            StringAssert.Contains("GradientNoiseNode", text);
        }

        // ---------------------------------------------------------------- utilidades

        private Lg04_RachaBajasController NewController()
        {
            return new Lg04_RachaBajasController(_domain, _cues, _clock, _log, Lg04_RachaBajasControllerSettings.CreateDefault());
        }

        private static float Lg04Level01(int level)
        {
            var s = Lg04_RachaBajasControllerSettings.CreateDefault();
            float t = Mathf.Clamp01((level - s.MinLevel) / (float)(s.MaxLevel - s.MinLevel));
            return s.MinLevel01 + (1f - s.MinLevel01) * t;
        }

        private void Changed(int level, bool fury = false)
        {
            _domain.Publish(new StreakChanged(Player, level, level, fury, fury ? 5f : 0f));
        }

        private void Observe(int level, bool fury = false, float seconds = 0f)
        {
            _domain.Publish(new StreakObserved(Player, level, fury, seconds));
        }

        private void Step(float seconds)
        {
            _clock.Advance(seconds);
        }

        private static IInstaller[] Installers()
        {
            return new IInstaller[] { new StreakMirrorInstaller(), new Lg04_RachaBajasEffectInstaller() };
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
            return new ScenarioContext(domain, _clock, new Scheduler(_clock, _log), new XorShiftRandom(33),
                new Lg22Anchors(), new Lg22World(), 12f);
        }

        private static string[] Names(List<SoundCue> sounds)
        {
            var names = new string[sounds.Count];
            for (int i = 0; i < sounds.Count; i++)
            {
                names[i] = sounds[i].Id.ToString();
            }

            return names;
        }

        private sealed class Spy : IDisposable
        {
            private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
            public Spy(ICueBus bus, ManualClock clock = null)
            {
                Clock = clock;
                _subscriptions.Add(bus.Subscribe<StreakAuraCue>(OnAura));
                _subscriptions.Add(bus.Subscribe<SoundCue>(OnSound));
            }

            public List<StreakAuraCue> Auras { get; } = new List<StreakAuraCue>();

            public List<float> AuraTimes { get; } = new List<float>();

            public List<SoundCue> Sounds { get; } = new List<SoundCue>();

            public ManualClock Clock { get; }

            public void Dispose()
            {
                _subscriptions.Dispose();
            }

            private void OnAura(in StreakAuraCue cue)
            {
                Auras.Add(cue);
                AuraTimes.Add(Clock != null ? Clock.Time : 0f);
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

            public Vector3 Position(string anchorName) => Vector3.zero;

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
