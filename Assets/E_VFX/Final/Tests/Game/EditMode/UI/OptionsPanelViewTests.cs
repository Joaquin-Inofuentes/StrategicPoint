// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Settings;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Tests.Game.EditMode
{
    /// <summary>
    /// La vista real (lienzo, pestañas, filas) y el panel completo armado sobre ella, en el editor y sin juego. Necesitan
    /// objetos de Unity: fuera del editor (VfxTestRunner) quedan inconclusas, no falladas.
    /// </summary>
    [Category("UI")]
    public sealed class OptionsPanelViewTests
    {
        private sealed class CountingDresser : IControlDresser
        {
            public int Sliders;
            public int Toggles;
            public int Buttons;
            public bool PaintsToggle;

            public void DressSlider(SliderParts parts)
            {
                Sliders++;
                Assert.That(parts.Slider, Is.Not.Null);
                Assert.That(parts.Track, Is.Not.Null);
                Assert.That(parts.Handle, Is.Not.Null);
                Assert.That(parts.Core, Is.Not.Null);
                Assert.That(parts.Chip, Is.Not.Null);
                Assert.That(parts.Value, Is.Not.Null);
            }

            public bool DressToggle(ToggleParts parts)
            {
                Toggles++;
                Assert.That(parts.Toggle, Is.Not.Null);
                Assert.That(parts.Background, Is.Not.Null);
                Assert.That(parts.Knob, Is.Not.Null);
                return PaintsToggle;
            }

            public void DressButton(Button button, bool primary)
            {
                Buttons++;
            }
        }

        private OptionsPanelView _view;
        private OptionsPage[] _pages;
        private PassThroughTextProvider _text;

        [SetUp]
        public void SetUp()
        {
            Require();
            _text = new PassThroughTextProvider();
            _pages = OptionsCatalog.Build();
        }

        [TearDown]
        public void TearDown()
        {
            if (_view != null)
            {
                UnityEngine.Object.DestroyImmediate(_view.gameObject);
                _view = null;
            }
        }

        private static void Require()
        {
            try
            {
                var probe = new GameObject("VFXF_Sonda");
                UnityEngine.Object.DestroyImmediate(probe);
            }
            catch (Exception exception)
            {
                Assert.Inconclusive("Necesita el editor de Unity (objetos nativos): " + exception.GetType().Name);
            }
        }

        private OptionsPanelView Make(IControlDresser dresser = null)
        {
            _view = OptionsPanelView.Create(OptionsStyle.CreateDefault(), dresser, 100);
            _view.CoalesceCloseInSameFrame = false;
            _view.Build(_pages, _text);
            return _view;
        }

        private static IEnumerable<Transform> Descendants(Transform root)
        {
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                yield return child;
                foreach (Transform grand in Descendants(child))
                {
                    yield return grand;
                }
            }
        }

        // ------------------------------------------------------------------ estructura

        [Test]
        public void Create_BuildsAHiddenOverlayCanvas_With960x540Reference()
        {
            OptionsPanelView view = Make();
            Canvas canvas = view.GetComponent<Canvas>();
            Assert.That(canvas.renderMode, Is.EqualTo(RenderMode.ScreenSpaceOverlay));
            Assert.That(canvas.sortingOrder, Is.EqualTo(100));
            CanvasScaler scaler = view.GetComponent<CanvasScaler>();
            Assert.That(scaler.referenceResolution, Is.EqualTo(new Vector2(960f, 540f)));
            Assert.That(scaler.matchWidthOrHeight, Is.EqualTo(OptionsLayoutMath.Match));
            Assert.That(view.IsOpen, Is.False);
            Assert.That(view.GetComponent<GraphicRaycaster>(), Is.Not.Null);
        }

        [Test]
        public void EveryObjectWeCreate_StartsWithTheVfxfPrefix()
        {
            OptionsPanelView view = Make();
            Assert.That(view.name, Does.StartWith("VFXF_"));
            foreach (Transform t in Descendants(view.transform))
            {
                Assert.That(t.name, Does.StartWith("VFXF_"), t.name);
            }
        }

        [Test]
        public void Build_MakesOneTabAndOnePagePerPage()
        {
            OptionsPanelView view = Make();
            for (int i = 0; i < _pages.Length; i++)
            {
                Assert.That(view.PageRoot(i), Is.Not.Null, _pages[i].Title);
            }

            Assert.That(view.PageRoot(_pages.Length), Is.Null);
            int tabs = 0;
            foreach (Transform t in Descendants(view.transform))
            {
                if (IsTab(t))
                {
                    tabs++;
                }
            }

            Assert.That(tabs, Is.EqualTo(6));
        }

        /// <summary>El botón de una pestaña (VFXF_Tab_&lt;id&gt;), no su texto (VFXF_Tab_&lt;id&gt;_Text). G3-03.</summary>
        private static bool IsTab(Transform t)
        {
            return t.name.StartsWith("VFXF_Tab_", StringComparison.Ordinal) && !t.name.EndsWith("_Text", StringComparison.Ordinal);
        }

        [Test]
        public void Build_MakesAControlSetForEveryRow()
        {
            OptionsPanelView view = Make();
            int effects = 0;
            foreach (OptionsPage page in _pages)
            {
                foreach (OptionRow row in page.Rows)
                {
                    if (row.Kind == OptionRowKind.Header)
                    {
                        Assert.That(view.Widgets(row.Id), Is.Null);
                        continue;
                    }

                    RowWidgets w = view.Widgets(row.Id);
                    Assert.That(w, Is.Not.Null, row.Id);
                    switch (row.Kind)
                    {
                        case OptionRowKind.Toggle:
                            Assert.That(w.Toggle, Is.Not.Null, row.Id);
                            break;
                        case OptionRowKind.Slider:
                            Assert.That(w.Slider, Is.Not.Null, row.Id);
                            Assert.That(w.Value, Is.Not.Null, row.Id);
                            Assert.That(w.Slider.wholeNumbers, Is.True);
                            Assert.That(w.Slider.maxValue, Is.EqualTo(row.StepCount - 1));
                            break;
                        case OptionRowKind.Choice:
                            Assert.That(w.ChoiceLabel, Is.Not.Null, row.Id);
                            Assert.That(w.Swatch != null, Is.EqualTo(row.HasSwatch), row.Id);
                            break;
                        case OptionRowKind.Info:
                            Assert.That(w.Value, Is.Not.Null, row.Id);
                            break;
                        case OptionRowKind.Effect:
                            effects++;
                            Assert.That(w.Toggle, Is.Not.Null, row.Id);
                            Assert.That(w.Slider, Is.Not.Null, row.Id);
                            Assert.That(w.TestButton, Is.Not.Null, row.Id);
                            Assert.That(w.ResetButton, Is.Not.Null, row.Id);
                            Assert.That(w.Note, Is.Not.Null, row.Id);
                            Assert.That(w.Slider.maxValue, Is.EqualTo(30f), "0 a 150 % de a 5");
                            break;
                    }
                }
            }

            Assert.That(effects, Is.EqualTo(39));
        }

        [Test]
        public void Build_Twice_ReplacesThePagesInsteadOfDuplicatingThem()
        {
            OptionsPanelView view = Make();
            RowWidgets first = view.Widgets("fx.PS-01");
            view.Build(_pages, _text);
            RowWidgets second = view.Widgets("fx.PS-01");
            Assert.That(second, Is.Not.SameAs(first));
            int tabs = 0;
            foreach (Transform t in Descendants(view.transform))
            {
                if (t.gameObject.activeSelf && IsTab(t))
                {
                    tabs++;
                }
            }

            Assert.That(tabs, Is.EqualTo(6));
        }

        [Test]
        public void BuildBeforeCreate_AndNullArguments_AreRejected()
        {
            OptionsPanelView view = Make();
            Assert.Throws<ArgumentNullException>(() => view.Build(null, _text));
            Assert.Throws<ArgumentNullException>(() => view.Build(_pages, null));
            Assert.Throws<ArgumentNullException>(() => OptionsPanelView.Create(null, null, 0));
        }

        // ------------------------------------------------------------------ abrir, pestañas, aviso

        [Test]
        public void SetOpen_ShowsAndHidesTheFrame()
        {
            OptionsPanelView view = Make();
            view.SetOpen(true);
            Assert.That(view.IsOpen, Is.True);
            view.SetOpen(false);
            Assert.That(view.IsOpen, Is.False);
        }

        [Test]
        public void ShowPage_ActivatesOnlyThatPage_AndPointsTheScrollAtIt()
        {
            OptionsPanelView view = Make();
            view.ShowPage(2);
            for (int i = 0; i < _pages.Length; i++)
            {
                Assert.That(view.PageRoot(i).gameObject.activeSelf, Is.EqualTo(i == 2), "pestaña " + i);
            }

            Assert.That(view.PageIndex, Is.EqualTo(2));
            ScrollRect scroll = view.GetComponentInChildren<ScrollRect>(true);
            Assert.That(scroll.content, Is.SameAs(view.PageRoot(2)));
            view.ShowPage(99);
            Assert.That(view.PageIndex, Is.EqualTo(2));
        }

        [Test]
        public void SetStatus_WritesTheStatusLine()
        {
            OptionsPanelView view = Make();
            view.SetStatus("Probando.");
            Text status = FindText(view, "VFXF_Status");
            Assert.That(status.text, Is.EqualTo("Probando."));
            view.SetStatus(null);
            Assert.That(status.text, Is.Empty);
        }

        private static Text FindText(OptionsPanelView view, string name)
        {
            foreach (Transform t in Descendants(view.transform))
            {
                if (t.name == name)
                {
                    return t.GetComponent<Text>();
                }
            }

            return null;
        }

        // ------------------------------------------------------------------ pintar sin avisar, avisar al tocar

        [Test]
        public void SetRow_PaintsWithoutRaisingEvents()
        {
            OptionsPanelView view = Make();
            int events = 0;
            view.ToggleChanged += (id, value) => events++;
            view.SliderChanged += (id, value) => events++;
            var state = new OptionRowState
            {
                Id = "fx.PS-01", IsOn = false, Value = 0.75f, ValueText = "75 %", Interactable = false, CanPreview = true,
                Note = "nota", ChoiceText = string.Empty, ChoiceIndex = -1,
            };
            view.SetRow(in state);
            RowWidgets w = view.Widgets("fx.PS-01");
            Assert.That(w.Toggle.isOn, Is.False);
            Assert.That(w.Slider.value, Is.EqualTo(15f), "0,75 / 0,05");
            Assert.That(w.Value.text, Is.EqualTo("75 %"));
            Assert.That(w.Slider.interactable, Is.False);
            Assert.That(w.TestButton.interactable, Is.False, "apagado: Probar apagado aunque haya prueba");
            Assert.That(w.Note.text, Is.EqualTo("nota"));
            Assert.That(events, Is.EqualTo(0));

            state.IsOn = true;
            state.Interactable = true;
            state.Note = string.Empty;
            view.SetRow(in state);
            Assert.That(w.TestButton.interactable, Is.True);
            Assert.That(w.Note.text, Is.EqualTo("PS-01"), "sin aviso se vuelve a ver el código del efecto");
            Assert.That(events, Is.EqualTo(0));
        }

        [Test]
        public void EffectRowWithoutPreview_ShowsADashAndAnInertButton()
        {
            OptionsPanelView view = Make();
            var state = new OptionRowState { Id = "fx.PP-02", IsOn = true, Interactable = true, CanPreview = false, ValueText = "100 %", Value = 1f, Note = string.Empty };
            view.SetRow(in state);
            RowWidgets w = view.Widgets("fx.PP-02");
            Assert.That(w.TestButton.interactable, Is.False);
            Assert.That(w.TestLabel.text, Is.EqualTo("—"));
        }

        [Test]
        public void SetRow_WithAnUnknownIdOrNull_IsIgnored()
        {
            OptionsPanelView view = Make();
            var unknown = new OptionRowState { Id = "nope" };
            var none = new OptionRowState();
            Assert.DoesNotThrow(() =>
            {
                view.SetRow(in unknown);
                view.SetRow(in none);
            });
        }

        [Test]
        public void TouchingAToggle_RaisesTheEventWithTheRowId()
        {
            OptionsPanelView view = Make();
            string id = null;
            bool value = false;
            view.ToggleChanged += (i, v) =>
            {
                id = i;
                value = v;
            };
            view.Widgets("fx.EC-02").Toggle.isOn = true;
            Assert.That(id, Is.EqualTo("fx.EC-02"));
            Assert.That(value, Is.True);
        }

        [Test]
        public void MovingASlider_RaisesTheRealValue_NotTheStepIndex()
        {
            OptionsPanelView view = Make();
            string id = null;
            float value = -1f;
            view.SliderChanged += (i, v) =>
            {
                id = i;
                value = v;
            };
            view.Widgets("fx.PS-03").Slider.value = 20f;
            Assert.That(id, Is.EqualTo("fx.PS-03"));
            Assert.That(value, Is.EqualTo(1f).Within(1e-5f), "índice 20 de 0,05 = 100 %");
            view.Widgets(OptionRowIds.Decals).Slider.value = 13f;
            Assert.That(id, Is.EqualTo(OptionRowIds.Decals));
            Assert.That(value, Is.EqualTo(130f).Within(1e-4f));
            view.Widgets(OptionRowIds.Particles).Slider.value = 3f;
            Assert.That(value, Is.EqualTo(0.25f).Within(1e-5f), "el mínimo es 10 %, no cero: 0,1 + 3 x 0,05");
        }

        [Test]
        public void ClickingChoiceArrows_RaisesPreviousAndNext()
        {
            OptionsPanelView view = Make();
            var steps = new List<int>();
            view.ChoiceStepped += (id, delta) => steps.Add(delta);
            Transform row = view.Widgets(OptionRowIds.Quality).ChoiceLabel.transform.parent.parent;
            row.Find("VFXF_Previous").GetComponent<Button>().onClick.Invoke();
            row.Find("VFXF_Current").GetComponent<Button>().onClick.Invoke();
            row.Find("VFXF_Next").GetComponent<Button>().onClick.Invoke();
            Assert.That(steps, Is.EqualTo(new[] { -1, 1, 1 }));
        }

        [Test]
        public void ClickingTestAndReset_RaisesTheActionIds()
        {
            OptionsPanelView view = Make();
            var actions = new List<string>();
            view.ActionInvoked += actions.Add;
            RowWidgets w = view.Widgets("fx.LG-09");
            w.TestButton.onClick.Invoke();
            w.ResetButton.onClick.Invoke();
            view.Widgets(OptionRowIds.AchievementsReset).Label.transform.parent.parent.Find("VFXF_Action").GetComponent<Button>().onClick.Invoke();
            Assert.That(actions, Is.EqualTo(new[] { "fx.LG-09.test", "fx.LG-09.reset", OptionRowIds.AchievementsReset }));
        }

        [Test]
        public void ClickingATab_RaisesPageSelected()
        {
            OptionsPanelView view = Make();
            int selected = -1;
            view.PageSelected += index => selected = index;
            foreach (Transform t in Descendants(view.transform))
            {
                if (t.name == "VFXF_Tab_" + OptionsPageId.Outline)
                {
                    t.GetComponent<Button>().onClick.Invoke();
                }
            }

            Assert.That(selected, Is.EqualTo((int)OptionsPageId.Outline));
        }

        [Test]
        public void CloseButtonAndHooks_RaiseCloseRequested()
        {
            OptionsPanelView view = Make();
            int closes = 0;
            view.CloseRequested += () => closes++;
            foreach (Transform t in Descendants(view.transform))
            {
                if (t.name == "VFXF_Close")
                {
                    t.GetComponent<Button>().onClick.Invoke();
                }
            }

            Assert.That(closes, Is.EqualTo(1));
            OptionsControlHook hook = view.Widgets("fx.PS-01").Toggle.GetComponent<OptionsControlHook>();
            Assert.That(hook, Is.Not.Null, "cada control lleva su gancho para el cancelar del mando");
            hook.OnCancel(null);
            Assert.That(closes, Is.EqualTo(2));
        }

        [Test]
        public void CloseRequests_InTheSameFrame_CountOnce_WhenCoalescing()
        {
            OptionsPanelView view = Make();
            view.CoalesceCloseInSameFrame = true;
            int closes = 0;
            view.CloseRequested += () => closes++;
            view.RequestClose();
            view.RequestClose();
            Assert.That(closes, Is.EqualTo(1));
        }

        [Test]
        public void PageStepRequest_IsForwarded()
        {
            OptionsPanelView view = Make();
            int last = 0;
            view.PageStepRequested += delta => last = delta;
            view.RequestPageStep(-1);
            Assert.That(last, Is.EqualTo(-1));
        }

        // ------------------------------------------------------------------ confirmación

        [Test]
        public void Confirm_BlocksTheMainAreaWhileShown_AndForwardsTheButtons()
        {
            OptionsPanelView view = Make();
            view.SetOpen(true);
            bool accepted = false;
            bool cancelled = false;
            view.ConfirmAccepted += () => accepted = true;
            view.ConfirmCancelled += () => cancelled = true;
            view.ShowConfirm("¿Seguro?", "Sí", "No");
            CanvasGroup group = view.GetComponentInChildren<CanvasGroup>(true);
            Assert.That(group.interactable, Is.False);
            Assert.That(FindText(view, "VFXF_ConfirmText").text, Is.EqualTo("¿Seguro?"));
            foreach (Transform t in Descendants(view.transform))
            {
                if (t.name == "VFXF_ConfirmYes")
                {
                    t.GetComponent<Button>().onClick.Invoke();
                }

                if (t.name == "VFXF_ConfirmNo")
                {
                    t.GetComponent<Button>().onClick.Invoke();
                }
            }

            Assert.That(accepted, Is.True);
            Assert.That(cancelled, Is.True);
            view.HideConfirm();
            Assert.That(group.interactable, Is.True);
        }

        // ------------------------------------------------------------------ vestido de controles

        [Test]
        public void Dresser_IsCalledForEverySliderToggleAndButton()
        {
            var dresser = new CountingDresser();
            Make(dresser);
            Assert.That(dresser.Sliders, Is.EqualTo(39 + 10), "39 efectos y 10 deslizadores sueltos");
            Assert.That(dresser.Toggles, Is.EqualTo(39 + 10 + 10 + 6), "39 efectos, 10 interruptores sueltos, 10 de cursada y 6 de campo");
            Assert.That(dresser.Buttons, Is.GreaterThan(39 * 2 + 6), "probar y reiniciar de cada efecto, pestañas, listas y acciones");
        }

        [Test]
        public void WithoutADresserPaintingToggles_TheViewPaintsThemItself()
        {
            Make(new CountingDresser { PaintsToggle = false });
            Assert.That(_view.Widgets("fx.PS-01").ToggleSkin, Is.Not.Null);
            _view.Widgets("fx.PS-01").Toggle.SetIsOnWithoutNotify(false);
            _view.Widgets("fx.PS-01").ToggleSkin.Repaint();
            Color off = _view.Widgets("fx.PS-01").Toggle.targetGraphic.color;
            _view.Widgets("fx.PS-01").Toggle.isOn = true;
            Assert.That(_view.Widgets("fx.PS-01").Toggle.targetGraphic.color, Is.Not.EqualTo(off));
        }

        [Test]
        public void WhenTheDresserPaintsToggles_NoOwnSkinIsAdded()
        {
            Make(new CountingDresser { PaintsToggle = true });
            Assert.That(_view.Widgets("fx.PS-01").ToggleSkin, Is.Null);
        }

        // ------------------------------------------------------------------ todo junto: vista + controller + servicio

        [Test]
        public void EndToEnd_TouchingTheRealControls_ChangesTheRealSettings()
        {
            Make();
            var mem = new MemorySettingsStorage();
            SettingsService service = SettingsService.Load(new SettingsRepository(mem));
            using (var controller = new OptionsPanelController(_view, new SettingsServiceOptions(service), _pages, new NullEffectPreview(), _text))
            {
                controller.Open();
                Assert.That(_view.IsOpen, Is.True);

                controller.StepPage(1);
                _view.Widgets("fx.PS-01").Toggle.isOn = false;
                Assert.That(service.IsEnabled("PS-01"), Is.False);
                _view.Widgets("fx.PS-02").Slider.value = 10f;
                Assert.That(service.UserIntensity("PS-02"), Is.EqualTo(0.5f).Within(1e-5f));
                Assert.That(_view.Widgets("fx.PS-02").Value.text, Is.EqualTo("50 %"));

                controller.StepPage(1);
                _view.Widgets(OptionRowIds.OutlineWalls).Toggle.isOn = !service.OutlineThroughWalls;
                _view.Widgets(OptionRowIds.OutlineWidth).Slider.value = 4f;
                Assert.That(service.OutlineWidth, Is.EqualTo(2.5f).Within(1e-5f), "índice 4 de 0,5 desde 0,5");

                controller.Close();
                Assert.That(_view.IsOpen, Is.False);
            }

            Assert.That(service.Flush(), Is.True);
            Assert.That(SettingsService.Load(new SettingsRepository(mem)).IsEnabled("PS-01"), Is.False);
        }

        [Test]
        public void EndToEnd_CloseButtonClosesThePanel_AndBackFromConfirmationComesFirst()
        {
            Make();
            SettingsService service = SettingsService.Load(new SettingsRepository(new MemorySettingsStorage()));
            service.MarkUnlocked(AchievementId.Furia);
            using (var controller = new OptionsPanelController(_view, new SettingsServiceOptions(service), _pages, new NullEffectPreview(), _text))
            {
                controller.Open();
                controller.StepPage(5);
                RowWidgets reset = _view.Widgets(OptionRowIds.AchievementsReset);
                reset.Label.transform.parent.parent.Find("VFXF_Action").GetComponent<Button>().onClick.Invoke();
                Assert.That(controller.PendingConfirm, Is.EqualTo(OptionRowIds.AchievementsReset));
                _view.RequestClose();
                Assert.That(controller.IsOpen, Is.True);
                Assert.That(service.UnlockedMask, Is.Not.EqualTo(0));
                _view.RequestClose();
                Assert.That(controller.IsOpen, Is.False);
            }
        }

        [Test]
        public void Sandbox_BuildsAndOpensThePanelWithoutTheGame()
        {
            var go = new GameObject("VFXF_SandboxTest");
            try
            {
                var sandbox = go.AddComponent<OptionsPanelSandbox>();
                sandbox.OpenPanel();
                Assert.That(sandbox.Controller.IsOpen, Is.True);
                Assert.That(sandbox.View.IsOpen, Is.True);
                Assert.That(sandbox.Service.IntegrationEnabled, Is.True);
                Assert.That(sandbox.Service.IsEnabled("PS-01"), Is.True);
                sandbox.Controller.StepPage(1);   // G3-03: como el jugador, se toca la pestaña EFECTOS ya pintada
                sandbox.View.Widgets("fx.PS-01").Toggle.isOn = false;
                Assert.That(sandbox.Service.IsEnabled("PS-01"), Is.False);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }
    }
}
