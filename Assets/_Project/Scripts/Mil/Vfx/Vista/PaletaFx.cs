using System.Collections.Generic;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Clave de paleta -> color. Las fichas nunca guardan colores, solo claves.
    public static class PaletaFx
    {
        static Color C(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);
        static readonly Dictionary<string, Color> colores = new Dictionary<string, Color>
        {
            { "blanco", C(1f, 1f, 1f, 0.85f) }, { "fuego", C(1f, 0.5f, 0.12f, 0.9f) }, { "fuegoclaro", C(1f, 0.8f, 0.3f, 0.9f) },
            { "brasa", C(1f, 0.32f, 0.08f, 0.95f) }, { "chispa", C(1f, 0.75f, 0.35f) }, { "humo", C(0.42f, 0.42f, 0.45f, 0.75f) },
            { "humoclaro", C(0.72f, 0.72f, 0.74f, 0.7f) }, { "hollin", C(0.24f, 0.2f, 0.18f, 0.8f) }, { "polvo", C(0.68f, 0.62f, 0.5f, 0.6f) },
            { "tierra", C(0.62f, 0.46f, 0.28f, 0.95f) }, { "arena", C(0.82f, 0.68f, 0.42f, 0.85f) }, { "barro", C(0.55f, 0.4f, 0.22f, 0.95f) },
            { "piedra", C(0.55f, 0.53f, 0.5f, 0.95f) }, { "madera", C(0.55f, 0.36f, 0.18f, 0.95f) }, { "metal", C(0.6f, 0.64f, 0.7f, 0.95f) },
            { "laton", C(0.85f, 0.65f, 0.25f, 0.95f) }, { "vidrio", C(0.75f, 0.92f, 0.95f, 0.7f) }, { "agua", C(0.7f, 0.84f, 0.92f, 0.8f) },
            { "aguaoscura", C(0.2f, 0.35f, 0.42f, 0.75f) }, { "nieve", C(0.95f, 0.97f, 1f, 0.9f) }, { "hielo", C(0.65f, 0.9f, 1f, 0.9f) },
            { "toxico", C(0.45f, 0.75f, 0.2f, 0.7f) }, { "acido", C(0.75f, 0.95f, 0.15f, 0.85f) }, { "infeccion", C(0.5f, 0.55f, 0.12f, 0.8f) },
            { "electrico", C(0.45f, 0.75f, 1f) }, { "plasma", C(0.3f, 1f, 0.85f) }, { "arcano", C(0.7f, 0.4f, 1f, 0.9f) },
            { "sombra", C(0.46f, 0.24f, 0.66f, 0.85f) }, { "sagrado", C(1f, 0.93f, 0.6f, 0.85f) }, { "oro", C(1f, 0.78f, 0.2f, 0.95f) },
            { "vida", C(0.4f, 0.95f, 0.45f, 0.9f) }, { "mana", C(0.35f, 0.5f, 1f, 0.9f) }, { "sangre", C(0.68f, 0.07f, 0.06f, 0.95f) },
            { "rojo", C(0.95f, 0.15f, 0.1f, 0.85f) }, { "naranja", C(1f, 0.6f, 0.1f, 0.85f) }, { "amarillo", C(1f, 0.9f, 0.2f, 0.85f) },
            { "verde", C(0.2f, 0.85f, 0.3f, 0.85f) }, { "azul", C(0.2f, 0.45f, 1f, 0.85f) }, { "celeste", C(0.45f, 0.85f, 1f, 0.85f) },
            { "rosa", C(1f, 0.5f, 0.75f, 0.85f) }, { "violeta", C(0.55f, 0.25f, 0.85f, 0.85f) }, { "gris", C(0.5f, 0.5f, 0.52f, 0.8f) },
            { "negro", C(0.2f, 0.18f, 0.24f, 0.85f) }, { "hoja", C(0.35f, 0.55f, 0.18f, 0.95f) }, { "polen", C(0.95f, 0.85f, 0.45f, 0.8f) },
        };

        public static bool Existe(string clave) => colores.ContainsKey(clave);
        public static Color De(string clave) => colores.TryGetValue(clave, out var c) ? c : colores["blanco"];
    }
}
