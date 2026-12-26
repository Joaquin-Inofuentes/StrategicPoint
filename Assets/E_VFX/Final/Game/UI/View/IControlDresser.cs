// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Piezas de un deslizador armado por la vista.</summary>
    public sealed class SliderParts
    {
        public Slider Slider;
        public Image Track;
        public RectTransform Handle;
        public Image Core;
        public Image Chip;
        public Text Value;
        public Color Accent;
    }

    /// <summary>Piezas de un interruptor armado por la vista.</summary>
    public sealed class ToggleParts
    {
        public Toggle Toggle;
        public Image Background;
        public RectTransform Knob;
    }

    /// <summary>
    /// Gancho para que el juego vista los controles con sus propios componentes (<c>SliderDeAjuste</c>,
    /// <c>InterruptorDeAjuste</c>, <c>ButtonSfx</c>) sin que este assembly los conozca. Sin gancho, la vista usa su aspecto.
    /// </summary>
    public interface IControlDresser
    {
        void DressSlider(SliderParts parts);

        /// <summary>true si el vestido ya pinta el interruptor (la vista no usa su propio pintado).</summary>
        bool DressToggle(ToggleParts parts);

        void DressButton(Button button, bool primary);
    }

    /// <summary>No viste nada.</summary>
    public sealed class NullControlDresser : IControlDresser
    {
        public void DressSlider(SliderParts parts)
        {
        }

        public bool DressToggle(ToggleParts parts)
        {
            return false;
        }

        public void DressButton(Button button, bool primary)
        {
        }
    }
}
