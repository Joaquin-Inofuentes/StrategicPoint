// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>Catálogo de filas, identificadores, formato y estado del panel "EFECTOS VFX" (sin Unity).</summary>
    [Category("UI")]
    public sealed class OptionsCatalogTests
    {
        private static IEnumerable<OptionRow> AllRows(OptionsPage[] pages)
        {
            foreach (OptionsPage page in pages)
            {
                foreach (OptionRow row in page.Rows)
                {
                    yield return row;
                }
            }
        }

        [Test]
        public void Pages_AreTheSixOfTheAnnex_InEnumOrder()
        {
            OptionsPage[] pages = OptionsCatalog.Build();
            Assert.That(pages.Length, Is.EqualTo(6));
            for (int i = 0; i < pages.Length; i++)
            {
                Assert.That((int)pages[i].Id, Is.EqualTo(i), pages[i].Title);
                Assert.That(pages[i].Rows.Count, Is.GreaterThan(0), pages[i].Title);
            }
        }

        [Test]
        public void RowIds_AreUnique()
        {
            var seen = new HashSet<string>();
            foreach (OptionRow row in AllRows(OptionsCatalog.Build()))
            {
                Assert.That(seen.Add(row.Id), Is.True, "id repetido: " + row.Id);
            }
        }

        [Test]
        public void EffectsPage_HasThe39Effects_InRosterOrder()
        {
            var codes = new List<string>();
            foreach (OptionRow row in OptionsCatalog.Build()[(int)OptionsPageId.Effects].Rows)
            {
                if (row.Kind == OptionRowKind.Effect)
                {
                    codes.Add(row.EffectCode);
                    Assert.That(row.Id, Is.EqualTo("fx." + row.EffectCode));
                }
            }

            Assert.That(codes.Count, Is.EqualTo(39));
            for (int i = 0; i < codes.Count; i++)
            {
                Assert.That(codes[i], Is.EqualTo(EffectRoster.At(i).Code));
            }
        }

        [Test]
        public void EffectRows_CarryTheWarningFlagOfTheRoster()
        {
            foreach (OptionRow row in OptionsCatalog.Build()[(int)OptionsPageId.Effects].Rows)
            {
                if (row.Kind == OptionRowKind.Effect)
                {
                    EffectRoster.TryFind(row.EffectCode, out EffectRosterEntry entry);
                    Assert.That(row.WarnWhenDisabled, Is.EqualTo(entry.WarnWhenDisabled), row.EffectCode);
                    Assert.That(row.Label, Is.EqualTo(entry.DisplayName));
                    Assert.That(row.Max, Is.EqualTo(SettingsLimits.MaxIntensity));
                    Assert.That(row.Min, Is.EqualTo(SettingsLimits.MinIntensity));
                }
            }
        }

        [Test]
        public void EveryEffectsHeader_IsFollowedByAtLeastOneEffect()
        {
            IReadOnlyList<OptionRow> rows = OptionsCatalog.Build()[(int)OptionsPageId.Effects].Rows;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Kind == OptionRowKind.Header)
                {
                    // Los 39 son filas de efecto; los 10 de cursada, "cu.CU-xx"; los 6 grupos de campo, "campo.gN".
                    Assert.That(i + 1 < rows.Count && (rows[i + 1].Kind == OptionRowKind.Effect
                        || OptionRowIds.TryCursada(rows[i + 1].Id, out _)
                        || OptionRowIds.TryCampo(rows[i + 1].Id, out _)), rows[i].Label);
                }
            }
        }

        [Test]
        public void Sliders_HaveAValidRange_AndTheStepFitsExactly()
        {
            foreach (OptionRow row in AllRows(OptionsCatalog.Build()))
            {
                if (row.Kind != OptionRowKind.Slider && row.Kind != OptionRowKind.Effect)
                {
                    continue;
                }

                Assert.That(row.Max, Is.GreaterThan(row.Min), row.Id);
                Assert.That(row.Step, Is.GreaterThan(0f), row.Id);
                float steps = (row.Max - row.Min) / row.Step;
                Assert.That(Math.Abs(steps - Math.Round(steps)), Is.LessThan(1e-3), row.Id + ": el paso no divide el rango");
                Assert.That(row.StepCount, Is.EqualTo((int)Math.Round(steps) + 1), row.Id);
            }
        }

        [Test]
        public void SliderRanges_MatchTheLimitsOfTheSettingsService()
        {
            var expected = new Dictionary<string, float[]>
            {
                { OptionRowIds.RenderScale, new[] { SettingsLimits.MinRenderScale, SettingsLimits.MaxRenderScale } },
                { OptionRowIds.OutlineWidth, new[] { SettingsLimits.MinOutlineWidth, SettingsLimits.MaxOutlineWidth } },
                { OptionRowIds.OutlineDistance, new[] { SettingsLimits.MinOutlineDistance, SettingsLimits.MaxOutlineDistance } },
                { OptionRowIds.Particles, new[] { SettingsLimits.MinParticleBudget, SettingsLimits.MaxParticleBudget } },
                { OptionRowIds.Decals, new float[] { SettingsLimits.MinDecals, SettingsLimits.MaxDecals } },
                { OptionRowIds.Precipitation, new[] { SettingsLimits.MinPrecipitation, SettingsLimits.MaxPrecipitation } },
                { OptionRowIds.OutlineBudget, new float[] { SettingsLimits.MinOutlineBudget, SettingsLimits.MaxOutlineBudget } },
                { OptionRowIds.Volume, new[] { 0f, 1f } },
                { OptionRowIds.ShakeScale, new[] { 0f, 1f } },
            };

            int found = 0;
            foreach (OptionRow row in AllRows(OptionsCatalog.Build()))
            {
                if (expected.TryGetValue(row.Id, out float[] range))
                {
                    found++;
                    Assert.That(row.Min, Is.EqualTo(range[0]).Within(1e-5f), row.Id);
                    Assert.That(row.Max, Is.EqualTo(range[1]).Within(1e-5f), row.Id);
                }
            }

            Assert.That(found, Is.EqualTo(expected.Count));
        }

        [Test]
        public void Choices_HaveTheRightOptions()
        {
            var byId = new Dictionary<string, OptionRow>();
            foreach (OptionRow row in AllRows(OptionsCatalog.Build()))
            {
                if (row.Kind == OptionRowKind.Choice)
                {
                    byId[row.Id] = row;
                    Assert.That(row.Choices.Length, Is.GreaterThanOrEqualTo(2), row.Id);
                }
            }

            Assert.That(byId[OptionRowIds.Quality].Choices.Length, Is.EqualTo(Enum.GetValues(typeof(QualityProfile)).Length));
            Assert.That(byId[OptionRowIds.OutlinePalette].Choices.Length, Is.EqualTo(Enum.GetValues(typeof(OutlinePalette)).Length));
            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                OptionRow color = byId[OptionRowIds.OutlineColor(category)];
                Assert.That(color.HasSwatch, Is.True);
                Assert.That(color.Choices.Length, Is.EqualTo(1 + OutlineColorPresets.Count));
            }
        }

        [Test]
        public void OutlinePage_HasVisibilityAndColorForEveryCategory()
        {
            var ids = new HashSet<string>();
            foreach (OptionRow row in OptionsCatalog.Build()[(int)OptionsPageId.Outline].Rows)
            {
                ids.Add(row.Id);
            }

            Assert.That(SettingsDefaults.OutlineCategories.Length, Is.EqualTo(6));
            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                Assert.That(ids, Does.Contain(OptionRowIds.OutlineVisible(category)));
                Assert.That(ids, Does.Contain(OptionRowIds.OutlineColor(category)));
            }
        }

        [Test]
        public void AchievementsPage_ListsTheTwelve_AndOneDangerousReset()
        {
            int info = 0;
            int resets = 0;
            foreach (OptionRow row in OptionsCatalog.Build()[(int)OptionsPageId.Achievements].Rows)
            {
                if (row.Kind == OptionRowKind.Info)
                {
                    info++;
                }

                if (row.Id == OptionRowIds.AchievementsReset)
                {
                    resets++;
                    Assert.That(row.Dangerous, Is.True);
                    Assert.That(row.Kind, Is.EqualTo(OptionRowKind.Action));
                }
            }

            Assert.That(info, Is.EqualTo(12));
            Assert.That(resets, Is.EqualTo(1));
            Assert.That(OptionsCatalog.AchievementNames().Length, Is.EqualTo(Enum.GetValues(typeof(AchievementId)).Length));
        }

        [Test]
        public void SpanishTexts_AreNotEmpty_AndTrimmed()
        {
            foreach (OptionsPage page in OptionsCatalog.Build())
            {
                Assert.That(page.Title.Trim(), Is.EqualTo(page.Title));
                foreach (OptionRow row in page.Rows)
                {
                    Assert.That(row.Label, Is.Not.Empty, row.Id);
                    Assert.That(row.Label.Trim(), Is.EqualTo(row.Label), row.Id);
                    Assert.That(row.Hint.Trim(), Is.EqualTo(row.Hint), row.Id);
                    foreach (string choice in row.Choices)
                    {
                        Assert.That(choice, Is.Not.Empty, row.Id);
                    }
                }
            }
        }

        [Test]
        public void ColorPresets_AreDistinct_AndIndexRoundTrips()
        {
            for (int i = 1; i <= OutlineColorPresets.Count; i++)
            {
                Assert.That(OutlineColorPresets.TryGet(i, out Color color), Is.True);
                Assert.That(OutlineColorPresets.IndexOf(color), Is.EqualTo(i));
                for (int j = i + 1; j <= OutlineColorPresets.Count; j++)
                {
                    OutlineColorPresets.TryGet(j, out Color other);
                    Assert.That(OutlineColorPresets.SameRgb(color, other), Is.False, i + " y " + j);
                }
            }

            Assert.That(OutlineColorPresets.TryGet(0, out Color _), Is.False);
            Assert.That(OutlineColorPresets.TryGet(OutlineColorPresets.Count + 1, out Color _), Is.False);
        }

        // ------------------------------------------------------------------ identificadores

        [Test]
        public void EffectIds_RoundTrip_ForAll39()
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                Assert.That(OptionRowIds.TryEffect(OptionRowIds.Effect(code), out string a), Is.True);
                Assert.That(a, Is.EqualTo(code));
                Assert.That(OptionRowIds.TryEffectTest(OptionRowIds.EffectTest(code), out string b), Is.True);
                Assert.That(b, Is.EqualTo(code));
                Assert.That(OptionRowIds.TryEffectReset(OptionRowIds.EffectReset(code), out string c), Is.True);
                Assert.That(c, Is.EqualTo(code));
                Assert.That(OptionRowIds.TryEffect(OptionRowIds.EffectTest(code), out string _), Is.False, "test no es la fila");
                Assert.That(OptionRowIds.TryEffect(OptionRowIds.EffectReset(code), out string _), Is.False, "reset no es la fila");
            }
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("fx.")]
        [TestCase("fx.XX-99")]
        [TestCase("fx.XX-99.test")]
        [TestCase("fx..reset")]
        [TestCase("gen.quality")]
        public void EffectIds_RejectGarbage(string id)
        {
            Assert.That(OptionRowIds.TryEffect(id, out string _), Is.False);
            Assert.That(OptionRowIds.TryEffectTest(id, out string _), Is.False);
            Assert.That(OptionRowIds.TryEffectReset(id, out string _), Is.False);
        }

        [Test]
        public void CategoryAndAchievementIds_RoundTrip_AndRejectGarbage()
        {
            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                Assert.That(OptionRowIds.TryOutlineVisible(OptionRowIds.OutlineVisible(category), out OutlineCategory v), Is.True);
                Assert.That(v, Is.EqualTo(category));
                Assert.That(OptionRowIds.TryOutlineColor(OptionRowIds.OutlineColor(category), out OutlineCategory c), Is.True);
                Assert.That(c, Is.EqualTo(category));
            }

            Assert.That(OptionRowIds.TryOutlineVisible("ol.cat.None.visible", out OutlineCategory _), Is.False);
            Assert.That(OptionRowIds.TryOutlineVisible("ol.cat.Dragon.visible", out OutlineCategory _), Is.False);
            Assert.That(OptionRowIds.TryOutlineColor("ol.cat.Enemy.visible", out OutlineCategory _), Is.False);
            foreach (AchievementId id in Enum.GetValues(typeof(AchievementId)))
            {
                Assert.That(OptionRowIds.TryAchievement(OptionRowIds.Achievement(id), out AchievementId a), Is.True);
                Assert.That(a, Is.EqualTo(id));
            }

            Assert.That(OptionRowIds.TryAchievement("ach.12", out AchievementId _), Is.False);
            Assert.That(OptionRowIds.TryAchievement("ach.-1", out AchievementId _), Is.False);
            Assert.That(OptionRowIds.TryAchievement("ach.x", out AchievementId _), Is.False);
            Assert.That(OptionRowIds.TryAchievement(null, out AchievementId _), Is.False);
        }

        // ------------------------------------------------------------------ formato

        [Test]
        public void SliderFormatter_WritesEachFormat()
        {
            Assert.That(SliderFormatter.Format(SliderFormat.Percent, 1f), Is.EqualTo("100 %"));
            Assert.That(SliderFormatter.Format(SliderFormat.Percent, 1.5f), Is.EqualTo("150 %"));
            Assert.That(SliderFormatter.Format(SliderFormat.Percent, 0.05f), Is.EqualTo("5 %"));
            Assert.That(SliderFormatter.Format(SliderFormat.Percent, 0f), Is.EqualTo("0 %"));
            Assert.That(SliderFormatter.Format(SliderFormat.Meters, 60f), Is.EqualTo("60 m"));
            Assert.That(SliderFormatter.Format(SliderFormat.Count, 119.6f), Is.EqualTo("120"));
            Assert.That(SliderFormatter.Format(SliderFormat.Decimal, 2.5f), Is.EqualTo("2.5"));
            Assert.That(SliderFormatter.Format(SliderFormat.Percent, float.NaN), Is.EqualTo("-"));
            Assert.That(SliderFormatter.Format(SliderFormat.Count, float.PositiveInfinity), Is.EqualTo("-"));
        }

        [Test]
        public void SliderFormatter_IgnoresTheWindowsCulture()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("es-AR");
                Assert.That(SliderFormatter.Format(SliderFormat.Decimal, 2.5f), Is.EqualTo("2.5"));
                Assert.That(SliderFormatter.Format(SliderFormat.Percent, 0.75f), Is.EqualTo("75 %"));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Test]
        public void OptionRow_RejectsBrokenDefinitions()
        {
            Assert.Throws<ArgumentException>(() => OptionRow.Slider("x", "x", null, 1f, 1f, 0.1f, SliderFormat.Count));
            Assert.Throws<ArgumentException>(() => OptionRow.Slider("x", "x", null, 0f, 1f, 0f, SliderFormat.Count));
            Assert.Throws<ArgumentException>(() => OptionRow.Choice("x", "x", null, new[] { "una" }, false));
            Assert.Throws<ArgumentNullException>(() => OptionRow.Toggle(null, "x", null));
        }

        // ------------------------------------------------------------------ modelo

        [Test]
        public void Model_OpenClose_AreIdempotent_AndCloseDropsTheConfirmation()
        {
            var model = new OptionsPanelModel(6);
            Assert.That(model.IsOpen, Is.False);
            Assert.That(model.Open(), Is.True);
            Assert.That(model.Open(), Is.False);
            model.AskConfirm("ach.reset");
            model.SetStatus("hola");
            Assert.That(model.Close(), Is.True);
            Assert.That(model.Close(), Is.False);
            Assert.That(model.PendingConfirm, Is.Null);
            Assert.That(model.Status, Is.Empty);
        }

        [Test]
        public void Model_Pages_WrapAndIgnoreOutOfRange()
        {
            var model = new OptionsPanelModel(6);
            model.StepPage(-1);
            Assert.That(model.PageIndex, Is.EqualTo(5));
            model.StepPage(1);
            Assert.That(model.PageIndex, Is.EqualTo(0));
            Assert.That(model.SelectPage(6), Is.False);
            Assert.That(model.SelectPage(-1), Is.False);
            Assert.That(model.SelectPage(0), Is.False, "la misma pestaña no cuenta como cambio");
            model.AskConfirm("gen.resetAll");
            Assert.That(model.SelectPage(2), Is.True);
            Assert.That(model.PendingConfirm, Is.Null, "cambiar de pestaña descarta la confirmación");
            model.StepPage(-14);
            Assert.That(model.PageIndex, Is.EqualTo(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new OptionsPanelModel(0));
        }

        // ------------------------------------------------------------------ medidas

        [TestCase(800, 600)]
        [TestCase(1024, 768)]
        [TestCase(1280, 720)]
        [TestCase(1600, 900)]
        [TestCase(1920, 1080)]
        [TestCase(2560, 1080)]
        [TestCase(3840, 2160)]
        public void Layout_FitsInTheSevenQaResolutions(int width, int height)
        {
            Vector2 canvas = OptionsLayoutMath.CanvasSize(width, height);
            Vector2 panel = OptionsLayoutMath.PanelSize(width, height);
            Assert.That(panel.x, Is.GreaterThanOrEqualTo(OptionsLayoutMath.MinPanelWidth), "ancho");
            Assert.That(panel.y, Is.GreaterThanOrEqualTo(OptionsLayoutMath.MinPanelHeight), "alto");
            Assert.That(panel.x, Is.LessThan(canvas.x));
            Assert.That(panel.y, Is.LessThan(canvas.y));
            Assert.That(canvas.x * canvas.y, Is.GreaterThan(0f));
        }

        [Test]
        public void Layout_SupersampledFourKHasTheSameCanvasAsFullHd()
        {
            Vector2 a = OptionsLayoutMath.CanvasSize(1920, 1080);
            Vector2 b = OptionsLayoutMath.CanvasSize(3840, 2160);
            Assert.That(b.x, Is.EqualTo(a.x).Within(0.01f));
            Assert.That(b.y, Is.EqualTo(a.y).Within(0.01f));
        }

        [Test]
        public void Layout_ReferenceScreenGivesTheReferenceCanvas()
        {
            Vector2 canvas = OptionsLayoutMath.CanvasSize(960, 540);
            Assert.That(canvas.x, Is.EqualTo(OptionsLayoutMath.ReferenceWidth).Within(0.01f));
            Assert.That(canvas.y, Is.EqualTo(OptionsLayoutMath.ReferenceHeight).Within(0.01f));
        }
    }
}
