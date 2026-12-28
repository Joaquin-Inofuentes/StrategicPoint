using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cráteres de impacto. E: forma (simple|doble|pico|oblicuo|roto|inundado|meteorito|racimo|terrazas|rayos|hondo)
    [FamiliaMil("crater", "rocas")]
    public sealed class Familia_Crater : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "simple"), m1 = c.Mat("m1", "tierra"), m2 = c.Mat("m2", "barro"), piedra = c.Mat("m3", "piedra_oscura");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            var az = c.Azar(1);
            int clave = 7;

            // Anillo de revolución irregular: perfil (radio 0..1, altura) sobre elipse rx,rz. arco en grados.
            void Anillo(string mat, float cx, float cz, float rx, float rz, Vector2[] perfil, float ruido = 0.14f, float desde = 0f, float arco = 360f, int lados = 26)
            {
                bool todo = arco >= 359f;
                int n = lod == 0 ? lados : lod == 1 ? lados / 2 : 8, k = clave++;
                int cols = todo ? n : n + 1, m = perfil.Length;
                var forma2 = new Forma { Curva = true };
                for (int i = 0; i < cols; i++)
                {
                    var v = G.Eje(Vector3.up, desde + arco * i / n) * Vector3.forward;
                    float rr = 1f + ruido * G.Ruido(v * 2.7f, f.Semilla + k), ry = 1f + ruido * 2.2f * G.Ruido(v * 4.1f, f.Semilla + k + 9);
                    float punta = !todo && (i == 0 || i == cols - 1) ? 0.35f : 1f;
                    for (int j = 0; j < m; j++) forma2.P(new Vector3(cx + v.x * perfil[j].x * rx * rr, perfil[j].y * ry * punta, cz + v.z * perfil[j].x * rz * rr));
                }
                for (int i = 0; i < (todo ? n : n); i++)
                {
                    int i1 = todo ? (i + 1) % n : i + 1;
                    for (int j = 0; j < m; j++)
                    {
                        int j1 = (j + 1) % m;
                        forma2.Cuad(i * m + j, i * m + j1, i1 * m + j1, i1 * m + j);
                    }
                }
                if (!todo)
                    for (int j = 1; j + 1 < m; j++) { forma2.Tri(0, j + 1, j); int u = (cols - 1) * m; forma2.Tri(u, u + j, u + j + 1); }
                forma2.Orientar();
                c.Pieza(forma2, mat);
            }
            // Borde: de adentro (bajo) a la cresta y de ahí al suelo. La sección cierra por abajo.
            Vector2[] Borde(float alto, float interior = 0.45f, float cresta = 0.7f) => new[] {
                new Vector2(interior, 0f), new Vector2(Mathf.Lerp(interior, cresta, 0.45f), alto * 0.45f), new Vector2(cresta - 0.05f, alto * 0.95f),
                new Vector2(cresta + 0.04f, alto), new Vector2(Mathf.Lerp(cresta, 1f, 0.45f), alto * 0.4f), new Vector2(1f, 0f) };
            void Fondo(float cx, float cz, float rx, float rz, string mat = null, float alto = 0.07f)
            {
                int k = clave++;
                c.Pieza(Disco(rx, rz, alto, lod == 0 ? 20 : lod == 1 ? 10 : 8, f.Semilla + k), mat ?? m2, new Vector3(cx, 0f, cz));
            }
            void Piedra(float x, float y, float z, float s, string mat = null)
            {
                int k = clave++;
                c.Roca(mat ?? piedra, new Vector3(x, y + s * 0.3f, z), new Vector3(s, s * 0.7f, s * 0.85f), k, 0.3f, new Vector3(0f, k * 77f, 0f), 0.5f, 0);
            }
            void Eyecta(int n, float r0, float r1, float s)
            {
                for (int i = 0; i < n; i++)
                {
                    var v = G.Eje(Vector3.up, i * 360f / n + az.Azar(-12f, 12f)) * Vector3.forward;
                    float t = az.Azar(r0, r1);
                    using (c.Detalle()) Piedra(v.x * w * 0.5f * t, 0f, v.z * d * 0.5f * t, s * az.Azar(0.5f, 1.3f));
                }
            }
            float a = w * 0.5f, b = d * 0.5f;

            if (forma == "simple")
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h));
                Fondo(0f, 0f, a * 0.55f, b * 0.55f);
                Eyecta(10, 0.85f, 1.1f, w * 0.035f);
            }
            else if (forma == "doble")
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h * 0.6f, 0.62f, 0.8f));
                Anillo(m2, 0f, 0f, a * 0.55f, b * 0.55f, Borde(h, 0.35f, 0.68f), 0.12f, 0f, 360f, 20);
                Fondo(0f, 0f, a * 0.68f, b * 0.68f);
                Eyecta(8, 0.9f, 1.05f, w * 0.03f);
            }
            else if (forma == "pico")
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h * 0.55f, 0.55f, 0.74f));
                Fondo(0f, 0f, a * 0.65f, b * 0.65f);
                c.Roca(piedra, new Vector3(0f, h * 0.45f, 0f), new Vector3(a * 0.2f, h * 0.85f, b * 0.2f), 33, 0.3f, default, 0.5f, 2);
                Eyecta(9, 0.2f, 0.42f, w * 0.03f);
            }
            else if (forma == "oblicuo")
            {
                Anillo(m1, -w * 0.08f, 0f, a * 0.82f, b, Borde(h * 0.45f));
                Anillo(m1, w * 0.04f, 0f, a * 0.82f, b * 1.04f, Borde(h, 0.6f, 0.78f), 0.2f, 20f, 140f, 16);
                Fondo(-w * 0.08f, 0f, a * 0.46f, b * 0.56f);
                for (int i = 0; i < 12; i++) using (c.Detalle()) Piedra(a * (0.7f + i % 4 * 0.14f), 0f, (i / 4 - 1) * b * (0.2f + i % 4 * 0.12f), w * 0.025f * (1.3f - i % 4 * 0.2f));
            }
            else if (forma == "roto")
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h), 0.18f, 215f, 260f, 22);
                Fondo(0f, 0f, a * 0.6f, b * 0.6f);
                for (int i = 0; i < 9; i++) Piedra(az.Azar(-0.3f, 0.2f) * w, 0f, -b * az.Azar(0.6f, 1f), w * az.Azar(0.025f, 0.06f));
                c.Tubo("oxido", new[] { new Vector3(-a * 0.2f, 0.02f, 0f), new Vector3(0f, h * 0.7f, b * 0.1f), new Vector3(a * 0.15f, h * 1.1f, b * 0.15f) }, w * 0.012f, 5);
            }
            else if (forma == "inundado")
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h, 0.5f, 0.7f), 0.1f);
                Fondo(0f, 0f, a * 0.63f, b * 0.63f, "agua", h * 0.4f);
                using (c.Detalle())
                    for (int i = 0; i < 14; i++)
                    {
                        float x = -a * 0.45f + (i % 5) * a * 0.07f, z = b * 0.1f + (i / 5) * b * 0.12f, alto = h * az.Azar(0.9f, 1.8f);
                        c.Tubo("hoja_seca", new[] { new Vector3(x, 0f, z), new Vector3(x + 0.05f, alto, z) }, 0.02f, 3, 0.005f);
                    }
                Eyecta(6, 0.9f, 1.05f, w * 0.035f);
            }
            else if (forma == "meteorito")
            {
                Anillo(m2, 0f, 0f, a, b, Borde(h * 0.6f, 0.4f, 0.68f), 0.2f);
                Fondo(0f, 0f, a * 0.5f, b * 0.5f, "asfalto");
                c.Roca(piedra, new Vector3(0f, h * 0.45f, 0f), new Vector3(a * 0.3f, h * 0.7f, b * 0.26f), 44, 0.35f, new Vector3(0f, 30f, 25f), 0.7f, 2, 2.4f);
                using (c.Detalle())
                    for (int i = 0; i < 5; i++) { var v = G.Eje(Vector3.up, i * 72f) * Vector3.forward; c.Esfera("luz_ambar", new Vector3(v.x * a * 0.32f, 0.07f, v.z * b * 0.3f), new Vector3(w * 0.02f, 0.04f, w * 0.02f), default, 6); }
                Eyecta(9, 0.9f, 1.15f, w * 0.04f);
            }
            else if (forma == "racimo")
            {
                Anillo(m1, -w * 0.2f, -d * 0.08f, w * 0.3f, d * 0.4f, Borde(h));
                Anillo(m1, w * 0.26f, -d * 0.2f, w * 0.22f, d * 0.28f, Borde(h * 0.75f), 0.14f, 0f, 360f, 20);
                Anillo(m1, w * 0.16f, d * 0.27f, w * 0.17f, d * 0.22f, Borde(h * 0.55f), 0.14f, 0f, 360f, 18);
                Fondo(-w * 0.2f, -d * 0.08f, w * 0.17f, d * 0.23f); Fondo(w * 0.26f, -d * 0.2f, w * 0.12f, d * 0.15f); Fondo(w * 0.16f, d * 0.27f, w * 0.09f, d * 0.12f);
                Eyecta(8, 0.8f, 1f, w * 0.025f);
            }
            else if (forma == "terrazas")
            {
                Anillo(m1, 0f, 0f, a, b, new[] { new Vector2(0.34f, 0f), new Vector2(0.38f, h * 0.2f), new Vector2(0.5f, h * 0.22f), new Vector2(0.54f, h * 0.55f), new Vector2(0.66f, h * 0.58f), new Vector2(0.7f, h), new Vector2(0.8f, h), new Vector2(1f, 0f) }, 0.08f);
                Fondo(0f, 0f, a * 0.4f, b * 0.4f, piedra);
                Eyecta(8, 0.9f, 1.05f, w * 0.03f);
            }
            else if (forma == "rayos")
            {
                Anillo(m1, 0f, 0f, a * 0.55f, b * 0.55f, Borde(h));
                Fondo(0f, 0f, a * 0.32f, b * 0.32f);
                for (int i = 0; i < 7; i++)
                {
                    float g = i * 360f / 7f + az.Azar(-10f, 10f), largo = az.Azar(0.75f, 1f);
                    var v = G.Eje(Vector3.up, g) * Vector3.forward; var l = new Vector3(v.z, 0f, -v.x);
                    Vector3 p0 = new Vector3(v.x * a * 0.4f, 0f, v.z * b * 0.4f), p1 = new Vector3(v.x * a * largo, 0.01f, v.z * b * largo);
                    c.Tubo(m2, new[] { p0 + l * w * 0.012f, Vector3.Lerp(p0, p1, 0.5f), p1 }, w * 0.04f, 5, w * 0.005f);
                    using (c.Detalle()) Piedra(p1.x, 0f, p1.z, w * 0.025f);
                }
            }
            else   // hondo: cono alto de paredes empinadas con estacas alrededor
            {
                Anillo(m1, 0f, 0f, a, b, Borde(h, 0.3f, 0.55f), 0.1f);
                Fondo(0f, 0f, a * 0.38f, b * 0.38f, "goma");
                for (int i = 0; i < 9; i++)
                {
                    var v = G.Eje(Vector3.up, i * 40f) * Vector3.forward;
                    c.Caja("madera_oscura", new Vector3(v.x * a * 0.92f, h * 0.4f, v.z * b * 0.92f), new Vector3(0.14f, h * 0.8f, 0.14f), 0.02f, new Vector3(v.z * 14f, i * 40f, -v.x * 14f));
                }
            }
        }

        // Disco bajo irregular (fondo del cráter o charco).
        static Forma Disco(float rx, float rz, float alto, int n, int semilla)
        {
            var f = new Forma { Curva = true };
            for (int a = 0; a < 2; a++)
                for (int i = 0; i < n; i++)
                {
                    var v = G.Eje(Vector3.up, i * 360f / n) * Vector3.forward;
                    float r = 1f + 0.12f * G.Ruido(v * 3f, semilla);
                    f.P(new Vector3(v.x * rx * r, a * alto, v.z * rz * r));
                }
            int c0 = f.P(Vector3.zero), c1 = f.P(new Vector3(0f, alto, 0f));
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                f.Cuad(i, j, n + j, n + i); f.Tri(c0, j, i); f.Tri(c1, n + i, n + j);
            }
            return f.Orientar();
        }
    }
}
