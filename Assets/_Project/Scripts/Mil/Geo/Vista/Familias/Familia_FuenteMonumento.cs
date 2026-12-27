using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Fuentes, esculturas y obeliscos. E: tipo
    [FamiliaMil("fuente_monumento", "mobiliario")]
    public sealed class Familia_FuenteMonumento : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "platos");
            string piedra = c.Mat("m1", "piedra"), base_ = c.Mat("m2", "piedra_oscura");
            float a = f.Ancho, h = f.Alto, z = f.Fondo, r = a * 0.5f;

            void Pileta(float radio, float alto, int lados)
            {
                c.Revolucion(piedra, default, new[] { new Vector2(0f, 0f), new Vector2(radio, 0f), new Vector2(radio * 0.96f, alto * 0.75f), new Vector2(radio * 1.02f, alto), new Vector2(radio * 0.87f, alto), new Vector2(radio * 0.84f, alto * 0.35f), new Vector2(0f, alto * 0.35f) }, default, lados);
                c.Cilindro("agua", new Vector3(0f, alto * 0.55f, 0f), radio * 0.865f, alto * 0.45f, default, lados);
            }
            void Chorro(Vector3 p0, Vector3 cima, Vector3 p1, float radio = 0.045f) =>
                c.Tubo("metal_claro", new[] { p0, Vector3.Lerp(p0, cima, 0.6f) + Vector3.up * (cima.y - p0.y) * 0.25f, cima, Vector3.Lerp(cima, p1, 0.55f) + Vector3.up * (cima.y - p1.y) * 0.25f, p1 }, radio, 5, radio * 0.4f);

            if (tipo == "platos")
            {
                Pileta(r, 0.55f, 18);
                c.Tronco(base_, new Vector3(0f, h * 0.3f, 0f), r * 0.2f, r * 0.11f, h * 0.45f, default, 10);
                for (int k = 0; k < 2; k++)
                {
                    float y = h * (k == 0 ? 0.48f : 0.76f), rr = r * (k == 0 ? 0.55f : 0.32f);
                    c.Revolucion(piedra, new Vector3(0f, y, 0f), new[] { new Vector2(0f, 0f), new Vector2(rr * 0.3f, 0f), new Vector2(rr, h * 0.07f), new Vector2(rr * 0.9f, h * 0.08f), new Vector2(0f, h * 0.05f) }, default, 14);
                }
                c.Cilindro(base_, new Vector3(0f, h * 0.65f, 0f), r * 0.07f, h * 0.24f, default, 8);
                c.Cilindro(piedra, new Vector3(0f, h * 0.86f, 0f), r * 0.05f, h * 0.1f, default, 8);
                c.Esfera(piedra, new Vector3(0f, h * 0.94f, 0f), Vector3.one * h * 0.055f, default, 10);
                using (c.Detalle()) for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 45f) * Vector3.forward;
                    Chorro(d * r * 0.5f + Vector3.up * h * 0.54f, d * r * 0.62f + Vector3.up * h * 0.5f, d * r * 0.72f + Vector3.up * 0.42f, 0.045f);
                }
            }
            else if (tipo == "octogonal")
            {
                c.Cilindro(base_, new Vector3(0f, 0.05f, 0f), r * 1.12f, 0.1f, default, 8);
                Pileta(r, 0.45f, 8);
                c.Cilindro(base_, new Vector3(0f, 0.45f, 0f), r * 0.14f, 0.55f, default, 8);
                Chorro(new Vector3(0f, 0.7f, 0f), new Vector3(0f, h, 0f), new Vector3(0.06f, h * 0.9f, 0f), 0.11f);
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward;
                    c.Cilindro(base_, d * r * 0.93f + Vector3.up * 0.5f, 0.09f, 0.16f, default, 6);
                    Chorro(d * r * 0.9f + Vector3.up * 0.55f, d * r * 0.55f + Vector3.up * h * 0.5f, d * r * 0.24f + Vector3.up * 0.33f);
                }
            }
            else if (tipo == "espejo")
            {
                c.Caja(base_, new Vector3(0f, 0.06f, 0f), new Vector3(a, 0.12f, z), 0.02f);
                c.Caja("agua", new Vector3(0f, 0.2f, 0f), new Vector3(a - 0.3f, 0.2f, z - 0.3f), 0.01f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(piedra, new Vector3(0f, 0.22f, s * (z * 0.5f - 0.12f)), new Vector3(a, 0.36f, 0.24f), 0.05f);
                    c.Caja(piedra, new Vector3(s * (a * 0.5f - 0.12f), 0.22f, 0f), new Vector3(0.24f, 0.36f, z - 0.4f), 0.05f);
                }
                for (int i = 0; i < 5; i++)
                {
                    float x = (i - 2) * a * 0.18f, alto = h * (1f - Mathf.Abs(i - 2) * 0.22f);
                    c.Cilindro(base_, new Vector3(x, 0.33f, 0f), 0.09f, 0.12f, default, 8);
                    Chorro(new Vector3(x, 0.36f, 0f), new Vector3(x, alto, 0f), new Vector3(x + 0.05f, alto * 0.85f, 0f), 0.11f);
                }
            }
            else if (tipo == "obelisco")
            {
                for (int i = 0; i < 3; i++) c.Caja(base_, new Vector3(0f, 0.11f + i * 0.22f, 0f), new Vector3(a - i * a * 0.2f, 0.22f, a - i * a * 0.2f), 0.03f);
                c.Caja(piedra, new Vector3(0f, 0.95f, 0f), new Vector3(a * 0.34f, 0.6f, a * 0.34f), 0.05f);
                float y0 = 1.23f, punta = h * 0.09f;
                c.Tronco(piedra, new Vector3(0f, (y0 + h - punta) * 0.5f, 0f), a * 0.19f, a * 0.12f, h - punta - y0, new Vector3(0f, 45f, 0f), 4);
                c.Tronco(base_, new Vector3(0f, h - punta * 0.5f, 0f), a * 0.125f, 0.01f, punta, new Vector3(0f, 45f, 0f), 4);
                using (c.Detalle()) c.Caja("oxido", new Vector3(0f, 0.95f, a * 0.172f), new Vector3(a * 0.22f, 0.34f, 0.025f), 0.006f);
            }
            else if (tipo == "anillo")
            {
                c.Caja(base_, new Vector3(0f, 0.1f, 0f), new Vector3(a, 0.2f, z), 0.04f);
                c.Caja(piedra, new Vector3(0f, h * 0.17f, 0f), new Vector3(a * 0.5f, h * 0.26f, z * 0.7f), 0.05f);
                float R = h * 0.34f;
                c.Toro("oxido", new Vector3(0f, h * 0.28f + R, 0f), R, h * 0.055f, new Vector3(90f, 0f, 0f), 28, 8);
                c.Toro("acero", new Vector3(0f, h * 0.28f + R, 0f), R * 0.66f, h * 0.025f, new Vector3(90f, 40f, 0f), 22, 6);
                c.Tubo("acero", new[] { new Vector3(0f, h * 0.28f, 0f), new Vector3(0f, h * 0.28f + R * 0.4f, 0f) }, 0.05f, 6);
            }
            else if (tipo == "cubos")
            {
                c.Cilindro(base_, new Vector3(0f, 0.12f, 0f), r, 0.24f, default, 16);
                float y = 0.24f;
                float[] t = { 0.3f, 0.26f, 0.22f, 0.18f, 0.14f };
                float suma = 0f; foreach (var v in t) suma += v;
                for (int i = 0; i < 5; i++)
                {
                    float l = t[i] / suma * (h - 0.24f);
                    c.Caja(i % 2 == 0 ? "acero" : "oxido", new Vector3((i % 2 == 0 ? 0.06f : -0.08f) * i * 0.5f, y + l * 0.5f, 0f), new Vector3(l * 0.95f, l, l * 0.95f), 0.05f, new Vector3(0f, i * 31f, 0f));
                    y += l - 0.015f;
                }
            }
            else if (tipo == "columna")
            {
                c.Caja(base_, new Vector3(0f, 0.15f, 0f), new Vector3(a, 0.3f, a), 0.04f);
                c.Caja(piedra, new Vector3(0f, 0.65f, 0f), new Vector3(a * 0.68f, 0.7f, a * 0.68f), 0.05f);
                c.Toro(piedra, new Vector3(0f, 1.08f, 0f), r * 0.42f, 0.1f, default, 18, 8);
                c.Tronco(piedra, new Vector3(0f, (1.05f + h * 0.8f) * 0.5f, 0f), r * 0.38f, r * 0.3f, h * 0.8f - 1.05f, default, 14);
                c.Caja(piedra, new Vector3(0f, h * 0.81f, 0f), new Vector3(a * 0.52f, h * 0.035f, a * 0.52f), 0.03f);
                c.Esfera("oxido", new Vector3(0f, h * 0.82f + r * 0.36f, 0f), Vector3.one * r * 0.38f, default, 14);
                c.Tronco("oxido", new Vector3(0f, h * 0.82f + r * 0.76f + h * 0.05f, 0f), 0.06f, 0.005f, h * 0.12f, default, 8);
            }
            else if (tipo == "arco")
            {
                c.Caja(base_, new Vector3(0f, 0.1f, 0f), new Vector3(a, 0.2f, z), 0.03f);
                float luz = a * 0.44f, pil = (a - luz) * 0.5f - 0.1f, imp = h * 0.5f;
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (luz * 0.5f + pil * 0.5f);
                    c.Caja(piedra, new Vector3(x, 0.19f + imp * 0.5f, 0f), new Vector3(pil, imp, z * 0.8f), 0.04f);
                    c.Caja(base_, new Vector3(x, 0.19f + imp, 0f), new Vector3(pil * 1.12f, 0.12f, z * 0.9f), 0.03f);
                    c.Caja(piedra, new Vector3(x, imp + 0.2f + (h * 0.82f - imp - 0.2f) * 0.5f, 0f), new Vector3(pil * 0.8f, h * 0.82f - imp - 0.18f, z * 0.72f), 0.02f);
                    c.ColisionCaja(new Vector3(x, h * 0.45f, 0f), new Vector3(pil, h * 0.9f, z * 0.8f));
                }
                c.Arco(base_, new Vector3(0f, imp + 0.2f, 0f), luz, h * 0.82f - imp - 0.38f, 0.2f, z * 0.82f, default, 12);
                c.Caja(piedra, new Vector3(0f, h * 0.87f, 0f), new Vector3(a * 0.94f, h * 0.13f, z * 0.84f), 0.03f);
                c.Caja(base_, new Vector3(0f, h * 0.96f, 0f), new Vector3(a * 0.98f, h * 0.07f, z * 0.94f), 0.04f);
                c.ColisionCaja(new Vector3(0f, h * 0.88f, 0f), new Vector3(a, h * 0.24f, z * 0.9f));
            }
            else if (tipo == "lanzas")
            {
                c.Cilindro(base_, new Vector3(0f, 0.12f, 0f), r, 0.24f, default, 18);
                c.Cilindro(piedra, new Vector3(0f, 0.3f, 0f), r * 0.65f, 0.18f, default, 18);
                float[] alt = { 1f, 0.76f, 0.56f };
                for (int i = 0; i < 3; i++)
                {
                    var d = G.Eje(Vector3.up, i * 120f) * Vector3.forward;
                    var p0 = d * r * 0.42f + Vector3.up * 0.36f;
                    var p1 = -d * r * 0.2f + Vector3.up * h * alt[i];
                    c.Tubo("acero", new[] { p0, p1 }, 0.14f, 8, 0.015f);
                    c.Esfera("luz_cian", p1, Vector3.one * 0.07f, default, 8);
                }
                c.Toro("acero", new Vector3(0f, h * 0.35f, 0f), r * 0.24f, 0.06f, default, 18, 8);
                for (int i = 0; i < 3; i++)
                {
                    var d = G.Eje(Vector3.up, i * 120f) * Vector3.forward;
                    c.Tubo("acero", new[] { d * r * 0.24f + Vector3.up * h * 0.35f, d * r * 0.2f + Vector3.up * h * 0.35f }, 0.04f, 5);
                }
            }
            else // soldado: figura estilizada de bronce sobre pedestal
            {
                string bronce = "oxido";
                c.Caja(base_, new Vector3(0f, 0.15f, 0f), new Vector3(a, 0.3f, z), 0.04f);
                float y = h * 0.42f;
                c.Caja(piedra, new Vector3(0f, (0.28f + y) * 0.5f, 0f), new Vector3(a * 0.64f, y - 0.28f, z * 0.64f), 0.05f);
                c.Caja(base_, new Vector3(0f, y, 0f), new Vector3(a * 0.74f, 0.1f, z * 0.74f), 0.02f);
                float u = h - y - 0.05f;
                for (int s = -1; s <= 1; s += 2) c.Tubo(bronce, new[] { new Vector3(s * u * 0.13f, y, 0f), new Vector3(s * u * 0.07f, y + u * 0.45f, 0f) }, u * 0.055f, 8);
                c.Tronco(bronce, new Vector3(0f, y + u * 0.6f, 0f), u * 0.11f, u * 0.15f, u * 0.36f, default, 10);
                c.Esfera(bronce, new Vector3(0f, y + u * 0.85f, 0f), Vector3.one * u * 0.085f, default, 10);
                c.Cupula(bronce, new Vector3(0f, y + u * 0.88f, 0f), u * 0.11f, u * 0.08f, default, 10);
                c.Tubo(bronce, new[] { new Vector3(u * 0.14f, y + u * 0.73f, 0f), new Vector3(u * 0.26f, y + u * 0.56f, 0.04f), new Vector3(u * 0.22f, y + u * 0.45f, 0.1f) }, u * 0.04f, 6);
                c.Tubo(bronce, new[] { new Vector3(-u * 0.14f, y + u * 0.73f, 0f), new Vector3(-u * 0.27f, y + u * 0.85f, 0.04f), new Vector3(-u * 0.3f, y + u, 0.06f) }, u * 0.04f, 6);
                c.Tubo(base_, new[] { new Vector3(u * 0.24f, y, 0.1f), new Vector3(u * 0.21f, y + u * 0.58f, 0.1f) }, u * 0.025f, 6);
            }
            if (tipo == "platos" || tipo == "octogonal") c.ColisionCapsula(new Vector3(0f, 0.4f, 0f), r, r * 2f);
        }
    }
}
