using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Kioscos y puestos callejeros. E: tipo
    [FamiliaMil("kiosco", "mobiliario")]
    public sealed class Familia_Kiosco : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "diarios");
            string cuerpo = c.Mat("m1", "pintura_verde"), toldo = c.Mat("m2", "lona"), hierro = "acero_oscuro";
            float a = f.Ancho, h = f.Alto, z = f.Fondo;
            var azar = c.Azar(2);

            void Palo(float x, float zz, float y0, float y1, float r = 0.035f) => c.Tubo(hierro, new[] { new Vector3(x, y0, zz), new Vector3(x, y1, zz) }, r, 6);
            void Rueda(float x, float zz, float r)
            {
                c.Toro(hierro, new Vector3(x, r + 0.04f, zz), r, 0.04f, new Vector3(90f, 0f, 0f), 12, 5);
                c.Cilindro(hierro, new Vector3(x, r + 0.04f, zz), 0.05f, 0.1f, new Vector3(90f, 0f, 0f), 8);
                for (int i = 0; i < 3; i++) { var d = G.Eje(Vector3.forward, i * 60f) * Vector3.right * r; var o = new Vector3(x, r + 0.04f, zz); c.Tubo(hierro, new[] { o - d, o + d }, 0.014f, 4); }
            }

            if (tipo == "diarios")
            {
                c.Caja(cuerpo, new Vector3(0f, h * 0.45f, -z * 0.3f), new Vector3(a, h * 0.9f, z * 0.3f), 0.03f);
                for (int s = -1; s <= 1; s += 2) c.Caja(cuerpo, new Vector3(s * (a * 0.5f - 0.07f), h * 0.45f, 0f), new Vector3(0.14f, h * 0.9f, z * 0.6f), 0.02f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.2f, z * 0.1f), new Vector3(a - 0.1f, h * 0.4f, z * 0.36f), 0.02f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.41f, z * 0.14f), new Vector3(a, 0.06f, z * 0.45f), 0.012f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.93f, -z * 0.05f), new Vector3(a * 1.08f, h * 0.12f, z * 0.82f), 0.04f);
                c.Caja(toldo, new Vector3(0f, h * 0.83f, z * 0.5f), new Vector3(a, 0.04f, z * 0.48f), 0.008f, new Vector3(20f, 0f, 0f));
                for (int k = 0; k < 2; k++)
                    for (int i = 0; i < 3; i++)
                        using (c.Detalle()) c.Caja((k + i) % 2 == 1 ? "pintura_blanca" : "pintura_roja", new Vector3((i - 1) * a * 0.25f, h * (0.54f + 0.15f * k), -z * 0.14f), new Vector3(a * 0.2f, h * 0.11f, 0.05f), 0.006f);
            }
            else if (tipo == "octogonal")
            {
                float r = a * 0.42f;
                c.Cilindro(hierro, new Vector3(0f, 0.08f, 0f), r * 1.1f, 0.16f, default, 8);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.22f, 0f), r, h * 0.34f, default, 8);
                c.Cilindro("madera", new Vector3(0f, h * 0.4f, 0f), r * 1.12f, 0.07f, default, 8);
                c.Cilindro("vidrio", new Vector3(0f, h * 0.53f, 0f), r * 0.86f, h * 0.26f, default, 8);
                for (int i = 0; i < 8; i++)
                {
                    var d = G.Eje(Vector3.up, i * 45f) * Vector3.forward * (r * 0.92f);
                    c.Tubo(cuerpo, new[] { d + Vector3.up * h * 0.38f, d + Vector3.up * h * 0.68f }, 0.04f, 5);
                }
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.69f, 0f), r * 1.2f, h * 0.08f, default, 8);
                c.Revolucion(toldo, new Vector3(0f, h * 0.72f, 0f), new[] { new Vector2(0f, 0f), new Vector2(r * 1.3f, 0f), new Vector2(r * 0.95f, h * 0.08f), new Vector2(r * 0.55f, h * 0.17f), new Vector2(r * 0.18f, h * 0.2f), new Vector2(0f, h * 0.2f) }, default, 8);
                c.Esfera(hierro, new Vector3(0f, h * 0.95f, 0f), Vector3.one * 0.11f, default, 8);
                c.Cilindro(hierro, new Vector3(0f, h * 0.99f, 0f), 0.02f, 0.16f, default, 6);
            }
            else if (tipo == "carrito")
            {
                c.Caja(cuerpo, new Vector3(0f, 0.68f, 0f), new Vector3(a * 0.8f, 0.55f, z * 0.75f), 0.05f);
                c.Caja("metal_claro", new Vector3(0f, 0.98f, 0f), new Vector3(a * 0.88f, 0.06f, z * 0.85f), 0.012f);
                for (int s = -1; s <= 1; s += 2) Rueda(a * 0.2f, s * z * 0.42f, 0.22f);
                Palo(-a * 0.33f, 0f, 0f, 0.5f, 0.045f);
                c.Tubo(hierro, new[] { new Vector3(a * 0.38f, 0.85f, -z * 0.3f), new Vector3(a * 0.56f, 0.95f, -z * 0.3f), new Vector3(a * 0.56f, 0.95f, z * 0.3f), new Vector3(a * 0.38f, 0.85f, z * 0.3f) }, 0.025f, 6);
                Palo(-a * 0.15f, 0f, 0.98f, h - 0.1f, 0.025f);
                c.Revolucion(toldo, new Vector3(-a * 0.15f, h - 0.35f, 0f), new[] { new Vector2(0f, 0.2f), new Vector2(a * 0.62f, 0f), new Vector2(a * 0.63f, 0.04f), new Vector2(a * 0.35f, 0.24f), new Vector2(0f, 0.34f) }, default, 10);
                using (c.Detalle()) for (int i = 0; i < 3; i++) c.Cilindro("metal_claro", new Vector3(a * (0.02f + 0.14f * i), 1.07f, 0f), 0.09f, 0.14f, default, 6);
            }
            else if (tipo == "feria")
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2) { c.Tubo("madera", new[] { new Vector3(s * a * 0.47f, 0f, t * z * 0.45f), new Vector3(s * a * 0.47f, h * 0.76f, t * z * 0.45f) }, 0.035f, 5); c.Tubo("madera", new[] { new Vector3(s * a * 0.4f, 0f, t * z * 0.25f), new Vector3(s * a * 0.4f, 0.8f, t * z * 0.25f) }, 0.045f, 5); }
                c.Caja("madera", new Vector3(0f, 0.82f, 0f), new Vector3(a * 0.92f, 0.08f, z * 0.7f), 0.015f);
                int n = 3;
                for (int i = 0; i < n; i++)
                {
                    float x = -a * 0.5f + (i + 0.5f) * a / n;
                    string m = i % 2 == 0 ? toldo : cuerpo;
                    for (int t = -1; t <= 1; t += 2)
                        c.Caja(m, new Vector3(x, h * 0.86f, t * z * 0.28f), new Vector3(a / n * 1.02f, 0.04f, z * 0.63f), 0.006f, new Vector3(t * 27f, 0f, 0f));
                }
                for (int t = -1; t <= 1; t += 2) c.Tubo("madera", new[] { new Vector3(-a * 0.48f, h * 0.76f, t * z * 0.46f), new Vector3(a * 0.48f, h * 0.76f, t * z * 0.46f) }, 0.03f, 4);
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * a * 0.28f;
                    c.Caja("madera", new Vector3(x, 0.93f, 0f), new Vector3(a * 0.23f, 0.16f, z * 0.45f), 0.015f);
                    using (c.Detalle()) c.Bolsa(i % 2 == 0 ? cuerpo : toldo, new Vector3(x + azar.Azar(-0.02f, 0.02f), 1.04f, 0f), new Vector3(a * 0.2f, 0.13f, z * 0.38f));
                }
            }
            else if (tipo == "panchos")
            {
                c.Caja(cuerpo, new Vector3(0f, 0.8f, 0f), new Vector3(a * 0.86f, 0.7f, z * 0.7f), 0.08f);
                c.Caja("metal_claro", new Vector3(0f, 1.18f, 0f), new Vector3(a * 0.96f, 0.08f, z * 0.84f), 0.02f);
                for (int s = -1; s <= 1; s += 2) { Rueda(-a * 0.26f, s * z * 0.4f, 0.34f); Palo(a * 0.36f, s * z * 0.22f, 0f, 0.5f, 0.04f); }
                for (int s = -1; s <= 1; s += 2) for (int t = -1; t <= 1; t += 2) Palo(s * a * 0.4f, t * z * 0.3f, 1.2f, h - 0.14f, 0.022f);
                c.Caja(toldo, new Vector3(0f, h - 0.1f, 0f), new Vector3(a, 0.2f, z), 0.08f);
                c.Caja("metal_claro", new Vector3(-a * 0.2f, 1.36f, 0f), new Vector3(a * 0.4f, 0.3f, z * 0.55f), 0.02f);
                using (c.Detalle()) c.Caja(cuerpo, new Vector3(0f, h - 0.1f, z * 0.5f), new Vector3(a * 0.6f, 0.13f, 0.03f), 0.006f);
            }
            else if (tipo == "container")
            {
                c.Caja(hierro, new Vector3(0f, 0.14f, 0f), new Vector3(a * 0.96f, 0.28f, z * 0.9f), 0.02f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.53f, -z * 0.06f), new Vector3(a, h * 0.88f, z * 0.82f), 0.03f);
                c.Caja("vidrio", new Vector3(-a * 0.16f, h * 0.58f, z * 0.35f), new Vector3(a * 0.55f, h * 0.34f, 0.04f), 0.006f);
                c.Caja(toldo, new Vector3(-a * 0.16f, h * 0.39f, z * 0.42f), new Vector3(a * 0.62f, 0.07f, 0.24f), 0.012f);
                c.Caja(toldo, new Vector3(-a * 0.16f, h * 0.84f, z * 0.56f), new Vector3(a * 0.6f, 0.05f, z * 0.45f), 0.01f, new Vector3(-12f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { new Vector3(-a * 0.16f + s * a * 0.27f, h * 0.55f, z * 0.34f), new Vector3(-a * 0.16f + s * a * 0.27f, h * 0.86f, z * 0.68f) }, 0.018f, 5);
                c.Caja(hierro, new Vector3(a * 0.32f, h * 0.45f, z * 0.35f), new Vector3(a * 0.22f, h * 0.68f, 0.04f), 0.008f);
                using (c.Detalle()) { for (int i = 0; i < 6; i++) c.Caja(cuerpo, new Vector3(-a * 0.45f + i * a * 0.18f, h * 0.53f, -z * 0.47f), new Vector3(0.07f, h * 0.82f, 0.05f), 0.01f); c.Caja(hierro, new Vector3(a * 0.2f, h + 0.03f, -z * 0.1f), new Vector3(0.7f, 0.24f, 0.55f), 0.04f); }
            }
            else if (tipo == "flores")
            {
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.22f + i * 0.28f, zz = z * (0.3f - i * 0.28f);
                    c.Caja("madera", new Vector3(0f, y * 0.5f, zz), new Vector3(a * 0.92f, y, z * 0.28f), 0.015f);
                    for (int k = 0; k < 4; k++)
                    {
                        float x = (k - 1.5f) * a * 0.22f;
                        c.Tronco("madera", new Vector3(x, y + 0.11f, zz), 0.08f, 0.11f, 0.22f, default, 6);
                        c.Roca((k + i) % 2 == 0 ? "pintura_roja" : "pintura_amarilla", new Vector3(x, y + 0.3f, zz), new Vector3(0.14f, 0.11f, 0.13f), i * 7 + k, 0.35f, default, 0.5f, 0);
                    }
                }
                for (int s = -1; s <= 1; s += 2) { c.Tubo("madera", new[] { new Vector3(s * a * 0.5f, 0f, -z * 0.45f), new Vector3(s * a * 0.5f, h, -z * 0.45f) }, 0.035f, 6); c.Tubo("madera", new[] { new Vector3(s * a * 0.5f, 0f, z * 0.48f), new Vector3(s * a * 0.5f, h * 0.76f, z * 0.48f) }, 0.035f, 6); }
                c.Caja(toldo, new Vector3(0f, h * 0.88f, 0f), new Vector3(a * 1.08f, 0.05f, z * 1.1f), 0.01f, new Vector3(Mathf.Atan2(h * 0.24f, z * 0.93f) * Mathf.Rad2Deg, 0f, 0f));
            }
            else if (tipo == "sombrilla")
            {
                c.Cilindro(hierro, new Vector3(0f, 0.06f, 0f), 0.24f, 0.12f, default, 12);
                Palo(0f, 0f, 0f, h - 0.1f, 0.03f);
                c.Revolucion(toldo, new Vector3(0f, h - 0.45f, 0f), new[] { new Vector2(0f, 0.27f), new Vector2(a * 0.5f, 0f), new Vector2(a * 0.5f, 0.05f), new Vector2(a * 0.3f, 0.3f), new Vector2(0f, 0.45f) }, default, 8);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * a * 0.26f;
                    c.Caja(cuerpo, new Vector3(x, 0.76f, 0f), new Vector3(a * 0.3f, 0.07f, z * 0.3f), 0.012f);
                    for (int t = -1; t <= 1; t += 2) c.Tubo(hierro, new[] { new Vector3(x - a * 0.12f, 0f, t * z * 0.12f), new Vector3(x + a * 0.12f, 0.74f, t * z * 0.12f) }, 0.022f, 5);
                    for (int t = -1; t <= 1; t += 2) c.Tubo(hierro, new[] { new Vector3(x + a * 0.12f, 0f, t * z * 0.12f), new Vector3(x - a * 0.12f, 0.74f, t * z * 0.12f) }, 0.022f, 5);
                    using (c.Detalle()) for (int k = 0; k < 3; k++) c.Caja(cuerpo, new Vector3(x + (k - 1) * a * 0.09f, 0.85f, 0f), new Vector3(a * 0.07f, 0.12f, z * 0.2f), 0.015f);
                }
            }
            else if (tipo == "trailer")
            {
                float y = 0.42f;
                c.CajaRedonda(cuerpo, new Vector3(0f, y + (h - y) * 0.5f, 0f), new Vector3(a * 0.84f, h - y, z * 0.9f), 0.45f);
                c.Caja("vidrio", new Vector3(0f, h * 0.67f, z * 0.45f), new Vector3(a * 0.5f, h * 0.27f, 0.06f), 0.01f);
                c.Caja("metal_claro", new Vector3(0f, h * 0.52f, z * 0.5f), new Vector3(a * 0.56f, 0.06f, 0.22f), 0.012f);
                c.Caja(toldo, new Vector3(0f, h * 0.87f, z * 0.66f), new Vector3(a * 0.56f, 0.04f, z * 0.45f), 0.008f, new Vector3(-10f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2) c.Cilindro(hierro, new Vector3(a * 0.05f, 0.32f, s * z * 0.4f), 0.32f, 0.22f, new Vector3(90f, 0f, 0f), 14);
                c.Tubo(hierro, new[] { new Vector3(-a * 0.38f, y + 0.1f, 0f), new Vector3(-a * 0.58f, y + 0.05f, 0f) }, 0.05f, 6);
                Palo(-a * 0.55f, 0f, 0f, y + 0.08f, 0.04f);
                Palo(a * 0.34f, 0f, 0f, y + 0.1f, 0.05f);
                using (c.Detalle()) c.Cilindro("metal_claro", new Vector3(a * 0.18f, h + 0.08f, 0f), 0.2f, 0.2f, default, 12);
            }
            else // alas: puesto de revistas con puertas abiertas y frontón
            {
                float w = a * 0.5f;
                c.Caja(cuerpo, new Vector3(0f, h * 0.4f, -z * 0.25f), new Vector3(w, h * 0.8f, z * 0.45f), 0.025f);
                for (int s = -1; s <= 1; s += 2)
                {
                    using (c.Grupo(new Vector3(s * w * 0.5f, 0f, -z * 0.02f), new Vector3(0f, -s * 28f, 0f)))
                    {
                        c.Caja(cuerpo, new Vector3(s * a * 0.14f, h * 0.4f, 0f), new Vector3(a * 0.28f, h * 0.8f, 0.07f), 0.015f);
                        using (c.Detalle()) for (int k = 0; k < 4; k++) c.Caja(k % 2 == 0 ? toldo : "pintura_blanca", new Vector3(s * a * 0.14f, h * (0.18f + k * 0.17f), 0.06f), new Vector3(a * 0.22f, h * 0.12f, 0.06f), 0.006f);
                    }
                }
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.79f, -z * 0.18f), new[] { new Vector2(-w * 0.62f, 0f), new Vector2(w * 0.62f, 0f), new Vector2(w * 0.62f, h * 0.08f), new Vector2(0f, h * 0.22f), new Vector2(-w * 0.62f, h * 0.08f) }, z * 0.65f);
                c.Caja("madera", new Vector3(0f, h * 0.34f, z * 0.08f), new Vector3(w * 0.96f, 0.08f, z * 0.25f), 0.015f);
                using (c.Detalle()) c.Caja("pintura_blanca", new Vector3(0f, h * 0.87f, z * 0.15f), new Vector3(w * 0.7f, h * 0.07f, 0.03f), 0.006f);
            }
        }
    }
}
