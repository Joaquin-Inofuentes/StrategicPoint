// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Los controles de una fila armada (lo que la vista necesita para pintar su estado).</summary>
    public sealed class RowWidgets
    {
        public OptionRow Row;
        public Toggle Toggle;
        public ToggleSkin ToggleSkin;
        public Slider Slider;
        public Text Value;
        public Text ChoiceLabel;
        public Image Swatch;
        public Button TestButton;
        public Text TestLabel;
        public Button ResetButton;
        public Text Note;
        public Text Label;
        public CanvasGroup Group;
    }
}
