// VFXFinal · WP-26 · contrato v2-SP
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Engancha el panel al menú de pausa del juego sin editarlo: busca el <c>PauseController</c> de la escena, clona el
    /// botón CONTROLES de su <c>PausePanel</c> (mismo estilo y fuente), le pone "EFECTOS VFX" y lo agrega debajo del
    /// último. Si la escena no tiene pausa (menú principal) o el panel no tiene botones, no hace nada y queda la tecla F6.
    /// Todo es de ejecución: nada se guarda en escenas. No tiene bucle ni escucha escenas: el host lo llama al arrancar, cuando el puente avisa que el mundo cambió y al abrir con F6.
    /// </summary>
    public sealed class SpPauseMenuHook : IDisposable
    {
        public const string ButtonName = "VFXF_BotonEfectosVfx";

        private const string PausePanelName = "PausePanel";
        private const string CloneSourceName = "ControlsButton";
        private const float ButtonStep = 60f;

        private readonly Action _onClick;
        private readonly Func<string, string> _text;
        private Button _button;

        public SpPauseMenuHook(Action onClick, Func<string, string> text)
        {
            _onClick = onClick ?? throw new ArgumentNullException(nameof(onClick));
            _text = text ?? throw new ArgumentNullException(nameof(text));
        }

        /// <summary>El <c>PauseController</c> de la escena (también si está inactivo); null si no hay.</summary>
        public global::SP.Presentation.PauseController FindPause()
        {
            return UnityEngine.Object.FindAnyObjectByType<global::SP.Presentation.PauseController>(FindObjectsInactive.Include);
        }

        /// <summary>
        /// Agrega el botón si falta. Devuelve true si la pausa de esta escena tiene el botón (nuevo o ya puesto).
        /// </summary>
        public const string DevArgument = "-efectosvfx";
        public static bool ButtonInPauseMenu => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), DevArgument) >= 0;

        public bool TryInstall()
        {
            global::SP.Presentation.PauseController pause = FindPause();
            if (pause == null)
            {
                _button = null;
                return false;
            }

            Transform panel = pause.transform.Find(PausePanelName);
            if (panel == null)
            {
                return false;
            }

            // Fase 3: el boton ya no va en el menu de pausa del jugador (el panel se sigue abriendo con F6). Para verlo en la
            // pausa, como antes, hay que arrancar con el argumento de desarrollo.
            if (!ButtonInPauseMenu)
            {
                _button = null;
                return false;
            }

            Transform existing = panel.Find(ButtonName);
            if (existing != null)
            {
                _button = existing.GetComponent<Button>();
                return _button != null;
            }

            Transform source = panel.Find(CloneSourceName);
            if (source == null || source.GetComponent<Button>() == null)
            {
                return false;
            }

            GameObject clone = UnityEngine.Object.Instantiate(source.gameObject, panel, false);
            clone.name = ButtonName;
            var rect = (RectTransform)clone.transform;
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, LowestButtonY(panel, clone.transform) - ButtonStep);
            Text label = clone.GetComponentInChildren<Text>(true);
            if (label != null)
            {
                label.text = _text("EFECTOS VFX");
            }

            _button = clone.GetComponent<Button>();
            _button.onClick.RemoveAllListeners();
            _button.onClick.AddListener(OnClicked);
            global::SP.UI.ButtonSfx.Attach(_button);
            clone.AddComponent<SpPauseButtonPlacer>().Source = (RectTransform)source;   // G3-05: la Operación reacomoda la columna al abrir la pausa
            return true;
        }

        public void Dispose()
        {
            if (_button != null)
            {
                _button.onClick.RemoveListener(OnClicked);
            }

            _button = null;
        }

        private void OnClicked()
        {
            _onClick();
        }

        private static float LowestButtonY(Transform panel, Transform ignore)
        {
            float lowest = float.MaxValue;
            for (int i = 0; i < panel.childCount; i++)
            {
                Transform child = panel.GetChild(i);
                if (child == ignore || child.GetComponent<Button>() == null)
                {
                    continue;
                }

                lowest = Mathf.Min(lowest, ((RectTransform)child).anchoredPosition.y);
            }

            return lowest == float.MaxValue ? 0f : lowest;
        }
    }
}
