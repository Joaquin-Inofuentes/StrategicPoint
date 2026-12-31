using UnityEngine.InputSystem;

namespace SP.Core
{
    // El dedo para las cinematicas y los carteles de historia: en el celular no hay teclado, y el clic que el navegador inventa no siempre llega.
    public static class Toque
    {
        public static bool Empezo => Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        public static bool Apretado => Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;
    }
}
