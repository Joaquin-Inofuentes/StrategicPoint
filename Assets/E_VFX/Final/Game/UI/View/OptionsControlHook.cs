// VFXFinal · WP-26 · contrato v2-SP
using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Va en cada control seleccionable. Con mando o teclado: al seleccionarlo avisa (la vista lo hace visible dentro de
    /// la lista) y con "cancelar" (B del mando) pide cerrar. El módulo de entrada sólo manda "cancelar" al objeto
    /// seleccionado, no a sus padres: por eso va en cada control.
    /// </summary>
    public sealed class OptionsControlHook : MonoBehaviour, ISelectHandler, ICancelHandler
    {
        private Action<RectTransform> _onSelected;
        private Action _onCancel;

        public void Configure(Action<RectTransform> onSelected, Action onCancel)
        {
            _onSelected = onSelected;
            _onCancel = onCancel;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _onSelected?.Invoke((RectTransform)transform);
        }

        public void OnCancel(BaseEventData eventData)
        {
            _onCancel?.Invoke();
        }
    }
}
