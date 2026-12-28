using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Capsulas y tubos de laboratorio. E: tipo (cilindro|criocama|bateria|frasco|hexagonal|roto|esfera|maquina|gradilla|inclinada)
    [FamiliaMil("tanque_especimen", "interiores")]
    public sealed class Familia_TanqueEspecimen : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "cilindro");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string metal = c.Mat("m1", "acero_oscuro"), liquido = c.Mat("m2", "agua"), luz = c.Mat("m3", "luz_cian");
            const string Cuerpo = "musgo";

            Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void B(string m, float x, float y, float z, float a, float b, float p, float bis = 0f) => Q(m, V(x, y, z), V(a, b, p), bis);
            // especimen encogido dentro del liquido; los jaulones dejan ver su silueta por delante
            void Bicho(float x, float y, float z, float s)
            {
                c.Bolsa(Cuerpo, V(x, y, z), V(0.55f, 0.8f, 0.45f) * s);
                c.Esfera(Cuerpo, V(x, y + 0.48f * s, z + 0.08f * s), Vector3.one * 0.19f * s, default, 8);
                for (int k = -1; k <= 1; k += 2)
                    c.Tubo(Cuerpo, new[] { V(x + k * 0.18f * s, y - 0.25f * s, z), V(x + k * 0.3f * s, y - 0.35f * s, z + 0.3f * s), V(x + k * 0.1f * s, y - 0.6f * s, z + 0.15f * s) }, 0.08f * s, 6, 0.03f * s);
            }
            // tubo: base, tapa, columnas y liquido abierto al frente (lamina) para que se vea el especimen
            void Tubo3(float x, float z, float rad, float alto, int lados, bool lleno)
            {
                float zoc = alto * 0.17f, top = alto * 0.86f;
                c.Cilindro(metal, V(x, zoc * 0.5f, z), rad * 1.15f, zoc, default, lados, lados > 12 ? 0.04f : 0f);
                c.Cilindro(metal, V(x, (top + alto) * 0.5f, z), rad * 1.1f, alto - top, default, lados, lados > 12 ? 0.05f : 0f);
                c.Toro(luz, V(x, zoc, z), rad * 1.02f, rad * 0.05f, default, lados, lados > 12 ? 5 : 3);
                c.Toro(luz, V(x, top, z), rad * 1.02f, rad * 0.05f, default, lados, lados > 12 ? 5 : 3);
                var g = new Vector3[lados > 12 ? 13 : 7, 2];
                for (int i = 0; i < g.GetLength(0); i++)
                {
                    var dir = G.Eje(Vector3.up, 70f + i * 220f / (g.GetLength(0) - 1)) * Vector3.forward * rad * 0.95f;
                    g[i, 0] = V(x, zoc - 0.02f, z) + dir;
                    g[i, 1] = V(x, top + 0.02f, z) + dir;
                }
                c.Lamina(liquido, g);
                for (int k = 0; k < 4; k++)
                {
                    var dir = G.Eje(Vector3.up, 45f + k * 90f) * Vector3.forward * rad;
                    c.Tubo(metal, new[] { V(x, zoc - 0.03f, z) + dir, V(x, top + 0.03f, z) + dir }, rad * 0.05f, 5);
                }
                if (lleno)
                {
                    float s = Mathf.Min(rad * 1.6f, (top - zoc) * 0.6f);
                    Bicho(x, (zoc + top) * 0.5f + 0.03f, z, s);
                    c.Tubo(metal, new[] { V(x, top, z), V(x, (zoc + top) * 0.5f + s * 0.62f, z) }, rad * 0.04f, 5);
                }
            }

            if (tipo == "cilindro")
            {
                Tubo3(0f, 0f, w * 0.43f, h, 18, true);
                B(metal, 0f, h * 0.09f, w * 0.48f, w * 0.45f, h * 0.1f, 0.12f);
                B(luz, 0f, h * 0.1f, w * 0.48f + 0.065f, w * 0.25f, h * 0.03f, 0.01f, 0f);
            }
            else if (tipo == "bateria")
            {
                for (int i = 0; i < 3; i++) Tubo3(-w * 0.34f + i * w * 0.34f, 0f, w * 0.125f, h - 0.25f, 8, true);
                B(metal, 0f, 0.08f, 0f, w, 0.16f, d);
                c.Tubo(metal, new[] { V(-w * 0.34f, h - 0.3f, 0f), V(-w * 0.34f, h, 0f), V(w * 0.34f, h, 0f), V(w * 0.34f, h - 0.3f, 0f) }, 0.07f, 8);
                c.Tubo(metal, new[] { V(0f, h - 0.3f, 0f), V(0f, h, 0f) }, 0.07f, 8);
            }
            else if (tipo == "criocama")
            {
                B(metal, 0f, 0.3f, 0f, w, 0.6f, d, 0.08f);
                for (int s = -1; s <= 1; s += 2) c.Cilindro(metal, V(s * w * 0.42f, 0.68f, 0f), d * 0.47f, w * 0.16f, V(0f, 0f, 90f), 16, 0.04f);
                B(liquido, 0f, 0.62f, 0f, w * 0.7f, 0.08f, d * 0.8f);
                using (c.Grupo(V(0.05f, 0.74f, 0f), V(0f, 0f, 90f), Vector3.one)) Bicho(0f, 0f, 0f, 0.55f);
                for (int i = -1; i <= 1; i++) c.Toro(metal, V(i * w * 0.2f, 0.68f, 0f), d * 0.45f, 0.03f, V(0f, 0f, 90f), 16, 6, 360f);
                c.Tubo(luz, new[] { V(-w * 0.36f, 0.68f + d * 0.45f, 0f), V(w * 0.36f, 0.68f + d * 0.45f, 0f) }, 0.022f, 6);
                B(luz, 0f, 0.35f, d * 0.5f, w * 0.5f, 0.05f, 0.02f, 0f);
            }
            else if (tipo == "frasco")
            {
                B(metal, 0f, 0.04f, 0f, w, 0.08f, d);
                c.Tronco(metal, V(0f, 0.4f, 0f), w * 0.3f, w * 0.22f, 0.66f, default, 8);
                B(metal, 0f, 0.77f, 0f, w * 0.85f, 0.1f, d * 0.85f);
                using (c.Grupo(V(0f, 0.8f, 0f), default, Vector3.one))
                {
                    float alto = h - 0.8f, rad = w * 0.34f;
                    c.Cilindro(metal, V(0f, 0.05f, 0f), rad * 1.08f, 0.08f, default, 16);
                    c.Cupula("vidrio", V(0f, alto - rad * 0.8f, 0f), rad, rad * 0.8f, default, 16);
                    c.Toro(metal, V(0f, alto - rad * 0.8f, 0f), rad, 0.015f, default, 18, 5);
                    for (int k = 0; k < 3; k++)
                    {
                        var dir = G.Eje(Vector3.up, 60f + k * 120f) * Vector3.forward * rad;
                        c.Tubo(metal, new[] { dir + V(0f, 0.05f, 0f), dir + V(0f, alto - rad * 0.8f, 0f) }, 0.012f, 6);
                    }
                    Bicho(0f, alto * 0.4f, 0f, rad * 1.3f);
                    c.Tubo(metal, new[] { V(0f, 0.05f, 0f), V(0f, alto * 0.3f, 0f) }, 0.02f, 6);
                    c.Cilindro(liquido, V(0f, 0.11f, 0f), rad * 0.9f, 0.06f, default, 16);
                }
            }
            else if (tipo == "hexagonal")
            {
                Tubo3(0f, 0f, w * 0.42f, h, 6, true);
                for (int k = 0; k < 6; k++)
                {
                    var dir = G.Eje(Vector3.up, k * 60f) * Vector3.forward;
                    c.Tubo(metal, new[] { dir * w * 0.62f, dir * w * 0.56f + V(0f, h * 0.12f, 0f), dir * w * 0.44f + V(0f, h * 0.17f, 0f) }, 0.07f, 6);
                }
                c.Cupula(metal, V(0f, h - 0.03f, 0f), w * 0.3f, w * 0.18f, default, 6);
            }
            else if (tipo == "roto")
            {
                float rad = w * 0.36f, zoc = h * 0.18f;
                c.Cilindro(metal, V(0f, zoc * 0.5f, 0f), rad * 1.15f, zoc, default, 16, 0.04f);
                c.Toro(luz, V(0f, zoc, 0f), rad * 1.02f, 0.02f, default, 16, 5);
                // astillas de vidrio de alturas desparejas
                var r = c.Azar();
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f;
                    float alto = i < 4 || i > 9 ? r.Azar(0.08f, 0.3f) * h : r.Azar(0.25f, 0.55f) * h;
                    using (c.Grupo(V(0f, zoc - 0.02f, 0f), V(0f, a, 0f), Vector3.one))
                        c.Extrusion(liquido, V(0f, 0f, rad), new[] { new Vector2(-rad * 0.27f, 0f), new Vector2(rad * 0.27f, 0f), new Vector2(rad * 0.27f, alto * r.Azar(0.5f, 0.8f)), new Vector2(rad * 0.1f, alto * 0.4f), new Vector2(-rad * 0.08f, alto), new Vector2(-rad * 0.27f, alto * r.Azar(0.35f, 0.65f)) }, 0.025f, default, 0f);
                }
                c.Cilindro(liquido, V(0.1f, 0.015f, rad * 0.8f), rad, 0.03f, default, 14);
                c.Tubo(metal, new[] { V(0f, zoc, -rad * 0.3f), V(0f, zoc + 0.45f, 0f), V(rad * 0.7f, zoc + 0.25f, rad * 0.8f), V(rad * 1.3f, 0.04f, rad * 1.1f) }, 0.035f, 6);
                using (c.Grupo(V(-rad * 0.3f, 0.04f, rad * 1.45f), V(0f, 30f, 25f), Vector3.one))
                    c.Cilindro(metal, V(0f, 0.04f, 0f), rad * 0.6f, 0.1f, default, 14);
            }
            else if (tipo == "esfera")
            {
                float rad = w * 0.36f, y = h - rad - 0.1f;
                c.Cilindro(metal, V(0f, 0.08f, 0f), rad, 0.16f, default, 16, 0.04f);
                for (int k = 0; k < 4; k++)
                {
                    var dir = G.Eje(Vector3.up, 45f + k * 90f) * Vector3.forward;
                    c.Tubo(metal, new[] { dir * rad * 0.8f + V(0f, 0.1f, 0f), dir * rad * 1.35f + V(0f, y * 0.55f, 0f), dir * rad * 1.03f + V(0f, y, 0f) }, 0.07f, 8);
                }
                c.Toro(metal, V(0f, y, 0f), rad * 1.02f, 0.06f, default, 24, 6);
                c.Toro(metal, V(0f, y, -0.01f), rad * 1.02f, 0.04f, V(90f, 0f, 0f), 24, 6);
                c.Cupula(liquido, V(0f, y, 0f), rad, -rad, default, 18);
                c.Cilindro(metal, V(0f, y + rad, 0f), rad * 0.3f, 0.2f, default, 12);
                c.Tubo(luz, new[] { V(0f, 0.16f, 0f), V(0f, y - rad, 0f) }, 0.09f, 8);
                Bicho(0f, y + 0.02f, 0f, rad);
                c.Tubo(metal, new[] { V(0f, y + rad, 0f), V(0f, y + rad * 0.5f, 0f) }, 0.035f, 6);
            }
            else if (tipo == "maquina")
            {
                Tubo3(-w * 0.24f, 0f, w * 0.17f, h, 14, true);
                B(metal, w * 0.28f, h * 0.3f, 0f, w * 0.36f, h * 0.6f, d * 0.8f, 0.05f);
                B(liquido, w * 0.28f, h * 0.48f, d * 0.4f, w * 0.27f, h * 0.15f, 0.02f);
                for (int i = 0; i < 4; i++) B(i % 2 == 0 ? luz : metal, w * (0.17f + i * 0.072f), h * 0.33f, d * 0.4f, 0.06f, 0.05f, 0.03f);
                for (int i = 0; i < 3; i++)
                    c.Tubo(metal, new[] { V(-w * 0.14f, h * 0.9f, -0.1f + i * 0.1f), V(w * 0.06f + i * 0.05f, h * (0.98f - i * 0.07f), -0.1f + i * 0.1f), V(w * 0.25f, h * 0.58f, -0.1f + i * 0.1f) }, 0.04f, 6);
            }
            else if (tipo == "gradilla")
            {
                B(metal, 0f, 0.4f, 0f, w, 0.8f, d, 0.04f);
                B(metal, 0f, 1.35f, -d * 0.45f, w, 1.15f, 0.08f);
                B(metal, 0f, h - 0.04f, -d * 0.1f, w, 0.08f, d * 0.8f);
                for (int i = 0; i < 4; i++)
                {
                    float x = -w * 0.36f + i * w * 0.24f;
                    c.Cilindro(metal, V(x, 0.83f, 0.02f), 0.13f, 0.08f, default, 10, 0f);
                    c.Cilindro("vidrio", V(x, 1.13f, 0.02f), 0.11f, 0.54f, default, 10, 0f);
                    c.Cupula("vidrio", V(x, 1.4f, 0.02f), 0.11f, 0.1f, default, 10);
                    c.Bolsa(Cuerpo, V(x, 1.08f, 0.13f), V(0.12f, 0.24f, 0.07f));
                    c.Esfera(Cuerpo, V(x, 1.24f, 0.13f), Vector3.one * 0.055f, default, 8);
                    c.Cilindro(luz, V(x, 1.5f, 0.02f), 0.05f, 0.08f, default, 8, 0f);
                    c.Tubo(metal, new[] { V(x, 1.5f, 0.02f), V(x, 1.7f, -0.05f), V(x, 1.75f, -d * 0.44f) }, 0.018f, 5);
                }
            }
            else
            {
                B(metal, 0f, 0.1f, 0f, w, 0.2f, d, 0.05f);
                for (int s = -1; s <= 1; s += 2)
                    c.Extrusion(metal, V(s * w * 0.42f, 0.18f, 0f), new[] { new Vector2(-d * 0.45f, 0f), new Vector2(d * 0.35f, 0f), new Vector2(-d * 0.1f, h * 0.62f), new Vector2(-d * 0.4f, h * 0.6f) }, w * 0.12f, V(0f, -90f, 0f), 0.02f);
                using (c.Grupo(V(0f, h * 0.55f, -d * 0.04f), V(-35f, 0f, 0f), Vector3.one))
                    using (c.Grupo(V(0f, -h * 0.45f, 0f), default, Vector3.one)) Tubo3(0f, 0f, w * 0.32f, h * 0.9f, 14, true);
            }
        }
    }
}
