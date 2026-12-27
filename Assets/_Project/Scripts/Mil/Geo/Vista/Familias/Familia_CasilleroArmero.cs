using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Casilleros y armeros. E: tipo (taquilla|fila|banco|armero|vitrina|arcones|panel|cubos|redondo|estante)
    [FamiliaMil("casillero_armero", "interiores")]
    public sealed class Familia_CasilleroArmero : IFamiliaGeo
    {
        const string Osc = "acero_oscuro", Mad = "madera_oscura";

        // Puerta de taquilla con rejillas, manija y etiqueta. Centrada en x, base en y, cara en z.
        static void Puerta(ConstructorGeo c, string m, float x, float y, float z, float w, float h)
        {
            Plana(c, m, new Vector3(x, y + h * 0.5f, z), new Vector3(w - 0.04f, h - 0.04f, 0.03f));
            using (c.Detalle())
            {
                for (int i = 0; i < 3; i++) Plana(c, Osc, new Vector3(x, y + h * 0.82f - i * 0.05f, z + 0.017f), new Vector3(w * 0.55f, 0.018f, 0.008f));
                Plana(c, Osc, new Vector3(x + w * 0.28f, y + h * 0.5f, z + 0.03f), new Vector3(0.03f, Mathf.Min(0.14f, h * 0.25f), 0.03f));
            }
        }

        // Fusil de pie: culata, cajón, cargador y cañón. La base está en p.
        static void Fusil(ConstructorGeo c, Vector3 p, Vector3 giro, float k = 1f)
        {
            using (c.Grupo(p, giro, Vector3.one * k))
            {
                c.Extrusion(Mad, new Vector3(0f, 0f, 0f), new[] { new Vector2(-0.07f, 0f), new Vector2(0.06f, 0f), new Vector2(0.03f, 0.34f), new Vector2(-0.03f, 0.34f) }, 0.04f, default, 0.008f);
                Plana(c, Osc, new Vector3(0f, 0.48f, 0f), new Vector3(0.07f, 0.3f, 0.05f));
                Plana(c, Osc, new Vector3(0.07f, 0.46f, 0f), new Vector3(0.08f, 0.07f, 0.03f), new Vector3(0f, 0f, -18f));
                c.Cilindro(Osc, new Vector3(0f, 0.84f, 0f), 0.018f, 0.46f, default, 6, 0f);
            }
        }

        // Caja sin bisel (12 triángulos) para herrajes y piezas chicas.
        static void Plana(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "taquilla"), m = c.Mat("m1", "acero");
            float w = f.Ancho, h = f.Alto, d = f.Fondo, z = d * 0.5f;
            switch (tipo)
            {
                case "taquilla":
                    Plana(c, m, new Vector3(0f, h * 0.5f + 0.04f, -0.02f), new Vector3(w, h - 0.08f, d - 0.04f));
                    for (int s = -1; s <= 1; s += 2) c.Cilindro(Osc, new Vector3(s * w * 0.38f, 0.03f, z - 0.1f), 0.025f, 0.06f, default, 8);
                    c.Cilindro(Osc, new Vector3(0f, 0.03f, -z + 0.1f), 0.025f, 0.06f, default, 8);
                    Puerta(c, m, 0f, 0.1f, z - 0.03f, w, h - 0.14f);
                    c.Toro(Osc, new Vector3(0f, h + 0.04f, 0f), 0.07f, 0.015f, new Vector3(90f, 0f, 0f), 10, 4, 180f);
                    break;
                case "fila":
                    Plana(c, Osc, new Vector3(0f, 0.06f, 0f), new Vector3(w, 0.12f, d - 0.06f));
                    Plana(c, m, new Vector3(0f, 0.12f + (h - 0.4f) * 0.5f, -0.02f), new Vector3(w, h - 0.4f, d - 0.04f));
                    for (int i = 0; i < 4; i++) Puerta(c, m, -w * 0.375f + i * w * 0.25f, 0.14f, z - 0.02f, w * 0.25f, h - 0.44f);
                    c.Extrusion(m, new Vector3(0f, 0f, 0f), new[] { new Vector2(-z, h - 0.28f), new Vector2(z, h - 0.28f), new Vector2(-z, h) }, w, new Vector3(0f, -90f, 0f), 0.01f);
                    break;
                case "banco":
                    for (int i = 0; i < 2; i++)
                    {
                        float x = -w * 0.25f + i * w * 0.5f;
                        Plana(c, m, new Vector3(x, 0.3f + (h - 0.3f) * 0.5f, -z + 0.22f), new Vector3(w * 0.5f - 0.03f, h - 0.3f, 0.42f));
                        Puerta(c, m, x, 0.34f, -z + 0.445f, w * 0.5f - 0.04f, h - 0.4f);
                        for (int s = -1; s <= 1; s += 2) c.Cilindro(Osc, new Vector3(x + s * w * 0.2f, 0.16f, -z + 0.2f), 0.025f, 0.32f, default, 8);
                        c.Cilindro(Osc, new Vector3(x, 0.2f, z - 0.15f), 0.028f, 0.4f, default, 8);
                        c.Tubo(Osc, new[] { new Vector3(x, 0.1f, z - 0.15f), new Vector3(x, 0.1f, -z + 0.2f) }, 0.02f, 6);
                    }
                    for (int i = 0; i < 3; i++) Plana(c, "madera", new Vector3(0f, 0.43f, z - 0.05f - i * 0.11f), new Vector3(w, 0.06f, 0.09f));
                    break;
                case "armero":
                    for (int s = -1; s <= 1; s += 2) c.Extrusion(m, new Vector3(s * (w * 0.5f - 0.04f), 0f, 0f), new[] { new Vector2(-z, 0f), new Vector2(z, 0f), new Vector2(0.02f, h * 0.8f), new Vector2(-z, h * 0.8f) }, 0.08f, new Vector3(0f, -90f, 0f), 0.012f);
                    Plana(c, m, new Vector3(0f, 0.08f, 0.02f), new Vector3(w - 0.1f, 0.1f, d - 0.12f));
                    Plana(c, m, new Vector3(0f, h * 0.66f, -0.1f), new Vector3(w - 0.1f, 0.09f, 0.1f));
                    Plana(c, m, new Vector3(0f, h * 0.3f, -z + 0.03f), new Vector3(w - 0.1f, 0.12f, 0.05f));
                    for (int i = 0; i < 6; i++) Fusil(c, new Vector3(-w * 0.5f + 0.25f + i * (w - 0.5f) / 5f, 0.13f, 0.08f), new Vector3(-7f, 0f, 0f), 1.28f);
                    break;
                case "vitrina":
                    Plana(c, m, new Vector3(0f, h * 0.5f, -z + 0.03f), new Vector3(w, h, 0.06f));
                    for (int s = -1; s <= 1; s += 2) Plana(c, m, new Vector3(s * (w * 0.5f - 0.03f), h * 0.5f, 0f), new Vector3(0.06f, h, d));
                    Plana(c, m, new Vector3(0f, 0.25f, 0f), new Vector3(w, 0.5f, d));
                    Plana(c, m, new Vector3(0f, h - 0.04f, 0f), new Vector3(w, 0.08f, d));
                    c.Extrusion(m, new Vector3(0f, h - 0.02f, z - 0.05f), new[] { new Vector2(-w * 0.56f, 0f), new Vector2(w * 0.56f, 0f), new Vector2(w * 0.5f, 0.1f), new Vector2(0f, 0.24f), new Vector2(-w * 0.5f, 0.1f) }, 0.1f);
                    for (int i = 0; i < 4; i++) Fusil(c, new Vector3(-w * 0.33f + i * w * 0.22f, 0.5f, -0.08f), default, 1.3f);
                    // Puerta izquierda cerrada con barrotes, derecha abierta.
                    for (int s = -1; s <= 1; s += 2)
                        using (c.Grupo(new Vector3(s * (w * 0.5f - 0.04f), 0.52f, z), new Vector3(0f, s > 0 ? 105f : 0f, 0f)))
                        {
                            float a = w * 0.5f - 0.05f, al = h - 0.62f;
                            Plana(c, Osc, new Vector3(-s * a * 0.5f, 0.02f, 0f), new Vector3(a, 0.05f, 0.035f));
                            Plana(c, Osc, new Vector3(-s * a * 0.5f, al, 0f), new Vector3(a, 0.05f, 0.035f));
                            for (int i = 0; i < 5; i++) c.Cilindro(Osc, new Vector3(-s * a * i / 4f, al * 0.5f, 0f), 0.012f, al, default, 6, 0f);
                        }
                    break;
                case "arcones":
                    for (int i = 0; i < 3; i++)
                    {
                        float a = w * (1f - i * 0.2f), al = h / 3f, y = i * al;
                        using (c.Grupo(new Vector3(i * 0.08f - 0.08f, y, 0f), new Vector3(0f, i == 1 ? 7f : i == 2 ? -9f : 0f, 0f)))
                        {
                            c.Caja(m, new Vector3(0f, al * 0.5f, 0f), new Vector3(a, al, d * (1f - i * 0.1f)), 0.03f);
                            Plana(c, Osc, new Vector3(0f, al * 0.72f, 0f), new Vector3(a + 0.02f, 0.035f, d * (1f - i * 0.1f) + 0.02f));
                            using (c.Detalle())
                                for (int s = -1; s <= 1; s += 2)
                                {
                                    Plana(c, "metal_claro", new Vector3(s * a * 0.3f, al * 0.62f, d * (0.5f - i * 0.05f) + 0.015f), new Vector3(0.06f, 0.1f, 0.03f));
                                    c.Toro(Osc, new Vector3(s * (a * 0.5f + 0.02f), al * 0.5f, 0f), 0.07f, 0.014f, new Vector3(0f, 0f, 90f), 10, 4);
                                }
                        }
                    }
                    break;
                case "panel":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Plana(c, Osc, new Vector3(s * (w * 0.5f - 0.08f), h * 0.5f, 0f), new Vector3(0.07f, h, 0.07f));
                        Plana(c, Osc, new Vector3(s * (w * 0.5f - 0.08f), 0.03f, 0f), new Vector3(0.1f, 0.06f, d));
                    }
                    Plana(c, m, new Vector3(0f, h * 0.68f, 0.04f), new Vector3(w, h * 0.6f, 0.04f));
                    for (int i = 0; i < 2; i++)
                        using (c.Grupo(new Vector3(-0.55f, h * (0.54f + 0.25f * i), 0.1f), new Vector3(0f, 0f, -90f))) Fusil(c, Vector3.zero, default, 1.05f);
                    for (int i = 0; i < 3; i++)
                    {
                        var p = new Vector3(0.65f, h * (0.5f + 0.17f * i), 0.09f);
                        Plana(c, Osc, p, new Vector3(0.24f, 0.07f, 0.04f));
                        Plana(c, Mad, p + new Vector3(-0.08f, -0.07f, 0f), new Vector3(0.07f, 0.12f, 0.035f), new Vector3(0f, 0f, -15f));
                    }
                    break;
                case "cubos":
                    for (int i = 0; i <= 4; i++) Plana(c, m, new Vector3(-w * 0.5f + i * w / 4f, h * 0.5f, 0f), new Vector3(0.04f, h, d));
                    for (int j = 0; j <= 3; j++) Plana(c, m, new Vector3(0f, 0.02f + j * (h - 0.04f) / 3f, 0f), new Vector3(w + 0.04f, 0.04f, d));
                    Plana(c, Osc, new Vector3(0f, h * 0.5f, -z), new Vector3(w, h, 0.03f));
                    for (int i = 0; i < 4; i++)
                        for (int j = 0; j < 3; j++)
                        {
                            float x = -w * 0.375f + i * w * 0.25f, y = j * h / 3f;
                            if ((i + j * 2) % 5 == 1) c.Bolsa("lona", new Vector3(x, y + 0.14f, 0f), new Vector3(0.32f, 0.22f, 0.3f));
                            else Puerta(c, m, x, y + 0.03f, z - 0.02f, w * 0.25f - 0.01f, h / 3f - 0.04f);
                        }
                    break;
                case "redondo":
                    c.Cilindro(m, new Vector3(0f, 0.06f, 0f), w * 0.5f, 0.12f, default, 16, 0.02f);
                    c.Cilindro(m, new Vector3(0f, h * 0.45f, 0f), 0.05f, h * 0.8f, default, 10);
                    c.Cilindro(m, new Vector3(0f, h * 0.62f, 0f), w * 0.22f, 0.06f, default, 14, 0.015f);
                    c.Esfera(Osc, new Vector3(0f, h * 0.87f, 0f), Vector3.one * 0.08f, default, 10);
                    for (int i = 0; i < 8; i++)
                    {
                        var giro = new Vector3(0f, i * 45f, 0f);
                        using (c.Grupo(Vector3.zero, giro)) Fusil(c, new Vector3(0f, 0.12f, w * 0.38f), new Vector3(-11f, 0f, 0f), 1.1f);
                    }
                    break;
                default: // estante con cajas de munición y cascos
                    for (int s = -1; s <= 1; s += 2)
                        for (int t = -1; t <= 1; t += 2) Plana(c, m, new Vector3(s * (w * 0.5f - 0.025f), h * 0.5f, t * (z - 0.025f)), new Vector3(0.05f, h, 0.05f));
                    for (int j = 0; j < 3; j++)
                    {
                        float y = 0.15f + j * (h - 0.17f) / 2f;
                        Plana(c, m, new Vector3(0f, y, 0f), new Vector3(w, 0.035f, d));
                        if (j < 2)
                            for (int i = 0; i < 3 - j; i++)
                            {
                                var p = new Vector3(-w * 0.3f + i * w * 0.3f, y + 0.14f, 0f);
                                Plana(c, "pintura_verde", p, new Vector3(w * 0.25f, 0.24f, d * 0.7f));
                                using (c.Detalle()) c.Toro(Osc, p + Vector3.up * 0.12f, 0.07f, 0.012f, new Vector3(90f, 0f, 0f), 10, 4, 180f);
                            }
                        else
                            for (int i = 0; i < 3; i++) c.Cupula("pintura_verde", new Vector3(-w * 0.3f + i * w * 0.3f, y, 0f), 0.16f, 0.15f, default, 12);
                    }
                    break;
            }
        }
    }
}
