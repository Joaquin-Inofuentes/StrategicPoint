using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Bocas de cueva y arcos naturales. E: forma (arco|boca|doble|tunel|alero|grieta|puente|ojo|mina|gruta|medio)
    [FamiliaMil("cueva_boca", "rocas")]
    public sealed class Familia_CuevaBoca : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "arco"), m1 = c.Mat("m1", "piedra"), m2 = c.Mat("m2", "piedra_oscura"), m3 = c.Mat("m3", "musgo");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            var az = c.Azar(1);
            int clave = 3;

            // Costilla de roca: anillos irregulares a lo largo de un camino en XY (grosor en el plano, hondo en Z).
            void Costilla(string mat, Vector2[] camino, float[] grosor, float hondo, float z, float ruido = 0.2f)
            {
                int m = lod == 0 ? 10 : 6, sub = lod != 0 ? 1 : camino.Length > 6 && hondo < w * 0.1f ? 1 : 3, k = clave++;
                int n = (camino.Length - 1) * sub + 1;
                var anillos = new Vector3[n][];
                Vector2 En(int i) { float t = i / (float)sub; int a = Math.Min((int)t, camino.Length - 2); return Vector2.Lerp(camino[a], camino[a + 1], t - a); }
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)sub; int a = Math.Min((int)t, camino.Length - 2);
                    float gr = Mathf.Lerp(grosor[a], grosor[a + 1], t - a);
                    Vector2 p = En(i), dir = (En(Math.Min(n - 1, i + 1)) - En(Math.Max(0, i - 1))).normalized, lado = new Vector2(-dir.y, dir.x);
                    anillos[i] = new Vector3[m];
                    for (int j = 0; j < m; j++)
                    {
                        double g = (j + 0.5) * Math.PI * 2 / m;
                        float cs = (float)Math.Cos(g), sn = (float)Math.Sin(g);
                        float e = 1f + ruido * G.Ruido(new Vector3(cs * 1.5f, sn * 1.5f, t * 1.3f), f.Semilla + k * 17) + (j % 2 == 0 ? ruido * 0.3f : -ruido * 0.2f);
                        var q = p + lado * (Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), 0.6f) * gr * 0.5f * e);
                        anillos[i][j] = new Vector3(q.x, Mathf.Max(0f, q.y), z + Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 0.6f) * hondo * 0.5f * e);
                    }
                }
                var forma2 = MallasMil.Loft(anillos); forma2.Curva = true;
                c.Pieza(forma2, mat);
            }
            // Arco parabólico irregular de x0 a x1 con altura interior al eje.
            Vector2[] Arco(float x0, float x1, float alto, int n = 7)
            {
                var p = new Vector2[n + 1];
                for (int i = 0; i <= n; i++)
                {
                    double g = Math.PI * i / n;
                    float cs = (float)Math.Cos(g), sn = (float)Math.Sin(g);
                    p[i] = new Vector2((x0 + x1) * 0.5f - Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), 0.7f) * (x1 - x0) * 0.5f, Mathf.Pow(Mathf.Max(0f, sn), 0.75f) * alto);
                }
                return p;
            }
            float[] Gr(float pie, float clavo, int n = 8)
            {
                var g = new float[n];
                for (int i = 0; i < n; i++) g[i] = Mathf.Lerp(clavo, pie, Mathf.Abs(i / (n - 1f) * 2f - 1f)) * az.Azar(0.85f, 1.15f);
                return g;
            }
            void Roca(float x, float y, float z, float rx, float ry, float rz, string mat = null, int sub = 1)
            {
                int k = clave++;
                c.Roca(mat ?? (k % 3 == 0 ? m2 : m1), new Vector3(x, y + ry * 0.5f, z), new Vector3(rx, ry, rz), k, 0.28f, new Vector3(0f, k * 49f, 0f), 0.5f, sub);
            }
            void Cascote(float ancho, float z, int n, float s, string mat = null)
            {
                for (int i = 0; i < n; i++)
                {
                    float r = s * az.Azar(0.5f, 1.2f);
                    Roca((i + az.Azar(0.2f, 0.8f)) / n * ancho - ancho * 0.5f, 0f, z + az.Azar(-s, s) * 1.5f, r, r * 0.7f, r, mat, 0);
                }
            }
            // Fondo oscuro de la cueva: cuenco negro detrás de la boca.
            void Negro(float x, float z, float rx, float ry) => c.Extrusion("goma", new Vector3(x, 0f, z), new[] { new Vector2(-rx, 0f), new Vector2(rx, 0f), new Vector2(rx * 0.9f, ry * 0.7f), new Vector2(rx * 0.4f, ry), new Vector2(-rx * 0.5f, ry * 0.95f), new Vector2(-rx * 0.95f, ry * 0.6f) }, 0.15f, default, 0f);
            void Verde(float x, float y, float z, float rx, float rz) { using (c.Detalle()) c.Roca(m3, new Vector3(x, y, z), new Vector3(rx, h * 0.04f, rz), clave++, 0.3f, default, 0.7f, 1); }
            void Col(float x, float y, float sx, float sy, float z = 0f, float sz = -1f) => c.ColisionCaja(new Vector3(x, y, z), new Vector3(sx, sy, sz < 0f ? d * 0.8f : sz));
            // Dos patas y dintel.
            void ColArco(float luz, float alto)
            {
                float pata = (w - luz) * 0.5f;
                Col(-(luz + pata) * 0.5f, alto * 0.5f, pata, alto); Col((luz + pata) * 0.5f, alto * 0.5f, pata, alto);
                Col(0f, (alto + h) * 0.5f, w * 0.8f, Mathf.Max(0.2f, h - alto));
            }

            if (forma == "arco")
            {
                float g = w * 0.18f;
                Costilla(m1, Arco(-w * 0.5f + g * 0.6f, w * 0.5f - g * 0.6f, h - g * 0.4f), Gr(g * 1.4f, g * 0.7f), d, 0f);
                Cascote(w, d * 0.4f, 7, h * 0.07f);
                Verde(0f, h * 0.97f, 0f, w * 0.18f, d * 0.35f);
                ColArco(w - g * 2.2f, h * 0.68f);
            }
            else if (forma == "boca")
            {
                Costilla(m1, Arco(-w * 0.24f, w * 0.24f, h * 0.62f), Gr(w * 0.18f, h * 0.3f), d * 0.55f, d * 0.12f);
                Negro(0f, -d * 0.08f, w * 0.26f, h * 0.7f);
                Roca(0f, 0f, -d * 0.36f, w * 0.34f, h * 0.68f, d * 0.18f, m1, 2);
                Roca(-w * 0.34f, 0f, -d * 0.05f, w * 0.18f, h * 0.45f, d * 0.35f); Roca(w * 0.36f, 0f, 0f, w * 0.15f, h * 0.34f, d * 0.3f);
                Roca(-w * 0.05f, h * 0.55f, -d * 0.1f, w * 0.3f, h * 0.27f, d * 0.3f);
                Cascote(w * 0.9f, d * 0.42f, 6, h * 0.07f);
                Verde(-w * 0.05f, h * 0.92f, -d * 0.1f, w * 0.2f, d * 0.2f);
                ColArco(w * 0.36f, h * 0.55f);
            }
            else if (forma == "doble")
            {
                Costilla(m1, Arco(-w * 0.43f, -w * 0.06f, h * 0.68f), Gr(w * 0.11f, h * 0.24f), d * 0.7f, 0f);
                Costilla(m1, Arco(w * 0.06f, w * 0.4f, h * 0.46f), Gr(w * 0.1f, h * 0.22f), d * 0.6f, d * 0.08f);
                Negro(-w * 0.245f, -d * 0.3f, w * 0.2f, h * 0.7f); Negro(w * 0.23f, -d * 0.22f, w * 0.18f, h * 0.48f);
                Roca(-w * 0.2f, h * 0.6f, -d * 0.15f, w * 0.26f, h * 0.24f, d * 0.35f); Roca(w * 0.2f, h * 0.4f, -d * 0.1f, w * 0.24f, h * 0.2f, d * 0.3f);
                Roca(0f, 0f, -d * 0.1f, w * 0.1f, h * 0.55f, d * 0.4f);
                Cascote(w, d * 0.42f, 6, h * 0.06f);
                Col(0f, h * 0.35f, w * 0.14f, h * 0.7f); Col(-w * 0.45f, h * 0.35f, w * 0.12f, h * 0.7f); Col(w * 0.43f, h * 0.25f, w * 0.12f, h * 0.5f);
            }
            else if (forma == "tunel")
            {
                for (int i = 0; i < 4; i++)
                {
                    float z = (i - 1.5f) * d * 0.25f, e = 1f - Mathf.Abs(i - 1.5f) * 0.08f + (i % 2) * 0.08f;
                    Costilla(i % 2 == 0 ? m1 : m2, Arco(-w * 0.33f * e, w * 0.33f * e, h * 0.78f * e, 6), Gr(w * 0.22f, h * 0.24f, 7), d * 0.31f, z);
                }
                Verde(0f, h * 0.92f, 0f, w * 0.2f, d * 0.3f);
                Cascote(w, d * 0.52f, 5, h * 0.06f);
                ColArco(w * 0.5f, h * 0.65f);
            }
            else if (forma == "alero")
            {
                // saliente que sale de un paredón, con un solo apoyo lateral
                Costilla(m1, new[] { new Vector2(-w * 0.38f, 0f), new Vector2(-w * 0.4f, h * 0.45f), new Vector2(-w * 0.33f, h * 0.8f), new Vector2(-w * 0.05f, h * 0.88f), new Vector2(w * 0.25f, h * 0.82f), new Vector2(w * 0.46f, h * 0.72f) },
                    new[] { w * 0.24f, w * 0.18f, h * 0.34f, h * 0.3f, h * 0.22f, h * 0.1f }, d, 0f);
                Roca(-w * 0.05f, 0f, -d * 0.4f, w * 0.38f, h * 0.68f, d * 0.2f, m2, 2);
                Cascote(w * 0.8f, d * 0.2f, 7, h * 0.07f);
                Verde(-w * 0.1f, h * 1.02f, 0f, w * 0.26f, d * 0.35f);
                Col(-w * 0.38f, h * 0.4f, w * 0.2f, h * 0.8f); Col(0f, h * 0.35f, w * 0.7f, h * 0.7f, -d * 0.4f, d * 0.25f); Col(0f, h * 0.87f, w * 0.8f, h * 0.25f);
            }
            else if (forma == "grieta")
            {
                Costilla(m1, new[] { new Vector2(-w * 0.32f, 0f), new Vector2(-w * 0.26f, h * 0.35f), new Vector2(-w * 0.2f, h * 0.65f), new Vector2(-w * 0.02f, h * 0.92f) }, new[] { w * 0.34f, w * 0.34f, w * 0.3f, w * 0.14f }, d, 0f);
                Costilla(m2, new[] { new Vector2(w * 0.3f, 0f), new Vector2(w * 0.22f, h * 0.3f), new Vector2(w * 0.24f, h * 0.55f), new Vector2(-w * 0.02f, h * 0.84f) }, new[] { w * 0.38f, w * 0.3f, w * 0.3f, w * 0.16f }, d * 0.85f, d * 0.04f);
                Negro(0f, -d * 0.3f, w * 0.2f, h * 0.82f);
                Roca(-w * 0.04f, h * 0.72f, 0f, w * 0.24f, h * 0.17f, d * 0.4f);
                Cascote(w, d * 0.55f, 4, w * 0.07f);
                ColArco(w * 0.2f, h * 0.6f);
            }
            else if (forma == "puente")
            {
                Costilla(m1, new[] { new Vector2(-w * 0.43f, 0f), new Vector2(-w * 0.4f, h * 0.5f), new Vector2(-w * 0.3f, h * 0.84f), new Vector2(0f, h * 0.9f), new Vector2(w * 0.3f, h * 0.84f), new Vector2(w * 0.4f, h * 0.5f), new Vector2(w * 0.43f, 0f) },
                    new[] { w * 0.13f, w * 0.08f, h * 0.3f, h * 0.17f, h * 0.3f, w * 0.08f, w * 0.13f }, d, 0f, 0.14f);
                Roca(-w * 0.45f, 0f, 0f, w * 0.07f, h * 0.45f, d * 0.6f); Roca(w * 0.45f, 0f, 0f, w * 0.07f, h * 0.6f, d * 0.6f);
                Verde(-w * 0.12f, h * 0.98f, 0f, w * 0.14f, d * 0.4f); Verde(w * 0.2f, h * 0.96f, 0f, w * 0.1f, d * 0.4f);
                Cascote(w * 0.6f, 0f, 5, h * 0.06f);
                ColArco(w * 0.68f, h * 0.75f);
            }
            else if (forma == "ojo")
            {
                // lámina alta con un agujero redondo
                var p = new Vector2[13];
                for (int i = 0; i < p.Length; i++) { double g = -Math.PI * 0.5 + Math.PI * 2 * i / (p.Length - 1); p[i] = new Vector2((float)Math.Cos(g) * w * 0.29f, h * 0.55f + (float)Math.Sin(g) * h * 0.29f); }
                var gr = new float[13];
                for (int i = 0; i < 13; i++) gr[i] = (i == 0 || i == 12 ? h * 0.3f : w * 0.2f) * az.Azar(0.85f, 1.25f);
                gr[12] = gr[0];
                Costilla(m1, p, gr, d, 0f, 0.16f);
                Roca(0f, 0f, 0f, w * 0.4f, h * 0.15f, d * 0.7f, m2, 2);
                Roca(-w * 0.28f, 0f, 0f, w * 0.2f, h * 0.4f, d * 0.55f); Roca(w * 0.3f, 0f, 0f, w * 0.18f, h * 0.3f, d * 0.5f);
                Verde(0f, h * 0.95f, 0f, w * 0.14f, d * 0.4f);
                Cascote(w, d * 0.65f, 4, h * 0.05f);
                Col(-w * 0.32f, h * 0.45f, w * 0.18f, h * 0.9f); Col(w * 0.32f, h * 0.45f, w * 0.18f, h * 0.9f); Col(0f, h * 0.13f, w * 0.5f, h * 0.26f);
            }
            else if (forma == "mina")
            {
                Costilla(m1, Arco(-w * 0.3f, w * 0.3f, h * 0.75f), Gr(w * 0.2f, h * 0.28f), d * 0.5f, -d * 0.05f);
                Negro(0f, -d * 0.2f, w * 0.3f, h * 0.76f);
                Roca(0f, h * 0.65f, -d * 0.1f, w * 0.34f, h * 0.22f, d * 0.25f, m1);
                foreach (float z in new[] { d * 0.22f, d * 0.05f })
                {
                    c.Caja("madera_oscura", new Vector3(-w * 0.2f, h * 0.31f, z), new Vector3(0.22f, h * 0.62f, 0.22f), 0.03f, new Vector3(0f, 0f, -4f));
                    c.Caja("madera_oscura", new Vector3(w * 0.2f, h * 0.31f, z), new Vector3(0.22f, h * 0.62f, 0.22f), 0.03f, new Vector3(0f, 0f, 4f));
                    c.Caja("madera_oscura", new Vector3(0f, h * 0.63f, z), new Vector3(w * 0.48f, 0.2f, 0.26f));
                }
                foreach (float x in new[] { -w * 0.09f, w * 0.09f }) c.Caja("oxido", new Vector3(x, 0.05f, d * 0.2f), new Vector3(0.07f, 0.1f, d * 0.7f), 0.01f);
                for (int i = 0; i < 4; i++) c.Caja("madera_oscura", new Vector3(0f, 0.025f, -d * 0.05f + i * d * 0.17f), new Vector3(w * 0.25f, 0.05f, 0.18f), 0.01f);
                Cascote(w, d * 0.3f, 2, h * 0.08f, m1);
                ColArco(w * 0.4f, h * 0.62f);
            }
            else if (forma == "gruta")
            {
                Costilla(m1, Arco(-w * 0.34f, w * 0.34f, h * 0.76f), Gr(w * 0.22f, h * 0.26f), d, 0f);
                Negro(0f, -d * 0.42f, w * 0.36f, h * 0.8f);
                for (int i = 0; i < 7; i++)
                {
                    float x = (i - 3) * w * 0.075f, largo = h * az.Azar(0.1f, 0.3f);
                    float techo = h * 0.69f - Mathf.Abs(i - 3) * h * 0.04f;
                    c.Tronco(m2, new Vector3(x, techo - largo * 0.5f, d * (i % 2 == 0 ? 0.48f : 0.38f)), 0.02f, w * 0.03f, largo, default, 6);
                    if (i % 2 == 0) c.Tronco(m2, new Vector3(x * 1.1f, largo * 0.35f, d * 0.25f), w * 0.035f, 0.02f, largo * 0.7f, default, 6);
                }
                Verde(0f, h * 0.85f, 0f, w * 0.24f, d * 0.4f);
                ColArco(w * 0.5f, h * 0.62f);
            }
            else   // medio: arco roto, dos muñones que no se tocan
            {
                Costilla(m1, new[] { new Vector2(-w * 0.34f, 0f), new Vector2(-w * 0.38f, h * 0.4f), new Vector2(-w * 0.28f, h * 0.76f), new Vector2(-w * 0.04f, h * 0.93f), new Vector2(w * 0.14f, h * 0.88f) },
                    new[] { w * 0.3f, w * 0.18f, w * 0.17f, h * 0.17f, h * 0.07f }, d, 0f);
                Costilla(m1, new[] { new Vector2(w * 0.38f, 0f), new Vector2(w * 0.4f, h * 0.22f), new Vector2(w * 0.34f, h * 0.45f) }, new[] { w * 0.24f, w * 0.17f, w * 0.08f }, d * 0.9f, 0f);
                for (int i = 0; i < 4; i++) Roca(w * (0.02f + i * 0.07f), 0f, (i % 2 - 0.5f) * d * 0.8f, h * 0.13f, h * 0.1f, h * 0.12f);
                Verde(-w * 0.1f, h * 0.99f, 0f, w * 0.14f, d * 0.4f);
                Col(-w * 0.34f, h * 0.4f, w * 0.24f, h * 0.8f); Col(-w * 0.05f, h * 0.9f, w * 0.4f, h * 0.18f); Col(w * 0.38f, h * 0.22f, w * 0.2f, h * 0.44f);
            }
        }
    }
}
