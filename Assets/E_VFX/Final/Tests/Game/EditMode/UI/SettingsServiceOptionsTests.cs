// VFXFinal · WP-26 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// Cada fila del catálogo cambia el ajuste correcto del servicio (anexo F: Bug870a, la parte que no necesita juego).
    /// </summary>
    [Category("UI")]
    public sealed class SettingsServiceOptionsTests
    {
        private MemorySettingsStorage _mem;
        private SettingsService _svc;
        private SettingsServiceOptions _options;

        [SetUp]
        public void SetUp()
        {
            _mem = new MemorySettingsStorage();
            _svc = SettingsService.Load(new SettingsRepository(_mem));
            _options = new SettingsServiceOptions(_svc);
        }

        private static IEnumerable<OptionRow> Rows(params OptionRowKind[] kinds)
        {
            foreach (OptionsPage page in OptionsCatalog.Build())
            {
                foreach (OptionRow row in page.Rows)
                {
                    if (System.Array.IndexOf(kinds, row.Kind) >= 0)
                    {
                        yield return row;
                    }
                }
            }
        }

        // ------------------------------------------------------------------ cada fila toca algo del servicio

        [Test]
        public void EveryToggleRow_ChangesTheServiceAndReadsBack()
        {
            int count = 0;
            foreach (OptionRow row in Rows(OptionRowKind.Toggle, OptionRowKind.Effect))
            {
                SetUp();
                bool before = _options.GetBool(row.Id);
                _options.SetBool(row.Id, !before);
                Assert.That(_options.GetBool(row.Id), Is.EqualTo(!before), row.Id);
                Assert.That(_svc.IsDirty, Is.True, row.Id + ": no tocó ningún ajuste");
                _options.SetBool(row.Id, before);
                Assert.That(_options.GetBool(row.Id), Is.EqualTo(before), row.Id);
                count++;
            }

            Assert.That(count, Is.EqualTo(39 + 4 + 6 + 10 + 6), "39 efectos, integración/outline/paredes/destellos, 6 visibilidades, 10 de cursada, 6 de campo");
        }

        [Test]
        public void EverySliderRow_ChangesTheServiceAndReadsBackTheTopAndBottom()
        {
            int count = 0;
            foreach (OptionRow row in Rows(OptionRowKind.Slider, OptionRowKind.Effect))
            {
                foreach (float target in new[] { row.Min, row.Max })
                {
                    SetUp();
                    _options.SetFloat(row.Id, target);
                    Assert.That(_options.GetFloat(row.Id), Is.EqualTo(target).Within(1e-4f), row.Id + " = " + target);
                }

                SetUp();
                float middle = row.Min + (row.StepCount / 2) * row.Step;
                _options.SetFloat(row.Id, middle);
                Assert.That(_options.GetFloat(row.Id), Is.EqualTo(middle).Within(1e-4f), row.Id);
                count++;
            }

            Assert.That(count, Is.EqualTo(39 + 10));
        }

        [Test]
        public void EveryChoiceRow_StepsThroughAllItsOptions()
        {
            int count = 0;
            foreach (OptionRow row in Rows(OptionRowKind.Choice))
            {
                for (int index = 0; index < row.Choices.Length; index++)
                {
                    SetUp();
                    _options.SetChoice(row.Id, index);
                    Assert.That(_options.GetChoice(row.Id), Is.EqualTo(index), row.Id + " opción " + index);
                }

                count++;
            }

            Assert.That(count, Is.EqualTo(2 + 6));
        }

        // ------------------------------------------------------------------ la correspondencia exacta

        [Test]
        public void General_MapsToTheRightProperties()
        {
            _options.SetBool(OptionRowIds.Integration, false);
            Assert.That(_svc.IntegrationEnabled, Is.False);
            _options.SetChoice(OptionRowIds.Quality, (int)QualityProfile.Medium);
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.Medium));
            _options.SetFloat(OptionRowIds.RenderScale, 1.2f);
            Assert.That(_svc.RenderScale, Is.EqualTo(1.2f).Within(1e-5f));
            _options.SetFloat(OptionRowIds.Volume, 0.4f);
            Assert.That(_svc.MasterVolume, Is.EqualTo(0.4f).Within(1e-5f));
        }

        [Test]
        public void Outline_MapsToTheRightProperties()
        {
            _options.SetBool(OptionRowIds.OutlineEnabled, false);
            Assert.That(_svc.OutlineEnabled, Is.False);
            _options.SetFloat(OptionRowIds.OutlineWidth, 4f);
            Assert.That(_svc.OutlineWidth, Is.EqualTo(4f));
            bool walls = _svc.OutlineThroughWalls;
            _options.SetBool(OptionRowIds.OutlineWalls, !walls);
            Assert.That(_svc.OutlineThroughWalls, Is.EqualTo(!walls));
            _options.SetFloat(OptionRowIds.OutlineDistance, 90f);
            Assert.That(_svc.OutlineMaxDistance, Is.EqualTo(90f));
            _options.SetChoice(OptionRowIds.OutlinePalette, (int)OutlinePalette.BlueYellowSafe);
            Assert.That(_svc.Palette, Is.EqualTo(OutlinePalette.BlueYellowSafe));
        }

        [Test]
        public void OutlineCategory_VisibilityAndColor_AreIndependentPerCategory()
        {
            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                _options.SetBool(OptionRowIds.OutlineVisible(category), false);
            }

            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                Assert.That(_svc.OutlineVisible(category), Is.False, category.ToString());
            }

            _options.SetBool(OptionRowIds.OutlineVisible(OutlineCategory.Weapon), true);
            Assert.That(_svc.OutlineVisible(OutlineCategory.Weapon), Is.True);
            Assert.That(_svc.OutlineVisible(OutlineCategory.Enemy), Is.False);

            _options.SetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy), 4);
            OutlineColorPresets.TryGet(4, out Color green);
            Assert.That(OutlineColorPresets.SameRgb(_svc.OutlineColor(OutlineCategory.Enemy), green), Is.True);
            Assert.That(_options.GetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy)), Is.EqualTo(4));
            Assert.That(OutlineColorPresets.SameRgb(_options.GetSwatch(OptionRowIds.OutlineColor(OutlineCategory.Enemy)), green), Is.True);
            Assert.That(_options.GetChoice(OptionRowIds.OutlineColor(OutlineCategory.Ally)), Is.EqualTo(0), "las otras siguen con la paleta");

            _options.SetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy), 0);
            Assert.That(_options.GetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy)), Is.EqualTo(0));
        }

        [Test]
        public void OutlineColor_AColorFromTheFileThatIsNoPreset_ShowsAsCustom()
        {
            _svc.SetOutlineColor(OutlineCategory.Item, new Color(0.123f, 0.456f, 0.789f, 1f));
            Assert.That(_options.GetChoice(OptionRowIds.OutlineColor(OutlineCategory.Item)), Is.EqualTo(-1));
        }

        [Test]
        public void OutlineColor_FollowsThePaletteWhileNothingIsCustom()
        {
            _options.SetChoice(OptionRowIds.OutlinePalette, (int)OutlinePalette.RedGreenSafe);
            foreach (OutlineCategory category in SettingsDefaults.OutlineCategories)
            {
                Assert.That(_options.GetChoice(OptionRowIds.OutlineColor(category)), Is.EqualTo(0), category.ToString());
                Assert.That(_options.GetSwatch(OptionRowIds.OutlineColor(category)),
                    Is.EqualTo(SettingsDefaults.PaletteColor(OutlinePalette.RedGreenSafe, category)));
            }
        }

        [Test]
        public void Performance_MapsToTheRightProperties()
        {
            _options.SetFloat(OptionRowIds.Particles, 0.55f);
            Assert.That(_svc.ParticleBudget, Is.EqualTo(0.55f).Within(1e-5f));
            _options.SetFloat(OptionRowIds.Decals, 130f);
            Assert.That(_svc.MaxDecals, Is.EqualTo(130));
            _options.SetFloat(OptionRowIds.Precipitation, 0.25f);
            Assert.That(_svc.PrecipitationDensity, Is.EqualTo(0.25f).Within(1e-5f));
            _options.SetFloat(OptionRowIds.OutlineBudget, 12f);
            Assert.That(_svc.OutlineBudget, Is.EqualTo(12));
        }

        [Test]
        public void Accessibility_MapsToTheRightProperties()
        {
            _options.SetBool(OptionRowIds.ReduceFlashes, true);
            Assert.That(_svc.ReduceFlashes, Is.True);
            _options.SetFloat(OptionRowIds.ShakeScale, 0.3f);
            Assert.That(_svc.ShakeScale, Is.EqualTo(0.3f).Within(1e-5f));
        }

        [Test]
        public void Effects_TurnOffOneByOne_AndTheServiceGateSeesIt()
        {
            IEffectTuning gate = _svc;
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                _options.SetBool(OptionRowIds.Effect(code), false);
                Assert.That(gate.IsEnabled(code), Is.False, code);
                for (int j = 0; j < EffectRoster.Count; j++)
                {
                    Assert.That(gate.IsEnabled(EffectRoster.At(j).Code), Is.EqualTo(j > i), "tras apagar " + code + ", mirando " + EffectRoster.At(j).Code);
                }
            }

            for (int i = 0; i < EffectRoster.Count; i++)
            {
                _options.SetBool(OptionRowIds.Effect(EffectRoster.At(i).Code), true);
            }

            for (int i = 0; i < EffectRoster.Count; i++)
            {
                Assert.That(gate.IsEnabled(EffectRoster.At(i).Code), Is.True);
            }
        }

        [Test]
        public void Effects_IntensityGoesToTheGate_AndReduceFlashesCapsOnlyTheFlashingOnes()
        {
            _options.SetFloat(OptionRowIds.Effect("LG-04"), 1.5f);
            _options.SetFloat(OptionRowIds.Effect("PS-01"), 1.5f);
            Assert.That(_svc.Intensity("LG-04"), Is.EqualTo(1.5f));
            Assert.That(_options.IsCapped("LG-04"), Is.False);

            _options.SetBool(OptionRowIds.ReduceFlashes, true);
            Assert.That(_svc.Intensity("LG-04"), Is.EqualTo(SettingsLimits.FlashCap), "la compuerta ve el tope");
            Assert.That(_options.GetFloat(OptionRowIds.Effect("LG-04")), Is.EqualTo(1.5f), "el panel muestra lo elegido");
            Assert.That(_options.IsCapped("LG-04"), Is.True);
            Assert.That(_options.IsCapped("PS-01"), Is.False, "PS-01 no tiene destellos");
            Assert.That(_svc.Intensity("PS-01"), Is.EqualTo(1.5f));

            _options.SetFloat(OptionRowIds.Effect("LG-04"), 0.4f);
            Assert.That(_options.IsCapped("LG-04"), Is.False, "por debajo del tope ya no hay nada limitado");
        }

        [Test]
        public void Achievements_ReflectTheMask_AndResetClearsThem()
        {
            Assert.That(_options.GetBool(OptionRowIds.Achievement(AchievementId.Tirador)), Is.False);
            _svc.MarkUnlocked(AchievementId.Tirador);
            _svc.MarkUnlocked(AchievementId.Veterano);
            Assert.That(_options.GetBool(OptionRowIds.Achievement(AchievementId.Tirador)), Is.True);
            Assert.That(_options.GetBool(OptionRowIds.Achievement(AchievementId.Veterano)), Is.True);
            Assert.That(_options.GetBool(OptionRowIds.Achievement(AchievementId.Furia)), Is.False);
            _options.Invoke(OptionRowIds.AchievementsReset);
            Assert.That(_svc.UnlockedMask, Is.EqualTo(0));
        }

        [Test]
        public void Actions_ResetWhatTheyPromise()
        {
            _svc.SetEnabled("PS-01", false);
            _svc.SetIntensity("PS-02", 0.2f);
            _options.Invoke(OptionRowIds.EffectReset("PS-01"));
            Assert.That(_svc.IsEnabled("PS-01"), Is.True);
            Assert.That(_svc.UserIntensity("PS-02"), Is.EqualTo(0.2f), "el reinicio de uno no toca a los demás");
            _options.Invoke(OptionRowIds.EffectsResetAll);
            Assert.That(_svc.UserIntensity("PS-02"), Is.EqualTo(1f));

            _svc.MarkUnlocked(AchievementId.Medico);
            _svc.SetReduceFlashes(true);
            _svc.SetOutlineWidth(6f);
            _options.Invoke(OptionRowIds.ResetAll);
            Assert.That(_svc.ReduceFlashes, Is.False);
            Assert.That(_svc.OutlineWidth, Is.EqualTo(SettingsLimits.DefaultOutlineWidth));
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0), "restablecer todo conserva los logros");
        }

        [Test]
        public void UnknownIds_AreHarmless()
        {
            Assert.DoesNotThrow(() =>
            {
                _options.SetBool("nope", true);
                _options.SetFloat("nope", 3f);
                _options.SetChoice("nope", 2);
                _options.SetChoice(OptionRowIds.Quality, 99);
                _options.SetChoice(OptionRowIds.OutlinePalette, -3);
                _options.SetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy), 99);
                _options.Invoke("nope");
                _options.Invoke(OptionRowIds.EffectReset("XX-99"));
            });
            Assert.That(_options.GetBool("nope"), Is.False);
            Assert.That(_options.GetFloat("nope"), Is.EqualTo(0f));
            Assert.That(_options.GetChoice("nope"), Is.EqualTo(-1));
            Assert.That(_svc.IsDirty, Is.False, "nada de eso cambió un ajuste");
        }

        [Test]
        public void Changed_ForwardsTheServiceEvent_AndCanBeUnsubscribed()
        {
            int calls = 0;
            System.Action handler = () => calls++;
            _options.Changed += handler;
            _options.SetBool(OptionRowIds.ReduceFlashes, true);
            Assert.That(calls, Is.GreaterThan(0));
            int before = calls;
            _options.Changed -= handler;
            _options.SetBool(OptionRowIds.ReduceFlashes, false);
            Assert.That(calls, Is.EqualTo(before));
        }

        [Test]
        public void EveryChange_IsSavedAndComesBackAfterReloading()
        {
            _options.SetBool(OptionRowIds.Effect("EC-01"), false);
            _options.SetFloat(OptionRowIds.Effect("PS-03"), 0.65f);
            _options.SetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy), 2);
            _options.SetChoice(OptionRowIds.OutlinePalette, (int)OutlinePalette.RedGreenSafe);
            _options.SetFloat(OptionRowIds.Decals, 70f);
            _options.SetBool(OptionRowIds.ReduceFlashes, true);
            Assert.That(_svc.Flush(), Is.True);

            SettingsService reloaded = SettingsService.Load(new SettingsRepository(_mem));
            var again = new SettingsServiceOptions(reloaded);
            Assert.That(again.GetBool(OptionRowIds.Effect("EC-01")), Is.False);
            Assert.That(again.GetFloat(OptionRowIds.Effect("PS-03")), Is.EqualTo(0.65f).Within(1e-5f));
            Assert.That(again.GetChoice(OptionRowIds.OutlineColor(OutlineCategory.Enemy)), Is.EqualTo(2));
            Assert.That(again.GetChoice(OptionRowIds.OutlinePalette), Is.EqualTo((int)OutlinePalette.RedGreenSafe));
            Assert.That(again.GetFloat(OptionRowIds.Decals), Is.EqualTo(70f));
            Assert.That(again.GetBool(OptionRowIds.ReduceFlashes), Is.True);
        }

        [Test]
        public void Constructor_RejectsNull()
        {
            Assert.Throws<System.ArgumentNullException>(() => new SettingsServiceOptions(null));
        }
    }
}
