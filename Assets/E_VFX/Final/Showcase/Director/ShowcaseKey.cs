// VFXFinal · WP-P5 · contrato v2-SP · WP-27: filas 8 y 9
namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Teclas que el showcase conoce. Es propio (ni <c>KeyCode</c> del Input Manager ni <c>Key</c> del Input System) para
    /// que el mapeo de teclas a comandos (<see cref="ShowcaseInputMapper"/>) no dependa del backend de entrada.
    /// Las filas 1 a 9 (<c>Digit1</c> a <c>Digit9</c>, <c>Keypad1</c> a <c>Keypad9</c>) son consecutivas a propósito.
    /// </summary>
    public enum ShowcaseKey
    {
        None = 0,
        Tab,
        RightArrow,
        LeftArrow,
        A,
        D,
        W,
        S,
        Q,
        Z,
        E,
        R,
        T,
        C,
        F,
        H,
        Space,
        LeftShift,
        RightShift,
        Digit1,
        Digit2,
        Digit3,
        Digit4,
        Digit5,
        Digit6,
        Digit7,
        Digit8,
        Digit9,
        Keypad1,
        Keypad2,
        Keypad3,
        Keypad4,
        Keypad5,
        Keypad6,
        Keypad7,
        Keypad8,
        Keypad9,
    }
}
