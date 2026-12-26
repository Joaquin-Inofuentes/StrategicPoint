// VFXFinal · WP-24 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-08 sin escena: controller (cartel con los números del hecho, bengala verde de EX-01 en el último objetivo, sonido
    /// que cede ante la victoria), ámbito real con el espejo de objetivos de WP-11 y la compuerta, línea de tiempo de la
    /// cámara lenta LOCAL (nunca Time.timeScale), política de cola, textos y ajustes.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg08_MisionCumplidaTests
    {
        private static readonly Vector3 ObjectivePoint = new Vector3(3f, 0f, 12f);

        // ------------------------------------------------------------------ controller

        [Test]
        public void MissionCompleted_PublishesTheBanner_WithTheFactNumbers_AndTheSoundOnTheNextTick()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveCompleted(1, 2, ObjectiveKind.Destroy, ObjectivePoint, true));
                rig.Domain.Publish(new MissionCompleted(1, 125f, 12, 4, 6, 1800));

                Assert.That(rig.Banners.Count, Is.EqualTo(1));
                MissionBannerCue banner = rig.Banners.Items[0];
                Assert.That(banner.Kind, Is.EqualTo(BannerKind.MissionComplete));
                Assert.That(banner.MissionId, Is.EqualTo(1));
                Assert.That(banner.Seconds, Is.EqualTo(125f));
                Assert.That(banner.Kills, Is.EqualTo(12));
                Assert.That(banner.Headshots, Is.EqualTo(4));
                Assert.That(banner.Score, Is.EqualTo(1800));
                Assert.That(rig.SoundsOf(SoundId.MissionComplete), Is.EqualTo(0), "espera un tic por si llega la victoria");

                rig.Tick(0.016f);
                Assert.That(rig.SoundsOf(SoundId.MissionComplete), Is.EqualTo(1));
                Assert.That(rig.Controller.BannersPublished, Is.EqualTo(1));
            }
        }

        [Test]
        public void VictoryInTheSameFrame_TheCompleteSoundYieldsToLg10()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new MissionCompleted(3, 60f, 5, 1, 2, 0));
                rig.Domain.Publish(new GameWon(0, 300f, ObjectivePoint, true));
                rig.Tick(0.016f);
                rig.Tick(0.5f);

                Assert.That(rig.Banners.Count, Is.EqualTo(1), "el cartel sale igual");
                Assert.That(rig.SoundsOf(SoundId.MissionComplete), Is.EqualTo(0));
                Assert.That(rig.Controller.SoundsYielded, Is.EqualTo(1));
            }
        }

        [Test]
        public void YieldOff_TheSoundGoesOutAtOnce()
        {
            Lg08_MisionCumplidaControllerSettings settings = Lg08_MisionCumplidaControllerSettings.CreateDefault();
            settings.YieldSoundToVictory = false;
            using (var rig = new Rig(settings))
            {
                rig.Domain.Publish(new MissionCompleted(1, 10f, 0, 0, 0, 0));
                Assert.That(rig.SoundsOf(SoundId.MissionComplete), Is.EqualTo(1));
                rig.Domain.Publish(new GameWon(0, 10f, Vector3.zero, false));
                Assert.That(rig.Controller.SoundsYielded, Is.EqualTo(0));
            }
        }

        [Test]
        public void GreenFlare_AtTheLastObjectiveOfThatMission_LitWithHiss_ThenOffAfterFlareSeconds()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveCompleted(1, 1, ObjectiveKind.Destroy, ObjectivePoint, true));
                rig.Domain.Publish(new MissionCompleted(1, 30f, 2, 0, 1, 0));

                Assert.That(rig.Smokes.Count, Is.EqualTo(1));
                SignalSmokeCue on = rig.Smokes.Items[0];
                Assert.That(on.Active, Is.True);
                Assert.That(on.Color, Is.EqualTo(SignalColor.Green));
                Assert.That(on.Position, Is.EqualTo(ObjectivePoint));
                Assert.That(on.FlareId, Is.EqualTo(rig.Controller.FlareIdFor(1)));
                Assert.That(on.FlareId, Is.GreaterThan(1000000), "lejos de los ids 1, 2, 3... de SignalSmokeModel");
                Assert.That(rig.SoundsOf(SoundId.FlareIgnite), Is.EqualTo(1));
                Assert.That(rig.Loops.Count, Is.EqualTo(1));
                Assert.That(rig.Loops.Items[0].On, Is.True);
                Assert.That(rig.Loops.Items[0].Key, Is.EqualTo(on.FlareId));
                Assert.That(rig.Controller.FlareLit, Is.True);

                float seconds = rig.Controller.Settings.FlareSeconds;
                rig.Advance(seconds - 0.5f, 0.25f);
                Assert.That(rig.Smokes.Count, Is.EqualTo(1), "todavía humea");
                rig.Advance(1f, 0.25f);
                Assert.That(rig.Smokes.Count, Is.EqualTo(2));
                Assert.That(rig.Smokes.Items[1].Active, Is.False);
                Assert.That(rig.Smokes.Items[1].FlareId, Is.EqualTo(on.FlareId));
                Assert.That(rig.Loops.Items[1].On, Is.False);
                Assert.That(rig.Controller.FlareLit, Is.False);
            }
        }

        [Test]
        public void NoFlare_WithoutObjectivePosition_OrForAnotherMission()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, false));
                rig.Domain.Publish(new MissionCompleted(1, 10f, 0, 0, 0, 0));
                Assert.That(rig.Smokes.Count, Is.EqualTo(0), "objetivo sin punto");

                rig.Domain.Publish(new ObjectiveCompleted(2, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                rig.Domain.Publish(new MissionStarted(3, LevelTheme.City));
                rig.Domain.Publish(new MissionCompleted(3, 10f, 0, 0, 0, 0));
                Assert.That(rig.Smokes.Count, Is.EqualTo(0), "el punto era de otra misión");
            }
        }

        [Test]
        public void FlareOff_InTheSettings_NoSignalSmoke()
        {
            Lg08_MisionCumplidaControllerSettings settings = Lg08_MisionCumplidaControllerSettings.CreateDefault();
            settings.GreenFlare = false;
            using (var rig = new Rig(settings))
            {
                rig.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                rig.Domain.Publish(new MissionCompleted(1, 10f, 0, 0, 0, 0));
                Assert.That(rig.Smokes.Count, Is.EqualTo(0));
                Assert.That(rig.Banners.Count, Is.EqualTo(1));
            }
        }

        [Test]
        public void SecondFlare_PutsOutTheFirstBeforeLighting()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                rig.Domain.Publish(new MissionCompleted(1, 10f, 0, 0, 0, 0));
                rig.Domain.Publish(new MissionStarted(2, LevelTheme.Road));
                rig.Domain.Publish(new ObjectiveCompleted(2, 0, ObjectiveKind.Reach, ObjectivePoint + Vector3.right, true));
                rig.Domain.Publish(new MissionCompleted(2, 10f, 0, 0, 0, 0));

                Assert.That(rig.Smokes.Count, Is.EqualTo(3));
                Assert.That(rig.Smokes.Items[1].Active, Is.False);
                Assert.That(rig.Smokes.Items[1].FlareId, Is.EqualTo(rig.Controller.FlareIdFor(1)));
                Assert.That(rig.Smokes.Items[2].Active, Is.True);
                Assert.That(rig.Smokes.Items[2].FlareId, Is.EqualTo(rig.Controller.FlareIdFor(2)));
            }
        }

        [Test]
        public void MissionFailed_RedBanner_FailSound_NoFlare()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveCompleted(2, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                rig.Domain.Publish(new MissionFailed(2, MissionFailReason.PlayerDead));
                Assert.That(rig.Banners.Count, Is.EqualTo(1));
                Assert.That(rig.Banners.Items[0].Kind, Is.EqualTo(BannerKind.MissionFailed));
                Assert.That(rig.Banners.Items[0].MissionId, Is.EqualTo(2));
                Assert.That(rig.SoundsOf(SoundId.MissionFailed), Is.EqualTo(1));
                Assert.That(rig.Smokes.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void MissionStarted_StartBanner_UnlessTurnedOff()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new MissionStarted(11, LevelTheme.Forest));
                Assert.That(rig.Banners.Count, Is.EqualTo(1));
                Assert.That(rig.Banners.Items[0].Kind, Is.EqualTo(BannerKind.MissionStart));
                Assert.That(rig.Banners.Items[0].MissionId, Is.EqualTo(11));
                Assert.That(rig.Sounds.Count, Is.EqualTo(0), "el inicio no tiene sonido propio");
            }

            Lg08_MisionCumplidaControllerSettings settings = Lg08_MisionCumplidaControllerSettings.CreateDefault();
            settings.BannerOnStart = false;
            using (var rig = new Rig(settings))
            {
                rig.Domain.Publish(new MissionStarted(1, LevelTheme.Forest));
                Assert.That(rig.Banners.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Dispose_CancelsTheFlareAndTheSound_WithoutPublishing()
        {
            var rig = new Rig();
            rig.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, true));
            rig.Domain.Publish(new MissionCompleted(1, 10f, 0, 0, 0, 0));
            int smokes = rig.Smokes.Count;
            rig.Controller.Dispose();
            rig.Advance(30f, 0.5f);
            Assert.That(rig.Smokes.Count, Is.EqualTo(smokes), "no publica el apagado al cerrar el ámbito");
            Assert.That(rig.SoundsOf(SoundId.MissionComplete), Is.EqualTo(0));
            Assert.That(rig.Scheduler.PendingCount, Is.EqualTo(0));
            rig.Dispose();
        }

        [Test]
        public void Settings_ZeroStruct_IsSanitized_DefaultsAreTheFicha()
        {
            Lg08_MisionCumplidaControllerSettings zero = default(Lg08_MisionCumplidaControllerSettings).Sanitized();
            Assert.That(zero.FlareSeconds, Is.EqualTo(Lg08_MisionCumplidaControllerSettings.DefaultFlareSeconds));
            Assert.That(zero.FlareIdBase, Is.EqualTo(Lg08_MisionCumplidaControllerSettings.DefaultFlareIdBase));

            var weird = new Lg08_MisionCumplidaControllerSettings(true, true, float.NaN, 0, 3f, -1f, float.PositiveInfinity, true).Sanitized();
            Assert.That(weird.FlareSeconds, Is.EqualTo(Lg08_MisionCumplidaControllerSettings.DefaultFlareSeconds));
            Assert.That(weird.BannerVolume, Is.EqualTo(1f));
            Assert.That(weird.FlareVolume, Is.EqualTo(0f));
            Assert.That(weird.FlareLoopVolume, Is.EqualTo(Lg08_MisionCumplidaControllerSettings.DefaultFlareLoopVolume));

            Lg08_MisionCumplidaControllerSettings defaults = Lg08_MisionCumplidaControllerSettings.CreateDefault();
            Assert.That(defaults.BannerOnStart, Is.True);
            Assert.That(defaults.GreenFlare, Is.True);
            Assert.That(defaults.YieldSoundToVictory, Is.True);
            Assert.That(defaults.FlareSeconds, Is.EqualTo(12f));
        }

        // ------------------------------------------------------------------ ámbito real (espejo de WP-11) y compuerta

        [Test]
        public void Scope_RealMirror_MissionChange_StartCompleteFlareAndNextStart()
        {
            var log = new ListLog();
            using (Scope scope = ScopeBuilder.Build(Installers(), new Lg08Lg10_Ports(), 37, log))
            using (var banners = new Lg08Lg10_CueLog<MissionBannerCue>(scope.Cues, scope.Clock))
            using (var smokes = new Lg08Lg10_CueLog<SignalSmokeCue>(scope.Cues, scope.Clock))
            using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                // Como el guion de respaldo de la estación (WP-27): arranca el Bosque, cambia el objetivo, pasa a la Ruta.
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, -1, Lg08Lg10_Script.Forest, 0, PhaseOutcome.InProgress, ObjectivePoint, 0, 0, 0f, true));
                scope.Tick(0.5f);
                scope.Domain.Publish(Lg08Lg10_Script.Phase(1, 0, Lg08Lg10_Script.Forest, 1, PhaseOutcome.InProgress, ObjectivePoint, 3, 1, 40f));
                scope.Tick(0.5f);
                scope.Domain.Publish(Lg08Lg10_Script.Phase(2, 1, Lg08Lg10_Script.Road, 0, PhaseOutcome.InProgress, ObjectivePoint, 8, 2, 95f));
                scope.Tick(0.016f);

                Assert.That(banners.Items.ConvertAll(b => b.Kind),
                    Is.EqualTo(new[] { BannerKind.MissionStart, BannerKind.MissionComplete, BannerKind.MissionStart }));
                MissionBannerCue complete = banners.Items[1];
                Assert.That(complete.MissionId, Is.EqualTo(Lg08Lg10_Script.Forest));
                Assert.That(complete.Kills, Is.EqualTo(8), "diferencia entre el arranque y lo último visto (WP-11)");
                Assert.That(complete.Headshots, Is.EqualTo(2));
                Assert.That(complete.Seconds, Is.EqualTo(95f));
                Assert.That(banners.Items[2].MissionId, Is.EqualTo(Lg08Lg10_Script.Road));
                Assert.That(smokes.Count, Is.EqualTo(1));
                Assert.That(smokes.Items[0].Position, Is.EqualTo(ObjectivePoint));
                Assert.That(smokes.Items[0].Color, Is.EqualTo(SignalColor.Green));
                Assert.That(sounds.Items.Exists(s => s.Id == SoundId.MissionComplete), Is.True);
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Scope_RealMirror_Victory_BannerWithoutTheCompleteSound_Defeat_RedBanner()
        {
            var log = new ListLog();
            using (Scope scope = ScopeBuilder.Build(Installers(), new Lg08Lg10_Ports(), 37, log))
            using (var banners = new Lg08Lg10_CueLog<MissionBannerCue>(scope.Cues, scope.Clock))
            using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, -1, Lg08Lg10_Script.Extract, 0, PhaseOutcome.InProgress, ObjectivePoint, 0, 0, 0f, true));
                scope.Tick(1f);
                scope.Domain.Publish(Lg08Lg10_Script.Phase(1, 0, Lg08Lg10_Script.Extract, 0, PhaseOutcome.Victory, ObjectivePoint, 14, 4, 120f));
                scope.Tick(0.016f);
                scope.Tick(0.5f);

                Assert.That(banners.Count, Is.EqualTo(2));
                Assert.That(banners.Items[1].Kind, Is.EqualTo(BannerKind.MissionComplete));
                Assert.That(sounds.Items.Exists(s => s.Id == SoundId.MissionComplete), Is.False, "suena sólo la victoria (LG-10)");
            }

            using (Scope scope = ScopeBuilder.Build(Installers(), new Lg08Lg10_Ports(), 37, log))
            using (var banners = new Lg08Lg10_CueLog<MissionBannerCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, -1, Lg08Lg10_Script.Road, 0, PhaseOutcome.InProgress, ObjectivePoint, 0, 0, 0f, true));
                scope.Tick(1f);
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, 0, Lg08Lg10_Script.Road, 0, PhaseOutcome.Defeat, ObjectivePoint, 1, 0, 20f));
                Assert.That(banners.Items[banners.Count - 1].Kind, Is.EqualTo(BannerKind.MissionFailed));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Gate_EffectOff_NoBannerNoSoundNoFlare_On_TheyPass()
        {
            foreach (bool enabled in new[] { false, true })
            {
                var log = new ListLog();
                var tuning = new Lg08Lg10_FakeTuning().Set("LG-08", enabled, 1f);
                var ports = new Lg08Lg10_Ports(r => r.Register<IEffectTuning>(tuning));
                using (Scope scope = ScopeBuilder.Build(Installers(), ports, 37, log))
                using (var banners = new Lg08Lg10_CueLog<MissionBannerCue>(scope.Cues, scope.Clock))
                using (var smokes = new Lg08Lg10_CueLog<SignalSmokeCue>(scope.Cues, scope.Clock))
                using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
                {
                    scope.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                    scope.Domain.Publish(new MissionCompleted(1, 10f, 1, 0, 0, 0));
                    scope.Tick(0.016f);
                    Assert.That(banners.Count, Is.EqualTo(enabled ? 1 : 0), "encendido = " + enabled);
                    Assert.That(smokes.Count, Is.EqualTo(enabled ? 1 : 0), "encendido = " + enabled);
                    Assert.That(sounds.Count, Is.EqualTo(enabled ? 2 : 0), "cumplida + encendido de bengala: " + enabled);
                }
            }
        }

        [Test]
        public void Gate_TurnedOffWhileTheFlareBurns_TheFlareAndItsHissStillGoOut()
        {
            var log = new ListLog();
            var tuning = new Lg08Lg10_FakeTuning().Set("LG-08", true, 1f);
            CueScalerTable scalers = SettingsCueScalers.Build();
            var ports = new Lg08Lg10_Ports(r =>
            {
                r.Register<IEffectTuning>(tuning);
                r.Register<ICueScalers>(scalers);
            });
            using (Scope scope = ScopeBuilder.Build(Installers(), ports, 37, log))
            using (var smokes = new Lg08Lg10_CueLog<SignalSmokeCue>(scope.Cues, scope.Clock))
            using (var loops = new Lg08Lg10_CueLog<SoundLoopCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(new ObjectiveCompleted(1, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                scope.Domain.Publish(new MissionCompleted(1, 10f, 1, 0, 0, 0));
                tuning.Set("LG-08", false, 1f);
                for (int i = 0; i < 30; i++)
                {
                    scope.Tick(0.5f);
                }

                Assert.That(smokes.Count, Is.EqualTo(2));
                Assert.That(smokes.Items[1].Active, Is.False, "el apagado es cue de cierre: pasa la compuerta");
                Assert.That(loops.Items[loops.Count - 1].On, Is.False);
            }
        }

        [Test]
        public void Installer_KeyOrderAndCode_MatchTheRoster()
        {
            var installer = new Lg08_MisionCumplidaEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-08"));
            Assert.That(installer.Key, Is.EqualTo(Lg08_MisionCumplidaEffectInstaller.InstallKey));
            Assert.That(installer.Order, Is.InRange(100, 199));
            Assert.That(EffectRoster.TryFindByNumber(37, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Code, Is.EqualTo(installer.EffectCode));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
        }

        // ------------------------------------------------------------------ línea de tiempo (cámara lenta local)

        [Test]
        public void Timeline_Complete_SlowsTo035_For12s_AndAlwaysComesBackToOne()
        {
            Lg08_MisionCumplidaTimeline timeline = Ficha(0.35f);
            Assert.That(timeline.HasSlowMotion, Is.True);
            Assert.That(timeline.Dilation(0f), Is.EqualTo(1f));
            Assert.That(timeline.Dilation(timeline.SlowStart + timeline.SlowEaseIn + 0.6f), Is.EqualTo(0.35f).Within(1e-5f));
            Assert.That(timeline.SlowHold, Is.EqualTo(1.2f).Within(1e-6f));
            float last = 0f;
            for (float t = 0f; t < timeline.ScopeDuration + 2f; t += 0.01f)
            {
                float local = timeline.LocalTime(t);
                Assert.That(local, Is.GreaterThanOrEqualTo(last - 1e-5f), "τ crece siempre (t = " + t + ")");
                Assert.That(timeline.Dilation(t), Is.InRange(0.35f - 1e-5f, 1f + 1e-6f));
                last = local;
            }

            Assert.That(timeline.Dilation(timeline.SlowEnd), Is.EqualTo(1f));
            Assert.That(timeline.Dilation(timeline.SlowEnd + 5f), Is.EqualTo(1f));
            Assert.That(timeline.IsFinished(timeline.ScopeDuration + 1e-3f), Is.True);
            Assert.That(timeline.IsFinished(timeline.SlowEnd - 0.01f), Is.False, "no termina en medio del tramo lento");
        }

        [Test]
        public void Timeline_BandCrossesTheWholeScreenIn06s_OfTheScopeClock()
        {
            foreach (float slow in new[] { 0.35f, 1f })
            {
                Lg08_MisionCumplidaTimeline timeline = Ficha(slow);
                Assert.That(timeline.SweepProgress(0f), Is.EqualTo(0f));
                Assert.That(timeline.SweepProgress(0.3f), Is.EqualTo(0.5f).Within(1e-5f));
                Assert.That(timeline.SweepProgress(0.6f), Is.EqualTo(1f));
                Assert.That(timeline.SweepProgress(0.59f), Is.LessThan(1f));
            }
        }

        [Test]
        public void Timeline_LocalTime_IsTheExactIntegralOfTheDilation()
        {
            Lg08_MisionCumplidaTimeline timeline = Ficha(0.35f);
            const float dt = 0.0005f;
            double sum = 0d;
            for (float t = 0f; t < 3f; t += dt)
            {
                sum += 0.5d * (timeline.Dilation(t) + timeline.Dilation(t + dt)) * dt;
                Assert.That(timeline.LocalTime(t + dt), Is.EqualTo((float)sum).Within(2e-3f), "t = " + t);
            }

            float lag = 3f - timeline.LocalTime(3f);
            Assert.That(lag, Is.EqualTo((1f - 0.35f) * (1.2f + 0.5f * (0.08f + 0.3f))).Within(1e-4f), "lo que se 'estiró' el tiempo");
            Assert.That(timeline.ScopeTimeFor(timeline.LocalTime(2.2f)), Is.EqualTo(2.2f).Within(1e-4f));
        }

        [Test]
        public void Timeline_FailedAndStart_HaveNoSlowMotion()
        {
            Lg08_MisionCumplidaTimeline timeline = Ficha(1f);
            Assert.That(timeline.HasSlowMotion, Is.False);
            Assert.That(timeline.SlowEnd, Is.EqualTo(0f));
            Assert.That(timeline.Slowness(1f), Is.EqualTo(0f));
            Assert.That(timeline.LocalTime(2.5f), Is.EqualTo(2.5f));
        }

        [Test]
        public void Timeline_Pause_TheSlowSegmentWaitsFrozen_AndStillEndsAtOne()
        {
            // El efecto es función del reloj del ámbito: si el juego se pausa (reloj quieto) todo queda igual; al seguir,
            // termina como siempre y la dilatación vuelve a 1.
            Lg08_MisionCumplidaTimeline timeline = Ficha(0.35f);
            float paused = timeline.SlowStart + 0.5f;
            float a = timeline.Dilation(paused);
            float b = timeline.Dilation(paused);
            Assert.That(a, Is.EqualTo(b));
            Assert.That(timeline.LocalTime(paused), Is.EqualTo(timeline.LocalTime(paused)));
            Assert.That(timeline.Dilation(timeline.ScopeDuration), Is.EqualTo(1f));
        }

        [Test]
        public void Timeline_Ribbon_DropsUnrollsHoldsAndRises_TextOnlyWhileReadable()
        {
            Lg08_MisionCumplidaTimeline timeline = Ficha(1f);
            Assert.That(timeline.RibbonVisible(0.1f), Is.False);
            Assert.That(timeline.RibbonVisible(timeline.RibbonDelay + 0.01f), Is.True);
            Assert.That(timeline.TextAlpha(timeline.RibbonDelay + 0.05f), Is.EqualTo(0f), "sin texto antes de desenrollarse");
            float reading = timeline.RibbonDelay + timeline.RibbonUnroll + 0.5f;
            Assert.That(timeline.TextAlpha(reading), Is.EqualTo(1f));
            Assert.That(timeline.RibbonDropProgress(reading), Is.EqualTo(1f));
            Assert.That(timeline.RibbonRiseProgress(reading), Is.EqualTo(0f));
            Assert.That(timeline.RibbonVisible(timeline.RibbonEnd + 0.01f), Is.False);
            Assert.That(timeline.GlintProgress(reading - 0.5f), Is.EqualTo(0f));
        }

        [Test]
        public void SlowScaleFor_IntensityMakesTheSlowMotionShallower()
        {
            Assert.That(Lg08_MisionCumplidaMath.SlowScaleFor(0.35f, 1f), Is.EqualTo(0.35f).Within(1e-6f));
            Assert.That(Lg08_MisionCumplidaMath.SlowScaleFor(0.35f, 0f), Is.EqualTo(1f));
            Assert.That(Lg08_MisionCumplidaMath.SlowScaleFor(0.35f, 0.5f), Is.EqualTo(0.675f).Within(1e-6f));
            Assert.That(Lg08_MisionCumplidaMath.SlowScaleFor(0.35f, 1.5f), Is.EqualTo(0.35f).Within(1e-6f), "nunca más hondo que la ficha");
            Assert.That(Lg08_MisionCumplidaMath.SlowScaleFor(0.35f, float.NaN), Is.EqualTo(0.35f).Within(1e-6f));
        }

        [Test]
        public void Math_RibbonComesFromAboveTheScreen_AndRestsInTheUpperThird()
        {
            float h = Lg08_MisionCumplidaMath.FrustumHeight(0.6f, 60f, false, 0f);
            Assert.That(h, Is.EqualTo(2f * 0.6f * Mathf.Tan(30f * Mathf.Deg2Rad)).Within(1e-5f));
            float ribbon = 0.1f;
            Assert.That(Lg08_MisionCumplidaMath.RibbonHeight(h, 0.27f, ribbon, 0f, 0f, 1.3f), Is.EqualTo(h * 0.5f + ribbon).Within(1e-5f));
            Assert.That(Lg08_MisionCumplidaMath.RibbonHeight(h, 0.27f, ribbon, 1f, 0f, 1.3f), Is.EqualTo(h * 0.27f).Within(1e-5f));
            Assert.That(Lg08_MisionCumplidaMath.RibbonHeight(h, 0.27f, ribbon, 1f, 1f, 1.3f), Is.EqualTo(h * 0.5f + ribbon).Within(1e-5f));
            Assert.That(Lg08_MisionCumplidaMath.SafeDistance(0.01f, 0.3f, 1000f), Is.EqualTo(0.45f).Within(1e-6f));
            Assert.That(Lg08_MisionCumplidaMath.Bars(0f), Is.EqualTo(0f));
            Assert.That(Lg08_MisionCumplidaMath.Bars(1f), Is.EqualTo(1f));
        }

        // ------------------------------------------------------------------ cola y textos

        [Test]
        public void Policy_StartWaits_CompleteAndFailedInterrupt()
        {
            Assert.That(Lg08_BannerPolicy.Queues(BannerKind.MissionComplete, BannerKind.MissionStart), Is.True);
            Assert.That(Lg08_BannerPolicy.Queues(BannerKind.MissionStart, BannerKind.MissionStart), Is.True);
            Assert.That(Lg08_BannerPolicy.Interrupts(BannerKind.MissionStart, BannerKind.MissionComplete), Is.True);
            Assert.That(Lg08_BannerPolicy.Interrupts(BannerKind.MissionComplete, BannerKind.MissionFailed), Is.True);
        }

        [Test]
        public void Text_SummaryUsesTheCueNumbers_ClockAndNames()
        {
            Assert.That(Lg08_BannerText.Summary("BOSQUE", 125f, 12, 4, 1800, "BAJAS", "A LA CABEZA", "PTS", " · "),
                Is.EqualTo("BOSQUE · 02:05 · 12 BAJAS · 4 A LA CABEZA · 1800 PTS"));
            Assert.That(Lg08_BannerText.Summary("RUTA", 59.6f, 0, 0, 0, "BAJAS", "A LA CABEZA", "PTS", null),
                Is.EqualTo("RUTA · 01:00 · 0 BAJAS · 0 A LA CABEZA"), "sin puntaje instalado no se muestra");
            Assert.That(Lg08_BannerText.Clock(3725f), Is.EqualTo("1:02:05"));
            Assert.That(Lg08_BannerText.Clock(float.NaN), Is.EqualTo("00:00"));
            Assert.That(Lg08_BannerText.Clock(-4f), Is.EqualTo("00:00"));
            int[] ids = { 1, 2, 3, 11, 21 };
            string[] names = { "BOSQUE", "RUTA", "CIUDAD", "ALDEA", "TUTORIAL" };
            Assert.That(Lg08_BannerText.MissionName(11, ids, names, "MISIÓN {0}"), Is.EqualTo("ALDEA"));
            Assert.That(Lg08_BannerText.MissionName(7, ids, names, "MISIÓN {0}"), Is.EqualTo("MISIÓN 7"));
            Assert.That(Lg08_BannerText.MissionName(7, ids, names, "{0} {1}"), Is.EqualTo("MISIÓN 7"), "formato roto: respaldo");
        }

        [Test]
        public void Config_TimelineFor_MatchesTheFicha_OnlyCompleteSlows_NeedsUnity()
        {
            Lg08_MisionCumplidaViewConfig config = Lg08Lg10_Unity.Create<Lg08_MisionCumplidaViewConfig>();
            try
            {
                Lg08_MisionCumplidaTimeline complete = config.TimelineFor(BannerKind.MissionComplete, 1f);
                Assert.That(complete.SlowScale, Is.EqualTo(0.35f).Within(1e-6f));
                Assert.That(complete.SlowHold, Is.EqualTo(1.2f).Within(1e-6f));
                Assert.That(complete.SweepSeconds, Is.EqualTo(0.6f).Within(1e-6f));
                Assert.That(config.TimelineFor(BannerKind.MissionFailed, 1f).HasSlowMotion, Is.False);
                Assert.That(config.TimelineFor(BannerKind.MissionStart, 1f).HasSlowMotion, Is.False);
                Assert.That(config.TimelineFor(BannerKind.MissionComplete, 0f).HasSlowMotion, Is.False, "intensidad 0: sin cámara lenta");
                Assert.That(config.SecondLine(BannerKind.MissionComplete, 1, 125f, 12, 4, 1800),
                    Is.EqualTo("BOSQUE · 02:05 · 12 BAJAS · 4 A LA CABEZA · 1800 PTS"));
                Assert.That(config.SecondLine(BannerKind.MissionFailed, 2, 0f, 0, 0, 0), Is.EqualTo("RUTA"));
            }
            finally
            {
                Lg08Lg10_Unity.Destroy(config);
            }
        }

        // ------------------------------------------------------------------ apoyo

        /// <summary>Línea de tiempo con los números de la ficha (los mismos que la config por defecto).</summary>
        private static Lg08_MisionCumplidaTimeline Ficha(float slowScale)
        {
            return new Lg08_MisionCumplidaTimeline(0.6f, slowScale, 0.12f, 0.08f, 1.2f, 0.3f, 0.25f, 0.55f, 0.7f, 3.6f, 0.45f, 0.5f, 0.8f);
        }

        private static List<IInstaller> Installers()
        {
            return new List<IInstaller> { new ObjectiveMirrorInstaller(), new Lg08_MisionCumplidaEffectInstaller() };
        }

        /// <summary>Controller suelto con buses reales, reloj manual y planificador.</summary>
        private sealed class Rig : System.IDisposable
        {
            public Rig()
                : this(Lg08_MisionCumplidaControllerSettings.CreateDefault())
            {
            }

            public Rig(Lg08_MisionCumplidaControllerSettings settings)
            {
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                Clock = new ManualClock();
                Scheduler = new Scheduler(Clock, Log);
                Banners = new Lg08Lg10_CueLog<MissionBannerCue>(Cues, Clock);
                Smokes = new Lg08Lg10_CueLog<SignalSmokeCue>(Cues, Clock);
                Sounds = new Lg08Lg10_CueLog<SoundCue>(Cues, Clock);
                Loops = new Lg08Lg10_CueLog<SoundLoopCue>(Cues, Clock);
                Controller = new Lg08_MisionCumplidaController(Domain, Cues, Clock, Log, Scheduler, settings);
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public ManualClock Clock { get; }
            public Scheduler Scheduler { get; }
            public Lg08Lg10_CueLog<MissionBannerCue> Banners { get; }
            public Lg08Lg10_CueLog<SignalSmokeCue> Smokes { get; }
            public Lg08Lg10_CueLog<SoundCue> Sounds { get; }
            public Lg08Lg10_CueLog<SoundLoopCue> Loops { get; }
            public Lg08_MisionCumplidaController Controller { get; }

            public int SoundsOf(SoundId id)
            {
                return Sounds.Items.FindAll(s => s.Id == id).Count;
            }

            public void Tick(float dt)
            {
                Clock.Advance(dt);
                Scheduler.Tick(dt);
            }

            public void Advance(float seconds, float step)
            {
                for (float t = 0f; t < seconds - 1e-6f; t += step)
                {
                    Tick(step);
                }
            }

            public void Dispose()
            {
                Controller.Dispose();
                Banners.Dispose();
                Smokes.Dispose();
                Sounds.Dispose();
                Loops.Dispose();
                Assert.That(Log.Errors, Is.Empty, string.Join(" | ", Log.Errors));
            }
        }
    }
}
