// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Lo que muestra una fila ahora. Lo arma el controller y lo pinta la vista sin escribirlo de vuelta.</summary>
    public struct OptionRowState
    {
        public string Id;

        /// <summary>Interruptor (filas Toggle y Effect).</summary>
        public bool IsOn;

        /// <summary>Valor real del deslizador (filas Slider y Effect).</summary>
        public float Value;

        /// <summary>El valor ya escrito ("75 %") o el texto de una fila Info.</summary>
        public string ValueText;

        /// <summary>Opción elegida de una fila Choice; -1 si el valor guardado no es ninguna de las opciones ("Propio").</summary>
        public int ChoiceIndex;

        /// <summary>Nombre de la opción elegida.</summary>
        public string ChoiceText;

        public Color Swatch;

        /// <summary>false con el efecto apagado: el deslizador y "Probar" se ven apagados.</summary>
        public bool Interactable;

        /// <summary>El efecto tiene una prueba disponible (botón "Probar").</summary>
        public bool CanPreview;

        /// <summary>Aviso corto bajo el valor (tope de "reducir destellos"); vacío si no hay.</summary>
        public string Note;
    }
}
