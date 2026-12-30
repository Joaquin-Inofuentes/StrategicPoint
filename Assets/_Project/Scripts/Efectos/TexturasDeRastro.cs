using System;
using UnityEngine;

namespace SP.Efectos
{
    // Texturas de sellos generadas por codigo (R8), blancas con forma en el alfa; el color lo pone el sello.
    public static class TexturasDeRastro
    {
        static readonly Texture2D[] botas = new Texture2D[2], sangre = new Texture2D[4], hierba = new Texture2D[3];
        static Texture2D monton;

        // 0: suela de tacos; 1: suela lisa con talon marcado.
        public static Texture2D Bota(int variante) => botas[variante] != null ? botas[variante] : botas[variante] = Crear("Bota" + variante, 32, 64, (u, v) =>
        {
            bool planta = Elipse(u, v, 0.5f, 0.68f, 0.36f, 0.3f), talon = Elipse(u, v, 0.5f, 0.17f, 0.3f, 0.16f);
            if (!planta && !talon) return 0f;
            if (variante == 0) return Mathf.Repeat(v * 9f + Mathf.Abs(u - 0.5f) * 2f, 1f) < 0.6f ? 1f : 0.35f;
            return talon ? 1f : 0.7f;
        });

        // 0: gota; 1: racimo; 2: salpicadura alargada; 3: arrastre.
        public static Texture2D Sangre(int variante) => sangre[variante] != null ? sangre[variante] : sangre[variante] = Crear("Sangre" + variante, 64, 64, (u, v) =>
        {
            float ruido = Mathf.PerlinNoise(u * 9f + variante * 7f, v * 9f) - 0.5f;
            switch (variante)
            {
                case 0: return Elipse(u + ruido * 0.12f, v + ruido * 0.12f, 0.5f, 0.5f, 0.3f, 0.3f) ? 1f : 0f;
                case 1:
                    return Elipse(u, v, 0.38f, 0.45f, 0.2f, 0.18f) || Elipse(u, v, 0.66f, 0.62f, 0.13f, 0.13f)
                        || Elipse(u, v, 0.64f, 0.28f, 0.07f, 0.07f) || Elipse(u, v, 0.22f, 0.74f, 0.05f, 0.05f) ? 1f : 0f;
                case 2:
                    return Elipse(u + ruido * 0.08f, v, 0.5f, 0.36f, 0.18f, 0.26f) || Elipse(u, v, 0.52f, 0.72f, 0.07f, 0.11f)
                        || Elipse(u, v, 0.5f, 0.92f, 0.035f, 0.05f) ? 1f : 0f;
                default: return Elipse(u + ruido * 0.2f, v, 0.5f, 0.5f, 0.16f, 0.46f) ? 0.55f + ruido : 0f;
            }
        });

        // Briznas aplastadas en la direccion de avance.
        public static Texture2D Hierba(int variante) => hierba[variante] != null ? hierba[variante] : hierba[variante] = Crear("Hierba" + variante, 64, 64, (u, v) =>
        {
            float columna = Mathf.Floor(u * 14f);
            float azar = Mathf.PerlinNoise(columna * 0.73f + variante * 5f, 0.31f);
            float eje = (columna + 0.5f) / 14f + (v - 0.5f) * (azar - 0.5f) * 0.45f;
            if (Mathf.Abs(u - eje) > 0.022f) return 0f;
            float centro = 0.25f + azar * 0.5f;
            return Mathf.Abs(v - centro) < 0.34f ? 0.9f : 0f;
        });

        // Puntos de laton amontonados.
        public static Texture2D Monton() => monton != null ? monton : monton = Crear("Monton", 64, 64, (u, v) =>
        {
            float r = new Vector2(u - 0.5f, v - 0.5f).magnitude * 2f;
            if (r > 1f) return 0f;
            return Mathf.PerlinNoise(u * 17f, v * 17f) > 0.35f + r * 0.3f ? 1f : 0f;
        });

        static bool Elipse(float u, float v, float cu, float cv, float ru, float rv)
        {
            float a = (u - cu) / ru, b = (v - cv) / rv;
            return a * a + b * b <= 1f;
        }

        static Texture2D Crear(string nombre, int ancho, int alto, Func<float, float, float> alfa)
        {
            var t = new Texture2D(ancho, alto, TextureFormat.RGBA32, false)
            {
                name = "SP_" + nombre,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[ancho * alto];
            for (int y = 0; y < alto; y++)
                for (int x = 0; x < ancho; x++)
                    px[y * ancho + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alfa((x + 0.5f) / ancho, (y + 0.5f) / alto)) * 255f));
            t.SetPixels32(px);
            t.Apply(false, true);
            return t;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Array.Clear(botas, 0, botas.Length);
            Array.Clear(sangre, 0, sangre.Length);
            Array.Clear(hierba, 0, hierba.Length);
            monton = null;
        }
    }
}
