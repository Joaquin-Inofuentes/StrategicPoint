using System.Collections.Generic;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Puesto de ametralladora. E: muro (sacos|hormigon|gavion|troncos|neumaticos|piedra|tierra|tabla), arco, techo, arma
    [FamiliaMil("nido_ametralladora", "fortificacion")]
    public sealed class Familia_NidoAmetralladora : IFamiliaGeo
    {
        static Vector3 Dir(float g) => new Vector3(Mathf.Sin(g * Mathf.Deg2Rad), 0f, Mathf.Cos(g * Mathf.Deg2Rad));

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string muro = f.S("muro", "sacos"), techo = f.S("techo", "nada"), arma = f.S("arma", "tripode");
            float arco = f.F("arco", 270f), r = f.F("radio", 1.3f), h = f.F("h", 0.95f);
            var azar = c.Azar(1);
            float desde = -arco * 0.5f;   // el arco queda centrado al frente (+Z)
            float tope = h;

            if (muro == "sacos")
            {
                int hil = Mathf.RoundToInt(h / 0.22f);
                int por = Mathf.Max(5, Mathf.RoundToInt(r * arco * Mathf.Deg2Rad / 0.66f));
                float paso = arco / por;
                for (int k = 0; k < hil; k++)
                {
                    int n = k % 2 == 0 || arco > 359f ? por : por - 1;
                    for (int i = 0; i < n; i++)
                    {
                        float a = desde + (i + 0.5f + (k % 2) * 0.5f) * paso;
                        c.Bolsa("lona", Dir(a) * r + Vector3.up * (0.12f + k * 0.215f), new Vector3(r * paso * Mathf.Deg2Rad * 1.04f, 0.24f, 0.4f * azar.Azar(0.92f, 1.08f)), new Vector3(0f, a + azar.Azar(-4f, 4f), 0f));
                    }
                }
                tope = hil * 0.215f + 0.03f;
            }
            else if (muro == "hormigon")
            {
                Sector("hormigon", c, r, 0.38f, 0f, h * 0.62f, desde, arco);
                Sector("hormigon", c, r, 0.38f, h * 0.84f, h, desde, arco);
                for (int i = 0; i <= 6; i++)
                {
                    float a = desde + i * arco / 6f;
                    c.Caja("hormigon", Dir(a) * r + Vector3.up * h * 0.73f, new Vector3(0.34f, h * 0.26f, 0.36f), 0.03f, new Vector3(0f, a, 0f));
                }
                c.Toro("hormigon_oscuro", Vector3.up * 0.08f, r + 0.2f, 0.08f, new Vector3(0f, desde, 0f), 24, 6, arco);
            }
            else if (muro == "gavion")
            {
                const float lado = 0.78f;
                var p = new List<Vector2>();
                for (int i = -2; i <= 2; i++) p.Add(new Vector2(i * lado, 1.55f));
                for (int i = 1; i <= 3; i++) { p.Add(new Vector2(-2f * lado, 1.55f - i * lado)); p.Add(new Vector2(2f * lado, 1.55f - i * lado)); }
                foreach (var q in p)
                {
                    var o = new Vector3(q.x, 0f, q.y);
                    c.Caja("arena", o + Vector3.up * h * 0.5f, new Vector3(lado * 0.93f, h, lado * 0.93f), 0.07f);
                    using (c.Detalle())
                    {
                        for (int sx = -1; sx <= 1; sx += 2)
                            for (int sz = -1; sz <= 1; sz += 2)
                                c.Tubo("acero_oscuro", new[] { o + new Vector3(sx * lado * 0.45f, 0f, sz * lado * 0.45f), o + new Vector3(sx * lado * 0.45f, h + 0.06f, sz * lado * 0.45f) }, 0.025f, 4);
                        c.Esfera("arena", o + Vector3.up * h, new Vector3(lado * 0.38f, 0.11f, lado * 0.38f), default, 8);
                    }
                }
                tope = h;
            }
            else if (muro == "troncos")
            {
                const float d = 0.22f;
                int hil = Mathf.RoundToInt(h / d);
                for (int k = 0; k < hil; k++)
                {
                    float y = d * 0.5f + k * d * 0.96f;
                    c.Cilindro("madera", new Vector3(0f, y, r), d * 0.5f, r * 2.4f, new Vector3(0f, 0f, 90f), 9);
                    for (int s = -1; s <= 1; s += 2) c.Cilindro("madera", new Vector3(s * r, y + d * 0.4f, -0.05f), d * 0.5f, r * 2.3f, new Vector3(90f, 0f, 0f), 9);
                }
                tope = hil * d * 0.96f + 0.05f;
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                        for (int z = -1; z <= 1; z += 2) c.Cilindro("madera", new Vector3(s * (r + 0.17f), (tope + 0.2f) * 0.5f, z * r * 0.85f), 0.08f, tope + 0.2f, default, 8);
            }
            else if (muro == "neumaticos")
            {
                int hil = Mathf.RoundToInt(h / 0.24f);
                int por = Mathf.Max(5, Mathf.RoundToInt(r * arco * Mathf.Deg2Rad / 0.74f));
                for (int k = 0; k < hil; k++)
                    for (int i = 0; i < por - (k % 2); i++)
                    {
                        float a = desde + (i + 0.5f + (k % 2) * 0.5f) * arco / por;
                        c.Toro(k == hil - 1 ? "pintura_blanca" : "hormigon_oscuro", Dir(a) * r + Vector3.up * (0.12f + k * 0.23f), 0.23f, 0.125f, default, 10, 6);
                    }
                tope = hil * 0.23f + 0.02f;
            }
            else if (muro == "piedra")
            {
                int por = Mathf.RoundToInt(r * arco * Mathf.Deg2Rad / 0.5f);
                for (int k = 0; k < 3; k++)
                    for (int i = 0; i < por - k; i++)
                    {
                        float a = desde + (i + 0.5f + k * 0.5f) * arco / por;
                        c.Roca(k == 1 ? "piedra_oscura" : "piedra", Dir(a) * r + Vector3.up * (0.16f + k * h * 0.31f), new Vector3(0.33f, h * 0.22f, 0.27f), k * 40 + i, 0.2f, new Vector3(0f, a, 0f), 0.8f, 1);
                    }
            }
            else if (muro == "tierra")
            {
                c.Revolucion("tierra", Vector3.zero, new[] { new Vector2(r + 0.75f, 0f), new Vector2(r + 0.45f, h * 0.55f), new Vector2(r + 0.1f, h), new Vector2(r - 0.15f, h * 0.9f), new Vector2(r - 0.3f, 0.06f), new Vector2(0.01f, 0.05f) }, new Vector3(0f, desde, 0f), 22, arco);
                using (c.Detalle())
                    for (int i = 0; i < 12; i++)
                    {
                        float a = desde + (i + 0.5f) * arco / 12f;
                        c.Bolsa("lona", Dir(a) * r + Vector3.up * (h + 0.04f), new Vector3(r * arco * Mathf.Deg2Rad / 12f, 0.17f, 0.34f), new Vector3(0f, a, 0f));
                    }
                tope = h + 0.1f;
            }
            else   // tabla: trinchera rectangular revestida
            {
                for (int i = -3; i <= 3; i++) { float a = h + azar.Azar(-0.04f, 0.04f); c.Caja("madera", new Vector3(i * 0.4f, a * 0.5f, r), new Vector3(0.385f, a, 0.07f), 0.012f); }
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int i = 0; i < 5; i++) c.Caja("madera", new Vector3(s * 1.36f, h * 0.5f, r - 0.22f - i * 0.4f), new Vector3(0.07f, h, 0.385f), 0.012f);
                    c.Caja("madera", new Vector3(s * 1.36f, h * 0.7f, r - 0.93f), new Vector3(0.13f, 0.1f, 1.9f), 0.015f);
                }
                c.Caja("madera", new Vector3(0f, h * 0.7f, r + 0.07f), new Vector3(2.9f, 0.1f, 0.09f), 0.015f);
                for (int i = -2; i <= 2; i++) c.Bolsa("lona", new Vector3(i * 0.62f, h + 0.08f, r), new Vector3(0.62f, 0.2f, 0.36f));
                tope = h + 0.18f;
            }

            // Techo
            float alt = 1.95f;
            if (techo == "chapa" || techo == "lona" || techo == "troncos" || techo == "red" || techo == "aguas" || techo == "cono")
            {
                float px = r * 0.72f;
                string poste = muro == "troncos" || muro == "sacos" && techo == "cono" ? "madera" : "acero_oscuro";
                if (muro == "troncos") px = r;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) c.Cilindro(poste, new Vector3(sx * px, alt * 0.5f, sz * px), 0.06f, alt, default, 8);
                if (techo == "chapa")
                {
                    var g = new Vector3[3, 17];
                    for (int i = 0; i < 3; i++)
                        for (int j = 0; j < 17; j++) g[i, j] = new Vector3((j / 16f - 0.5f) * (px * 2f + 0.6f), alt + 0.04f + (j % 2) * 0.05f - i * 0.11f, (i / 2f - 0.5f) * (px * 2f + 0.6f));
                    c.Lamina("oxido", g);
                    using (c.Detalle()) for (int s = -1; s <= 1; s += 2) c.Caja("acero_oscuro", new Vector3(0f, alt - 0.02f - (s + 1) * 0.06f, s * px), new Vector3(px * 2f + 0.3f, 0.08f, 0.1f), 0.01f);
                }
                else if (techo == "aguas")
                {
                    for (int s = -1; s <= 1; s += 2) c.Caja("oxido", new Vector3(s * (px + 0.25f) * 0.5f, alt + 0.3f, 0f), new Vector3((px + 0.25f) * 1.2f, 0.06f, px * 2f + 0.7f), 0.015f, new Vector3(0f, 0f, -s * 30f));
                    for (int s = -1; s <= 1; s += 2) c.Extrusion("madera", new Vector3(0f, alt, s * px), new[] { new Vector2(-px - 0.15f, -0.03f), new Vector2(px + 0.15f, -0.03f), new Vector2(0f, 0.62f) }, 0.06f);
                }
                else if (techo == "cono")
                {
                    c.Tronco("hoja_seca", Vector3.up * (alt + 0.38f), r * 1.25f, 0.08f, 0.8f, default, 12);
                    c.Toro(poste, Vector3.up * alt, px * 1.3f, 0.05f, default, 16, 5);
                }
                else if (techo == "troncos")
                {
                    for (int i = -4; i <= 4; i++) c.Cilindro("madera", new Vector3(i * (px * 2f + 0.4f) / 9f, alt + 0.1f, 0f), 0.11f, px * 2f + 0.7f, new Vector3(90f, 0f, 0f), 8);
                    c.CajaRedonda("tierra", new Vector3(0f, alt + 0.3f, 0f), new Vector3(px * 2f + 0.2f, 0.26f, px * 2f + 0.3f), 0.12f);
                }
                else
                {
                    var g = new Vector3[7, 7];
                    float w = px * (techo == "red" ? 3.1f : 2.5f);
                    for (int i = 0; i < 7; i++)
                        for (int j = 0; j < 7; j++)
                        {
                            float u = i / 6f - 0.5f, v = j / 6f - 0.5f;
                            float y = techo == "red"
                                ? alt + 0.03f - Mathf.Max(0f, Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) - 0.32f) * 4.2f + (Mathf.Abs(u) < 0.3f && Mathf.Abs(v) < 0.3f ? (i + j) % 2 * 0.08f : 0f)
                                : alt + 0.03f + (0.5f - Mathf.Abs(u)) * 1.1f - (j % 3 == 1 ? 0.05f : 0f);
                            g[i, j] = new Vector3(u * w, y, v * w);
                        }
                    c.Lamina(techo == "red" ? "hoja" : "lona", g);
                    if (techo == "lona") c.Cilindro("acero_oscuro", new Vector3(0f, alt + 0.56f, 0f), 0.045f, w + 0.1f, new Vector3(90f, 0f, 0f), 8);
                    if (techo == "lona") for (int s = -1; s <= 1; s += 2) c.Cilindro("acero_oscuro", new Vector3(0f, (alt + 0.56f) * 0.5f, s * w * 0.48f), 0.05f, alt + 0.56f, default, 8);
                }
            }
            else if (techo == "cupula")
            {
                for (int i = 0; i < 4; i++) c.Caja("hormigon_oscuro", Dir(45f + i * 90f) * r + Vector3.up * (h + 0.2f), new Vector3(0.28f, 0.45f, 0.28f), 0.04f, new Vector3(0f, 45f + i * 90f, 0f));
                c.Cupula("hormigon", Vector3.up * (h + 0.4f), r + 0.32f, 0.62f, default, 24);
                c.Toro("hormigon_oscuro", Vector3.up * (h + 0.43f), r + 0.27f, 0.08f, default, 24, 6);
            }

            // Arma
            if (arma == "mortero")
            {
                c.Cilindro("acero_oscuro", new Vector3(0f, 0.08f, -0.1f), 0.34f, 0.08f, default, 14);
                c.Tubo("acero_oscuro", new[] { new Vector3(0f, 0.1f, -0.1f), new Vector3(0f, h + 0.55f, 0.55f) }, 0.09f, 12);
                for (int s = -1; s <= 1; s += 2) c.Tubo("acero_oscuro", new[] { new Vector3(s * 0.4f, 0.05f, 0.65f), new Vector3(0f, h * 0.75f, 0.27f) }, 0.028f, 6);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++) c.Cilindro("acero_oscuro", new Vector3(-0.6f + i * 0.17f, 0.24f, -0.65f), 0.065f, 0.45f, default, 8);
            }
            else
            {
                float y = Mathf.Max(tope + 0.13f, 0.7f), z = r - 0.15f;
                if (muro == "hormigon") y = h * 0.73f;
                for (int i = 0; i < 3; i++)
                    c.Tubo("acero_oscuro", new[] { new Vector3(0f, y - 0.1f, z - 0.35f), Dir(i * 120f + 60f) * 0.45f + new Vector3(0f, 0.04f, z - 0.55f) }, 0.028f, 6);
                int canos = arma == "doble" ? 2 : 1;
                for (int k = 0; k < canos; k++)
                {
                    float x = canos == 2 ? (k * 2 - 1) * 0.1f : 0f;
                    c.Caja("acero_oscuro", new Vector3(x, y, z - 0.3f), new Vector3(0.13f, 0.17f, 0.5f), 0.025f);
                    c.Cilindro("acero_oscuro", new Vector3(x, y + 0.02f, z + 0.35f), 0.035f, 0.85f, new Vector3(90f, 0f, 0f), 8);
                    c.Cilindro("acero_oscuro", new Vector3(x, y + 0.02f, z + 0.78f), 0.052f, 0.12f, new Vector3(90f, 0f, 0f), 8);
                }
                c.Caja("acero_oscuro", new Vector3(canos == 2 ? 0.27f : 0.16f, y - 0.06f, z - 0.28f), new Vector3(0.16f, 0.17f, 0.26f), 0.02f);
                if (arma == "escudo")
                    c.Extrusion("acero_oscuro", new Vector3(0f, y, z - 0.02f), new[] { new Vector2(-0.45f, -0.25f), new Vector2(0.45f, -0.25f), new Vector2(0.45f, 0.22f), new Vector2(0.12f, 0.36f), new Vector2(0.09f, 0.08f), new Vector2(-0.09f, 0.08f), new Vector2(-0.12f, 0.36f), new Vector2(-0.45f, 0.22f) }, 0.04f);
            }
            float ext = r + 0.25f;
            c.ColisionCaja(new Vector3(0f, tope * 0.5f, r), new Vector3(r * 1.5f, tope, 0.45f));
            for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(s * r, tope * 0.5f, 0f), new Vector3(0.45f, tope, ext * 1.4f));
        }

        static void Sector(string mat, ConstructorGeo c, float r, float e, float y0, float y1, float desde, float arco)
        {
            c.Revolucion(mat, Vector3.zero, new[] { new Vector2(r - e * 0.5f, y0), new Vector2(r + e * 0.5f, y0), new Vector2(r + e * 0.5f, y1 - 0.05f), new Vector2(r + e * 0.5f - 0.05f, y1), new Vector2(r - e * 0.5f, y1), new Vector2(r - e * 0.5f, y0) }, new Vector3(0f, desde, 0f), 24, arco);
        }
    }
}
