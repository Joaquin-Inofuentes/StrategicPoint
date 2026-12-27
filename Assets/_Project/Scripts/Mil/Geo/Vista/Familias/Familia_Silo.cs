using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Silos. E: n, disp (linea|cuadro|triangulo|escalon), tope (cono|domo|plano), base (piso|patas|porton), extra (nada|escalera|elevador|pasarela|cinta)
    [FamiliaMil("silo", "industrial")]
    public sealed class Familia_Silo : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string disp = f.S("disp", "linea"), tope = f.S("tope", "cono"), baseS = f.S("base", "piso"), extra = f.S("extra", "escalera");
            int n = f.I("n", 1), aros = f.I("aros", 4);
            float r = f.F("radio", 1.8f), alto = f.Alto;
            string chapa = c.Mat("m1", "metal_claro"), herraje = c.Mat("m2", "acero_oscuro"), pintura = c.Mat("m3", "oxido");
            float cab = tope == "cono" ? r * 0.55f : tope == "domo" ? r * 0.65f : 0.2f;

            var pos = new Vector3[n];
            float paso = r * 2.12f;
            for (int i = 0; i < n; i++)
            {
                if (disp == "cuadro") pos[i] = new Vector3((i % ((n + 1) / 2) - ((n + 1) / 2 - 1) * 0.5f) * paso, 0f, (i < (n + 1) / 2 ? 0.5f : -0.5f) * paso);
                else if (disp == "triangulo") pos[i] = G.Eje(Vector3.up, i * 120f) * Vector3.forward * paso * 0.62f;
                else pos[i] = new Vector3((i - (n - 1) * 0.5f) * paso, 0f, 0f);
            }

            float techo = 0f, minX = 0f, maxX = 0f, maxZ = 0f;
            for (int i = 0; i < n; i++)
            {
                var o = pos[i];
                float a = disp == "escalon" ? alto * (1f - 0.2f * i) : alto;
                float tolva = baseS == "patas" ? r * 1.05f : 0f;
                float y0 = baseS == "patas" ? f.F("luz", 2f) + tolva : 0.35f;
                float h = a - cab - y0;
                techo = Mathf.Max(techo, y0 + h);
                minX = Mathf.Min(minX, o.x - r); maxX = Mathf.Max(maxX, o.x + r); maxZ = Mathf.Max(maxZ, o.z + r);
                c.Cilindro(chapa, o + Vector3.up * (y0 + h * 0.5f), r, h, default, n > 2 ? 16 : 20, 0.03f);
                if (tope == "cono")
                {
                    c.Tronco(chapa, o + Vector3.up * (y0 + h + cab * 0.5f - 0.02f), r * 1.05f, r * 0.14f, cab, default, 20);
                    c.Cilindro(herraje, o + Vector3.up * (a + 0.08f), r * 0.17f, 0.22f, default, 10);
                }
                else if (tope == "domo")
                {
                    c.Cupula(chapa, o + Vector3.up * (y0 + h - 0.02f), r, cab, default, 20);
                    c.Cilindro(herraje, o + Vector3.up * (a + 0.05f), r * 0.2f, 0.2f, default, 10);
                }
                else
                {
                    c.Cilindro(herraje, o + Vector3.up * (y0 + h + 0.06f), r * 1.06f, 0.16f, default, n > 2 ? 16 : 20);
                    using (c.Detalle())
                    {
                        c.Toro(pintura, o + Vector3.up * (y0 + h + 0.9f), r, 0.035f, default, 14, 4);
                        for (int k = 0; k < 6; k++)
                        {
                            var d = G.Eje(Vector3.up, k * 60f) * Vector3.forward * r;
                            c.Tubo(herraje, new[] { o + d + Vector3.up * (y0 + h), o + d + Vector3.up * (y0 + h + 0.9f) }, 0.03f, 3);
                        }
                    }
                }
                using (c.Detalle())
                    for (int k = 0; k < aros; k++) c.Toro(pintura, o + Vector3.up * (y0 + h * (k + 0.5f) / aros), r + 0.01f, 0.04f, default, n > 2 ? 16 : 20, n > 2 ? 3 : 5);

                if (baseS == "patas")
                {
                    c.Tronco(chapa, o + Vector3.up * (y0 - tolva * 0.5f + 0.01f), r * 0.18f, r, tolva, default, 20);
                    c.Cilindro(herraje, o + Vector3.up * (y0 - tolva - 0.15f), r * 0.16f, 0.35f, default, 10);
                    for (int k = 0; k < 4; k++)
                    {
                        var d = G.Eje(Vector3.up, k * 90f + 45f) * Vector3.forward * r * 0.93f;
                        var d2 = G.Eje(Vector3.up, k * 90f + 135f) * Vector3.forward * r * 0.93f;
                        c.Caja(herraje, o + d + Vector3.up * (y0 + 0.3f) * 0.5f, new Vector3(0.18f, y0 + 0.3f, 0.18f), 0.02f);
                        using (c.Detalle()) c.Tubo(herraje, new[] { o + d + Vector3.up * 0.25f, o + d2 + Vector3.up * (y0 - tolva * 0.6f) }, 0.04f, 5);
                    }
                }
                else
                {
                    c.Cilindro("hormigon", o + Vector3.up * 0.2f, r * 1.07f, 0.4f, default, n > 2 ? 14 : 20, n > 2 ? 0f : 0.04f);
                    if (baseS == "porton")
                        using (c.Detalle())
                        {
                            c.Caja(herraje, o + new Vector3(0f, 1.25f, r - 0.04f), new Vector3(1.15f, 1.9f, 0.16f), 0.03f);
                            c.Caja(pintura, o + new Vector3(0f, 1.2f, r + 0.03f), new Vector3(0.9f, 1.7f, 0.05f), 0.01f);
                        }
                }
                c.ColisionCapsula(o + Vector3.up * a * 0.5f, r, a);
                if (c.Colisiones.Count > 3) c.Colisiones.RemoveAt(c.Colisiones.Count - 1);
            }

            float frente = pos[0].z + r;
            if (extra == "escalera" || extra == "pasarela")
            {
                var o = pos[0];
                float z = r + 0.16f, h = (disp == "escalon" ? alto : techo + cab) - cab + 0.4f;
                using (c.Detalle())
                {
                    for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { o + new Vector3(s * 0.25f, 0f, z), o + new Vector3(s * 0.25f, h, z) }, 0.04f, 6);
                    int m = Mathf.Min(30, Mathf.RoundToInt(h / 0.4f));
                    for (int i = 1; i <= m; i++) c.Tubo(herraje, new[] { o + new Vector3(-0.25f, i * h / (m + 1), z), o + new Vector3(0.25f, i * h / (m + 1), z) }, 0.02f, 3);
                    for (int i = 0; i < 3; i++) c.Caja(herraje, o + new Vector3(0f, h * (0.95f - 0.3f * i), r + 0.07f), new Vector3(0.56f, 0.06f, 0.22f), 0.01f);
                }
            }
            if (extra == "pasarela")
            {
                float y = alto + 0.45f, len = maxX - minX - r;
                c.Caja(herraje, new Vector3(0f, y, 0f), new Vector3(len + 1f, 0.14f, 0.9f), 0.02f);
                for (int i = 0; i < n; i++) c.Caja(chapa, new Vector3(pos[i].x, y - 0.3f, 0f), new Vector3(0.36f, 0.6f, 0.36f), 0.03f);
                using (c.Detalle())
                    for (int s = -1; s <= 1; s += 2)
                    {
                        for (int i = 0; i <= 6; i++) c.Tubo(herraje, new[] { new Vector3((i / 6f - 0.5f) * len, y, s * 0.42f), new Vector3((i / 6f - 0.5f) * len, y + 1f, s * 0.42f) }, 0.03f, 5);
                        c.Tubo(pintura, new[] { new Vector3(-len * 0.5f, y + 1f, s * 0.42f), new Vector3(len * 0.5f, y + 1f, s * 0.42f) }, 0.045f, 6);
                    }
            }
            if (extra == "elevador")
            {
                float x = maxX + 0.75f, h = alto + 2.2f;
                c.Caja(pintura, new Vector3(x, h * 0.5f, 0f), new Vector3(0.55f, h, 0.45f), 0.05f);
                c.Caja(herraje, new Vector3(x, 0.45f, 0f), new Vector3(1.1f, 0.9f, 1f), 0.08f);
                c.Caja(herraje, new Vector3(x, h + 0.2f, 0f), new Vector3(0.9f, 0.75f, 0.65f), 0.15f);
                for (int i = 0; i < n; i++) c.Tubo(herraje, new[] { new Vector3(x, h, 0f), pos[i] + Vector3.up * ((disp == "escalon" ? alto * (1f - 0.2f * i) : alto) + 0.1f) }, 0.14f, 8);
            }
            if (extra == "cinta")
            {
                var a0 = new Vector3(maxX + alto * 0.7f, 0.5f, 0f);
                var a1 = new Vector3(pos[n - 1].x, alto + 2.6f, 0f);   // alto para pasar por encima del domo
                c.Tubo(herraje, new[] { a1, new Vector3(a1.x, alto, 0f) }, 0.18f, 8);   // bajada a la boca
                c.Tubo(pintura, new[] { a0, a1 }, 0.3f, 8);
                c.Caja(herraje, a0 + new Vector3(0f, -0.1f, 0f), new Vector3(1.4f, 0.8f, 1.1f), 0.08f);
                c.Caja(herraje, a1 + new Vector3(0f, -0.15f, 0f), new Vector3(0.7f, 0.6f, 0.8f), 0.08f);
                for (int i = 1; i <= 2; i++)
                {
                    var p = Vector3.Lerp(a0, a1, i * 0.27f);
                    for (int s = -1; s <= 1; s += 2) c.Tubo(herraje, new[] { new Vector3(p.x, 0f, s * 0.7f), p + new Vector3(0f, 0f, s * 0.2f) }, 0.08f, 6);
                }
            }
        }
    }
}
