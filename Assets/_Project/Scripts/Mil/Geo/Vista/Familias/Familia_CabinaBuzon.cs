using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cabinas, buzones, hidrantes y armarios de calle. E: tipo
    [FamiliaMil("cabina_buzon", "mobiliario")]
    public sealed class Familia_CabinaBuzon : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "cabina");
            string cuerpo = c.Mat("m1", "pintura_roja"), hierro = "acero_oscuro";
            float a = f.Ancho, h = f.Alto, z = f.Fondo, r = a * 0.5f;
            var x90 = new Vector3(90f, 0f, 0f);
            var z90 = new Vector3(0f, 0f, 90f);

            Vector2[] Arco(float radio, float alto, float y0)
            {
                var p = new Vector2[11];
                p[0] = new Vector2(-radio, y0); p[10] = new Vector2(radio, y0);
                for (int i = 1; i < 10; i++) { float t = i / 10f * Mathf.PI; p[i] = new Vector2(-Mathf.Cos(t) * radio, y0 + Mathf.Max(0.02f, Mathf.Sin(t) * alto)); }
                System.Array.Reverse(p);
                return p;
            }
            void Telefono(Vector3 p)
            {
                c.Caja(hierro, p, new Vector3(0.24f, 0.36f, 0.12f), 0.025f);
                c.Tubo(hierro, new[] { p + new Vector3(-0.08f, 0.1f, 0.07f), p + new Vector3(-0.14f, 0f, 0.1f), p + new Vector3(-0.08f, -0.12f, 0.07f) }, 0.025f, 6);
            }

            if (tipo == "cabina")
            {
                c.Caja("hormigon", new Vector3(0f, 0.05f, 0f), new Vector3(a * 1.06f, 0.1f, z * 1.06f), 0.02f);
                for (int s = -1; s <= 1; s += 2) for (int t = -1; t <= 1; t += 2)
                    c.Caja(cuerpo, new Vector3(s * (r - 0.05f), h * 0.45f, t * (z * 0.5f - 0.05f)), new Vector3(0.1f, h * 0.82f, 0.1f), 0.02f);
                c.Caja("vidrio", new Vector3(0f, h * 0.45f, 0f), new Vector3(a - 0.12f, h * 0.78f, z - 0.12f), 0.01f);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++) c.Caja(cuerpo, new Vector3(0f, h * (0.22f + i * 0.17f), 0f), new Vector3(a - 0.08f, 0.035f, z - 0.08f), 0.006f);
                c.Caja(cuerpo, new Vector3(0f, 0.22f, 0f), new Vector3(a - 0.04f, 0.3f, z - 0.04f), 0.02f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.86f, 0f), new Vector3(a, h * 0.1f, z), 0.025f);
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.9f, 0f), Arco(r * 0.96f, h * 0.09f, 0f), z * 0.96f);
                c.Caja("pintura_blanca", new Vector3(0f, h * 0.86f, z * 0.5f), new Vector3(a * 0.7f, h * 0.05f, 0.02f), 0.004f);
            }
            else if (tipo == "campana")
            {
                c.Cilindro(hierro, new Vector3(0f, 0.05f, -z * 0.3f), 0.2f, 0.1f, default, 12);
                c.Cilindro(hierro, new Vector3(0f, h * 0.45f, -z * 0.3f), 0.055f, h * 0.9f, default, 10);
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.76f, -z * 0.18f), Arco(r, h * 0.24f, 0f), z * 0.14f);
                for (int s = -1; s <= 1; s += 2) c.Caja(cuerpo, new Vector3(s * (r - 0.03f), h * 0.67f, z * 0.12f), new Vector3(0.06f, h * 0.2f, z * 0.74f), 0.02f);
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.76f, z * 0.12f), new[] { new Vector2(-r, 0f), new Vector2(-r, 0.06f), new Vector2(-r * 0.6f, h * 0.2f), new Vector2(0f, h * 0.24f), new Vector2(r * 0.6f, h * 0.2f), new Vector2(r, 0.06f), new Vector2(r, 0f), new Vector2(r * 0.9f, 0f), new Vector2(r * 0.55f, h * 0.16f), new Vector2(0f, h * 0.2f), new Vector2(-r * 0.55f, h * 0.16f), new Vector2(-r * 0.9f, 0f) }, z * 0.74f, default, 0.01f);
                Telefono(new Vector3(0f, h * 0.7f, -z * 0.06f));
                c.Caja("metal_claro", new Vector3(0f, h * 0.55f, -z * 0.02f), new Vector3(a * 0.8f, 0.04f, z * 0.4f), 0.01f);
            }
            else if (tipo == "doble")
            {
                c.Caja(hierro, new Vector3(0f, 0.06f, 0f), new Vector3(a, 0.12f, z), 0.02f);
                for (int i = -1; i <= 1; i++)
                {
                    c.Caja(cuerpo, new Vector3(i * (r - 0.06f), h * 0.5f, 0f), new Vector3(0.1f, h * 0.92f, z * 0.9f), 0.025f);
                }
                c.Caja("vidrio", new Vector3(0f, h * 0.5f, -z * 0.42f), new Vector3(a - 0.15f, h * 0.8f, 0.03f), 0.006f);
                c.Caja(hierro, new Vector3(0f, h * 0.95f, 0f), new Vector3(a * 1.08f, h * 0.08f, z * 1.08f), 0.03f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Telefono(new Vector3(s * a * 0.24f, h * 0.55f, -z * 0.34f));
                    c.Caja(hierro, new Vector3(s * a * 0.24f, h * 0.42f, -z * 0.3f), new Vector3(a * 0.4f, 0.04f, z * 0.25f), 0.01f);
                    c.Caja("luz_ambar", new Vector3(s * a * 0.24f, h * 0.88f, z * 0.2f), new Vector3(a * 0.3f, 0.07f, 0.16f), 0.02f);
                }
            }
            else if (tipo == "pilar")
            {
                c.Cilindro(hierro, new Vector3(0f, h * 0.06f, 0f), r * 0.95f, h * 0.12f, default, 16);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.45f, 0f), r * 0.82f, h * 0.68f, default, 16);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.82f, 0f), r, h * 0.08f, default, 16);
                c.Cupula(cuerpo, new Vector3(0f, h * 0.855f, 0f), r * 0.92f, h * 0.11f, default, 16);
                c.Esfera(cuerpo, new Vector3(0f, h * 0.97f, 0f), Vector3.one * r * 0.18f, default, 8);
                c.Caja(hierro, new Vector3(0f, h * 0.68f, r * 0.8f), new Vector3(r * 0.9f, 0.06f, 0.06f), 0.012f);
                c.Caja("pintura_blanca", new Vector3(0f, h * 0.5f, r * 0.81f), new Vector3(r * 0.7f, h * 0.14f, 0.03f), 0.006f);
            }
            else if (tipo == "poste")
            {
                c.Cilindro("hormigon", new Vector3(0f, 0.03f, 0f), 0.16f, 0.06f, default, 10);
                c.Cilindro(hierro, new Vector3(0f, h * 0.3f, 0f), 0.05f, h * 0.6f, default, 8);
                c.Extrusion(cuerpo, new Vector3(0f, h * 0.57f, 0f), new[] { new Vector2(-r, 0f), new Vector2(r, 0f), new Vector2(r, h * 0.22f), new Vector2(r * 0.87f, h * 0.33f), new Vector2(r * 0.5f, h * 0.41f), new Vector2(0f, h * 0.43f), new Vector2(-r * 0.5f, h * 0.41f), new Vector2(-r * 0.87f, h * 0.33f), new Vector2(-r, h * 0.22f) }, z);
                c.Caja(hierro, new Vector3(0f, h * 0.84f, z * 0.5f), new Vector3(a * 0.6f, 0.04f, 0.03f), 0.008f);
                c.Caja("pintura_amarilla", new Vector3(r + 0.02f, h * 0.88f, -z * 0.1f), new Vector3(0.03f, h * 0.26f, 0.05f), 0.006f);
                c.Caja("pintura_amarilla", new Vector3(r + 0.02f, h * 0.99f, -z * 0.1f + 0.08f), new Vector3(0.03f, 0.09f, 0.15f), 0.006f);
            }
            else if (tipo == "casilleros")
            {
                for (int s = -1; s <= 1; s += 2) c.Caja(hierro, new Vector3(s * a * 0.42f, 0.1f, 0f), new Vector3(0.1f, 0.2f, z * 0.8f), 0.015f);
                c.Caja(cuerpo, new Vector3(0f, 0.18f + (h - 0.3f) * 0.5f, 0f), new Vector3(a, h - 0.3f, z * 0.9f), 0.025f);
                for (int i = 0; i < 3; i++) for (int k = 0; k < 2; k++)
                {
                    var p = new Vector3((i - 1) * a * 0.31f, 0.5f + k * (h - 0.62f) / 1.8f, z * 0.45f);
                    c.Caja("metal_claro", p, new Vector3(a * 0.28f, (h - 0.6f) / 2.15f, 0.03f), 0.006f);
                    using (c.Fino()) c.Tubo(hierro, new[] { p + new Vector3(a * 0.09f, -0.05f, 0.025f), p + new Vector3(a * 0.09f, 0.05f, 0.025f) }, 0.015f, 4);
                }
                c.Caja(hierro, new Vector3(0f, h - 0.07f, z * 0.1f), new Vector3(a * 1.12f, 0.09f, z * 1.3f), 0.02f, new Vector3(6f, 0f, 0f));
            }
            else if (tipo == "hidrante")
            {
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.05f, 0f), r * 0.75f, h * 0.1f, default, 14);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.4f, 0f), r * 0.52f, h * 0.62f, default, 14);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.72f, 0f), r * 0.68f, h * 0.08f, default, 14);
                c.Cupula(cuerpo, new Vector3(0f, h * 0.75f, 0f), r * 0.55f, h * 0.18f, default, 14);
                c.Cilindro(hierro, new Vector3(0f, h * 0.95f, 0f), r * 0.14f, h * 0.1f, default, 6);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(cuerpo, new Vector3(s * r * 0.64f, h * 0.55f, 0f), r * 0.24f, r * 0.45f, z90, 10);
                    c.Cilindro(hierro, new Vector3(s * r * 0.92f, h * 0.55f, 0f), r * 0.29f, r * 0.16f, z90, 8);
                }
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.42f, r * 0.6f), r * 0.34f, r * 0.5f, x90, 12);
                c.Cilindro(hierro, new Vector3(0f, h * 0.42f, r * 0.9f), r * 0.39f, r * 0.14f, x90, 8);
            }
            else if (tipo == "columna")
            {
                c.Cilindro("hormigon", new Vector3(0f, 0.04f, 0f), r * 0.55f, 0.08f, default, 12);
                c.Cilindro(cuerpo, new Vector3(0f, h * 0.46f, 0f), 0.09f, h * 0.88f, default, 10);
                c.Cilindro(hierro, new Vector3(0f, h * 0.2f, 0f), 0.14f, 0.1f, default, 10);
                c.Tubo(cuerpo, new[] { new Vector3(-r * 0.8f, h * 0.68f, 0f), new Vector3(-r * 0.7f, h * 0.83f, 0f), new Vector3(0f, h * 0.85f, 0f), new Vector3(r * 0.7f, h * 0.83f, 0f), new Vector3(r * 0.8f, h * 0.68f, 0f) }, 0.07f, 8);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(hierro, new Vector3(s * r * 0.8f, h * 0.67f, 0f), 0.095f, 0.09f, default, 10);
                    c.Toro(hierro, new Vector3(s * 0.19f, h * 0.91f, 0f), 0.11f, 0.018f, x90, 12, 5);
                }
                c.Cupula(hierro, new Vector3(0f, h * 0.89f, 0f), 0.11f, h * 0.09f, default, 10);
                c.Cilindro(hierro, new Vector3(0f, h * 0.91f, 0f), 0.03f, 0.1f, z90, 6);
                c.Tubo(hierro, new[] { new Vector3(-0.3f, h * 0.91f, 0f), new Vector3(0.3f, h * 0.91f, 0f) }, 0.018f, 5);
            }
            else if (tipo == "armario")
            {
                c.Caja("hormigon", new Vector3(0f, 0.09f, 0f), new Vector3(a * 1.06f, 0.18f, z * 1.15f), 0.025f);
                c.Caja(cuerpo, new Vector3(0f, 0.16f + (h - 0.24f) * 0.5f, 0f), new Vector3(a, h - 0.24f, z), 0.03f);
                c.Caja(cuerpo, new Vector3(0f, h - 0.05f, 0f), new Vector3(a * 1.08f, 0.1f, z * 1.2f), 0.035f);
                c.Caja(hierro, new Vector3(0f, h * 0.5f, z * 0.5f), new Vector3(0.02f, h * 0.7f, 0.015f), 0.004f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja(hierro, new Vector3(s * 0.08f, h * 0.55f, z * 0.52f), new Vector3(0.04f, 0.14f, 0.04f), 0.008f);
                    using (c.Detalle()) for (int i = 0; i < 3; i++) c.Caja(hierro, new Vector3(s * a * 0.26f, h * (0.24f + i * 0.07f), z * 0.5f), new Vector3(a * 0.32f, 0.022f, 0.025f), 0.004f);
                }
                c.Tubo(hierro, new[] { new Vector3(a * 0.45f, 0.1f, -z * 0.4f), new Vector3(a * 0.6f, 0.2f, -z * 0.4f), new Vector3(a * 0.6f, h * 0.7f, -z * 0.4f), new Vector3(a * 0.45f, h * 0.75f, -z * 0.4f) }, 0.035f, 6);
            }
            else // sos
            {
                c.Cilindro(hierro, new Vector3(0f, 0.06f, 0f), r * 0.85f, 0.12f, default, 12);
                c.Caja(cuerpo, new Vector3(0f, h * 0.42f, 0f), new Vector3(a * 0.45f, h * 0.82f, z * 0.6f), 0.05f);
                c.Caja(cuerpo, new Vector3(0f, h * 0.68f, z * 0.1f), new Vector3(a, h * 0.24f, z), 0.07f);
                c.Caja("pintura_blanca", new Vector3(0f, h * 0.75f, z * 0.6f), new Vector3(a * 0.7f, h * 0.06f, 0.02f), 0.004f);
                c.Cilindro(hierro, new Vector3(0f, h * 0.65f, z * 0.6f), a * 0.18f, 0.05f, x90, 12);
                c.Cilindro(hierro, new Vector3(0f, h * 0.87f, 0f), 0.04f, h * 0.12f, default, 8);
                c.Cilindro(hierro, new Vector3(0f, h * 0.92f, 0f), 0.12f, 0.04f, default, 12);
                c.Cupula("luz_ambar", new Vector3(0f, h * 0.93f, 0f), 0.1f, h * 0.07f, default, 12);
            }
        }
    }
}
