// VFXFinal · WP-26 · contrato v2-SP
using DaVinci.VFXFinal.Game.UI;
using UnityEngine;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Viste los controles del panel con los componentes de las pantallas de ajustes del juego, así que responden igual:
    /// resalte, sonido al pasar, al arrastrar y al conmutar. Son los mismos <c>SliderDeAjuste</c> e
    /// <c>InterruptorDeAjuste</c> de <c>UI\EstiloDeAjustes.cs</c>; no se editó ningún archivo del juego.
    /// </summary>
    public sealed class SpControlDresser : IControlDresser
    {
        public void DressSlider(SliderParts parts)
        {
            var component = parts.Slider.gameObject.AddComponent<global::SP.UI.SliderDeAjuste>();
            component.Configurar(parts.Slider, parts.Track, parts.Handle, parts.Core, parts.Chip, parts.Value, parts.Accent);
        }

        public bool DressToggle(ToggleParts parts)
        {
            var component = parts.Toggle.gameObject.AddComponent<global::SP.UI.InterruptorDeAjuste>();
            component.Configurar(parts.Toggle, parts.Background, parts.Knob);
            return true;
        }

        public void DressButton(Button button, bool primary)
        {
            // VestirBoton fija el color de fondo del juego; se conserva el de la vista (pestañas, avisos en rojo).
            Image image = button.GetComponent<Image>();
            Color keep = image != null ? image.color : Color.white;
            global::SP.UI.EstiloDeAjustes.VestirBoton(button.transform, primary);
            if (image != null)
            {
                image.color = keep;
            }
        }
    }
}
