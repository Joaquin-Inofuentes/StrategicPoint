// VFXFinal · WP-14 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>SettingsService: IEffectTuning, accesibilidad, calidad, outline, logros, guardado, publicación.</summary>
    [Category("Settings")]
    public sealed class SettingsServiceTests
    {
        private MemorySettingsStorage _mem;
        private SettingsService _svc;
        private CueBus _bus;
        private List<EffectTuningCue> _tunings;
        private List<OutlineStyleCue> _styles;

        [SetUp]
        public void SetUp()
        {
            _mem = new MemorySettingsStorage();
            _svc = SettingsService.Load(new SettingsRepository(_mem));
            _bus = new CueBus(new ListLog());
            _tunings = new List<EffectTuningCue>();
            _styles = new List<OutlineStyleCue>();
            _bus.Subscribe((in EffectTuningCue c) => _tunings.Add(c));
            _bus.Subscribe((in OutlineStyleCue c) => _styles.Add(c));
            _svc.AttachBus(_bus);
        }

        private static string FirstCodeOf(EffectControlKind kind)
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                if (EffectRoster.At(i).Control == kind)
                {
                    return EffectRoster.At(i).Code;
                }
            }

            return null;
        }

        // ------------------------------------------------------------------ IEffectTuning

        [Test]
        public void Fresh_EveryEffectIsEnabledAtFullIntensity()
        {
            Assert.That(_svc.LoadStatus, Is.EqualTo(LoadStatus.Fresh));
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                IEffectTuning t = _svc;
                Assert.That(t.IsEnabled(EffectRoster.At(i).Code), Is.True);
                Assert.That(t.Intensity(EffectRoster.At(i).Code), Is.EqualTo(1f));
            }
        }

        [Test]
        public void EachOfThe39_CanBeSwitchedOffAndOn_Independently()
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                Assert.That(_svc.SetEnabled(code, false), Is.True);
                for (int j = 0; j < EffectRoster.Count; j++)
                {
                    Assert.That(_svc.IsEnabled(EffectRoster.At(j).Code), Is.EqualTo(j != i), code + " apagó a " + EffectRoster.At(j).Code);
                }

                _svc.SetEnabled(code, true);
            }
        }

        [Test]
        public void Intensity_IsPerEffect_AndClamped()
        {
            _svc.SetIntensity("EX-03", 0.4f);
            _svc.SetIntensity("EX-04", 9f);
            _svc.SetIntensity("PS-01", -2f);

            Assert.That(_svc.Intensity("EX-03"), Is.EqualTo(0.4f));
            Assert.That(_svc.Intensity("EX-04"), Is.EqualTo(1.5f));
            Assert.That(_svc.Intensity("PS-01"), Is.EqualTo(0f));
            Assert.That(_svc.Intensity("EX-05"), Is.EqualTo(1f));
        }

        [Test]
        public void Setters_RejectUnknownCodesAndNonNumbers()
        {
            Assert.That(_svc.SetEnabled("ZZ-01", false), Is.False);
            Assert.That(_svc.SetEnabled(null, false), Is.False);
            Assert.That(_svc.SetIntensity("ZZ-01", 1f), Is.False);
            Assert.That(_svc.SetIntensity("EX-03", float.NaN), Is.False);
            Assert.That(_svc.SetIntensity("EX-03", float.PositiveInfinity), Is.False);
            Assert.That(_svc.Intensity("EX-03"), Is.EqualTo(1f));
            Assert.That(_svc.IsDirty, Is.False);
        }

        [Test]
        public void UnknownCode_CountsAsEnabledAtFullIntensity()
        {
            Assert.That(_svc.IsEnabled("ZZ-01"), Is.True);
            Assert.That(_svc.IsEnabled(null), Is.True);
            Assert.That(_svc.Intensity("ZZ-01"), Is.EqualTo(1f));
            Assert.That(_svc.Intensity(null), Is.EqualTo(1f));
        }

        [Test]
        public void ReduceFlashes_CapsOnlyFlashingEffects_NotTheStoredChoice()
        {
            _svc.SetReduceFlashes(true);

            foreach (string code in new[] { "LG-04", "LG-08", "LG-10", "PP-01" })
            {
                Assert.That(_svc.Intensity(code), Is.EqualTo(SettingsLimits.FlashCap), code);
                Assert.That(_svc.UserIntensity(code), Is.EqualTo(1f), code);
            }

            Assert.That(_svc.Intensity("LG-01"), Is.EqualTo(1f));
            _svc.SetIntensity("LG-04", 0.2f);
            Assert.That(_svc.Intensity("LG-04"), Is.EqualTo(0.2f), "por debajo del tope no se toca");
            _svc.SetReduceFlashes(false);
            Assert.That(_svc.Intensity("LG-08"), Is.EqualTo(1f));
        }

        [Test]
        public void ResetEffect_AndResetAll_RestoreEnabledAt100()
        {
            _svc.SetEnabled("EX-03", false);
            _svc.SetIntensity("EX-04", 0.2f);
            _svc.SetIntensity("LG-01", 1.4f);

            Assert.That(_svc.ResetEffect("EX-03"), Is.True);
            Assert.That(_svc.IsEnabled("EX-03"), Is.True);
            Assert.That(_svc.ResetEffect("nope"), Is.False);
            _svc.ResetAllEffects();

            Assert.That(_svc.Intensity("EX-04"), Is.EqualTo(1f));
            Assert.That(_svc.Intensity("LG-01"), Is.EqualTo(1f));
        }

        // ------------------------------------------------------------------ publicación de cues

        [Test]
        public void ChangingAnEventEffect_PublishesNoTuningCue()
        {
            _svc.SetEnabled(FirstCodeOf(EffectControlKind.Event), false);
            Assert.That(_tunings, Is.Empty);
        }

        [Test]
        public void ChangingPersistentAndScreenEffects_PublishesTheirTuningCue()
        {
            string persistent = FirstCodeOf(EffectControlKind.Persistent);
            string screen = FirstCodeOf(EffectControlKind.Screen);
            EffectRoster.TryFind(persistent, out EffectRosterEntry pe);
            EffectRoster.TryFind(screen, out EffectRosterEntry se);

            _svc.SetEnabled(persistent, false);
            _svc.SetIntensity(screen, 0.6f);

            Assert.That(_tunings.Count, Is.EqualTo(2));
            Assert.That(_tunings[0].EffectNumber, Is.EqualTo(pe.Number));
            Assert.That(_tunings[0].Enabled, Is.False);
            Assert.That(_tunings[1].EffectNumber, Is.EqualTo(se.Number));
            Assert.That(_tunings[1].Intensity, Is.EqualTo(0.6f));
        }

        [Test]
        public void SettingTheSameValueAgain_PublishesNothingAndStaysClean()
        {
            string persistent = FirstCodeOf(EffectControlKind.Persistent);
            _svc.SetEnabled(persistent, true);
            _svc.SetIntensity(persistent, 1f);

            Assert.That(_tunings, Is.Empty);
            Assert.That(_svc.IsDirty, Is.False);
        }

        [Test]
        public void ReduceFlashes_RepublishesTheCappedScreenEffect()
        {
            _svc.SetReduceFlashes(true);

            EffectRoster.TryFind("LG-04", out EffectRosterEntry lg04);
            Assert.That(_tunings.Exists(c => c.EffectNumber == lg04.Number && c.Intensity == SettingsLimits.FlashCap), Is.True);
            EffectRoster.TryFind("LG-08", out EffectRosterEntry lg08);
            Assert.That(_tunings.Exists(c => c.EffectNumber == lg08.Number), Is.False, "LG-08 es de evento: no recibe EffectTuningCue");
        }

        [Test]
        public void PublishAll_SendsOneCuePerNonEventEffect_AndSixOutlineStyles()
        {
            _svc.PublishAll();

            int nonEvent = 0;
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                if (EffectRoster.At(i).Control != EffectControlKind.Event)
                {
                    nonEvent++;
                }
            }

            Assert.That(_tunings.Count, Is.EqualTo(nonEvent));
            Assert.That(nonEvent, Is.EqualTo(9), "5 permanentes + 4 de pantalla en el anexo E SP");
            Assert.That(_styles.Count, Is.EqualTo(6));
        }

        [Test]
        public void WithoutABus_ChangesWorkAndNothingIsPublished()
        {
            _svc.AttachBus(null);
            _svc.SetEnabled(FirstCodeOf(EffectControlKind.Persistent), false);
            _svc.SetOutlineWidth(4f);
            _svc.PublishAll();
            Assert.That(_tunings, Is.Empty);
            Assert.That(_styles, Is.Empty);
        }

        // ------------------------------------------------------------------ outline

        [Test]
        public void Outline_ColorVisibilityWidthWallsDistance_FlowIntoTheStyleCue()
        {
            _svc.SetOutlineColor(OutlineCategory.Enemy, new Color(0.2f, 0.4f, 0.6f, 1f));
            _svc.SetOutlineVisible(OutlineCategory.Item, false);
            _svc.SetOutlineWidth(5f);
            _svc.SetOutlineThroughWalls(false);
            _svc.SetOutlineMaxDistance(30f);
            _styles.Clear();

            _svc.PublishAll();

            OutlineStyleCue enemy = _styles.Find(c => c.Category == OutlineCategory.Enemy);
            OutlineStyleCue item = _styles.Find(c => c.Category == OutlineCategory.Item);
            Assert.That(enemy.Color, Is.EqualTo(new Color(0.2f, 0.4f, 0.6f, 1f)));
            Assert.That(enemy.Visible, Is.True);
            Assert.That(enemy.Width, Is.EqualTo(5f));
            Assert.That(enemy.ThroughWalls, Is.False);
            Assert.That(enemy.MaxDistance, Is.EqualTo(30f));
            Assert.That(item.Visible, Is.False);
        }

        [Test]
        public void Outline_MasterOffHidesEveryCategory()
        {
            _svc.SetOutlineEnabled(false);
            Assert.That(_styles.Count, Is.EqualTo(6));
            Assert.That(_styles.TrueForAll(c => !c.Visible), Is.True);
        }

        [Test]
        public void Outline_PaletteChangesDefaultColors_ButNotCustomOnes()
        {
            _svc.SetOutlineColor(OutlineCategory.Ally, Color.magenta);
            Color enemyBefore = _svc.OutlineColor(OutlineCategory.Enemy);

            _svc.SetPalette(OutlinePalette.RedGreenSafe);

            Assert.That(_svc.OutlineColor(OutlineCategory.Enemy), Is.Not.EqualTo(enemyBefore));
            Assert.That(_svc.OutlineColor(OutlineCategory.Enemy), Is.EqualTo(SettingsDefaults.PaletteColor(OutlinePalette.RedGreenSafe, OutlineCategory.Enemy)));
            Assert.That(_svc.OutlineColor(OutlineCategory.Ally), Is.EqualTo(Color.magenta));
            _svc.ResetOutlineColor(OutlineCategory.Ally);
            Assert.That(_svc.OutlineColor(OutlineCategory.Ally), Is.EqualTo(SettingsDefaults.PaletteColor(OutlinePalette.RedGreenSafe, OutlineCategory.Ally)));
        }

        [Test]
        public void Outline_RejectsNoneAndBadColors_AndClampsNumbers()
        {
            Assert.That(_svc.SetOutlineColor(OutlineCategory.None, Color.red), Is.False);
            Assert.That(_svc.SetOutlineVisible(OutlineCategory.None, false), Is.False);
            Assert.That(_svc.SetOutlineColor(OutlineCategory.Enemy, new Color(float.NaN, 0, 0, 1)), Is.False);
            _svc.SetOutlineColor(OutlineCategory.Enemy, new Color(2f, -1f, 0.5f, 3f));
            Assert.That(_svc.OutlineColor(OutlineCategory.Enemy), Is.EqualTo(new Color(1f, 0f, 0.5f, 1f)));
            _svc.SetOutlineWidth(500f);
            _svc.SetOutlineMaxDistance(-3f);
            _svc.SetOutlineWidth(float.NaN);
            Assert.That(_svc.OutlineWidth, Is.EqualTo(SettingsLimits.MaxOutlineWidth));
            Assert.That(_svc.OutlineMaxDistance, Is.EqualTo(0f));
        }

        // ------------------------------------------------------------------ calidad y rendimiento

        [Test]
        public void Quality_ChoosingAProfileAppliesItsPreset_ThenPlayerCanTweak()
        {
            _svc.SetQuality(QualityProfile.Low);
            Assert.That(_svc.RenderScale, Is.EqualTo(0.75f));
            Assert.That(_svc.MaxDecals, Is.EqualTo(60));
            _svc.SetMaxDecals(1000);
            _svc.SetParticleBudget(9f);
            _svc.SetPrecipitationDensity(-1f);
            _svc.SetOutlineBudget(500);
            _svc.SetRenderScale(0.1f);

            Assert.That(_svc.MaxDecals, Is.EqualTo(SettingsLimits.MaxDecals));
            Assert.That(_svc.ParticleBudget, Is.EqualTo(SettingsLimits.MaxParticleBudget));
            Assert.That(_svc.PrecipitationDensity, Is.EqualTo(0f));
            Assert.That(_svc.OutlineBudget, Is.EqualTo(SettingsLimits.MaxOutlineBudget));
            Assert.That(_svc.RenderScale, Is.EqualTo(SettingsLimits.MinRenderScale));
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.Low));
        }

        [Test]
        public void Quality_Auto_FollowsTheGameLevel_AndAFixedProfileIgnoresIt()
        {
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.Auto));
            _svc.SetAutomaticLevel(QualityProfile.Low);
            Assert.That(_svc.EffectiveQuality, Is.EqualTo(QualityProfile.Low));
            Assert.That(_svc.RenderScale, Is.EqualTo(0.75f));
            _svc.SetAutomaticLevel(QualityProfile.Medium);
            Assert.That(_svc.RenderScale, Is.EqualTo(0.9f));
            _svc.SetAutomaticLevel(QualityProfile.Auto);
            Assert.That(_svc.EffectiveQuality, Is.EqualTo(QualityProfile.Medium), "Auto no es un nivel: se ignora");

            _svc.SetQuality(QualityProfile.High);
            float scale = _svc.RenderScale;
            _svc.SetAutomaticLevel(QualityProfile.Low);
            Assert.That(_svc.RenderScale, Is.EqualTo(scale));
            Assert.That(_svc.EffectiveQuality, Is.EqualTo(QualityProfile.High));
            _svc.SetQuality((QualityProfile)77);
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.High));
        }

        [Test]
        public void Volume_AndShake_AreClamped_AndNonNumbersIgnored()
        {
            _svc.SetMasterVolume(3f);
            _svc.SetShakeScale(-1f);
            Assert.That(_svc.MasterVolume, Is.EqualTo(1f));
            Assert.That(_svc.ShakeScale, Is.EqualTo(0f));
            _svc.SetMasterVolume(float.NaN);
            Assert.That(_svc.MasterVolume, Is.EqualTo(1f));
            _svc.SetMasterVolume(0.25f);
            Assert.That(_svc.MasterVolume, Is.EqualTo(0.25f));
        }

        // ------------------------------------------------------------------ logros

        [Test]
        public void Achievements_AreMarkedOnce_PersistImmediately_AndSurviveReload()
        {
            Assert.That(_svc.MarkUnlocked(AchievementId.Furia), Is.True);
            Assert.That(_svc.MarkUnlocked(AchievementId.Furia), Is.False);
            Assert.That(_svc.MarkUnlocked(AchievementId.Veterano), Is.True);
            Assert.That(_svc.UnlockedMask, Is.EqualTo((1 << (int)AchievementId.Furia) | (1 << (int)AchievementId.Veterano)));
            Assert.That(_svc.IsDirty, Is.False, "marcar un logro guarda en el acto");

            SettingsService again = SettingsService.Load(new SettingsRepository(_mem));
            Assert.That(again.UnlockedMask, Is.EqualTo(_svc.UnlockedMask));
        }

        [Test]
        public void Achievements_ResetAll_ClearsThem_AndResetToDefaultsKeepsThem()
        {
            _svc.MarkUnlocked(AchievementId.Tirador);
            _svc.SetMasterVolume(0.1f);
            _svc.ResetToDefaults();
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0));
            Assert.That(_svc.MasterVolume, Is.EqualTo(1f));

            _svc.ResetAll();
            Assert.That(_svc.UnlockedMask, Is.EqualTo(0));
            Assert.That(SettingsService.Load(new SettingsRepository(_mem)).UnlockedMask, Is.EqualTo(0));
        }

        [Test]
        public void Achievements_OutOfRangeIdIsRejected()
        {
            Assert.That(_svc.MarkUnlocked((AchievementId)40), Is.False);
            Assert.That(_svc.MarkUnlocked((AchievementId)(-1)), Is.False);
            Assert.That(_svc.UnlockedMask, Is.EqualTo(0));
        }

        // ------------------------------------------------------------------ guardado

        [Test]
        public void Tick_SavesOnlyAfterOneSecondWithoutChanges()
        {
            _svc.SetMasterVolume(0.5f);
            _svc.Tick(0.6f);
            Assert.That(_mem.Writes, Is.EqualTo(0));
            _svc.SetMasterVolume(0.4f);
            _svc.Tick(0.6f);
            Assert.That(_mem.Writes, Is.EqualTo(0), "un cambio nuevo reinicia la espera");
            _svc.Tick(0.5f);
            Assert.That(_mem.Writes, Is.EqualTo(1));
            Assert.That(_svc.IsDirty, Is.False);
            _svc.Tick(5f);
            Assert.That(_mem.Writes, Is.EqualTo(1), "sin cambios no escribe");
        }

        [Test]
        public void Flush_FailureKeepsTheChangesPendingForARetry()
        {
            _mem.FailWrites = true;
            _svc.SetMasterVolume(0.5f);

            Assert.That(_svc.Flush(), Is.False);
            Assert.That(_svc.IsDirty, Is.True);
            _mem.FailWrites = false;
            Assert.That(_svc.Flush(), Is.True);
            Assert.That(SettingsService.Load(new SettingsRepository(_mem)).MasterVolume, Is.EqualTo(0.5f));
        }

        [Test]
        public void Tick_IgnoresNegativeDelta()
        {
            _svc.SetMasterVolume(0.5f);
            _svc.Tick(-100f);
            Assert.That(_mem.Writes, Is.EqualTo(0));
        }

        [Test]
        public void EverythingSurvivesSaveAndReload()
        {
            _svc.SetEnabled("SH-OP-02", false);
            _svc.SetIntensity("EX-03", 0.45f);
            _svc.SetQuality(QualityProfile.Medium);
            _svc.SetMasterVolume(0.6f);
            _svc.SetOutlineColor(OutlineCategory.Weapon, new Color(0.9f, 0.8f, 0.1f, 1f));
            _svc.SetPalette(OutlinePalette.RedGreenSafe);
            _svc.SetReduceFlashes(true);
            _svc.SetShakeScale(0.3f);
            _svc.IntegrationEnabled = false;
            _svc.Flush();

            SettingsService back = SettingsService.Load(new SettingsRepository(_mem));

            Assert.That(back.LoadStatus, Is.EqualTo(LoadStatus.Loaded));
            Assert.That(back.IsEnabled("SH-OP-02"), Is.False);
            Assert.That(back.UserIntensity("EX-03"), Is.EqualTo(0.45f));
            Assert.That(back.Quality, Is.EqualTo(QualityProfile.Medium));
            Assert.That(back.MasterVolume, Is.EqualTo(0.6f));
            Assert.That(back.OutlineColor(OutlineCategory.Weapon), Is.EqualTo(new Color(0.9f, 0.8f, 0.1f, 1f)));
            Assert.That(back.Palette, Is.EqualTo(OutlinePalette.RedGreenSafe));
            Assert.That(back.ReduceFlashes, Is.True);
            Assert.That(back.ShakeScale, Is.EqualTo(0.3f));
            Assert.That(back.IntegrationEnabled, Is.False);
        }

        [Test]
        public void BrokenFileOnDisk_StartsFromDefaults_AndTheServiceStillWorks()
        {
            _mem.Text = "{{{{ roto";
            SettingsService s = SettingsService.Load(new SettingsRepository(_mem));

            Assert.That(s.LoadStatus, Is.EqualTo(LoadStatus.Corrupt));
            Assert.That(s.IsEnabled("LG-01"), Is.True);
            s.SetEnabled("LG-01", false);
            Assert.That(s.Flush(), Is.True);
            Assert.That(SettingsService.Load(new SettingsRepository(_mem)).IsEnabled("LG-01"), Is.False);
        }

        [Test]
        public void ChangeEvents_FireOncePerRealChange()
        {
            int changed = 0;
            var codes = new List<string>();
            _svc.Changed += () => changed++;
            _svc.EffectChanged += codes.Add;

            _svc.SetEnabled("EX-03", false);
            _svc.SetEnabled("EX-03", false);
            _svc.SetIntensity("EX-04", 0.5f);

            Assert.That(changed, Is.EqualTo(2));
            Assert.That(codes, Is.EqualTo(new[] { "EX-03", "EX-04" }));
        }

        [Test]
        public void Constructor_SanitizesWhatItIsGiven()
        {
            var data = new SettingsData { masterVolume = 50f, effects = null };
            var s = new SettingsService(new SettingsRepository(_mem), data, LoadStatus.Loaded);
            Assert.That(s.MasterVolume, Is.EqualTo(1f));
            Assert.That(s.IsEnabled("EX-03"), Is.True);
            Assert.Throws<System.ArgumentNullException>(() => new SettingsService(null, data, LoadStatus.Loaded));
            Assert.Throws<System.ArgumentNullException>(() => new SettingsService(new SettingsRepository(_mem), null, LoadStatus.Loaded));
            Assert.Throws<System.ArgumentNullException>(() => SettingsService.Load(null));
        }
    }
}
