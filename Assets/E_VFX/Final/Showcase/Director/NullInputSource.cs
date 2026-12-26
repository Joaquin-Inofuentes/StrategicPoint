// VFXFinal · WP-P5 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Entrada vacía: se usa si el proyecto no tiene ningún backend de entrada compilado.</summary>
    public sealed class NullInputSource : IShowcaseInputSource
    {
        public string BackendName => "None";

        public bool KeyDown(ShowcaseKey key)
        {
            return false;
        }

        public bool KeyHeld(ShowcaseKey key)
        {
            return false;
        }

        public bool MouseButtonDown(int button)
        {
            return false;
        }

        public bool MouseButtonHeld(int button)
        {
            return false;
        }

        public Vector2 LookDelta()
        {
            return Vector2.zero;
        }
    }
}
