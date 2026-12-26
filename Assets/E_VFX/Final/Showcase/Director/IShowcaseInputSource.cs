// VFXFinal · WP-P5 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Fuente de entrada del showcase (teclado y mouse). La implementan el Input System nuevo, el Input Manager viejo
    /// (sólo si el proyecto lo tiene activo) y un reemplazo vacío; los tests usan una falsa. Sólo
    /// <see cref="ShowcaseInputSources"/> elige cuál se usa.
    /// </summary>
    public interface IShowcaseInputSource
    {
        /// <summary>Nombre del backend ("InputSystem", "Legacy" o "None"), para los informes.</summary>
        string BackendName { get; }

        /// <summary>true si la tecla se apretó en este cuadro.</summary>
        bool KeyDown(ShowcaseKey key);

        /// <summary>true mientras la tecla está apretada.</summary>
        bool KeyHeld(ShowcaseKey key);

        /// <summary>true si el botón (0 izquierdo, 1 derecho, 2 medio) se apretó en este cuadro.</summary>
        bool MouseButtonDown(int button);

        /// <summary>true mientras el botón (0 izquierdo, 1 derecho, 2 medio) está apretado.</summary>
        bool MouseButtonHeld(int button);

        /// <summary>
        /// Movimiento del mouse en este cuadro, en las mismas unidades que los ejes "Mouse X" y "Mouse Y" del Input
        /// Manager (píxeles por 0,1), para que la sensibilidad de la cámara libre no cambie con el backend.
        /// </summary>
        Vector2 LookDelta();
    }
}
