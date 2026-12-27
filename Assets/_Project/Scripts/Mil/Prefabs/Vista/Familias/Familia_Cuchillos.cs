using System;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cuchillos y bayonetas. E: hoja(combate|tanto|bowie|daga|garra|cuchilla|bayoneta|pincho|sierra), guarda(corta|disco|ese|cruz|ninguna|canon|nudillos|gancho),
    // mango(anillado|cordon|madera|huso|anatomico|placas|tubo|liso), pomo(plano|laton|esfera|argolla|punta|brujula|ninguno).
    [FamiliaMil("cuchillos", "cuerpo_a_cuerpo")]
    public sealed class Familia_Cuchillos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 0.18f), a = f.Num("ancho", 0.036f), m = f.Num("mango", 0.12f);
            string hoja = f.Texto("hoja", "combate");
            float z0 = 0.008f;
            switch (hoja)
            {
                case "combate":
                    Hoja(c, z0, l, 10, t => t < 0.72f ? a * 0.5f : a * 0.5f * (1f - (t - 0.72f) / 0.28f * 0.8f), t => t < 0.62f ? -a * 0.5f : -a * 0.5f + a * 0.9f * Mathf.Pow((t - 0.62f) / 0.38f, 1.6f), false);
                    c.Caja(Mat.Negro, new Vector3(0f, a * 0.14f, z0 + l * 0.36f), new Vector3(0.0125f, a * 0.14f, l * 0.55f));
                    break;
                case "tanto":
                    Hoja(c, z0, l, 10, t => a * 0.5f, t => t < 0.78f ? -a * 0.5f : -a * 0.5f + a * (t - 0.78f) / 0.22f, false);
                    c.Caja(Mat.Laton, new Vector3(0f, 0f, z0 + 0.012f), new Vector3(0.016f, a * 1.05f, 0.022f), 0.003f);
                    break;
                case "bowie":
                    Hoja(c, z0, l, 14, t => t < 0.6f ? a * 0.45f : t < 0.85f ? a * (0.45f - 0.3f * Mathf.Sin((t - 0.6f) / 0.25f * Mathf.PI * 0.5f)) : a * (0.15f + 0.45f * (t - 0.85f) / 0.15f),
                        t => t < 0.7f ? -a * (0.5f + 0.25f * t) : -a * 0.675f + a * 1.27f * Mathf.Pow((t - 0.7f) / 0.3f, 1.7f), false);
                    break;
                case "daga":
                    Hoja(c, z0, l, 10, t => a * 0.5f * (1f - t * t * t), t => -a * 0.5f * (1f - t * t * t), true);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z0 + l * 0.4f), new Vector3(0.0135f, 0.005f, l * 0.75f));
                    break;
                case "garra":
                    Hoja(c, z0, l, 14, t => a * 0.5f - l * 0.70f * t * t, t => -a * 0.6f - l * 0.62f * t * t * (1f - 0.15f * t) - a * 0.2f * Mathf.Sin(t * Mathf.PI), false);
                    break;
                case "cuchilla":
                    c.Perfil(Mat.Metal, new[] { new Vector2(z0, 0.015f), new Vector2(z0 + l * 0.16f, a * 0.45f), new Vector2(z0 + l, a * 0.45f), new Vector2(z0 + l, -a * 0.35f), new Vector2(z0, -a * 0.35f) }, 0.010f);
                    c.Perfil(Mat.Acero, new[] { new Vector2(z0 + l * 0.04f, -a * 0.35f), new Vector2(z0 + l, -a * 0.35f), new Vector2(z0 + l * 0.98f, -a * 0.68f), new Vector2(z0 + l * 0.08f, -a * 0.68f) }, 0.005f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, 0.008f), new Vector3(0.022f, a * 0.55f, 0.026f), 0.004f);
                    c.Anillo(Mat.MetalOscuro, new Vector3(0f, a * 0.22f, z0 + l * 0.86f), 0.012f, 0.006f, Eje.X, 12, 5);
                    break;
                case "bayoneta":
                    Hoja(c, z0 + 0.02f, l, 8, t => t < 0.85f ? a * 0.5f : a * 0.5f * (1f - (t - 0.85f) / 0.15f), t => t < 0.75f ? -a * 0.5f : -a * 0.5f + a * 0.55f * (t - 0.75f) / 0.25f, false);
                    c.Caja(Mat.Negro, new Vector3(0f, 0.003f, z0 + l * 0.45f), new Vector3(0.0125f, a * 0.22f, l * 0.7f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z0 + 0.01f), new Vector3(0.022f, a * 1.1f, 0.025f), 0.004f);
                    break;
                case "pincho":
                    c.Revolucion(Mat.Acero, Vector3.zero, Eje.Z, 4, new Vector2(a * 0.42f, z0), new Vector2(a * 0.30f, z0 + l * 0.6f), new Vector2(0f, z0 + l));
                    c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Z, 8, new Vector2(a * 0.55f, z0), new Vector2(a * 0.42f, z0 + 0.03f));
                    break;
                default: // sierra
                    Hoja(c, z0, l, 10, t => t < 0.8f ? a * 0.45f : a * (0.45f - 0.3f * (t - 0.8f) / 0.2f), t => t < 0.65f ? -a * 0.55f : -a * 0.55f + a * 0.7f * Mathf.Pow((t - 0.65f) / 0.35f, 1.5f), false);
                    c.Repetir(7, i =>
                    {
                        float z = z0 + l * (0.08f + i * 0.095f);
                        c.Perfil(Mat.Acero, new[] { new Vector2(z, a * 0.4f), new Vector2(z + l * 0.075f, a * 0.4f), new Vector2(z, a * 0.90f) }, 0.009f);
                    });
                    break;
            }
            Guarda(c, f.Texto("guarda", "corta"), a, m);
            Mango(c, f.Texto("mango", "anillado"), m);
            Pomo(c, f.Texto("pomo", "plano"), m);
            c.Boca(new Vector3(0f, hoja == "garra" ? -l * 0.6f : 0f, z0 + l));
        }

        // Hoja entre los bordes top(t) y bot(t): lomo grueso (metal) y filo fino (acero). doble = dos filos.
        static void Hoja(ConstructorDePieza c, float z0, float l, int n, Func<float, float> top, Func<float, float> bot, bool doble)
        {
            Func<float, float> medio = t => bot(t) + (top(t) - bot(t)) * (doble ? 0.28f : 0.42f);
            Func<float, float> alto = t => bot(t) + (top(t) - bot(t)) * (doble ? 0.72f : 1f);
            Franja(c, Mat.Metal, z0, l, n, alto, medio, 0.011f);
            Franja(c, Mat.Acero, z0, l, n, medio, bot, 0.006f);
            if (doble) Franja(c, Mat.Acero, z0, l, n, top, alto, 0.006f);
        }

        static void Franja(ConstructorDePieza c, Mat mat, float z0, float l, int n, Func<float, float> sup, Func<float, float> inf, float grosor)
        {
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n, u = (i + 1) / (float)n;
                c.Perfil(mat, new[] { new Vector2(z0 + l * t, inf(t)), new Vector2(z0 + l * u, inf(u)), new Vector2(z0 + l * u, sup(u)), new Vector2(z0 + l * t, sup(t)) }, grosor);
            }
        }

        static void Guarda(ConstructorDePieza c, string g, float a, float m)
        {
            switch (g)
            {
                case "corta":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, 0f), new Vector3(0.028f, a + 0.040f, 0.016f), 0.005f);
                    break;
                case "disco":
                    c.Cilindro(Mat.MetalOscuro, Vector3.zero, a * 0.66f, 0.010f, Eje.Z, 12);
                    break;
                case "ese":
                    c.Cable(Mat.Laton, 0.0085f, 8, new Vector3(0f, a * 0.5f + 0.030f, 0.026f), new Vector3(0f, a * 0.5f + 0.022f, 0.002f), new Vector3(0f, 0f, 0f), new Vector3(0f, -a * 0.6f - 0.022f, -0.002f), new Vector3(0f, -a * 0.6f - 0.030f, -0.026f));
                    break;
                case "cruz":
                    c.Barra(Mat.Laton, new Vector3(0f, -0.058f, 0f), new Vector3(0f, 0.058f, 0f), 0.0085f, 8);
                    c.Simetrico(s => c.Esfera(Mat.Laton, new Vector3(0f, s * 0.060f, 0f), 0.012f, 8, 5));
                    break;
                case "canon":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.022f, 0.004f), new Vector3(0.018f, 0.064f, 0.016f), 0.004f);
                    c.Tubo(Mat.MetalOscuro, new Vector3(0f, 0.070f, 0.004f), 0.024f, 0.015f, 0.022f, Eje.Z, 14);
                    break;
                case "nudillos":
                    c.Caja(Mat.MetalOscuro, Vector3.zero, new Vector3(0.026f, a + 0.030f, 0.014f), 0.004f);
                    c.Cable(Mat.Laton, 0.008f, 8, new Vector3(0f, -0.018f, 0f), new Vector3(0f, -0.058f, -0.012f), new Vector3(0f, -0.058f, -m + 0.015f), new Vector3(0f, -0.010f, -m - 0.008f));
                    c.Repetir(4, i => c.Cono(Mat.Laton, new Vector3(0f, -0.074f, -0.022f - i * (m - 0.04f) / 3f), 0f, 0.009f, 0.022f, Eje.Y, 6));
                    break;
                case "gancho":
                    c.Caja(Mat.MetalOscuro, Vector3.zero, new Vector3(0.024f, a * 1.1f, 0.014f), 0.004f);
                    c.Cable(Mat.MetalOscuro, 0.006f, 6, new Vector3(0f, -a * 0.5f, 0f), new Vector3(0f, -a * 0.5f - 0.026f, 0.006f), new Vector3(0f, -a * 0.5f - 0.026f, 0.030f));
                    break;
            }
        }

        static void Mango(ConstructorDePieza c, string mango, float m)
        {
            float r = 0.018f;
            switch (mango)
            {
                case "anillado":
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 10, new Vector2(r * 0.9f, -m), new Vector2(r * 1.1f, -m * 0.5f), new Vector2(r * 0.95f, 0f));
                    c.Repetir(5, i => c.Anillo(Mat.Negro, new Vector3(0f, 0f, -m * (0.14f + i * 0.18f)), r * 1.04f, 0.006f, Eje.Z, 10, 4));
                    break;
                case "cordon":
                    c.Caja(Mat.Negro, new Vector3(0f, 0f, -m * 0.5f), new Vector3(0.022f, 0.032f, m), 0.006f);
                    c.Repetir(6, i => c.Caja(Mat.Acento, new Vector3(0f, 0f, -m * (0.09f + i * 0.165f)), new Vector3(0.028f, 0.038f, m * 0.09f), 0.004f));
                    break;
                case "madera":
                    c.Perfil(Mat.Acento, new[] { new Vector2(0f, 0.019f), new Vector2(-m * 0.55f, 0.022f), new Vector2(-m, 0.017f), new Vector2(-m, -0.030f), new Vector2(-m * 0.8f, -0.022f), new Vector2(0f, -0.019f) }, 0.030f, 0f, 0.86f);
                    c.Repetir(3, i => c.Cilindro(Mat.Laton, new Vector3(0f, 0f, -m * (0.22f + i * 0.28f)), 0.0055f, 0.033f, Eje.X, 8));
                    break;
                case "huso":
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 12, new Vector2(r * 0.65f, -m), new Vector2(r * 1.25f, -m * 0.55f), new Vector2(r * 0.7f, -m * 0.08f), new Vector2(r * 0.95f, 0f));
                    break;
                case "anatomico":
                    c.Perfil(Mat.Acento, new[] { new Vector2(0f, 0.018f), new Vector2(-m * 0.3f, 0.012f), new Vector2(-m * 0.8f, 0.030f), new Vector2(-m * 1.05f, 0.030f), new Vector2(-m, -0.016f), new Vector2(-m * 0.8f, -0.012f), new Vector2(-m * 0.67f, -0.022f), new Vector2(-m * 0.52f, -0.012f), new Vector2(-m * 0.38f, -0.022f), new Vector2(-m * 0.22f, -0.012f), new Vector2(0f, -0.022f) }, 0.028f);
                    c.Repetir(3, i => c.Cilindro(Mat.Acero, new Vector3(0f, 0.004f, -m * (0.2f + i * 0.28f)), 0.005f, 0.031f, Eje.X, 8));
                    break;
                case "placas":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, -m * 0.5f), new Vector3(0.012f, 0.040f, m), 0.003f);
                    c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.010f, 0f, -m * 0.5f), new Vector3(0.010f, 0.034f, m * 0.9f), 0.004f));
                    c.Repetir(3, i => c.Cilindro(Mat.Laton, new Vector3(0f, 0f, -m * (0.2f + i * 0.3f)), 0.006f, 0.034f, Eje.X, 8));
                    break;
                case "tubo":
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, -m * 0.5f), r * 1.15f, m, Eje.Z, 12);
                    c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, -m * (0.2f + i * 0.3f)), r * 1.2f, 0.007f, Eje.Z, 12, 4));
                    break;
                default: // liso
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, -m * 0.5f), r * 0.85f, m, Eje.Z, 8);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, -0.02f), r, 0.03f, Eje.Z, 8);
                    break;
            }
        }

        static void Pomo(ConstructorDePieza c, string pomo, float m)
        {
            float z = -m;
            switch (pomo)
            {
                case "plano":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z - 0.008f), new Vector3(0.030f, 0.046f, 0.018f), 0.005f);
                    break;
                case "laton":
                    c.Perfil(Mat.Laton, new[] { new Vector2(z, 0.019f), new Vector2(z - 0.018f, 0.022f), new Vector2(z - 0.034f, -0.006f), new Vector2(z - 0.022f, -0.034f), new Vector2(z, -0.030f) }, 0.032f, 0f, 0.82f);
                    break;
                case "esfera":
                    c.Esfera(Mat.Laton, new Vector3(0f, 0f, z - 0.018f), 0.024f, 10, 6);
                    break;
                case "argolla":
                    c.Anillo(Mat.MetalOscuro, new Vector3(0f, -0.004f, z - 0.030f), 0.028f, 0.012f, Eje.X, 16, 6);
                    break;
                case "punta":
                    c.Cono(Mat.MetalOscuro, new Vector3(0f, 0f, z - 0.022f), 0f, 0.020f, 0.044f, Eje.Z, 8);
                    break;
                case "brujula":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, z - 0.015f), 0.026f, 0.030f, Eje.Z, 14);
                    c.Cupula(Mat.Vidrio, new Vector3(0f, 0.020f, z - 0.015f), 0.012f, 0.012f, 10, 3);
                    break;
            }
        }
    }
}
