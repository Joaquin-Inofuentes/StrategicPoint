using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Mobiliario de oficina. E: tipo (escritorio|ele|cubiculo|silla|sillon|archivador|fichero|reuniones|mostrador|armario)
    [FamiliaMil("escritorio_oficina", "interiores")]
    public sealed class Familia_EscritorioOficina : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "escritorio");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string tabla = c.Mat("m1", "madera"), metal = c.Mat("m2", "acero_oscuro"), acento = c.Mat("m3", "metal_claro");

            void B(string m, float x, float y, float z, float a, float b, float p, float bis = 0f) => Q(m, new Vector3(x, y, z), new Vector3(a, b, p), bis);
            void Monitor(float x, float y, float z, float giro)
            {
                using (c.Grupo(new Vector3(x, y, z), new Vector3(0f, giro, 0f), Vector3.one))
                {
                    c.Cilindro(metal, new Vector3(0f, 0.012f, 0f), 0.11f, 0.024f, default, 10);
                    B(metal, 0f, 0.11f, 0f, 0.05f, 0.2f, 0.035f, 0f);
                    B(metal, 0f, 0.33f, 0.02f, 0.55f, 0.34f, 0.045f);
                    B(acento, 0f, 0.33f, 0.047f, 0.5f, 0.29f, 0.008f, 0f);
                    B(metal, 0f, 0.012f, 0.3f, 0.42f, 0.025f, 0.14f);
                }
            }
            void Cajonera(float x, float alto, float ancho, float prof, int n)
            {
                B(tabla, x, alto * 0.5f, 0f, ancho, alto, prof);
                for (int i = 0; i < n; i++)
                {
                    float y = alto * (i + 0.5f) / n;
                    B(acento, x, y, prof * 0.5f, ancho * 0.9f, alto / n - 0.035f, 0.02f, 0.006f);
                    using (c.Detalle()) B(metal, x, y + alto / n * 0.2f, prof * 0.5f + 0.02f, ancho * 0.35f, 0.025f, 0.025f, 0f);
                }
            }
            void Silla(float x, float z, float giro, float alto, bool brazos)
            {
                using (c.Grupo(new Vector3(x, 0f, z), new Vector3(0f, giro, 0f), Vector3.one))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        var dir = G.Eje(Vector3.up, i * 72f) * Vector3.forward;
                        c.Tubo(metal, new[] { new Vector3(0f, 0.12f, 0f), dir * 0.3f + Vector3.up * 0.07f }, 0.025f, 5);
                        c.Esfera(metal, dir * 0.3f + Vector3.up * 0.04f, Vector3.one * 0.042f, default, 6);
                    }
                    c.Cilindro(metal, new Vector3(0f, 0.28f, 0f), 0.035f, 0.36f, default, 8);
                    B("lona", 0f, 0.49f, 0.02f, 0.48f, 0.09f, 0.46f, 0.035f);
                    c.Tubo(metal, new[] { new Vector3(0f, 0.45f, -0.15f), new Vector3(0f, 0.5f, -0.27f), new Vector3(0f, alto - 0.3f, -0.27f) }, 0.025f, 6);
                    B("lona", 0f, (alto + 0.62f) * 0.5f, -0.24f, brazos ? 0.52f : 0.42f, alto - 0.62f, 0.08f, 0.035f);
                    if (brazos)
                        for (int s = -1; s <= 1; s += 2)
                        {
                            c.Tubo(metal, new[] { new Vector3(s * 0.2f, 0.47f, -0.05f), new Vector3(s * 0.3f, 0.5f, -0.05f), new Vector3(s * 0.3f, 0.68f, -0.05f) }, 0.022f, 6);
                            B(metal, s * 0.3f, 0.69f, 0f, 0.07f, 0.04f, 0.3f);
                        }
                }
            }
            void Mesa(float x, float z, float a, float p, float y)
            {
                B(tabla, x, y, z, a, 0.05f, p);
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                        B(metal, x + sx * (a * 0.5f - 0.05f), y * 0.5f, z + sz * (p * 0.5f - 0.05f), 0.05f, y, 0.05f, 0f);
            }

            if (tipo == "escritorio")
            {
                Mesa(0f, 0f, w, d, 0.74f);
                Cajonera(w * 0.5f - 0.25f, 0.72f, 0.42f, d * 0.85f, 3);
                Monitor(-w * 0.12f, 0.765f, -d * 0.18f, 0f);
                Silla(-w * 0.12f, d * 0.55f, 180f, h, false);
            }
            else if (tipo == "ele")
            {
                float p = 0.65f;
                Mesa(0f, -d * 0.5f + p * 0.5f, w, p, 0.74f);
                Mesa(w * 0.5f - p * 0.5f, p * 0.5f, p, d - p, 0.74f);
                Monitor(-w * 0.2f, 0.765f, -d * 0.5f + 0.22f, 0f);
                Monitor(w * 0.5f - 0.2f, 0.765f, 0.15f, -90f);
                Monitor(w * 0.18f, 0.765f, -d * 0.5f + 0.22f, -20f);
                B(metal, -w * 0.5f + 0.22f, 0.25f, -d * 0.5f + 0.3f, 0.2f, 0.5f, 0.45f);
                c.ColisionCaja(new Vector3(0f, 0.4f, -d * 0.5f + p * 0.5f), new Vector3(w, 0.8f, p));
                c.ColisionCaja(new Vector3(w * 0.5f - p * 0.5f, 0.4f, p * 0.5f), new Vector3(p, 0.8f, d - p));
            }
            else if (tipo == "cubiculo")
            {
                B("lona", 0f, h * 0.5f, -d * 0.5f, w, h, 0.07f);
                for (int s = -1; s <= 1; s += 2)
                {
                    B("lona", s * w * 0.5f, h * 0.5f, -d * 0.12f, 0.07f, h, d * 0.76f);
                    B(metal, s * w * 0.5f, h + 0.015f, -d * 0.12f, 0.09f, 0.04f, d * 0.76f + 0.04f);
                }
                B(metal, 0f, h + 0.015f, -d * 0.5f, w + 0.09f, 0.04f, 0.09f);
                Mesa(0f, -d * 0.5f + 0.36f, w - 0.09f, 0.65f, 0.74f);
                B(tabla, 0f, h - 0.14f, -d * 0.5f + 0.135f, w * 0.8f, 0.26f, 0.2f);   // alacena alta, sin tocar el monitor
                Monitor(0f, 0.765f, -d * 0.5f + 0.25f, 0f);
                Silla(0.1f, d * 0.12f, 160f, 1f, true);
            }
            else if (tipo == "silla") Silla(0f, 0f, 0f, h, false);
            else if (tipo == "sillon")
            {
                Silla(0f, 0f, 0f, h - 0.22f, true);
                B("lona", 0f, h - 0.1f, -0.24f, 0.34f, 0.2f, 0.12f, 0.05f);
                c.Tubo(metal, new[] { new Vector3(0f, h - 0.3f, -0.26f), new Vector3(0f, h - 0.14f, -0.25f) }, 0.02f, 6);
            }
            else if (tipo == "archivador")
            {
                Cajonera(0f, h, w, d, 4);
                c.Cilindro(metal, new Vector3(-w * 0.28f, h + 0.1f, d * 0.2f), 0.05f, 0.14f, default, 10);
                B(metal, 0f, h + 0.015f, 0f, w + 0.02f, 0.03f, d + 0.02f);
                B(tabla, 0.05f, h + 0.11f, 0f, w * 0.6f, 0.16f, d * 0.6f, 0.02f);
            }
            else if (tipo == "fichero")
            {
                int n = 4;
                for (int i = 0; i < n; i++) Cajonera(-w * 0.5f + (i + 0.5f) * w / n, h, w / n - 0.012f, d, 2);
                B(tabla, 0f, h + 0.02f, 0.01f, w + 0.03f, 0.04f, d + 0.05f);
                B(acento, -w * 0.25f, h + 0.18f, 0f, 0.45f, 0.28f, 0.4f, 0.03f);
                B(acento, -w * 0.25f, h + 0.33f, 0f, 0.3f, 0.02f, 0.26f, 0f);
                c.Cilindro(metal, new Vector3(w * 0.28f, h + 0.19f, 0f), 0.09f, 0.3f, default, 12);
            }
            else if (tipo == "reuniones")
            {
                c.Cilindro(tabla, new Vector3(-w * 0.5f + d * 0.3f, 0.74f, 0f), d * 0.3f, 0.06f, default, 14, 0f);
                c.Cilindro(tabla, new Vector3(w * 0.5f - d * 0.3f, 0.74f, 0f), d * 0.3f, 0.06f, default, 14, 0f);
                B(tabla, 0f, 0.74f, 0f, w - d * 0.6f, 0.059f, d * 0.6f, 0f);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Cilindro(metal, new Vector3(s * w * 0.28f, 0.37f, 0f), 0.09f, 0.72f, default, 8, 0f);
                    c.Cilindro(metal, new Vector3(s * w * 0.28f, 0.03f, 0f), 0.3f, 0.06f, default, 10, 0f);
                    Silla(s * w * 0.18f, s * d * 0.42f, s > 0 ? 180f : 0f, h, false);
                }
            }
            else if (tipo == "mostrador")
            {
                int n = 5;
                float rad = w * 0.55f;
                for (int i = 0; i < n; i++)
                {
                    float a = (i - 2) * 22f;
                    var dir = G.Eje(Vector3.up, a) * Vector3.forward;
                    var p = dir * rad - Vector3.forward * (rad - d * 0.35f);
                    float l = rad * 0.4f;
                    using (c.Grupo(p, new Vector3(0f, a, 0f), Vector3.one))
                    {
                        B(tabla, 0f, h * 0.5f, 0f, l, h, 0.1f);
                        B(metal, 0f, h + 0.02f, 0.01f, l + 0.06f, 0.05f, 0.26f);
                        B(acento, 0f, h * 0.55f, 0.055f, l * 0.8f, h * 0.55f, 0.02f, 0.005f);
                        B(tabla, 0f, 0.74f, -0.2f, l * 0.92f, 0.04f, 0.34f);
                    }
                }
                Monitor(0f, 0.76f, d * 0.35f - 0.24f, 180f);
            }
            else
            {
                B(tabla, 0f, h * 0.5f, -d * 0.5f + 0.015f, w, h, 0.03f);
                for (int s = -1; s <= 1; s += 2) B(tabla, s * (w * 0.5f - 0.02f), h * 0.5f, 0f, 0.04f, h, d);
                B(tabla, 0f, h, 0.01f, w + 0.08f, 0.07f, d + 0.06f, 0.025f);
                B(tabla, 0f, 0.4f, 0f, w, 0.8f, d);
                for (int s = -1; s <= 1; s += 2)
                {
                    B(metal, s * w * 0.25f, 0.42f, d * 0.5f, w * 0.44f, 0.66f, 0.025f);
                    c.Esfera(acento, new Vector3(s * 0.06f, 0.45f, d * 0.5f + 0.02f), Vector3.one * 0.025f, default, 8);
                }
                var r = c.Azar();
                string[] lomos = { metal, acento, "lona" };
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.82f + i * (h - 0.85f) / 3f;
                    B(tabla, 0f, y, 0f, w - 0.05f, 0.035f, d - 0.03f, 0f);
                    float x = -w * 0.5f + 0.08f;
                    while (x < w * 0.5f - 0.14f)
                    {
                        float a = r.Azar(0.05f, 0.11f), al = (h - 0.85f) / 3f * r.Azar(0.55f, 0.85f);
                        if (r.Next(5) > 0) B(lomos[r.Next(3)], x + a * 0.5f, y + al * 0.5f, 0f, a, al, d * 0.65f, 0f);
                        x += a + 0.012f;
                    }
                }
            }
        }
    }
}
