using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Bolardos, rejas y vallas peatonales. E: tipo
    [FamiliaMil("bolardo_reja", "mobiliario")]
    public sealed class Familia_BolardoReja : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "bolardo");
            string cuerpo = c.Mat("m1", "acero_oscuro");
            float a = f.Ancho, h = f.Alto, z = f.Fondo;

            void Barra(Vector3 p0, Vector3 p1, float r, int lados = 6) => c.Tubo(cuerpo, new[] { p0, p1 }, r, lados);
            Vector3 V(float x, float y, float zz = 0f) => new Vector3(x, y, zz);
            void Bolardo(float x, float r)
            {
                c.Cilindro(cuerpo, V(x, 0.04f), r * 1.35f, 0.08f, default, 12);
                c.Tronco(cuerpo, V(x, h * 0.45f), r, r * 0.82f, h * 0.86f, default, 12);
                c.Toro("pintura_blanca", V(x, h * 0.76f), r * 0.87f, 0.02f, default, 12, 5);
                c.Cupula(cuerpo, V(x, h * 0.87f), r * 1.05f, h * 0.13f, default, 12);
            }

            if (tipo == "bolardo") { Bolardo(0f, a * 0.4f); c.ColisionCapsula(V(0f, h * 0.5f), a * 0.4f, h); }
            else if (tipo == "cadena")
            {
                float paso = (a - 0.24f) / 2f;
                for (int i = -1; i <= 1; i++) Bolardo(i * paso, 0.08f);
                for (int i = 0; i < 2; i++)
                {
                    float x0 = (i - 1) * paso, x1 = i * paso;
                    var p = new Vector3[7];
                    for (int k = 0; k < 7; k++) { float t = k / 6f; p[k] = V(Mathf.Lerp(x0, x1, t), h * 0.75f - Mathf.Sin(t * Mathf.PI) * h * 0.26f); }
                    c.Tubo("acero", p, 0.025f, 6);
                }
            }
            else if (tipo == "esferas")
            {
                float r = h * 0.5f;
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * (a * 0.5f - r);
                    c.Cilindro("hormigon_oscuro", V(x, h * 0.07f), r * 0.6f, h * 0.14f, default, 12);
                    c.Esfera("hormigon", V(x, h * 0.54f), Vector3.one * r * 0.92f, default, 12);
                    c.ColisionEsfera(V(x, h * 0.54f), r * 0.92f);
                }
            }
            else if (tipo == "valla")
            {
                float x = a * 0.5f - 0.05f;
                c.Tubo(cuerpo, new[] { V(-x, 0.14f), V(-x, h - 0.08f), V(-x + 0.08f, h), V(x - 0.08f, h), V(x, h - 0.08f), V(x, 0.14f) }, 0.028f, 6);
                Barra(V(-x, h * 0.84f), V(x, h * 0.84f), 0.016f);
                Barra(V(-x, h * 0.24f), V(x, h * 0.24f), 0.02f);
                for (int i = 1; i < 14; i++) { float p = -x + i * 2f * x / 14f; Barra(V(p, h * 0.24f), V(p, h * 0.84f), 0.011f, 4); }
                for (int s = -1; s <= 1; s += 2) c.Tubo(cuerpo, new[] { V(s * x * 0.82f, 0.015f, -z * 0.5f), V(s * x * 0.82f, 0.17f, -z * 0.15f), V(s * x * 0.82f, h * 0.24f), V(s * x * 0.82f, 0.17f, z * 0.15f), V(s * x * 0.82f, 0.015f, z * 0.5f) }, 0.024f, 6);
                for (int s = -1; s <= 1; s += 2) Barra(V(s * x, 0.15f), V(s * x * 0.82f, h * 0.24f), 0.024f);
            }
            else if (tipo == "lanzas")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (a * 0.5f - 0.17f);
                    c.Caja("ladrillo", V(x, h * 0.45f), V(0.34f, h * 0.9f, z), 0.02f);
                    c.Caja("piedra", V(x, h * 0.92f), V(0.42f, 0.09f, z + 0.08f), 0.02f);
                    c.Esfera("piedra", V(x, h), Vector3.one * 0.1f, default, 8);
                }
                c.Caja("piedra", V(0f, 0.12f), V(a - 0.6f, 0.24f, z * 0.7f), 0.02f);
                float l = a * 0.5f - 0.34f;
                for (int s = 0; s < 2; s++) c.Caja(cuerpo, V(0f, h * (s == 0 ? 0.34f : 0.76f)), V(l * 2f + 0.04f, 0.045f, 0.04f), 0.006f);
                for (int i = 1; i < 11; i++)
                {
                    float x = -l + i * 2f * l / 11f;
                    Barra(V(x, 0.22f), V(x, h * 0.88f), 0.014f, 4);
                    c.Tronco(cuerpo, V(x, h * 0.93f), 0.038f, 0.002f, h * 0.11f, default, 6);
                }
            }
            else if (tipo == "curva")
            {
                float R = a * 0.6f, medio = Mathf.Asin(Mathf.Min(1f, a * 0.5f / R));
                Vector3 En(float t, float y) { float an = Mathf.Lerp(-medio, medio, t); return V(Mathf.Sin(an) * R, y, Mathf.Cos(an) * R - R + z * 0.5f); }
                for (int k = 0; k < 3; k++)
                {
                    var p = new Vector3[11];
                    for (int i = 0; i < 11; i++) p[i] = En(i / 10f, h * (k == 0 ? 1f : k == 1 ? 0.68f : 0.36f));
                    c.Tubo(k == 0 ? "acero" : cuerpo, p, k == 0 ? 0.045f : 0.025f, 6);
                }
                for (int i = 0; i <= 5; i++)
                {
                    c.Cilindro(cuerpo, En(i / 5f, h * 0.5f), 0.04f, h, default, 8);
                    using (c.Detalle()) c.Cilindro("hormigon", En(i / 5f, 0.03f), 0.09f, 0.06f, default, 8);
                }
                c.ColisionCaja(V(0f, h * 0.5f), V(a, h, z));
            }
            else if (tipo == "obra")
            {
                float x = a * 0.5f - 0.04f;
                for (int s = -1; s <= 1; s += 2)
                {
                    Barra(V(s * x, 0.05f), V(s * x, h), 0.028f);
                    c.Caja("hormigon", V(s * x * 0.86f, 0.07f), V(0.2f, 0.14f, z), 0.04f);
                }
                Barra(V(-x, h), V(x, h), 0.025f); Barra(V(-x, 0.22f), V(x, 0.22f), 0.025f);
                for (int i = 1; i < 16; i++) { float p = -x + i * 2f * x / 16f; Barra(V(p, 0.22f), V(p, h), 0.008f, 3); }
                for (int i = 1; i < 5; i++) Barra(V(-x, 0.22f + i * (h - 0.22f) / 5f), V(x, 0.22f + i * (h - 0.22f) / 5f), 0.008f, 3);
                c.Caja("pintura_amarilla", V(0f, h * 0.62f, 0.035f), V(a * 0.34f, h * 0.24f, 0.02f), 0.004f);
            }
            else if (tipo == "caballete")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * a * 0.4f;
                    for (int t = -1; t <= 1; t += 2) c.Tubo("madera_oscura", new[] { V(x, 0f, t * z * 0.45f), V(x, h * 0.92f, t * 0.03f) }, 0.045f, 5);
                    c.Caja("madera_oscura", V(x, h * 0.32f), V(0.06f, 0.07f, z * 0.66f), 0.01f);
                    c.Cilindro("madera_oscura", V(x, h * 0.96f), 0.06f, 0.08f, default, 8);
                    c.Cupula("luz_roja", V(x, h * 0.99f), 0.055f, 0.07f, default, 8);
                }
                int n = 7;
                for (int i = 0; i < n; i++)
                    c.Caja(i % 2 == 0 ? "pintura_roja" : "pintura_blanca", V(-a * 0.5f + (i + 0.5f) * a / n, h * 0.82f, 0.07f), V(a / n * 1.02f, h * 0.2f, 0.06f), 0.008f);
                c.Caja("madera_oscura", V(0f, h * 0.55f, 0.13f), V(a * 0.9f, h * 0.1f, 0.05f), 0.008f);
            }
            else if (tipo == "bicis")
            {
                c.Caja("hormigon", V(0f, 0.03f), V(a, 0.06f, z), 0.012f);
                for (int i = 0; i < 4; i++)
                {
                    float x = (i - 1.5f) * a * 0.27f, m = z * 0.38f;
                    var p = new Vector3[11];
                    p[0] = V(x, 0.04f, -m); p[10] = V(x, 0.04f, m);
                    for (int k = 0; k < 9; k++) { float t = k / 8f * Mathf.PI; p[k + 1] = V(x, h - m + Mathf.Sin(t) * m, -Mathf.Cos(t) * m); }
                    c.Tubo(cuerpo, p, 0.035f, 6);
                }
                c.ColisionCaja(V(0f, h * 0.5f), V(a, h, z));
            }
            else // porton: reja con hoja arqueada
            {
                float x = a * 0.5f - 0.06f, imp = h * 0.74f;
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(cuerpo, V(s * x, imp * 0.55f), V(0.12f, imp * 1.1f, 0.12f), 0.02f);
                    c.Esfera(cuerpo, V(s * x, imp * 1.14f), Vector3.one * 0.08f, default, 8);
                    c.ColisionCaja(V(s * x, imp * 0.55f), V(0.14f, imp * 1.1f, 0.14f));
                }
                var arco = new Vector3[13];
                for (int k = 0; k < 13; k++) { float t = k / 12f * Mathf.PI; arco[k] = V(-Mathf.Cos(t) * x, imp + Mathf.Sin(t) * (h - imp)); }
                c.Tubo(cuerpo, arco, 0.045f, 6);
                Barra(V(-x, 0.14f), V(x, 0.14f), 0.028f); Barra(V(-x, imp * 0.5f), V(x, imp * 0.5f), 0.022f); Barra(V(-x, imp), V(x, imp), 0.022f);
                for (int i = 1; i < 10; i++)
                {
                    float p = -x + i * 2f * x / 10f;
                    Barra(V(p, 0.04f), V(p, imp + Mathf.Sin(Mathf.Acos(-p / x)) * (h - imp)), 0.015f, 4);
                }
                c.Toro(cuerpo, V(0f, imp * 0.73f), imp * 0.15f, 0.02f, new Vector3(90f, 0f, 0f), 14, 5);
                c.ColisionCaja(V(0f, imp * 0.5f), V(a, imp, 0.1f));
            }
        }
    }
}
