// VFXFinal · WP-26 · contrato v2-SP
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Entrada del panel por acciones del Input System (sin bucle propio: regla I-7). F6 o Select del mando abren y
    /// cierran. Con el panel abierto, Esc o Start lo cierran, y LB/RB o RePág/AvPág cambian de pestaña. Esc y Start se
    /// marcan en <c>KeyRebindView.UltimoEscapeFrame</c> para que la pausa del juego (que también los lee ese cuadro) no
    /// se cierre por el mismo golpe de tecla.
    /// </summary>
    public sealed class SpPanelInput : IDisposable
    {
        private readonly InputAction _toggle;
        private readonly InputAction _close;
        private readonly InputAction _previous;
        private readonly InputAction _next;
        private bool _disposed;

        public SpPanelInput()
        {
            _toggle = Make("VFXF_PanelToggle", "<Keyboard>/f6", "<Gamepad>/select");
            _close = Make("VFXF_PanelClose", "<Keyboard>/escape", "<Gamepad>/start");
            _previous = Make("VFXF_PanelPrevious", "<Gamepad>/leftShoulder", "<Keyboard>/pageUp");
            _next = Make("VFXF_PanelNext", "<Gamepad>/rightShoulder", "<Keyboard>/pageDown");
            _toggle.performed += OnToggle;
            _close.performed += OnClose;
            _previous.performed += OnPrevious;
            _next.performed += OnNext;
            _toggle.Enable();
        }

        public event Action ToggleRequested;

        public event Action CloseRequested;

        public event Action<int> PageRequested;

        /// <summary>Con el panel abierto se escuchan cerrar y cambiar de pestaña; con el panel cerrado, sólo F6 y Select.</summary>
        public void SetPanelOpen(bool open)
        {
            if (_disposed)
            {
                return;
            }

            if (open)
            {
                _close.Enable();
                _previous.Enable();
                _next.Enable();
            }
            else
            {
                _close.Disable();
                _previous.Disable();
                _next.Disable();
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _toggle.performed -= OnToggle;
            _close.performed -= OnClose;
            _previous.performed -= OnPrevious;
            _next.performed -= OnNext;
            _toggle.Dispose();
            _close.Dispose();
            _previous.Dispose();
            _next.Dispose();
        }

        private static InputAction Make(string name, string first, string second)
        {
            var action = new InputAction(name, InputActionType.Button);
            action.AddBinding(first);
            action.AddBinding(second);
            return action;
        }

        private void OnToggle(InputAction.CallbackContext context)
        {
            ToggleRequested?.Invoke();
        }

        private void OnClose(InputAction.CallbackContext context)
        {
            global::SP.UI.KeyRebindView.UltimoEscapeFrame = Time.frameCount;
            CloseRequested?.Invoke();
        }

        private void OnPrevious(InputAction.CallbackContext context)
        {
            PageRequested?.Invoke(-1);
        }

        private void OnNext(InputAction.CallbackContext context)
        {
            PageRequested?.Invoke(1);
        }
    }
}
