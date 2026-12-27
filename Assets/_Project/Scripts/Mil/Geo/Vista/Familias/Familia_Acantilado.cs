using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Pared rocosa por estratos. E: forma (recto|escalonado|voladizo|concavo|esquina|espolon|pinaculo|canon|mesa|inclinado|derrumbe)
    [FamiliaMil("acantilado", "rocas")]
    public sealed class Familia_Acantilado : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "recto"), m1 = c.Mat("m1", "piedra"), m2 = c.Mat("m2", "piedra_oscura"), tapa = c.Mat("m3", "musgo");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            var az = c.Azar(1);
            int clave = 5;

            // Un estrato: losa de contorno irregular (superelipse con ruido) entre y0 e y1.
            void Estrato(string mat, float cx, float cz, float rx, float rz, float y0, float y1, float giro = 0f, float ruido = 0.16f, float angosta = 0.94f)
            {
                int n = lod == 0 ? 14 : lod == 1 ? 9 : 6, k = clave++;
                var q = G.Eje(Vector3.up, giro);
                var anillos = new Vector3[3][];
                for (int a = 0; a < 3; a++)
                {
                    float t = a == 0 ? 0f : a == 1 ? 0.18f : 1f;
                    float esc = a == 0 ? 0.93f : a == 1 ? 1f : angosta * 0.95f;
                    anillos[a] = new Vector3[n];
                    for (int i = 0; i < n; i++)
                    {
                        double g = i * Math.PI * 2 / n;
                        float cs = (float)Math.Cos(g), sn = (float)Math.Sin(g);
                        float r = 1f + ruido * G.Ruido(new Vector3(cs * 2.6f, sn * 2.6f, t * 0.4f), f.Semilla + k * 13) + (i % 2 == 0 ? ruido * 0.25f : -ruido * 0.25f);
                        var p = new Vector3(Mathf.Sign(cs) * Mathf.Pow(Mathf.Abs(cs), 0.55f) * rx * r * esc, 0f, Mathf.Sign(sn) * Mathf.Pow(Mathf.Abs(sn), 0.55f) * rz * r * esc);
                        p = q * p;
                        anillos[a][i] = new Vector3(cx + p.x, Mathf.Lerp(y0, y1, t), cz - p.z);
                    }
                }
                var forma2 = MallasMil.Loft(anillos); forma2.Curva = true;
                c.Pieza(forma2, mat);
            }
            // Pila de estratos; perfil(t) devuelve (cx, cz, rx, rz).
            void Pila(int n, float alto, Func<float, Vector4> perfil, float y = 0f, float giro = 0f)
            {
                float suma = 0f; var esp = new float[n];
                for (int i = 0; i < n; i++) { esp[i] = az.Azar(0.55f, 1.45f); suma += esp[i]; }
                for (int i = 0; i < n; i++)
                {
                    float e = esp[i] / suma * alto;
                    var v = perfil(i / (n - 1f));
                    float j = az.Azar(0.92f, 1.07f);
                    Estrato(i % 3 == 1 ? m2 : m1, v.x + az.Azar(-0.03f, 0.03f) * v.z, v.y, v.z * j, v.w * j, y, y + e + alto * 0.012f, giro);
                    y += e;
                }
            }
            void Bloque(Vector3 p, float r, int k) => c.Roca(k % 2 == 0 ? m1 : m2, p + new Vector3(0f, r * 0.35f, 0f), new Vector3(r, r * 0.75f, r * 0.9f), 50 + k, 0.3f, new Vector3(0f, k * 67f, 0f), 0.55f, 1);
            void Capa(float cx, float cz, float rx, float rz, float y) { using (c.Detalle()) Estrato(tapa, cx, cz, rx, rz, y - 0.05f, y + h * 0.03f, 0f, 0.3f, 0.85f); }
            void Col(float cx, float y, float cz, float sx, float sy, float sz) => c.ColisionCaja(new Vector3(cx, y, cz), new Vector3(sx, sy, sz));

            if (forma == "recto")
            {
                Pila(7, h, t => new Vector4(0f, -t * d * 0.08f, w * 0.48f, d * (0.45f - t * 0.1f)));
                Capa(0f, -d * 0.1f, w * 0.44f, d * 0.3f, h);
                for (int i = 0; i < 5; i++) Bloque(new Vector3(-w * 0.4f + i * w * 0.2f, 0f, d * 0.45f), h * 0.07f * (1f + i % 3 * 0.4f), i);
                Col(0f, h * 0.5f, 0f, w * 0.95f, h, d * 0.75f);
            }
            else if (forma == "escalonado")
            {
                for (int k = 0; k < 3; k++)
                {
                    float z = d * (0.25f - k * 0.25f), alto = h * (k + 1) / 3f;
                    Pila(2 + k * 2, alto, t => new Vector4((k - 1) * w * 0.07f, z - k * 0.01f, w * (0.48f - k * 0.08f), d * 0.24f));
                    Capa((k - 1) * w * 0.07f, z, w * (0.42f - k * 0.08f), d * 0.19f, alto);
                    Col(0f, alto * 0.5f, z, w * (0.9f - k * 0.16f), alto, d * 0.45f);
                }
            }
            else if (forma == "voladizo")
            {
                Pila(5, h * 0.72f, t => new Vector4(0f, -d * 0.28f + t * t * d * 0.1f, w * (0.36f + t * 0.06f), d * 0.22f));
                Pila(3, h * 0.28f, t => new Vector4(0f, d * (t * 0.04f), w * 0.49f, d * (0.46f + t * 0.03f)), h * 0.72f);
                Capa(0f, 0f, w * 0.44f, d * 0.4f, h);
                for (int i = 0; i < 3; i++) Bloque(new Vector3((i - 1) * w * 0.33f, 0f, d * 0.2f), h * (0.09f - i * 0.015f), i);
                Col(0f, h * 0.36f, -d * 0.25f, w * 0.75f, h * 0.72f, d * 0.45f); Col(0f, h * 0.86f, 0f, w, h * 0.28f, d * 0.9f);
            }
            else if (forma == "concavo")
            {
                for (int k = -2; k <= 2; k++)
                {
                    float x = k * w * 0.2f, z = k * k * d * 0.14f - d * 0.3f, alto = h * (k == 0 ? 0.85f : Mathf.Abs(k) == 1 ? 1f : 0.7f);
                    Pila(3, alto, t => new Vector4(x, z, w * 0.13f, d * (0.2f - t * 0.04f)), 0f, k * 22f);
                    Capa(x, z, w * 0.11f, d * 0.13f, alto);
                }
                for (int i = 0; i < 4; i++) Bloque(new Vector3((i - 1.5f) * w * 0.14f, 0f, -d * 0.05f), h * 0.06f, i);
                Col(0f, h * 0.45f, -d * 0.3f, w * 0.6f, h * 0.9f, d * 0.35f); Col(-w * 0.38f, h * 0.35f, d * 0.1f, w * 0.22f, h * 0.7f, d * 0.4f); Col(w * 0.38f, h * 0.35f, d * 0.1f, w * 0.22f, h * 0.7f, d * 0.4f);
            }
            else if (forma == "esquina")
            {
                Pila(7, h, t => new Vector4(-w * 0.04f, -d * 0.32f, w * (0.45f - t * 0.04f), d * 0.17f));
                Pila(5, h * 0.75f, t => new Vector4(-w * 0.34f, d * 0.12f, w * (0.15f - t * 0.02f), d * 0.35f));
                Capa(-w * 0.04f, -d * 0.32f, w * 0.38f, d * 0.12f, h); Capa(-w * 0.34f, d * 0.12f, w * 0.1f, d * 0.28f, h * 0.75f);
                for (int i = 0; i < 6; i++) Bloque(new Vector3(-w * 0.15f + i % 3 * w * 0.09f, 0f, -d * 0.1f + i / 3 * d * 0.14f), h * 0.055f, i);
                Col(0f, h * 0.5f, -d * 0.32f, w * 0.9f, h, d * 0.32f); Col(-w * 0.34f, h * 0.37f, d * 0.12f, w * 0.28f, h * 0.75f, d * 0.65f);
            }
            else if (forma == "espolon")
            {
                for (int k = 0; k < 4; k++)
                {
                    float z = -d * 0.36f + k * d * 0.24f, alto = h * (1f - k * 0.22f);
                    Pila(5 - k, alto, t => new Vector4(0f, z, w * (0.45f - k * 0.08f - t * 0.08f), d * 0.15f));
                    Capa(0f, z, w * (0.3f - k * 0.06f), d * 0.09f, alto);
                    if (k < 3) Col(0f, alto * 0.5f, z, w * (0.75f - k * 0.15f), alto, d * (k == 2 ? 0.45f : 0.26f));
                }
            }
            else if (forma == "pinaculo")
            {
                Pila(8, h * 0.86f, t => new Vector4(Mathf.Sin(t * 4f) * w * 0.05f, 0f, w * (0.3f - t * 0.16f), d * (0.3f - t * 0.16f)));
                Pila(2, h * 0.14f, t => new Vector4(-w * 0.03f, 0f, w * (0.22f - t * 0.05f), d * 0.2f), h * 0.86f);
                Pila(3, h * 0.3f, t => new Vector4(w * 0.3f, d * 0.12f, w * (0.18f - t * 0.06f), d * 0.18f));
                for (int i = 0; i < 7; i++) { var v = G.Eje(Vector3.up, i * 51f) * Vector3.forward; Bloque(new Vector3(v.x * w * 0.38f, 0f, v.z * d * 0.38f), w * 0.09f, i); }
                Col(0f, h * 0.5f, 0f, w * 0.4f, h, d * 0.4f);
            }
            else if (forma == "canon")
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    Pila(5, h * (s < 0 ? 1f : 0.82f), t => new Vector4(s * w * (0.32f + t * 0.04f), 0f, w * (0.18f - t * 0.04f), d * (0.47f - t * 0.04f)));
                    Capa(s * w * 0.36f, 0f, w * 0.11f, d * 0.38f, h * (s < 0 ? 1f : 0.82f));
                    Col(s * w * 0.33f, h * 0.41f, 0f, w * 0.32f, h * 0.82f, d * 0.9f);
                }
                for (int i = 0; i < 4; i++) Bloque(new Vector3((i % 2 == 0 ? -1f : 1f) * w * 0.12f, 0f, (i - 1.5f) * d * 0.22f), h * 0.055f, i);
            }
            else if (forma == "mesa")
            {
                Pila(3, h * 0.4f, t => new Vector4(0f, 0f, w * (0.48f - t * 0.13f), d * (0.48f - t * 0.13f)));
                Pila(4, h * 0.45f, t => new Vector4(0f, 0f, w * 0.31f, d * 0.31f), h * 0.4f);
                Estrato(m2, 0f, 0f, w * 0.37f, d * 0.37f, h * 0.84f, h, 0f, 0.1f, 1f);
                Capa(0f, 0f, w * 0.33f, d * 0.33f, h);
                for (int i = 0; i < 6; i++) { var v = G.Eje(Vector3.up, i * 60f + 20f) * Vector3.forward; Bloque(new Vector3(v.x * w * 0.44f, 0f, v.z * d * 0.44f), h * 0.07f, i); }
                Col(0f, h * 0.5f, 0f, w * 0.65f, h, d * 0.65f);
            }
            else if (forma == "inclinado")
            {
                // estratos buzando: losas inclinadas apoyadas unas en otras, altura creciente
                for (int i = 0; i < 6; i++)
                {
                    float t = i / 5f, x = Mathf.Lerp(-w * 0.34f, w * 0.34f, t), alto = h * (0.45f + 0.55f * t);
                    float zc = (i % 2 == 0 ? 0.04f : -0.04f) * d;
                    using (c.Deformar(v => new Vector3(v.x + v.y * 0.2f * w / h, v.y, v.z)))
                    {
                        Pila(2, alto, u => new Vector4(x - w * 0.09f, zc, w * (0.068f - u * 0.008f), d * (0.45f - t * 0.1f)));
                        Capa(x - w * 0.09f, zc, w * 0.05f, d * (0.34f - t * 0.08f), alto);
                    }
                }
                for (int i = 0; i < 4; i++) Bloque(new Vector3(-w * 0.45f + i * w * 0.06f, 0f, (i - 1.5f) * d * 0.25f), h * 0.07f, i);
                Col(0f, h * 0.35f, 0f, w * 0.8f, h * 0.7f, d * 0.7f);
            }
            else   // derrumbe: pared rota con cono de escombros
            {
                foreach (float s in new[] { -1f, 1f })
                {
                    Pila(4, h * (s < 0 ? 0.92f : 1f), t => new Vector4(s * w * (0.31f + t * 0.06f), -d * 0.28f, w * (0.19f - t * 0.06f), d * 0.2f));
                    Capa(s * w * 0.37f, -d * 0.28f, w * 0.1f, d * 0.14f, h * (s < 0 ? 0.92f : 1f));
                }
                Pila(2, h * 0.35f, t => new Vector4(0f, -d * 0.32f, w * 0.18f, d * 0.14f));
                for (int i = 0; i < 8; i++)
                {
                    float t = i / 7f;
                    Bloque(new Vector3(Mathf.Sin(i * 2.4f) * w * 0.22f * (0.3f + t), h * 0.1f * (1f - t) * (1f - t), -d * 0.2f + t * d * 0.65f), h * az.Azar(0.06f, 0.12f), i);
                }
                c.Roca(m1, new Vector3(0f, h * 0.1f, -d * 0.08f), new Vector3(w * 0.22f, h * 0.17f, d * 0.32f), 90, 0.42f, default, 0.4f, 2);
                Col(-w * 0.33f, h * 0.46f, -d * 0.28f, w * 0.34f, h * 0.92f, d * 0.38f); Col(w * 0.33f, h * 0.5f, -d * 0.28f, w * 0.34f, h, d * 0.38f); Col(0f, h * 0.15f, 0f, w * 0.35f, h * 0.3f, d * 0.6f);
            }
        }
    }
}
