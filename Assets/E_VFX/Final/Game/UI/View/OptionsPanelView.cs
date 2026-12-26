// VFXFinal · WP-26 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Vista del panel "EFECTOS VFX": un lienzo propio con pestañas, lista con scroll, aviso y pie. Sólo pinta lo que le
    /// manda el controller y avisa lo que toca el jugador. No guarda ajustes ni conoce el juego: el aspecto del juego le
    /// llega por <see cref="OptionsStyle"/> y <see cref="IControlDresser"/>. Los objetos se llaman VFXF_…; nada se guarda en
    /// escenas (se crea en ejecución).
    /// </summary>
    public sealed partial class OptionsPanelView : MonoBehaviour, IOptionsPanelView
    {
        private const float PanelPadding = 14f;

        private readonly Dictionary<string, RowWidgets> _widgets = new Dictionary<string, RowWidgets>();
        private readonly List<RectTransform> _pageRoots = new List<RectTransform>();
        private readonly List<Image> _tabImages = new List<Image>();
        private readonly List<Button> _tabButtons = new List<Button>();
        private readonly Vector3[] _corners = new Vector3[4];

        private OptionsStyle _style;
        private IControlDresser _dresser;
        private ITextProvider _text;
        private IReadOnlyList<OptionsPage> _pages;
        private GameObject _frame;
        private RectTransform _tabsRoot;
        private RectTransform _viewport;
        private ScrollRect _scroll;
        private CanvasGroup _mainGroup;
        private Text _title;
        private Text _status;
        private Text _hint;
        private Button _closeButton;
        private Text _closeLabel;
        private GameObject _confirmRoot;
        private Text _confirmText;
        private Button _confirmYes;
        private Text _confirmYesLabel;
        private Button _confirmNo;
        private Text _confirmNoLabel;
        private int _pageIndex;
        private int _lastCloseFrame = -1;
        private bool _built;
        private bool _selfLayout;

        public event Action<string, bool> ToggleChanged;

        public event Action<string, float> SliderChanged;

        public event Action<string, int> ChoiceStepped;

        public event Action<string> ActionInvoked;

        public event Action<int> PageSelected;

        public event Action<int> PageStepRequested;

        public event Action CloseRequested;

        public event Action ConfirmAccepted;

        public event Action ConfirmCancelled;

        /// <summary>true con el panel a la vista.</summary>
        public bool IsOpen => _frame != null && _frame.activeSelf;

        public int PageIndex => _pageIndex;

        /// <summary>Raíz de las filas de una pestaña (para las pruebas).</summary>
        public RectTransform PageRoot(int index)
        {
            return index >= 0 && index < _pageRoots.Count ? _pageRoots[index] : null;
        }

        /// <summary>Los controles de una fila (para las pruebas); null si no existe.</summary>
        public RowWidgets Widgets(string rowId)
        {
            return rowId != null && _widgets.TryGetValue(rowId, out RowWidgets w) ? w : null;
        }

        /// <summary>
        /// Con true (lo normal), dos pedidos de cerrar en el mismo cuadro cuentan como uno: Esc llega por la entrada del
        /// host y por el "cancelar" del sistema de eventos, y no deben cerrar dos veces (por ejemplo, la confirmación y
        /// después el panel). Las pruebas lo apagan porque en el editor el número de cuadro no avanza.
        /// </summary>
        public bool CoalesceCloseInSameFrame = true;

        /// <summary>El botón cerrar, Esc y B del mando llegan acá.</summary>
        public void RequestClose()
        {
            if (CoalesceCloseInSameFrame && Time.frameCount == _lastCloseFrame)
            {
                return;
            }

            _lastCloseFrame = Time.frameCount;
            CloseRequested?.Invoke();
        }

        /// <summary>Hombros del mando o PageUp/PageDown: el host los traduce a esto.</summary>
        public void RequestPageStep(int delta)
        {
            PageStepRequested?.Invoke(delta);
        }

        /// <summary>
        /// Crea el lienzo del panel (superpuesto, 960 x 540 de referencia como el de la pausa) con esta vista. El llamador
        /// decide si lo vuelve persistente. <paramref name="dresser"/> puede ser null.
        /// </summary>
        public static OptionsPanelView Create(OptionsStyle style, IControlDresser dresser, int sortingOrder)
        {
            if (style == null)
            {
                throw new ArgumentNullException(nameof(style));
            }

            var root = new GameObject("VFXF_OptionsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(OptionsLayoutMath.ReferenceWidth, OptionsLayoutMath.ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = OptionsLayoutMath.Match;
            var view = root.AddComponent<OptionsPanelView>();
            view.Initialize(style, dresser ?? new NullControlDresser());
            return view;
        }

        // ---- IOptionsPanelView -----------------------------------------------------------------------------------

        public void Build(IReadOnlyList<OptionsPage> pages, ITextProvider text)
        {
            if (!_built)
            {
                throw new InvalidOperationException("Crear la vista con OptionsPanelView.Create.");
            }

            _pages = pages ?? throw new ArgumentNullException(nameof(pages));
            _text = text ?? throw new ArgumentNullException(nameof(text));
            ClearPages();
            _title.text = T("EFECTOS VFX");
            _hint.text = T("F6 abre y cierra  ·  Esc vuelve a la pausa  ·  LB/RB cambian de pestaña");
            _closeLabel.text = T("CERRAR");
            for (int p = 0; p < pages.Count; p++)
            {
                BuildTab(p, pages[p]);
                BuildPage(pages[p]);
            }

            _pageIndex = Mathf.Clamp(_pageIndex, 0, Mathf.Max(0, pages.Count - 1));
            ApplyPageVisibility();
        }

        public void SetOpen(bool open)
        {
            _frame.SetActive(open);
            if (open)
            {
                SelectFirstControl();
            }
        }

        public void ShowPage(int index)
        {
            if (_pages == null || index < 0 || index >= _pageRoots.Count)
            {
                return;
            }

            _pageIndex = index;
            ApplyPageVisibility();
            if (IsOpen)
            {
                SelectFirstControl();
            }
        }

        public void SetRow(in OptionRowState state)
        {
            if (state.Id == null || !_widgets.TryGetValue(state.Id, out RowWidgets w))
            {
                return;
            }

            switch (w.Row.Kind)
            {
                case OptionRowKind.Toggle:
                    w.Toggle.SetIsOnWithoutNotify(state.IsOn);
                    RepaintToggle(w);
                    break;
                case OptionRowKind.Slider:
                    w.Slider.SetValueWithoutNotify(IndexOf(w.Row, state.Value));
                    w.Value.text = state.ValueText;
                    break;
                case OptionRowKind.Choice:
                    w.ChoiceLabel.text = state.ChoiceText;
                    if (w.Swatch != null)
                    {
                        w.Swatch.color = state.Swatch;
                    }

                    break;
                case OptionRowKind.Info:
                    w.Value.text = state.ValueText;
                    w.Value.color = state.IsOn ? _style.Gold : _style.Muted;
                    break;
                case OptionRowKind.Effect:
                    w.Toggle.SetIsOnWithoutNotify(state.IsOn);
                    RepaintToggle(w);
                    w.Slider.SetValueWithoutNotify(IndexOf(w.Row, state.Value));
                    w.Slider.interactable = state.Interactable;
                    w.Value.text = state.ValueText;
                    w.TestButton.interactable = state.Interactable && state.CanPreview;
                    w.TestLabel.text = state.CanPreview ? T("PROBAR") : "—";
                    bool noted = !string.IsNullOrEmpty(state.Note);
                    w.Note.text = noted ? state.Note : w.Row.Hint;
                    w.Note.color = noted ? _style.Gold : _style.Muted;
                    w.Label.color = state.IsOn ? _style.Label : _style.Muted;
                    break;
            }
        }

        public void SetStatus(string text)
        {
            _status.text = text ?? string.Empty;
        }

        public void ShowConfirm(string question, string yes, string no)
        {
            _confirmText.text = question;
            _confirmYesLabel.text = yes;
            _confirmNoLabel.text = no;
            _confirmRoot.SetActive(true);
            _mainGroup.interactable = false;
            Select(_confirmNo.gameObject);
        }

        public void HideConfirm()
        {
            if (!_confirmRoot.activeSelf)
            {
                return;
            }

            _confirmRoot.SetActive(false);
            _mainGroup.interactable = true;
            if (IsOpen)
            {
                SelectFirstControl();
            }
        }

        // ---- Armado del marco ------------------------------------------------------------------------------------

        private void Initialize(OptionsStyle style, IControlDresser dresser)
        {
            _style = style;
            _dresser = dresser;
            RectTransform frame = OptionsUi.MakeRect("OptionsFrame", transform);
            OptionsUi.Stretch(frame);
            _frame = frame.gameObject;

            Image backdrop = OptionsUi.MakeImage("Backdrop", frame, style.Backdrop, null, true);
            OptionsUi.Stretch(backdrop.rectTransform);

            Image panel = OptionsUi.MakeImage("OptionsPanel", frame, style.Card, style.Rounded, true);
            RectTransform panelRect = panel.rectTransform;
            panelRect.anchorMin = new Vector2(OptionsLayoutMath.MarginX, OptionsLayoutMath.MarginY);
            panelRect.anchorMax = new Vector2(1f - OptionsLayoutMath.MarginX, 1f - OptionsLayoutMath.MarginY);
            panelRect.offsetMin = panelRect.offsetMax = Vector2.zero;
            var outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = style.Border;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            RectTransform main = OptionsUi.MakeRect("Main", panelRect);
            OptionsUi.Stretch(main);
            _mainGroup = main.gameObject.AddComponent<CanvasGroup>();

            _title = OptionsUi.MakeText("Title", main, style, "EFECTOS VFX", 26, TextAnchor.MiddleCenter, Color.white, true);
            Anchor(_title.rectTransform, 0f, 1f, 1f, 1f, new Vector2(PanelPadding, -48f), new Vector2(-PanelPadding, -6f));

            _tabsRoot = OptionsUi.MakeRect("Tabs", main);
            Anchor(_tabsRoot, 0f, 1f, 1f, 1f, new Vector2(PanelPadding, -86f), new Vector2(-PanelPadding, -52f));
            HorizontalLayoutGroup tabs = OptionsUi.Horizontal(_tabsRoot, 4f, 0, 0, TextAnchor.MiddleCenter);
            tabs.childForceExpandWidth = true;

            BuildScrollArea(main);

            _status = OptionsUi.MakeText("Status", main, style, string.Empty, 13, TextAnchor.MiddleLeft, style.Gold, true, true);
            Anchor(_status.rectTransform, 0f, 0f, 1f, 0f, new Vector2(PanelPadding, 40f), new Vector2(-PanelPadding, 66f));

            _hint = OptionsUi.MakeText("Hint", main, style, string.Empty, 11, TextAnchor.MiddleLeft, style.Muted, false, true);
            Anchor(_hint.rectTransform, 0f, 0f, 1f, 0f, new Vector2(PanelPadding, 8f), new Vector2(-170f, 36f));

            _closeButton = OptionsUi.MakeButton("Close", main, style, "CERRAR", 15, style.ButtonActive, out _closeLabel);
            Anchor((RectTransform)_closeButton.transform, 1f, 0f, 1f, 0f, new Vector2(-150f, 8f), new Vector2(-PanelPadding, 38f));
            _closeButton.onClick.AddListener(RequestClose);
            _dresser.DressButton(_closeButton, true);
            AttachHook(_closeButton.gameObject, false);

            BuildConfirm(panelRect);
            _built = true;
            _frame.SetActive(false);
        }

        private void BuildScrollArea(Transform parent)
        {
            RectTransform area = OptionsUi.MakeRect("ListArea", parent);
            Anchor(area, 0f, 0f, 1f, 1f, new Vector2(PanelPadding, 72f), new Vector2(-PanelPadding, -92f));

            _viewport = OptionsUi.MakeRect("Viewport", area);
            OptionsUi.Stretch(_viewport, 0f, 0f, 14f, 0f);
            Image viewportImage = _viewport.gameObject.AddComponent<Image>();
            viewportImage.color = new Color(0f, 0f, 0f, 0.001f);
            _viewport.gameObject.AddComponent<RectMask2D>();

            Image barTrack = OptionsUi.MakeImage("ScrollTrack", area, _style.Track, _style.Rounded, true);
            RectTransform barRect = barTrack.rectTransform;
            barRect.anchorMin = new Vector2(1f, 0f);
            barRect.anchorMax = new Vector2(1f, 1f);
            barRect.pivot = new Vector2(1f, 0.5f);
            barRect.sizeDelta = new Vector2(10f, 0f);
            barRect.anchoredPosition = Vector2.zero;
            RectTransform slidingArea = OptionsUi.MakeRect("ScrollSlide", barRect);
            OptionsUi.Stretch(slidingArea, 0f, 2f, 0f, 2f);
            Image handle = OptionsUi.MakeImage("ScrollHandle", slidingArea, _style.Muted, _style.Rounded, true);
            OptionsUi.Stretch(handle.rectTransform);
            var scrollbar = barTrack.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = handle.rectTransform;
            scrollbar.targetGraphic = handle;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.transition = Selectable.Transition.None;
            scrollbar.navigation = new Navigation { mode = Navigation.Mode.None };

            _scroll = area.gameObject.AddComponent<ScrollRect>();
            _scroll.viewport = _viewport;
            _scroll.horizontal = false;
            _scroll.vertical = true;
            _scroll.movementType = ScrollRect.MovementType.Clamped;
            _scroll.scrollSensitivity = 30f;
            _scroll.verticalScrollbar = scrollbar;
            _scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        }

        private void BuildConfirm(RectTransform panelRect)
        {
            RectTransform overlay = OptionsUi.MakeRect("Confirm", panelRect);
            OptionsUi.Stretch(overlay);
            _confirmRoot = overlay.gameObject;
            Image dim = overlay.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.72f);

            Image box = OptionsUi.MakeImage("ConfirmBox", overlay, _style.Card, _style.Rounded, true);
            RectTransform boxRect = box.rectTransform;
            boxRect.anchorMin = boxRect.anchorMax = new Vector2(0.5f, 0.5f);
            boxRect.sizeDelta = new Vector2(420f, 150f);
            var outline = box.gameObject.AddComponent<Outline>();
            outline.effectColor = _style.Border;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            _confirmText = OptionsUi.MakeText("ConfirmText", boxRect, _style, string.Empty, 16, TextAnchor.MiddleCenter, _style.Label, true, true);
            Anchor(_confirmText.rectTransform, 0f, 0f, 1f, 1f, new Vector2(16f, 64f), new Vector2(-16f, -12f));

            _confirmNo = OptionsUi.MakeButton("ConfirmNo", boxRect, _style, "Cancelar", 15, _style.ButtonBack, out _confirmNoLabel);
            Anchor((RectTransform)_confirmNo.transform, 0f, 0f, 0.5f, 0f, new Vector2(20f, 14f), new Vector2(-10f, 52f));
            _confirmNo.onClick.AddListener(RaiseConfirmCancelled);
            _confirmYes = OptionsUi.MakeButton("ConfirmYes", boxRect, _style, "Sí", 15, _style.Danger, out _confirmYesLabel);
            Anchor((RectTransform)_confirmYes.transform, 0.5f, 0f, 1f, 0f, new Vector2(10f, 14f), new Vector2(-20f, 52f));
            _confirmYes.onClick.AddListener(RaiseConfirmAccepted);
            _dresser.DressButton(_confirmNo, false);
            _dresser.DressButton(_confirmYes, true);
            AttachHook(_confirmNo.gameObject, false);
            AttachHook(_confirmYes.gameObject, false);
            _confirmRoot.SetActive(false);
        }

        // ---- Utilidades ------------------------------------------------------------------------------------------

        private void ApplyPageVisibility()
        {
            for (int i = 0; i < _pageRoots.Count; i++)
            {
                _pageRoots[i].gameObject.SetActive(i == _pageIndex);
            }

            for (int i = 0; i < _tabImages.Count; i++)
            {
                _tabImages[i].color = i == _pageIndex ? _style.ButtonActive : _style.ButtonBack;
            }

            if (_pageIndex < _pageRoots.Count)
            {
                // G3-04: en el editor fuera de Play, Toggle y Slider quedan registrados para reconstruirse al crearse y, en la
                // primera pasada de lienzos (la fuerza ScrollRect al ubicarse), avisan su valor todavía sin pintar como si lo
                // hubiera tocado el jugador. Lo que la vista provoca sola no se informa.
                _selfLayout = true;
                try
                {
                    _scroll.content = _pageRoots[_pageIndex];
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_pageRoots[_pageIndex]);
                    _scroll.verticalNormalizedPosition = 1f;
                }
                finally
                {
                    _selfLayout = false;
                }
            }
        }

        private void SelectFirstControl()
        {
            if (_pageIndex >= _pageRoots.Count || _confirmRoot.activeSelf)
            {
                return;
            }

            Selectable[] found = _pageRoots[_pageIndex].GetComponentsInChildren<Selectable>(false);
            for (int i = 0; i < found.Length; i++)
            {
                if (found[i].interactable && found[i].gameObject.activeInHierarchy)
                {
                    Select(found[i].gameObject);
                    return;
                }
            }

            if (_pageIndex < _tabButtons.Count)
            {
                Select(_tabButtons[_pageIndex].gameObject);
            }
        }

        private static void Select(GameObject target)
        {
            if (EventSystem.current != null && target != null)
            {
                EventSystem.current.SetSelectedGameObject(target);
            }
        }

        private void AttachHook(GameObject control, bool scrollIntoView)
        {
            var hook = control.AddComponent<OptionsControlHook>();
            hook.Configure(scrollIntoView ? (Action<RectTransform>)EnsureVisible : null, RequestClose);
        }

        /// <summary>Corre la lista lo justo para que el control (seleccionado con mando o teclado) quede a la vista.</summary>
        public void EnsureVisible(RectTransform target)
        {
            if (target == null || _scroll == null || _scroll.content == null || !target.IsChildOf(_scroll.content))
            {
                return;
            }

            target.GetWorldCorners(_corners);
            Vector3 bottom = _viewport.InverseTransformPoint(_corners[0]);
            Vector3 top = _viewport.InverseTransformPoint(_corners[2]);
            Rect view = _viewport.rect;
            float delta = 0f;
            if (top.y > view.yMax)
            {
                delta = view.yMax - top.y;
            }
            else if (bottom.y < view.yMin)
            {
                delta = view.yMin - bottom.y;
            }

            if (Mathf.Approximately(delta, 0f))
            {
                return;
            }

            RectTransform content = _scroll.content;
            float limit = Mathf.Max(0f, content.rect.height - view.height);
            Vector2 position = content.anchoredPosition;
            position.y = Mathf.Clamp(position.y + delta, 0f, limit);
            content.anchoredPosition = position;
        }

        private static void RepaintToggle(RowWidgets w)
        {
            if (w.ToggleSkin != null)
            {
                w.ToggleSkin.Repaint();
            }
        }

        private static float IndexOf(OptionRow row, float value)
        {
            float index = Mathf.Round((value - row.Min) / row.Step);
            return Mathf.Clamp(index, 0f, Mathf.Max(1, row.StepCount - 1));
        }

        private static float ValueOf(OptionRow row, float index)
        {
            return Mathf.Min(row.Max, row.Min + Mathf.Round(index) * row.Step);
        }

        private static void Anchor(RectTransform rt, float minX, float minY, float maxX, float maxY, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = new Vector2(minX, minY);
            rt.anchorMax = new Vector2(maxX, maxY);
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        private string T(string spanish)
        {
            return _text != null ? _text.Text(spanish) : spanish;
        }

        private void RaiseConfirmAccepted()
        {
            ConfirmAccepted?.Invoke();
        }

        private void RaiseConfirmCancelled()
        {
            ConfirmCancelled?.Invoke();
        }

        private static void DestroySafe(UnityEngine.Object target)
        {
            if (Application.isPlaying)
            {
                Destroy(target);
            }
            else
            {
                DestroyImmediate(target);
            }
        }
    }
}
