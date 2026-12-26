// VFXFinal · WP-P5 · contrato v2-SP
#if ENABLE_INPUT_SYSTEM
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Entrada con el Input System (paquete com.unity.inputsystem). Lee <c>Keyboard.current</c> y <c>Mouse.current</c>
    /// cada cuadro; si no hay dispositivo, todo da falso. Es la única clase del showcase que nombra tipos del Input System
    /// (además de <see cref="ShowcaseInputSelfTest"/>, que arma un teclado virtual).
    /// </summary>
    public sealed class InputSystemInputSource : IShowcaseInputSource
    {
        /// <summary>
        /// El eje "Mouse X" del Input Manager viejo vale los píxeles del cuadro por 0,1 (sensibilidad por defecto del
        /// eje). <c>Mouse.delta</c> da los píxeles: se multiplica por lo mismo para conservar la sensibilidad de Fase 1.
        /// </summary>
        public const float LegacyMouseAxisSensitivity = 0.1f;

        // Una entrada por ShowcaseKey (índice = valor del enum). Key.None = tecla sin equivalente.
        private static readonly Key[] KeyTable = BuildKeyTable();

        public string BackendName => "InputSystem";

        public bool KeyDown(ShowcaseKey key)
        {
            Keyboard keyboard = Keyboard.current;
            Key mapped = Map(key);
            return keyboard != null && mapped != Key.None && keyboard[mapped].wasPressedThisFrame;
        }

        public bool KeyHeld(ShowcaseKey key)
        {
            Keyboard keyboard = Keyboard.current;
            Key mapped = Map(key);
            return keyboard != null && mapped != Key.None && keyboard[mapped].isPressed;
        }

        public bool MouseButtonDown(int button)
        {
            ButtonControl control = ButtonOf(Mouse.current, button);
            return control != null && control.wasPressedThisFrame;
        }

        public bool MouseButtonHeld(int button)
        {
            ButtonControl control = ButtonOf(Mouse.current, button);
            return control != null && control.isPressed;
        }

        public Vector2 LookDelta()
        {
            Mouse mouse = Mouse.current;
            return mouse != null ? mouse.delta.ReadValue() * LegacyMouseAxisSensitivity : Vector2.zero;
        }

        /// <summary>true si la tecla del showcase tiene una tecla equivalente en el Input System.</summary>
        public static bool HasMapping(ShowcaseKey key)
        {
            return Map(key) != Key.None;
        }

        /// <summary>Nombre de la tecla del Input System que corresponde (cadena vacía si no hay); para tests sin referencia al paquete.</summary>
        public static string MappedName(ShowcaseKey key)
        {
            Key mapped = Map(key);
            return mapped == Key.None ? string.Empty : mapped.ToString();
        }

        /// <summary>La tecla del Input System que corresponde a la del showcase (Key.None si no hay).</summary>
        internal static Key Map(ShowcaseKey key)
        {
            int index = (int)key;
            return index >= 0 && index < KeyTable.Length ? KeyTable[index] : Key.None;
        }

        private static ButtonControl ButtonOf(Mouse mouse, int button)
        {
            if (mouse == null)
            {
                return null;
            }

            switch (button)
            {
                case 0: return mouse.leftButton;
                case 1: return mouse.rightButton;
                case 2: return mouse.middleButton;
                default: return null;
            }
        }

        private static Key[] BuildKeyTable()
        {
            var table = new Key[System.Enum.GetValues(typeof(ShowcaseKey)).Length];
            table[(int)ShowcaseKey.Tab] = Key.Tab;
            table[(int)ShowcaseKey.RightArrow] = Key.RightArrow;
            table[(int)ShowcaseKey.LeftArrow] = Key.LeftArrow;
            table[(int)ShowcaseKey.A] = Key.A;
            table[(int)ShowcaseKey.D] = Key.D;
            table[(int)ShowcaseKey.W] = Key.W;
            table[(int)ShowcaseKey.S] = Key.S;
            table[(int)ShowcaseKey.Q] = Key.Q;
            table[(int)ShowcaseKey.Z] = Key.Z;
            table[(int)ShowcaseKey.E] = Key.E;
            table[(int)ShowcaseKey.R] = Key.R;
            table[(int)ShowcaseKey.T] = Key.T;
            table[(int)ShowcaseKey.C] = Key.C;
            table[(int)ShowcaseKey.F] = Key.F;
            table[(int)ShowcaseKey.H] = Key.H;
            table[(int)ShowcaseKey.Space] = Key.Space;
            table[(int)ShowcaseKey.LeftShift] = Key.LeftShift;
            table[(int)ShowcaseKey.RightShift] = Key.RightShift;
            table[(int)ShowcaseKey.Digit1] = Key.Digit1;
            table[(int)ShowcaseKey.Digit2] = Key.Digit2;
            table[(int)ShowcaseKey.Digit3] = Key.Digit3;
            table[(int)ShowcaseKey.Digit4] = Key.Digit4;
            table[(int)ShowcaseKey.Digit5] = Key.Digit5;
            table[(int)ShowcaseKey.Digit6] = Key.Digit6;
            table[(int)ShowcaseKey.Digit7] = Key.Digit7;
            table[(int)ShowcaseKey.Digit8] = Key.Digit8;
            table[(int)ShowcaseKey.Digit9] = Key.Digit9;
            table[(int)ShowcaseKey.Keypad1] = Key.Numpad1;
            table[(int)ShowcaseKey.Keypad2] = Key.Numpad2;
            table[(int)ShowcaseKey.Keypad3] = Key.Numpad3;
            table[(int)ShowcaseKey.Keypad4] = Key.Numpad4;
            table[(int)ShowcaseKey.Keypad5] = Key.Numpad5;
            table[(int)ShowcaseKey.Keypad6] = Key.Numpad6;
            table[(int)ShowcaseKey.Keypad7] = Key.Numpad7;
            table[(int)ShowcaseKey.Keypad8] = Key.Numpad8;
            table[(int)ShowcaseKey.Keypad9] = Key.Numpad9;
            return table;
        }
    }
}
#endif
