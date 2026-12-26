// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>Los colores propios que se pueden elegir por categoría de outline (la opción 0 es la paleta).</summary>
    public static class OutlineColorPresets
    {
        private static readonly Color[] Colors =
        {
            new Color(0.93f, 0.20f, 0.18f, 1f),
            new Color(0.98f, 0.55f, 0.12f, 1f),
            new Color(0.98f, 0.86f, 0.15f, 1f),
            new Color(0.25f, 0.82f, 0.35f, 1f),
            new Color(0.15f, 0.85f, 0.90f, 1f),
            new Color(0.20f, 0.45f, 0.95f, 1f),
            new Color(0.65f, 0.35f, 0.90f, 1f),
            new Color(1.00f, 1.00f, 1.00f, 1f),
        };

        /// <summary>Cantidad de colores propios.</summary>
        public static int Count => Colors.Length;

        /// <summary>Color de la opción <paramref name="choiceIndex"/> (1 a Count). La 0 no tiene color propio.</summary>
        public static bool TryGet(int choiceIndex, out Color color)
        {
            if (choiceIndex < 1 || choiceIndex > Colors.Length)
            {
                color = Color.white;
                return false;
            }

            color = Colors[choiceIndex - 1];
            return true;
        }

        /// <summary>Opción cuyo color coincide (sin mirar el alfa); 0 si ninguna.</summary>
        public static int IndexOf(Color color)
        {
            for (int i = 0; i < Colors.Length; i++)
            {
                if (Near(Colors[i].r, color.r) && Near(Colors[i].g, color.g) && Near(Colors[i].b, color.b))
                {
                    return i + 1;
                }
            }

            return 0;
        }

        /// <summary>true si los dos colores son el mismo sin contar el alfa.</summary>
        public static bool SameRgb(Color a, Color b)
        {
            return Near(a.r, b.r) && Near(a.g, b.g) && Near(a.b, b.b);
        }

        private static bool Near(float a, float b)
        {
            return Mathf.Abs(a - b) < 0.004f;
        }
    }
}
