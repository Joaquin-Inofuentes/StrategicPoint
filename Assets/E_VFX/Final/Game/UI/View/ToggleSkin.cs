// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Pintado propio del interruptor (verde con perilla a la derecha = activo). Se repinta sólo al cambiar.</summary>
    public sealed class ToggleSkin : MonoBehaviour
    {
        private Toggle _toggle;
        private Image _background;
        private RectTransform _knob;
        private Color _off;
        private Color _on;

        public void Configure(ToggleParts parts, Color off, Color on)
        {
            if (_toggle != null)
            {
                _toggle.onValueChanged.RemoveListener(OnChanged);
            }

            _toggle = parts.Toggle;
            _background = parts.Background;
            _knob = parts.Knob;
            _off = off;
            _on = on;
            _toggle.onValueChanged.AddListener(OnChanged);
            Repaint();
        }

        /// <summary>Repinta con el valor de ahora (la vista lo llama tras cambiar el valor sin avisar).</summary>
        public void Repaint()
        {
            if (_toggle == null || _background == null || _knob == null)
            {
                return;
            }

            _background.color = _toggle.isOn ? _on : _off;
            float width = ((RectTransform)_background.transform).sizeDelta.x;
            _knob.anchoredPosition = new Vector2(_toggle.isOn ? width - 12f : 12f, 0f);
        }

        private void OnChanged(bool value)
        {
            Repaint();
        }

        private void OnDestroy()
        {
            if (_toggle != null)
            {
                _toggle.onValueChanged.RemoveListener(OnChanged);
            }
        }
    }
}
