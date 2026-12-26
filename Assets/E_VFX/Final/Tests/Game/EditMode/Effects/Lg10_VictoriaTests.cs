// VFXFinal · WP-24 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// LG-10 sin escena: controller (punto del final con respaldo, puntaje, sonidos de victoria y de cada bengala en los
    /// tiempos de la vista), ámbito real con el espejo de objetivos de WP-11 y la compuerta, línea de tiempo del monumento
    /// y del color, vuelo de las bengalas (llegan arriba justo al estallar), plan determinista, textos, ajustes y que la
    /// semilla capture el final completo dentro del loop de la estación.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg10_VictoriaTests
    {
        private static readonly Vector3 Extraction = new Vector3(-4f, 0.5f, 20f);
        private static readonly Vector3 ObjectivePoint = new Vector3(3f, 0f, 12f);

        // ------------------------------------------------------------------ controller

        [Test]
        public void GameWon_WithPoint_FinaleThere_WithTheScore_VictorySound_AndTheFlareSoundsScheduled()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new GameWon(5000, 300f, Extraction, true));

                Assert.That(rig.Finales.Count, Is.EqualTo(1));
                Assert.That(rig.Finales.Items[0].Position, Is.EqualTo(Extraction));
                Assert.That(rig.Finales.Items[0].Score, Is.EqualTo(5000));
                Assert.That(rig.SoundsOf(SoundId.Victory), Is.EqualTo(1));
                SoundCue victory = rig.Sounds.Items.Find(s => s.Id == SoundId.Victory);
                Assert.That(victory.Position, Is.EqualTo(Extraction));
                Assert.That(victory.Volume01, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultVictoryVolume));
                Assert.That(victory.Pitch, Is.EqualTo(1f));
                Assert.That(rig.Controller.FinaleCount, Is.EqualTo(1));
                Assert.That(rig.Controller.LastPosition, Is.EqualTo(Extraction));
                Assert.That(rig.Controller.PendingSounds, Is.EqualTo(2 * Lg10_VictoriaControllerSettings.DefaultFlareCount),
                    "salida y estallido de cada bengala");
                Assert.That(rig.SoundsOf(SoundId.FlareLaunch), Is.EqualTo(0), "nada sale antes de su tiempo");
            }
        }

        [Test]
        public void GameWon_WithoutPoint_UsesTheLastObjectiveWithPoint_ElseTheOriginWithAWarning()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new ObjectiveActivated(3, 0, ObjectiveKind.Reach, ObjectivePoint, true));
                rig.Domain.Publish(new ObjectiveCompleted(3, 0, ObjectiveKind.Reach, new Vector3(99f, 0f, 99f), false));
                rig.Domain.Publish(new GameWon(10, 60f, Vector3.zero, false));

                Assert.That(rig.Finales.Items[0].Position, Is.EqualTo(ObjectivePoint), "el objetivo sin punto no cuenta");
                Assert.That(rig.Log.Warnings, Is.Empty);
            }

            using (var rig = new Rig(expectWarning: true))
            {
                rig.Domain.Publish(new GameWon(10, 60f, new Vector3(5f, 5f, 5f), false));

                Assert.That(rig.Finales.Items[0].Position, Is.EqualTo(Vector3.zero));
                Assert.That(rig.Log.Warnings.Count, Is.EqualTo(1));
                StringAssert.Contains("GameWon sin punto", rig.Log.Warnings[0]);
            }
        }

        [Test]
        public void NegativeScore_IsClampedToZero()
        {
            using (var rig = new Rig())
            {
                rig.Domain.Publish(new GameWon(-250, 60f, Extraction, true));
                Assert.That(rig.Finales.Items[0].Score, Is.EqualTo(0));
            }
        }

        [Test]
        public void FlareSounds_LaunchAndBurst_AtThePlannedTimes_BurstUpHigh_WithMirroredPitch()
        {
            using (var rig = new Rig())
            {
                Lg10_VictoriaControllerSettings s = rig.Controller.Settings;
                rig.Domain.Publish(new GameWon(1, 60f, Extraction, true));
                rig.Advance(s.BurstTime(s.FlareCount - 1) + 0.1f, 0.01f);

                List<int> launches = rig.IndicesOf(SoundId.FlareLaunch);
                List<int> bursts = rig.IndicesOf(SoundId.FlareBurst);
                Assert.That(launches.Count, Is.EqualTo(s.FlareCount));
                Assert.That(bursts.Count, Is.EqualTo(s.FlareCount));
                for (int i = 0; i < s.FlareCount; i++)
                {
                    SoundCue launch = rig.Sounds.Items[launches[i]];
                    SoundCue burst = rig.Sounds.Items[bursts[i]];
                    Assert.That(rig.Sounds.Times[launches[i]], Is.InRange(s.LaunchTime(i) - 1e-4f, s.LaunchTime(i) + 0.0105f), "salida " + i);
                    Assert.That(rig.Sounds.Times[bursts[i]], Is.InRange(s.BurstTime(i) - 1e-4f, s.BurstTime(i) + 0.0105f), "estallido " + i);
                    Assert.That(launch.Position, Is.EqualTo(Extraction));
                    Assert.That(burst.Position, Is.EqualTo(Extraction + Vector3.up * s.BurstHeight));
                    Assert.That(launch.Pitch, Is.EqualTo(s.PitchFor(i)).Within(1e-6f));
                    Assert.That(burst.Pitch, Is.EqualTo(2f - s.PitchFor(i)).Within(1e-6f));
                    Assert.That(launch.Volume01, Is.EqualTo(s.LaunchVolume));
                    Assert.That(burst.Volume01, Is.EqualTo(s.BurstVolume));
                }

                Assert.That(rig.Controller.PendingSounds, Is.EqualTo(0));
            }
        }

        [Test]
        public void SecondGameWon_RestartsTheSchedule_TheOldPendingSoundsNeverGoOut()
        {
            using (var rig = new Rig())
            {
                Lg10_VictoriaControllerSettings s = rig.Controller.Settings;
                rig.Domain.Publish(new GameWon(1, 60f, Extraction, true));
                rig.Advance(1f, 0.01f);   // a 1 s salió sólo la primera bengala (0,6 s)
                Assert.That(rig.SoundsOf(SoundId.FlareLaunch), Is.EqualTo(1));

                rig.Domain.Publish(new GameWon(2, 61f, ObjectivePoint, true));
                Assert.That(rig.Controller.PendingSounds, Is.EqualTo(2 * s.FlareCount));
                rig.Advance(10f, 0.05f);

                Assert.That(rig.Finales.Count, Is.EqualTo(2));
                Assert.That(rig.Controller.FinaleCount, Is.EqualTo(2));
                Assert.That(rig.SoundsOf(SoundId.FlareLaunch), Is.EqualTo(1 + s.FlareCount));
                Assert.That(rig.SoundsOf(SoundId.FlareBurst), Is.EqualTo(s.FlareCount), "los estallidos del primero se cancelaron");
                Assert.That(rig.Sounds.Items.FindAll(c => c.Id == SoundId.FlareBurst).TrueForAll(c => c.Position.z == ObjectivePoint.z),
                    Is.True, "todos del segundo final");
            }
        }

        [Test]
        public void Dispose_CancelsTheScheduledSounds_WithoutPublishing()
        {
            var rig = new Rig();
            rig.Domain.Publish(new GameWon(1, 60f, Extraction, true));
            int before = rig.Sounds.Count;
            rig.Controller.Dispose();
            Assert.That(rig.Controller.PendingSounds, Is.EqualTo(0));
            rig.Advance(6f, 0.1f);
            Assert.That(rig.Sounds.Count, Is.EqualTo(before));
            rig.Domain.Publish(new GameWon(1, 60f, Extraction, true));
            Assert.That(rig.Finales.Count, Is.EqualTo(1), "ya no escucha");
            rig.Dispose();
        }

        [Test]
        public void Settings_ZeroStruct_IsSanitized_DefaultsAreTheFicha()
        {
            Lg10_VictoriaControllerSettings zero = default(Lg10_VictoriaControllerSettings).Sanitized();
            Assert.That(zero.FlareCount, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultFlareCount));
            Assert.That(zero.FlightSeconds, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultFlightSeconds));
            Assert.That(zero.VictoryVolume, Is.EqualTo(0f), "volumen 0 es silencio, no un error");

            var wild = new Lg10_VictoriaControllerSettings(20, float.NaN, -1f, 0.01f, float.PositiveInfinity, 2f, -1f, float.NaN, 5f);
            Lg10_VictoriaControllerSettings fixedUp = wild.Sanitized();
            Assert.That(fixedUp.FlareCount, Is.EqualTo(Lg10_VictoriaControllerSettings.MaxFlares));
            Assert.That(fixedUp.FirstLaunchSeconds, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultFirstLaunchSeconds));
            Assert.That(fixedUp.LaunchIntervalSeconds, Is.EqualTo(0f));
            Assert.That(fixedUp.FlightSeconds, Is.EqualTo(0.05f));
            Assert.That(fixedUp.BurstHeight, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultBurstHeight));
            Assert.That(fixedUp.VictoryVolume, Is.EqualTo(1f));
            Assert.That(fixedUp.LaunchVolume, Is.EqualTo(0f));
            Assert.That(fixedUp.BurstVolume, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultBurstVolume));
            Assert.That(fixedUp.PitchSpread, Is.EqualTo(0.3f));

            Lg10_VictoriaControllerSettings d = Lg10_VictoriaControllerSettings.CreateDefault();
            Assert.That(d.FlareCount, Is.EqualTo(5));
            Assert.That(d.LaunchTime(0), Is.EqualTo(0.6f).Within(1e-6f));
            Assert.That(d.BurstTime(4), Is.EqualTo(0.6f + 4 * 0.55f + 1.6f).Within(1e-5f));
            Assert.That(d.LaunchTime(-3), Is.EqualTo(d.LaunchTime(0)), "índice negativo = el primero");
            Assert.That(d.PitchFor(0), Is.EqualTo(1f - d.PitchSpread).Within(1e-6f));
            for (int i = 0; i < 8; i++)
            {
                Assert.That(d.PitchFor(i), Is.InRange(1f - d.PitchSpread, 1f + d.PitchSpread));
                Assert.That(d.PitchFor(i), Is.EqualTo(d.PitchFor(i)), "determinista");
            }
        }

        [Test]
        public void ControllerTimes_AreTheViewConfigTimes_SourceOfBoth()
        {
            // Sin Unity no se puede crear la config (ScriptableObject): se leen el inicializador y ResetToDefaults del fuente.
            string source = Lg08Lg10_Script.Source("Config/View/Effects/Lg10_VictoriaViewConfig.cs");
            ExpectEverywhere(source, "FlareCount", Lg10_VictoriaControllerSettings.DefaultFlareCount);
            ExpectEverywhere(source, "FirstLaunchSeconds", Lg10_VictoriaControllerSettings.DefaultFirstLaunchSeconds);
            ExpectEverywhere(source, "LaunchIntervalSeconds", Lg10_VictoriaControllerSettings.DefaultLaunchIntervalSeconds);
            ExpectEverywhere(source, "FlightSeconds", Lg10_VictoriaControllerSettings.DefaultFlightSeconds);
            Assert.That(Lg10_VictoriaControllerSettings.MaxFlares, Is.EqualTo(Lg10_VictoriaMath.MaxFlares));
        }

        [Test]
        public void Config_MatchesTheController_AndBuildsThePlan_NeedsUnity()
        {
            Lg10_VictoriaViewConfig config = Lg08Lg10_Unity.Create<Lg10_VictoriaViewConfig>();
            try
            {
                Lg10_VictoriaControllerSettings s = Lg10_VictoriaControllerSettings.CreateDefault();
                Assert.That(config.FlareCount, Is.EqualTo(s.FlareCount));
                Assert.That(config.FirstLaunchSeconds, Is.EqualTo(s.FirstLaunchSeconds));
                Assert.That(config.LaunchIntervalSeconds, Is.EqualTo(s.LaunchIntervalSeconds));
                Assert.That(config.FlightSeconds, Is.EqualTo(s.FlightSeconds));
                Lg10_FlarePlan[] plans = config.Plans();
                Assert.That(plans.Length, Is.EqualTo(s.FlareCount));
                for (int i = 0; i < plans.Length; i++)
                {
                    Assert.That(plans[i].BurstTime, Is.EqualTo(s.BurstTime(i)).Within(1e-5f), "el sonido y la vista estallan juntos");
                }

                Assert.That(config.Timeline().FinaleSeconds, Is.EqualTo(11.5f).Within(1e-6f));
                Assert.That(config.FlareColor(3), Is.EqualTo(config.FlareColor(0)), "la paleta se repite");
                Assert.That(config.FlareColor(-1), Is.EqualTo(config.FlareColor(2)));
                config.FlareColors = new Color[0];
                Assert.That(config.FlareColor(1).r, Is.GreaterThan(1f), "sin paleta: dorado HDR");
                config.ResetToDefaults();
                Assert.That(config.FlareColors.Length, Is.EqualTo(3));
            }
            finally
            {
                Lg08Lg10_Unity.Destroy(config);
            }
        }

        // ------------------------------------------------------------------ ámbito real (espejo de WP-11) y compuerta

        [Test]
        public void Scope_RealMirror_Victory_OneFinaleAtTheExtraction_WithTheRunScore()
        {
            var log = new ListLog();
            using (Scope scope = ScopeBuilder.Build(Installers(), new Lg08Lg10_Ports(), 39, log))
            using (var finales = new Lg08Lg10_CueLog<VictoryFinaleCue>(scope.Cues, scope.Clock))
            using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                // Como el guion de respaldo de la estación (WP-27): arranca la extracción, cambia el objetivo, se gana.
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, -1, Lg08Lg10_Script.Extract, 0, PhaseOutcome.InProgress, ObjectivePoint, 0, 0, 0f, true));
                scope.Tick(1f);
                scope.Domain.Publish(new ScoreChanged(new DaVinci.VFXFinal.Core.EntityId(1), 4200, 100));
                scope.Domain.Publish(Lg08Lg10_Script.Phase(1, 0, Lg08Lg10_Script.Extract, 1, PhaseOutcome.InProgress, ObjectivePoint, 5, 1, 50f));
                scope.Tick(1f);
                Assert.That(finales.Count, Is.EqualTo(0), "sin victoria no hay final");
                scope.Domain.Publish(Lg08Lg10_Script.Phase(2, 1, Lg08Lg10_Script.Extract, 1, PhaseOutcome.Victory, Extraction, 14, 4, 120f));
                scope.Tick(0.016f);

                Assert.That(finales.Count, Is.EqualTo(1));
                Assert.That(finales.Items[0].Position, Is.EqualTo(Extraction));
                Assert.That(finales.Items[0].Score, Is.EqualTo(4200));

                scope.Domain.Publish(Lg08Lg10_Script.Phase(3, 2, Lg08Lg10_Script.Extract, 1, PhaseOutcome.Victory, Extraction, 14, 4, 121f));
                for (int i = 0; i < 60; i++)
                {
                    scope.Tick(0.1f);
                }

                Assert.That(finales.Count, Is.EqualTo(1), "el espejo publica GameWon una sola vez");
                Assert.That(sounds.Items.FindAll(c => c.Id == SoundId.Victory).Count, Is.EqualTo(1));
                Assert.That(sounds.Items.FindAll(c => c.Id == SoundId.FlareBurst).Count, Is.EqualTo(Lg10_VictoriaControllerSettings.DefaultFlareCount));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Scope_RealMirror_VictoryWithoutPoint_FinaleAtTheLastObjective()
        {
            var log = new ListLog();
            using (Scope scope = ScopeBuilder.Build(Installers(), new Lg08Lg10_Ports(), 39, log))
            using (var finales = new Lg08Lg10_CueLog<VictoryFinaleCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(Lg08Lg10_Script.Phase(0, -1, Lg08Lg10_Script.Extract, 0, PhaseOutcome.InProgress, ObjectivePoint, 0, 0, 0f, true));
                scope.Tick(1f);
                scope.Domain.Publish(Lg08Lg10_Script.Phase(1, 0, Lg08Lg10_Script.Extract, 0, PhaseOutcome.Victory, Vector3.zero, 2, 0, 30f,
                    hasPosition: false));
                scope.Tick(0.016f);

                Assert.That(finales.Count, Is.EqualTo(1));
                Assert.That(finales.Items[0].Position, Is.EqualTo(ObjectivePoint));
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        [Test]
        public void Gate_EffectOff_NoFinaleNoSound_On_TheyPass()
        {
            foreach (bool enabled in new[] { false, true })
            {
                var log = new ListLog();
                var tuning = new Lg08Lg10_FakeTuning().Set("LG-10", enabled, 1f);
                var ports = new Lg08Lg10_Ports(r => r.Register<IEffectTuning>(tuning));
                using (Scope scope = ScopeBuilder.Build(Installers(), ports, 39, log))
                using (var finales = new Lg08Lg10_CueLog<VictoryFinaleCue>(scope.Cues, scope.Clock))
                using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
                {
                    scope.Domain.Publish(new GameWon(100, 60f, Extraction, true));
                    for (int i = 0; i < 60; i++)
                    {
                        scope.Tick(0.1f);
                    }

                    int expected = enabled ? 1 + 2 * Lg10_VictoriaControllerSettings.DefaultFlareCount : 0;
                    Assert.That(finales.Count, Is.EqualTo(enabled ? 1 : 0), "encendido = " + enabled);
                    Assert.That(sounds.Count, Is.EqualTo(expected), "victoria + salidas + estallidos: " + enabled);
                }

                Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
            }
        }

        [Test]
        public void Gate_TurnedOffDuringTheFinale_TheScheduledFlareSoundsAreCut()
        {
            var log = new ListLog();
            var tuning = new Lg08Lg10_FakeTuning().Set("LG-10", true, 1f);
            var ports = new Lg08Lg10_Ports(r => r.Register<IEffectTuning>(tuning));
            using (Scope scope = ScopeBuilder.Build(Installers(), ports, 39, log))
            using (var sounds = new Lg08Lg10_CueLog<SoundCue>(scope.Cues, scope.Clock))
            {
                scope.Domain.Publish(new GameWon(100, 60f, Extraction, true));
                for (int i = 0; i < 10; i++)
                {
                    scope.Tick(0.1f);
                }

                Assert.That(sounds.Count, Is.EqualTo(2), "victoria + la primera salida (0,6 s)");
                tuning.Set("LG-10", false, 1f);
                for (int i = 0; i < 60; i++)
                {
                    scope.Tick(0.1f);
                }

                Assert.That(sounds.Count, Is.EqualTo(2), "apagado: lo agendado tampoco sale");
            }
        }

        [Test]
        public void Installer_KeyOrderAndCode_MatchTheRoster()
        {
            var installer = new Lg10_VictoriaEffectInstaller();
            Assert.That(installer.EffectCode, Is.EqualTo("LG-10"));
            Assert.That(installer.Key, Is.EqualTo(Lg10_VictoriaEffectInstaller.InstallKey));
            Assert.That(installer.Order, Is.InRange(100, 199));
            Assert.That(EffectRoster.TryFindByNumber(39, out EffectRosterEntry entry), Is.True);
            Assert.That(entry.Code, Is.EqualTo(installer.EffectCode));
            Assert.That(entry.Control, Is.EqualTo(EffectControlKind.Event));
            Assert.That(Lg10_VictoriaViewConfig.EffectCode, Is.EqualTo(installer.EffectCode));
        }

        // ------------------------------------------------------------------ línea de tiempo

        [Test]
        public void Timeline_MastGrowsFirst_StandardHoistsAfter_BothRetreatAtTheEnd()
        {
            Lg10_VictoriaTimeline t = Ficha();
            Assert.That(t.MastGrowth(0f), Is.EqualTo(0f));
            Assert.That(t.MastGrowth(0.45f), Is.EqualTo(0.75f).Within(1e-5f), "salida suave: 3/4 a mitad de tiempo");
            Assert.That(t.MastGrowth(0.9f), Is.EqualTo(1f));
            Assert.That(t.Hoist(0.9f), Is.EqualTo(0f), "el estandarte espera al mástil");
            Assert.That(t.Hoist(0.9f + 1.6f), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(t.Hoist(4.1f), Is.EqualTo(1f).Within(1e-5f));

            float lastMast = -1f, lastHoist = -1f;
            for (float s = 0f; s <= 10.3f; s += 0.05f)
            {
                Assert.That(t.MastGrowth(s), Is.GreaterThanOrEqualTo(lastMast - 1e-6f), "el mástil no baja antes de la retirada");
                Assert.That(t.Hoist(s), Is.GreaterThanOrEqualTo(lastHoist - 1e-6f), "el estandarte no baja antes de la retirada");
                lastMast = t.MastGrowth(s);
                lastHoist = t.Hoist(s);
            }

            Assert.That(t.Retreat(10.3f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(t.MastGrowth(10.9f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(t.Hoist(10.9f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(t.MastGrowth(11.5f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(t.IsFinished(11.49f), Is.False);
            Assert.That(t.IsFinished(11.5f), Is.True);
        }

        [Test]
        public void Timeline_ColorWaitsForTheShot_EntersWithTheSweep_TextAfter_BothLeaveBeforeTheEnd()
        {
            Lg10_VictoriaTimeline t = Ficha();
            Assert.That(t.ColorAmount(2.39f), Is.EqualTo(0f));
            Assert.That(t.ColorAmount(3.2f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(t.ColorAmount(4f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(t.ColorSweep(2.4f), Is.EqualTo(0f));
            Assert.That(t.ColorSweep(3f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(t.ColorSweep(3.6f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(t.ColorAmount(9.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(t.ColorAmount(10.25f), Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That(t.ColorAmount(11f), Is.EqualTo(0f).Within(1e-5f));
            Assert.That(t.TextAlpha(2.9f), Is.EqualTo(0f));
            Assert.That(t.TextAlpha(3.5f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(t.TextAlpha(11f), Is.EqualTo(0f).Within(1e-5f));
        }

        [Test]
        public void Timeline_SanitizesNegativeNaNAndOutOfOrderValues()
        {
            var t = new Lg10_VictoriaTimeline(-1f, float.NaN, 2f, -3f, 1f, 1f, 50f, 1f, 0f, 0f, 9f);
            Assert.That(t.MastRiseSeconds, Is.EqualTo(0f));
            Assert.That(t.HoistDelaySeconds, Is.EqualTo(0f));
            Assert.That(t.ColorDelaySeconds, Is.EqualTo(0f));
            Assert.That(t.FinaleSeconds, Is.EqualTo(0.1f), "un final de 0 s se lleva a 0,1");
            Assert.That(t.ColorFadeOutStart, Is.EqualTo(t.FinaleSeconds), "no sale después del final");
            Assert.That(t.RetreatSeconds, Is.EqualTo(t.FinaleSeconds));
            Assert.That(t.MastGrowth(0f), Is.EqualTo(1f), "sin subida: entero de entrada");
            Assert.That(t.IsFinished(0.1f), Is.True);
        }

        [Test]
        public void Seed_CaptureShowsTheWholeFinale_AndItEndsInsideTheStationLoop()
        {
            // Guion de respaldo de WP-27 para LG-10: la victoria llega a los 8 s de un loop de 20 s.
            const float VictoryAt = 8f;
            string seed = Lg08Lg10_Script.Source("Seeds/LG-10_Lg10_Victoria.effect.json");
            float loop = Number(seed, "loopSeconds");
            float capture = Number(seed, "captureAtSeconds");
            Lg10_VictoriaTimeline t = Ficha();
            float local = capture - VictoryAt;
            Lg10_FlarePlan[] plans = Lg10_VictoriaMath.BuildPlans(5, 0.6f, 0.55f, 1.6f, 3f, 12f, 16f, 1.2f, 2.6f, 39);

            Assert.That(VictoryAt + t.FinaleSeconds, Is.LessThanOrEqualTo(loop), "el final termina antes de que el loop vuelva a empezar");
            Assert.That(t.Hoist(local), Is.EqualTo(1f).Within(1e-4f), "en la captura el estandarte está arriba");
            Assert.That(t.ColorAmount(local), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(t.TextAlpha(local), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Lg10_VictoriaMath.LastBurst(plans), Is.LessThan(local), "ya estallaron todas (brillos y humo en el aire)");
            Assert.That(local - Lg10_VictoriaMath.LastBurst(plans), Is.LessThan(3.4f), "los brillos del último todavía viven");
        }

        // ------------------------------------------------------------------ vuelo y plan de las bengalas

        [Test]
        public void FlarePlan_ReachesTheApexExactlyAtTheBurst_WithZeroVerticalSpeed()
        {
            // Tiempos exactos en binario (1 + 1,5 = 2,5) para probar el borde del estallido sin redondeos.
            var launch = new Vector3(3f, 0.1f, 0f);
            var apex = new Vector3(4.5f, 14.1f, 0f);
            var plan = new Lg10_FlarePlan(2, 1f, 1.5f, launch, apex);

            Assert.That(plan.BurstTime, Is.EqualTo(2.5f));
            Assert.That(plan.Gravity, Is.EqualTo(2f * 14f / (1.5f * 1.5f)).Within(1e-4f));
            Assert.That(plan.LaunchSpeed, Is.EqualTo(plan.Gravity * 1.5f).Within(1e-4f));
            Assert.That(plan.HeadAt(0.5f), Is.EqualTo(launch), "antes de salir, en el punto de salida");
            Assert.That(plan.HeadAt(1f), Is.EqualTo(launch));
            Assert.That(Vector3.Distance(plan.HeadAt(2.5f - 1e-5f), apex), Is.LessThan(1e-3f), "llega arriba justo al estallar");
            Assert.That(plan.HeadAt(9f), Is.EqualTo(apex), "después del estallido, quieta arriba");
            float h = 0.001f;
            float verticalSpeedAtBurst = (plan.HeadAt(2.5f - h).y - plan.HeadAt(2.5f - 2f * h).y) / h;
            Assert.That(verticalSpeedAtBurst, Is.LessThan(0.05f), "velocidad vertical ~0 en el ápice");
            Assert.That(plan.HeadAt(1.75f).x, Is.EqualTo(3.75f).Within(1e-4f), "deriva horizontal lineal");

            float last = plan.HeadAt(1f).y;
            for (float s = 1.02f; s < 2.5f; s += 0.02f)
            {
                Assert.That(plan.HeadAt(s).y, Is.GreaterThan(last), "sube sin caer");
                last = plan.HeadAt(s).y;
            }

            Assert.That(plan.IsFlying(0.99f), Is.False);
            Assert.That(plan.IsFlying(1f), Is.True);
            Assert.That(plan.IsFlying(2.49f), Is.True);
            Assert.That(plan.IsFlying(2.5f), Is.False);

            var clamped = new Lg10_FlarePlan(0, -2f, 0f, launch, apex);
            Assert.That(clamped.LaunchTime, Is.EqualTo(0f));
            Assert.That(clamped.FlightSeconds, Is.EqualTo(0.05f));
        }

        [Test]
        public void BuildPlans_SameSeedSamePlan_TheTimesNeverDependOnTheSeed()
        {
            Lg10_FlarePlan[] a = Plans(5, 39);
            Lg10_FlarePlan[] b = Plans(5, 39);
            Lg10_FlarePlan[] c = Plans(5, 7);
            bool anyMoved = false;
            for (int i = 0; i < 5; i++)
            {
                Assert.That(a[i].Launch, Is.EqualTo(b[i].Launch));
                Assert.That(a[i].Apex, Is.EqualTo(b[i].Apex));
                Assert.That(a[i].Index, Is.EqualTo(i));
                Assert.That(a[i].LaunchTime, Is.EqualTo(0.6f + i * 0.55f).Within(1e-5f));
                Assert.That(c[i].LaunchTime, Is.EqualTo(a[i].LaunchTime));
                Assert.That(c[i].BurstTime, Is.EqualTo(a[i].BurstTime));
                Assert.That(a[i].FlightSeconds, Is.EqualTo(1.6f), "todas vuelan lo mismo aunque suban distinto");
                anyMoved |= c[i].Apex != a[i].Apex;
            }

            Assert.That(anyMoved, Is.True, "otra semilla, otras posiciones");
        }

        [Test]
        public void BuildPlans_OnTheRing_EachInItsOwnSector_ApexAndDriftInRange()
        {
            for (int n = 1; n <= Lg10_VictoriaMath.MaxFlares; n++)
            {
                Lg10_FlarePlan[] plans = Plans(n, 39);
                var sectors = new HashSet<int>();
                for (int i = 0; i < n; i++)
                {
                    Lg10_FlarePlan p = plans[i];
                    var flat = new Vector2(p.Launch.x, p.Launch.z);
                    Assert.That(flat.magnitude, Is.EqualTo(3f).Within(1e-4f), "sale del anillo");
                    Assert.That(p.Launch.y, Is.EqualTo(0.1f).Within(1e-6f));
                    Assert.That(p.Rise, Is.InRange(12f - 1e-4f, 16f + 1e-4f));
                    var drift = new Vector2(p.Apex.x - p.Launch.x, p.Apex.z - p.Launch.z);
                    Assert.That(drift.magnitude, Is.InRange(1.2f - 1e-4f, 2.6f + 1e-4f));
                    Assert.That(Vector2.Dot(drift.normalized, flat.normalized), Is.GreaterThan(0.999f), "deriva hacia afuera");
                    float angle = Mathf.Atan2(p.Launch.z, p.Launch.x);
                    angle = angle < 0f ? angle + 2f * Mathf.PI : angle;
                    Assert.That(sectors.Add(Mathf.FloorToInt(angle / (2f * Mathf.PI / n))), Is.True, n + " bengalas: sector repetido");
                }
            }
        }

        [Test]
        public void BuildPlans_CountIsClampedTo1And8_SwappedRangesStillWork()
        {
            Assert.That(Plans(0, 1).Length, Is.EqualTo(1));
            Assert.That(Plans(20, 1).Length, Is.EqualTo(Lg10_VictoriaMath.MaxFlares));
            Lg10_FlarePlan[] swapped = Lg10_VictoriaMath.BuildPlans(4, 0.6f, 0.55f, 1.6f, 3f, 16f, 12f, 2.6f, 1.2f, 39);
            foreach (Lg10_FlarePlan p in swapped)
            {
                Assert.That(p.Rise, Is.InRange(12f - 1e-4f, 16f + 1e-4f));
            }

            Assert.That(Lg10_VictoriaMath.LastBurst(swapped), Is.EqualTo(0.6f + 3 * 0.55f + 1.6f).Within(1e-5f));
            Assert.That(Lg10_VictoriaMath.LastBurst(null), Is.EqualTo(0f));
        }

        // ------------------------------------------------------------------ cuentas, textos y pantalla

        [Test]
        public void FacingCamera_TheFrontOfTheStandardLooksAtTheCamera_Flat()
        {
            Quaternion facing = Lg10_VictoriaMath.FacingCamera(new Vector3(0f, 0f, 0f), new Vector3(0f, 6f, -10f));
            Vector3 front = facing * Vector3.back;   // frente de M_Estandarte: -Z
            Assert.That(Vector3.Distance(front, Vector3.back), Is.LessThan(1e-4f), "el frente mira hacia la cámara, en el plano");

            Quaternion side = Lg10_VictoriaMath.FacingCamera(new Vector3(10f, 0f, 0f), new Vector3(0f, 3f, 0f));
            Assert.That(Vector3.Distance(side * Vector3.back, Vector3.left), Is.LessThan(1e-4f));
            Assert.That(Vector3.Distance(side * Vector3.up, Vector3.up), Is.LessThan(1e-4f), "sólo gira alrededor de Y");

            // Cualquier dirección: el frente queda horizontal y apuntando a la cámara.
            for (int i = 0; i < 12; i++)
            {
                float a = i * 0.5236f;
                var camera = new Vector3(Mathf.Cos(a) * 9f, 4f, Mathf.Sin(a) * 9f);
                Vector3 toCamera = new Vector3(camera.x, 0f, camera.z).normalized;
                Vector3 frontI = Lg10_VictoriaMath.FacingCamera(Vector3.zero, camera) * Vector3.back;
                Assert.That(Vector3.Distance(frontI, toCamera), Is.LessThan(1e-4f), "ángulo " + i);
            }

            Quaternion above = Lg10_VictoriaMath.FacingCamera(new Vector3(1f, 0f, 1f), new Vector3(1f, 30f, 1f));
            Assert.That(above, Is.EqualTo(Quaternion.identity), "cámara justo arriba: sin giro");
        }

        [Test]
        public void StandardHeight_ScaledCount_SafeDistance_FrustumHeight_Hash()
        {
            Assert.That(Lg10_VictoriaMath.StandardHeightAt(0f, 0.6f, 5.95f), Is.EqualTo(0.6f));
            Assert.That(Lg10_VictoriaMath.StandardHeightAt(1f, 0.6f, 5.95f), Is.EqualTo(5.95f).Within(1e-5f));
            Assert.That(Lg10_VictoriaMath.StandardHeightAt(3f, 0.6f, 5.95f), Is.EqualTo(5.95f).Within(1e-5f));
            Assert.That(5.95f + Lg10_VictoriaMath.StandardHeight, Is.LessThan(Lg10_VictoriaMath.MastHeight), "arriba queda bajo la esfera del mástil");

            Assert.That(Lg10_VictoriaMath.ScaledCount(90f, 1f), Is.EqualTo(90f));
            Assert.That(Lg10_VictoriaMath.ScaledCount(90f, 0f), Is.EqualTo(1f), "al menos una partícula");
            Assert.That(Lg10_VictoriaMath.ScaledCount(90f, 1.5f), Is.EqualTo(135f));
            Assert.That(Lg10_VictoriaMath.ScaledCount(90f, 3f), Is.EqualTo(135f), "tope 150 %");
            Assert.That(Lg10_VictoriaMath.ScaledCount(90f, float.NaN), Is.EqualTo(90f));
            Assert.That(Lg10_VictoriaMath.ScaledCount(-5f, 1f), Is.EqualTo(1f));

            Assert.That(Lg10_VictoriaMath.SafeDistance(0.62f, 0.3f, 1000f), Is.EqualTo(0.62f));
            Assert.That(Lg10_VictoriaMath.SafeDistance(0.1f, 0.3f, 1000f), Is.EqualTo(0.45f).Within(1e-6f), "1,5 x el plano cercano");
            Assert.That(Lg10_VictoriaMath.SafeDistance(5f, 0.3f, 2f), Is.EqualTo(1.8f).Within(1e-6f), "dentro del lejano");
            Assert.That(Lg10_VictoriaMath.SafeDistance(0.62f, 0.3f, 0.4f), Is.EqualTo(0.54f).Within(1e-6f), "lejano absurdo: 2 x cercano");

            Assert.That(Lg10_VictoriaMath.FrustumHeight(1f, 60f, false, 5f), Is.EqualTo(2f * Mathf.Tan(30f * Mathf.Deg2Rad)).Within(1e-5f));
            Assert.That(Lg10_VictoriaMath.FrustumHeight(1f, 60f, true, 5f), Is.EqualTo(10f));
            Assert.That(Lg10_VictoriaMath.FrustumHeight(0f, 60f, false, 5f), Is.GreaterThan(0f));

            for (int i = 0; i < 16; i++)
            {
                float h = Lg10_VictoriaMath.Hash(i, 39, 2);
                Assert.That(h, Is.GreaterThanOrEqualTo(0f).And.LessThan(1f));
                Assert.That(Lg10_VictoriaMath.Hash(i, 39, 2), Is.EqualTo(h));
            }
        }

        [Test]
        public void ScoreText_EmptyWithoutScore_FormatWithFallback_InvariantDigits()
        {
            Assert.That(Lg10_VictoriaMath.ScoreText(0, "PUNTAJE {0}"), Is.Empty, "sin puntaje instalado no se muestra");
            Assert.That(Lg10_VictoriaMath.ScoreText(-3, "PUNTAJE {0}"), Is.Empty);
            Assert.That(Lg10_VictoriaMath.ScoreText(5000, "PUNTAJE {0}"), Is.EqualTo("PUNTAJE 5000"));
            Assert.That(Lg10_VictoriaMath.ScoreText(123456, "PUNTAJE {0}"), Is.EqualTo("PUNTAJE 123456"), "sin separador de miles");
            Assert.That(Lg10_VictoriaMath.ScoreText(5000, "{0} PTS"), Is.EqualTo("5000 PTS"));
            Assert.That(Lg10_VictoriaMath.ScoreText(5000, "{1} roto"), Is.EqualTo("PUNTAJE 5000"), "formato roto: respaldo");
            Assert.That(Lg10_VictoriaMath.ScoreText(5000, null), Is.EqualTo("PUNTAJE 5000"));
        }

        // ------------------------------------------------------------------ apoyo

        /// <summary>Línea de tiempo con los números de la ficha (los mismos que la config por defecto).</summary>
        private static Lg10_VictoriaTimeline Ficha()
        {
            return new Lg10_VictoriaTimeline(0.9f, 0.9f, 3.2f, 2.4f, 1.6f, 1.2f, 9.5f, 1.5f, 3f, 11.5f, 1.2f);
        }

        private static Lg10_FlarePlan[] Plans(int count, int seed)
        {
            return Lg10_VictoriaMath.BuildPlans(count, 0.6f, 0.55f, 1.6f, 3f, 12f, 16f, 1.2f, 2.6f, seed);
        }

        private static List<IInstaller> Installers()
        {
            return new List<IInstaller> { new ObjectiveMirrorInstaller(), new Lg10_VictoriaEffectInstaller() };
        }

        private static float Number(string json, string key)
        {
            Match match = Regex.Match(json, "\"" + key + "\"\\s*:\\s*([0-9.]+)");
            Assert.That(match.Success, Is.True, "falta " + key + " en la semilla");
            return float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        /// <summary>Cada asignación de <paramref name="field"/> en el fuente (inicializador y ResetToDefaults) vale lo mismo.</summary>
        private static void ExpectEverywhere(string source, string field, float expected)
        {
            MatchCollection matches = Regex.Matches(source, "\\b" + field + "\\s*=\\s*([0-9.]+)f?\\s*;");
            Assert.That(matches.Count, Is.GreaterThanOrEqualTo(2), field + ": inicializador y ResetToDefaults");
            foreach (Match match in matches)
            {
                float value = float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
                Assert.That(value, Is.EqualTo(expected).Within(1e-6f), field + " en la config de la vista");
            }
        }

        /// <summary>Controller suelto con buses reales, reloj manual y planificador.</summary>
        private sealed class Rig : System.IDisposable
        {
            private readonly bool _expectWarning;

            public Rig(bool expectWarning = false)
            {
                _expectWarning = expectWarning;
                Log = new ListLog();
                Domain = new DomainBus(Log);
                Cues = new CueBus(Log);
                Clock = new ManualClock();
                Scheduler = new Scheduler(Clock, Log);
                Finales = new Lg08Lg10_CueLog<VictoryFinaleCue>(Cues, Clock);
                Sounds = new Lg08Lg10_CueLog<SoundCue>(Cues, Clock);
                Controller = new Lg10_VictoriaController(Domain, Cues, Clock, Log, Scheduler, Lg10_VictoriaControllerSettings.CreateDefault());
            }

            public ListLog Log { get; }
            public DomainBus Domain { get; }
            public CueBus Cues { get; }
            public ManualClock Clock { get; }
            public Scheduler Scheduler { get; }
            public Lg08Lg10_CueLog<VictoryFinaleCue> Finales { get; }
            public Lg08Lg10_CueLog<SoundCue> Sounds { get; }
            public Lg10_VictoriaController Controller { get; }

            public int SoundsOf(SoundId id)
            {
                return Sounds.Items.FindAll(s => s.Id == id).Count;
            }

            public List<int> IndicesOf(SoundId id)
            {
                var indices = new List<int>();
                for (int i = 0; i < Sounds.Count; i++)
                {
                    if (Sounds.Items[i].Id == id)
                    {
                        indices.Add(i);
                    }
                }

                return indices;
            }

            public void Advance(float seconds, float step)
            {
                for (float t = 0f; t < seconds - 1e-6f; t += step)
                {
                    Clock.Advance(step);
                    Scheduler.Tick(step);
                }
            }

            public void Dispose()
            {
                Controller.Dispose();
                Finales.Dispose();
                Sounds.Dispose();
                Assert.That(Log.Errors, Is.Empty, string.Join(" | ", Log.Errors));
                if (!_expectWarning)
                {
                    Assert.That(Log.Warnings, Is.Empty, string.Join(" | ", Log.Warnings));
                }
            }
        }
    }
}
