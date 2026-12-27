using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Mesas de planificación, pizarras y pantallas. E: tipo (relieve|holo|pizarra|muro|consola|caballete|hexagonal|reuniones|curva|vidrio)
    [FamiliaMil("mesa_mapa", "interiores")]
    public sealed class Familia_MesaMapa : IFamiliaGeo
    {
        const string Osc = "acero_oscuro", Cian = "luz_cian";

        static void Patas(ConstructorGeo c, string m, float x, float z, float h, float g)
        {
            for (int s = -1; s <= 1; s += 2)
                for (int t = -1; t <= 1; t += 2) Plana(c, m, new Vector3(s * x, h * 0.5f, t * z), new Vector3(g, h, g));
        }

        static void Fichas(ConstructorGeo c, float y, float x, float z, int n, System.Random r)
        {
            using (c.Detalle())
                for (int i = 0; i < n; i++)
                {
                    var p = new Vector3(r.Azar(-x, x), y, r.Azar(-z, z));
                    c.Cilindro("pintura_roja", p + Vector3.up * 0.03f, 0.035f, 0.06f, default, 8);
                    c.Esfera("pintura_roja", p + Vector3.up * 0.08f, Vector3.one * 0.025f, default, 6);
                }
        }

        // Pantalla con marco; marcas de mapa encima. Centro en p, mira a +Z.
        static void Pantalla(ConstructorGeo c, Vector3 p, float w, float h, float giro, float incl = 0f)
        {
            using (c.Grupo(p, new Vector3(incl, giro, 0f)))
            {
                Plana(c, Osc, Vector3.zero, new Vector3(w, h, 0.07f));
                Plana(c, "vidrio", new Vector3(0f, 0f, 0.037f), new Vector3(w - 0.08f, h - 0.08f, 0.012f));
                using (c.Detalle())
                {
                    Plana(c, Cian, new Vector3(-w * 0.18f, h * 0.08f, 0.046f), new Vector3(w * 0.35f, 0.018f, 0.008f), new Vector3(0f, 0f, 24f));
                    Plana(c, Cian, new Vector3(w * 0.14f, -h * 0.12f, 0.046f), new Vector3(w * 0.3f, 0.018f, 0.008f), new Vector3(0f, 0f, -18f));
                    c.Toro(Cian, new Vector3(w * 0.2f, h * 0.16f, 0.046f), Mathf.Min(w, h) * 0.12f, 0.009f, new Vector3(90f, 0f, 0f), 10, 4);
                }
            }
        }

        // Caja sin bisel (12 triángulos) para herrajes y piezas chicas.
        static void Plana(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "relieve"), m = c.Mat("m1", "madera");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            var r = c.Azar(3);
            switch (tipo)
            {
                case "relieve":
                    Patas(c, m, w * 0.5f - 0.12f, d * 0.5f - 0.12f, 0.85f, 0.1f);
                    Plana(c, m, new Vector3(0f, 0.3f, 0f), new Vector3(w - 0.3f, 0.05f, d - 0.3f));
                    c.Caja(m, new Vector3(0f, 0.87f, 0f), new Vector3(w, 0.1f, d), 0.025f);
                    Plana(c, "arena", new Vector3(0f, 0.93f, 0f), new Vector3(w - 0.18f, 0.04f, d - 0.18f));
                    for (int i = 0; i < 4; i++)
                        c.Roca("tierra", new Vector3(-w * 0.3f + i * w * 0.2f, 0.96f, (i % 2 - 0.5f) * d * 0.4f), new Vector3(0.24f, 0.13f, 0.18f), i, 0.3f, default, 0.7f, 1);
                    Fichas(c, 0.95f, w * 0.4f, d * 0.4f, 8, r);
                    break;
                case "holo":
                    c.Revolucion(m, Vector3.zero, new[] { new Vector2(0f, 0f), new Vector2(0.6f, 0f), new Vector2(0.55f, 0.1f), new Vector2(0.28f, 0.2f), new Vector2(0.28f, 0.6f), new Vector2(0.85f, 0.8f), new Vector2(0.9f, 0.92f), new Vector2(0.76f, 0.95f), new Vector2(0f, 0.95f) }, default, 24);
                    c.Cilindro("vidrio", new Vector3(0f, 0.96f, 0f), 0.72f, 0.03f, default, 24);
                    c.Toro(Cian, new Vector3(0f, 0.98f, 0f), 0.73f, 0.014f, default, 21, 4);
                    c.Cilindro(Cian, new Vector3(0f, 1.22f, 0f), 0.008f, 0.5f, default, 6, 0f);
                    c.Toro(Cian, new Vector3(0f, 1.45f, 0f), 0.25f, 0.01f, new Vector3(75f, 0f, 20f), 18, 4);
                    c.Toro(Cian, new Vector3(0f, 1.45f, 0f), 0.25f, 0.01f, new Vector3(0f, 0f, 12f), 18, 4);
                    c.Esfera(Cian, new Vector3(0f, 1.45f, 0f), Vector3.one * 0.12f, default, 12);
                    for (int i = 0; i < 6; i++) c.Tronco(Cian, G.Eje(Vector3.up, i * 60f) * new Vector3(0f, 1.05f, 0.45f), 0.07f, 0.005f, 0.14f + 0.05f * (i % 3), default, 4);
                    break;
                case "pizarra":
                    Plana(c, m, new Vector3(0f, 1.32f, 0f), new Vector3(w, 1.15f, 0.06f));
                    Plana(c, "pintura_blanca", new Vector3(0f, 1.32f, 0.033f), new Vector3(w - 0.1f, 1.05f, 0.012f));
                    Plana(c, Osc, new Vector3(0f, 0.73f, 0.08f), new Vector3(w * 0.85f, 0.035f, 0.12f));
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float x = s * (w * 0.5f + 0.04f);
                        c.Tubo(Osc, new[] { new Vector3(x, 0.1f, 0f), new Vector3(x, 1.7f, 0f) }, 0.03f, 8);
                        c.Tubo(Osc, new[] { new Vector3(x, 0.12f, -d * 0.5f), new Vector3(x, 0.12f, d * 0.5f) }, 0.03f, 8);
                        for (int t = -1; t <= 1; t += 2) c.Toro(Osc, new Vector3(x, 0.06f, t * d * 0.48f), 0.04f, 0.022f, new Vector3(0f, 0f, 90f), 10, 4);
                        c.Cilindro(Osc, new Vector3(x, 1.32f, 0f), 0.055f, 0.1f, new Vector3(0f, 0f, 90f), 10);
                    }
                    using (c.Detalle())
                    {
                        for (int i = 0; i < 5; i++) Plana(c, i % 2 == 0 ? Osc : "pintura_roja", new Vector3(r.Azar(-0.55f, 0.55f), 1.0f + i * 0.17f, 0.042f), new Vector3(r.Azar(0.2f, 0.55f), 0.022f, 0.006f), new Vector3(0f, 0f, r.Azar(-25f, 25f)));
                        c.Toro("pintura_roja", new Vector3(0.4f, 1.5f, 0.042f), 0.16f, 0.012f, new Vector3(90f, 0f, 0f), 12, 4);
                    }
                    break;
                case "muro":
                    Plana(c, m, new Vector3(0f, 0.05f, 0f), new Vector3(1.4f, 0.1f, d));
                    c.Cilindro(m, new Vector3(0f, 0.6f, -0.1f), 0.09f, 1.1f, default, 10);
                    Plana(c, m, new Vector3(0f, 0.95f, -0.1f), new Vector3(2.4f, 0.1f, 0.1f));
                    Pantalla(c, new Vector3(0f, 1.6f, -0.05f), 1.8f, 1.15f, 0f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Pantalla(c, new Vector3(s * 1.28f, 1.95f, 0.1f), 0.78f, 0.55f, -s * 32f);
                        Pantalla(c, new Vector3(s * 1.28f, 1.34f, 0.1f), 0.78f, 0.55f, -s * 32f);
                        c.Tubo(m, new[] { new Vector3(s * 1.15f, 0.95f, -0.1f), new Vector3(s * 1.28f, 1.34f, 0.04f), new Vector3(s * 1.28f, 1.95f, 0.04f) }, 0.035f, 6);
                    }
                    break;
                case "consola":
                    c.Extrusion(m, Vector3.zero, new[] { new Vector2(-0.35f, 0f), new Vector2(0.3f, 0f), new Vector2(0.4f, 0.75f), new Vector2(0.4f, 0.82f), new Vector2(-0.4f, 0.95f) }, w, new Vector3(0f, -90f, 0f), 0.02f);
                    c.Caja(m, new Vector3(w * 0.5f - 0.35f, 0.42f, 0.85f), new Vector3(0.7f, 0.84f, 1.0f), 0.03f);
                    Pantalla(c, new Vector3(-0.55f, 1.18f, -0.22f), 0.75f, 0.46f, 12f, -8f);
                    Pantalla(c, new Vector3(0.3f, 1.18f, -0.25f), 0.75f, 0.46f, -4f, -8f);
                    Pantalla(c, new Vector3(w * 0.5f - 0.25f, 1.1f, 0.7f), 0.7f, 0.45f, -90f);
                    using (c.Detalle())
                        for (int i = 0; i < 8; i++) Plana(c, i % 3 == 0 ? Cian : Osc, new Vector3(-w * 0.4f + i * 0.2f, 0.9f, 0.12f), new Vector3(0.12f, 0.03f, 0.16f), new Vector3(9f, 0f, 0f));
                    break;
                case "caballete":
                    for (int s = -1; s <= 1; s += 2) c.Tubo(m, new[] { new Vector3(s * 0.55f, 0f, 0.35f), new Vector3(s * 0.08f, h, 0f) }, 0.035f, 8);
                    c.Tubo(m, new[] { new Vector3(0f, 0f, -0.65f), new Vector3(0f, h, -0.02f) }, 0.035f, 8);
                    Plana(c, m, new Vector3(0f, 0.7f, 0.25f), new Vector3(w, 0.05f, 0.1f));
                    using (c.Grupo(new Vector3(0f, 1.17f, 0.2f), new Vector3(-10f, 0f, 0f)))
                    {
                        Plana(c, "lona", Vector3.zero, new Vector3(w, 0.9f, 0.035f));
                        c.Cilindro(m, new Vector3(0f, 0.47f, 0f), 0.04f, w + 0.08f, new Vector3(0f, 0f, 90f), 10);
                        using (c.Detalle())
                        {
                            c.Tubo("pintura_azul", new[] { new Vector3(-0.5f, 0.2f, 0.022f), new Vector3(-0.15f, 0.05f, 0.022f), new Vector3(0.05f, -0.2f, 0.022f), new Vector3(0.5f, -0.3f, 0.022f) }, 0.018f, 5);
                            for (int i = 0; i < 4; i++) c.Cilindro("pintura_roja", new Vector3(r.Azar(-0.4f, 0.4f), r.Azar(-0.3f, 0.3f), 0.025f), 0.035f, 0.015f, new Vector3(90f, 0f, 0f), 8, 0f);
                        }
                    }
                    break;
                case "hexagonal":
                    c.Tronco(m, new Vector3(0f, 0.35f, 0f), 0.55f, 0.35f, 0.7f, default, 6, 0.03f);
                    c.Cilindro(m, new Vector3(0f, 0.77f, 0f), w * 0.5f, 0.16f, default, 6, 0.04f);
                    c.Cilindro("arena", new Vector3(0f, 0.855f, 0f), w * 0.5f - 0.14f, 0.02f, default, 6, 0f);
                    c.Toro(m, new Vector3(0f, 0.87f, 0f), w * 0.5f - 0.08f, 0.035f, default, 10, 4);
                    c.Roca("tierra", new Vector3(-0.2f, 0.89f, -0.15f), new Vector3(0.3f, 0.1f, 0.22f), 1, 0.3f, default, 0.7f, 1);
                    c.Roca("tierra", new Vector3(0.3f, 0.87f, 0.2f), new Vector3(0.18f, 0.07f, 0.16f), 2, 0.3f, default, 0.7f, 1);
                    Fichas(c, 0.86f, 0.55f, 0.45f, 9, r);
                    break;
                case "reuniones":
                    c.Caja(m, new Vector3(0f, 0.75f, 0f), new Vector3(w, 0.08f, 1.0f), 0.03f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Plana(c, Osc, new Vector3(s * w * 0.35f, 0.36f, 0f), new Vector3(0.1f, 0.72f, 0.7f));
                        Plana(c, m, new Vector3(0f, 0.45f, s * 0.75f), new Vector3(w * 0.9f, 0.07f, 0.28f));
                        for (int t = -1; t <= 1; t += 2) Plana(c, Osc, new Vector3(t * w * 0.38f, 0.21f, s * 0.75f), new Vector3(0.07f, 0.42f, 0.24f));
                    }
                    Plana(c, "pintura_blanca", new Vector3(-0.2f, 0.795f, 0f), new Vector3(1.5f, 0.012f, 0.75f), new Vector3(0f, 4f, 0f));
                    for (int i = 0; i < 3; i++) c.Cilindro("pintura_blanca", new Vector3(0.95f + i * 0.09f, 0.83f, 0.1f - i * 0.12f), 0.04f, 0.6f, new Vector3(90f, 15f + i * 8f, 0f), 8);
                    Fichas(c, 0.8f, 0.8f, 0.3f, 6, r);
                    break;
                case "curva":
                {
                    for (int i = -2; i <= 2; i++)
                    {
                        float a = i * 27f;
                        var q = G.Eje(Vector3.up, a);
                        var centro = new Vector3(0f, 0f, 1.35f);
                        var p = centro + q * new Vector3(0f, 0f, -1.55f);
                        using (c.Grupo(p, new Vector3(0f, a, 0f)))
                        {
                            c.Caja(m, new Vector3(0f, 0.38f, 0f), new Vector3(0.62f, 0.76f, 0.35f), 0.03f);
                            Plana(c, Osc, new Vector3(0f, 0.8f, 0.12f), new Vector3(0.78f, 0.07f, 0.6f));
                            Plana(c, m, new Vector3(0f, 1.0f, -0.08f), new Vector3(0.1f, 0.36f, 0.1f));
                        }
                        Pantalla(c, p + Vector3.up * 1.33f, 0.73f, 0.52f, a);
                    }
                    break;
                }
                default: // pantalla de vidrio de pie, traslúcida, con marco
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Caja(m, new Vector3(s * (w * 0.5f - 0.05f), h * 0.5f, 0f), new Vector3(0.1f, h, 0.12f), 0.025f);
                        Plana(c, Osc, new Vector3(s * (w * 0.5f - 0.05f), 0.04f, 0f), new Vector3(0.2f, 0.08f, d));
                    }
                    c.Caja(Osc, new Vector3(0f, 0.55f, 0f), new Vector3(w - 0.1f, 0.14f, 0.14f), 0.025f);
                    Plana(c, Osc, new Vector3(0f, h - 0.05f, 0f), new Vector3(w - 0.1f, 0.1f, 0.12f));
                    Plana(c, "vidrio", new Vector3(0f, (h + 0.5f) * 0.5f, 0f), new Vector3(w - 0.18f, h - 0.6f, 0.025f));
                    using (c.Detalle())
                    {
                        c.Toro(Cian, new Vector3(-0.3f, 1.4f, 0.018f), 0.35f, 0.01f, new Vector3(90f, 0f, 0f), 16, 4);
                        c.Toro(Cian, new Vector3(-0.3f, 1.4f, 0.018f), 0.18f, 0.008f, new Vector3(90f, 0f, 0f), 13, 4);
                        for (int i = 0; i < 5; i++) Plana(c, Cian, new Vector3(0.5f, 0.95f + i * 0.2f, 0.018f), new Vector3(r.Azar(0.2f, 0.55f), 0.025f, 0.006f));
                        Plana(c, Cian, new Vector3(0f, 0.55f, 0.075f), new Vector3(w * 0.6f, 0.025f, 0.01f));
                    }
                    break;
            }
        }
    }
}
