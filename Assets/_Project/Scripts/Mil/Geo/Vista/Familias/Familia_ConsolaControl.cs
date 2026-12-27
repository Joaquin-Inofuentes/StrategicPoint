using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Consolas y racks. E: tipo (pupitre|curva|rack|fila|mural|holomesa|radar|torre|armario|radio)
    [FamiliaMil("consola_control", "interiores")]
    public sealed class Familia_ConsolaControl : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "pupitre");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string carcasa = c.Mat("m1", "acero_oscuro"), panel = c.Mat("m2", "metal_claro"), luz = c.Mat("m3", "luz_cian");
            var r = c.Azar();

            void B(string m, float x, float y, float z, float a, float b, float p, float bis = 0f, Vector3 giro = default) => Q(m, new Vector3(x, y, z), new Vector3(a, b, p), bis, giro);
            void Pantalla(float x, float y, float z, float a, float b, float incl)
            {
                using (c.Grupo(new Vector3(x, y, z), new Vector3(incl, 0f, 0f), Vector3.one))
                {
                    B(carcasa, 0f, 0f, 0f, a, b, 0.07f);
                    B("vidrio", 0f, 0f, 0.037f, a - 0.06f, b - 0.06f, 0.008f, 0f);
                    using (c.Detalle())
                        for (int i = 0; i < 3; i++)
                        {
                            float l = (a - 0.12f) * r.Azar(0.3f, 0.8f);
                            B(luz, -(a - 0.12f) * 0.5f + l * 0.5f, b * 0.2f - i * b * 0.18f, 0.043f, l, b * 0.04f, 0.004f, 0f);
                        }
                }
            }
            // pupitre: cuerpo con tapa inclinada hacia el operador (+Z)
            void Pupitre(float a, float p, float alto, bool monitor)
            {
                c.Extrusion(carcasa, Vector3.zero, new[] { new Vector2(-p * 0.35f, 0f), new Vector2(p * 0.2f, 0f), new Vector2(p * 0.2f, alto * 0.72f), new Vector2(p * 0.5f, alto * 0.78f), new Vector2(p * 0.5f, alto * 0.86f), new Vector2(-p * 0.2f, alto), new Vector2(-p * 0.5f, alto), new Vector2(-p * 0.5f, alto * 0.7f), new Vector2(-p * 0.35f, alto * 0.6f) }, a, new Vector3(0f, -90f, 0f), 0.015f);
                float ang = Mathf.Atan2(alto * 0.14f, p * 0.7f) * Mathf.Rad2Deg;
                using (c.Grupo(new Vector3(0f, alto * 0.93f, p * 0.15f), new Vector3(ang, 0f, 0f), Vector3.one))
                {
                    B(panel, 0f, 0.008f, 0f, a * 0.9f, 0.02f, p * 0.55f, 0.004f);
                    using (c.Detalle())
                        for (int i = 0; i < 12; i++)
                            B(i % 4 == 0 ? luz : carcasa, -a * 0.38f + (i % 6) * a * 0.15f, 0.03f, -p * 0.12f + (i / 6) * p * 0.22f, a * 0.08f, 0.025f, p * 0.08f, 0f);
                }
                if (monitor) Pantalla(0f, alto + 0.2f, -p * 0.38f, a * 0.75f, 0.4f, -8f);
            }
            void Rack(float x, float a, float alto, float p)
            {
                B(carcasa, x, alto * 0.5f + 0.04f, 0f, a, alto - 0.08f, p, 0.025f);
                B(carcasa, x, 0.02f, 0f, a * 0.8f, 0.05f, p * 0.8f, 0f);
                int n = Mathf.RoundToInt((alto - 0.2f) / 0.19f);
                for (int i = 0; i < n; i++)
                {
                    float y = 0.14f + (i + 0.5f) * (alto - 0.2f) / n;
                    B(panel, x, y, p * 0.5f, a * 0.84f, (alto - 0.2f) / n - 0.035f, 0.025f, 0.005f);
                    using (c.Detalle()) B(luz, x - a * 0.25f + r.Azar(0f, a * 0.5f), y, p * 0.5f + 0.015f, 0.05f, 0.022f, 0.01f, 0f);
                }
            }

            if (tipo == "pupitre") Pupitre(w, d, h - 0.45f, true);
            else if (tipo == "curva")
            {
                float rad = w * 0.5f;
                for (int i = 0; i < 5; i++)
                {
                    float a = (i - 2) * 30f;
                    var dir = G.Eje(Vector3.up, a) * Vector3.back;
                    using (c.Grupo(dir * rad + Vector3.forward * rad * 0.65f, new Vector3(0f, a, 0f), Vector3.one))
                        Pupitre(rad * 0.54f, 0.7f, 0.95f, i % 2 == 0);
                }
                c.ColisionCaja(new Vector3(0f, 0.5f, -rad * 0.25f), new Vector3(w, 1f, 0.7f));
            }
            else if (tipo == "rack")
            {
                Rack(0f, w, h, d);
                c.Tubo(carcasa, new[] { new Vector3(w * 0.3f, h - 0.1f, -d * 0.48f), new Vector3(w * 0.3f, h * 0.8f, -d * 0.7f), new Vector3(w * 0.35f, 0.04f, -d * 0.75f) }, 0.035f, 6);
            }
            else if (tipo == "fila")
            {
                for (int i = 0; i < 4; i++) Rack(-w * 0.5f + (i + 0.5f) * w / 4f, w / 4f - 0.02f, h, d);
                B(panel, 0f, h + 0.22f, -d * 0.2f, w, 0.05f, 0.3f);
                for (int s = -1; s <= 1; s += 2) B(carcasa, s * w * 0.4f, h + 0.1f, -d * 0.2f, 0.05f, 0.22f, 0.05f, 0f);
                for (int i = 0; i < 3; i++) c.Tubo(i == 1 ? "goma" : carcasa, new[] { new Vector3(-w * 0.5f, h + 0.27f, -d * 0.28f + i * 0.08f), new Vector3(w * 0.5f, h + 0.27f, -d * 0.28f + i * 0.08f) }, 0.03f, 6);
            }
            else if (tipo == "mural")
            {
                for (int s = -1; s <= 1; s += 2) B(carcasa, s * w * 0.44f, h * 0.5f, -d * 0.4f, 0.14f, h, 0.12f);
                B(carcasa, 0f, h * 0.71f, -d * 0.42f, w, h * 0.55f, 0.08f);
                Pantalla(0f, h * 0.71f, -d * 0.34f, w * 0.48f, h * 0.48f, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Pantalla(s * w * 0.37f, h * 0.83f, -d * 0.34f, w * 0.23f, h * 0.24f, 0f);
                    Pantalla(s * w * 0.37f, h * 0.58f, -d * 0.34f, w * 0.23f, h * 0.24f, 0f);
                }
                for (int s = -1; s <= 1; s += 2)
                    using (c.Grupo(new Vector3(s * w * 0.24f, 0f, d * 0.3f), default, Vector3.one)) Pupitre(w * 0.36f, 0.65f, 0.9f, false);
            }
            else if (tipo == "holomesa")
            {
                float rad = w * 0.5f;
                c.Cilindro(carcasa, new Vector3(0f, 0.06f, 0f), rad * 0.6f, 0.12f, default, 8);
                c.Tronco(carcasa, new Vector3(0f, 0.45f, 0f), rad * 0.35f, rad * 0.65f, 0.7f, default, 8);
                c.Cilindro(panel, new Vector3(0f, 0.85f, 0f), rad, 0.14f, default, 8, 0.03f);
                c.Cilindro("vidrio", new Vector3(0f, 0.925f, 0f), rad * 0.82f, 0.02f, default, 24);
                using (c.Detalle())
                {
                    c.Toro(luz, new Vector3(0f, 0.94f, 0f), rad * 0.75f, 0.015f, default, 24, 5);
                    for (int i = 0; i < 9; i++)
                    {
                        float a = r.Azar(0.1f, 0.5f);
                        var p = G.Eje(Vector3.up, i * 40f) * Vector3.forward * rad * r.Azar(0.1f, 0.6f);
                        c.Tronco(luz, p + Vector3.up * (0.93f + a * 0.35f), 0.09f, 0.01f, a * 0.7f, default, 4);
                    }
                }
            }
            else if (tipo == "radar")
            {
                Pupitre(w, d, 0.95f, false);
                c.Cilindro(carcasa, new Vector3(0f, 1.3f, -d * 0.35f), w * 0.36f, 0.2f, new Vector3(78f, 0f, 0f), 18, 0.03f);
                B(carcasa, 0f, 1f, -d * 0.36f, w * 0.3f, 0.2f, 0.14f);
                using (c.Grupo(new Vector3(0f, 1.3f, -d * 0.35f), new Vector3(-12f, 0f, 0f), Vector3.one))
                {
                    c.Cilindro("vidrio", new Vector3(0f, 0f, 0.1f), w * 0.3f, 0.02f, new Vector3(90f, 0f, 0f), 18);
                    for (int i = 1; i <= 2; i++) c.Toro(luz, new Vector3(0f, 0f, 0.112f), w * 0.13f * i, 0.008f, new Vector3(90f, 0f, 0f), 18, 4);
                    B(luz, w * 0.09f, w * 0.09f, 0.115f, w * 0.26f, 0.012f, 0.006f, 0f, new Vector3(0f, 0f, 45f));
                }
            }
            else if (tipo == "torre")
            {
                c.Cilindro(panel, new Vector3(0f, 0.08f, 0f), w * 0.5f, 0.16f, default, 6);
                c.Cilindro(carcasa, new Vector3(0f, h * 0.45f, 0f), w * 0.32f, h * 0.8f, default, 6, 0.04f);
                for (int i = 0; i < 4; i++) c.Toro(luz, new Vector3(0f, h * (0.25f + i * 0.17f), 0f), w * 0.32f, 0.018f, default, 6, 4);
                c.Cupula(panel, new Vector3(0f, h * 0.85f, 0f), w * 0.36f, h * 0.1f, default, 12);
                c.Tubo(carcasa, new[] { new Vector3(0f, h * 0.9f, 0f), new Vector3(0f, h * 1.15f, 0f) }, 0.018f, 6);
                c.Esfera(luz, new Vector3(0f, h * 1.15f, 0f), Vector3.one * 0.04f, default, 8);
                Pantalla(0f, h * 0.55f, w * 0.32f, w * 0.4f, 0.34f, 0f);
            }
            else if (tipo == "armario")
            {
                B(carcasa, 0f, 0.07f, 0f, w, 0.14f, d, 0.02f);
                B(panel, 0f, h * 0.5f + 0.06f, 0f, w, h - 0.14f, d, 0.02f);
                B(carcasa, 0f, h + 0.02f, 0.02f, w + 0.08f, 0.06f, d + 0.1f, 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    B(panel, s * w * 0.245f, h * 0.5f + 0.06f, d * 0.5f, w * 0.46f, h - 0.3f, 0.03f);
                    B(carcasa, s * 0.06f, h * 0.55f, d * 0.5f + 0.03f, 0.03f, 0.18f, 0.04f);
                    for (int i = 0; i < 4; i++) B(carcasa, s * w * 0.25f, 0.3f + i * 0.07f, d * 0.5f + 0.016f, w * 0.3f, 0.025f, 0.012f, 0f);
                    c.Cilindro("vidrio", new Vector3(s * w * 0.25f, h * 0.78f, d * 0.5f + 0.02f), 0.1f, 0.02f, new Vector3(90f, 0f, 0f), 12);
                    B(s > 0 ? luz : luz, s * w * 0.25f, h * 0.65f, d * 0.5f + 0.02f, 0.06f, 0.06f, 0.02f, 0f);
                }
                for (int i = 0; i < 3; i++)
                    c.Tubo(carcasa, new[] { new Vector3(-w * 0.3f + i * w * 0.3f, h, -d * 0.2f), new Vector3(-w * 0.3f + i * w * 0.3f, h + 0.45f, -d * 0.2f), new Vector3(-w * 0.3f + i * w * 0.3f, h + 0.55f, -d * 0.7f) }, 0.045f, 8);
            }
            else
            {
                // mesa de radio con equipo apilado
                B(panel, 0f, 0.74f, 0f, w, 0.05f, d);
                for (int s = -1; s <= 1; s += 2) B(carcasa, s * (w * 0.5f - 0.04f), 0.37f, 0f, 0.06f, 0.74f, d * 0.9f);
                for (int i = 0; i < 3; i++)
                {
                    float x = -w * 0.3f + i * w * 0.3f, a = w * 0.27f, b = i == 1 ? 0.5f : 0.3f;
                    B(carcasa, x, 0.76f + b * 0.5f, -d * 0.2f, a, b, d * 0.45f, 0.025f);
                    for (int k = 0; k < 3; k++) c.Cilindro(panel, new Vector3(x - a * 0.28f + k * a * 0.28f, 0.84f, d * 0.04f), 0.03f, 0.04f, new Vector3(90f, 0f, 0f), 8);
                    B(luz, x, 0.76f + b * 0.72f, d * 0.03f, a * 0.6f, 0.06f, 0.01f, 0f);
                }
                c.Tubo(carcasa, new[] { new Vector3(w * 0.34f, 1.04f, -d * 0.2f), new Vector3(w * 0.4f, h, -d * 0.25f) }, 0.012f, 5);
                c.Tubo(carcasa, new[] { new Vector3(-w * 0.1f, 0.76f, d * 0.3f), new Vector3(-w * 0.1f, 0.95f, d * 0.3f), new Vector3(-w * 0.1f, 1.02f, d * 0.24f) }, 0.015f, 6);
                c.Esfera("goma", new Vector3(-w * 0.1f, 1.03f, d * 0.23f), Vector3.one * 0.045f, default, 8);
                c.Toro(carcasa, new Vector3(w * 0.22f, 0.785f, d * 0.22f), 0.09f, 0.022f, default, 12, 6);
            }
        }
    }
}
