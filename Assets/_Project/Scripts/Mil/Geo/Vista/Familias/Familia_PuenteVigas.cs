using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Puentes de vigas y reticulados (a lo largo de X). E: tipo (viga|cajon|pratt|joroba|bajo|bailey|caballete|cubierto|atirantado|pontones|levadizo), n
    [FamiliaMil("puente_vigas", "vial")]
    public sealed class Familia_PuenteVigas : IFamiliaGeo
    {
        ConstructorGeo c;
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float x, float y) => new Vector2(x, y);

        void Barra(string m, Vector3 a, Vector3 b, float r) => c.Tubo(m, new[] { a, b }, r, 4);

        void Baranda(string m, float x0, float x1, float y, float z, int n)
        {
            using (c.Detalle())
                for (int s = -1; s <= 1; s += 2)
                {
                    Barra(m, V(x0, y + 1f, s * z), V(x1, y + 1f, s * z), 0.08f);
                    Barra(m, V(x0, y + 0.55f, s * z), V(x1, y + 0.55f, s * z), 0.05f);
                    for (int i = 0; i <= n; i++) { float x = Mathf.Lerp(x0, x1, i / (float)n); Barra(m, V(x, y - 0.05f, s * z), V(x, y + 1.02f, s * z), 0.07f); }
                }
        }

        void Losa(string hor, string piso, float L, float y, float W)
        {
            c.Caja(hor, V(0f, y - 0.2f, 0f), V(L, 0.4f, W), 0.05f);
            c.Caja(piso, V(0f, y + 0.03f, 0f), V(L, 0.08f, W - 0.8f), 0.01f);
        }

        void Estribos(string m, float L, float y, float W, float ancho)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                c.Caja(m, V(s * (L - ancho) * 0.5f, y * 0.5f, 0f), V(ancho, y, W), 0.1f);
                c.ColisionCaja(V(s * (L - ancho) * 0.5f, y * 0.5f, 0f), V(ancho, y, W));
            }
        }

        // Cercha a cada lado: alturas por nudo; diagonales hacia el centro (Pratt) o en zigzag (Warren).
        void Cercha(string m, float x0, float x1, float y, float z, int n, Func<int, float> alto, bool zigzag, float r)
        {
            float p = (x1 - x0) / n;
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < n; i++)
                {
                    float a = x0 + p * i, b = a + p;
                    var A = V(a, y, s * z); var B = V(b, y, s * z);
                    var Ta = V(a, y + alto(i), s * z); var Tb = V(b, y + alto(i + 1), s * z);
                    Barra(m, A, B, r);
                    Barra(m, Ta, Tb, r * 1.2f);
                    if (alto(i) > 0.05f) Barra(m, A, Ta, r * 0.8f);
                    if (i == n - 1 && alto(n) > 0.05f) Barra(m, B, Tb, r * 0.8f);
                    bool sube = zigzag ? i % 2 == 0 : i < n / 2;
                    using (c.Detalle()) Barra(m, sube ? A : Ta, sube ? Tb : B, r * 0.7f);
                }
        }

        public void Armar(FichaGeo f, ConstructorGeo cons, int lod)
        {
            c = cons;
            string tipo = f.S("tipo", "viga");
            int n = f.I("n", 3);
            float L = f.Ancho, H = f.Alto, W = f.Fondo, hL = L * 0.5f;
            string hor = c.Mat("m1", "hormigon"), met = c.Mat("m2", "acero"), piso = c.Mat("m3", "asfalto");

            if (tipo == "viga" || tipo == "cajon")
            {
                bool cajon = tipo == "cajon";
                float y = H - 1.05f, luz = L / n;
                Losa(hor, piso, L, y, W);
                Estribos(hor, L, y - 0.35f, W + 0.2f, 1.2f);
                for (int i = 1; i < n; i++)
                {
                    float x = -hL + luz * i;
                    if (cajon)
                    {
                        var k = new[] { P(-0.7f, 0f), P(0.7f, 0f), P(0.5f, 0.6f), P(1.5f, y - 1f), P(-1.5f, y - 1f), P(-0.5f, 0.6f) };
                        c.Extrusion(hor, V(x, 0f, 0f), k, W * 0.55f, default, 0.08f);
                    }
                    else
                    {
                        for (int s = -1; s <= 1; s += 2) c.Cilindro(hor, V(x, (y - 1.2f) * 0.5f, s * W * 0.27f), 0.5f, y - 1.2f, default, 14);
                        c.Caja(hor, V(x, y - 1.1f, 0f), V(1.2f, 0.45f, W * 0.95f), 0.08f);
                        c.Caja(hor, V(x, 0.15f, 0f), V(1.6f, 0.3f, W * 0.85f), 0.05f);
                    }
                }
                if (cajon)
                {
                    c.Caja(hor, V(0f, y - 0.75f, 0f), V(L - 0.4f, 0.8f, W * 0.55f), 0.18f);
                    for (int s = -1; s <= 1; s += 2) c.Caja(hor, V(0f, y + 0.4f, s * (W * 0.5f - 0.2f)), V(L, 0.85f, 0.35f), 0.12f);
                }
                else
                {
                    for (int k = -1; k <= 1; k++)
                    {
                        float z = k * W * 0.36f;
                        c.Caja(met, V(0f, y - 0.65f, z), V(L - 0.6f, 0.55f, 0.14f), 0.02f);
                        c.Caja(met, V(0f, y - 0.9f, z), V(L - 0.6f, 0.08f, 0.45f), 0.01f);
                    }
                    Baranda(met, -hL + 0.1f, hL - 0.1f, y, W * 0.5f - 0.15f, Mathf.RoundToInt(L / 2.2f));
                }
                c.ColisionCaja(V(0f, y - 0.2f, 0f), V(L, 0.5f, W));
            }
            else if (tipo == "pratt" || tipo == "joroba" || tipo == "bajo")
            {
                float y = tipo == "bajo" ? H - 1.2f : H * 0.2f + 0.3f;
                Losa(met, piso, L, y, W);
                Estribos(hor, L, y - 0.35f, W + 0.5f, 1.4f);
                float z = W * 0.5f - 0.1f;
                if (tipo == "bajo")
                {
                    // reticulado por debajo del tablero (cordón superior a nivel de losa)
                    float hondo = y - 1.6f, xa = -hL + 1.4f, xb = hL - 1.4f;
                    Cercha(met, xa, xb, y - 0.35f, z - 0.3f, n, i => i == 0 || i == n ? -0.01f : -hondo * Mathf.Lerp(0.55f, 1f, Mathf.Sin(Mathf.PI * i / n)), false, 0.13f);
                    using (c.Detalle())
                        for (int i = 1; i < n; i++)
                        {
                            float x = Mathf.Lerp(xa, xb, i / (float)n), yb = y - 0.35f - hondo * Mathf.Lerp(0.55f, 1f, Mathf.Sin(Mathf.PI * i / n));
                            Barra(met, V(x, yb, -z + 0.3f), V(x, yb, z - 0.3f), 0.09f);
                        }
                    Baranda(met, -hL + 0.1f, hL - 0.1f, y, z, Mathf.RoundToInt(L / 2.4f));
                }
                else
                {
                    float alto = H - y;
                    bool jor = tipo == "joroba";
                    Func<int, float> h = i => i == 0 || i == n ? 0f : jor ? alto * Mathf.Lerp(0.5f, 1f, Mathf.Sin(Mathf.PI * i / n)) : alto;
                    Cercha(met, -hL + 0.3f, hL - 0.3f, y, z, n, h, jor, 0.14f);
                    float p = (L - 0.6f) / n;
                    using (c.Detalle())
                        for (int i = 1; i < n; i++)
                        {
                            float x = -hL + 0.3f + p * i;
                            Barra(met, V(x, y + h(i), -z), V(x, y + h(i), z), 0.1f);
                            if (i < n - 1) Barra(met, V(x, y + h(i), -z), V(x + p, y + h(i + 1), z), 0.05f);
                        }
                }
                c.ColisionCaja(V(0f, y - 0.2f, 0f), V(L, 0.5f, W));
            }
            else if (tipo == "bailey")
            {
                float y = H - 1.5f;
                c.Caja("madera", V(0f, y, 0f), V(L, 0.16f, W - 0.5f), 0.02f);
                using (c.Detalle())
                    for (int i = 0; i < n * 4; i++) c.Caja("madera", V(-hL + L * (i + 0.5f) / (n * 4), y + 0.11f, 0f), V(L / (n * 4) * 0.7f, 0.07f, W - 0.7f), 0.01f);
                for (int i = 0; i <= n; i++) Barra(met, V(-hL + 0.15f + i * (L - 0.3f) / n, y - 0.2f, -W * 0.5f), V(-hL + 0.15f + i * (L - 0.3f) / n, y - 0.2f, W * 0.5f), 0.13f);
                for (int i = 0; i < n; i++)
                {
                    float a = -hL + i * L / n, p = L / n;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = s * (W * 0.5f - 0.12f), y0 = y - 0.2f, y1 = y + 1.45f;
                        Barra(met, V(a, y0, z), V(a + p, y0, z), 0.09f); Barra(met, V(a, y1, z), V(a + p, y1, z), 0.09f);
                        Barra(met, V(a + 0.08f, y0, z), V(a + 0.08f, y1, z), 0.07f); Barra(met, V(a + p - 0.08f, y0, z), V(a + p - 0.08f, y1, z), 0.07f);
                        using (c.Detalle())
                        {
                            Barra(met, V(a, y0, z), V(a + p * 0.5f, y1, z), 0.05f); Barra(met, V(a + p * 0.5f, y1, z), V(a + p, y0, z), 0.05f);
                            Barra(met, V(a, y1, z), V(a + p * 0.5f, y0, z), 0.05f); Barra(met, V(a + p * 0.5f, y0, z), V(a + p, y1, z), 0.05f);
                        }
                    }
                }
                Estribos("tierra", L, y - 0.25f, W + 0.4f, 1.6f);
                c.ColisionCaja(V(0f, y, 0f), V(L, 0.3f, W));
            }
            else if (tipo == "caballete")
            {
                float y = H - 1.05f;
                for (int i = 0; i <= n; i++)
                {
                    float x = -hL + 0.3f + i * (L - 0.6f) / n;
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo("madera_oscura", new[] { V(x, 0f, s * W * 0.55f), V(x, y - 0.2f, s * W * 0.36f) }, 0.15f, 7);
                        using (c.Detalle()) c.Tubo("madera_oscura", new[] { V(x, 0.3f, s * W * 0.53f), V(x, y - 0.4f, -s * W * 0.36f) }, 0.07f, 5);
                    }
                    c.Caja("madera_oscura", V(x, y - 0.25f, 0f), V(0.3f, 0.26f, W), 0.03f);
                }
                for (int s = -1; s <= 1; s += 2) c.Caja("madera_oscura", V(0f, y - 0.1f, s * W * 0.34f), V(L, 0.2f, 0.22f), 0.02f);
                int t = Mathf.RoundToInt(L / 1.15f);
                for (int i = 0; i < t; i++) c.Caja("madera", V(-hL + L * (i + 0.5f) / t, y + 0.04f, 0f), V(L / t * 0.9f, 0.1f, W), 0.012f);
                Baranda("madera", -hL + 0.15f, hL - 0.15f, y + 0.05f, W * 0.5f - 0.1f, n * 2);
                c.ColisionCaja(V(0f, y - 0.1f, 0f), V(L, 0.4f, W));
            }
            else if (tipo == "cubierto")
            {
                float y = H * 0.18f + 0.2f, al = H * 0.5f;
                string mad = c.Mat("m2", "madera"), techo = c.Mat("m3", "madera_oscura");
                Estribos(hor, L, y - 0.15f, W + 0.6f, 1.8f);
                c.Caja(techo, V(0f, y, 0f), V(L, 0.35f, W), 0.04f);
                int v = Mathf.RoundToInt(L / 2.4f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * (W * 0.5f - 0.1f);
                    c.Caja(mad, V(0f, y + 0.75f, z), V(L, 1.2f, 0.14f), 0.02f);
                    c.Caja(mad, V(0f, y + al, z), V(L, 0.3f, 0.2f), 0.03f);
                    for (int i = 0; i <= v; i++) c.Caja(techo, V(-hL + 0.12f + i * (L - 0.24f) / v, y + al * 0.5f, z + s * 0.04f), V(0.22f, al, 0.22f), 0.02f);
                    using (c.Detalle())
                        for (int i = 0; i < v; i++) Barra(mad, V(-hL + i * L / v, y + 1.3f, z), V(-hL + (i + 1) * L / v, y + al, z), 0.08f);
                }
                float alt = H - y - al, ang = Mathf.Atan2(alt, W * 0.5f) * Mathf.Rad2Deg, largo = Mathf.Sqrt(alt * alt + W * W * 0.25f) + 0.5f;
                for (int s = -1; s <= 1; s += 2) c.Caja(techo, V(0f, y + al + alt * 0.5f, s * W * 0.26f), V(L + 0.6f, 0.16f, largo), 0.02f, V(s * ang, 0f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    var k = new[] { P(-W * 0.5f, 0f), P(W * 0.5f, 0f), P(0f, alt) };
                    c.Extrusion(mad, V(s * (hL - 0.1f), y + al, 0f), k, 0.14f, V(0f, 90f, 0f), 0f);
                }
                c.ColisionCaja(V(0f, y, 0f), V(L, 0.35f, W));
            }
            else if (tipo == "atirantado")
            {
                float y = H * 0.18f + 0.3f;
                Losa(hor, piso, L, y, W);
                Estribos(hor, L, y - 0.35f, W + 0.3f, 1.2f);
                c.Caja(hor, V(0f, 0.2f, 0f), V(2.4f, 0.4f, W + 2f), 0.08f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float z = s * (W * 0.5f + 0.35f);
                    c.Tubo(hor, new[] { V(0f, 0.2f, z + s * 0.4f), V(0f, y, z), V(0f, H, s * 0.35f) }, 0.45f, 8, 0.28f);
                    for (int i = 1; i <= n; i++)
                        for (int d = -1; d <= 1; d += 2)
                            Barra(met, V(0f, Mathf.Lerp(H * 0.62f, H - 0.4f, i / (float)n), s * Mathf.Lerp(W * 0.4f, 0.4f, i / (float)n)), V(d * hL * 0.92f * i / n, y - 0.1f, s * (W * 0.5f - 0.15f)), 0.07f);
                }
                c.Caja(hor, V(0f, H - 0.15f, 0f), V(0.7f, 0.4f, 1.2f), 0.08f);
                c.Caja(hor, V(0f, y - 0.6f, 0f), V(0.9f, 0.45f, W + 1f), 0.08f);
                Baranda(met, -hL + 0.1f, hL - 0.1f, y, W * 0.5f - 0.15f, Mathf.RoundToInt(L / 3f));
                c.ColisionCaja(V(0f, y - 0.2f, 0f), V(L, 0.5f, W));
            }
            else if (tipo == "pontones")
            {
                float y = H - 1.05f;
                string casco = c.Mat("m2", "pintura_verde"), mad = c.Mat("m3", "madera");
                for (int i = 0; i < n; i++)
                {
                    float x = -hL + L * (i + 0.5f) / n;
                    var sec = new Vector3[5][];
                    for (int k = 0; k < 5; k++)
                    {
                        float z = Mathf.Lerp(-W * 0.95f, W * 0.95f, k / 4f), a = (k == 0 || k == 4 ? 0.25f : 1f) * L / n * 0.3f, piso0 = k == 0 || k == 4 ? y * 0.5f : 0f;
                        sec[k] = new[] { V(-a, y - 0.3f, z), V(a, y - 0.3f, z), V(a * 0.7f, piso0, z), V(-a * 0.7f, piso0, z) };
                    }
                    c.Loft(casco, sec, V(x, 0f, 0f));
                    using (c.Detalle())
                        for (int s = -1; s <= 1; s += 2) c.Toro("goma", V(x, y - 0.25f, s * W * 0.72f), 0.28f, 0.09f, default, 12, 5);
                }
                for (int i = 0; i < n * 2; i++) c.Caja(mad, V(-hL + L * (i + 0.5f) / (n * 2), y - 0.05f, 0f), V(L / (n * 2) - 0.05f, 0.18f, W), 0.02f);
                for (int s = -1; s <= 1; s += 2) c.Caja(casco, V(0f, y - 0.2f, s * W * 0.4f), V(L, 0.2f, 0.2f), 0.03f);
                Baranda(casco, -hL + 0.1f, hL - 0.1f, y, W * 0.5f - 0.1f, n * 2);
                c.ColisionCaja(V(0f, y - 0.15f, 0f), V(L, 0.4f, W));
            }
            else // levadizo: dos torres y un tramo central izado
            {
                float y = H * 0.14f + 0.3f, xt = L * 0.22f, izado = y + H * 0.34f, z = W * 0.5f - 0.1f;
                Estribos(hor, L, y - 0.35f, W + 0.4f, 1.3f);
                for (int d = -1; d <= 1; d += 2)
                {
                    float largo = hL - xt;
                    c.Caja(met, V(d * (xt + largo * 0.5f), y - 0.2f, 0f), V(largo, 0.4f, W), 0.04f);
                    c.Caja(hor, V(d * (xt + 0.6f), (y - 0.4f) * 0.5f, 0f), V(1.6f, y - 0.4f, W + 1f), 0.12f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int k = 0; k <= 1; k++) Barra(met, V(d * (xt + 0.15f + k * 1.3f), y - 0.5f, s * (z + 0.35f)), V(d * (xt + 0.15f + k * 1.3f), H, s * (z + 0.35f)), 0.17f);
                        using (c.Detalle())
                            for (int i = 0; i < 6; i++)
                            {
                                float y0 = y + i * (H - y) / 6f, y1 = y0 + (H - y) / 6f;
                                Barra(met, V(d * (xt + 0.15f), y0, s * (z + 0.35f)), V(d * (xt + 1.45f), y1, s * (z + 0.35f)), 0.06f);
                                Barra(met, V(d * (xt + 0.15f), y1, s * (z + 0.35f)), V(d * (xt + 1.45f), y1, s * (z + 0.35f)), 0.06f);
                            }
                    }
                    c.Caja(met, V(d * (xt + 0.8f), H, 0f), V(1.8f, 0.45f, W + 1.1f), 0.08f);
                    for (int s = -1; s <= 1; s += 2) using (c.Detalle()) Barra(met, V(d * (xt + 0.15f), H, s * z), V(d * (xt - 0.25f), izado, s * z), 0.05f);
                }
                c.Caja(met, V(0f, izado - 0.2f, 0f), V(xt * 2f + 0.3f, 0.4f, W), 0.04f);
                c.Caja(piso, V(0f, izado + 0.03f, 0f), V(xt * 2f, 0.08f, W - 0.8f), 0.01f);
                for (int s = -1; s <= 1; s += 2) c.Caja(piso, V(s * (hL + xt) * 0.5f, y + 0.03f, 0f), V(hL - xt, 0.08f, W - 0.8f), 0.01f);
                Cercha(met, -xt + 0.15f, xt - 0.15f, izado, z, n, i => i == 0 || i == n ? 0f : 2f, true, 0.12f);
                // apoyo del tramo en las torres
                for (int d = -1; d <= 1; d += 2)
                    for (int s = -1; s <= 1; s += 2) Barra(met, V(d * (xt - 0.1f), izado - 0.2f, s * z), V(d * (xt + 0.2f), izado - 0.2f, s * (z + 0.35f)), 0.14f);
                c.ColisionCaja(V(0f, izado - 0.2f, 0f), V(xt * 2f, 0.4f, W));
            }
        }
    }
}
