using System;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Machetes, sables y espadas. E: hoja(machete|sable|gladio|katana|cimitarra|mandoble|estoque|kukri|flamigera),
    // guarda(ninguna|arco|disco|cruz|alas|cazoleta|cuernos|media_luna), mano(una|dos), pomo(taco|esfera|rueda|gancho|tapa|trebol).
    [FamiliaMil("espadas_y_machetes", "cuerpo_a_cuerpo")]
    public sealed class Familia_EspadasYMachetes : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 0.7f), a = f.Num("ancho", 0.06f);
            float m = f.Texto("mano", "una") == "dos" ? 0.30f : 0.15f;
            string hoja = f.Texto("hoja", "machete");
            float z0 = 0.015f, punta = 0f;
            switch (hoja)
            {
                case "machete":
                    Hoja(c, z0, l, 12, t => t < 0.8f ? a * 0.22f + a * 0.15f * t : a * 0.34f - a * 0.55f * Mathf.Pow((t - 0.8f) / 0.2f, 2f),
                        t => t < 0.82f ? -a * 0.3f - a * 0.95f * Mathf.Pow(t / 0.82f, 2f) : -a * 1.25f + a * 1.04f * (t - 0.82f) / 0.18f, false);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, -a * 0.1f, z0 + l * 0.86f), 0.012f, 0.014f, Eje.X, 10);
                    break;
                case "sable":
                    Hoja(c, z0, l, 14, t => a * 0.5f * (1f - 0.35f * t) + l * 0.16f * t * t, t => -a * 0.5f * (1f - 0.35f * t) + l * 0.16f * t * t + (t > 0.85f ? a * 0.65f * (t - 0.85f) / 0.15f : 0f), false);
                    punta = l * 0.16f;
                    break;
                case "gladio":
                    Hoja(c, z0, l, 14, t => Gladio(t) * a, t => -Gladio(t) * a, true);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z0 + l * 0.4f), new Vector3(0.017f, 0.010f, l * 0.75f));
                    break;
                case "katana":
                    Hoja(c, z0 + 0.03f, l, 14, t => a * 0.5f + l * 0.09f * t * t - (t > 0.92f ? a * 0.55f * (t - 0.92f) / 0.08f : 0f), t => -a * 0.5f + l * 0.09f * t * t + (t > 0.92f ? a * 0.45f * (t - 0.92f) / 0.08f : 0f), false);
                    c.Caja(Mat.Laton, new Vector3(0f, 0f, z0 + 0.025f), new Vector3(0.022f, a * 1.1f, 0.03f), 0.003f);
                    punta = l * 0.09f;
                    break;
                case "cimitarra":
                    Hoja(c, z0, l, 16, t => a * 0.3f + l * 0.14f * t * t + (t > 0.68f ? a * 0.55f * Mathf.Sin((t - 0.68f) / 0.32f * Mathf.PI * 0.6f) : 0f),
                        t => -a * 0.4f - a * 1.0f * Mathf.Pow(t, 3f) + l * 0.14f * t * t + (t > 0.8f ? (a * 2.0f + 0f) * Mathf.Pow((t - 0.8f) / 0.2f, 2f) : 0f), false);
                    punta = l * 0.18f;
                    break;
                case "mandoble":
                    Hoja(c, z0, l, 12, t => a * 0.5f * (t < 0.85f ? 1f - 0.15f * t : 0.87f * (1f - (t - 0.85f) / 0.15f)), t => -a * 0.5f * (t < 0.85f ? 1f - 0.15f * t : 0.87f * (1f - (t - 0.85f) / 0.15f)), true);
                    c.Caja(Mat.Negro, new Vector3(0f, 0f, z0 + l * 0.07f), new Vector3(0.022f, a * 1.02f, l * 0.13f), 0.004f);
                    c.Simetrico(s => c.Perfil(Mat.Metal, new[] { new Vector2(z0 + l * 0.14f, s * a * 0.3f), new Vector2(z0 + l * 0.22f, s * a * 0.4f), new Vector2(z0 + l * 0.17f, s * (a * 0.5f + 0.075f)) }, 0.012f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z0 + l * 0.45f), new Vector3(0.017f, a * 0.14f, l * 0.55f));
                    break;
                case "estoque":
                    c.Revolucion(Mat.Acero, Vector3.zero, Eje.Z, 4, new Vector2(a * 0.5f, z0), new Vector2(a * 0.33f, z0 + l * 0.75f), new Vector2(0f, z0 + l));
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0f, z0 + 0.06f), a * 0.55f, 0.12f, Eje.Z, 8);
                    break;
                case "kukri":
                    Hoja(c, z0, l, 14, t => a * 0.3f + l * (0.20f * Mathf.Sin(t * Mathf.PI * 0.75f)) - l * 0.20f * t * t,
                        t => -a * 0.25f + l * 0.05f * Mathf.Sin(t * Mathf.PI) - a * 1.1f * Mathf.Sin(Mathf.Clamp01((t - 0.25f) / 0.75f) * Mathf.PI * 0.55f) - l * 0.20f * t * t + (t > 0.9f ? a * 0.9f * (t - 0.9f) / 0.1f : 0f), false);
                    punta = -l * 0.2f;
                    break;
                default: // flamigera
                    Hoja(c, z0, l, 24, t => a * 0.5f * Fin(t) + a * 0.42f * Mathf.Sin(t * Mathf.PI * 8f) * Fin(t), t => -a * 0.5f * Fin(t) + a * 0.42f * Mathf.Sin(t * Mathf.PI * 8f) * Fin(t), true);
                    break;
            }
            Guarda(c, f.Texto("guarda", "ninguna"), a, m);
            // mango
            if (hoja == "machete" || hoja == "kukri")
            {
                c.Perfil(Mat.Acento, new[] { new Vector2(z0, a * 0.28f), new Vector2(-m * 0.6f, 0.020f), new Vector2(-m, 0.016f), new Vector2(-m - 0.01f, -0.050f), new Vector2(-m * 0.75f, -0.026f), new Vector2(z0, -0.028f) }, 0.034f, 0f, 0.86f);
                c.Repetir(3, i => c.Cilindro(Mat.Laton, new Vector3(0f, -0.004f, -m * (0.15f + i * 0.28f)), 0.007f, 0.037f, Eje.X, 8));
            }
            else
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 10, new Vector2(0.018f, -m), new Vector2(0.022f, -m * 0.5f), new Vector2(0.019f, 0f));
                int vueltas = m > 0.2f ? 8 : 4;
                c.Repetir(vueltas, i => c.Anillo(Mat.Negro, new Vector3(0f, 0f, -m * (i + 0.7f) / (vueltas + 0.4f)), 0.021f, 0.008f, Eje.Z, 10, 4));
            }
            switch (f.Texto("pomo", "taco"))
            {
                case "taco": c.Caja(Mat.MetalOscuro, new Vector3(0f, -0.006f, -m - 0.012f), new Vector3(0.038f, 0.050f, 0.026f), 0.008f); break;
                case "esfera": c.Esfera(Mat.Laton, new Vector3(0f, 0f, -m - 0.028f), 0.036f, 10, 6); break;
                case "rueda":
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0f, -m - 0.045f), 0.050f, 0.024f, Eje.X, 14);
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0f, -m - 0.045f), 0.022f, 0.032f, Eje.X, 10);
                    break;
                case "gancho": c.Cable(Mat.MetalOscuro, 0.012f, 8, new Vector3(0f, 0f, -m), new Vector3(0f, -0.012f, -m - 0.040f), new Vector3(0f, -0.058f, -m - 0.045f), new Vector3(0f, -0.072f, -m - 0.012f)); break;
                case "tapa": c.Cilindro(Mat.Laton, new Vector3(0f, 0f, -m - 0.012f), 0.024f, 0.028f, Eje.Z, 10); break;
                case "trebol":
                    c.Esfera(Mat.Laton, new Vector3(0f, 0f, -m - 0.054f), 0.022f, 8, 5);
                    c.Simetrico(s => c.Esfera(Mat.Laton, new Vector3(0f, s * 0.028f, -m - 0.024f), 0.022f, 8, 5));
                    break;
            }
            c.Boca(new Vector3(0f, punta, z0 + l));
        }

        static float Fin(float t) => t < 0.8f ? 1f - 0.2f * t : 0.84f * (1f - (t - 0.8f) / 0.2f);
        static float Gladio(float t) => t < 0.3f ? 0.5f - 0.17f * Mathf.Sin(t / 0.3f * Mathf.PI * 0.5f) : t < 0.75f ? 0.33f + 0.25f * Mathf.Sin((t - 0.3f) / 0.45f * Mathf.PI * 0.5f) : 0.58f * (1f - (t - 0.75f) / 0.25f);

        static void Guarda(ConstructorDePieza c, string g, float a, float m)
        {
            switch (g)
            {
                case "arco":
                    c.Caja(Mat.Laton, Vector3.zero, new Vector3(0.036f, a + 0.030f, 0.020f), 0.006f);
                    c.Cable(Mat.Laton, 0.009f, 8, new Vector3(0f, -a * 0.5f, 0f), new Vector3(0f, -0.075f, -0.020f), new Vector3(0f, -0.082f, -m * 0.6f), new Vector3(0f, -0.055f, -m * 0.92f), new Vector3(0f, -0.010f, -m - 0.008f));
                    c.Cable(Mat.Laton, 0.009f, 8, new Vector3(0f, a * 0.5f, 0f), new Vector3(0f, a * 0.5f + 0.030f, 0.030f));
                    break;
                case "disco":
                    c.Cilindro(Mat.MetalOscuro, Vector3.zero, a * 1.15f, 0.014f, Eje.Z, 14);
                    c.Anillo(Mat.Laton, Vector3.zero, a * 1.15f, 0.016f, Eje.Z, 16, 5);
                    break;
                case "cruz":
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, -0.155f, 0f), new Vector3(0f, 0.155f, 0f), 0.014f, 8);
                    c.Simetrico(s => c.Esfera(Mat.Laton, new Vector3(0f, s * 0.160f, 0f), 0.022f, 8, 5));
                    c.Caja(Mat.MetalOscuro, Vector3.zero, new Vector3(0.040f, a * 1.2f, 0.034f), 0.008f);
                    break;
                case "alas":
                    c.Perfil(Mat.Laton, new[] { new Vector2(-0.016f, 0f), new Vector2(0.004f, a * 0.9f + 0.025f), new Vector2(0.040f, a * 0.9f + 0.040f), new Vector2(0.020f, a * 0.4f), new Vector2(0.022f, -a * 0.4f), new Vector2(0.040f, -a * 0.9f - 0.040f), new Vector2(0.004f, -a * 0.9f - 0.025f) }, 0.030f);
                    break;
                case "cazoleta":
                    c.Revolucion(Mat.Metal, Vector3.zero, Eje.Z, 16, new Vector2(0.012f, 0.050f), new Vector2(0.052f, 0.036f), new Vector2(0.078f, -0.005f), new Vector2(0.070f, -0.008f), new Vector2(0.048f, 0.025f), new Vector2(0.012f, 0.038f));
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, -0.135f, -0.005f), new Vector3(0f, 0.135f, -0.005f), 0.0085f, 8);
                    c.Cable(Mat.MetalOscuro, 0.008f, 6, new Vector3(0f, -0.070f, 0f), new Vector3(0f, -0.078f, -m * 0.55f), new Vector3(0f, -0.010f, -m - 0.01f));
                    break;
                case "cuernos":
                    c.Caja(Mat.Laton, Vector3.zero, new Vector3(0.042f, a * 1.3f, 0.030f), 0.008f);
                    c.Simetrico(s => c.Cable(Mat.Laton, 0.010f, 8, new Vector3(0f, s * a * 0.55f, 0f), new Vector3(0f, s * (a * 0.5f + 0.038f), 0.022f), new Vector3(0f, s * (a * 0.5f + 0.040f), 0.065f)));
                    break;
                case "media_luna":
                    c.Perfil(Mat.MetalOscuro, new[] { new Vector2(0.040f, a * 0.5f + 0.055f), new Vector2(-0.006f, a * 0.5f + 0.030f), new Vector2(-0.022f, 0f), new Vector2(-0.006f, -a * 0.5f - 0.030f), new Vector2(0.040f, -a * 0.5f - 0.055f), new Vector2(0.018f, -a * 0.4f), new Vector2(0.015f, a * 0.4f) }, 0.028f);
                    break;
            }
        }

        static void Hoja(ConstructorDePieza c, float z0, float l, int n, Func<float, float> top, Func<float, float> bot, bool doble)
        {
            Func<float, float> medio = t => bot(t) + (top(t) - bot(t)) * (doble ? 0.28f : 0.45f);
            Func<float, float> alto = t => bot(t) + (top(t) - bot(t)) * (doble ? 0.72f : 1f);
            Franja(c, Mat.Metal, z0, l, n, alto, medio, 0.014f);
            Franja(c, Mat.Acero, z0, l, n, medio, bot, 0.008f);
            if (doble) Franja(c, Mat.Acero, z0, l, n, top, alto, 0.008f);
        }

        static void Franja(ConstructorDePieza c, Mat mat, float z0, float l, int n, Func<float, float> sup, Func<float, float> inf, float grosor)
        {
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n, u = (i + 1) / (float)n;
                c.Perfil(mat, new[] { new Vector2(z0 + l * t, inf(t)), new Vector2(z0 + l * u, inf(u)), new Vector2(z0 + l * u, sup(u)), new Vector2(z0 + l * t, sup(t)) }, grosor);
            }
        }
    }
}
