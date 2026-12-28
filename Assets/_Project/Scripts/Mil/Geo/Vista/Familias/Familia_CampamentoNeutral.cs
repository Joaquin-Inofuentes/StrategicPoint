using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Campamento de criaturas neutrales. E: tipo (totem|alado|nido|nidoramas|tienda|fogata|jaula|costillar|portico|monolitos)
    [FamiliaMil("campamento_neutral", "modo")]
    public sealed class Familia_CampamentoNeutral : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string mad = c.Mat("m1", "madera"), osc = "madera_oscura", hueso = "yeso", pie = "piedra_oscura";
            var r = c.Azar(1);
            switch (f.S("tipo", "totem"))
            {
                case "totem":
                {
                    c.Roca(pie, new Vector3(0, h * 0.06f, 0), new Vector3(w * 0.5f, h * 0.09f, d * 0.5f), 2);
                    float y = h * 0.08f, paso = h * 0.25f;
                    for (int i = 0; i < 3; i++)
                    {
                        float a = w * (0.3f - i * 0.03f);
                        c.Cilindro(i == 1 ? pie : mad, new Vector3(0, y + paso * 0.5f, 0), a, paso, default, 10, 0.06f);
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Esfera("luz_ambar", new Vector3(s * a * 0.4f, y + paso * 0.62f, a * 0.9f), Vector3.one * a * 0.13f, default, 8);
                            c.Caja(pie, new Vector3(s * a * 0.4f, y + paso * 0.8f, a * 0.92f), new Vector3(a * 0.6f, a * 0.17f, a * 0.25f), 0.03f, new Vector3(0, 0, s * 18));
                        }
                        c.Caja(hueso, new Vector3(0, y + paso * 0.25f, a * 0.95f), new Vector3(a * 0.8f, a * 0.22f, a * 0.18f), 0.03f);
                        y += paso;
                    }
                    c.Esfera(hueso, new Vector3(0, y + h * 0.07f, 0), new Vector3(w * 0.2f, h * 0.09f, w * 0.2f), default, 12);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(hueso, new[] { new Vector3(s * w * 0.14f, y + h * 0.09f, 0), new Vector3(s * w * 0.42f, y + h * 0.11f, 0), new Vector3(s * w * 0.5f, y + h * 0.2f, 0) }, w * 0.07f, 7, 0.02f);
                    break;
                }
                case "alado":
                {
                    c.Caja(osc, new Vector3(0, 0.15f, 0), new Vector3(d, 0.3f, d), 0.08f);
                    c.Tronco(mad, new Vector3(0, h * 0.5f, 0), d * 0.22f, d * 0.16f, h * 0.95f, default, 10);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        var al = new[] { new Vector2(0, 0), new Vector2(s * w * 0.5f, h * 0.2f), new Vector2(s * w * 0.42f, h * 0.02f), new Vector2(s * w * 0.3f, h * 0.03f), new Vector2(s * w * 0.24f, -h * 0.09f), new Vector2(s * w * 0.12f, -h * 0.07f), new Vector2(0, -h * 0.13f) };
                        c.Extrusion(osc, new Vector3(s * d * 0.1f, h * 0.68f, 0), al, 0.14f);
                    }
                    c.Esfera(hueso, new Vector3(0, h * 0.93f, 0.05f), new Vector3(d * 0.27f, h * 0.07f, d * 0.27f), default, 12);
                    c.Tronco("oxido", new Vector3(0, h * 0.91f, d * 0.34f), d * 0.13f, 0.02f, d * 0.4f, new Vector3(105, 0, 0), 8);
                    for (int i = 0; i < 3; i++) c.Toro("oxido", new Vector3(0, h * (0.2f + i * 0.14f), 0), d * 0.22f, 0.05f, default, 12, 5);
                    break;
                }
                case "nido":
                {
                    c.Revolucion("tierra", Vector3.zero, new[] { new Vector2(w * 0.5f, 0), new Vector2(w * 0.44f, h * 0.55f), new Vector2(w * 0.34f, h * 0.62f), new Vector2(w * 0.24f, h * 0.25f), new Vector2(0.01f, h * 0.2f) }, default, 18);
                    for (int i = 0; i < 5; i++)
                    {
                        var p = G.Eje(Vector3.up, i * 72) * new Vector3(0, 0, i == 0 ? 0 : w * 0.14f);
                        c.Revolucion(hueso, p + Vector3.up * h * 0.18f, new[] { new Vector2(0.01f, 0), new Vector2(w * 0.07f, h * 0.15f), new Vector2(w * 0.075f, h * 0.4f), new Vector2(w * 0.045f, h * 0.68f), new Vector2(0.01f, h * 0.8f) }, new Vector3(r.Azar(-10, 10), 0, r.Azar(-10, 10)), 10);
                    }
                    for (int i = 0; i < 9; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 40 + 10);
                        c.Tubo(hueso, new[] { q * new Vector3(0, h * 0.35f, w * 0.42f), q * new Vector3(0, h * 0.75f, w * 0.49f), q * new Vector3(0, h, w * 0.4f) }, w * 0.025f, 6, 0.015f);
                    }
                    break;
                }
                case "nidoramas":
                {
                    c.Tronco(osc, new Vector3(0, h * 0.34f, 0), w * 0.13f, w * 0.08f, h * 0.68f, default, 9);
                    for (int i = 0; i < 4; i++)
                        c.Tubo(osc, new[] { new Vector3(0, h * 0.4f, 0), G.Eje(Vector3.up, i * 90 + 20) * new Vector3(0, h * 0.68f, w * 0.34f) }, w * 0.035f, 6);
                    for (int i = 0; i < 4; i++)
                        c.Toro(mad, new Vector3(r.Azar(-.05f, .05f), h * (0.68f + i * 0.045f), r.Azar(-.05f, .05f)), w * (0.34f + i * 0.04f), w * 0.05f, new Vector3(r.Azar(-6, 6), i * 30, r.Azar(-6, 6)), 14, 5);
                    c.Cilindro(mad, new Vector3(0, h * 0.68f, 0), w * 0.36f, 0.1f, default, 12);
                    for (int i = 0; i < 3; i++)
                        c.Esfera(hueso, G.Eje(Vector3.up, i * 120) * new Vector3(0, h * 0.79f, w * 0.13f), new Vector3(w * 0.1f, h * 0.085f, w * 0.1f), default, 10);
                    for (int i = 0; i < 12; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 30);
                        c.Tubo(osc, new[] { q * new Vector3(0, h * 0.72f, w * 0.36f), q * new Vector3(w * 0.14f, h * r.Azar(0.85f, 0.99f), w * 0.5f) }, 0.04f, 5, 0.01f);
                    }
                    c.ColisionCapsula(new Vector3(0, h * 0.5f, 0), w * 0.14f, h);
                    break;
                }
                case "tienda":
                {
                    var tri = new[] { new Vector2(-w * 0.5f, 0), new Vector2(w * 0.5f, 0), new Vector2(0, h * 0.85f) };
                    c.Extrusion("lona", new Vector3(0, 0, 0), tri, d * 0.9f);
                    c.Extrusion(osc, new Vector3(0, 0, d * 0.45f), new[] { new Vector2(-w * 0.16f, 0), new Vector2(w * 0.16f, 0), new Vector2(0, h * 0.5f) }, 0.08f);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = s * d * 0.47f;
                        c.Tubo(mad, new[] { new Vector3(-w * 0.5f, 0, z), new Vector3(w * 0.1f, h, z) }, 0.07f, 7);
                        c.Tubo(mad, new[] { new Vector3(w * 0.5f, 0, z), new Vector3(-w * 0.1f, h, z) }, 0.07f, 7);
                        c.Esfera(hueso, new Vector3(0, h * 0.87f, z + s * 0.08f), Vector3.one * h * 0.07f, default, 9);
                    }
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int k = -1; k <= 1; k++)
                        {
                            var pa = new Vector3(s * w * 0.62f, 0, k * d * 0.4f);
                            c.Tubo(osc, new[] { new Vector3(s * w * 0.3f, h * 0.34f, k * d * 0.4f), pa }, 0.025f, 5);
                            c.Tronco(mad, pa + Vector3.up * 0.12f, 0.06f, 0.02f, 0.26f, new Vector3(0, 0, -s * 20), 7);
                        }
                        c.Cilindro(mad, new Vector3(s * w * 0.42f, 0.2f, d * 0.52f), 0.06f, 0.4f, default, 8);
                        c.Esfera(hueso, new Vector3(s * w * 0.42f, 0.5f, d * 0.52f), Vector3.one * 0.14f, default, 10);
                    }
                    c.Tubo(mad, new[] { new Vector3(0, h * 0.84f, -d * 0.55f), new Vector3(0, h * 0.84f, d * 0.55f) }, 0.07f, 7);
                    break;
                }
                case "fogata":
                {
                    for (int i = 0; i < 9; i++)
                        c.Roca(pie, G.Eje(Vector3.up, i * 40) * new Vector3(0, 0.1f, w * 0.34f), new Vector3(0.22f, 0.17f, 0.18f), i, 0.3f, new Vector3(0, i * 40, 0));
                    for (int i = 0; i < 4; i++)
                        c.Tubo(mad, new[] { G.Eje(Vector3.up, i * 90 + 45) * new Vector3(0, 0.09f, w * 0.27f), new Vector3(0, h * 0.28f, 0) }, 0.09f, 7);
                    c.Cilindro("luz_ambar", new Vector3(0, 0.07f, 0), w * 0.16f, 0.14f, default, 12);
                    for (int i = 0; i < 3; i++)
                        c.Tronco("luz_ambar", new Vector3((i - 1) * 0.14f, 0.18f + h * (i == 1 ? 0.14f : 0.09f), 0), 0.12f, 0.01f, h * (i == 1 ? 0.28f : 0.18f), new Vector3(0, 0, (1 - i) * 12), 7);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        c.Tubo(mad, new[] { new Vector3(s * w * 0.46f, 0, 0), new Vector3(s * w * 0.46f, h, 0) }, 0.08f, 7);
                        c.Toro(mad, new Vector3(s * w * 0.46f, h * 0.76f, 0), 0.1f, 0.035f, default, 8, 5);
                    }
                    c.Tubo("oxido", new[] { new Vector3(-w * 0.5f, h * 0.76f, 0), new Vector3(w * 0.5f, h * 0.76f, 0) }, 0.04f, 6);
                    c.Esfera("oxido", new Vector3(0, h * 0.58f, 0), new Vector3(0.3f, 0.24f, 0.3f), default, 12);
                    c.Tubo("oxido", new[] { new Vector3(0, h * 0.58f, 0), new Vector3(0, h * 0.77f, 0) }, 0.025f, 5);
                    break;
                }
                case "jaula":
                {
                    c.Caja(osc, new Vector3(0, 0.1f, 0), new Vector3(w, 0.2f, d), 0.04f);
                    c.Caja(osc, new Vector3(0, h * 0.82f, 0), new Vector3(w, 0.16f, d), 0.04f);
                    for (int i = 0; i <= 5; i++)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Tubo(mad, new[] { new Vector3(-w * 0.46f + i * w * 0.184f, 0.15f, s * d * 0.45f), new Vector3(-w * 0.46f + i * w * 0.184f, h * 0.82f, s * d * 0.45f) }, 0.055f, 7);
                            if (i > 0 && i < 5) c.Tubo(mad, new[] { new Vector3(s * w * 0.46f, 0.15f, -d * 0.45f + i * d * 0.18f), new Vector3(s * w * 0.46f, h * 0.82f, -d * 0.45f + i * d * 0.18f) }, 0.055f, 7);
                        }
                    for (int i = -2; i <= 2; i++)
                        c.Tronco(hueso, new Vector3(i * w * 0.2f, h * 0.93f, d * 0.4f), 0.07f, 0.005f, h * 0.18f, default, 7);
                    c.Esfera(hueso, new Vector3(0, 0.36f, 0), Vector3.one * 0.18f, default, 10);
                    break;
                }
                case "costillar":
                {
                    c.Caja("tierra", new Vector3(0, 0.08f, 0), new Vector3(w * 0.7f, 0.16f, d), 0.06f);
                    for (int i = 0; i < 5; i++)
                    {
                        float z = -d * 0.38f + i * d * 0.17f, k = 1f - Mathf.Abs(i - 2) * 0.13f;
                        for (int s = -1; s <= 1; s += 2)
                            c.Tubo(hueso, new[] { new Vector3(s * w * 0.28f, 0.05f, z), new Vector3(s * w * 0.5f * k, h * 0.5f * k, z), new Vector3(s * w * 0.36f * k, h * 0.9f * k, z), new Vector3(s * w * 0.005f, h * k, z) }, 0.13f, 7, 0.035f);
                    }
                    c.Tubo(hueso, new[] { new Vector3(0, h * 0.72f, -d * 0.5f), new Vector3(0, h * 0.99f, 0), new Vector3(0, h * 0.72f, d * 0.4f) }, 0.12f, 8);
                    c.Esfera(hueso, new Vector3(0, h * 0.2f, d * 0.5f), new Vector3(w * 0.14f, h * 0.18f, d * 0.12f), default, 12);
                    for (int s = -1; s <= 1; s += 2) c.Esfera("luz_roja", new Vector3(s * w * 0.06f, h * 0.24f, d * 0.6f), Vector3.one * 0.08f, default, 7);
                    c.ColisionCaja(new Vector3(0, h * 0.2f, d * 0.5f), new Vector3(w * 0.28f, h * 0.36f, d * 0.24f));
                    break;
                }
                case "portico":
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            float x = s * (w * 0.3f + i * w * 0.09f), a = h * (0.82f - i * 0.17f);
                            c.Cilindro(mad, new Vector3(x, a * 0.5f, 0), w * 0.043f, a, default, 9);
                            c.Tronco(mad, new Vector3(x, a + w * 0.05f, 0), w * 0.043f, 0.01f, w * 0.11f, default, 9);
                        }
                        c.Esfera(hueso, new Vector3(s * w * 0.3f, h * 0.55f, w * 0.06f), Vector3.one * w * 0.05f, default, 9);
                        c.ColisionCaja(new Vector3(s * w * 0.39f, h * 0.4f, 0), new Vector3(w * 0.22f, h * 0.8f, d));
                    }
                    c.Tubo(osc, new[] { new Vector3(-w * 0.34f, h * 0.76f, 0), new Vector3(0, h * 0.88f, 0), new Vector3(w * 0.34f, h * 0.76f, 0) }, w * 0.035f, 8);
                    c.Esfera(hueso, new Vector3(0, h * 0.89f, w * 0.03f), new Vector3(w * 0.08f, h * 0.09f, w * 0.06f), default, 10);
                    for (int s = -1; s <= 1; s += 2)
                        c.Tubo(hueso, new[] { new Vector3(s * w * 0.06f, h * 0.92f, 0), new Vector3(s * w * 0.18f, h * 0.93f, 0), new Vector3(s * w * 0.2f, h, 0) }, w * 0.02f, 6, 0.01f);
                    break;
                }
                default: // monolitos
                {
                    c.Cilindro("piedra", new Vector3(0, 0.1f, 0), w * 0.5f, 0.2f, default, 16);
                    for (int i = 0; i < 6; i++)
                    {
                        var q = G.Eje(Vector3.up, i * 60);
                        float a = h * r.Azar(0.6f, 1f);
                        c.Roca(pie, q * new Vector3(0, a * 0.24f, w * 0.4f), new Vector3(w * 0.08f, a * 0.5f, w * 0.05f), i + 3, 0.2f, new Vector3(0, i * 60, 0));
                        c.Caja("luz_cian", q * new Vector3(0, a * 0.4f, w * 0.34f), new Vector3(w * 0.025f, a * 0.3f, w * 0.05f), 0.01f, new Vector3(0, i * 60, 0));
                    }
                    c.Roca("piedra", new Vector3(0, 0.37f, 0), new Vector3(w * 0.16f, 0.4f, w * 0.11f), 11, 0.15f);
                    c.Esfera("luz_cian", new Vector3(0, 0.86f, 0), Vector3.one * 0.2f, default, 10);
                    c.ColisionCaja(new Vector3(0, 0.4f, 0), new Vector3(w * 0.32f, 0.8f, w * 0.24f));
                    break;
                }
            }
        }
    }
}
