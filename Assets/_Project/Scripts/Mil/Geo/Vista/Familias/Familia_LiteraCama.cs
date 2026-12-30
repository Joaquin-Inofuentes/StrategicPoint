using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Literas y camillas. El largo va en X. E: tipo (litera|triple|hospital|camilla|campana|catre|dosel|biombo|hamaca|capsula)
    [FamiliaMil("litera_cama", "interiores")]
    public sealed class Familia_LiteraCama : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "litera");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string metal = c.Mat("m1", "acero_oscuro"), tela = c.Mat("m2", "lona"), ropa = c.Mat("m3", "pintura_blanca");

            void B(string m, float x, float y, float z, float a, float b, float p, float bis = 0f) => Q(m, new Vector3(x, y, z), new Vector3(a, b, p), bis);
            void T(float rad, params Vector3[] p) => c.Tubo(metal, p, rad, 8);
            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void Colchon(float y, float a, float p)
            {
                B(metal, 0f, y, 0f, a, 0.06f, p);
                B(tela, 0f, y + 0.09f, 0f, a * 0.96f, 0.13f, p * 0.93f, 0.05f);
                Q(ropa, V(-a * 0.36f, y + 0.19f, 0f), V(a * 0.17f, 0.09f, p * 0.65f), 0.04f);
                using (c.Detalle()) B(ropa, a * 0.14f, y + 0.165f, 0f, a * 0.14f, 0.03f, p * 0.95f);
            }
            void Cabecera(float x, float alto, float p)
            {
                for (int s = -1; s <= 1; s += 2) T(0.028f, V(x, 0f, s * p * 0.5f), V(x, alto, s * p * 0.5f));
                T(0.028f, V(x, alto - 0.02f, -p * 0.5f), V(x, alto - 0.02f, p * 0.5f));
                using (c.Detalle())
                    for (int i = -1; i <= 1; i++) T(0.014f, V(x, 0.45f, i * p * 0.25f), V(x, alto - 0.02f, i * p * 0.25f));
                T(0.018f, V(x, 0.45f, -p * 0.5f), V(x, 0.45f, p * 0.5f));
            }
            void Ruedas(float a, float p, float y)
            {
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Toro("goma", V(sx * a, 0.11f, sz * p), 0.075f, 0.035f, V(90f, 0f, 0f), 12, 6);
                        T(0.022f, V(sx * a, 0.11f, sz * p), V(sx * a, y, sz * p));
                    }
            }

            if (tipo == "litera" || tipo == "triple")
            {
                int n = tipo == "triple" ? 3 : 2;
                float x = w * 0.5f - 0.04f, pz = d * 0.5f - 0.04f;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) B(metal, sx * x, h * 0.5f, sz * pz, 0.07f, h, 0.07f);
                for (int i = 0; i < n; i++)
                {
                    float y = 0.3f + i * (h - 0.55f) / (n - 0.4f);
                    Colchon(y, w - 0.08f, d - 0.06f);
                    T(0.018f, V(-x, y + 0.38f, -pz), V(x, y + 0.38f, -pz));
                    for (int s = -1; s <= 1; s += 2) T(0.018f, V(s * x, y + 0.38f, -pz), V(s * x, y + 0.38f, pz));
                }
                for (int s = 0; s < 2; s++) T(0.02f, V(w * 0.18f + s * 0.34f, 0f, pz + 0.12f), V(w * 0.18f + s * 0.34f, h - 0.1f, pz));
                for (float y = 0.3f; y < h - 0.2f; y += 0.3f)
                    T(0.016f, V(w * 0.18f, y, pz + 0.12f - 0.12f * y / (h - 0.1f)), V(w * 0.18f + 0.34f, y, pz + 0.12f - 0.12f * y / (h - 0.1f)));
            }
            else if (tipo == "hospital")
            {
                Ruedas(w * 0.42f, d * 0.4f, 0.5f);
                B(metal, 0f, 0.3f, 0f, w * 0.86f, 0.08f, d * 0.82f);
                B(metal, 0f, 0.52f, 0f, w, 0.08f, d);
                B(tela, w * 0.14f, 0.62f, 0f, w * 0.68f, 0.14f, d * 0.93f, 0.05f);
                using (c.Grupo(V(-w * 0.2f, 0.62f, 0f), V(0f, 0f, -32f), Vector3.one))
                {
                    B(tela, -w * 0.15f, 0f, 0f, w * 0.32f, 0.13f, d * 0.93f, 0.05f);
                    B(ropa, -w * 0.21f, 0.1f, 0f, 0.3f, 0.1f, d * 0.65f, 0.045f);
                }
                B(ropa, w * 0.2f, 0.7f, 0f, w * 0.52f, 0.05f, d * 0.98f);
                for (int s = -1; s <= 1; s += 2)
                {
                    T(0.02f, V(-w * 0.15f, 0.55f, s * d * 0.49f), V(-w * 0.15f, 0.9f, s * d * 0.49f), V(w * 0.25f, 0.9f, s * d * 0.49f), V(w * 0.25f, 0.55f, s * d * 0.49f));
                }
                B(metal, -w * 0.5f, 0.8f, 0f, 0.06f, h - 0.55f + 0.1f, d + 0.04f, 0.025f);
                B(metal, w * 0.5f, 0.65f, 0f, 0.06f, 0.45f, d + 0.04f, 0.025f);
            }
            else if (tipo == "camilla")
            {
                Ruedas(w * 0.34f, d * 0.36f, 0.78f);
                for (int s = -1; s <= 1; s += 2) T(0.022f, V(-w * 0.34f, 0.25f, s * d * 0.36f), V(w * 0.34f, 0.7f, s * d * 0.36f));
                Colchon(0.79f, w, d);
                for (int s = -1; s <= 1; s += 2) T(0.018f, V(-w * 0.45f, 0.8f, s * d * 0.5f), V(-w * 0.45f, 1f, s * d * 0.54f), V(w * 0.45f, 1f, s * d * 0.54f), V(w * 0.45f, 0.8f, s * d * 0.5f));
                T(0.016f, V(-w * 0.48f, 0.8f, -d * 0.45f), V(-w * 0.48f, h, -d * 0.45f), V(-w * 0.38f, h, -d * 0.45f));
                c.Bolsa(ropa, V(-w * 0.38f, h - 0.14f, -d * 0.45f), V(0.12f, 0.24f, 0.07f));
            }
            else if (tipo == "campana")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    T(0.035f, V(-w * 0.5f, h - 0.06f, s * d * 0.5f), V(w * 0.5f, h - 0.06f, s * d * 0.5f));
                    for (int i = -1; i <= 1; i += 2)
                    {
                        float x = i * w * 0.24f;
                        T(0.022f, V(x - 0.2f, 0f, s * d * 0.45f), V(x + 0.2f, h - 0.06f, s * d * 0.45f));
                        T(0.022f, V(x + 0.2f, 0f, s * d * 0.45f), V(x - 0.2f, h - 0.06f, s * d * 0.45f));
                    }
                }
                B(tela, 0f, h - 0.05f, 0f, w * 0.72f, 0.05f, d, 0.015f);
                B(ropa, -w * 0.27f, h + 0.01f, 0f, 0.3f, 0.08f, d * 0.6f, 0.035f);
                B("pintura_roja", w * 0.08f, h - 0.018f, 0f, 0.3f, 0.015f, 0.09f, 0f);
                B("pintura_roja", w * 0.08f, h - 0.017f, 0f, 0.09f, 0.015f, 0.3f, 0f);
            }
            else if (tipo == "catre")
            {
                Cabecera(-w * 0.5f, h, d);
                Cabecera(w * 0.5f, h * 0.72f, d);
                Colchon(0.38f, w - 0.04f, d - 0.04f);
                B("madera", w * 0.15f, 0.17f, 0f, 0.7f, 0.34f, d * 0.75f, 0.03f);
                B(metal, w * 0.15f, 0.2f, d * 0.38f, 0.1f, 0.08f, 0.03f);
            }
            else if (tipo == "dosel")
            {
                float x = w * 0.5f, z = d * 0.5f;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2) T(0.022f, V(sx * x, 0f, sz * z), V(sx * x, h, sz * z));
                for (int s = -1; s <= 1; s += 2) { T(0.018f, V(-x, h, s * z), V(x, h, s * z)); T(0.018f, V(s * x, h, -z), V(s * x, h, z)); }
                Colchon(0.4f, w, d);
                B(ropa, 0f, h + 0.02f, 0f, w + 0.05f, 0.025f, d + 0.05f, 0.008f);
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        c.Tronco(ropa, V(sx * (x - 0.02f), h * 0.65f, sz * (z - 0.02f)), 0.035f, 0.1f, h * 0.7f, default, 8);
            }
            else if (tipo == "biombo")
            {
                float z = d * 0.5f;
                using (c.Grupo(V(0f, 0f, z - 0.45f), default, Vector3.one))
                {
                    Cabecera(-w * 0.45f, 0.95f, 0.85f);
                    Cabecera(w * 0.45f, 0.7f, 0.85f);
                    Colchon(0.45f, w * 0.9f, 0.82f);
                }
                for (int i = 0; i < 4; i++)
                {
                    float x0 = -w * 0.5f + i * w / 4f, x1 = x0 + w / 4f;
                    float z0 = -z + (i % 2) * 0.22f, z1 = -z + ((i + 1) % 2) * 0.22f;
                    var medio = V((x0 + x1) * 0.5f, h * 0.55f, (z0 + z1) * 0.5f);
                    float giro = -Mathf.Atan2(z1 - z0, x1 - x0) * Mathf.Rad2Deg;
                    Q(ropa, medio, V(w / 4f, h * 0.8f, 0.03f), 0.008f, V(0f, giro, 0f));
                    T(0.022f, V(x0, 0f, z0), V(x0, h, z0));
                    T(0.022f, V(x1, 0f, z1), V(x1, h, z1));
                    T(0.016f, V(x0, h * 0.95f, z0), V(x1, h * 0.95f, z1));
                }
            }
            else if (tipo == "hamaca")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    T(0.045f, V(s * w * 0.5f, 0.04f, 0f), V(s * w * 0.46f, h, 0f));
                    T(0.04f, V(s * w * 0.5f, 0.04f, -d * 0.5f), V(s * w * 0.5f, 0.04f, d * 0.5f));
                }
                T(0.04f, V(-w * 0.5f, 0.04f, 0f), V(w * 0.5f, 0.04f, 0f));
                var g = new Vector3[11, 5];
                for (int i = 0; i <= 10; i++)
                    for (int k = 0; k <= 4; k++)
                    {
                        float t = i / 10f, u = k / 4f - 0.5f, seno = 4f * t * (1f - t);
                        g[i, k] = V((t - 0.5f) * w * 0.74f, h * 0.72f - seno * h * 0.34f + u * u * seno * 0.5f, u * d * (0.2f + 0.8f * seno));
                    }
                c.Lamina(tela, g);
                for (int s = -1; s <= 1; s += 2)
                    for (int k = -1; k <= 1; k++)
                        T(0.012f, V(s * w * 0.46f, h - 0.03f, 0f), V(s * w * 0.37f, h * 0.72f, k * d * 0.1f));
            }
            else
            {
                B(metal, 0f, 0.15f, 0f, w * 0.7f, 0.3f, d * 0.7f, 0.04f);
                B(ropa, 0f, 0.45f, 0f, w, 0.32f, d, 0.09f);
                B(tela, 0f, 0.63f, 0f, w * 0.86f, 0.08f, d * 0.7f, 0.035f);
                c.Cilindro("vidrio", V(w * 0.08f, 0.62f, 0f), d * 0.42f, w * 0.6f, V(0f, 0f, 90f), 18);
                for (int i = 0; i < 3; i++) c.Toro(metal, V(w * (-0.22f + i * 0.3f), 0.62f, 0f), d * 0.43f, 0.035f, V(0f, 0f, 90f), 20, 6);
                B(ropa, -w * 0.38f, (h + 0.6f) * 0.5f, 0f, w * 0.22f, h - 0.6f, d, 0.1f);
                B(tela, -w * 0.38f, h - 0.15f, d * 0.5f, w * 0.14f, 0.08f, 0.02f);
            }
        }
    }
}
