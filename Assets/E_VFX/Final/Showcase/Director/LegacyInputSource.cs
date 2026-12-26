// VFXFinal · WP-P5 · contrato v2-SP
#if ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Entrada con el Input Manager viejo (<c>UnityEngine.Input</c>). Sólo se compila si el proyecto lo tiene activo
    /// (Active Input Handling = Input Manager o Both); es el comportamiento exacto de Fase 1 (Unity 2022.3.5f1).
    /// StrategicPoint no lo tiene: ahí manda <see cref="InputSystemInputSource"/>.
    /// </summary>
    public sealed class LegacyInputSource : IShowcaseInputSource
    {
        // Una entrada por ShowcaseKey (índice = valor del enum).
        private static readonly KeyCode[] KeyTable = BuildKeyTable();

        public string BackendName => "Legacy";

        public bool KeyDown(ShowcaseKey key)
        {
            KeyCode mapped = Map(key);
            return mapped != KeyCode.None && Input.GetKeyDown(mapped);
        }

        public bool KeyHeld(ShowcaseKey key)
        {
            KeyCode mapped = Map(key);
            return mapped != KeyCode.None && Input.GetKey(mapped);
        }

        public bool MouseButtonDown(int button)
        {
            return Input.GetMouseButtonDown(button);
        }

        public bool MouseButtonHeld(int button)
        {
            return Input.GetMouseButton(button);
        }

        public Vector2 LookDelta()
        {
            return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        }

        /// <summary>true si la tecla del showcase tiene un KeyCode equivalente.</summary>
        public static bool HasMapping(ShowcaseKey key)
        {
            return Map(key) != KeyCode.None;
        }

        /// <summary>Nombre del KeyCode que corresponde (cadena vacía si no hay); mismo contrato que el del Input System.</summary>
        public static string MappedName(ShowcaseKey key)
        {
            KeyCode mapped = Map(key);
            return mapped == KeyCode.None ? string.Empty : mapped.ToString();
        }

        /// <summary>El KeyCode que corresponde a la tecla del showcase (None si no hay).</summary>
        internal static KeyCode Map(ShowcaseKey key)
        {
            int index = (int)key;
            return index >= 0 && index < KeyTable.Length ? KeyTable[index] : KeyCode.None;
        }

        private static KeyCode[] BuildKeyTable()
        {
            var table = new KeyCode[System.Enum.GetValues(typeof(ShowcaseKey)).Length];
            table[(int)ShowcaseKey.Tab] = KeyCode.Tab;
            table[(int)ShowcaseKey.RightArrow] = KeyCode.RightArrow;
            table[(int)ShowcaseKey.LeftArrow] = KeyCode.LeftArrow;
            table[(int)ShowcaseKey.A] = KeyCode.A;
            table[(int)ShowcaseKey.D] = KeyCode.D;
            table[(int)ShowcaseKey.W] = KeyCode.W;
            table[(int)ShowcaseKey.S] = KeyCode.S;
            table[(int)ShowcaseKey.Q] = KeyCode.Q;
            table[(int)ShowcaseKey.Z] = KeyCode.Z;
            table[(int)ShowcaseKey.E] = KeyCode.E;
            table[(int)ShowcaseKey.R] = KeyCode.R;
            table[(int)ShowcaseKey.T] = KeyCode.T;
            table[(int)ShowcaseKey.C] = KeyCode.C;
            table[(int)ShowcaseKey.F] = KeyCode.F;
            table[(int)ShowcaseKey.H] = KeyCode.H;
            table[(int)ShowcaseKey.Space] = KeyCode.Space;
            table[(int)ShowcaseKey.LeftShift] = KeyCode.LeftShift;
            table[(int)ShowcaseKey.RightShift] = KeyCode.RightShift;
            table[(int)ShowcaseKey.Digit1] = KeyCode.Alpha1;
            table[(int)ShowcaseKey.Digit2] = KeyCode.Alpha2;
            table[(int)ShowcaseKey.Digit3] = KeyCode.Alpha3;
            table[(int)ShowcaseKey.Digit4] = KeyCode.Alpha4;
            table[(int)ShowcaseKey.Digit5] = KeyCode.Alpha5;
            table[(int)ShowcaseKey.Digit6] = KeyCode.Alpha6;
            table[(int)ShowcaseKey.Digit7] = KeyCode.Alpha7;
            table[(int)ShowcaseKey.Digit8] = KeyCode.Alpha8;
            table[(int)ShowcaseKey.Digit9] = KeyCode.Alpha9;
            table[(int)ShowcaseKey.Keypad1] = KeyCode.Keypad1;
            table[(int)ShowcaseKey.Keypad2] = KeyCode.Keypad2;
            table[(int)ShowcaseKey.Keypad3] = KeyCode.Keypad3;
            table[(int)ShowcaseKey.Keypad4] = KeyCode.Keypad4;
            table[(int)ShowcaseKey.Keypad5] = KeyCode.Keypad5;
            table[(int)ShowcaseKey.Keypad6] = KeyCode.Keypad6;
            table[(int)ShowcaseKey.Keypad7] = KeyCode.Keypad7;
            table[(int)ShowcaseKey.Keypad8] = KeyCode.Keypad8;
            table[(int)ShowcaseKey.Keypad9] = KeyCode.Keypad9;
            return table;
        }
    }
}
#endif
