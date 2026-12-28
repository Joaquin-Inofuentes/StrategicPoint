using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Estanteria de deposito. E: tipo (rack|cerrada|cantilever|paletas|escalonada|esquina|rodante|bidones|casillero|doble), niveles
    [FamiliaMil("estanteria", "interiores")]
    public sealed class Familia_Estanteria : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            // caja barata (12 triangulos) salvo que se pida canto redondeado
            void Q(string m, Vector3 p, Vector3 t, float bis = 0f, Vector3 giro = default)
            {
                if (bis >= 0.03f) c.Caja(m, p, t, bis, giro);
                else c.Extrusion(m, p, new[] { new Vector2(-t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, -t.y * 0.5f), new Vector2(t.x * 0.5f, t.y * 0.5f), new Vector2(-t.x * 0.5f, t.y * 0.5f) }, t.z, giro, 0f);
            }

            string tipo = f.S("tipo", "rack");
            int niv = f.I("niveles", 3);
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            string metal = c.Mat("m1", "acero_oscuro"), tabla = c.Mat("m2", "madera"), carga = c.Mat("m3", "lona");
            var r = c.Azar();

            void Poste(float x, float z, float y0, float y1) => Q(metal, new Vector3(x, (y0 + y1) * 0.5f, z), new Vector3(0.06f, y1 - y0, 0.06f), 0f);
            void Bulto(float x, float y, float z, float ancho, float alto, float prof)
            {
                Q(carga, new Vector3(x, y + alto * 0.5f, z), new Vector3(ancho, alto, prof), r.Next(9) == 0 ? 0.035f : 0f, new Vector3(0f, r.Azar(-7f, 7f), 0f));
                using (c.Detalle()) Q(metal, new Vector3(x, y + alto * 0.62f, z), new Vector3(ancho * 0.3f, alto * 0.12f, prof * 1.03f), 0f);
            }
            void Fila(float x0, float x1, float y, float z, float alto, float prof)
            {
                float x = x0 + 0.05f;
                while (x < x1 - 0.25f)
                {
                    float a = Mathf.Min(r.Azar(0.3f, 0.55f), x1 - 0.05f - x);
                    Bulto(x + a * 0.5f, y, z, a, alto * r.Azar(0.55f, 0.92f), prof);
                    x += a + 0.06f;
                }
            }

            if (tipo == "cantilever")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * w * 0.3f;
                    Q(metal, new Vector3(x, 0.05f, 0f), new Vector3(0.14f, 0.1f, d), 0.02f);
                    Q(metal, new Vector3(x, h * 0.5f, 0f), new Vector3(0.12f, h, 0.14f), 0.02f);
                    for (int i = 1; i <= niv; i++)
                        Q(metal, new Vector3(x, h * i / (niv + 0.4f), 0f), new Vector3(0.08f, 0.08f, d * 0.95f), 0.01f);
                }
                for (int i = 1; i <= niv; i++)
                    for (int s = -1; s <= 1; s += 2)
                        for (int k = 0; k < 2; k++)
                            c.Cilindro(carga, new Vector3(0f, h * i / (niv + 0.4f) + 0.1f, s * d * (0.18f + 0.2f * k)), 0.065f, w, new Vector3(0f, 0f, 90f), 10);
            }
            else if (tipo == "escalonada")
            {
                for (int i = 0; i < niv; i++)
                {
                    float y = 0.25f + i * (h - 0.55f) / Mathf.Max(1, niv - 1);
                    float prof = d * (1f - 0.65f * i / niv);
                    float z = -d * 0.5f + prof * 0.5f;
                    Q(tabla, new Vector3(0f, y, z), new Vector3(w, 0.05f, prof), 0.012f);
                    Fila(-w * 0.5f, w * 0.5f, y + 0.02f, z, 0.32f, prof * 0.8f);
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    float x = s * (w * 0.5f - 0.02f);
                    Poste(x, -d * 0.5f + 0.03f, 0f, h - 0.2f);
                    c.Tubo(metal, new[] { new Vector3(x, 0f, d * 0.5f - 0.03f), new Vector3(x, 0.25f, d * 0.5f - 0.03f), new Vector3(x, h - 0.3f, -d * 0.5f + d * 0.3f), new Vector3(x, h - 0.25f, -d * 0.5f) }, 0.035f, 6);
                }
            }
            else if (tipo == "esquina")
            {
                Q(carga, new Vector3(w * 0.25f, h + 0.085f, -d * 0.5f + 0.28f), new Vector3(0.5f, 0.22f, 0.4f), 0.05f);
                Q(tabla, new Vector3(0f, h - 0.05f, -d * 0.5f + 0.27f), new Vector3(w, 0.05f, 0.55f));
                float p = 0.55f;
                Poste(-w * 0.5f + 0.03f, -d * 0.5f + 0.03f, 0f, h); Poste(w * 0.5f - 0.03f, -d * 0.5f + 0.03f, 0f, h);
                Poste(-w * 0.5f + 0.03f, d * 0.5f - 0.03f, 0f, h); Poste(w * 0.5f - 0.03f, -d * 0.5f + p, 0f, h);
                Poste(-w * 0.5f + p, d * 0.5f - 0.03f, 0f, h);
                for (int i = 0; i < niv; i++)
                {
                    float y = 0.15f + i * (h - 0.25f) / niv;
                    Q(tabla, new Vector3(0f, y, -d * 0.5f + p * 0.5f), new Vector3(w, 0.05f, p), 0.01f);
                    Q(tabla, new Vector3(-w * 0.5f + p * 0.5f, y, p * 0.5f), new Vector3(p, 0.05f, d - p), 0.01f);
                    Fila(-w * 0.5f, w * 0.5f, y + 0.02f, -d * 0.5f + p * 0.5f, (h - 0.25f) / niv, p * 0.75f);
                    using (c.Grupo(new Vector3(-w * 0.5f + p * 0.5f, 0f, p * 0.5f), new Vector3(0f, 90f, 0f), Vector3.one))
                        Fila(-(d - p) * 0.5f, (d - p) * 0.5f, y + 0.02f, 0f, (h - 0.25f) / niv, p * 0.75f);
                }
                c.ColisionCaja(new Vector3(0f, h * 0.5f, -d * 0.5f + p * 0.5f), new Vector3(w, h, p));
                c.ColisionCaja(new Vector3(-w * 0.5f + p * 0.5f, h * 0.5f, p * 0.5f), new Vector3(p, h, d - p));
            }
            else
            {
                Q(metal, new Vector3(0f, 0.04f, -d * 0.5f + 0.03f), new Vector3(w - 0.06f, 0.08f, 0.05f), 0.03f);
                bool rodante = tipo == "rodante", doble = tipo == "doble";
                float y0 = rodante ? 0.16f : 0f;
                int cols = doble ? 2 : 1;
                for (int k = 0; k <= cols; k++)
                {
                    float x = -w * 0.5f + 0.03f + k * (w - 0.06f) / cols;
                    float alto = doble && k == 2 ? h * 0.62f : h;
                    Poste(x, -d * 0.5f + 0.03f, y0, alto); Poste(x, d * 0.5f - 0.03f, y0, alto);
                    using (c.Detalle()) Q(metal, new Vector3(x, alto - 0.04f, 0f), new Vector3(0.05f, 0.05f, d - 0.06f), 0f);
                }
                for (int i = 0; i < niv; i++)
                {
                    float paso = (h - y0 - 0.12f) / niv, y = y0 + 0.12f + i * paso;
                    for (int k = 0; k < cols; k++)
                    {
                        float a = -w * 0.5f + k * w / cols, b = a + w / cols;
                        if (doble && k == 1 && y > h * 0.62f) continue;
                        Q(tipo == "casillero" ? metal : tabla, new Vector3((a + b) * 0.5f, y, 0f), new Vector3(w / cols, 0.05f, d), 0.01f);
                        if (tipo == "paletas")
                        {
                            for (int s = -1; s <= 1; s += 2)
                            {
                                float x = s * w * 0.24f;
                                Q(tabla, new Vector3(x, y + 0.075f, 0f), new Vector3(w * 0.42f, 0.1f, d * 1.08f), 0.01f);
                                Q(carga, new Vector3(x, y + 0.12f + paso * (s > 0 ? 0.21f : 0.29f), 0f), new Vector3(w * 0.4f, paso * (s > 0 ? 0.42f : 0.58f), d * 0.95f), 0.06f);
                            }
                            Q("pintura_amarilla", new Vector3(0f, y, d * 0.5f), new Vector3(w, 0.1f, 0.05f), 0.01f);
                        }
                        else if (tipo == "bidones")
                        {
                            float rad = Mathf.Min(d * 0.45f, paso * 0.4f);
                            int n = Mathf.FloorToInt(w / (rad * 2.1f));
                            for (int j = 0; j < n; j++)
                            {
                                var p = new Vector3(a + (j + 0.5f) * w / n, y + 0.02f + rad, 0f);
                                c.Cilindro(carga, p, rad, d * 0.95f, new Vector3(90f, 0f, 0f), 10, 0f);
                                using (c.Detalle()) c.Cilindro(metal, p, rad * 0.35f, d * 1.02f, new Vector3(90f, 0f, 0f), 6, 0f);
                            }
                        }
                        else if (tipo == "casillero")
                        {
                            int n = 4;
                            for (int j = 0; j < n; j++)
                            {
                                float x = a + (j + 0.5f) * w / n;
                                Q(metal, new Vector3(a + j * w / n + 0.01f, y + paso * 0.5f, 0f), new Vector3(0.025f, paso, d), 0f);
                                if (r.Next(4) > 0) Q(carga, new Vector3(x, y + paso * 0.25f, 0.03f), new Vector3(w / n * 0.75f, paso * 0.45f, d * 0.9f), j == 1 && i % 2 == 0 ? 0.04f : 0f);
                            }
                        }
                        else Fila(a, b, y + 0.02f, 0f, paso, d * 0.82f);
                    }
                }
                if (tipo == "casillero")
                {
                    Q(metal, new Vector3(w * 0.5f - 0.015f, h * 0.5f, 0f), new Vector3(0.03f, h, d), 0f);
                    Q(metal, new Vector3(0f, h, 0f), new Vector3(w, 0.05f, d), 0.01f);
                    Q(metal, new Vector3(0f, h * 0.5f, -d * 0.5f), new Vector3(w, h, 0.02f), 0f);
                }
                if (tipo == "cerrada")
                {
                    Q(metal, new Vector3(0f, h * 0.5f, -d * 0.5f), new Vector3(w, h, 0.03f), 0.005f);
                    for (int s = -1; s <= 1; s += 2) Q(metal, new Vector3(s * w * 0.5f, h * 0.5f, 0f), new Vector3(0.03f, h, d), 0.005f);
                    Q(metal, new Vector3(0f, h + 0.02f, 0.02f), new Vector3(w + 0.08f, 0.06f, d + 0.08f), 0.02f);
                }
                if (tipo == "rack")
                    using (c.Detalle())
                    {
                        c.Tubo(metal, new[] { new Vector3(-w * 0.5f + 0.03f, 0.05f, -d * 0.5f), new Vector3(w * 0.5f - 0.03f, h - 0.05f, -d * 0.5f) }, 0.015f, 5);
                        c.Tubo(metal, new[] { new Vector3(w * 0.5f - 0.03f, 0.05f, -d * 0.5f), new Vector3(-w * 0.5f + 0.03f, h - 0.05f, -d * 0.5f) }, 0.015f, 5);
                    }
                if (rodante)
                {
                    for (int sx = -1; sx <= 1; sx += 2)
                        for (int sz = -1; sz <= 1; sz += 2)
                            c.Cilindro("goma", new Vector3(sx * (w * 0.5f - 0.03f), 0.085f, sz * (d * 0.5f - 0.03f)), 0.085f, 0.06f, new Vector3(0f, 0f, 90f), 10);
                    c.Tubo(metal, new[] { new Vector3(w * 0.5f - 0.03f, h * 0.72f, -d * 0.4f), new Vector3(w * 0.5f + 0.2f, h * 0.72f, -d * 0.4f), new Vector3(w * 0.5f + 0.2f, h * 0.72f, d * 0.4f), new Vector3(w * 0.5f - 0.03f, h * 0.72f, d * 0.4f) }, 0.025f, 6);
                }
            }
        }
    }
}
