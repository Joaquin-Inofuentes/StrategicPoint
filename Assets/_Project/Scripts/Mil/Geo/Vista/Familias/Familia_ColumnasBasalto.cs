using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Prismas hexagonales de basalto. E: forma (organo|escalera|cumulo|calzada|torres|anillo|abanico|acostadas|curva|portal|pico)
    [FamiliaMil("columnas_basalto", "rocas")]
    public sealed class Familia_ColumnasBasalto : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "organo"), m1 = c.Mat("m1", "piedra_oscura"), m2 = c.Mat("m2", "piedra"), tapa = c.Mat("m3", "musgo");
            float w = f.Ancho, h = f.Alto, d = f.Fondo, r = f.F("radio", 0.4f);
            var az = c.Azar(1);
            int k = 0;

            // Prisma hexagonal con la punta achaflanada; base en p, largo sobre 'eje'.
            void Prisma(Vector3 p, float alto, float rad, Quaternion giro = default, string mat = null)
            {
                if (giro.w == 0f && giro.x == 0f && giro.y == 0f && giro.z == 0f) giro = new Quaternion(0f, 0f, 0f, 1f);
                var m = new Forma { Curva = true };
                float caida = az.Azar(-0.25f, 0.25f) * rad, rt = rad * az.Azar(0.93f, 0.99f);
                for (int a = 0; a < 3; a++)
                    for (int i = 0; i < 6; i++)
                    {
                        var v = G.Eje(Vector3.up, i * 60f) * Vector3.forward;
                        float ra = a == 0 ? rad : a == 1 ? rt : rt * 0.82f;
                        float y = a == 0 ? 0f : a == 1 ? alto - rad * 0.12f + v.x * caida : alto + v.x * caida;
                        m.P(p + giro * new Vector3(v.x * ra, y, v.z * ra));
                    }
                for (int a = 0; a < 2; a++)
                    for (int i = 0; i < 6; i++) { int j = (i + 1) % 6; m.Cuad(a * 6 + i, a * 6 + j, (a + 1) * 6 + j, (a + 1) * 6 + i); }
                for (int i = 1; i < 5; i++) { m.Tri(12, 12 + i, 12 + i + 1); m.Tri(0, i + 1, i); }
                m.Orientar();
                c.Pieza(m, mat ?? (k++ % 4 == 1 ? m2 : m1));
            }
            // Panal dentro de una elipse; alto(x,z) normalizados en [-1,1].
            void Panal(float ancho, float fondo, Func<float, float, float> alto, bool elipse = true)
            {
                float paso = r * 1.732f, fila = r * 1.5f;
                int nx = Mathf.Max(1, Mathf.RoundToInt(ancho / paso)), nz = Mathf.Max(1, Mathf.RoundToInt(fondo / fila));
                for (int j = 0; j < nz; j++)
                    for (int i = 0; i < nx; i++)
                    {
                        float x = (i - (nx - 1) * 0.5f + (j % 2 == 0 ? -0.25f : 0.25f)) * paso, z = (j - (nz - 1) * 0.5f) * fila;
                        float u = x / (ancho * 0.5f), v = z / (fondo * 0.5f);
                        if (elipse && u * u + v * v > 1.15f) continue;
                        float a = alto(u, v) * az.Azar(0.88f, 1.08f);
                        if (a > 0.05f) Prisma(new Vector3(x, 0f, z), a, r * 1.03f);
                    }
            }
            void Col(Vector3 p, Vector3 t) => c.ColisionCaja(p, t);
            void Verde(Vector3 p, float rx, float rz) { using (c.Detalle()) c.Esfera(tapa, p, new Vector3(rx, 0.12f, rz), default, 8); }
            void Cascote(int n)
            {
                for (int i = 0; i < n; i++)
                {
                    var p = new Vector3(Mathf.Lerp(-w * 0.45f, w * 0.45f, (i + 0.5f) / n), r * 0.3f, d * az.Azar(0.38f, 0.52f));
                    c.Roca(m2, p, new Vector3(r, r * 0.6f, r * 0.8f) * az.Azar(0.6f, 1f), 40 + i, 0.3f, default, 0.5f, 0);
                }
            }

            if (forma == "organo")
            {
                Panal(w, d, (u, v) => h * (0.82f - v * 0.14f + 0.12f * Mathf.Sin(u * 4f)), false);
                Cascote(6);
                Col(new Vector3(0f, h * 0.4f, 0f), new Vector3(w, h * 0.8f, d));
            }
            else if (forma == "escalera")
            {
                Panal(w, d, (u, v) => h * (0.12f + 0.88f * Mathf.Floor((u + 1f) * 2.5f) / 4f), false);
                Col(new Vector3(-w * 0.25f, h * 0.2f, 0f), new Vector3(w * 0.5f, h * 0.4f, d)); Col(new Vector3(w * 0.25f, h * 0.4f, 0f), new Vector3(w * 0.5f, h * 0.8f, d));
            }
            else if (forma == "cumulo")
            {
                Panal(w, d, (u, v) => h * Mathf.Max(0.15f, 1f - (u * u + v * v) * 0.8f));
                Verde(new Vector3(0f, h * 1.02f, 0f), r * 1.4f, r * 1.4f);
                Col(new Vector3(0f, h * 0.35f, 0f), new Vector3(w * 0.7f, h * 0.7f, d * 0.7f));
            }
            else if (forma == "calzada")
            {
                Panal(w, d, (u, v) => h * (0.55f + 0.45f * G.Ruido(new Vector3(u * 2.3f, v * 2.3f, 0f), f.Semilla) - u * 0.3f));
                for (int i = 0; i < 4; i++) Verde(new Vector3((i - 1.5f) * w * 0.18f, h * 0.25f, (i % 2 - 0.5f) * d * 0.3f), r * 0.9f, r * 0.9f);
                Col(new Vector3(0f, h * 0.25f, 0f), new Vector3(w * 0.75f, h * 0.5f, d * 0.75f));
            }
            else if (forma == "torres")
            {
                var centros = new[] { new Vector3(-w * 0.34f, 1f, -d * 0.1f), new Vector3(w * 0.3f, 0.72f, d * 0.05f), new Vector3(0f, 0.3f, d * 0.2f) };
                foreach (var t in centros)
                {
                    for (int i = 0; i < 7; i++)
                    {
                        var v = i == 0 ? Vector3.zero : G.Eje(Vector3.up, i * 60f + 30f) * Vector3.forward * r * 1.74f;
                        Prisma(new Vector3(t.x, 0f, t.z) + v, h * t.y * (i == 0 ? 1f : az.Azar(0.6f, 0.93f)), r);
                    }
                    Col(new Vector3(t.x, h * t.y * 0.4f, t.z), new Vector3(r * 4.5f, h * t.y * 0.8f, r * 4.5f));
                }
                Cascote(5);
            }
            else if (forma == "anillo")
            {
                int n = 26;
                for (int i = 0; i < n; i++)
                {
                    float g = i * 360f / n;
                    if (g > 150f && g < 205f) continue;   // entrada
                    var v = G.Eje(Vector3.up, g) * Vector3.forward;
                    Prisma(new Vector3(v.x * (w * 0.5f - r), 0f, v.z * (d * 0.5f - r)), h * az.Azar(0.55f, 1f), r);
                    if (i % 2 == 0) Prisma(new Vector3(v.x * (w * 0.5f - r * 2.3f), 0f, v.z * (d * 0.5f - r * 2.3f)), h * az.Azar(0.2f, 0.45f), r);
                }
                Col(new Vector3(-w * 0.4f, h * 0.35f, 0f), new Vector3(w * 0.18f, h * 0.7f, d * 0.6f)); Col(new Vector3(w * 0.4f, h * 0.35f, 0f), new Vector3(w * 0.18f, h * 0.7f, d * 0.6f));
                Col(new Vector3(0f, h * 0.35f, d * 0.4f), new Vector3(w * 0.6f, h * 0.7f, d * 0.18f));
            }
            else if (forma == "abanico")
            {
                for (int fila = 0; fila < 2; fila++)
                    for (int i = 0; i < 11 - fila; i++)
                    {
                        float t = i / (10f - fila) * 2f - 1f, ang = -t * 68f, largo = h * (fila == 0 ? 0.98f : 0.68f) * az.Azar(0.88f, 1.05f);
                        Prisma(new Vector3(t * w * 0.14f, 0f, fila * r * 1.6f), largo, r, G.Eje(Vector3.forward, ang));
                    }
                c.Roca(m2, new Vector3(0f, h * 0.08f, 0f), new Vector3(w * 0.22f, h * 0.16f, d * 0.5f), 3, 0.2f, default, 0.5f, 1);
                Col(new Vector3(0f, h * 0.35f, 0f), new Vector3(w * 0.55f, h * 0.7f, d));
            }
            else if (forma == "acostadas")
            {
                var giro = G.Eje(Vector3.forward, -90f);
                for (int y = 0; y < 4; y++)
                    for (int i = 0; i < 5 - y; i++)
                    {
                        float largo = w * az.Azar(0.75f, 0.96f);
                        Prisma(new Vector3(-largo * 0.5f + az.Azar(-0.04f, 0.04f) * w, r * 0.87f + y * r * 1.55f, (i - (4 - y) * 0.5f) * r * 1.9f), largo, r, giro);
                    }
                Verde(new Vector3(0f, r * 6.3f, 0f), w * 0.3f, r);
                Col(new Vector3(0f, r * 2.5f, 0f), new Vector3(w * 0.9f, r * 5f, r * 8f));
            }
            else if (forma == "curva")
            {
                for (int i = 0; i < 17; i++)
                {
                    float g = Mathf.Lerp(-75f, 75f, i / 16f) * Mathf.Deg2Rad;
                    var p = new Vector3(Mathf.Sin(g) * w * 0.5f, 0f, -Mathf.Cos(g) * d + d * 0.6f);
                    Prisma(p, h * (0.55f + 0.45f * Mathf.Cos(g)) * az.Azar(0.9f, 1.05f), r);
                    Prisma(p + new Vector3(0f, 0f, r * 1.7f), h * az.Azar(0.18f, 0.4f), r);
                }
                Col(new Vector3(0f, h * 0.45f, -d * 0.35f), new Vector3(w * 0.55f, h * 0.9f, r * 4f));
                Col(new Vector3(-w * 0.36f, h * 0.3f, -d * 0.05f), new Vector3(w * 0.22f, h * 0.6f, d * 0.4f)); Col(new Vector3(w * 0.36f, h * 0.3f, -d * 0.05f), new Vector3(w * 0.22f, h * 0.6f, d * 0.4f));
            }
            else if (forma == "portal")
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 2; j++)
                            Prisma(new Vector3(s * (w * 0.5f - r - i * r * 1.7f), 0f, (j - 0.5f) * r * 1.6f + (i % 2) * r * 0.5f), h * (i == 2 ? 0.76f : 0.8f - i * 0.02f + j * 0.02f), r);
                    Col(new Vector3(s * (w * 0.5f - r * 2.7f), h * 0.4f, 0f), new Vector3(r * 5f, h * 0.8f, r * 3.5f));
                }
                // dintel: columnas acostadas que puentean las dos pilas
                var giro = G.Eje(Vector3.forward, -90f);
                for (int j = 0; j < 2; j++) Prisma(new Vector3(-w * 0.5f, h * 0.8f + r * 0.7f, (j - 0.5f) * r * 1.8f), w * (j == 0 ? 1f : 0.94f), r, giro);
                Prisma(new Vector3(-w * 0.34f, h * 0.8f + r * 2.2f, 0f), w * 0.6f, r, giro);
                Col(new Vector3(0f, h * 0.8f + r, 0f), new Vector3(w, r * 2.4f, r * 3.6f));
            }
            else   // pico: aguja alta de prismas apretados e inclinados
            {
                Prisma(Vector3.zero, h, r);
                for (int i = 0; i < 6; i++) Prisma(G.Eje(Vector3.up, i * 60f + 30f) * Vector3.forward * r * 1.7f, h * az.Azar(0.55f, 0.85f), r);
                for (int i = 0; i < 12; i++) Prisma(G.Eje(Vector3.up, i * 30f) * Vector3.forward * r * 3.1f, h * az.Azar(0.15f, 0.45f), r);
                for (int i = 0; i < 3; i++) Prisma(G.Eje(Vector3.up, i * 120f) * Vector3.forward * r * 4.6f + Vector3.up * r * 0.5f, h * 0.35f, r * 0.8f, G.Eje(Vector3.up, i * 120f + 90f) * G.Eje(Vector3.forward, -90f));
                Col(new Vector3(0f, h * 0.4f, 0f), new Vector3(r * 5f, h * 0.8f, r * 5f));
            }
        }
    }
}
