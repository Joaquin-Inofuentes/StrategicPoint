using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Vfx
{
    // Siluetas de particula dibujadas por codigo (originales, blancas con alfa; el color lo pone la particula).
    static class VfxTexturas
    {
        static readonly Dictionary<string, Texture2D> hechas = new Dictionary<string, Texture2D>();
        const int Lado = 64;

        static Texture2D Hacer(string nombre, Func<float, float, float> alfa)
        {
            if (hechas.TryGetValue(nombre, out var t) && t != null) return t;
            t = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false) { name = "SP_Vfx_" + nombre, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[Lado * Lado];
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                {
                    float u = (x + 0.5f) / Lado * 2f - 1f, v = (y + 0.5f) / Lado * 2f - 1f;
                    px[y * Lado + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alfa(u, v)) * 255f));
                }
            t.SetPixels32(px);
            t.Apply();
            hechas[nombre] = t;
            return t;
        }

        static float R(float u, float v) => Mathf.Sqrt(u * u + v * v);

        public static Texture2D Disco => Hacer("disco", (u, v) => (1f - R(u, v)) * 1.8f);
        // Nube: el borde se desgarra con ruido para que no se vea como una bola.
        public static Texture2D Nube => Hacer("nube", (u, v) => (1f - R(u, v) - (Mathf.PerlinNoise(u * 2.6f + 7f, v * 2.6f + 3f) - 0.4f) * 0.9f) * 1.6f);
        public static Texture2D Esquirla => Hacer("esquirla", (u, v) => Mathf.Abs(u) * 1.3f + Mathf.Abs(v + u * 0.4f) * 0.9f < 0.85f ? 1f : 0f);
        public static Texture2D Estrella => Hacer("estrella", (u, v) => (1f - (Mathf.Sqrt(Mathf.Abs(u)) + Mathf.Sqrt(Mathf.Abs(v)))) * 4f);
        public static Texture2D Cruz => Hacer("cruz", (u, v) => Mathf.Min(Mathf.Abs(u), Mathf.Abs(v)) < 0.25f && Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) < 0.85f ? 1f : 0f);
        public static Texture2D Copo => Hacer("copo", (u, v) =>
        {
            float r = R(u, v), a = Mathf.Atan2(v, u);
            return (0.45f + 0.45f * Mathf.Abs(Mathf.Cos(a * 3f)) - r) * 5f;
        });
        public static Texture2D Hoja => Hacer("hoja", (u, v) => (1f - (u * u * 5f + v * v * 1.2f)) * 4f);
        public static Texture2D Burbuja => Hacer("burbuja", (u, v) => (1f - Mathf.Abs(R(u, v) - 0.75f) * 6f) + (1f - R(u + 0.3f, v - 0.3f) * 5f));
    }
}
