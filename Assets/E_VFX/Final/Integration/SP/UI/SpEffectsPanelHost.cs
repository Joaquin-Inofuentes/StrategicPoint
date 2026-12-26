// VFXFinal · WP-26 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Game.UI;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Arma y aloja el panel "EFECTOS VFX" dentro del juego: vista + controller + texto del juego + vestido de controles
    /// + botón en la pausa + F6 y mando. No tiene bucle (regla I-7) ni escucha escenas (I-12); todo es por eventos. Lo crea el arranque del puente
    /// una vez, con el servicio de ajustes y los buses del ámbito: <see cref="Install"/>. Con -vfxoff el arranque no lo
    /// llama y el panel no existe.
    /// </summary>
    public sealed class SpEffectsPanelHost : MonoBehaviour
    {
        /// <summary>Orden del lienzo: por encima de la pausa del juego (900).</summary>
        public const int CanvasOrder = 950;

        private SpTextProvider _text;
        private SpEffectPreview _preview;
        private OptionsPanelView _view;
        private OptionsPanelController _controller;
        private SpPanelInput _input;
        private SpPauseMenuHook _hook;

        /// <summary>El controller del panel (para checks y pruebas).</summary>
        public OptionsPanelController Controller => _controller;

        public OptionsPanelView View => _view;

        /// <summary>
        /// Crea el panel (una sola vez). <paramref name="cues"/> y <paramref name="domain"/> sirven sólo para "Probar"
        /// y pueden ser null (el botón queda apagado). Si el panel ya existe, sólo le cambia los buses (G3-01).
        /// </summary>
        public static SpEffectsPanelHost Install(SettingsService service, ICueBus cues, IDomainBus domain)
        {
            if (service == null)
            {
                return null;
            }

            SpEffectsPanelHost existing = FindAnyObjectByType<SpEffectsPanelHost>();
            if (existing != null)
            {
                existing.Rebind(cues, domain);
                return existing;
            }

            var go = new GameObject("VFXF_PanelEfectosVfx");
            DontDestroyOnLoad(go);
            var host = go.AddComponent<SpEffectsPanelHost>();
            host.Initialize(service, cues, domain);
            return host;
        }

        /// <summary>
        /// Buses del ámbito vivo para "Probar": el arranque los pasa cada vez que arma o desarma el puente (null y null sin
        /// puente: los botones de prueba quedan apagados en vez de publicar en un ámbito ya desarmado). G3-01.
        /// </summary>
        public void Rebind(ICueBus cues, IDomainBus domain)
        {
            if (_preview != null)
            {
                _preview.Bind(cues, domain);
            }
        }

        /// <summary>
        /// El mundo cambió (escena o sector cargado, partida restaurada): volver a buscar la pausa y poner el botón.
        /// Misma firma que <c>ISpWorldListener.OnWorldChanged</c>: la llama el arranque del puente (regla I-12: sólo
        /// <c>Bootstrap/</c> escucha <c>sceneLoaded</c>).
        /// </summary>
        public void OnWorldChanged()
        {
            _hook.TryInstall();
        }

        /// <summary>Abre desde el botón de la pausa o F6 estando en pausa.</summary>
        public void OpenFromPause()
        {
            _controller.Open();
        }

        /// <summary>F6: abre (pausando el juego si hace falta) o cierra.</summary>
        public void ToggleFromHotkey()
        {
            if (_controller.IsOpen)
            {
                _view.RequestClose();
                return;
            }

            global::SP.Presentation.PauseController pause = _hook.FindPause();
            if (pause == null)
            {
                return;
            }

            if (!pause.IsPaused)
            {
                pause.ShowPause();
            }

            if (pause.IsPaused)
            {
                _hook.TryInstall();
                _controller.Open();
            }
        }

        private void Initialize(SettingsService service, ICueBus cues, IDomainBus domain)
        {
            _text = new SpTextProvider();
            _view = OptionsPanelView.Create(SpPanelStyle.Create(), new SpControlDresser(), CanvasOrder);
            DontDestroyOnLoad(_view.gameObject);
            _preview = new SpEffectPreview(cues, domain);
            _controller = new OptionsPanelController(
                _view, new SettingsServiceOptions(service), OptionsCatalog.Build(), _preview, _text);
            _hook = new SpPauseMenuHook(OpenFromPause, _text.Text);
            _input = new SpPanelInput();
            _input.ToggleRequested += OnToggleRequested;
            _input.CloseRequested += OnCloseRequested;
            _input.PageRequested += OnPageRequested;
            _controller.OpenChanged += OnOpenChanged;
            _hook.TryInstall();
        }

        private void OnDestroy()
        {
            if (_controller != null)
            {
                _controller.OpenChanged -= OnOpenChanged;
                _controller.Dispose();
            }

            if (_input != null)
            {
                _input.ToggleRequested -= OnToggleRequested;
                _input.CloseRequested -= OnCloseRequested;
                _input.PageRequested -= OnPageRequested;
                _input.Dispose();
            }

            if (_hook != null)
            {
                _hook.Dispose();
            }

            if (_text != null)
            {
                _text.Dispose();
            }

            if (_view != null)
            {
                Destroy(_view.gameObject);
            }
        }

        private void OnToggleRequested()
        {
            ToggleFromHotkey();
        }

        private void OnCloseRequested()
        {
            _view.RequestClose();
        }

        private void OnPageRequested(int delta)
        {
            _controller.StepPage(delta);
        }

        private void OnOpenChanged(bool open)
        {
            _input.SetPanelOpen(open);
        }
    }
}
