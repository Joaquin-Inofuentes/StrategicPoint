using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Bancos y asientos. E: tipo (listones|liso|macizo|redondo|curvo|sillon|picnic|doble|techo|macetas)
    [FamiliaMil("banco_plaza", "mobiliario")]
    public sealed class Familia_BancoPlaza : IFamiliaGeo
    {
        string tabla, hierro;

        // Tabla sin bisel (12 triángulos) para piezas chicas repetidas.
        static void Lisa(ConstructorGeo c, string m, Vector3 p, Vector3 t, Vector3 giro = default) =>
            c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "listones");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            tabla = c.Mat("m1", "madera"); hierro = c.Mat("m2", "acero_oscuro");

            if (tipo == "listones")
            {
                Asiento(c, w, 0f, 1f);
                Respaldo(c, w, -0.22f, 1f);
                for (int s = -1; s <= 1; s += 2) Pata(c, s * (w * 0.5f - 0.12f), true);
            }
            else if (tipo == "liso")
            {
                for (int i = 0; i < 4; i++) c.Caja(tabla, new Vector3(0f, h - 0.03f, -d * 0.5f + (i + 0.5f) * d / 4f), new Vector3(w, 0.06f, d / 4f - 0.025f), 0.012f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * w * 0.38f;
                    c.Tubo(hierro, new[] { new Vector3(x, 0f, d * 0.45f), new Vector3(x, h - 0.08f, d * 0.3f), new Vector3(x, h - 0.08f, -d * 0.3f), new Vector3(x, 0f, -d * 0.45f) }, 0.035f, 8);
                }
                c.Tubo(hierro, new[] { new Vector3(-w * 0.38f, h * 0.45f, 0f), new Vector3(w * 0.38f, h * 0.45f, 0f) }, 0.022f, 6);
                for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { new Vector3(s * w * 0.38f, h * 0.45f, d * 0.38f), new Vector3(s * w * 0.38f, h * 0.45f, -d * 0.38f) }, 0.022f, 6);
            }
            else if (tipo == "macizo")
            {
                c.CajaRedonda(tabla, new Vector3(0f, h - 0.09f, 0f), new Vector3(w, 0.18f, d), 0.05f);
                for (int s = -1; s <= 1; s += 2) c.Caja(tabla, new Vector3(s * w * 0.34f, (h - 0.14f) * 0.5f, 0f), new Vector3(w * 0.16f, h - 0.14f, d * 0.82f), 0.04f);
                c.Caja(hierro, new Vector3(0f, h - 0.09f, d * 0.5f), new Vector3(w * 0.5f, 0.05f, 0.025f), 0.005f);
            }
            else if (tipo == "redondo")
            {
                float r = w * 0.5f - 0.22f;
                for (int i = 0; i < 3; i++) c.Toro(tabla, new Vector3(0f, 0.45f, 0f), r - 0.14f + i * 0.14f, 0.055f, default, 18, 4);
                for (int i = 0; i < 8; i++)
                {
                    var d0 = G.Eje(Vector3.up, i * 45f) * Vector3.forward;
                    c.Tubo(hierro, new[] { d0 * (r + 0.14f), d0 * (r + 0.1f) + Vector3.up * 0.4f, d0 * (r - 0.18f) + Vector3.up * 0.4f, d0 * (r - 0.22f) + Vector3.up * (h - 0.05f) }, 0.032f, 5);
                }
                c.Toro(tabla, new Vector3(0f, h - 0.3f, 0f), r - 0.2f, 0.05f, default, 18, 4);
                c.Toro(tabla, new Vector3(0f, h - 0.08f, 0f), r - 0.21f, 0.05f, default, 18, 4);
            }
            else if (tipo == "curvo")
            {
                float radio = w * 0.6f;
                var canto = new Vector3[9];
                for (int i = 0; i <= 8; i++) canto[i] = G.Eje(Vector3.up, -58f + i * 14.5f) * Vector3.forward * (radio + 0.26f) - Vector3.forward * radio + Vector3.up * 0.45f;
                c.Tubo(hierro, canto, 0.035f, 6);
                for (int i = 0; i < 7; i++)
                {
                    float a = -52f + i * 17.33f;
                    var dir = G.Eje(Vector3.up, a) * Vector3.forward;
                    var p = dir * radio - Vector3.forward * radio;
                    using (c.Grupo(p, new Vector3(0f, a, 0f)))
                    {
                        float l = radio * 17.33f * Mathf.Deg2Rad + 0.05f;
                        Lisa(c, "piedra", new Vector3(0f, 0.2f, 0f), new Vector3(l * 0.85f, 0.4f, 0.38f));
                        Lisa(c, tabla, new Vector3(0f, 0.44f, 0.02f), new Vector3(l, 0.08f, 0.52f));
                        Lisa(c, "piedra", new Vector3(0f, (h + 0.4f) * 0.5f, -0.27f), new Vector3(l * 1.05f, h - 0.4f, 0.14f));
                    }
                }
            }
            else if (tipo == "sillon")
            {
                Asiento(c, w - 0.1f, 0f, 1f);
                for (int i = 0; i < 4; i++) c.Caja(tabla, new Vector3((-0.33f + i * 0.22f) * w, (h + 0.42f) * 0.5f, -0.27f), new Vector3(w * 0.18f, h - 0.42f - Mathf.Abs(i - 1.5f) * 0.1f, 0.04f), 0f, new Vector3(-10f, 0f, 0f));
                c.Caja(tabla, new Vector3(0f, 0.6f, -0.27f), new Vector3(w * 0.9f, 0.08f, 0.05f), 0.01f, new Vector3(-10f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.05f);
                    Pata(c, x, true);
                    c.Caja(tabla, new Vector3(x, 0.67f, 0f), new Vector3(0.11f, 0.05f, 0.56f), 0.015f);
                    c.Cilindro(hierro, new Vector3(x, 0.54f, 0.2f), 0.025f, 0.25f, default, 8);
                }
            }
            else if (tipo == "picnic")
            {
                for (int i = 0; i < 5; i++) Lisa(c, tabla, new Vector3(0f, h - 0.03f, -0.34f + i * 0.17f), new Vector3(w, 0.06f, 0.15f));
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int i = 0; i < 2; i++) Lisa(c, tabla, new Vector3(0f, 0.46f, s * (d * 0.5f - 0.08f - i * 0.16f)), new Vector3(w, 0.05f, 0.14f));
                    float x = s * w * 0.36f;
                    Lisa(c, hierro, new Vector3(x, 0.41f, 0f), new Vector3(0.07f, 0.07f, d - 0.05f));
                    Lisa(c, hierro, new Vector3(x, h - 0.09f, 0f), new Vector3(0.07f, 0.07f, 0.8f));
                    for (int k = -1; k <= 1; k += 2) c.Tubo(hierro, new[] { new Vector3(x, 0f, k * d * 0.34f), new Vector3(x, h - 0.08f, k * 0.22f) }, 0.04f, 8);
                }
                c.ColisionCaja(new Vector3(0f, h - 0.05f, 0f), new Vector3(w, 0.1f, 0.85f));
                c.ColisionCaja(new Vector3(0f, 0.25f, d * 0.5f - 0.16f), new Vector3(w, 0.5f, 0.3f));
                c.ColisionCaja(new Vector3(0f, 0.25f, -d * 0.5f + 0.16f), new Vector3(w, 0.5f, 0.3f));
            }
            else if (tipo == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                    using (c.Grupo(new Vector3(0f, 0f, s * 0.32f), new Vector3(0f, s > 0 ? 0f : 180f, 0f))) Asiento(c, w, 0f, 1f);
                for (int i = 0; i < 4; i++) Lisa(c, tabla, new Vector3(0f, 0.57f + i * 0.13f, 0f), new Vector3(w, 0.1f, 0.05f));
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.15f);
                    c.Caja(hierro, new Vector3(x, h * 0.5f, 0f), new Vector3(0.08f, h, 0.09f), 0.02f);
                    c.Caja(hierro, new Vector3(x, 0.4f, 0f), new Vector3(0.07f, 0.06f, 1.08f), 0.012f);
                    for (int k = -1; k <= 1; k += 2) c.Caja(hierro, new Vector3(x, 0.2f, k * 0.45f), new Vector3(0.08f, 0.4f, 0.09f), 0.02f);
                }
            }
            else if (tipo == "techo")
            {
                Asiento(c, w - 0.5f, 0f, 1f);
                Respaldo(c, w - 0.5f, -0.22f, 1f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.2f);
                    Pata(c, x * 0.85f, true);
                    c.Cilindro(hierro, new Vector3(x, h * 0.5f, -0.45f), 0.05f, h, default, 8);
                }
                var g = new Vector3[9, 2];
                for (int i = 0; i <= 8; i++)
                {
                    float t = i / 8f;
                    var p = new Vector3(0f, h - 0.05f + Mathf.Sin(t * Mathf.PI * 0.6f) * 0.3f, -0.65f + t * 1.3f);
                    g[i, 0] = p + Vector3.left * w * 0.5f; g[i, 1] = p + Vector3.right * w * 0.5f;
                }
                c.Lamina("pintura_verde", g);
                for (int s = -1; s <= 1; s += 2) c.Tubo(hierro, new[] { new Vector3(s * (w * 0.5f - 0.2f), h - 0.25f, -0.45f), g[3, 0] * 0f + new Vector3(s * (w * 0.5f - 0.2f), h + 0.19f, 0.2f) }, 0.03f, 6);
            }
            else
            {
                float m = 0.6f, lw = w - 2f * m;
                Asiento(c, lw + 0.04f, 0f, 1f);
                Respaldo(c, lw, -0.22f, 1f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Pata(c, s * (lw * 0.5f - 0.1f), true);
                    float x = s * (w - m) * 0.5f;
                    c.Caja("hormigon", new Vector3(x, 0.3f, 0f), new Vector3(m, 0.6f, m), 0.06f);
                    var r = c.Azar(s + 3);
                    c.Roca("hoja", new Vector3(x, 0.82f, 0f), new Vector3(0.34f, 0.34f, 0.34f), s + 5, 0.25f, new Vector3(0f, r.Azar(0f, 90f), 0f), 0.3f, 1);
                }
            }
        }

        void Asiento(ConstructorGeo c, float w, float z, float k)
        {
            for (int i = 0; i < 4; i++) Lisa(c, tabla, new Vector3(0f, 0.45f, z - 0.2f + i * 0.135f), new Vector3(w, 0.045f, 0.115f));
        }

        void Respaldo(ConstructorGeo c, float w, float z, float k)
        {
            for (int i = 0; i < 3; i++) Lisa(c, tabla, new Vector3(0f, 0.6f + i * 0.13f, z - 0.03f - i * 0.022f), new Vector3(w, 0.11f, 0.035f), new Vector3(-10f, 0f, 0f));
        }

        void Pata(ConstructorGeo c, float x, bool respaldo)
        {
            c.Tubo(hierro, new[] { new Vector3(x, 0f, 0.24f), new Vector3(x, 0.41f, 0.19f) }, 0.03f, 6);
            c.Tubo(hierro, new[] { new Vector3(x, 0.41f, 0.23f), new Vector3(x, 0.41f, -0.22f) }, 0.03f, 6);
            c.Tubo(hierro, new[] { new Vector3(x, 0f, -0.3f), new Vector3(x, 0.41f, -0.21f), new Vector3(x, respaldo ? 0.9f : 0.42f, -0.32f) }, 0.03f, 6);
        }
    }
}
