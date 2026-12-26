// VFXFinal · WP-26 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Escenario de prueba del panel, sin juego: poné este componente en un objeto de una escena vacía (o usá el menú
    /// contextual "Abrir panel") y se arma el panel completo con ajustes en memoria y sin pruebas de efectos. Sirve para
    /// verlo en las siete resoluciones, recorrerlo con el mando y probar cada fila. Crea su propio lienzo y, si no hay
    /// ninguno, un EventSystem (con el módulo del Input System si el proyecto lo usa). Los objetos se llaman VFXF_….
    /// </summary>
    public sealed class OptionsPanelSandbox : MonoBehaviour
    {
        [SerializeField] private bool _openOnStart = true;

        private SettingsService _service;
        private OptionsPanelView _view;
        private OptionsPanelController _controller;
        private Text _readout;
        private GameObject _eventSystem;

        public OptionsPanelController Controller => _controller;

        public SettingsService Service => _service;

        public OptionsPanelView View => _view;

        private void Start()
        {
            Build();
            if (_openOnStart)
            {
                _controller.Open();
            }
        }

        /// <summary>Arma todo (una sola vez).</summary>
        public void Build()
        {
            if (_controller != null)
            {
                return;
            }

            EnsureEventSystem();
            _service = SettingsService.Load(new SettingsRepository(new MemoryOptionsStorage()));
            OptionsStyle style = OptionsStyle.CreateDefault();
            _view = OptionsPanelView.Create(style, new NullControlDresser(), 100);
            _controller = new OptionsPanelController(
                _view, new SettingsServiceOptions(_service), OptionsCatalog.Build(), new NullEffectPreview(), new PassThroughTextProvider());
            _controller.OpenChanged += OnOpenChanged;
            BuildToggleButton(style);
        }

        /// <summary>Abre el panel (menú contextual del componente).</summary>
        [ContextMenu("Abrir panel")]
        public void OpenPanel()
        {
            Build();
            _controller.Open();
        }

        private void Update()
        {
            if (_service != null)
            {
                _service.Tick(Time.unscaledDeltaTime);
            }
        }

        private void OnDestroy()
        {
            if (_controller != null)
            {
                _controller.OpenChanged -= OnOpenChanged;
                _controller.Dispose();
            }

            if (_view != null)
            {
                DestroySafe(_view.gameObject);
            }

            if (_eventSystem != null)
            {
                DestroySafe(_eventSystem);
            }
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

        private void BuildToggleButton(OptionsStyle style)
        {
            var canvasObject = new GameObject("VFXF_SandboxCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(OptionsLayoutMath.ReferenceWidth, OptionsLayoutMath.ReferenceHeight);
            scaler.matchWidthOrHeight = OptionsLayoutMath.Match;

            Button button = OptionsUi.MakeButton("SandboxOpen", canvasObject.transform, style, "EFECTOS VFX", 14, style.ButtonActive, out Text _);
            RectTransform rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.sizeDelta = new Vector2(150f, 34f);
            rect.anchoredPosition = new Vector2(-12f, -12f);
            button.onClick.AddListener(OnOpenClicked);

            _readout = OptionsUi.MakeText("SandboxReadout", canvasObject.transform, style, string.Empty, 12, TextAnchor.UpperLeft, style.Muted);
            RectTransform readoutRect = _readout.rectTransform;
            readoutRect.anchorMin = new Vector2(0f, 1f);
            readoutRect.anchorMax = new Vector2(0f, 1f);
            readoutRect.pivot = new Vector2(0f, 1f);
            readoutRect.sizeDelta = new Vector2(420f, 60f);
            readoutRect.anchoredPosition = new Vector2(12f, -12f);
            _readout.text = "Escenario de prueba del panel EFECTOS VFX (ajustes en memoria, sin efectos reales).";
        }

        private void OnOpenClicked()
        {
            _controller.Toggle();
        }

        private void OnOpenChanged(bool open)
        {
            if (_readout != null)
            {
                _readout.text = open
                    ? "Panel abierto."
                    : "Panel cerrado. Efectos encendidos: " + CountEnabled() + " de 39.";
            }
        }

        private int CountEnabled()
        {
            int count = 0;
            for (int i = 0; i < DaVinci.VFXFinal.Core.EffectRoster.Count; i++)
            {
                if (_service.IsEnabled(DaVinci.VFXFinal.Core.EffectRoster.At(i).Code))
                {
                    count++;
                }
            }

            return count;
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            _eventSystem = new GameObject("VFXF_SandboxEventSystem", typeof(EventSystem));
            // Con el Input System nuevo el módulo clásico falla: se busca el del paquete por nombre (este assembly no lo referencia).
            Type module = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (module != null)
            {
                _eventSystem.AddComponent(module);
            }
            else
            {
                _eventSystem.AddComponent<StandaloneInputModule>();
            }
        }
    }
}
