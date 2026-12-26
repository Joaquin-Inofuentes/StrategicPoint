// VFXFinal · WP-14 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Ajustes de fábrica y validación (límites, repetidos, desconocidos, no finitos).</summary>
    [Category("Settings")]
    public sealed class SettingsDataTests
    {
        [Test]
        public void Defaults_Have39EffectsEnabledAt100Percent_InRosterOrder()
        {
            SettingsData d = SettingsDefaults.Create();

            Assert.That(d.effects.Count, Is.EqualTo(39));
            for (int i = 0; i < 39; i++)
            {
                Assert.That(d.effects[i].code, Is.EqualTo(EffectRoster.At(i).Code));
                Assert.That(d.effects[i].enabled, Is.True);
                Assert.That(d.effects[i].intensity, Is.EqualTo(1f));
            }

            Assert.That(d.version, Is.EqualTo(SettingsMigrator.CurrentVersion));
        }

        [Test]
        public void Sanitize_ClampsTheBattlefieldBlock()
        {
            SettingsData d = SettingsDefaults.Create();
            Assert.That(d.campoOffMask, Is.EqualTo(0));
            Assert.That(d.campoIntensity, Is.EqualTo(1f));
            d.campoOffMask = 1 | (1 << CampoSwitches.Count);
            d.campoIntensity = 4f;

            Assert.That(SettingsValidator.Sanitize(d), Is.EqualTo(2));
            Assert.That(d.campoOffMask, Is.EqualTo(1));
            Assert.That(d.campoIntensity, Is.EqualTo(1f));
            Assert.That(SettingsJson.TryRead(SettingsJson.Write(d), out SettingsData read, out _, out _), Is.True);
            Assert.That(read.campoOffMask, Is.EqualTo(1));
        }

        [Test]
        public void Defaults_AreAlreadyValid()
        {
            Assert.That(SettingsValidator.Sanitize(SettingsDefaults.Create()), Is.EqualTo(0));
        }

        [Test]
        public void Defaults_HaveSixOutlineCategories_NoneExcluded_WithDistinctColors()
        {
            SettingsData d = SettingsDefaults.Create();
            Assert.That(d.outline.categories.Count, Is.EqualTo(6));
            var colors = new HashSet<Color>();
            foreach (OutlineCategorySettingData c in d.outline.categories)
            {
                Assert.That(c.category, Is.Not.EqualTo(OutlineCategory.None));
                colors.Add(c.color);
            }

            Assert.That(colors.Count, Is.EqualTo(6));
        }

        [Test]
        public void Palettes_GiveSixDistinctColorsEach()
        {
            foreach (OutlinePalette palette in new[] { OutlinePalette.Default, OutlinePalette.RedGreenSafe, OutlinePalette.BlueYellowSafe })
            {
                var colors = new HashSet<Color>();
                foreach (OutlineCategory cat in SettingsDefaults.OutlineCategories)
                {
                    Color c = SettingsDefaults.PaletteColor(palette, cat);
                    Assert.That(c.a, Is.EqualTo(1f));
                    colors.Add(c);
                }

                Assert.That(colors.Count, Is.EqualTo(6), palette.ToString());
            }
        }

        [Test]
        public void QualityPresets_AreMonotonic_LowToHigh()
        {
            SettingsData low = SettingsDefaults.Create();
            SettingsData med = SettingsDefaults.Create();
            SettingsData high = SettingsDefaults.Create();
            QualityPresets.Apply(QualityProfile.Low, low);
            QualityPresets.Apply(QualityProfile.Medium, med);
            QualityPresets.Apply(QualityProfile.High, high);

            Assert.That(low.renderScale, Is.LessThan(med.renderScale));
            Assert.That(med.renderScale, Is.LessThan(high.renderScale));
            Assert.That(low.performance.particleBudget, Is.LessThan(med.performance.particleBudget));
            Assert.That(med.performance.maxDecals, Is.LessThan(high.performance.maxDecals));
            Assert.That(low.performance.outlineBudget, Is.LessThan(high.performance.outlineBudget));
            Assert.That(SettingsValidator.Sanitize(low), Is.EqualTo(0));
        }

        [Test]
        public void Sanitize_ClampsEveryRange()
        {
            SettingsData d = SettingsDefaults.Create();
            d.renderScale = 9f;
            d.masterVolume = -3f;
            d.effects[0].intensity = 7f;
            d.effects[1].intensity = -1f;
            d.outline.width = 100f;
            d.outline.maxDistance = -5f;
            d.performance.particleBudget = 0f;
            d.performance.maxDecals = 99999;
            d.performance.precipitationDensity = 50f;
            d.performance.outlineBudget = -4;
            d.accessibility.shakeScale = 2f;

            int fixes = SettingsValidator.Sanitize(d);

            Assert.That(fixes, Is.EqualTo(11));
            Assert.That(d.renderScale, Is.EqualTo(SettingsLimits.MaxRenderScale));
            Assert.That(d.masterVolume, Is.EqualTo(0f));
            Assert.That(d.effects[0].intensity, Is.EqualTo(SettingsLimits.MaxIntensity));
            Assert.That(d.effects[1].intensity, Is.EqualTo(0f));
            Assert.That(d.outline.width, Is.EqualTo(SettingsLimits.MaxOutlineWidth));
            Assert.That(d.outline.maxDistance, Is.EqualTo(0f));
            Assert.That(d.performance.particleBudget, Is.EqualTo(SettingsLimits.MinParticleBudget));
            Assert.That(d.performance.maxDecals, Is.EqualTo(SettingsLimits.MaxDecals));
            Assert.That(d.performance.precipitationDensity, Is.EqualTo(SettingsLimits.MaxPrecipitation));
            Assert.That(d.performance.outlineBudget, Is.EqualTo(0));
            Assert.That(d.accessibility.shakeScale, Is.EqualTo(1f));
        }

        [Test]
        public void Sanitize_ReplacesNaNAndInfinityWithDefaults()
        {
            SettingsData d = SettingsDefaults.Create();
            d.renderScale = float.NaN;
            d.masterVolume = float.PositiveInfinity;
            d.effects[3].intensity = float.NaN;
            d.outline.width = float.NegativeInfinity;
            d.outline.categories[0].color = new Color(float.NaN, 0.5f, 0.5f, 1f);

            SettingsValidator.Sanitize(d);

            Assert.That(d.renderScale, Is.EqualTo(1f));
            Assert.That(d.masterVolume, Is.EqualTo(1f));
            Assert.That(d.effects[3].intensity, Is.EqualTo(1f));
            Assert.That(d.outline.width, Is.EqualTo(SettingsLimits.DefaultOutlineWidth));
            Assert.That(float.IsNaN(d.outline.categories[0].color.r), Is.False);
        }

        [Test]
        public void Sanitize_DropsUnknownAndDuplicateEffects_AddsMissing_RestoresOrder()
        {
            SettingsData d = SettingsDefaults.Create();
            d.effects.RemoveAt(10);
            d.effects.Reverse();
            d.effects.Add(new EffectSettingData { code = "XX-99", intensity = 0.3f });
            d.effects.Add(new EffectSettingData { code = EffectRoster.At(0).Code, intensity = 0.2f, enabled = false });
            d.effects.Add(null);
            d.effects.Add(new EffectSettingData { code = null });

            Assert.That(SettingsValidator.Sanitize(d), Is.GreaterThan(0));

            Assert.That(d.effects.Count, Is.EqualTo(39));
            for (int i = 0; i < 39; i++)
            {
                Assert.That(d.effects[i].code, Is.EqualTo(EffectRoster.At(i).Code));
            }

            Assert.That(d.effects[0].intensity, Is.EqualTo(1f), "gana el primero repetido que aparece, no el último");
            Assert.That(d.effects[10].enabled, Is.True, "el que faltaba se agrega de fábrica");
        }

        [Test]
        public void Sanitize_FixesNullBranchesAndUndefinedEnums()
        {
            var d = new SettingsData { effects = null, outline = null, performance = null, accessibility = null };
            d.quality = (QualityProfile)42;

            Assert.That(SettingsValidator.Sanitize(d), Is.GreaterThan(0));

            Assert.That(d.effects.Count, Is.EqualTo(39));
            Assert.That(d.outline.categories.Count, Is.EqualTo(6));
            Assert.That(d.quality, Is.EqualTo(QualityProfile.Auto));
            Assert.That(d.performance, Is.Not.Null);
            Assert.That(d.accessibility, Is.Not.Null);

            var o = new SettingsData();
            SettingsValidator.Sanitize(o);
            o.outline.palette = (OutlinePalette)9;
            SettingsValidator.Sanitize(o);
            Assert.That(o.outline.palette, Is.EqualTo(OutlinePalette.Default));
        }

        [Test]
        public void Sanitize_OutlineCategories_DropNoneUnknownAndDuplicates()
        {
            SettingsData d = SettingsDefaults.Create();
            d.outline.categories.Add(new OutlineCategorySettingData { category = OutlineCategory.None });
            d.outline.categories.Add(new OutlineCategorySettingData { category = OutlineCategory.Enemy, visible = false });
            d.outline.categories.Add(null);
            d.outline.categories.RemoveAt(0);

            SettingsValidator.Sanitize(d);

            Assert.That(d.outline.categories.Count, Is.EqualTo(6));
            Assert.That(d.outline.categories.Exists(c => c.category == OutlineCategory.None), Is.False);
            Assert.That(d.outline.categories.Exists(c => c.category == OutlineCategory.Ally), Is.True, "la que faltaba vuelve");
            Assert.That(d.outline.categories.Find(c => c.category == OutlineCategory.Enemy).visible, Is.True, "el repetido no pisa al primero");
        }

        [Test]
        public void Sanitize_LimitsAchievementMaskToExistingAchievements()
        {
            SettingsData d = SettingsDefaults.Create();
            d.unlockedMask = -1;

            SettingsValidator.Sanitize(d);

            Assert.That(d.unlockedMask, Is.EqualTo((1 << 12) - 1));
            Assert.That(SettingsDefaults.AchievementCount, Is.EqualTo(12));
        }

        [Test]
        public void Sanitize_Null_Throws()
        {
            Assert.Throws<System.ArgumentNullException>(() => SettingsValidator.Sanitize(null));
        }

        [Test]
        public void Sanitize_IsIdempotent()
        {
            SettingsData d = SettingsDefaults.Create();
            d.renderScale = 99f;
            d.effects.Reverse();
            SettingsValidator.Sanitize(d);
            Assert.That(SettingsValidator.Sanitize(d), Is.EqualTo(0));
        }
    }
}
