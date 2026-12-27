using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cactus y suculentas. E: tipo (saguaro|columna|candelabro|barril|barriles|nopal|organo|agave|quiote|cholla|yuca)
    [FamiliaMil("cactus", "vegetacion")]
    public sealed class Familia_Cactus : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "saguaro"), verde = c.Mat("m1", "musgo");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var az = c.Azar(1);
            void Suelo(float rx, float rz) => c.Roca("arena", new Vector3(0f, 0.02f, 0f), new Vector3(rx, Mathf.Max(0.05f, h * 0.035f), rz), 3, 0.18f, default, 0.35f, 1);
            void Piedritas(float r)
            {
                using (c.Detalle())
                    for (int i = 0; i < 4; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 97f + 20f) * Vector3.forward;
                        float s = h * az.Azar(0.025f, 0.045f);
                        c.Roca("arena", new Vector3(d.x * r, s * 0.5f, d.z * r), Vector3.one * s, 60 + i, 0.3f, default, 0.5f, 0);
                    }
            }

            if (tipo == "saguaro" || tipo == "columna" || tipo == "candelabro")
            {
                float r = h * 0.075f;
                Suelo(r * 3.2f, r * 3.2f); Piedritas(r * 2.4f);
                Columna(c, verde, new[] { Vector3.zero, new Vector3(0f, h * 0.35f, 0f), new Vector3(0f, h * 0.7f, 0f), new Vector3(0f, h, 0f) }, r, 10);
                if (tipo == "saguaro")
                {
                    Brazo(c, verde, Vector3.right, h * 0.38f, a * 0.78f, h * 0.76f, r * 0.68f);
                    Brazo(c, verde, Vector3.left, h * 0.52f, a * 0.78f, h * 0.88f, r * 0.62f);
                }
                else if (tipo == "candelabro")
                    for (int i = 0; i < 5; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 72f + 15f) * Vector3.forward;
                        Brazo(c, verde, d, h * (0.24f + (i % 3) * 0.09f), a * 0.75f, h * (0.68f + (i % 2) * 0.17f), r * 0.6f);
                    }
                else
                {
                    Flor(c, "pintura_blanca", new Vector3(0f, h, 0f), r * 0.55f, 6);
                    Flor(c, "pintura_blanca", new Vector3(r * 0.8f, h * 0.96f, 0f), r * 0.4f, 5);
                    Columna(c, verde, new[] { new Vector3(r * 2.1f, 0f, r), new Vector3(r * 2.2f, h * 0.18f, r), new Vector3(r * 2.25f, h * 0.3f, r) }, r * 0.7f, 8);
                }
                c.ColisionCapsula(new Vector3(0f, h * 0.5f, 0f), r * 1.2f, h);
            }
            else if (tipo == "barril" || tipo == "barriles")
            {
                int n = tipo == "barril" ? 1 : 5;
                Suelo(a * 0.95f, z * 0.95f); Piedritas(a * 0.85f);
                for (int i = 0; i < n; i++)
                {
                    var d = G.Eje(Vector3.up, i * 92f) * Vector3.forward;
                    float r = n == 1 ? a * 0.7f : i == 0 ? a * 0.4f : a * az.Azar(0.22f, 0.32f);
                    float al = n == 1 ? h * 0.93f : i == 0 ? h * 0.92f : r * az.Azar(1.3f, 1.9f);
                    var p = i == 0 ? Vector3.zero : new Vector3(d.x * a * 0.62f, 0f, d.z * z * 0.62f);
                    Costillado(c, verde, new[] { p, p + Vector3.up * al * 0.16f, p + Vector3.up * al * 0.45f, p + Vector3.up * al * 0.75f, p + Vector3.up * al * 0.93f, p + Vector3.up * al },
                        new[] { r * 0.68f, r * 0.92f, r, r * 0.9f, r * 0.55f, r * 0.14f }, 13, 0.16f);
                    Flor(c, "pintura_amarilla", p + Vector3.up * al * 0.99f, r * 0.34f, 8);
                    Espinas(c, p + Vector3.up * al * 0.5f, new Vector3(r, al * 0.4f, r), n == 1 ? 60 : 16, r * 0.2f, 20 + i);
                }
            }
            else if (tipo == "nopal")
            {
                Suelo(a * 0.6f, z * 0.8f); Piedritas(a * 0.6f);
                float s = h * 0.17f;
                void Pala(Vector3 b, float largo, float incl, float yaw, out Vector3 punta, bool tuna)
                {
                    var q = G.Euler(new Vector3(0f, yaw, incl));
                    var arriba = q * Vector3.up;
                    var centro = b + arriba * largo;
                    c.Esfera(verde, centro, new Vector3(largo * 0.72f, largo * 1.08f, largo * 0.17f), new Vector3(0f, yaw, incl), 14);
                    punta = centro + arriba * largo * 0.86f;
                    Espinas(c, centro, new Vector3(largo * 0.55f, largo * 0.8f, largo * 0.2f), 9, largo * 0.14f, (int)(yaw + incl * 3f));
                    if (tuna)
                        for (int k = -1; k <= 1; k++)
                            c.Esfera("pintura_roja", centro + q * new Vector3(k * largo * 0.42f, largo * (1.02f - 0.14f * k * k), 0f), new Vector3(0.11f, 0.17f, 0.11f) * largo, new Vector3(0f, yaw, incl - k * 25f), 8);
                }
                Vector3 p0, p1, p2, p3, p4;
                Pala(Vector3.zero, s * 1.25f, 6f, 0f, out p0, false);
                Pala(p0, s, -38f, 20f, out p1, false);
                Pala(p0, s * 1.05f, 34f, -15f, out p2, false);
                Pala(p1, s * 0.82f, -12f, -25f, out p3, true);
                Pala(p2, s * 0.85f, 48f, 30f, out p4, true);
                Pala(p2, s * 0.78f, -6f, 60f, out p3, true);
                Pala(new Vector3(-a * 0.45f, 0f, z * 0.3f), s * 0.8f, 28f, 40f, out p4, false);
            }
            else if (tipo == "organo")
            {
                Suelo(a * 0.95f, z * 0.95f); Piedritas(a * 0.9f);
                for (int i = 0; i < 9; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float rr = Mathf.Sqrt(i / 9f), r = h * 0.052f, al = h * (1f - rr * 0.4f) * az.Azar(0.82f, 1f);
                    var b = new Vector3(d.x * a * rr * 0.5f, 0f, d.z * z * rr * 0.5f);
                    var p = new Vector3(d.x * a * rr * 0.82f, al, d.z * z * rr * 0.82f);
                    Columna(c, i % 3 == 1 ? "hoja" : verde, new[] { b, Vector3.Lerp(b, p, 0.3f) + d * r, Vector3.Lerp(b, p, 0.65f) + d * r * 0.5f, p }, r, 7);
                    if (i % 3 == 0) Flor(c, "pintura_blanca", p, r * 0.7f, 6);
                }
            }
            else if (tipo == "agave" || tipo == "quiote")
            {
                float alto = tipo == "agave" ? h : h * 0.28f;
                Suelo(a * 0.65f, z * 0.65f); Piedritas(a * 0.75f);
                for (int i = 0; i < 24; i++)
                {
                    float ang = i * 137.5f, t = i / 23f;   // 0 = afuera y bajo, 1 = centro y vertical
                    var d = G.Eje(Vector3.up, ang) * Vector3.forward;
                    float alc = a * Mathf.Lerp(1f, 0.16f, t) * az.Azar(0.88f, 1f), y = alto * Mathf.Lerp(0.34f, 1f, t);
                    var b = new Vector3(d.x * a * 0.06f, 0.02f, d.z * a * 0.06f);
                    Penca(c, i % 2 == 0 || tipo == "quiote" ? verde : "hoja", new[] { b, new Vector3(d.x * alc * 0.45f, y * 0.62f, d.z * alc * 0.45f), new Vector3(d.x * alc * 0.8f, y * 0.88f, d.z * alc * 0.8f), new Vector3(d.x * alc, y, d.z * alc) }, a * 0.14f);
                }
                if (tipo == "quiote")
                {
                    c.Tubo("hoja_seca", new[] { Vector3.zero, new Vector3(0.02f * h, h * 0.5f, 0f), new Vector3(0f, h * 0.95f, 0f) }, h * 0.028f, 7, h * 0.012f);
                    for (int i = 0; i < 9; i++)
                    {
                        var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                        float y = h * (0.6f + i * 0.04f), l = h * (0.17f - i * 0.012f);
                        var p = new Vector3(d.x * l, y + h * 0.05f, d.z * l);
                        c.Tubo("hoja_seca", new[] { new Vector3(0f, y, 0f), new Vector3(p.x * 0.6f, y + h * 0.005f, p.z * 0.6f), p }, h * 0.009f, 4);
                        c.Roca("pintura_amarilla", p, new Vector3(h * 0.04f, h * 0.022f, h * 0.04f), i, 0.3f, default, 0.9f, 1);
                    }
                }
            }
            else if (tipo == "cholla")
            {
                Suelo(a * 0.7f, z * 0.7f); Piedritas(a * 0.7f);
                float r = h * 0.055f;
                c.Tubo("hoja_seca", new[] { Vector3.zero, new Vector3(0f, h * 0.2f, 0f), new Vector3(h * 0.02f, h * 0.4f, 0f) }, r, 7);
                for (int i = 0; i < 6; i++)
                {
                    var d = G.Eje(Vector3.up, i * 67f) * Vector3.forward;
                    var p = new Vector3(0f, h * (0.24f + i * 0.035f), 0f);
                    float l = az.Azar(0.7f, 1f);
                    for (int k = 0; k < 3; k++)
                    {
                        var q = p + new Vector3(d.x * a * 0.3f * l * (k == 2 ? 0.6f : 1f), h * (0.07f + k * 0.07f) * l, d.z * z * 0.3f * l * (k == 2 ? 0.6f : 1f));
                        Huso(c, k == 2 ? "hoja" : verde, p, q, r * (1.05f - k * 0.1f));
                        Espinas(c, (p + q) * 0.5f, Vector3.one * r, 8, r * 1.1f, 20 + i * 3 + k);
                        p = q;
                    }
                }
            }
            else   // yuca
            {
                Suelo(a * 0.5f, z * 0.5f); Piedritas(a * 0.5f);
                var copas = new[] { new Vector3(-a * 0.5f, h * 0.55f, 0f), new Vector3(a * 0.45f, h * 0.76f, z * 0.2f), new Vector3(0f, h * 0.42f, -z * 0.5f) };
                c.Tubo("corteza", new[] { Vector3.zero, new Vector3(0f, h * 0.25f, 0f), new Vector3(-a * 0.35f, h * 0.4f, 0f), copas[0] }, h * 0.055f, 8, h * 0.035f);
                c.Tubo("corteza", new[] { new Vector3(0f, h * 0.22f, 0f), new Vector3(a * 0.32f, h * 0.46f, z * 0.12f), copas[1] }, h * 0.045f, 8, h * 0.032f);
                c.Tubo("corteza", new[] { new Vector3(0f, h * 0.16f, 0f), new Vector3(0f, h * 0.3f, -z * 0.4f), copas[2] }, h * 0.038f, 7, h * 0.028f);
                for (int j = 0; j < 3; j++)
                {
                    c.Esfera("hoja_seca", copas[j] - Vector3.up * h * 0.02f, new Vector3(h * 0.06f, h * 0.08f, h * 0.06f), default, 9);
                    for (int i = 0; i < 17; i++)
                    {
                        float y = 1f - 1.35f * (i + 0.5f) / 17f, rr = Mathf.Sqrt(1f - y * y);
                        float g = i * 2.39996f;
                        var d = new Vector3(Mathf.Cos(g) * rr, y, Mathf.Sin(g) * rr);
                        Penca(c, y < 0f ? "hoja_seca" : "hoja", new[] { copas[j], copas[j] + d * h * 0.11f, copas[j] + d * h * 0.22f }, h * 0.022f);
                    }
                }
                c.ColisionCapsula(new Vector3(0f, h * 0.3f, 0f), h * 0.09f, h * 0.6f);
            }
        }

        static void Brazo(ConstructorGeo c, string mat, Vector3 d, float y, float sale, float tope, float r) =>
            Columna(c, mat, new[] { new Vector3(0f, y, 0f), d * sale * 0.6f + Vector3.up * (y + r * 0.1f), d * sale * 0.93f + Vector3.up * (y + r * 0.8f), d * sale + Vector3.up * (y + r * 2.2f), d * sale + Vector3.up * tope }, r, 8);

        // Columna de costillas con la punta redondeada.
        static void Columna(ConstructorGeo c, string mat, Vector3[] camino, float r, int costillas)
        {
            int n = camino.Length;
            var p = new Vector3[n + 2]; var rad = new float[n + 2];
            for (int i = 0; i < n; i++) { p[i] = camino[i]; rad[i] = r; }
            var d = (camino[n - 1] - camino[n - 2]).normalized;
            rad[0] = r * 0.9f;
            p[n - 1] = camino[n - 1] - d * r; p[n] = camino[n - 1] - d * r * 0.35f; p[n + 1] = camino[n - 1];
            rad[n] = r * 0.75f; rad[n + 1] = r * 0.18f;
            Costillado(c, mat, p, rad, costillas, 0.2f);
        }

        static void Costillado(ConstructorGeo c, string mat, Vector3[] p, float[] r, int costillas, float hondo)
        {
            int n = p.Length, lados = c.Lod == 2 ? 5 : costillas;
            var an = new System.Collections.Generic.List<Vector3[]>();
            var normal = Vector3.forward;
            for (int i = 0; i < n; i++)
            {
                if (c.Lod == 2 && i != 0 && i != n - 1 && i % 2 == 1) continue;
                var t = (p[Mathf.Min(n - 1, i + 1)] - p[Mathf.Max(0, i - 1)]).normalized;
                normal = (normal - t * Vector3.Dot(normal, t)).normalized;
                var lado = Vector3.Cross(normal, t);
                int m = c.Lod == 0 ? lados * 2 : lados;
                var s = new Vector3[m];
                for (int k = 0; k < m; k++)
                {
                    float g = k * Mathf.PI * 2f / m, q = r[i] * (c.Lod == 0 && k % 2 == 1 ? 1f - hondo : 1f);
                    s[k] = p[i] + (lado * Mathf.Cos(g) + normal * Mathf.Sin(g)) * q;
                }
                an.Add(s);
            }
            var forma = MallasMil.Loft(an); forma.Curva = true;
            c.Pieza(forma, mat);
        }

        // Hoja carnosa: sección triangular que termina en punta.
        static void Penca(ConstructorGeo c, string mat, Vector3[] p, float ancho)
        {
            var d = p[p.Length - 1] - p[0];
            var lado = Vector3.Cross(Vector3.up, d);
            lado = lado.sqrMagnitude < 1e-6f ? Vector3.right : lado.normalized;
            var arriba = Vector3.Cross(d.normalized, lado).normalized;
            if (arriba.y < 0f) arriba = -arriba;
            var an = new Vector3[p.Length][];
            for (int i = 0; i < p.Length; i++)
            {
                float t = i / (float)(p.Length - 1), w = ancho * (i == p.Length - 1 ? 0.03f : t < 0.5f ? 0.7f + t : 1.4f - t * 1.3f);
                an[i] = new[] { p[i] - lado * w + arriba * w * 0.4f, p[i] - arriba * w * 0.35f, p[i] + lado * w + arriba * w * 0.4f };
            }
            var f = MallasMil.Loft(an, false); f.Curva = true; f.DosCaras = false;
            // tapa de la base
            int b = f.P(an[0][0]); f.P(an[0][1]); f.P(an[0][2]); f.Tri(b, b + 1, b + 2);
            c.Pieza(f, mat);
        }

        static void Huso(ConstructorGeo c, string mat, Vector3 a, Vector3 b, float r)
        {
            var d = b - a;
            c.Tubo(mat, new[] { a - d * 0.05f, a + d * 0.2f, a + d * 0.8f, b + d * 0.05f }, r, 7, r * 0.75f);
            c.Esfera(mat, b, Vector3.one * r * 0.8f, default, 7);
        }

        static void Flor(ConstructorGeo c, string mat, Vector3 p, float r, int petalos)
        {
            var f = new Forma { Curva = true };
            int n = c.Lod == 0 ? petalos : 4;
            int top = f.P(p + Vector3.up * r * 0.5f), bot = f.P(p - Vector3.up * r * 0.4f);
            for (int i = 0; i < n * 2; i++)
            {
                float g = i * Mathf.PI / n, q = i % 2 == 0 ? r * 1.4f : r * 0.6f;
                f.P(p + new Vector3(Mathf.Cos(g) * q, i % 2 == 0 ? r * 0.75f : r * 0.3f, Mathf.Sin(g) * q));
            }
            for (int i = 0; i < n * 2; i++)
            {
                int u = 2 + i, v = 2 + (i + 1) % (n * 2);
                f.Tri(top, v, u); f.Tri(bot, u, v);
            }
            c.Pieza(f.Orientar(), mat);
        }

        static void Espinas(ConstructorGeo c, Vector3 centro, Vector3 radios, int n, float largo, int clave)
        {
            if (c.Lod > 0) return;
            var az = c.Azar(clave + 500);
            var f = new Forma { DosCaras = true };
            for (int i = 0; i < n; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / n, r = Mathf.Sqrt(1f - y * y), g = i * 2.39996f + az.Azar(-0.2f, 0.2f);
                var d = new Vector3(Mathf.Cos(g) * r, y, Mathf.Sin(g) * r);
                var p = centro + Vector3.Scale(d, radios) * 0.93f;
                var x = Vector3.Cross(d, Vector3.up).normalized * largo * 0.12f;
                int b = f.P(p - x); f.P(p + x); f.P(p + d * largo);
                f.Tri(b, b + 1, b + 2);
                b = f.P(p - x); f.P(p + x); f.P(p + d * largo);
                f.Tri(b, b + 2, b + 1);
            }
            using (c.Fino()) c.Pieza(f, "hoja_seca");
        }
    }
}
