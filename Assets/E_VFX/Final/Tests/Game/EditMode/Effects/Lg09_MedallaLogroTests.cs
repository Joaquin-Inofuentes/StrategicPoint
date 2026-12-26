// VFXFinal · WP-23 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Model.Game;
using DaVinci.VFXFinal.Showcase.Scenarios;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-09 sin escena: cola del controller (dos logros seguidos no se pisan), sonido por nivel, compuerta, los doce
    /// logros a través de los modelos reales de WP-11 (recetas de la estación), línea de tiempo y catálogo de emblemas.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg09_MedallaLogroTests
    {
        private const float Slot = Lg09_MedallaLogroControllerSettings.DefaultSlotSeconds;

        // ------------------------------------------------------------------ controller y cola

        [Test]
        public void FirstMedal_ShowsAtOnce_WithSoundPitchedByTier()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(cues, clock))
            using (var sounds = new Lg07Lg09_CueLog<SoundCue>(cues, clock))
            using (var controller = new Lg09_MedallaLogroController(domain, cues, clock, log, Lg09_MedallaLogroControllerSettings.CreateDefault()))
            {
                domain.Publish(new AchievementUnlocked(AchievementId.Veterano, MedalTier.Gold));
                Assert.That(medals.Count, Is.EqualTo(1));
                Assert.That(medals.Items[0].Id, Is.EqualTo(AchievementId.Veterano));
                Assert.That(medals.Items[0].Tier, Is.EqualTo(MedalTier.Gold));
                Assert.That(sounds.Count, Is.EqualTo(1));
                Assert.That(sounds.Items[0].Id, Is.EqualTo(SoundId.MedalUnlock));
                Assert.That(sounds.Items[0].Pitch, Is.EqualTo(controller.Settings.GoldPitch));
                Assert.That(controller.Settings.GoldPitch, Is.GreaterThan(controller.Settings.BronzePitch));
            }
        }

        [Test]
        public void TwoInARow_DoNotOverlap_SecondWaitsItsTurn()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(cues, clock))
            using (var sounds = new Lg07Lg09_CueLog<SoundCue>(cues, clock))
            using (var controller = new Lg09_MedallaLogroController(domain, cues, clock, log, Lg09_MedallaLogroControllerSettings.CreateDefault()))
            {
                domain.Publish(new AchievementUnlocked(AchievementId.DobleBaja, MedalTier.Bronze));
                domain.Publish(new AchievementUnlocked(AchievementId.TripleBaja, MedalTier.Gold));
                Assert.That(medals.Count, Is.EqualTo(1));
                Assert.That(controller.Pending, Is.EqualTo(1));
                Step(clock, controller, Slot - 0.1f);
                Assert.That(medals.Count, Is.EqualTo(1), "todavía está la primera en pantalla");
                Step(clock, controller, 0.2f);
                Assert.That(medals.Count, Is.EqualTo(2));
                Assert.That(medals.Items[1].Id, Is.EqualTo(AchievementId.TripleBaja));
                Assert.That(medals.Times[1] - medals.Times[0], Is.GreaterThanOrEqualTo(Slot - 1e-4f));
                Assert.That(sounds.Count, Is.EqualTo(2), "el sonido sale con la medalla, no con el logro");
                Assert.That(sounds.Times[1], Is.EqualTo(medals.Times[1]));
            }
        }

        [Test]
        public void SamePending_NotQueuedTwice_FullQueue_DropsAndWarns()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            Lg09_MedallaLogroControllerSettings settings = Lg09_MedallaLogroControllerSettings.CreateDefault();
            settings.MaxQueue = 2;
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(cues, clock))
            using (var controller = new Lg09_MedallaLogroController(domain, cues, clock, log, settings))
            {
                domain.Publish(new AchievementUnlocked(AchievementId.PrimeraSangre, MedalTier.Bronze));   // sale
                domain.Publish(new AchievementUnlocked(AchievementId.Tirador, MedalTier.Silver));         // espera
                domain.Publish(new AchievementUnlocked(AchievementId.Tirador, MedalTier.Silver));         // repetido
                domain.Publish(new AchievementUnlocked(AchievementId.Furia, MedalTier.Bronze));           // espera
                domain.Publish(new AchievementUnlocked(AchievementId.Medico, MedalTier.Silver));          // cola llena
                Assert.That(controller.Pending, Is.EqualTo(2));
                Assert.That(controller.DroppedCount, Is.EqualTo(1));
                Assert.That(log.Warnings.Count, Is.GreaterThanOrEqualTo(1));
                for (int i = 0; i < 100; i++)
                {
                    Step(clock, controller, 0.1f);
                }

                Assert.That(medals.Count, Is.EqualTo(3));
                Assert.That(medals.Items.ConvertAll(m => m.Id), Is.EqualTo(new[] { AchievementId.PrimeraSangre, AchievementId.Tirador, AchievementId.Furia }));
            }
        }

        [Test]
        public void UnknownAchievement_IsIgnored()
        {
            var log = new ListLog();
            var domain = new DomainBus(log);
            var cues = new CueBus(log);
            var clock = new ManualClock();
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(cues, clock))
            using (new Lg09_MedallaLogroController(domain, cues, clock, log, Lg09_MedallaLogroControllerSettings.CreateDefault()))
            {
                domain.Publish(new AchievementUnlocked((AchievementId)42, MedalTier.Gold));
                Assert.That(medals.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Queue_IsAFixedRing_InOrder()
        {
            var queue = new Lg09_MedalQueue(3);
            Assert.That(queue.TryEnqueue(AchievementId.Apagon, MedalTier.Silver), Is.True);
            Assert.That(queue.TryEnqueue(AchievementId.Apagon, MedalTier.Silver), Is.False);
            Assert.That(queue.TryEnqueue(AchievementId.Medico, MedalTier.Silver), Is.True);
            Assert.That(queue.TryDequeue(out AchievementId first, out _), Is.True);
            Assert.That(first, Is.EqualTo(AchievementId.Apagon));
            Assert.That(queue.TryEnqueue(AchievementId.Veterano, MedalTier.Gold), Is.True);
            Assert.That(queue.TryEnqueue(AchievementId.Furia, MedalTier.Bronze), Is.True);
            Assert.That(queue.TryEnqueue(AchievementId.Tirador, MedalTier.Silver), Is.False, "llena");
            var order = new List<AchievementId>();
            while (queue.TryDequeue(out AchievementId id, out _))
            {
                order.Add(id);
            }

            Assert.That(order, Is.EqualTo(new[] { AchievementId.Medico, AchievementId.Veterano, AchievementId.Furia }));
            Assert.That(queue.Count, Is.EqualTo(0));
        }

        [Test]
        public void Settings_Resolved_ReplacesInvalidValues()
        {
            var bad = new Lg09_MedallaLogroControllerSettings { SlotSeconds = float.NaN, MaxQueue = 0, Volume01 = 2f, GoldPitch = -1f };
            Lg09_MedallaLogroControllerSettings r = bad.Resolved();
            Assert.That(r.SlotSeconds, Is.EqualTo(Lg09_MedallaLogroControllerSettings.DefaultSlotSeconds));
            Assert.That(r.MaxQueue, Is.EqualTo(Lg09_MedallaLogroControllerSettings.DefaultMaxQueue));
            Assert.That(r.Volume01, Is.EqualTo(Lg09_MedallaLogroControllerSettings.DefaultVolume01));
            Assert.That(r.GoldPitch, Is.EqualTo(Lg09_MedallaLogroControllerSettings.DefaultGoldPitch));
        }

        [Test]
        public void Slot_CoversTheViewTimeOnScreen()
        {
            Assert.That(Lg09_MedallaLogroControllerSettings.DefaultSlotSeconds, Is.GreaterThanOrEqualTo(Lg09_MedallaLogroMath.DefaultOnScreenSeconds));
        }

        // ------------------------------------------------------------------ modelos reales de WP-11

        [Test]
        public void EveryRecipe_UnlocksItsAchievement_ThroughTheRealModels()
        {
            var failures = new List<string>();
            for (int i = 0; i < Lg09_MedallaLogroCatalog.Count; i++)
            {
                var id = (AchievementId)i;
                var log = new ListLog();
                using (Scope scope = ScopeBuilder.Build(GameInstallers.CreateDefaults(), new Lg07Lg09_Ports(), 5, log))
                using (var unlocked = new Lg07Lg09_FactLog<AchievementUnlocked>(scope.Domain))
                {
                    Lg09_AchievementRecipes.AnnouncePlayer(scope.Domain);
                    Lg09_AchievementRecipes.Publish(scope.Domain, id, i, Vector3.zero);
                    for (int k = 0; k < 20; k++)
                    {
                        scope.Tick(0.1f);
                    }

                    List<AchievementId> ids = unlocked.Items.ConvertAll(u => u.Id);
                    if (!ids.Contains(id))
                    {
                        failures.Add(id + ": no se desbloqueó (salieron: " + string.Join(", ", ids) + ")");
                    }
                    else if (unlocked.Items[ids.IndexOf(id)].Tier != AchievementModel.TierOf(id))
                    {
                        failures.Add(id + ": nivel distinto del de AchievementModel");
                    }

                    if (log.Errors.Count > 0)
                    {
                        failures.Add(id + ": errores en el registro: " + string.Join(" | ", log.Errors));
                    }
                }
            }

            Assert.That(failures, Is.Empty, string.Join("\n", failures));
        }

        [Test]
        public void StationInstallers_AreEnoughForTheTwelveRecipes()
        {
            var log = new ListLog();
            using (Scope scope = ScopeBuilder.Build(StationInstallers(), new Lg07Lg09_Ports(), 5, log))
            using (var unlocked = new Lg07Lg09_FactLog<AchievementUnlocked>(scope.Domain))
            {
                Lg09_AchievementRecipes.AnnouncePlayer(scope.Domain);
                for (int i = 0; i < Lg09_MedallaLogroCatalog.Count; i++)
                {
                    Lg09_AchievementRecipes.Publish(scope.Domain, (AchievementId)i, i, Vector3.zero);
                    scope.Tick(0.5f);
                }

                var ids = new HashSet<AchievementId>(unlocked.Items.ConvertAll(u => u.Id));
                Assert.That(ids.Count, Is.EqualTo(12), "salieron: " + string.Join(", ", ids));
                Assert.That(unlocked.Count, Is.EqualTo(12), "cada logro una sola vez");
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void AllTwelveAtOnce_TwelveMedals_EachOnce_NeverOverlapping()
        {
            var log = new ListLog();
            List<IInstaller> installers = StationInstallers();
            installers.Add(new Lg09_MedallaLogroEffectInstaller());
            using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(), 5, log))
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(scope.Cues, scope.Clock))
            using (var sounds = new Lg07Lg09_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                Lg09_AchievementRecipes.AnnouncePlayer(scope.Domain);
                for (int i = 0; i < Lg09_MedallaLogroCatalog.Count; i++)
                {
                    Lg09_AchievementRecipes.Publish(scope.Domain, (AchievementId)i, i, Vector3.zero);
                }

                for (int k = 0; k < 400; k++)
                {
                    scope.Tick(0.1f);
                }

                Assert.That(medals.Count, Is.EqualTo(12));
                Assert.That(new HashSet<AchievementId>(medals.Items.ConvertAll(m => m.Id)).Count, Is.EqualTo(12));
                for (int i = 1; i < medals.Count; i++)
                {
                    Assert.That(medals.Times[i] - medals.Times[i - 1], Is.GreaterThanOrEqualTo(Slot - 1e-3f), "medalla " + i);
                }

                Assert.That(sounds.Items.FindAll(s => s.Id == SoundId.MedalUnlock).Count, Is.EqualTo(12));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Gate_EffectOff_NoMedalAndNoSound()
        {
            var log = new ListLog();
            var tuning = new Lg07Lg09_FakeTuning().Set("LG-09", false, 1f);
            List<IInstaller> installers = StationInstallers();
            installers.Add(new Lg09_MedallaLogroEffectInstaller());
            using (Scope scope = ScopeBuilder.Build(installers, new Lg07Lg09_Ports(r => r.Register<IEffectTuning>(tuning)), 5, log))
            using (var medals = new Lg07Lg09_CueLog<MedalToastCue>(scope.Cues, scope.Clock))
            using (var sounds = new Lg07Lg09_CueLog<SoundCue>(scope.Cues, scope.Clock))
            using (var unlocked = new Lg07Lg09_FactLog<AchievementUnlocked>(scope.Domain))
            {
                Lg09_AchievementRecipes.AnnouncePlayer(scope.Domain);
                Lg09_AchievementRecipes.Publish(scope.Domain, AchievementId.Cazatanques, 0, Vector3.zero);
                scope.Tick(3f);
                Assert.That(unlocked.Count, Is.EqualTo(1), "el logro se desbloquea igual (el modelo no pasa por la compuerta)");
                Assert.That(medals.Count, Is.EqualTo(0));
                Assert.That(sounds.Count, Is.EqualTo(0));
            }
        }

        // ------------------------------------------------------------------ escenario

        [Test]
        public void Scenario_ThreeLoops_ShowTheTwelve_AndEachLoopHasTheThreeTiers()
        {
            var seen = new HashSet<AchievementId>();
            for (int loop = 0; loop < 3; loop++)
            {
                var tiers = new HashSet<MedalTier>();
                for (int step = 0; step < Lg09_MedallaLogroScenario.PerLoop; step++)
                {
                    AchievementId id = Lg09_MedallaLogroScenario.AchievementFor(loop, step);
                    seen.Add(id);
                    tiers.Add(AchievementModel.TierOf(id));
                }

                Assert.That(tiers.Count, Is.EqualTo(3), "vuelta " + loop);
            }

            Assert.That(seen.Count, Is.EqualTo(12));
            float last = Lg09_MedallaLogroScenario.FirstAt + (Lg09_MedallaLogroScenario.PerLoop - 1) * Lg09_MedallaLogroScenario.Spacing;
            Assert.That(last + Lg09_MedallaLogroMath.DefaultOnScreenSeconds, Is.LessThanOrEqualTo(10f), "la última medalla termina dentro del loop de 10 s");
            Assert.That(Lg09_MedallaLogroScenario.Spacing, Is.GreaterThanOrEqualTo(Slot));
        }

        // ------------------------------------------------------------------ línea de tiempo y catálogo

        [Test]
        public void Timeline_AppearsSpinsOneAndAHalfSweepsAndLeaves()
        {
            float total = Lg09_MedallaLogroMath.DefaultOnScreenSeconds;
            float appear = Lg09_MedallaLogroMath.DefaultAppearSeconds;
            float leave = Lg09_MedallaLogroMath.DefaultDisappearSeconds;
            Assert.That(Lg09_MedallaLogroMath.Appear01(-0.01f, total, appear, leave), Is.EqualTo(0f));
            Assert.That(Lg09_MedallaLogroMath.Appear01(0f, total, appear, leave), Is.EqualTo(0f));
            Assert.That(Lg09_MedallaLogroMath.Appear01(total * 0.5f, total, appear, leave), Is.EqualTo(1f));
            Assert.That(Lg09_MedallaLogroMath.Appear01(total, total, appear, leave), Is.EqualTo(0f));
            Assert.That(Lg09_MedallaLogroMath.Visible(total, total), Is.False);

            float spin0 = Lg09_MedallaLogroMath.Spin(0f, Lg09_MedallaLogroMath.DefaultSpinSeconds, Lg09_MedallaLogroMath.DefaultSpinTurns);
            float spinEnd = Lg09_MedallaLogroMath.Spin(Lg09_MedallaLogroMath.DefaultSpinSeconds, Lg09_MedallaLogroMath.DefaultSpinSeconds, Lg09_MedallaLogroMath.DefaultSpinTurns);
            Assert.That(Lg09_MedallaLogroMath.TurnsOf(spin0), Is.EqualTo(1.5f).Within(1e-4f), "vuelta y media");
            Assert.That(spinEnd, Is.EqualTo(0f).Within(1e-5f), "termina de frente");

            float s = Lg09_MedallaLogroMath.DefaultSweepStartSeconds;
            Assert.That(Lg09_MedallaLogroMath.Sweep01(s - 0.1f, s, Lg09_MedallaLogroMath.DefaultSweepSeconds), Is.EqualTo(0f));
            Assert.That(Lg09_MedallaLogroMath.Sweep01(s + Lg09_MedallaLogroMath.DefaultSweepSeconds, s, Lg09_MedallaLogroMath.DefaultSweepSeconds), Is.EqualTo(1f));
            Assert.That(s + Lg09_MedallaLogroMath.DefaultSweepSeconds, Is.LessThan(total - leave), "el barrido termina antes de irse");
        }

        [Test]
        public void Medal_SitsTopRight_OutsideTheCentralArea()
        {
            foreach (float aspect in new[] { 4f / 3f, 16f / 9f, 21f / 9f })
            {
                Vector2 v = Lg09_MedallaLogroMath.Viewport(Lg09_MedallaLogroMath.DefaultCameraLocalPosition, 60f, aspect);
                Assert.That(v.x, Is.GreaterThan(0.5f).And.LessThan(1f), "aspecto " + aspect);
                Assert.That(v.y, Is.GreaterThan(0.5f).And.LessThan(1f), "aspecto " + aspect);
                Assert.That(Lg09_MedallaLogroMath.InCentralArea(v, 0.4f), Is.False, "aspecto " + aspect);
            }
        }

        [Test]
        public void Catalog_TwelveNamesEmblemsAndLevels()
        {
            var names = new HashSet<string>();
            for (int i = 0; i < Lg09_MedallaLogroCatalog.Count; i++)
            {
                var id = (AchievementId)i;
                string name = Lg09_MedallaLogroCatalog.SpanishName(id);
                Assert.That(name, Is.Not.Empty, id.ToString());
                names.Add(name);
                int emblem = (int)Lg09_MedallaLogroCatalog.EmblemOf(id);
                Assert.That(emblem, Is.InRange(0, Lg09_MedallaLogroCatalog.EmblemCount - 1));
            }

            Assert.That(names.Count, Is.EqualTo(12));
            Assert.That(Lg09_MedallaLogroCatalog.SpanishName(AchievementId.Medico), Is.EqualTo("Médico de combate"));
            Assert.That(Lg09_MedallaLogroCatalog.LevelValue(MedalTier.Bronze), Is.EqualTo(0f));
            Assert.That(Lg09_MedallaLogroCatalog.LevelValue(MedalTier.Silver), Is.EqualTo(1f));
            Assert.That(Lg09_MedallaLogroCatalog.LevelValue(MedalTier.Gold), Is.EqualTo(2f));
            Assert.That(Lg09_MedallaLogroCatalog.SpanishName((AchievementId)99), Is.Empty);
        }

        [Test]
        public void Catalog_UsesTheTextProvider_WhenThereIsOne()
        {
            var text = new UpperText();
            Assert.That(Lg09_MedallaLogroCatalog.DisplayName(AchievementId.Furia, text), Is.EqualTo("FURIA"));
            Assert.That(Lg09_MedallaLogroCatalog.DisplayName(AchievementId.Furia, null), Is.EqualTo("Furia"));
        }

        [Test]
        public void Installer_KeyOrderAndCode_MatchTheRoster()
        {
            var installer = new Lg09_MedallaLogroEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-09"));
            Assert.That(installer.Order, Is.InRange(100, 199));
            Assert.That(EffectRoster.TryFindByNumber(38, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Code, Is.EqualTo(installer.EffectCode));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
        }

        private static List<IInstaller> StationInstallers()
        {
            return new List<IInstaller>
            {
                new VitalsMirrorInstaller(), new HitAttributionInstaller(), new StreakMirrorInstaller(),
                new ObjectiveMirrorInstaller(), new DestructibleMirrorInstaller(), new AchievementInstaller(),
            };
        }

        private static void Step(ManualClock clock, Lg09_MedallaLogroController controller, float seconds)
        {
            clock.Advance(seconds);
            controller.Tick(seconds);
        }

        private sealed class UpperText : ITextProvider
        {
            public event System.Action Changed
            {
                add { }
                remove { }
            }

            public string Text(string spanish)
            {
                return spanish.ToUpperInvariant();
            }
        }
    }
}
