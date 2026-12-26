// VFXFinal · WP-26 · contrato v2-SP
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Armado de pestañas y filas de <see cref="OptionsPanelView"/>.</summary>
    public sealed partial class OptionsPanelView
    {
        private void ClearPages()
        {
            for (int i = 0; i < _pageRoots.Count; i++)
            {
                _pageRoots[i].gameObject.SetActive(false);
                DestroySafe(_pageRoots[i].gameObject);
            }

            for (int i = 0; i < _tabButtons.Count; i++)
            {
                _tabButtons[i].gameObject.SetActive(false);
                DestroySafe(_tabButtons[i].gameObject);
            }

            _pageRoots.Clear();
            _tabButtons.Clear();
            _tabImages.Clear();
            _widgets.Clear();
            _scroll.content = null;
        }

        private void BuildTab(int index, OptionsPage page)
        {
            Button tab = OptionsUi.MakeButton("Tab_" + page.Id, _tabsRoot, _style, T(page.Title), 13, _style.ButtonBack, out Text _);
            OptionsUi.Size(tab.gameObject, minWidth: 60f, flexibleWidth: 1f, preferredHeight: 32f);
            int captured = index;
            tab.onClick.AddListener(() => PageSelected?.Invoke(captured));
            _dresser.DressButton(tab, false);
            AttachHook(tab.gameObject, false);
            _tabButtons.Add(tab);
            _tabImages.Add(tab.GetComponent<Image>());
        }

        private void BuildPage(OptionsPage page)
        {
            RectTransform root = OptionsUi.MakeRect("Page_" + page.Id, _viewport);
            root.anchorMin = new Vector2(0f, 1f);
            root.anchorMax = new Vector2(1f, 1f);
            root.pivot = new Vector2(0.5f, 1f);
            root.offsetMin = root.offsetMax = Vector2.zero;
            VerticalLayoutGroup layout = OptionsUi.Vertical(root, 2f, 4);
            layout.padding = new RectOffset(2, 4, 4, 8);
            ContentSizeFitter fitter = root.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            _pageRoots.Add(root);
            root.gameObject.SetActive(false);

            for (int i = 0; i < page.Rows.Count; i++)
            {
                BuildRow(root, page.Rows[i], i);
            }
        }

        private void BuildRow(RectTransform page, OptionRow row, int index)
        {
            if (row.Kind == OptionRowKind.Header)
            {
                Text header = OptionsUi.MakeText("Header_" + row.Id, page, _style, T(row.Label).ToUpperInvariant(), 13, TextAnchor.LowerLeft,
                    _style.Gold, true, true);
                OptionsUi.Size(header.gameObject, preferredHeight: 26f);
                return;
            }

            bool hasHint = row.Kind == OptionRowKind.Effect || !string.IsNullOrEmpty(row.Hint);
            float height = 34f;
            if (hasHint)
            {
                int lines = row.Kind == OptionRowKind.Effect ? 1 : Mathf.Max(1, Mathf.CeilToInt(T(row.Hint).Length / 52f));
                height = Mathf.Max(38f, 22f + 12f * lines);
            }

            RectTransform rowRect = OptionsUi.MakeRect("Row_" + row.Id, page);
            Image stripe = rowRect.gameObject.AddComponent<Image>();
            stripe.color = index % 2 == 0 ? _style.RowStripe : Color.clear;
            stripe.raycastTarget = false;
            OptionsUi.Horizontal(rowRect, 6f, 8, 6, TextAnchor.MiddleLeft);
            OptionsUi.Size(rowRect.gameObject, preferredHeight: height);

            var w = new RowWidgets { Row = row };
            BuildLabelCell(rowRect, row, w);
            switch (row.Kind)
            {
                case OptionRowKind.Toggle:
                    BuildToggle(rowRect, w);
                    break;
                case OptionRowKind.Slider:
                    BuildSlider(rowRect, w);
                    break;
                case OptionRowKind.Choice:
                    BuildChoice(rowRect, w);
                    break;
                case OptionRowKind.Action:
                    BuildAction(rowRect, w);
                    break;
                case OptionRowKind.Info:
                    w.Value = OptionsUi.MakeText("Value", rowRect, _style, string.Empty, 14, TextAnchor.MiddleRight, _style.Muted, true);
                    OptionsUi.Size(w.Value.gameObject, preferredWidth: 130f, preferredHeight: 24f);
                    break;
                case OptionRowKind.Effect:
                    BuildEffect(rowRect, w);
                    break;
            }

            _widgets[row.Id] = w;
        }

        private void BuildLabelCell(RectTransform rowRect, OptionRow row, RowWidgets w)
        {
            RectTransform cell = OptionsUi.MakeRect("Label", rowRect);
            VerticalLayoutGroup layout = cell.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            layout.childAlignment = TextAnchor.MiddleLeft;
            OptionsUi.Size(cell.gameObject, minWidth: 150f, flexibleWidth: 1f);

            w.Label = OptionsUi.MakeText("Name", cell, _style, T(row.Label), 15, TextAnchor.MiddleLeft, _style.Label, true, true);
            OptionsUi.Size(w.Label.gameObject, preferredHeight: 20f);
            string hint = row.Kind == OptionRowKind.Effect ? row.Hint : (string.IsNullOrEmpty(row.Hint) ? string.Empty : T(row.Hint));
            if (hint.Length > 0)
            {
                w.Note = OptionsUi.MakeText("Hint", cell, _style, hint, 10, TextAnchor.UpperLeft, _style.Muted);
                w.Note.verticalOverflow = VerticalWrapMode.Overflow;
            }
        }

        private void BuildToggle(RectTransform rowRect, RowWidgets w)
        {
            ToggleParts parts = NewToggle(rowRect);
            w.Toggle = parts.Toggle;
            w.ToggleSkin = parts.Toggle.GetComponent<ToggleSkin>();
            string id = w.Row.Id;
            parts.Toggle.onValueChanged.AddListener(value => { if (!_selfLayout) ToggleChanged?.Invoke(id, value); });   // G3-04
        }

        private void BuildSlider(RectTransform rowRect, RowWidgets w)
        {
            Color accent = w.Row.Id == OptionRowIds.Volume ? _style.AccentSound : _style.AccentGeneral;
            SliderParts parts = NewSlider(rowRect, w.Row, accent, 190f);
            w.Slider = parts.Slider;
            w.Value = parts.Value;
            OptionRow row = w.Row;
            parts.Slider.onValueChanged.AddListener(index => { if (!_selfLayout) SliderChanged?.Invoke(row.Id, ValueOf(row, index)); });   // G3-04
        }

        private void BuildChoice(RectTransform rowRect, RowWidgets w)
        {
            string id = w.Row.Id;
            if (w.Row.HasSwatch)
            {
                w.Swatch = OptionsUi.MakeImage("Swatch", rowRect, Color.white, _style.Circle, false);
                OptionsUi.Size(w.Swatch.gameObject, preferredWidth: 18f, preferredHeight: 18f);
            }

            Button previous = OptionsUi.MakeButton("Previous", rowRect, _style, "◄", 13, _style.ButtonBack, out Text _);
            OptionsUi.Size(previous.gameObject, preferredWidth: 28f, preferredHeight: 26f);
            previous.onClick.AddListener(() => ChoiceStepped?.Invoke(id, -1));
            Button current = OptionsUi.MakeButton("Current", rowRect, _style, string.Empty, 13, _style.ButtonBack, out Text label);
            OptionsUi.Size(current.gameObject, preferredWidth: 150f, preferredHeight: 26f);
            current.onClick.AddListener(() => ChoiceStepped?.Invoke(id, 1));
            Button next = OptionsUi.MakeButton("Next", rowRect, _style, "►", 13, _style.ButtonBack, out Text _);
            OptionsUi.Size(next.gameObject, preferredWidth: 28f, preferredHeight: 26f);
            next.onClick.AddListener(() => ChoiceStepped?.Invoke(id, 1));
            w.ChoiceLabel = label;
            Button[] buttons = { previous, current, next };
            for (int i = 0; i < buttons.Length; i++)
            {
                _dresser.DressButton(buttons[i], false);
                AttachHook(buttons[i].gameObject, true);
            }
        }

        private void BuildAction(RectTransform rowRect, RowWidgets w)
        {
            string id = w.Row.Id;
            Color back = w.Row.Dangerous ? _style.Danger : _style.ButtonBack;
            Button button = OptionsUi.MakeButton("Action", rowRect, _style, T("APLICAR"), 13, back, out Text _);
            OptionsUi.Size(button.gameObject, preferredWidth: 110f, preferredHeight: 28f);
            button.onClick.AddListener(() => ActionInvoked?.Invoke(id));
            _dresser.DressButton(button, w.Row.Dangerous);
            AttachHook(button.gameObject, true);
        }

        private void BuildEffect(RectTransform rowRect, RowWidgets w)
        {
            string code = w.Row.EffectCode;
            string id = w.Row.Id;
            ToggleParts toggle = NewToggle(rowRect);
            w.Toggle = toggle.Toggle;
            w.ToggleSkin = toggle.Toggle.GetComponent<ToggleSkin>();
            toggle.Toggle.onValueChanged.AddListener(value => { if (!_selfLayout) ToggleChanged?.Invoke(id, value); });   // G3-04

            SliderParts slider = NewSlider(rowRect, w.Row, _style.AccentEffect, 120f);
            w.Slider = slider.Slider;
            w.Value = slider.Value;
            OptionRow row = w.Row;
            slider.Slider.onValueChanged.AddListener(index => { if (!_selfLayout) SliderChanged?.Invoke(row.Id, ValueOf(row, index)); });   // G3-04

            w.TestButton = OptionsUi.MakeButton("Test", rowRect, _style, T("PROBAR"), 11, _style.ButtonBack, out w.TestLabel);
            OptionsUi.Size(w.TestButton.gameObject, preferredWidth: 70f, preferredHeight: 26f);
            string testId = OptionRowIds.EffectTest(code);
            w.TestButton.onClick.AddListener(() => ActionInvoked?.Invoke(testId));
            _dresser.DressButton(w.TestButton, false);
            AttachHook(w.TestButton.gameObject, true);

            w.ResetButton = OptionsUi.MakeButton("Reset", rowRect, _style, "↺", 14, _style.ButtonBack, out Text _);
            OptionsUi.Size(w.ResetButton.gameObject, preferredWidth: 28f, preferredHeight: 26f);
            string resetId = OptionRowIds.EffectReset(code);
            w.ResetButton.onClick.AddListener(() => ActionInvoked?.Invoke(resetId));
            _dresser.DressButton(w.ResetButton, false);
            AttachHook(w.ResetButton.gameObject, true);
        }

        private ToggleParts NewToggle(RectTransform rowRect)
        {
            RectTransform cell = OptionsUi.MakeRect("Toggle", rowRect);
            OptionsUi.Size(cell.gameObject, preferredWidth: 52f, preferredHeight: 24f);
            Image background = OptionsUi.MakeImage("Pill", cell, _style.ToggleOff, _style.Rounded, true);
            RectTransform backRect = background.rectTransform;
            backRect.anchorMin = backRect.anchorMax = new Vector2(0f, 0.5f);
            backRect.pivot = new Vector2(0f, 0.5f);
            backRect.sizeDelta = new Vector2(52f, 24f);
            backRect.anchoredPosition = Vector2.zero;
            Image knob = OptionsUi.MakeImage("Knob", backRect, Color.white, _style.Circle, false);
            RectTransform knobRect = knob.rectTransform;
            knobRect.anchorMin = knobRect.anchorMax = new Vector2(0f, 0.5f);
            knobRect.pivot = new Vector2(0.5f, 0.5f);
            knobRect.sizeDelta = new Vector2(18f, 18f);
            knobRect.anchoredPosition = new Vector2(12f, 0f);

            var toggle = cell.gameObject.AddComponent<Toggle>();
            toggle.targetGraphic = background;
            toggle.transition = Selectable.Transition.ColorTint;
            toggle.colors = TintColors();
            var parts = new ToggleParts { Toggle = toggle, Background = background, Knob = knobRect };
            if (!_dresser.DressToggle(parts))
            {
                cell.gameObject.AddComponent<ToggleSkin>().Configure(parts, _style.ToggleOff, _style.ToggleOn);
            }

            AttachHook(cell.gameObject, true);
            return parts;
        }

        private SliderParts NewSlider(RectTransform rowRect, OptionRow row, Color accent, float width)
        {
            RectTransform root = OptionsUi.MakeRect("Slider", rowRect);
            OptionsUi.Size(root.gameObject, preferredWidth: width, preferredHeight: 24f);

            Image track = OptionsUi.MakeImage("Track", root, _style.Track, _style.Rounded, false);
            RectTransform trackRect = track.rectTransform;
            trackRect.anchorMin = new Vector2(0f, 0.5f);
            trackRect.anchorMax = new Vector2(1f, 0.5f);
            trackRect.sizeDelta = new Vector2(-6f, 6f);
            trackRect.anchoredPosition = Vector2.zero;

            RectTransform fillArea = OptionsUi.MakeRect("FillArea", root);
            fillArea.anchorMin = new Vector2(0f, 0.5f);
            fillArea.anchorMax = new Vector2(1f, 0.5f);
            fillArea.sizeDelta = new Vector2(-16f, 6f);
            fillArea.anchoredPosition = Vector2.zero;
            Image fill = OptionsUi.MakeImage("Fill", fillArea, new Color(accent.r, accent.g, accent.b, 0.55f), _style.Rounded, false);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.sizeDelta = new Vector2(8f, 0f);

            RectTransform handleArea = OptionsUi.MakeRect("HandleArea", root);
            OptionsUi.Stretch(handleArea, 8f, 0f, 8f, 0f);
            // Alto cero: Slider le pone al Handle anclas Y 0..1 y con la zona estirada la perilla salia ovalada.
            handleArea.anchorMin = new Vector2(0f, 0.5f);
            handleArea.anchorMax = new Vector2(1f, 0.5f);
            Image handle = OptionsUi.MakeImage("Handle", handleArea, _style.Label, _style.Circle, true);
            RectTransform handleRect = handle.rectTransform;
            handleRect.sizeDelta = new Vector2(16f, 16f);
            Image core = OptionsUi.MakeImage("Core", handleRect, accent, _style.Circle, false);
            core.rectTransform.anchorMin = core.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            core.rectTransform.sizeDelta = new Vector2(8f, 8f);
            core.rectTransform.anchoredPosition = Vector2.zero;

            var slider = root.gameObject.AddComponent<Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handleRect;
            slider.targetGraphic = handle;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = Mathf.Max(1, row.StepCount - 1);
            slider.wholeNumbers = true;
            slider.transition = Selectable.Transition.ColorTint;
            slider.colors = TintColors();

            // El valor va en una pastilla a la derecha del deslizador, dentro de la fila.
            Image chip = OptionsUi.MakeImage("Chip", rowRect, _style.Chip, _style.Rounded, false);
            OptionsUi.Size(chip.gameObject, preferredWidth: 54f, preferredHeight: 22f);
            Text value = OptionsUi.MakeText("Value", chip.transform, _style, string.Empty, 13, TextAnchor.MiddleCenter, _style.Gold, true, true);
            OptionsUi.Stretch(value.rectTransform, 2f, 0f, 2f, 0f);

            var parts = new SliderParts { Slider = slider, Track = track, Handle = handleRect, Core = core, Chip = chip, Value = value, Accent = accent };
            _dresser.DressSlider(parts);
            AttachHook(root.gameObject, true);
            return parts;
        }

        private static ColorBlock TintColors()
        {
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.selectedColor = new Color(1.25f, 1.05f, 0.45f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.6f);
            colors.fadeDuration = 0.05f;
            return colors;
        }
    }
}
