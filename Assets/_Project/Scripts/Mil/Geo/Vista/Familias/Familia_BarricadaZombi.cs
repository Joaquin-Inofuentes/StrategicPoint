using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Defensas reparables. E: tipo (ventana|puerta|chatarra|palets|concertina|estacas|bidones|neumaticos|reja|muebles)
    [FamiliaMil("barricada_zombi", "modo")]
    public sealed class Familia_BarricadaZombi : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string mad = c.Mat("m1", "madera"), osc = "madera_oscura", hie = "acero_oscuro", ox = "oxido";
            var r = c.Azar(1);
            System.Action<string, float, float, float, float, float> Tabla = (m, x, y, z, largo, ang) =>
            {
                c.Caja(m, new Vector3(x, y, z), new Vector3(largo, 0.16f, 0.05f), 0.012f, new Vector3(0, 0, ang));
                float co = Mathf.Cos(ang * Mathf.Deg2Rad), se = Mathf.Sin(ang * Mathf.Deg2Rad);
                using (c.Fino())
                    for (int s = -1; s <= 1; s += 2)
                        c.Cilindro(hie, new Vector3(x + s * co * largo * 0.43f, y + s * se * largo * 0.43f, z + 0.03f), 0.022f, 0.025f, new Vector3(90, 0, 0), 6, 0f);
            };
            switch (f.S("tipo", "ventana"))
            {
                case "ventana":
                {
                    c.Caja("ladrillo", new Vector3(0, h * 0.18f, 0), new Vector3(w, h * 0.36f, d), 0.03f);
                    c.Caja("ladrillo", new Vector3(0, h * 0.92f, 0), new Vector3(w, h * 0.16f, d), 0.03f);
                    for (int s = -1; s <= 1; s += 2) c.Caja("ladrillo", new Vector3(s * w * 0.41f, h * 0.6f, 0), new Vector3(w * 0.18f, h * 0.5f, d), 0.03f);
                    c.Caja(osc, new Vector3(0, h * 0.37f, 0.03f), new Vector3(w * 0.72f, 0.1f, d + 0.1f), 0.02f);
                    float[] y = { 0.44f, 0.58f, 0.7f, 0.8f };
                    for (int i = 0; i < 4; i++) Tabla(i % 2 == 0 ? mad : osc, r.Azar(-.05f, .05f), h * y[i], d * 0.5f + 0.02f, w * 0.78f, r.Azar(-12, 12));
                    break;
                }
                case "puerta":
                {
                    for (int s = -1; s <= 1; s += 2) c.Caja(osc, new Vector3(s * w * 0.45f, h * 0.5f, 0), new Vector3(w * 0.1f, h, d), 0.02f);
                    c.Caja(osc, new Vector3(0, h * 0.96f, 0), new Vector3(w, h * 0.08f, d), 0.02f);
                    c.Caja(mad, new Vector3(0, h * 0.46f, -0.03f), new Vector3(w * 0.8f, h * 0.92f, 0.07f), 0.02f);
                    Tabla(osc, 0, h * 0.48f, 0.04f, Mathf.Sqrt(w * w * 0.8f + h * h * 0.4f), 50);
                    Tabla(osc, 0, h * 0.48f, 0.08f, Mathf.Sqrt(w * w * 0.8f + h * h * 0.4f), -50);
                    Tabla(mad, 0, h * 0.2f, 0.08f, w * 0.98f, 3);
                    Tabla(mad, 0, h * 0.78f, 0.1f, w * 0.98f, -4);
                    break;
                }
                case "chatarra":
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -w * 0.375f + i * w * 0.25f, a = h * r.Azar(0.7f, 1f);
                        string m = i % 2 == 0 ? ox : "pintura_azul";
                        c.Caja(m, new Vector3(x, a * 0.5f, (i % 2) * 0.05f), new Vector3(w * 0.27f, a, 0.06f), 0.01f, new Vector3(0, r.Azar(-6, 6), 0));
                        for (int k = -1; k <= 1; k++) c.Cilindro(m, new Vector3(x + k * w * 0.08f, a * 0.5f, (i % 2) * 0.05f + 0.03f), 0.04f, a * 0.98f, default, 8);
                    }
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(hie, new[] { new Vector3(s * w * 0.35f, 0.04f, d * 0.5f), new Vector3(s * w * 0.35f, h * 0.65f, 0.08f) }, 0.05f, 7);
                        c.Caja(hie, new Vector3(s * w * 0.35f, 0.05f, d * 0.25f), new Vector3(0.12f, 0.1f, d * 0.55f), 0.02f);
                    }
                    Tabla(mad, 0, h * 0.5f, 0.14f, w * 0.96f, 6);
                    break;
                }
                case "palets":
                {
                    System.Action<Vector3, float> Palet = (o, a) =>
                    {
                        using (c.Grupo(o, new Vector3(0, a, 0)))
                        {
                            float pw = w * 0.46f, ph = h * 0.46f;
                            for (int i = 0; i < 4; i++) c.Caja(mad, new Vector3(0, 0.07f + i * (ph - 0.14f) / 3f, 0.09f), new Vector3(pw, 0.12f, 0.04f), 0.008f);
                            for (int k = -1; k <= 1; k++) c.Caja(osc, new Vector3(k * pw * 0.44f, ph * 0.5f, 0), new Vector3(0.1f, ph, 0.14f), 0.01f);
                            for (int i = 0; i < 2; i++) c.Caja(mad, new Vector3(0, 0.07f + i * (ph - 0.14f), -0.09f), new Vector3(pw, 0.12f, 0.04f), 0.008f);
                        }
                    };
                    Palet(new Vector3(-w * 0.26f, 0, 0), 3); Palet(new Vector3(w * 0.26f, 0, 0.03f), -4);
                    Palet(new Vector3(-w * 0.26f, h * 0.46f, 0), -2); Palet(new Vector3(-w * 0.2f + w * 0.02f, h * 0.0f, d * 0.4f), 8);
                    c.CajaRedonda("arena", new Vector3(w * 0.26f, h * 0.55f, 0), new Vector3(w * 0.3f, h * 0.19f, d * 0.6f), 0.08f);
                    break;
                }
                case "concertina":
                {
                    for (int i = 0; i < 3; i++)
                    {
                        float x = -w * 0.47f + i * w * 0.47f;
                        c.Tubo(hie, new[] { new Vector3(x, 0, -d * 0.3f), new Vector3(x, h, d * 0.25f) }, 0.04f, 6);
                        c.Tubo(hie, new[] { new Vector3(x, 0, d * 0.3f), new Vector3(x, h, -d * 0.25f) }, 0.04f, 6);
                    }
                    var p = new Vector3[121];
                    float rr = Mathf.Min(h * 0.42f, d * 0.45f);
                    for (int i = 0; i <= 120; i++)
                    {
                        float a = i / 120f * 12f * Mathf.PI * 2f;
                        p[i] = new Vector3(-w * 0.5f + w * i / 120f + Mathf.Sin(a) * 0.08f, h * 0.5f + Mathf.Sin(a) * rr, Mathf.Cos(a) * rr);
                    }
                    c.Tubo(ox, p, 0.016f, 4);
                    c.Tubo(ox, new[] { new Vector3(-w * 0.5f, h * 0.5f, 0), new Vector3(w * 0.5f, h * 0.5f, 0) }, 0.02f, 5);
                    break;
                }
                case "estacas":
                {
                    c.Cilindro(osc, new Vector3(0, h * 0.45f, 0), 0.12f, w, new Vector3(0, 0, 90), 10);
                    for (int i = 0; i < 6; i++)
                    {
                        float x = -w * 0.42f + i * w * 0.168f;
                        for (int s = -1; s <= 1; s += 2)
                        {
                            var a = new Vector3(x + s * 0.06f, 0.02f, -s * d * 0.45f);
                            var b = new Vector3(x + s * 0.06f, h * 0.9f, s * d * 0.45f);
                            c.Tubo(mad, new[] { a, b }, 0.06f, 7);
                            c.Tubo(mad, new[] { b, b + (b - a).normalized * h * 0.2f }, 0.06f, 7, 0.004f);
                        }
                        c.Toro(hie, new Vector3(x, h * 0.45f, 0), 0.125f, 0.018f, new Vector3(0, 0, 90), 10, 4);
                    }
                    break;
                }
                case "bidones":
                {
                    System.Action<Vector3, string> Bidon = (o, m) =>
                    {
                        float rr = w * 0.15f, a = h * 0.6f;
                        c.Cilindro(m, o + Vector3.up * a * 0.5f, rr, a, default, 14, 0.03f);
                        c.Toro(hie, o + Vector3.up * a * 0.33f, rr, 0.025f, default, 14, 4);
                        c.Toro(hie, o + Vector3.up * a * 0.66f, rr, 0.025f, default, 14, 4);
                    };
                    Bidon(new Vector3(-w * 0.34f, 0, 0), ox); Bidon(new Vector3(0, 0, 0.05f), "pintura_azul"); Bidon(new Vector3(w * 0.34f, 0, -0.03f), ox);
                    Tabla(mad, 0, h * 0.63f, 0, w, 2); Tabla(mad, 0, h * 0.66f, -0.1f, w * 0.9f, -3);
                    for (int i = -1; i <= 1; i += 2) c.Caja(mad, new Vector3(i * w * 0.3f, h * 0.83f, 0), new Vector3(0.12f, h * 0.36f, 0.08f), 0.015f, new Vector3(0, 0, i * 8));
                    Tabla(mad, 0, h * 0.88f, 0.06f, w * 0.85f, 7);
                    break;
                }
                case "neumaticos":
                {
                    float R = w * 0.16f, t = R * 0.34f;
                    int[] alto = { 3, 5, 4 };
                    for (int i = 0; i < 3; i++)
                        for (int k = 0; k < alto[i]; k++)
                            c.Toro("goma", new Vector3((i - 1) * w * 0.325f + r.Azar(-.04f, .04f), t + k * t * 1.9f, r.Azar(-.04f, .04f)), R - t * 0.2f, t, default, 16, 8);
                    c.Tubo(ox, new[] { new Vector3(-w * 0.32f, 0, 0), new Vector3(-w * 0.32f, h, 0) }, 0.05f, 7);
                    c.Tubo(ox, new[] { new Vector3(w * 0.32f, 0, 0), new Vector3(w * 0.32f, h, 0) }, 0.05f, 7);
                    Tabla(mad, 0, h * 0.9f, 0.08f, w * 0.85f, -5);
                    break;
                }
                case "reja":
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja("hormigon", new Vector3(s * w * 0.42f, 0.09f, 0), new Vector3(w * 0.14f, 0.18f, d), 0.04f);
                        c.Tubo(hie, new[] { new Vector3(s * w * 0.42f, 0.1f, 0), new Vector3(s * w * 0.42f, h, 0) }, 0.06f, 8);
                    }
                    for (int i = 0; i < 9; i++)
                    {
                        float x = -w * 0.34f + i * w * 0.085f;
                        c.Tubo(ox, new[] { new Vector3(x, h * 0.1f, 0), new Vector3(x, h * 0.92f, 0) }, 0.025f, 6);
                        c.Tronco(ox, new Vector3(x, h * 0.95f, 0), 0.045f, 0.004f, h * 0.08f, default, 6);
                    }
                    for (int i = 0; i < 2; i++) c.Tubo(hie, new[] { new Vector3(-w * 0.43f, h * (0.22f + i * 0.58f), 0), new Vector3(w * 0.43f, h * (0.22f + i * 0.58f), 0) }, 0.045f, 7);
                    Tabla(mad, 0, h * 0.5f, 0.07f, w * 0.96f, 18);
                    break;
                }
                default: // muebles apilados
                {
                    c.CajaRedonda("lona", new Vector3(-w * 0.18f, h * 0.14f, 0), new Vector3(w * 0.62f, h * 0.28f, d * 0.9f), 0.1f);
                    c.CajaRedonda("lona", new Vector3(-w * 0.18f, h * 0.34f, -d * 0.3f), new Vector3(w * 0.62f, h * 0.24f, d * 0.3f), 0.1f);
                    c.Caja(osc, new Vector3(w * 0.33f, h * 0.36f, 0), new Vector3(w * 0.3f, h * 0.72f, d * 0.6f), 0.03f, new Vector3(0, 8, -4));
                    for (int i = 0; i < 3; i++) c.Caja(mad, new Vector3(w * 0.33f, h * (0.16f + i * 0.2f), d * 0.32f), new Vector3(w * 0.24f, h * 0.15f, 0.04f), 0.01f, new Vector3(0, 8, -4));
                    using (c.Grupo(new Vector3(-w * 0.14f, h * 0.52f, 0), new Vector3(0, 0, 9)))
                    {
                        c.Caja(mad, Vector3.zero, new Vector3(w * 0.6f, 0.09f, d * 0.8f), 0.02f);
                        for (int s = -1; s <= 1; s += 2)
                            for (int k = -1; k <= 1; k += 2) c.Tubo(mad, new[] { new Vector3(s * w * 0.26f, 0, k * d * 0.33f), new Vector3(s * w * 0.3f, h * 0.45f, k * d * 0.36f) }, 0.05f, 7);
                    }
                    Tabla(osc, 0, h * 0.5f, d * 0.47f, w * 0.95f, -15);
                    break;
                }
            }
        }
    }
}
