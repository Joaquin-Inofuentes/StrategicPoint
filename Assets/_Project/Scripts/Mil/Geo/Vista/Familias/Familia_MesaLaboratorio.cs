using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Mesadas con instrumental. E: tipo (microscopio|isla|campana|pileta|centrifuga|redonda|ele|carrito|brazo|guantera)
    [FamiliaMil("mesa_laboratorio", "interiores")]
    public sealed class Familia_MesaLaboratorio : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "microscopio");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string mueble = c.Mat("m1", "metal_claro"), tapa = c.Mat("m2", "acero_oscuro"), liquido = c.Mat("m3", "luz_cian");
            const float Y = 0.9f;
            var r = c.Azar();

            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void B(string m, float x, float y, float z, float a, float b, float p, float bis = 0f) => Q(m, V(x, y, z), V(a, b, p), bis);
            void Frasco(float x, float y, float z, float s)
            {
                c.Tronco("vidrio", V(x, y + 0.08f * s, z), 0.085f * s, 0.025f * s, 0.16f * s, default, 8, 0f);
                c.Cilindro("vidrio", V(x, y + 0.19f * s, z), 0.025f * s, 0.07f * s, default, 6, 0f);
                using (c.Detalle()) c.Cilindro(liquido, V(x, y + 0.03f * s, z), 0.078f * s, 0.05f * s, default, 8, 0f);
            }
            void Micro(float x, float z)
            {
                B(tapa, x, Y + 0.05f, z, 0.2f, 0.05f, 0.26f);
                c.Tubo(mueble, new[] { V(x, Y + 0.05f, z - 0.09f), V(x, Y + 0.3f, z - 0.11f), V(x, Y + 0.4f, z - 0.01f) }, 0.035f, 8);
                c.Cilindro(mueble, V(x, Y + 0.39f, z + 0.02f), 0.04f, 0.22f, V(35f, 0f, 0f), 10);
                B(tapa, x, Y + 0.2f, z + 0.01f, 0.15f, 0.025f, 0.17f);
            }
            void Base(float a, float p, float x = 0f, float z = 0f)
            {
                B(mueble, x, 0.49f, z - 0.03f, a - 0.06f, 0.76f, p - 0.1f);
                B(tapa, x, 0.06f, z - 0.06f, a - 0.12f, 0.12f, p - 0.2f, 0f);
                B(tapa, x, Y - 0.005f, z, a, 0.07f, p, 0.018f);
                int n = Mathf.Max(1, Mathf.RoundToInt(a / 0.55f));
                for (int i = 0; i < n; i++)
                    using (c.Detalle())
                    {
                        float px = x - (a - 0.06f) * 0.5f + (i + 0.5f) * (a - 0.06f) / n;
                        B(mueble, px, 0.47f, z + p * 0.5f - 0.075f, (a - 0.06f) / n - 0.04f, 0.66f, 0.025f);
                        B(tapa, px, 0.72f, z + p * 0.5f - 0.055f, 0.16f, 0.025f, 0.025f, 0f);
                    }
            }

            if (tipo == "microscopio")
            {
                Base(w, d);
                Micro(-w * 0.25f, 0f);
                for (int i = 0; i < 4; i++) Frasco(w * 0.08f + i * 0.17f, Y + 0.02f, r.Azar(-0.15f, 0.1f), r.Azar(0.8f, 1.4f));
            }
            else if (tipo == "isla")
            {
                Base(w, d);
                for (int s = -1; s <= 1; s += 2) B(mueble, s * w * 0.42f, 1.3f, 0f, 0.05f, 0.8f, 0.05f);
                for (int k = 0; k < 2; k++)
                {
                    float y = 1.33f + k * 0.34f;
                    B(tapa, 0f, y, 0f, w * 0.9f, 0.035f, 0.34f);
                    for (int i = 0; i < 6; i++)
                    {
                        float x = -w * 0.38f + i * w * 0.152f;
                        if (i % 3 == 2) Frasco(x, y + 0.015f, 0f, 1f);
                        else c.Cilindro(i % 2 == 0 ? "vidrio" : liquido, V(x, y + 0.1f, 0f), 0.045f, 0.18f, default, 8, 0f);
                    }
                }
                Micro(w * 0.2f, d * 0.28f);
            }
            else if (tipo == "campana")
            {
                Base(w, d);
                B(mueble, 0f, 1.45f, -d * 0.45f, w, 1.1f, 0.08f);
                for (int s = -1; s <= 1; s += 2) B(mueble, s * (w * 0.5f - 0.05f), 1.45f, -0.03f, 0.1f, 1.1f, d - 0.05f);
                B(mueble, 0f, 2.1f, -0.01f, w, 0.3f, d);
                B("vidrio", 0f, 1.75f, d * 0.46f, w - 0.18f, 0.42f, 0.02f, 0f);
                B(tapa, 0f, 1.53f, d * 0.47f, w - 0.18f, 0.05f, 0.04f);
                c.Cilindro(tapa, V(0f, (h + 2.2f) * 0.5f, -d * 0.1f), 0.17f, h - 2.2f, default, 12);
                Frasco(-w * 0.2f, Y + 0.02f, 0f, 1.6f); Frasco(w * 0.05f, Y + 0.02f, -0.1f, 1.1f); Frasco(w * 0.24f, Y + 0.02f, 0.05f, 1.3f);
            }
            else if (tipo == "pileta")
            {
                Base(w, d);
                B("vidrio", -w * 0.2f, Y + 0.033f, 0.02f, w * 0.34f, 0.01f, d * 0.55f, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    B(mueble, -w * 0.2f, Y + 0.06f, 0.02f + s * d * 0.29f, w * 0.38f, 0.07f, 0.035f);
                    B(mueble, -w * 0.2f + s * w * 0.18f, Y + 0.06f, 0.02f, 0.035f, 0.07f, d * 0.55f);
                }
                c.Tubo(mueble, new[] { V(-w * 0.2f, Y, -d * 0.36f), V(-w * 0.2f, Y + 0.38f, -d * 0.36f), V(-w * 0.2f, Y + 0.45f, -d * 0.22f), V(-w * 0.2f, Y + 0.3f, -d * 0.08f) }, 0.028f, 8);
                B(mueble, 0f, Y + 0.3f, -d * 0.5f + 0.02f, w, 0.55f, 0.04f);
                for (int i = 0; i < 6; i++)
                    c.Tubo(tapa, new[] { V(w * 0.08f + i * 0.09f, Y + 0.45f, -d * 0.48f), V(w * 0.08f + i * 0.09f, Y + 0.32f, -d * 0.32f) }, 0.018f, 6);
                Frasco(w * 0.25f, Y + 0.02f, 0.05f, 1.4f);
            }
            else if (tipo == "centrifuga")
            {
                Base(w, d);
                float rad = Mathf.Min(w, d) * 0.34f;
                c.Cilindro(mueble, V(-w * 0.15f, Y + 0.18f, 0f), rad, 0.32f, default, 18, 0.05f);
                c.Cupula("vidrio", V(-w * 0.15f, Y + 0.33f, 0f), rad * 0.85f, 0.16f, default, 16);
                B(tapa, -w * 0.15f, Y + 0.14f, rad, 0.22f, 0.11f, 0.05f);
                B(liquido, -w * 0.15f, Y + 0.15f, rad + 0.03f, 0.12f, 0.04f, 0.01f, 0f);
                B(tapa, w * 0.28f, Y + 0.08f, 0f, 0.36f, 0.04f, 0.14f);
                for (int i = 0; i < 5; i++)
                {
                    c.Cilindro("vidrio", V(w * 0.28f - 0.14f + i * 0.07f, Y + 0.17f, 0f), 0.022f, 0.2f, default, 8);
                    c.Cilindro(liquido, V(w * 0.28f - 0.14f + i * 0.07f, Y + 0.1f, 0f), 0.025f, 0.05f, default, 8);
                }
            }
            else if (tipo == "redonda")
            {
                float rad = w * 0.5f;
                c.Cilindro(tapa, V(0f, 0.03f, 0f), rad * 0.55f, 0.06f, default, 18);
                c.Cilindro(mueble, V(0f, 0.45f, 0f), 0.1f, 0.85f, default, 12);
                c.Cilindro(mueble, V(0f, Y, 0f), rad, 0.06f, default, 24, 0.02f);
                // destilador: soporte, balon, serpentin y matraz
                c.Tubo(tapa, new[] { V(-0.2f, Y, -0.1f), V(-0.2f, h, -0.1f) }, 0.015f, 6);
                c.Esfera("vidrio", V(-0.2f, Y + 0.27f, 0.04f), Vector3.one * 0.13f, default, 10);
                c.Toro(tapa, V(-0.2f, Y + 0.16f, 0.04f), 0.09f, 0.012f, default, 12, 5);
                c.Tubo(tapa, new[] { V(-0.2f, Y + 0.16f, -0.1f), V(-0.2f, Y + 0.16f, -0.04f) }, 0.012f, 5);
                c.Tubo("vidrio", new[] { V(-0.2f, Y + 0.38f, 0.04f), V(-0.2f, h - 0.05f, 0.02f), V(0.05f, h - 0.08f, 0.05f), V(0.22f, Y + 0.3f, 0.05f), V(0.24f, Y + 0.18f, 0.05f) }, 0.022f, 6);
                Frasco(0.24f, Y + 0.02f, 0.05f, 1.2f); Frasco(0.05f, Y + 0.02f, 0.3f, 0.9f); Frasco(0.25f, Y + 0.02f, -0.22f, 1f);
            }
            else if (tipo == "ele")
            {
                float p = 0.7f;
                Base(w, p, 0f, -d * 0.5f + p * 0.5f);
                using (c.Grupo(V(-w * 0.5f + p * 0.5f, 0f, p * 0.5f), V(0f, 90f, 0f), Vector3.one)) Base(d - p, p);
                Micro(w * 0.3f, -d * 0.5f + 0.35f); Micro(-w * 0.5f + 0.35f, d * 0.25f);
                B(mueble, 0f, Y + 0.25f, -d * 0.5f + 0.28f, 0.45f, 0.44f, 0.4f, 0.03f);
                B(liquido, 0f, Y + 0.3f, -d * 0.5f + 0.49f, 0.3f, 0.18f, 0.01f, 0f);
                for (int i = 0; i < 3; i++) Frasco(-w * 0.5f + 0.35f, Y + 0.02f, -d * 0.2f + i * 0.2f, 1.2f);
                c.ColisionCaja(V(0f, 0.47f, -d * 0.5f + p * 0.5f), V(w, 0.94f, p));
                c.ColisionCaja(V(-w * 0.5f + p * 0.5f, 0.47f, p * 0.5f), V(p, 0.94f, d - p));
            }
            else if (tipo == "carrito")
            {
                float x = w * 0.5f - 0.05f, z = d * 0.5f - 0.05f;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Toro(tapa, V(sx * x, 0.085f, sz * z), 0.055f, 0.03f, V(90f, 0f, 0f), 8, 4);
                        c.Tubo(mueble, new[] { V(sx * x, 0.085f, sz * z), V(sx * x, h, sz * z) }, 0.018f, 6);
                    }
                for (int k = 0; k < 3; k++)
                {
                    float y = 0.25f + k * (h - 0.37f) / 2f;
                    B(tapa, 0f, y, 0f, w, 0.035f, d);
                    for (int i = 0; i < 3; i++)
                        if ((i + k) % 2 == 0) B(mueble, -w * 0.27f + i * w * 0.27f, y + 0.07f, 0f, w * 0.22f, 0.11f, d * 0.6f, 0.025f);
                        else Frasco(-w * 0.27f + i * w * 0.27f, y + 0.015f, r.Azar(-0.08f, 0.08f), 0.9f);
                }
                c.Tubo(mueble, new[] { V(x, h, -z), V(x + 0.16f, h, -z), V(x + 0.16f, h, z), V(x, h, z) }, 0.018f, 6);
            }
            else if (tipo == "brazo")
            {
                Base(w, d);
                c.Cilindro(tapa, V(-w * 0.28f, Y + 0.07f, 0f), 0.16f, 0.1f, default, 14);
                Vector3 a = V(-w * 0.28f, Y + 0.12f, 0f), b = V(-w * 0.36f, h - 0.15f, 0f), e = V(w * 0.08f, h, 0f), g = V(w * 0.18f, Y + 0.45f, 0f);
                c.Tubo("pintura_amarilla", new[] { a, b }, 0.065f, 8);
                c.Tubo("pintura_amarilla", new[] { b, e }, 0.05f, 8);
                c.Tubo(tapa, new[] { e, g }, 0.03f, 8);
                c.Esfera(tapa, b, Vector3.one * 0.09f, default, 10); c.Esfera(tapa, e, Vector3.one * 0.075f, default, 10);
                for (int s = -1; s <= 1; s += 2) c.Tubo(tapa, new[] { g, g + V(s * 0.06f, -0.06f, 0f), g + V(s * 0.04f, -0.15f, 0f) }, 0.014f, 6);
                for (int i = 0; i < 3; i++) c.Cilindro("vidrio", V(w * (0.12f + i * 0.13f), Y + 0.045f, 0.05f), 0.1f, 0.03f, default, 12);
                B("pintura_amarilla", w * 0.3f, Y + 0.05f, -d * 0.25f, 0.3f, 0.04f, 0.2f);
            }
            else
            {
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k += 2) B(tapa, s * w * 0.42f, 0.42f, k * d * 0.38f, 0.06f, 0.84f, 0.06f);
                B(mueble, 0f, 0.87f, 0f, w, 0.12f, d, 0.025f);
                c.Extrusion("vidrio", V(0f, 0.92f, 0f), new[] { new Vector2(-d * 0.45f, 0f), new Vector2(d * 0.45f, 0f), new Vector2(d * 0.18f, h - 1f), new Vector2(-d * 0.45f, h - 1f) }, w * 0.9f, V(0f, -90f, 0f), 0.02f);
                for (int s = -1; s <= 1; s += 2) c.Extrusion(mueble, V(s * w * 0.47f, 0.91f, 0f), new[] { new Vector2(-d * 0.48f, 0f), new Vector2(d * 0.48f, 0f), new Vector2(d * 0.2f, h - 0.98f), new Vector2(-d * 0.48f, h - 0.98f) }, 0.08f, V(0f, -90f, 0f), 0.02f);
                B(mueble, 0f, h - 0.05f, -d * 0.15f, w, 0.1f, d * 0.68f, 0.025f);
                float zg = d * 0.45f - d * 0.27f * 0.3f / (h - 1f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -w * 0.32f + i * w * 0.213f;
                    c.Toro(tapa, V(x, 1.22f, zg), 0.11f, 0.028f, V(65f, 0f, 0f), 14, 6);
                    c.Tubo("goma", new[] { V(x, 1.22f, zg), V(x, 1.14f, zg + 0.2f), V(x, 1.0f, zg + 0.3f) }, 0.07f, 8, 0.035f);
                }
            }
        }
    }
}
