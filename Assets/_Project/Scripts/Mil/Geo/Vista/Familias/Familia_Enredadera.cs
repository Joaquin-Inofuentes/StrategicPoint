using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Enredaderas sobre soportes. E: soporte (pergola|arco|enrejado|muro|poste|obelisco|tunel|valla|alero|columnas), flor (0/1)
    [FamiliaMil("enredadera", "vegetacion")]
    public sealed class Familia_Enredadera : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string s = f.S("soporte", "pergola"), sop = c.Mat("m1", "madera"), flor = c.Mat("m2", "pintura_roja");
            bool conFlor = f.B("flor");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            int clave = 10;

            // Mata de hojas dentro de un elipsoide: muchas hojitas en una sola pieza.
            void Mata(Vector3 p, Vector3 r, int n)
            {
                var az = c.Azar(clave++);
                var hojas = new Forma { DosCaras = true, Curva = true };
                var flores = new Forma { DosCaras = true, Curva = true };
                if (lod == 1) n = (n + 1) / 2;
                if (lod == 2) n = Math.Max(3, n / 5);
                float esc = lod == 0 ? 1f : lod == 1 ? 1.35f : 2f;
                for (int i = 0; i < n; i++)
                {
                    var u = new Vector3(az.Azar(-1f, 1f), az.Azar(-1f, 1f), az.Azar(-1f, 1f));
                    if (u.sqrMagnitude > 1f) u = u.normalized;
                    var q = G.Euler(new Vector3(az.Azar(-60f, 60f), az.Azar(0f, 360f), az.Azar(-40f, 40f)));
                    bool esFlor = conFlor && i % 6 == 0;
                    Diamante(esFlor ? flores : hojas, p + Vector3.Scale(u, r), q, (esFlor ? 0.07f : az.Azar(0.17f, 0.27f)) * esc);
                }
                c.Pieza(hojas, "hoja");
                if (flores.T.Count > 0) c.Pieza(flores, flor);
            }
            void Tallo(params Vector3[] p) => c.Tubo("corteza", p, 0.035f, 5, 0.012f);
            void Poste(float x, float z, float alto, float r = 0.07f)
            {
                c.Cilindro(sop, new Vector3(x, alto * 0.5f, z), r, alto, default, 8);
                c.ColisionCapsula(new Vector3(x, alto * 0.5f, z), r, alto);
            }
            // Tallo en espiral alrededor de un poste.
            void Espiral(float x, float z, float alto, float r, float vueltas)
            {
                var p = new Vector3[14];
                for (int i = 0; i < p.Length; i++)
                {
                    float t = i / 13f;
                    var v = G.Eje(Vector3.up, t * 360f * vueltas + x * 90f) * Vector3.forward;
                    p[i] = new Vector3(x, t * alto, z) + v * r;
                }
                Tallo(p);
            }

            if (s == "pergola")
            {
                float x = w * 0.5f - 0.12f, z = d * 0.5f - 0.15f;
                foreach (float sx in new[] { -x, x }) foreach (float sz in new[] { -z, z }) c.Cilindro(sop, new Vector3(sx, h * 0.5f, sz), 0.08f, h, default, 8);
                c.ColisionCapsula(new Vector3(-x, h * 0.5f, 0f), 0.1f, h); c.ColisionCapsula(new Vector3(x, h * 0.5f, 0f), 0.1f, h);
                foreach (float sz in new[] { -z, z }) c.Caja(sop, new Vector3(0f, h, sz), new Vector3(w, 0.14f, 0.1f));
                for (int i = 0; i < 7; i++) c.Caja(sop, new Vector3(Mathf.Lerp(-x, x, i / 6f), h + 0.11f, 0f), new Vector3(0.07f, 0.09f, d));
                for (int i = 0; i < 9; i++) Mata(new Vector3((i % 3 - 1) * x * 0.75f, h + 0.18f, (i / 3 - 1) * z * 0.8f), new Vector3(w * 0.19f, 0.14f, d * 0.19f), 20);
                Espiral(-x, -z, h, 0.11f, 2f); Espiral(x, z, h, 0.11f, 2f);
                Mata(new Vector3(-x, h * 0.55f, -z), new Vector3(0.22f, h * 0.45f, 0.22f), 36);
                Mata(new Vector3(x, h * 0.65f, z), new Vector3(0.2f, h * 0.35f, 0.2f), 28);
            }
            else if (s == "arco" || s == "tunel")
            {
                int n = s == "arco" ? 2 : 5;
                float rx = w * 0.5f - 0.2f, hr = h - 0.25f, muro = hr - Mathf.Min(rx, hr * 0.45f);
                for (int i = 0; i < n; i++)
                {
                    float z = Mathf.Lerp(-d * 0.5f + 0.15f, d * 0.5f - 0.15f, i / (float)(n - 1));
                    var p = new Vector3[13];
                    p[0] = new Vector3(-rx, 0f, z); p[12] = new Vector3(rx, 0f, z);
                    for (int k = 1; k < 12; k++) { double g = Math.PI * (k - 1) / 10.0; p[k] = new Vector3(-(float)Math.Cos(g) * rx, muro + (float)Math.Sin(g) * (hr - muro), z); }
                    c.Tubo(sop, p, 0.05f, 6);
                }
                foreach (var t in new[] { new Vector2(-rx, muro * 0.5f), new Vector2(-rx, muro), new Vector2(rx, muro * 0.5f), new Vector2(rx, muro), new Vector2(0f, hr), new Vector2(-rx * 0.7f, muro + (hr - muro) * 0.71f), new Vector2(rx * 0.7f, muro + (hr - muro) * 0.71f) })
                    c.Caja(sop, new Vector3(t.x, t.y, 0f), new Vector3(0.05f, 0.05f, d - 0.25f), 0.01f);
                c.ColisionCaja(new Vector3(-rx, muro * 0.5f, 0f), new Vector3(0.2f, muro, d)); c.ColisionCaja(new Vector3(rx, muro * 0.5f, 0f), new Vector3(0.2f, muro, d));
                int tramos = s == "arco" ? 2 : 3;
                for (int i = 0; i < tramos; i++)
                {
                    float z = tramos == 2 ? (i - 0.5f) * d * 0.45f : (i - 1f) * d * 0.32f;
                    float lado = i % 2 == 0 ? -1f : 1f;
                    Mata(new Vector3(lado * rx, muro * 0.45f, z), new Vector3(0.22f, muro * 0.5f, d * 0.2f), 28);
                    Mata(new Vector3(lado * rx * 0.7f, muro + (hr - muro) * 0.75f, z), new Vector3(rx * 0.38f, 0.22f, d * 0.2f), 28);
                    Mata(new Vector3(-lado * rx * 0.2f, hr + 0.04f, z), new Vector3(rx * 0.45f, 0.18f, d * 0.18f), 16);
                    Tallo(new Vector3(lado * (rx + 0.08f), 0f, z), new Vector3(lado * (rx + 0.05f), muro, z + 0.1f), new Vector3(lado * rx * 0.7f, muro + (hr - muro) * 0.75f, z), new Vector3(0f, hr + 0.04f, z - 0.1f));
                }
            }
            else if (s == "enrejado")
            {
                float x = w * 0.5f - 0.06f;
                Poste(-x, 0f, h, 0.06f); Poste(x, 0f, h, 0.06f);
                for (int i = 0; i < 5; i++) c.Caja(sop, new Vector3(0f, h * (0.18f + i * 0.2f), 0f), new Vector3(w, 0.05f, 0.04f), 0.01f);
                for (int i = 1; i < 6; i++) c.Caja(sop, new Vector3(Mathf.Lerp(-x, x, i / 6f), h * 0.55f, 0.02f), new Vector3(0.035f, h * 0.82f, 0.03f), 0.008f);
                c.Caja(sop, new Vector3(0f, 0.12f, 0f), new Vector3(w * 0.9f, 0.24f, d), 0.05f);
                for (int i = 0; i < 4; i++)
                {
                    float px = Mathf.Lerp(-x, x, (i + 0.5f) / 4f), alto = h * (i % 2 == 0 ? 0.85f : 0.62f);
                    Tallo(new Vector3(px, 0.2f, 0.05f), new Vector3(px + 0.15f, alto * 0.45f, 0.06f), new Vector3(px - 0.1f, alto, 0.05f));
                    Mata(new Vector3(px, alto * 0.55f, 0.07f), new Vector3(w * 0.14f, alto * 0.42f, 0.1f), 40);
                }
            }
            else if (s == "muro")
            {
                float m = d * 0.5f;
                c.Caja(sop, new Vector3(-w * 0.2f, h * 0.5f, 0f), new Vector3(w * 0.6f, h, m), 0.05f);
                c.Caja(sop, new Vector3(w * 0.2f, h * 0.36f, 0f), new Vector3(w * 0.22f, h * 0.72f, m), 0.05f);
                c.Caja(sop, new Vector3(w * 0.4f, h * 0.22f, 0f), new Vector3(w * 0.2f, h * 0.44f, m), 0.05f);
                c.ColisionCaja(new Vector3(-w * 0.2f, h * 0.5f, 0f), new Vector3(w * 0.6f, h, m));
                c.ColisionCaja(new Vector3(w * 0.3f, h * 0.3f, 0f), new Vector3(w * 0.4f, h * 0.6f, m));
                for (int i = 0; i < 6; i++)
                {
                    float px = -w * 0.44f + i * w * 0.13f, alto = h * (0.9f - i * 0.1f);
                    Tallo(new Vector3(px, 0f, m * 0.6f), new Vector3(px + 0.2f, alto * 0.5f, m * 0.55f), new Vector3(px, alto, m * 0.55f));
                    Mata(new Vector3(px, alto * 0.62f, m * 0.55f), new Vector3(w * 0.1f, alto * 0.4f, 0.12f), 34);
                }
                Mata(new Vector3(-w * 0.3f, h, 0f), new Vector3(w * 0.22f, 0.22f, m * 0.8f), 40);
            }
            else if (s == "poste")
            {
                Poste(0f, 0f, h, 0.1f);
                c.Caja(sop, new Vector3(0f, h * 0.9f, 0f), new Vector3(w, 0.09f, 0.09f));
                c.Tubo("acero_oscuro", new[] { new Vector3(-w * 0.48f, h * 0.9f, 0f), new Vector3(0f, h * 0.82f, 0f), new Vector3(w * 0.48f, h * 0.9f, 0f) }, 0.015f, 4);
                Espiral(0f, 0f, h * 0.9f, 0.14f, 3.5f);
                Mata(new Vector3(0f, 0.3f, 0f), new Vector3(d * 0.45f, 0.35f, d * 0.45f), 40);
                for (int i = 1; i < 5; i++) Mata(new Vector3(0f, h * i * 0.18f, 0f), new Vector3(0.26f - i * 0.015f, h * 0.09f, 0.26f - i * 0.015f), 24);
                Mata(new Vector3(-w * 0.25f, h * 0.88f, 0f), new Vector3(w * 0.22f, 0.2f, 0.2f), 30);
                Mata(new Vector3(w * 0.35f, h * 0.78f, 0f), new Vector3(0.14f, h * 0.13f, 0.14f), 20);
            }
            else if (s == "obelisco")
            {
                float x = w * 0.5f - 0.05f;
                for (int i = 0; i < 4; i++)
                {
                    var v = G.Eje(Vector3.up, 45f + i * 90f) * Vector3.forward * x * 1.3f;
                    c.Tubo(sop, new[] { new Vector3(v.x, 0f, v.z), new Vector3(v.x * 0.06f, h * 0.94f, v.z * 0.06f) }, 0.04f, 5);
                }
                c.Esfera(sop, new Vector3(0f, h * 0.95f, 0f), Vector3.one * 0.11f, default, 8);
                for (int i = 1; i < 4; i++) c.Toro(sop, new Vector3(0f, h * i * 0.23f, 0f), x * 1.3f * (1f - i * 0.23f), 0.02f, default, 12, 4);
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), w * 0.3f, h);
                Espiral(0f, 0f, h * 0.7f, x * 0.45f, 2.5f);
                for (int i = 0; i < 4; i++) Mata(new Vector3(0f, h * (0.1f + i * 0.19f), 0f), new Vector3(x * (1f - i * 0.2f), h * 0.12f, x * (1f - i * 0.2f)), 48 - i * 8);
            }
            else if (s == "valla")
            {
                int n = 6;
                for (int i = 0; i < n; i++) c.Cilindro(sop, new Vector3(Mathf.Lerp(-w * 0.5f + 0.06f, w * 0.5f - 0.06f, i / (n - 1f)), h * 0.5f, 0f), 0.055f, h, default, 7);
                c.Caja(sop, new Vector3(0f, h * 0.45f, 0f), new Vector3(w, 0.09f, 0.05f)); c.Caja(sop, new Vector3(0f, h * 0.82f, 0f), new Vector3(w, 0.09f, 0.05f));
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, 0.2f));
                for (int i = 0; i < 7; i++)
                {
                    float px = -w * 0.43f + i * w * 0.143f;
                    Mata(new Vector3(px, h * (i % 2 == 0 ? 0.75f : 0.45f), 0f), new Vector3(w * 0.09f, h * 0.3f, d * 0.5f), 30);
                }
                Tallo(new Vector3(-w * 0.45f, 0f, 0.07f), new Vector3(-w * 0.2f, h * 0.8f, 0.07f), new Vector3(w * 0.1f, h * 0.45f, 0.07f), new Vector3(w * 0.45f, h * 0.82f, 0.07f));
            }
            else if (s == "alero")
            {
                float x = w * 0.5f - 0.1f, z = d * 0.5f - 0.1f;
                c.Caja("ladrillo", new Vector3(0f, h * 0.5f, -z), new Vector3(w, h, 0.2f), 0.02f);
                Poste(-x, z, h * 0.72f); Poste(x, z, h * 0.72f);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, -z), new Vector3(w, h, 0.2f));
                c.Caja(sop, new Vector3(0f, h * 0.72f, z), new Vector3(w, 0.11f, 0.11f));
                for (int i = 0; i < 6; i++)
                {
                    float px = Mathf.Lerp(-x, x, i / 5f);
                    c.Tubo(sop, new[] { new Vector3(px, h * 0.96f, -z), new Vector3(px, h * 0.74f, z + 0.1f) }, 0.04f, 4);
                }
                for (int i = 0; i < 6; i++) Mata(new Vector3((i % 3 - 1) * x * 0.7f, h * (i < 3 ? 0.93f : 0.82f), (i < 3 ? -0.45f : 0.35f) * z), new Vector3(w * 0.2f, 0.16f, d * 0.24f), 28);
                Espiral(x, z, h * 0.72f, 0.1f, 2f);
                Mata(new Vector3(x, h * 0.35f, z), new Vector3(0.22f, h * 0.35f, 0.22f), 36);
            }
            else   // columnas: fila de pilares de piedra con cables
            {
                int n = 4;
                for (int i = 0; i < n; i++)
                {
                    float px = Mathf.Lerp(-w * 0.5f + 0.22f, w * 0.5f - 0.22f, i / (n - 1f)), alto = h * (i == 2 ? 0.55f : 0.92f);
                    c.Cilindro(sop, new Vector3(px, alto * 0.5f, 0f), 0.17f, alto, default, 10);
                    c.Caja(sop, new Vector3(px, alto + 0.07f, 0f), new Vector3(0.44f, 0.14f, 0.44f));
                    Espiral(px, 0f, alto, 0.2f, 1.5f);
                    Mata(new Vector3(px, alto * (i % 2 == 0 ? 0.72f : 0.35f), 0f), new Vector3(0.3f, alto * 0.32f, d * 0.5f), 36);
                    if (i != 2) Mata(new Vector3(px, alto + 0.18f, 0f), new Vector3(0.45f, 0.18f, d * 0.45f), 24);
                }
                c.ColisionCaja(new Vector3(-w * 0.5f + 0.22f, h * 0.46f, 0f), new Vector3(0.4f, h * 0.92f, 0.4f));
                c.ColisionCaja(new Vector3(w * 0.5f - 0.22f, h * 0.46f, 0f), new Vector3(0.4f, h * 0.92f, 0.4f));
                Tallo(new Vector3(-w * 0.45f, h * 0.9f, 0f), new Vector3(-w * 0.3f, h * 0.7f, 0f), new Vector3(-w * 0.14f, h * 0.9f, 0f));
            }
        }

        static void Diamante(Forma f, Vector3 p, Quaternion q, float t)
        {
            Vector3 a = q * new Vector3(0f, 0f, -t * 0.6f), b = q * new Vector3(t * 0.45f, 0f, 0f), d = q * new Vector3(0f, 0f, t * 0.6f), e = q * new Vector3(-t * 0.45f, 0f, 0f), n = q * new Vector3(0f, 0.004f, 0f);
            int i = f.P(p + a + n); f.P(p + e + n); f.P(p + d + n); f.P(p + b + n);
            f.Cuad(i, i + 1, i + 2, i + 3);
            int k = f.P(p + a - n); f.P(p + e - n); f.P(p + d - n); f.P(p + b - n);
            f.Cuad(k, k + 3, k + 2, k + 1);
        }
    }
}
