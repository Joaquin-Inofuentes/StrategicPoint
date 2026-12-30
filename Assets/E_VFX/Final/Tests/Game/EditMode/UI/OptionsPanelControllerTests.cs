// VFXFinal · WP-26 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>El controller del panel con una vista falsa y el servicio de ajustes real (sin Unity).</summary>
    [Category("UI")]
    public sealed class OptionsPanelControllerTests
    {
        private MemorySettingsStorage _mem;
        private SettingsService _svc;
        private CueBus _bus;
        private List<EffectTuningCue> _tunings;
        private FakeOptionsView _view;
        private FakeEffectPreview _preview;
        private PassThroughTextProvider _text;
        private OptionsPanelController _controller;
        private OptionsPage[] _pages;

        [SetUp]
        public void SetUp()
        {
            _mem = new MemorySettingsStorage();
            _svc = SettingsService.Load(new SettingsRepository(_mem));
            _bus = new CueBus(new ListLog());
            _tunings = new List<EffectTuningCue>();
            _bus.Subscribe((in EffectTuningCue c) => _tunings.Add(c));
            _svc.AttachBus(_bus);
            _view = new FakeOptionsView();
            _preview = new FakeEffectPreview();
            _text = new PassThroughTextProvider();
            _pages = OptionsCatalog.Build();
            _controller = new OptionsPanelController(_view, new SettingsServiceOptions(_svc), _pages, _preview, _text);
        }

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        private static int StatefulRows(OptionsPage page)
        {
            int n = 0;
            foreach (OptionRow row in page.Rows)
            {
                if (row.Kind != OptionRowKind.Header && row.Kind != OptionRowKind.Action)
                {
                    n++;
                }
            }

            return n;
        }

        // ------------------------------------------------------------------ abrir y cerrar

        [Test]
        public void Construction_BuildsTheViewOnce_AndStartsClosed()
        {
            Assert.That(_view.BuildCount, Is.EqualTo(1));
            Assert.That(_view.Pages, Is.SameAs(_pages));
            Assert.That(_view.Open, Is.False);
            Assert.That(_controller.IsOpen, Is.False);
            Assert.That(_view.SetRowCalls, Is.EqualTo(0), "cerrado no se pinta nada");
        }

        [Test]
        public void Open_ShowsFirstPage_AndPaintsItsRows()
        {
            bool? last = null;
            _controller.OpenChanged += open => last = open;
            _controller.Open();
            Assert.That(_view.Open, Is.True);
            Assert.That(_view.Page, Is.EqualTo(0));
            Assert.That(_view.Rows.Count, Is.EqualTo(StatefulRows(_pages[0])));
            Assert.That(_controller.IsOpen, Is.True);
            Assert.That(last, Is.True);
        }

        [Test]
        public void Open_Twice_PaintsOnce()
        {
            _controller.Open();
            int calls = _view.SetRowCalls;
            _controller.Open();
            Assert.That(_view.SetRowCalls, Is.EqualTo(calls));
        }

        [Test]
        public void Close_HidesAndClearsStatusAndConfirmation()
        {
            _controller.Open();
            _view.RaiseAction(OptionRowIds.ResetAll);
            Assert.That(_view.ConfirmShown, Is.True);
            bool? last = null;
            _controller.OpenChanged += open => last = open;
            _controller.Close();
            Assert.That(_view.Open, Is.False);
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_controller.PendingConfirm, Is.Null);
            Assert.That(_view.Status, Is.Empty);
            Assert.That(last, Is.False);
            _controller.Close();
        }

        [Test]
        public void Toggle_FlipsOpenState()
        {
            _controller.Toggle();
            Assert.That(_controller.IsOpen, Is.True);
            _controller.Toggle();
            Assert.That(_controller.IsOpen, Is.False);
        }

        [Test]
        public void ReopeningKeepsThePageTheUserWasOn()
        {
            _controller.Open();
            _view.RaisePage(3);
            _controller.Close();
            _controller.Open();
            Assert.That(_view.Page, Is.EqualTo(3));
        }

        // ------------------------------------------------------------------ pestañas

        [Test]
        public void PageSelected_ShowsThatPage_AndPaintsItsRows()
        {
            _controller.Open();
            _view.RaisePage((int)OptionsPageId.Effects);
            Assert.That(_view.Page, Is.EqualTo(1));
            int effects = 0;
            foreach (string id in _view.Rows.Keys)
            {
                if (OptionRowIds.TryEffect(id, out string _))
                {
                    effects++;
                }
            }

            Assert.That(effects, Is.EqualTo(39));
            Assert.That(_controller.PageIndex, Is.EqualTo(1));
        }

        [Test]
        public void PageSelected_TheSamePageOrAnInvalidOne_DoesNothing()
        {
            _controller.Open();
            int calls = _view.SetRowCalls;
            _view.RaisePage(0);
            _view.RaisePage(-1);
            _view.RaisePage(99);
            Assert.That(_view.SetRowCalls, Is.EqualTo(calls));
            Assert.That(_controller.PageIndex, Is.EqualTo(0));
        }

        [Test]
        public void StepPage_WrapsBothWays_AndShoulderEventsDoTheSame()
        {
            _controller.Open();
            _controller.StepPage(-1);
            Assert.That(_controller.PageIndex, Is.EqualTo(5));
            _view.RaisePageStep(1);
            Assert.That(_controller.PageIndex, Is.EqualTo(0));
            _view.RaisePageStep(1);
            Assert.That(_controller.PageIndex, Is.EqualTo(1));
        }

        [Test]
        public void StepPage_WhileClosed_IsIgnored()
        {
            _controller.StepPage(1);
            Assert.That(_controller.PageIndex, Is.EqualTo(0));
        }

        [Test]
        public void ChangingPage_DropsAnOpenConfirmation()
        {
            _controller.Open();
            _view.RaiseAction(OptionRowIds.ResetAll);
            _view.RaisePage(2);
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_controller.PendingConfirm, Is.Null);
        }

        // ------------------------------------------------------------------ interruptores y deslizadores

        [Test]
        public void EffectToggle_AppliesRightAway_ToTheServiceTheGateAndTheView()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.PS-01", false);
            Assert.That(_svc.IsEnabled("PS-01"), Is.False);
            OptionRowState state = _view.Rows["fx.PS-01"];
            Assert.That(state.IsOn, Is.False);
            Assert.That(state.Interactable, Is.False, "apagado: deslizador y Probar apagados");
            _view.RaiseToggle("fx.PS-01", true);
            Assert.That(_svc.IsEnabled("PS-01"), Is.True);
            Assert.That(_view.Rows["fx.PS-01"].Interactable, Is.True);
        }

        [Test]
        public void EffectToggle_OnAPersistentEffect_PublishesTheTuningCueImmediately()
        {
            _controller.Open();
            _view.RaisePage(1);
            EffectRoster.TryFind("SH-OP-02", out EffectRosterEntry persistent);
            _tunings.Clear();
            _view.RaiseToggle("fx.SH-OP-02", false);
            Assert.That(_tunings.Count, Is.EqualTo(1));
            Assert.That(_tunings[0].EffectNumber, Is.EqualTo(persistent.Number));
            Assert.That(_tunings[0].Enabled, Is.False);
        }

        [Test]
        public void TurningOffAWarnedEffect_ShowsTheWarningWithItsName()
        {
            _controller.Open();
            _view.RaisePage(1);
            EffectRoster.TryFind("SH-TR-03", out EffectRosterEntry entry);
            Assert.That(entry.WarnWhenDisabled, Is.True);
            _view.RaiseToggle("fx.SH-TR-03", false);
            StringAssert.Contains(entry.DisplayName, _view.Status);
            StringAssert.StartsWith("Apagado", _view.Status);
            _view.RaiseToggle("fx.SH-TR-03", true);
            Assert.That(_view.Status, Is.Empty, "al volver a encenderlo el aviso se va");
        }

        [Test]
        public void TurningOffAnUnwarnedEffect_ShowsNoWarning()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.PS-01", false);
            Assert.That(_view.Status, Is.Empty);
        }

        [Test]
        public void EffectSlider_SnapsToFivePoints_AndShowsThePercentage()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseSlider("fx.PS-01", 0.73f);
            Assert.That(_svc.UserIntensity("PS-01"), Is.EqualTo(0.75f).Within(1e-5f));
            Assert.That(_view.Rows["fx.PS-01"].ValueText, Is.EqualTo("75 %"));
            _view.RaiseSlider("fx.PS-01", 9f);
            Assert.That(_svc.UserIntensity("PS-01"), Is.EqualTo(1.5f));
            Assert.That(_view.Rows["fx.PS-01"].ValueText, Is.EqualTo("150 %"));
            _view.RaiseSlider("fx.PS-01", -2f);
            Assert.That(_svc.UserIntensity("PS-01"), Is.EqualTo(0f));
        }

        [Test]
        public void Slider_NotANumber_FallsBackToTheMinimum()
        {
            _controller.Open();
            _view.RaisePage(3);
            _view.RaiseSlider(OptionRowIds.Decals, float.NaN);
            Assert.That(_svc.MaxDecals, Is.EqualTo(0));
        }

        [Test]
        public void IntegerSliders_AreStoredAsWholeNumbers()
        {
            _controller.Open();
            _view.RaisePage(3);
            _view.RaiseSlider(OptionRowIds.Decals, 133f);
            Assert.That(_svc.MaxDecals, Is.EqualTo(130));
            _view.RaiseSlider(OptionRowIds.OutlineBudget, 11.6f);
            Assert.That(_svc.OutlineBudget, Is.EqualTo(12));
            Assert.That(_view.Rows[OptionRowIds.OutlineBudget].ValueText, Is.EqualTo("12"));
        }

        [Test]
        public void ReduceFlashes_MarksTheCappedEffects_WithANote()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseSlider("fx.LG-04", 1.5f);
            Assert.That(_view.Rows["fx.LG-04"].Note, Is.Empty);
            _view.RaisePage(4);
            _view.RaiseToggle(OptionRowIds.ReduceFlashes, true);
            _view.RaisePage(1);
            StringAssert.Contains("Reducir destellos", _view.Rows["fx.LG-04"].Note);
            Assert.That(_view.Rows["fx.LG-04"].Value, Is.EqualTo(1.5f), "se muestra lo elegido");
            Assert.That(_view.Rows["fx.PS-01"].Note, Is.Empty);
        }

        [Test]
        public void WrongKindOfEvent_IsIgnored()
        {
            _controller.Open();
            _view.RaiseToggle(OptionRowIds.Quality, true);
            _view.RaiseSlider(OptionRowIds.Integration, 0.2f);
            _view.RaiseChoice(OptionRowIds.RenderScale, 1);
            _view.RaiseAction(OptionRowIds.Volume);
            Assert.That(_svc.IsDirty, Is.False);
        }

        [Test]
        public void UnknownIds_DoNotThrow()
        {
            _controller.Open();
            Assert.DoesNotThrow(() =>
            {
                _view.RaiseToggle("nope", true);
                _view.RaiseSlider("nope", 1f);
                _view.RaiseChoice("nope", 1);
                _view.RaiseAction("nope");
                _view.RaiseAction("fx.XX-99.test");
                _view.RaiseAction("fx.XX-99.reset");
            });
            Assert.That(_svc.IsDirty, Is.False);
        }

        // ------------------------------------------------------------------ listas

        [Test]
        public void Quality_StepsThroughTheFourProfiles_AndAppliesThePreset()
        {
            _controller.Open();
            Assert.That(_view.Rows[OptionRowIds.Quality].ChoiceText, Is.EqualTo("Automático"));
            _view.RaiseChoice(OptionRowIds.Quality, 1);
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.Low));
            Assert.That(_view.Rows[OptionRowIds.Quality].ChoiceText, Is.EqualTo("Baja"));
            Assert.That(_view.Rows[OptionRowIds.RenderScale].Value, Is.EqualTo(0.75f).Within(1e-5f), "el preset se ve en la fila de al lado");
            _view.RaiseChoice(OptionRowIds.Quality, -1);
            _view.RaiseChoice(OptionRowIds.Quality, -1);
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.High), "da la vuelta hacia atrás");
            _view.RaiseChoice(OptionRowIds.Quality, 1);
            Assert.That(_svc.Quality, Is.EqualTo(QualityProfile.Auto), "y hacia adelante");
        }

        [Test]
        public void AutomaticQuality_FollowsTheGame_AndTheOpenPanelRepaints()
        {
            _controller.Open();
            _svc.SetAutomaticLevel(QualityProfile.Low);
            Assert.That(_view.Rows[OptionRowIds.RenderScale].Value, Is.EqualTo(0.75f).Within(1e-5f));
        }

        [Test]
        public void OutlineColor_ChoiceCyclesThroughPaletteAndPresets()
        {
            _controller.Open();
            _view.RaisePage(2);
            string id = OptionRowIds.OutlineColor(OutlineCategory.Enemy);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Paleta"));
            _view.RaiseChoice(id, 1);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Rojo"));
            OutlineColorPresets.TryGet(1, out UnityEngine.Color red);
            Assert.That(OutlineColorPresets.SameRgb(_view.Rows[id].Swatch, red), Is.True);
            _view.RaiseChoice(id, -1);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Paleta"));
            _view.RaiseChoice(id, -1);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Blanco"), "de la paleta hacia atrás da la vuelta al último color");
        }

        [Test]
        public void ACustomColorFromTheFile_ShowsAsOwn_AndTheNextStepStartsFromTheFirstOption()
        {
            _svc.SetOutlineColor(OutlineCategory.Weapon, new UnityEngine.Color(0.1f, 0.2f, 0.3f, 1f));
            _controller.Open();
            _view.RaisePage(2);
            string id = OptionRowIds.OutlineColor(OutlineCategory.Weapon);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Propio"));
            _view.RaiseChoice(id, 1);
            Assert.That(_view.Rows[id].ChoiceText, Is.EqualTo("Paleta"));
        }

        // ------------------------------------------------------------------ probar

        [Test]
        public void EffectRows_ReportWhetherTheyCanBePreviewed()
        {
            _preview.Available.Add("LG-01");
            _controller.Open();
            _view.RaisePage(1);
            Assert.That(_view.Rows["fx.LG-01"].CanPreview, Is.True);
            Assert.That(_view.Rows["fx.LG-02"].CanPreview, Is.False);
        }

        [Test]
        public void Preview_FiresTheEffect_WhenOnAndIntegrationIsOn()
        {
            _preview.Available.Add("LG-01");
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseAction(OptionRowIds.EffectTest("LG-01"));
            Assert.That(_preview.Fired, Is.EqualTo(new[] { "LG-01" }));
            Assert.That(_view.Status, Is.EqualTo("Probando."));
        }

        [Test]
        public void Preview_OfADisabledEffect_AsksToTurnItOn_AndDoesNotFire()
        {
            _preview.Available.Add("LG-01");
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.LG-01", false);
            _view.RaiseAction(OptionRowIds.EffectTest("LG-01"));
            Assert.That(_preview.Fired, Is.Empty);
            StringAssert.Contains("Encendé", _view.Status);
        }

        [Test]
        public void Preview_WithTheIntegrationOff_SaysSo_AndDoesNotFire()
        {
            _preview.Available.Add("LG-01");
            _controller.Open();
            _view.RaiseToggle(OptionRowIds.Integration, false);
            _view.RaisePage(1);
            _view.RaiseAction(OptionRowIds.EffectTest("LG-01"));
            Assert.That(_preview.Fired, Is.Empty);
            StringAssert.Contains("apagados", _view.Status);
        }

        [Test]
        public void Preview_NotAvailable_SaysItIsSeenOnlyWhilePlaying()
        {
            _preview.Result = PreviewResult.NotAvailable;
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseAction(OptionRowIds.EffectTest("PP-02"));
            StringAssert.Contains("sólo jugando", _view.Status);
        }

        [Test]
        public void NullPreview_MeansNoPreviewAnywhere()
        {
            _controller.Dispose();
            _controller = new OptionsPanelController(_view, new SettingsServiceOptions(_svc), _pages, null, _text);
            _controller.Open();
            _view.RaisePage(1);
            foreach (KeyValuePair<string, OptionRowState> pair in _view.Rows)
            {
                Assert.That(pair.Value.CanPreview, Is.False, pair.Key);
            }
        }

        // ------------------------------------------------------------------ reinicios y confirmación

        [Test]
        public void ResetEffect_RestoresOnlyThatEffect_WithoutAsking()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.PS-01", false);
            _view.RaiseSlider("fx.PS-02", 0.3f);
            _view.RaiseAction(OptionRowIds.EffectReset("PS-01"));
            Assert.That(_svc.IsEnabled("PS-01"), Is.True);
            Assert.That(_svc.UserIntensity("PS-02"), Is.EqualTo(0.3f).Within(1e-5f));
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_view.Rows["fx.PS-01"].IsOn, Is.True);
        }

        [Test]
        public void ResetAllEffects_NeedsNoConfirmation()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.PS-01", false);
            _view.RaiseSlider("fx.PS-02", 0.3f);
            _view.RaiseAction(OptionRowIds.EffectsResetAll);
            Assert.That(_svc.IsEnabled("PS-01"), Is.True);
            Assert.That(_svc.UserIntensity("PS-02"), Is.EqualTo(1f));
            Assert.That(_view.ConfirmShown, Is.False);
        }

        [Test]
        public void ResetAchievements_AsksFirst_Cancel_KeepsThem()
        {
            _svc.MarkUnlocked(AchievementId.Furia);
            _controller.Open();
            _view.RaisePage(5);
            _view.RaiseAction(OptionRowIds.AchievementsReset);
            Assert.That(_view.ConfirmShown, Is.True);
            StringAssert.Contains("logros", _view.ConfirmQuestion);
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0), "todavía no se borró nada");
            _view.RaiseConfirmCancelled();
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0));
            Assert.That(_controller.PendingConfirm, Is.Null);
        }

        [Test]
        public void ResetAchievements_Accept_ClearsThem_AndRepaintsTheList()
        {
            _svc.MarkUnlocked(AchievementId.Furia);
            _controller.Open();
            _view.RaisePage(5);
            string id = OptionRowIds.Achievement(AchievementId.Furia);
            Assert.That(_view.Rows[id].ValueText, Is.EqualTo("Desbloqueado"));
            _view.RaiseAction(OptionRowIds.AchievementsReset);
            _view.RaiseConfirmAccepted();
            Assert.That(_svc.UnlockedMask, Is.EqualTo(0));
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_view.Rows[id].ValueText, Is.EqualTo("Bloqueado"));
            Assert.That(_view.Status, Is.EqualTo("Listo."));
        }

        [Test]
        public void ConfirmAccepted_WithNothingPending_DoesNothing()
        {
            _svc.MarkUnlocked(AchievementId.Furia);
            _controller.Open();
            _view.RaiseConfirmAccepted();
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0));
        }

        [Test]
        public void ResetAll_AsksFirst_ThenRestoresDefaults_KeepingTheAchievements()
        {
            _svc.MarkUnlocked(AchievementId.Furia);
            _svc.SetEnabled("PS-01", false);
            _svc.SetReduceFlashes(true);
            _controller.Open();
            _view.RaiseAction(OptionRowIds.ResetAll);
            Assert.That(_view.ConfirmShown, Is.True);
            Assert.That(_svc.IsEnabled("PS-01"), Is.False);
            _view.RaiseConfirmAccepted();
            Assert.That(_svc.IsEnabled("PS-01"), Is.True);
            Assert.That(_svc.ReduceFlashes, Is.False);
            Assert.That(_svc.UnlockedMask, Is.Not.EqualTo(0));
        }

        [Test]
        public void CloseRequest_WithAConfirmationOpen_OnlyCancelsIt()
        {
            _controller.Open();
            _view.RaiseAction(OptionRowIds.ResetAll);
            _view.RaiseClose();
            Assert.That(_view.ConfirmShown, Is.False);
            Assert.That(_controller.IsOpen, Is.True, "el primer Esc cancela la pregunta");
            _view.RaiseClose();
            Assert.That(_controller.IsOpen, Is.False, "el segundo cierra el panel");
        }

        // ------------------------------------------------------------------ texto, liberar, guardado

        [Test]
        public void LanguageChange_RebuildsTheView_AndRepaintsWhileOpen()
        {
            _controller.Open();
            _view.RaisePage(1);
            int builds = _view.BuildCount;
            _text.RaiseChanged();
            Assert.That(_view.BuildCount, Is.EqualTo(builds + 1));
            Assert.That(_view.Open, Is.True);
            Assert.That(_view.Page, Is.EqualTo(1));
            Assert.That(_view.Rows.Count, Is.EqualTo(56), "tras reconstruir vuelve a pintar la pestaña actual");
        }

        [Test]
        public void LanguageChange_WhileClosed_RebuildsButPaintsNothing()
        {
            int calls = _view.SetRowCalls;
            _text.RaiseChanged();
            Assert.That(_view.BuildCount, Is.EqualTo(2));
            Assert.That(_view.SetRowCalls, Is.EqualTo(calls));
            Assert.That(_view.Open, Is.False);
        }

        [Test]
        public void ExternalSettingsChange_RepaintsTheOpenPage_ButNotWhenClosed()
        {
            _controller.Open();
            _svc.SetMasterVolume(0.2f);
            Assert.That(_view.Rows[OptionRowIds.Volume].Value, Is.EqualTo(0.2f).Within(1e-5f));
            _controller.Close();
            int calls = _view.SetRowCalls;
            _svc.SetMasterVolume(0.9f);
            Assert.That(_view.SetRowCalls, Is.EqualTo(calls));
        }

        [Test]
        public void Dispose_UnsubscribesEverything()
        {
            _controller.Open();
            _controller.Dispose();
            int calls = _view.SetRowCalls;
            _view.RaiseToggle(OptionRowIds.Integration, false);
            _view.RaiseSlider(OptionRowIds.Volume, 0.1f);
            _view.RaisePage(2);
            _view.RaiseClose();
            _svc.SetMasterVolume(0.3f);
            _text.RaiseChanged();
            Assert.That(_svc.IntegrationEnabled, Is.True);
            Assert.That(_view.SetRowCalls, Is.EqualTo(calls));
            Assert.That(_view.BuildCount, Is.EqualTo(1));
            Assert.That(_view.Open, Is.True, "ya no escucha: el cierre no llega");
            Assert.DoesNotThrow(_controller.Dispose);
        }

        [Test]
        public void Disposed_CannotBeOpened()
        {
            _controller.Dispose();
            _controller.Open();
            Assert.That(_controller.IsOpen, Is.False);
        }

        [Test]
        public void EverythingTheUserChanges_IsSaved_AfterTheDebounce()
        {
            _controller.Open();
            _view.RaisePage(1);
            _view.RaiseToggle("fx.EC-01", false);
            Assert.That(_mem.Writes, Is.EqualTo(0), "guarda con retardo, no en cada tecla");
            _svc.Tick(0.4f);
            Assert.That(_mem.Writes, Is.EqualTo(0));
            _svc.Tick(0.7f);
            Assert.That(_mem.Writes, Is.EqualTo(1));
            SettingsService reloaded = SettingsService.Load(new SettingsRepository(_mem));
            Assert.That(reloaded.IsEnabled("EC-01"), Is.False);
        }

        [Test]
        public void Constructor_RejectsNulls()
        {
            var options = new SettingsServiceOptions(_svc);
            Assert.Throws<System.ArgumentNullException>(() => new OptionsPanelController(null, options, _pages, _preview, _text));
            Assert.Throws<System.ArgumentNullException>(() => new OptionsPanelController(_view, null, _pages, _preview, _text));
            Assert.Throws<System.ArgumentNullException>(() => new OptionsPanelController(_view, options, null, _preview, _text));
            Assert.Throws<System.ArgumentNullException>(() => new OptionsPanelController(_view, options, _pages, _preview, null));
        }

        [Test]
        public void StateOf_DescribesEachKindOfRow()
        {
            foreach (OptionsPage page in _pages)
            {
                foreach (OptionRow row in page.Rows)
                {
                    if (row.Kind == OptionRowKind.Header || row.Kind == OptionRowKind.Action)
                    {
                        continue;
                    }

                    OptionRowState state = _controller.StateOf(row);
                    Assert.That(state.Id, Is.EqualTo(row.Id));
                    Assert.That(state.ValueText, Is.Not.Null);
                    if (row.Kind == OptionRowKind.Slider || row.Kind == OptionRowKind.Effect)
                    {
                        Assert.That(state.ValueText, Is.Not.Empty, row.Id);
                        Assert.That(state.Value, Is.InRange(row.Min - 1e-4f, row.Max + 1e-4f), row.Id);
                    }

                    if (row.Kind == OptionRowKind.Choice)
                    {
                        Assert.That(state.ChoiceText, Is.Not.Empty, row.Id);
                        Assert.That(state.ChoiceIndex, Is.InRange(0, row.Choices.Length - 1), row.Id);
                    }
                }
            }
        }
    }
}
