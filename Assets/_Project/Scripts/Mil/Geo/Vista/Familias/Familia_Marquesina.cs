using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Aleros, pérgolas y marquesinas. Frente +Z.
    // E: tipo (pergola|cine|toldo|parada|mariposa|tunel|glorieta|tensores|capota|vela)
    [FamiliaMil("marquesina", "urbano_modular")]
    public sealed class Familia_Marquesina : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "pergola"), a = c.Mat("m1", "madera"), b = c.Mat("m2", "acero_oscuro"), m = c.Mat("m3", "hormigon"), extra = c.Mat("m4", "yeso");
            float an = f.Ancho, al = f.Alto, fo = f.Fondo, x = an * 0.5f, z = fo * 0.5f;

            void Poste(string mat, float px, float pz, float h, float r)
            {
                c.Tubo(mat, new[] { new Vector3(px, 0f, pz), new Vector3(px, h, pz) }, r, 8);
                using (c.Detalle()) c.Cilindro(mat, new Vector3(px, 0.08f, pz), r * 2f, 0.16f, default, 10);
                c.ColisionCapsula(new Vector3(px, h * 0.5f, pz), r, h);
            }
            // Franja de lona/chapa entre x0 y x1 siguiendo un perfil (z, y).
            void Pano(string mat, float x0, float x1, Vector2[] perfil, float grosor = 0.03f)
            {
                var g = new Vector3[2, perfil.Length];
                for (int k = 0; k < perfil.Length; k++) { g[0, k] = new Vector3(x0, perfil[k].y, perfil[k].x); g[1, k] = new Vector3(x1, perfil[k].y, perfil[k].x); }
                c.Lamina(mat, g, default, default, grosor);
            }
            void Muro(float zz, float h)
            {
                c.Caja(m, new Vector3(0f, h * 0.5f, zz), new Vector3(an + 0.2f, h, 0.24f), 0.025f);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, zz), new Vector3(an + 0.2f, h, 0.24f));
            }

            if (tipo == "pergola")
            {
                float h = al - 0.3f;
                for (int i = 0; i < 3; i++)
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float px = (i - 1) * (x - 0.15f);
                        c.Caja(a, new Vector3(px, h * 0.5f, s * (z - 0.25f)), new Vector3(0.16f, h, 0.16f), 0.025f);
                        c.Caja(m, new Vector3(px, 0.1f, s * (z - 0.25f)), new Vector3(0.3f, 0.2f, 0.3f), 0.04f);
                    }
                for (int s = -1; s <= 1; s += 2) c.Caja(a, new Vector3(0f, h + 0.06f, s * (z - 0.25f)), new Vector3(an + 0.3f, 0.2f, 0.12f), 0.03f);
                int n = Mathf.RoundToInt(an / 0.5f);
                for (int i = 0; i <= n; i++) c.Caja(a, new Vector3(-x + i * an / n, h + 0.22f, 0f), new Vector3(0.08f, 0.14f, fo + 0.1f), 0.02f);
                using (c.Detalle())
                    for (int i = 0; i < 2; i++)
                    {
                        float px = (i == 0 ? -1f : 1f) * (x - 0.15f);
                        c.Tubo("hoja", new[] { new Vector3(px + 0.1f, 0f, -z + 0.25f), new Vector3(px - 0.1f, h * 0.5f, -z + 0.34f), new Vector3(px + 0.1f, h * 0.85f, -z + 0.2f), new Vector3(px * 0.6f, h + 0.33f, -z * 0.3f), new Vector3(px * 0.2f, h + 0.33f, z * 0.3f) }, 0.09f, 6, 0.03f);
                    }
                c.ColisionCaja(new Vector3(0f, h + 0.15f, 0f), new Vector3(an, 0.3f, fo));
                c.ColisionCaja(new Vector3(-x + 0.15f, h * 0.5f, 0f), new Vector3(0.18f, h, fo - 0.3f));
                c.ColisionCaja(new Vector3(x - 0.15f, h * 0.5f, 0f), new Vector3(0.18f, h, fo - 0.3f));
            }
            else if (tipo == "cine")
            {
                float zm = -z, y = al * 0.52f;
                Muro(zm, al);
                c.Extrusion(a, new Vector3(0f, y, 0f), new[] { new Vector2(-x, zm), new Vector2(x, zm), new Vector2(x, z - 0.9f), new Vector2(0f, z), new Vector2(-x, z - 0.9f) }, 0.75f, new Vector3(90f, 0f, 0f), 0.05f);
                for (int i = 0; i < 11; i++)
                {
                    float px = -x + 0.2f + i * (an - 0.4f) / 10f, pz = z - 0.9f * Mathf.Abs(px) / x;
                    using (c.Detalle()) c.Esfera("luz_ambar", new Vector3(px, y - 0.3f, pz + 0.02f), Vector3.one * 0.07f, default, 6);
                }
                // Cartel vertical sobre la marquesina.
                c.Caja(b, new Vector3(0f, y + (al - y) * 0.6f, zm + 0.35f), new Vector3(0.8f, al - y, 0.3f), 0.1f);
                for (int i = 0; i < 4; i++) c.Caja("luz_ambar", new Vector3(0f, y + 0.75f + i * (al - y - 0.6f) / 4f, zm + 0.52f), new Vector3(0.4f, (al - y) * 0.13f, 0.05f), 0.015f);
                c.Caja(b, new Vector3(0f, 1.1f, zm + 0.16f), new Vector3(an * 0.4f, 2.2f, 0.1f), 0.02f);
                c.ColisionCaja(new Vector3(0f, y, 0f), new Vector3(an, 0.75f, fo));
            }
            else if (tipo == "toldo")
            {
                float zm = -z, y0 = al - 0.45f, y1 = al - 1.25f;
                Muro(zm, al);
                c.Caja(b, new Vector3(0f, (y1 - 0.2f) * 0.5f, zm + 0.13f), new Vector3(an * 0.8f, y1 - 0.2f, 0.06f), 0.015f);
                using (c.Detalle()) for (int i = -1; i <= 1; i++) c.Caja(m, new Vector3(i * an * 0.27f, (y1 - 0.2f) * 0.5f, zm + 0.17f), new Vector3(0.09f, y1 - 0.2f, 0.05f), 0.01f);
                const int n = 9;
                float w = an / n;
                var perfil = new[] { new Vector2(zm + 0.12f, y0), new Vector2(zm + fo * 0.35f, y0 - 0.15f), new Vector2(zm + fo * 0.7f, y0 - 0.43f), new Vector2(zm + fo, y1), new Vector2(zm + fo + 0.02f, y1 - 0.28f) };
                for (int i = 0; i < n; i++) Pano(i % 2 == 0 ? a : extra, -x + i * w, -x + (i + 1) * w + 0.005f, perfil);
                c.Tubo(b, new[] { new Vector3(-x, y1, zm + fo), new Vector3(x, y1, zm + fo) }, 0.035f, 6);
                for (int s = -1; s <= 1; s += 2) c.Tubo(b, new[] { new Vector3(s * (x - 0.05f), y1 - 0.5f, zm + 0.1f), new Vector3(s * (x - 0.05f), y1, zm + fo) }, 0.03f, 6);
            }
            else if (tipo == "parada")
            {
                float h = al - 0.35f;
                for (int s = -1; s <= 1; s += 2) Poste(b, s * (x - 0.1f), -z + 0.15f, h, 0.055f);
                Pano(a, -x - 0.15f, x + 0.15f, new[] { new Vector2(-z, h - 0.05f), new Vector2(-z * 0.5f, h + 0.22f), new Vector2(0f, h + 0.32f), new Vector2(z * 0.5f, h + 0.24f), new Vector2(z, h + 0.02f) }, 0.07f);
                for (int s = -1; s <= 1; s += 2) c.Tubo(b, new[] { new Vector3(s * (x - 0.1f), h - 0.05f, -z), new Vector3(s * (x - 0.1f), h + 0.3f, 0f), new Vector3(s * (x - 0.1f), h, z) }, 0.04f, 6);
                c.Caja("vidrio", new Vector3(0f, h * 0.53f, -z + 0.15f), new Vector3(an - 0.3f, h * 0.7f, 0.04f), 0.01f);
                for (int i = 0; i < 2; i++) c.Tubo(b, new[] { new Vector3(-x + 0.1f, h * (0.18f + 0.7f * i), -z + 0.15f), new Vector3(x - 0.1f, h * (0.18f + 0.7f * i), -z + 0.15f) }, 0.03f, 6);
                c.Caja("vidrio", new Vector3(-x + 0.1f, h * 0.53f, -0.05f), new Vector3(0.04f, h * 0.7f, fo * 0.6f), 0.01f);
                c.Tubo(b, new[] { new Vector3(-x + 0.1f, 0f, fo * 0.3f - 0.05f), new Vector3(-x + 0.1f, h * 0.9f, fo * 0.3f - 0.05f) }, 0.035f, 6);
                c.Caja(m, new Vector3(0.15f, 0.52f, -z + 0.45f), new Vector3(an * 0.6f, 0.09f, 0.36f), 0.03f);
                for (int s = -1; s <= 1; s += 2) c.Caja(m, new Vector3(0.15f + s * an * 0.24f, 0.25f, -z + 0.45f), new Vector3(0.09f, 0.5f, 0.3f), 0.02f);
            }
            else if (tipo == "mariposa")
            {
                float h = al - 0.9f;
                for (int i = 0; i < 3; i++)
                {
                    float px = (i - 1) * (x - 0.6f);
                    c.Caja(m, new Vector3(px, h * 0.5f, 0f), new Vector3(0.24f, h, 0.36f), 0.05f);
                    c.Caja(m, new Vector3(px, 0.14f, 0f), new Vector3(0.6f, 0.28f, 0.9f), 0.08f);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(b, new[] { new Vector3(px, h - 0.15f, 0f), new Vector3(px, al - 0.12f, s * (z - 0.15f)) }, 0.09f, 8, 0.05f);
                    c.ColisionCaja(new Vector3(px, h * 0.5f, 0f), new Vector3(0.3f, h, 0.4f));
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    Pano(a, -x, x, new[] { new Vector2(0f, h + 0.06f), new Vector2(s * z, al) }, 0.07f);
                    c.Tubo(b, new[] { new Vector3(-x, al, s * z), new Vector3(x, al, s * z) }, 0.05f, 6);
                }
                c.Tubo(b, new[] { new Vector3(-x - 0.05f, h + 0.06f, 0f), new Vector3(x + 0.05f, h + 0.06f, 0f) }, 0.09f, 8);
            }
            else if (tipo == "tunel")
            {
                float h = al - x, rz = fo - 0.2f;
                const int n = 5;
                for (int i = 0; i < n; i++)
                {
                    float pz = -z + 0.1f + i * rz / (n - 1);
                    var p = new Vector3[15];
                    p[0] = new Vector3(-x, 0f, pz); p[14] = new Vector3(x, 0f, pz);
                    for (int k = 0; k <= 12; k++) { float g = Mathf.PI * k / 12; p[k + 1] = new Vector3(-Mathf.Cos(g) * x, h + Mathf.Sin(g) * x, pz); }
                    c.Tubo(b, p, 0.055f, 6);
                }
                var techo = new Vector3[2, 7];
                for (int k = 0; k < 7; k++)
                {
                    float g = Mathf.PI * (0.1f + 0.8f * k / 6f);
                    var p = new Vector3(-Mathf.Cos(g) * (x + 0.02f), h + Mathf.Sin(g) * (x + 0.02f), 0f);
                    techo[0, k] = p + Vector3.back * z; techo[1, k] = p + Vector3.forward * z;
                }
                c.Lamina(a, techo, default, default, 0.04f);
                c.Caja(m, new Vector3(0f, 0.04f, 0f), new Vector3(an + 0.3f, 0.08f, fo), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo(b, new[] { new Vector3(s * x, h * 0.55f, -z + 0.1f), new Vector3(s * x, h * 0.55f, z - 0.1f) }, 0.035f, 6);
                    c.ColisionCaja(new Vector3(s * x, h * 0.5f, 0f), new Vector3(0.12f, h, fo));
                }
                c.ColisionCaja(new Vector3(0f, al - x * 0.3f, 0f), new Vector3(an * 0.8f, x * 0.6f, fo));
            }
            else if (tipo == "glorieta")
            {
                float r = x - 0.3f, h = al * 0.62f;
                c.Cilindro(m, new Vector3(0f, 0.18f, 0f), x, 0.36f, default, 6);
                var borde = new Vector3[7];
                for (int i = 0; i <= 6; i++) borde[i] = G.Eje(Vector3.up, i * 60f) * Vector3.forward * r;
                for (int i = 0; i < 6; i++)
                {
                    var p = borde[i];
                    c.Tubo(extra, new[] { p + Vector3.up * 0.3f, p + Vector3.up * h }, 0.08f, 8);
                    c.Tubo(extra, new[] { p + Vector3.up * h, borde[i + 1] + Vector3.up * h }, 0.08f, 6);
                    if (i == 0 || i == 5) continue;
                    c.Tubo(extra, new[] { p + Vector3.up * 1.2f, borde[i + 1] + Vector3.up * 1.2f }, 0.045f, 6);
                    using (c.Detalle()) for (int k = 1; k < 5; k++) { var q = Vector3.Lerp(p, borde[i + 1], k / 5f); c.Tubo(extra, new[] { q + Vector3.up * 0.3f, q + Vector3.up * 1.2f }, 0.025f, 4); }
                }
                c.Tronco(a, new Vector3(0f, h + (al - h) * 0.4f, 0f), x + 0.2f, 0.05f, (al - h) * 0.8f, default, 6);
                c.Tubo(b, new[] { new Vector3(0f, h + (al - h) * 0.7f, 0f), new Vector3(0f, al, 0f) }, 0.04f, 6);
                c.Esfera(b, new Vector3(0f, al, 0f), Vector3.one * 0.12f, default, 8);
                c.ColisionCaja(new Vector3(0f, 0.18f, 0f), new Vector3(an * 0.86f, 0.36f, an * 0.86f));
                c.ColisionCaja(new Vector3(0f, (h + al) * 0.5f, 0f), new Vector3(an * 0.86f, al - h, an * 0.86f));
            }
            else if (tipo == "tensores")
            {
                float zm = -z, y = al * 0.62f;
                Muro(zm, al);
                c.Caja(a, new Vector3(0f, y, 0.12f), new Vector3(an - 0.1f, 0.18f, fo - 0.1f), 0.03f);
                c.Caja(b, new Vector3(0f, y, z + 0.08f), new Vector3(an, 0.28f, 0.1f), 0.02f);
                for (int i = 0; i < 3; i++)
                {
                    float px = (i - 1) * (x - 0.3f);
                    c.Tubo(b, new[] { new Vector3(px, al - 0.25f, zm + 0.1f), new Vector3(px, y + 0.05f, z - 0.2f) }, 0.028f, 6);
                    using (c.Detalle()) c.Cilindro(b, new Vector3(px, al - 0.25f, zm + 0.14f), 0.09f, 0.06f, new Vector3(90f, 0f, 0f), 10);
                }
                c.Caja("vidrio", new Vector3(0f, 1.15f, zm + 0.13f), new Vector3(an * 0.55f, 2.3f, 0.05f), 0.01f);
                for (int i = -1; i <= 1; i++) c.Caja(b, new Vector3(i * an * 0.275f, 1.15f, zm + 0.15f), new Vector3(0.09f, 2.3f, 0.06f), 0.01f);
                c.ColisionCaja(new Vector3(0f, y, 0.1f), new Vector3(an, 0.25f, fo));
            }
            else if (tipo == "capota")
            {
                float r = x, h = al - r * 0.75f, zm = -z;
                Muro(zm, al + 0.3f);
                for (int i = 0; i < 4; i++)
                {
                    float z0 = zm + 0.1f + i * (fo - 0.1f) / 4f, z1 = zm + 0.1f + (i + 1) * (fo - 0.1f) / 4f;
                    var g = new Vector3[2, 11];
                    for (int k = 0; k <= 10; k++)
                    {
                        float t = Mathf.PI * k / 10;
                        var p = new Vector3(-Mathf.Cos(t) * r, h + Mathf.Sin(t) * r * 0.75f, 0f);
                        g[0, k] = p + Vector3.forward * z0; g[1, k] = p + Vector3.forward * z1;
                    }
                    c.Lamina(i % 2 == 0 ? a : extra, g, default, default, 0.035f);
                    var arco = new Vector3[11];
                    for (int k = 0; k <= 10; k++) arco[k] = g[1, k];
                    c.Tubo(b, arco, 0.035f, 5);
                }
                for (int s = -1; s <= 1; s += 2) { Poste(b, s * r, z, h, 0.045f); c.Tubo(b, new[] { new Vector3(s * r, h, zm + 0.1f), new Vector3(s * r, h, z) }, 0.035f, 6); }
                c.Caja(b, new Vector3(0f, 1.1f, zm + 0.14f), new Vector3(an * 0.6f, 2.2f, 0.08f), 0.02f);
            }
            else // vela tensada sobre tres mástiles
            {
                var p0 = new Vector3(-x, al, -z); var p1 = new Vector3(x, al * 0.62f, -z * 0.6f); var p2 = new Vector3(x * 0.1f, al * 0.78f, z);
                var centro = (p0 + p1 + p2) / 3f;
                const int n = 8;
                var g = new Vector3[n + 1, n + 1];
                for (int i = 0; i <= n; i++)
                {
                    // Triángulo como grilla degenerada en un vértice, con los bordes curvados hacia adentro.
                    float u = i / (float)n;
                    for (int j = 0; j <= n; j++)
                    {
                        float v = j / (float)n;
                        var p = Vector3.Lerp(Vector3.Lerp(p0, p1, u), p2, v * 0.985f);
                        float e = 0.28f * Mathf.Max(Mathf.Sin(Mathf.PI * u) * (1f - v) * (j == 0 ? 1f : 1f - v), (i == 0 || i == n) ? Mathf.Sin(Mathf.PI * v) * 0.7f : 0f);
                        g[i, j] = Vector3.Lerp(p, centro, e) + Vector3.down * 0.35f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v);
                    }
                }
                c.Lamina(a, g, default, default, 0.03f);
                foreach (var p in new[] { p0, p1, p2 })
                {
                    var fuera = new Vector3(p.x - centro.x, 0f, p.z - centro.z).normalized;
                    var cima = p + fuera * 0.45f + Vector3.up * 0.2f;
                    var pie = new Vector3(p.x, 0f, p.z) + fuera * 0.2f;
                    c.Tubo(b, new[] { pie, cima }, 0.09f, 8, 0.06f);
                    c.Tubo(b, new[] { cima, p }, 0.025f, 5);
                    c.Cilindro(m, pie + Vector3.up * 0.1f, 0.3f, 0.2f, default, 10);
                    c.ColisionCapsula(new Vector3(pie.x, al * 0.3f, pie.z), 0.12f, al * 0.6f);
                }
            }
        }
    }
}
