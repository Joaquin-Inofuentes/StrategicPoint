using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cerco de campo, a lo largo de X. E: tipo (rieles|estacas|tablas|cruz|zigzag|tranquera|alambrado|corral|caballete|rota|esquina), tramos
    [FamiliaMil("cerca_madera", "rural")]
    public sealed class Familia_CercaMadera : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "rieles");
            int tramos = f.I("tramos", 3);
            float largo = f.Ancho, alto = f.Alto, paso = largo / tramos, x0 = -largo * 0.5f;
            string mad = c.Mat("m1", "madera"), osc = c.Mat("m2", "madera_oscura");
            var r = c.Azar(1);

            void Poste(float x, float z, float h, float g) =>
                c.Caja(osc, new Vector3(x, h * 0.5f, z), new Vector3(g, h, g), 0.015f, new Vector3(r.Azar(-2f, 2f), r.Azar(-8f, 8f), r.Azar(-2f, 2f)));
            void Vara(Vector3 a, Vector3 b, float rad, string m = null) => c.Tubo(m ?? mad, new[] { a, b }, rad, 6, rad * 0.85f);

            switch (tipo)
            {
                case "rieles":
                    for (int i = 0; i <= tramos; i++) Poste(x0 + i * paso, 0f, alto, 0.14f);
                    for (int k = 0; k < 3; k++)
                        for (int i = 0; i < tramos; i++)
                            c.Caja(mad, new Vector3(x0 + (i + 0.5f) * paso, alto * (0.3f + 0.27f * k) + r.Azar(-0.02f, 0.02f), 0.085f), new Vector3(paso * 1.02f, alto * 0.11f, 0.04f), 0.008f, new Vector3(0f, 0f, r.Azar(-1.2f, 1.2f)));
                    break;
                case "estacas":
                    for (int i = 0; i <= tramos; i++) Poste(x0 + i * paso, -0.07f, alto * 0.95f, 0.11f);
                    foreach (float h in new[] { 0.22f, 0.68f }) c.Caja(osc, new Vector3(0f, alto * h, 0f), new Vector3(largo, 0.08f, 0.04f), 0.008f);
                    {
                        int n = Mathf.RoundToInt(largo / 0.17f);
                        for (int i = 0; i < n; i++)
                        {
                            float x = x0 + (i + 0.5f) * largo / n, h = alto * r.Azar(0.94f, 1f);
                            c.Extrusion(mad, new Vector3(x, 0f, 0.045f), new[] { new Vector2(-0.045f, 0.03f), new Vector2(0.045f, 0.03f), new Vector2(0.045f, h - 0.09f), new Vector2(0f, h), new Vector2(-0.045f, h - 0.09f) }, 0.03f, default, 0f);
                        }
                    }
                    break;
                case "tablas":
                    for (int i = 0; i <= tramos; i++) Poste(x0 + i * paso, 0f, alto * 1.06f, 0.16f);
                    {
                        int n = Mathf.RoundToInt(largo / 0.22f);
                        for (int i = 0; i < n; i++)
                        {
                            float h = alto * r.Azar(0.93f, 1f);
                            c.Caja(mad, new Vector3(x0 + (i + 0.5f) * largo / n, h * 0.5f, 0.09f), new Vector3(largo / n * 0.94f, h, 0.03f), 0.006f);
                        }
                    }
                    using (c.Detalle()) c.Caja(osc, new Vector3(0f, alto * 0.82f, 0.12f), new Vector3(largo, 0.1f, 0.03f), 0.006f);
                    break;
                case "cruz":
                    for (int i = 0; i <= tramos; i++) Poste(x0 + i * paso, 0f, alto, 0.15f);
                    for (int i = 0; i < tramos; i++)
                    {
                        float xa = x0 + i * paso, xb = xa + paso;
                        Vara(new Vector3(xa, alto * 0.14f, 0.04f), new Vector3(xb, alto * 0.82f, 0.04f), 0.045f);
                        Vara(new Vector3(xa, alto * 0.82f, -0.04f), new Vector3(xb, alto * 0.14f, -0.04f), 0.045f);
                    }
                    c.Caja(mad, new Vector3(0f, alto * 0.94f, 0f), new Vector3(largo + 0.15f, 0.07f, 0.19f), 0.015f);
                    break;
                case "zigzag":
                    {
                        float fondo = f.Fondo - 0.2f;
                        for (int i = 0; i < tramos; i++)
                        {
                            float za = (i % 2 == 0 ? -0.5f : 0.5f) * fondo, zb = -za;
                            var a = new Vector3(x0 + i * paso, 0f, za); var b = new Vector3(x0 + (i + 1) * paso, 0f, zb);
                            var d = (b - a).normalized * 0.16f;
                            for (int k = 0; k < 5; k++)
                            {
                                float y = 0.08f + (alto - 0.14f) * k / 4f + (i % 2) * 0.06f;
                                Vara(a - d + Vector3.up * y, b + d + Vector3.up * y, 0.065f, k % 2 == 0 ? mad : osc);
                            }
                        }
                        for (int i = 0; i <= tramos; i++) Poste(x0 + i * paso, (i % 2 == 0 ? -0.5f : 0.5f) * fondo, alto * 1.03f, 0.1f);
                    }
                    break;
                case "tranquera":
                    {
                        float a = largo * 0.5f, h = alto * 0.68f;
                        foreach (int s in new[] { -1, 1 })
                        {
                            c.Tronco(osc, new Vector3(s * a, alto * 0.5f, 0f), 0.16f, 0.12f, alto, default, 8);
                            using (c.Detalle()) c.Cupula(osc, new Vector3(s * a, alto - 0.02f, 0f), 0.13f, 0.09f, default, 8);
                        }
                        for (int k = 0; k < 4; k++) c.Caja(mad, new Vector3(0f, h * (0.25f + 0.25f * k), 0f), new Vector3(largo - 0.34f, 0.11f, 0.05f), 0.01f);
                        foreach (int s in new[] { -1, 1 }) c.Caja(mad, new Vector3(s * (a - 0.22f), h * 0.6f, 0.04f), new Vector3(0.1f, h * 0.95f, 0.04f), 0.01f);
                        Vara(new Vector3(-a + 0.22f, h * 0.22f, 0.07f), new Vector3(a - 0.22f, h, 0.07f), 0.045f);
                        c.Caja("oxido", new Vector3(-a + 0.2f, h * 0.9f, 0.03f), new Vector3(0.28f, 0.06f, 0.08f), 0.008f);
                    }
                    break;
                case "alambrado":
                    for (int i = 0; i <= tramos; i++)
                    {
                        bool grande = i == 0 || i == tramos;
                        c.Tronco(osc, new Vector3(x0 + i * paso, alto * (grande ? 0.54f : 0.5f), 0f), grande ? 0.11f : 0.06f, grande ? 0.09f : 0.045f, alto * (grande ? 1.08f : 1f), default, 7);
                    }
                    for (int k = 0; k < 4; k++) using (c.Detalle())
                        c.Tubo("metal_claro", new[] { new Vector3(x0, alto * (0.28f + 0.22f * k), 0.06f), new Vector3(0f, alto * (0.27f + 0.22f * k), 0.06f), new Vector3(-x0, alto * (0.28f + 0.22f * k), 0.06f) }, 0.022f, 4);
                    foreach (int s in new[] { -1, 1 }) Vara(new Vector3(s * (largo * 0.5f - 0.05f), alto * 0.85f, -0.02f), new Vector3(s * (largo * 0.5f - paso * 0.75f), 0.03f, -0.02f), 0.05f, osc);
                    break;
                case "corral":
                    {
                        float rad = largo * 0.5f;
                        int n = 12;
                        Vector3 P(int i) => G.Eje(Vector3.up, i * 360f / n + 15f) * Vector3.forward * rad;
                        for (int i = 0; i < n; i++)
                        {
                            c.Tronco(osc, P(i) + Vector3.up * alto * 0.5f, 0.11f, 0.09f, alto, default, 7);
                            if (i == n - 1) continue;   // entrada
                            for (int k = 0; k < 3; k++) Vara(P(i) + Vector3.up * alto * (0.34f + 0.27f * k), P(i + 1) + Vector3.up * alto * (0.34f + 0.27f * k), 0.055f);
                        }
                        c.ColisionCaja(new Vector3(0f, alto * 0.5f, -rad * 0.96f), new Vector3(rad, alto, 0.2f));
                        c.ColisionCaja(new Vector3(-rad * 0.96f, alto * 0.5f, 0f), new Vector3(0.2f, alto, rad));
                        c.ColisionCaja(new Vector3(rad * 0.96f, alto * 0.5f, 0f), new Vector3(0.2f, alto, rad));
                    }
                    break;
                case "caballete":
                    {
                        float a = f.Fondo * 0.5f;
                        for (int i = 0; i <= tramos; i++)
                        {
                            float x = x0 + i * paso;
                            Vara(new Vector3(x, 0.02f, -a), new Vector3(x, alto, a * 0.35f), 0.07f, osc);
                            Vara(new Vector3(x + 0.1f, 0.02f, a), new Vector3(x + 0.1f, alto, -a * 0.35f), 0.07f, osc);
                            using (c.Detalle()) c.Toro("oxido", new Vector3(x + 0.05f, alto * 0.74f + 0.06f, 0f), 0.12f, 0.018f, new Vector3(0f, 0f, 90f), 10, 4);
                        }
                        float cruce = alto * 0.74f;
                        Vara(new Vector3(x0 - 0.2f, cruce + 0.1f, 0f), new Vector3(-x0 + 0.3f, cruce + 0.1f, 0f), 0.08f);
                        foreach (int s in new[] { -1, 1 })
                            Vara(new Vector3(x0 - 0.1f, alto * 0.38f, s * a * 0.52f), new Vector3(-x0 + 0.2f, alto * 0.38f, s * a * 0.52f), 0.06f);
                    }
                    break;
                case "rota":
                    for (int i = 0; i <= tramos; i++)
                        c.Caja(osc, new Vector3(x0 + i * paso, alto * (i == 2 ? 0.22f : 0.45f), 0f), new Vector3(0.15f, alto * (i == 2 ? 0.44f : 0.92f), 0.14f), 0.02f, new Vector3(0f, 0f, i == 1 ? 14f : i == 3 ? -9f : 0f));
                    for (int i = 0; i < tramos; i++)
                    {
                        float xa = x0 + i * paso, xb = xa + paso;
                        if (i == 1 || i == 2)
                        {
                            float caido = i == 1 ? xa : xb, suelto = i == 1 ? xb - 0.2f : xa + 0.2f;
                            Vara(new Vector3(caido, alto * 0.7f, 0.1f), new Vector3(suelto, 0.05f, 0.25f), 0.05f);
                            Vara(new Vector3(xa + 0.15f, 0.05f, 0.4f + 0.15f * i), new Vector3(xb - 0.1f, 0.05f, 0.2f * i), 0.05f);
                            Vara(new Vector3(xa, 0.2f, 0f), new Vector3(xb, 0.17f, 0f), 0.045f);
                        }
                        else
                            for (int k = 0; k < 2; k++) Vara(new Vector3(xa, alto * (0.4f + 0.35f * k), 0.08f), new Vector3(xb, alto * (0.4f + 0.35f * k) + r.Azar(-0.08f, 0.08f), 0.08f), 0.05f);
                    }
                    break;
                case "esquina":
                    {
                        float lz = f.Fondo;
                        var pts = new[] { new Vector3(x0, 0f, -lz * 0.5f), new Vector3(x0, 0f, 0f), new Vector3(x0, 0f, lz * 0.5f), new Vector3(0f, 0f, lz * 0.5f), new Vector3(-x0, 0f, lz * 0.5f) };
                        foreach (var p in pts) { c.Tronco(osc, p + Vector3.up * alto * 0.5f, 0.12f, 0.1f, alto, default, 8); using (c.Detalle()) c.Cupula(osc, p + Vector3.up * (alto - 0.01f), 0.11f, 0.07f, default, 8); }
                        for (int i = 0; i + 1 < pts.Length; i++)
                            for (int k = 0; k < 2; k++) Vara(pts[i] + Vector3.up * alto * (0.42f + 0.38f * k), pts[i + 1] + Vector3.up * alto * (0.42f + 0.38f * k), 0.07f);
                        c.ColisionCaja(new Vector3(x0, alto * 0.5f, 0f), new Vector3(0.24f, alto, lz));
                        c.ColisionCaja(new Vector3(0f, alto * 0.5f, lz * 0.5f), new Vector3(largo, alto, 0.24f));
                    }
                    break;
            }
        }
    }
}
