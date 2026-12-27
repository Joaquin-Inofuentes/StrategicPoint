using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cocheras y persianas. E: tipo (simple|doble|bateria|hastial|carport|arco|alta|agua|industrial|escalonada)
    [FamiliaMil("garage_cochera", "urbano_modular")]
    public sealed class Familia_GarageCochera : IFamiliaGeo
    {
        string pared, chapa;

        // Tabla sin bisel (12 triángulos) para piezas chicas repetidas.
        static void Lisa(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "simple");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            pared = c.Mat("m1", "ladrillo"); chapa = c.Mat("m2", "acero");
            const string losa = "hormigon", hierro = "acero_oscuro";

            if (tipo == "simple" || tipo == "doble" || tipo == "bateria")
            {
                int n = tipo == "simple" ? 1 : tipo == "doble" ? 2 : 4;
                Boxes(c, 0f, 0f, w, h - 0.2f, d, n, 0f);
                c.Caja(losa, new Vector3(0f, h - 0.1f, 0.1f), new Vector3(w + 0.2f, 0.2f, d + 0.3f), 0.04f);
                if (tipo == "doble") c.Caja(pared, new Vector3(0f, h + 0.3f, d * 0.5f - 0.05f), new Vector3(w * 0.55f, 0.65f, 0.25f), 0.04f);
                if (tipo == "bateria") for (int i = 0; i < 4; i++) c.Cilindro(hierro, new Vector3((-0.375f + 0.25f * i) * w, h + 0.2f, -d * 0.2f), 0.18f, 0.45f, default, 10);
                Col(c, w, h, d);
            }
            else if (tipo == "hastial")
            {
                float hm = h * 0.62f, sube = h - hm;
                Boxes(c, 0f, 0f, w, hm, d, 1, 0f);
                c.Extrusion(pared, new Vector3(0f, hm, 0f), new[] { new Vector2(-w * 0.5f, 0f), new Vector2(w * 0.5f, 0f), new Vector2(0f, sube) }, d, default, 0.02f);
                float ang = Mathf.Atan2(sube, w * 0.5f) * Mathf.Rad2Deg, l = Mathf.Sqrt(w * w * 0.25f + sube * sube) + 0.35f;
                for (int s = -1; s <= 1; s += 2)
                    c.Caja(hierro, new Vector3(s * (w * 0.25f + 0.1f), hm + sube * 0.5f + 0.03f, 0f), new Vector3(l, 0.12f, d + 0.4f), 0.03f, new Vector3(0f, 0f, -s * ang));
                c.Cilindro(chapa, new Vector3(0f, hm + sube * 0.4f, d * 0.5f + 0.02f), 0.3f, 0.08f, new Vector3(90f, 0f, 0f), 14);
                Col(c, w, h, d);
            }
            else if (tipo == "carport")
            {
                c.Caja(losa, new Vector3(0f, 0.05f, 0f), new Vector3(w, 0.1f, d), 0.02f);
                for (int i = 0; i < 3; i++)
                {
                    float x = (-0.45f + 0.45f * i) * w;
                    c.Cilindro(hierro, new Vector3(x, h * 0.5f, -d * 0.35f), 0.09f, h - 0.1f, default, 10);
                    c.Tubo(hierro, new[] { new Vector3(x, h * 0.6f, -d * 0.35f), new Vector3(x, h - 0.15f, d * 0.2f) }, 0.05f, 8);
                    c.Caja(hierro, new Vector3(x, h - 0.14f, 0f), new Vector3(0.12f, 0.16f, d), 0.02f);
                }
                for (int i = 0; i < 14; i++) c.Caja(chapa, new Vector3(-w * 0.5f + (i + 0.5f) * w / 14f, h - 0.03f + i % 2 * 0.04f, 0f), new Vector3(w / 14f + 0.02f, 0.05f, d + 0.3f), 0.01f);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, -d * 0.35f), new Vector3(w * 0.95f, h, 0.2f));
                c.ColisionCaja(new Vector3(0f, h, 0f), new Vector3(w, 0.2f, d));
            }
            else if (tipo == "arco")
            {
                c.Caja(losa, new Vector3(0f, 0.05f, 0f), new Vector3(w, 0.1f, d), 0.02f);
                float rx = w * 0.5f - 0.1f;
                var g = new Vector3[17, 2];
                for (int i = 0; i <= 16; i++)
                {
                    float a = Mathf.PI * i / 16f;
                    var p = new Vector3(-Mathf.Cos(a) * rx, 0.9f + Mathf.Sin(a) * (h - 0.9f), 0f);
                    g[i, 0] = p + Vector3.back * d * 0.5f; g[i, 1] = p + Vector3.forward * d * 0.5f;
                }
                c.Lamina(chapa, g);
                for (int k = 0; k < 4; k++)
                {
                    var cam = new Vector3[19];
                    float z = -d * 0.5f + 0.06f + k * (d - 0.12f) / 3f;
                    cam[0] = new Vector3(-rx, 0f, z); cam[18] = new Vector3(rx, 0f, z);
                    for (int i = 0; i <= 16; i++) cam[i + 1] = new Vector3(g[i, 0].x, g[i, 0].y - 0.03f, z);
                    c.Tubo(hierro, cam, 0.06f, 8);
                }
                c.ColisionCaja(new Vector3(-rx, 0.6f, 0f), new Vector3(0.15f, 1.2f, d));
                c.ColisionCaja(new Vector3(rx, 0.6f, 0f), new Vector3(0.15f, 1.2f, d));
                c.ColisionCaja(new Vector3(0f, h - 0.15f, 0f), new Vector3(w * 0.7f, 0.3f, d));
            }
            else if (tipo == "alta")
            {
                float h1 = h * 0.52f;
                Boxes(c, 0f, 0f, w, h1, d, 1, 0.5f);
                c.Caja(losa, new Vector3(0f, h1 + 0.08f, 0.15f), new Vector3(w + 0.3f, 0.16f, d + 0.4f), 0.03f);
                c.Caja(pared, new Vector3(0f, (h + h1) * 0.5f, -d * 0.12f), new Vector3(w * 0.92f, h - h1 - 0.15f, d * 0.72f), 0.05f);
                for (int s = -1; s <= 1; s += 2) c.Caja(hierro, new Vector3(s * w * 0.22f, h1 + (h - h1) * 0.55f, d * 0.24f + 0.02f), new Vector3(w * 0.28f, (h - h1) * 0.45f, 0.06f), 0.01f);
                c.Caja(hierro, new Vector3(0f, h + 0.02f, -d * 0.12f), new Vector3(w * 0.98f, 0.14f, d * 0.78f), 0.03f);
                c.Caja(hierro, new Vector3(0f, h1 + 0.9f, d * 0.5f + 0.25f), new Vector3(w, 0.07f, 0.07f), 0.01f);
                for (int i = 0; i <= 6; i++) c.Cilindro(hierro, new Vector3((-0.49f + i * 0.1633f) * w, h1 + 0.52f, d * 0.5f + 0.25f), 0.03f, 0.8f, default, 6);
                Col(c, w, h, d);
            }
            else if (tipo == "agua")
            {
                c.Caja(losa, new Vector3(0f, 0.05f, 0f), new Vector3(w, 0.1f, d), 0.02f);
                float bajo = h * 0.68f;
                for (int s = -1; s <= 1; s++)
                    c.Extrusion(pared, new Vector3(s * (w * 0.5f - 0.1f), 0f, 0f), new[] { new Vector2(-d * 0.5f, 0f), new Vector2(d * 0.5f, 0f), new Vector2(d * 0.5f, s == 0 ? 1f : h - 0.1f), new Vector2(-d * 0.5f, s == 0 ? 1f : bajo - 0.1f) }, 0.2f, new Vector3(0f, -90f, 0f), 0.02f);
                c.Caja(pared, new Vector3(0f, bajo * 0.5f - 0.05f, -d * 0.5f + 0.1f), new Vector3(w, bajo - 0.1f, 0.2f), 0.03f);
                float ang = Mathf.Atan2(h - bajo, d) * Mathf.Rad2Deg;
                c.Caja(chapa, new Vector3(0f, (h + bajo) * 0.5f - 0.05f, 0f), new Vector3(w + 0.4f, 0.1f, Mathf.Sqrt(d * d + (h - bajo) * (h - bajo)) + 0.5f), 0.02f, new Vector3(-ang, 0f, 0f));
                for (int i = 0; i < 9; i++) c.Caja(hierro, new Vector3((-0.45f + i * 0.1125f) * w, (h + bajo) * 0.5f + 0.02f, 0f), new Vector3(0.07f, 0.05f, d + 0.5f), 0.01f, new Vector3(-ang, 0f, 0f));
                c.ColisionCaja(new Vector3(-w * 0.5f + 0.1f, h * 0.4f, 0f), new Vector3(0.2f, h * 0.8f, d));
                c.ColisionCaja(new Vector3(w * 0.5f - 0.1f, h * 0.4f, 0f), new Vector3(0.2f, h * 0.8f, d));
                c.ColisionCaja(new Vector3(0f, bajo * 0.5f, -d * 0.5f + 0.1f), new Vector3(w, bajo, 0.2f));
            }
            else if (tipo == "industrial")
            {
                Boxes(c, 0f, 0f, w * 0.72f, h - 0.4f, d, 1, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(losa, new Vector3(s * w * 0.43f, h * 0.5f, d * 0.5f - 0.3f), new Vector3(w * 0.14f, h, 0.8f), 0.08f);
                    c.Cilindro("pintura_amarilla", new Vector3(s * w * 0.33f, 0.5f, d * 0.5f + 0.5f), 0.12f, 1f, default, 12, 0.04f);
                    c.Caja(losa, new Vector3(s * w * 0.33f, 0.04f, d * 0.5f + 0.3f), new Vector3(0.3f, 0.08f, 0.7f), 0.02f);
                }
                c.Caja(hierro, new Vector3(0f, h - 0.25f, d * 0.5f + 0.4f), new Vector3(w * 0.78f, 0.14f, 1.2f), 0.03f);
                c.Caja(chapa, new Vector3(0f, h + 0.05f, d * 0.5f - 0.3f), new Vector3(w * 0.75f, 0.5f, 0.6f), 0.06f);
                Col(c, w, h, d);
            }
            else
            {
                float a = w / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float di = d * (0.6f + 0.2f * i), hi = h * (1f - 0.17f * i), x = -w * 0.5f + (i + 0.5f) * a, z = -(d - di) * 0.5f;
                    Boxes(c, x, z, a, hi - 0.15f, di, 1, i == 2 ? 0.6f : 0f);
                    c.Caja(losa, new Vector3(x, hi - 0.07f, z + 0.1f), new Vector3(a + 0.06f, 0.15f, di + 0.2f), 0.03f);
                    c.ColisionCaja(new Vector3(x, hi * 0.5f, z), new Vector3(a, hi, di));
                }
            }
        }

        static void Col(ConstructorGeo c, float w, float h, float d) => c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, d));

        // Fila de n boxes cerrados con persiana al frente; abierta = fracción levantada.
        void Boxes(ConstructorGeo c, float x, float z, float w, float h, float d, int n, float abierta)
        {
            const float m = 0.22f;
            float a = w / n, hv = h * 0.8f;
            Lisa(c, pared, new Vector3(x, h * 0.5f, z - d * 0.5f + m * 0.5f), new Vector3(w, h, m));
            for (int i = 0; i <= n; i++)
            {
                float xm = Mathf.Clamp(x - w * 0.5f + i * a, x - w * 0.5f + m * 0.5f, x + w * 0.5f - m * 0.5f);
                c.Caja(pared, new Vector3(xm, h * 0.5f, z), new Vector3(m, h, d), 0.03f);
            }
            c.Caja(pared, new Vector3(x, (h + hv) * 0.5f, z + d * 0.5f - m * 0.5f), new Vector3(w, h - hv, m + 0.02f), 0.03f);
            Lisa(c, "hormigon", new Vector3(x, h - 0.04f, z), new Vector3(w - 0.1f, 0.08f, d - 0.1f));
            for (int i = 0; i < n; i++)
            {
                float xc = x - w * 0.5f + (i + 0.5f) * a, luz = a - m, y0 = hv * abierta;
                int lamas = Mathf.Max(3, Mathf.RoundToInt((hv - y0) / 0.24f));
                float al = (hv - y0) / lamas;
                for (int k = 0; k < lamas; k++)
                    Lisa(c, chapa, new Vector3(xc, y0 + (k + 0.5f) * al, z + d * 0.5f - 0.14f + k % 2 * 0.012f), new Vector3(luz, al - 0.015f, 0.05f));
                using (c.Detalle())
                {
                    c.Cilindro("acero_oscuro", new Vector3(xc, hv + 0.02f, z + d * 0.5f - 0.02f), 0.11f, luz, new Vector3(0f, 0f, 90f), 10);
                    Lisa(c, "acero_oscuro", new Vector3(xc, y0 + al * 0.5f, z + d * 0.5f - 0.09f), new Vector3(0.35f, 0.06f, 0.06f));
                }
            }
        }
    }
}
