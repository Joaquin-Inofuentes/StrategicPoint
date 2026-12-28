using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Yacimientos y extractores. E: tipo (cristal|veta|balancin|torre|mina|geiser|troncos|cinta|vagoneta|tolva)
    [FamiliaMil("recurso_rts", "modo")]
    public sealed class Familia_RecursoRts : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string hie = c.Mat("m1", "acero_oscuro"), pin = c.Mat("m2", "oxido"), pie = "piedra_oscura";
            var r = c.Azar(1);
            switch (f.S("tipo", "cristal"))
            {
                case "cristal":
                {
                    c.Roca(pie, new Vector3(0, h * 0.1f, 0), new Vector3(w * 0.5f, h * 0.18f, d * 0.5f), 4);
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i == 0 ? h * 0.85f : h * r.Azar(0.3f, 0.6f), rad = w * (i == 0 ? 0.11f : 0.07f);
                        var giro = i == 0 ? Vector3.zero : new Vector3(r.Azar(18, 34), i * 60, 0);
                        var p = i == 0 ? Vector3.zero : G.Eje(Vector3.up, i * 60) * new Vector3(0, 0, w * 0.2f);
                        using (c.Grupo(p + Vector3.up * h * 0.1f, giro))
                        {
                            c.Cilindro("luz_cian", new Vector3(0, a * 0.4f, 0), rad, a * 0.8f, default, 6, 0f);
                            c.Tronco("luz_cian", new Vector3(0, a * 0.9f, 0), rad, 0.01f, a * 0.2f, default, 6, 0f);
                        }
                    }
                    break;
                }
                case "veta":
                {
                    c.Roca(pie, new Vector3(0, h * 0.4f, 0), new Vector3(w * 0.42f, h * 0.65f, d * 0.4f), 7, 0.3f);
                    c.Roca(pie, new Vector3(w * 0.3f, h * 0.18f, d * 0.2f), new Vector3(w * 0.2f, h * 0.3f, d * 0.24f), 8, 0.3f);
                    for (int i = 0; i < 9; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 40);
                        c.Roca("pintura_amarilla", q * new Vector3(0, h * r.Azar(0.2f, 0.7f), w * 0.34f), Vector3.one * w * r.Azar(0.05f, 0.09f), i + 20, 0.35f, default, 0.1f, 1);
                    }
                    c.Roca("pintura_amarilla", new Vector3(0, h * 0.92f, 0), Vector3.one * w * 0.12f, 31, 0.35f, default, 0.1f, 1);
                    break;
                }
                case "balancin":
                {
                    c.Caja("hormigon", new Vector3(0, 0.12f, 0), new Vector3(w, 0.24f, d), 0.05f);
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2)
                            c.Tubo(hie, new[] { new Vector3(k * w * 0.14f, 0.2f, s * d * 0.3f), new Vector3(0, h * 0.68f, s * d * 0.1f) }, 0.1f, 8);
                    c.Cilindro(hie, new Vector3(0, h * 0.68f, 0), 0.16f, d * 0.34f, new Vector3(90, 0, 0), 10);
                    using (c.Grupo(new Vector3(0, h * 0.72f, 0), new Vector3(0, 0, 12)))
                    {
                        c.Caja(pin, new Vector3(0, 0, 0), new Vector3(w * 0.78f, h * 0.09f, d * 0.14f), 0.05f);
                        c.Extrusion(pin, new Vector3(w * 0.38f, -h * 0.04f, 0), new[] { new Vector2(0, -h * 0.17f), new Vector2(w * 0.08f, -h * 0.1f), new Vector2(w * 0.1f, h * 0.06f), new Vector2(w * 0.04f, h * 0.14f), new Vector2(-w * 0.03f, h * 0.06f) }, d * 0.18f);
                    }
                    c.Tubo(hie, new[] { new Vector3(w * 0.44f, h * 0.72f, 0), new Vector3(w * 0.44f, 0.2f, 0) }, 0.04f, 6);
                    c.Cilindro(pin, new Vector3(w * 0.44f, 0.45f, 0), 0.18f, 0.5f, default, 10);
                    c.Cilindro(hie, new Vector3(-w * 0.32f, h * 0.27f, d * 0.2f), h * 0.2f, 0.18f, new Vector3(90, 0, 0), 16);
                    c.Caja(hie, new Vector3(-w * 0.32f, h * 0.18f, 0), new Vector3(w * 0.16f, h * 0.24f, d * 0.3f), 0.06f);
                    c.Tubo(hie, new[] { new Vector3(-w * 0.32f, h * 0.3f, d * 0.24f), new Vector3(-w * 0.36f, h * 0.64f, d * 0.1f) }, 0.07f, 6);
                    break;
                }
                case "torre":
                {
                    c.Caja("hormigon", new Vector3(0, 0.15f, 0), new Vector3(w, 0.3f, d), 0.05f);
                    System.Func<int, float, Vector3> P = (i, t) => G.Eje(Vector3.up, 45 + i * 90) * new Vector3(0, t * h * 0.92f + 0.2f, Mathf.Lerp(w * 0.6f, w * 0.14f, t));
                    for (int i = 0; i < 4; i++)
                    {
                        c.Tubo(hie, new[] { P(i, 0), P(i, 1) }, 0.11f, 7);
                        for (int k = 0; k < 4; k++)
                        {
                            c.Tubo(pin, new[] { P(i, k * 0.25f), P(i + 1, k * 0.25f + 0.25f) }, 0.05f, 5);
                            c.Tubo(pin, new[] { P(i, k * 0.25f + 0.25f), P(i + 1, k * 0.25f + 0.25f) }, 0.05f, 5);
                        }
                    }
                    c.Caja(hie, new Vector3(0, h * 0.95f, 0), new Vector3(w * 0.3f, h * 0.06f, w * 0.3f), 0.05f);
                    c.Esfera("luz_roja", new Vector3(0, h, 0), Vector3.one * 0.16f, default, 8);
                    c.Cilindro(pin, new Vector3(0, h * 0.5f, 0), 0.12f, h * 0.9f, default, 8);
                    c.Cilindro(hie, new Vector3(0, 0.7f, 0), w * 0.12f, 0.9f, default, 12);
                    break;
                }
                case "mina":
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Roca(pie, new Vector3(s * w * 0.34f, h * 0.29f, -d * 0.12f), new Vector3(w * 0.18f, h * 0.6f, d * 0.38f), s + 5, 0.25f);
                        c.Caja("madera", new Vector3(s * w * 0.17f, h * 0.33f, d * 0.22f), new Vector3(w * 0.06f, h * 0.66f, w * 0.07f), 0.04f);
                        c.Tubo(hie, new[] { new Vector3(s * w * 0.07f, 0.08f, -d * 0.2f), new Vector3(s * w * 0.07f, 0.08f, d * 0.5f) }, 0.05f, 6);
                        c.ColisionCaja(new Vector3(s * w * 0.33f, h * 0.4f, -d * 0.1f), new Vector3(w * 0.32f, h * 0.8f, d * 0.7f));
                    }
                    for (int i = 0; i < 5; i++) c.Caja("madera", new Vector3(0, 0.04f, -d * 0.15f + i * d * 0.15f), new Vector3(w * 0.22f, 0.08f, 0.16f), 0.01f);
                    c.Roca(pie, new Vector3(0, h * 0.82f, -d * 0.14f), new Vector3(w * 0.46f, h * 0.24f, d * 0.36f), 9, 0.25f, default, 0f);
                    c.Caja("madera", new Vector3(0, h * 0.66f, d * 0.22f), new Vector3(w * 0.48f, h * 0.1f, w * 0.08f), 0.04f);
                    c.Caja(pie, new Vector3(0, h * 0.33f, -d * 0.3f), new Vector3(w * 0.36f, h * 0.66f, 0.3f), 0.05f);
                    c.Esfera("luz_ambar", new Vector3(0, h * 0.56f, d * 0.24f), Vector3.one * 0.14f, default, 8);
                    break;
                }
                case "geiser":
                {
                    c.Revolucion(pie, Vector3.zero, new[] { new Vector2(w * 0.5f, 0), new Vector2(w * 0.3f, h * 0.18f), new Vector2(w * 0.17f, h * 0.3f), new Vector2(w * 0.12f, h * 0.27f), new Vector2(0.01f, h * 0.2f) }, default, 16);
                    c.Revolucion("luz_cian", new Vector3(0, h * 0.2f, 0), new[] { new Vector2(w * 0.1f, 0), new Vector2(w * 0.05f, h * 0.3f), new Vector2(w * 0.09f, h * 0.58f), new Vector2(w * 0.13f, h * 0.72f), new Vector2(w * 0.07f, h * 0.8f), new Vector2(0.01f, h * 0.78f) }, default, 12);
                    for (int i = 0; i < 6; i++)
                        c.Roca(pie, G.Eje(Vector3.up, i * 60) * new Vector3(0, h * 0.06f, w * 0.42f), new Vector3(w * 0.08f, h * r.Azar(0.08f, 0.16f), w * 0.08f), i);
                    break;
                }
                case "troncos":
                {
                    float rad = h * 0.14f;
                    int[] n = { 4, 3, 2 };
                    for (int k = 0; k < 3; k++)
                        for (int i = 0; i < n[k]; i++)
                        {
                            var p = new Vector3(-w * 0.18f + (i - (n[k] - 1) * 0.5f) * rad * 2.02f, rad + k * rad * 1.73f, 0);
                            c.Cilindro("corteza", p, rad, d * 0.9f, new Vector3(90, 0, 0), 12);
                            c.Cilindro("madera", p, rad * 0.8f, d * 0.92f, new Vector3(90, 0, 0), 12);
                        }
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(hie, new Vector3(-w * 0.18f - rad * 4.1f, h * 0.3f, s * d * 0.3f), new Vector3(0.14f, h * 0.6f, 0.14f), 0.02f);
                        c.Caja(hie, new Vector3(w * 0.34f, h * 0.22f, s * d * 0.18f), new Vector3(0.14f, h * 0.44f, 0.14f), 0.02f);
                    }
                    c.Caja(pin, new Vector3(w * 0.34f, h * 0.46f, 0), new Vector3(w * 0.3f, 0.12f, d * 0.5f), 0.03f);
                    c.Cilindro(hie, new Vector3(w * 0.34f, h * 0.62f, 0), h * 0.34f, 0.06f, new Vector3(90, 0, 0), 24);
                    break;
                }
                case "cinta":
                {
                    float largo = Mathf.Sqrt(w * w * 0.64f + h * h * 0.49f), ang = Mathf.Atan2(h * 0.7f, w * 0.8f) * Mathf.Rad2Deg;
                    var a = new Vector3(-w * 0.45f, 0.4f, 0); var b = new Vector3(w * 0.35f, 0.4f + h * 0.7f, 0);
                    c.Caja("goma", (a + b) * 0.5f, new Vector3(largo, 0.12f, d * 0.32f), 0.03f, new Vector3(0, 0, ang));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var o = new Vector3(0, 0, s * d * 0.19f);
                        c.Tubo(pin, new[] { a + o, b + o }, 0.1f, 8);
                        c.Tubo(hie, new[] { new Vector3(w * 0.15f, 0, s * d * 0.34f), Vector3.Lerp(a, b, 0.75f) + o }, 0.09f, 7);
                        c.Tubo(hie, new[] { a + o, new Vector3(a.x, 0, s * d * 0.19f) }, 0.09f, 7);
                    }
                    c.Cilindro(hie, a, 0.22f, d * 0.4f, new Vector3(90, 0, 0), 12);
                    c.Cilindro(hie, b, 0.22f, d * 0.4f, new Vector3(90, 0, 0), 12);
                    for (int i = 1; i < 5; i++) c.Roca(pie, Vector3.Lerp(a, b, i * 0.2f) + Vector3.up * 0.28f, Vector3.one * 0.26f, i, 0.35f, default, 0.3f, 1);
                    c.Revolucion(pie, new Vector3(w * 0.4f, 0, 0), new[] { new Vector2(w * 0.11f, 0), new Vector2(0.02f, h * 0.35f) }, default, 12);
                    break;
                }
                case "vagoneta":
                {
                    for (int s = -1; s <= 1; s += 2) c.Tubo(hie, new[] { new Vector3(-w * 0.5f, 0.08f, s * d * 0.3f), new Vector3(w * 0.5f, 0.08f, s * d * 0.3f) }, 0.06f, 6);
                    for (int i = 0; i < 5; i++) c.Caja(hie, new Vector3(-w * 0.42f + i * w * 0.21f, 0.04f, 0), new Vector3(0.18f, 0.08f, d * 0.85f), 0.01f);
                    float rr = h * 0.14f;
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = -1; k <= 1; k += 2)
                            c.Cilindro(hie, new Vector3(k * w * 0.2f, 0.12f + rr, s * d * 0.3f), rr, 0.12f, new Vector3(90, 0, 0), 14);
                    c.Extrusion(pin, new Vector3(0, 0, 0), new[] { new Vector2(-w * 0.26f, h * 0.24f), new Vector2(w * 0.26f, h * 0.24f), new Vector2(w * 0.38f, h * 0.75f), new Vector2(-w * 0.38f, h * 0.75f) }, d * 0.55f);
                    c.Caja(hie, new Vector3(0, h * 0.75f, 0), new Vector3(w * 0.8f, h * 0.07f, d * 0.62f), 0.02f);
                    for (int i = 0; i < 7; i++)
                        c.Roca(i % 3 == 0 ? "pintura_amarilla" : pie, new Vector3((i - 3) * w * 0.09f, h * (i % 2 == 0 ? 0.82f : 0.88f), r.Azar(-d * .12f, d * .12f)), Vector3.one * h * 0.13f, i, 0.35f, default, 0.2f, 1);
                    break;
                }
                default: // tolva elevada
                {
                    c.Tronco(pin, new Vector3(0, h * 0.62f, 0), w * 0.14f, w * 0.52f, h * 0.3f, new Vector3(0, 45, 0), 4);
                    c.Caja(pin, new Vector3(0, h * 0.86f, 0), new Vector3(w * 0.74f, h * 0.2f, w * 0.74f), 0.05f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int k = -1; k <= 1; k += 2) c.Tubo(hie, new[] { new Vector3(s * w * 0.45f, 0, k * d * 0.45f), new Vector3(s * w * 0.34f, h * 0.8f, k * d * 0.34f) }, 0.12f, 8);
                        c.Tubo(hie, new[] { new Vector3(s * w * 0.43f, h * 0.15f, -d * 0.43f), new Vector3(s * w * 0.36f, h * 0.65f, d * 0.36f) }, 0.06f, 6);
                        c.ColisionCaja(new Vector3(s * w * 0.4f, h * 0.35f, 0), new Vector3(0.3f, h * 0.7f, d * 0.9f));
                    }
                    c.Cilindro(hie, new Vector3(0, h * 0.43f, 0), w * 0.1f, h * 0.1f, default, 10);
                    c.Revolucion(pie, Vector3.zero, new[] { new Vector2(w * 0.3f, 0), new Vector2(0.02f, h * 0.24f) }, default, 12);
                    c.Roca(pie, new Vector3(0, h * 0.96f, 0), new Vector3(w * 0.3f, h * 0.08f, w * 0.3f), 3, 0.3f, default, 0.2f);
                    c.ColisionCaja(new Vector3(0, h * 0.75f, 0), new Vector3(w * 0.74f, h * 0.45f, w * 0.74f));
                    break;
                }
            }
        }
    }
}
