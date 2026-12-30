using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Puertas corredizas. E: hojas(simple|doble|telescopica|plegable), marco(portico|columnas|riel|tubo), panel(liso|vidrio|rejilla|lamas|ojo),
    // sensor(domo|poste|semaforo|ninguno), rotulo(0|1), rampa(0|1).
    [FamiliaMil("puertas_corredizas", "mecanismos")]
    public sealed class Familia_PuertasCorredizas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string hojas = f.Texto("hojas", "doble"), marco = f.Texto("marco", "portico"), panel = f.Texto("panel", "liso"), sensor = f.Texto("sensor", "domo");
            float W = f.Num("ancho", 2.4f), H = f.Num("alto", 2.5f), a = W * 0.5f;
            float top;

            // ---- marco
            if (marco == "portico")
            {
                top = H + 0.6f;
                c.Simetrico(s => c.Caja(Mat.Gris, new Vector3(s * (a + 0.3f), H * 0.5f, 0f), new Vector3(0.6f, H, 0.5f), 0.08f));
                c.Caja(Mat.Gris, new Vector3(0f, H + 0.3f, 0f), new Vector3(W + 1.3f, 0.6f, 0.58f), 0.1f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, H + 0.05f, 0.26f), new Vector3(W + 0.04f, 0.1f, 0.08f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.LuzCian, new Vector3(s * (a + 0.08f), H * 0.5f, 0.255f), new Vector3(0.05f, H * 0.8f, 0.03f)));
            }
            else if (marco == "columnas")
            {
                top = H + 0.45f;
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * (a + 0.26f), 0f, 0f);
                    c.Cilindro(Mat.Gris, p + Vector3.up * H * 0.5f, 0.24f, H, Eje.Y, 12);
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.1f, 0.34f, 0.2f, Eje.Y, 12);
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * (H + 0.08f), 0.33f, 0.16f, Eje.Y, 12);
                    c.Cupula(Mat.LuzCian, p + Vector3.up * (H + 0.16f), 0.2f, 0.26f, 10, 3);
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, H + 0.08f, 0f), new Vector3(W + 0.2f, 0.2f, 0.3f), 0.05f);
            }
            else if (marco == "riel")
            {
                top = H + 0.34f;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, H + 0.26f, 0.02f), new Vector3(W * 2.1f, 0.14f, 0.16f), 0.04f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Amarillo, new Vector3(s * W * 1.02f, (H + 0.3f) * 0.5f, -0.04f), new Vector3(0.16f, H + 0.3f, 0.16f), 0.04f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * W * 1.02f, 0.03f, 0f), new Vector3(0.36f, 0.06f, 0.6f), 0.015f);
                    // jamba fija detras de la hoja: tabique de chapa junto al vano
                    c.Caja(Mat.Gris, new Vector3(s * (a + 0.14f), (H + 0.22f) * 0.5f, -0.16f), new Vector3(0.24f, H + 0.22f, 0.14f), 0.04f);
                    c.Barra(Mat.Amarillo, new Vector3(s * W * 1.02f, H - 0.3f, -0.04f), new Vector3(s * W * 0.72f, H + 0.24f, -0.02f), 0.05f, 6);
                });
            }
            else
            {
                top = H + 0.4f;
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Acero, 0.09f, 8, new Vector3(s * (a + 0.12f), 0f, 0.22f), new Vector3(s * (a + 0.12f), H, 0.22f), new Vector3(s * (a - 0.25f), H + 0.38f, 0.22f), new Vector3(0f, H + 0.38f, 0.22f));
                    c.Cable(Mat.Acero, 0.09f, 8, new Vector3(s * (a + 0.12f), 0f, -0.22f), new Vector3(s * (a + 0.12f), H, -0.22f), new Vector3(s * (a - 0.25f), H + 0.38f, -0.22f), new Vector3(0f, H + 0.38f, -0.22f));
                    c.Barra(Mat.MetalOscuro, new Vector3(s * (a + 0.12f), H * 0.5f, -0.22f), new Vector3(s * (a + 0.12f), H * 0.5f, 0.22f), 0.05f, 6);
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, H + 0.1f, 0f), new Vector3(W + 0.2f, 0.18f, 0.24f), 0.04f);
            }
            c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.025f, 0f), new Vector3(W + 0.2f, 0.05f, 0.34f), 0.012f);

            // ---- hojas
            if (hojas == "simple")
                Hoja(c, c.NuevoGrupo("Hoja", Vector3.zero, Mov.Desliza, Vector3.right, W - 0.08f), panel, -a, a, H, 0.04f, 1f);
            else if (hojas == "doble")
            {
                Hoja(c, c.NuevoGrupo("HojaIzq", Vector3.zero, Mov.Desliza, Vector3.left, a - 0.06f), panel, -a, -0.008f, H, 0.04f, 1f);
                Hoja(c, c.NuevoGrupo("HojaDer", Vector3.zero, Mov.Desliza, Vector3.right, a - 0.06f), panel, 0.008f, a, H, 0.04f, -1f);
            }
            else if (hojas == "telescopica")
            {
                float w = W / 3f;
                for (int i = 0; i < 3; i++)
                {
                    var g = c.NuevoGrupo("Hoja" + i, Vector3.zero, Mov.Desliza, Vector3.right, (2 - i) * w);
                    Hoja(c, g, panel, -a + i * w, -a + (i + 1) * w + 0.06f, H, -0.1f + i * 0.1f, 1f);
                }
            }
            else
            {
                float w = W * 0.25f;
                for (int s = -1; s <= 1; s += 2)
                {
                    int lado = s;
                    var g = c.NuevoGrupo(s < 0 ? "PliegueIzq" : "PliegueDer", new Vector3(s * a, 0f, 0f), Mov.Rota, Vector3.up, s * 82f);
                    var g2 = c.NuevoGrupo(s < 0 ? "AlaIzq" : "AlaDer", new Vector3(s * (a - w), 0f, 0.2f), Mov.Rota, Vector3.up, -s * 164f, g);
                    // en reposo forman un fuelle: la bisagra central sobresale hacia el frente
                    Fuelle(c, g, panel, new Vector2(s * a, 0f), new Vector2(s * (a - w), 0.22f), H);
                    Fuelle(c, g2, panel, new Vector2(lado * (a - w), 0.22f), new Vector2(lado * 0.01f, 0f), H);
                }
            }

            if (marco == "riel")
                foreach (var g in c.Plano.Grupos)
                {
                    if (g.Movimiento != Mov.Desliza && g.Movimiento != Mov.Rota) continue;
                    float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                    foreach (var m in g.PorMaterial.Values) foreach (var v in m.V) { x0 = Mathf.Min(x0, v.x); x1 = Mathf.Max(x1, v.x); z0 = Mathf.Min(z0, v.z); z1 = Mathf.Max(z1, v.z); }
                    float zm = (z0 + z1) * 0.5f;
                    c.En(g, () => c.Simetrico(s =>
                    {
                        float x = (x0 + x1) * 0.5f + s * (x1 - x0) * 0.3f;
                        c.Barra(Mat.Acero, new Vector3(x, H - 0.08f, zm), new Vector3(x, H + 0.24f, zm), 0.03f, 6);
                        c.Cilindro(Mat.MetalOscuro, new Vector3(x, H + 0.26f, zm), 0.11f, 0.22f, Eje.Z, 10);
                    }));
                }

            // ---- sensor y extras
            float zf = marco == "tubo" ? 0.32f : 0.3f;
            var luz = new Vector3(0f, top + 0.06f, 0f);
            if (sensor == "domo")
            {
                c.Cilindro(Mat.Negro, new Vector3(0f, top + 0.04f, 0.05f), 0.17f, 0.1f, Eje.Y, 12);
                c.Cupula(Mat.Vidrio, new Vector3(0f, top + 0.08f, 0.05f), 0.14f, 0.15f, 12, 3);
                luz = new Vector3(0.32f, top + 0.04f, 0.05f);
            }
            else if (sensor == "poste")
            {
                float x = marco == "riel" ? -W * 0.75f : -(a + 1f);
                c.Cilindro(Mat.Acero, new Vector3(x, 0.55f, 0.75f), 0.07f, 1.1f, Eje.Y, 10);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, 0.03f, 0.75f), 0.18f, 0.06f, Eje.Y, 10);
                c.Caja(Mat.Acento, new Vector3(x, 1.2f, 0.75f), new Vector3(0.3f, 0.34f, 0.16f), 0.05f, new Vector3(-20f, 0f, 0f));
                c.Cilindro(Mat.Rojo, new Vector3(x, 1.22f, 0.85f), 0.08f, 0.07f, Eje.Z, 10);
                luz = new Vector3(x, 1.44f, 0.72f);
            }
            else if (sensor == "semaforo")
            {
                float x = marco == "riel" ? W * 1.02f : a + 0.34f;
                c.Caja(Mat.Negro, new Vector3(x, top + 0.36f, 0f), new Vector3(0.3f, 0.66f, 0.24f), 0.06f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, top, 0f), 0.06f, 0.16f, Eje.Y, 8);
                c.Cilindro(Mat.Amarillo, new Vector3(x, top + 0.5f, 0.13f), 0.09f, 0.05f, Eje.Z, 10);
                luz = new Vector3(x, top + 0.23f, 0.13f);
            }
            c.Caja(Mat.LuzRoja, luz, new Vector3(0.16f, 0.12f, 0.08f), 0.02f);
            var on = c.NuevoGrupo("LuzAbierta", luz, Mov.Muestra);
            c.En(on, () => c.Caja(Mat.LuzVerde, luz + Vector3.forward * 0.015f, new Vector3(0.17f, 0.13f, 0.08f), 0.02f));

            if (f.Si("rotulo"))
            {
                float y = top + (sensor == "domo" ? 0.45f : 0.26f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * a * 0.45f, top - 0.1f, -0.08f), new Vector3(s * a * 0.45f, y, -0.08f), 0.03f, 6));
                c.Caja(Mat.Amarillo, new Vector3(0f, y + 0.12f, -0.08f), new Vector3(W * 0.7f, 0.36f, 0.1f), 0.03f);
                c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(-W * 0.24f + i * W * 0.16f, y + 0.12f, -0.02f), new Vector3(W * 0.08f, 0.18f, 0.03f), 0.005f));
            }
            if (f.Si("rampa"))
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(0.17f, 0f), new Vector2(1.1f, 0f), new Vector2(0.17f, 0.1f) }, W);
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.17f, 0f), new Vector2(-0.17f, 0.1f), new Vector2(-1.1f, 0f) }, W);
                c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(s * (a - 0.08f), 0.07f, 0.55f), new Vector3(0.14f, 0.05f, 0.8f), 0.01f, new Vector3(6f, 0f, 0f)));
            }

            float lat = marco == "riel" ? 0.2f : 0.6f, cx = marco == "riel" ? W * 1.02f : a + lat * 0.5f;
            c.Simetrico(s => c.Colision(new Vector3(s * cx, H * 0.5f, 0f), new Vector3(lat, H, 0.5f)));
            c.Colision(new Vector3(0f, H * 0.5f, 0f), new Vector3(W, H, 0.2f));
        }

        static void Fuelle(ConstructorDePieza c, Grupo g, string panel, Vector2 a, Vector2 b, float H)
        {
            // a y b son puntos (x, z) de los dos cantos verticales de la hoja
            var d = b - a; float largo = d.magnitude; var m = (a + b) * 0.5f;
            float ang = -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            if (d.x < 0f) ang += 180f;
            c.En(g, () =>
            {
                var giro = new Vector3(0f, ang, 0f);
                var q = Quaternion.Euler(0f, ang, 0f);
                var o = new Vector3(m.x, 0f, m.y);
                System.Action<Mat, float, float, float, float, float> caja = (mat, x, y, w, h, prof) => c.Caja(mat, o + q * new Vector3(x, y, 0f), new Vector3(w, h, prof), 0.012f, giro);
                if (panel == "vidrio")
                {
                    caja(Mat.Acento, 0f, H * 0.2f, largo - 0.02f, H * 0.4f, 0.09f);
                    caja(Mat.Vidrio, 0f, H * 0.65f, largo - 0.14f, H * 0.52f, 0.05f);
                    caja(Mat.Acento, 0f, H - 0.06f, largo - 0.02f, 0.1f, 0.09f);
                    caja(Mat.Acento, -largo * 0.5f + 0.05f, H * 0.65f, 0.08f, H * 0.6f, 0.09f);
                    caja(Mat.Acento, largo * 0.5f - 0.05f, H * 0.65f, 0.08f, H * 0.6f, 0.09f);
                }
                else
                {
                    caja(Mat.Acento, 0f, H * 0.5f, largo - 0.02f, H - 0.04f, 0.09f);
                    for (int i = 0; i < 4; i++) caja(Mat.MetalOscuro, 0f, H * (0.14f + 0.24f * i), largo * 0.8f, 0.1f, 0.12f);
                }
            });
        }

        static void Hoja(ConstructorDePieza c, Grupo g, string panel, float x0, float x1, float H, float z, float tirador)
        {
            float w = x1 - x0, mx = (x0 + x1) * 0.5f, h = H - 0.08f, my = H * 0.5f + 0.01f;
            c.En(g, () =>
            {
                if (panel == "vidrio")
                {
                    c.Caja(Mat.Acento, new Vector3(mx, 0.3f, z), new Vector3(w, 0.5f, 0.09f), 0.025f);
                    c.Caja(Mat.Acento, new Vector3(mx, H - 0.12f, z), new Vector3(w, 0.18f, 0.09f), 0.025f);
                    c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(mx + s * (w * 0.5f - 0.05f), my, z), new Vector3(0.1f, h, 0.09f), 0.02f));
                    c.Caja(Mat.Vidrio, new Vector3(mx, (0.55f + H - 0.21f) * 0.5f, z), new Vector3(w - 0.18f, H - 0.76f, 0.04f));
                }
                else if (panel == "rejilla")
                {
                    c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(mx + s * (w * 0.5f - 0.04f), my, z), new Vector3(0.08f, h, 0.08f), 0.018f));
                    foreach (var y in new[] { 0.1f, H * 0.5f, H - 0.08f }) c.Caja(Mat.Acento, new Vector3(mx, y, z), new Vector3(w, 0.1f, 0.08f), 0.018f);
                    int n = Mathf.Max(2, (int)(w / 0.2f));
                    for (int i = 1; i < n; i++) c.Barra(Mat.Acero, new Vector3(x0 + w * i / n, 0.1f, z), new Vector3(x0 + w * i / n, H - 0.08f, z), 0.022f, 6);
                }
                else if (panel == "lamas")
                {
                    int n = 9;
                    for (int i = 0; i < n; i++) c.Caja(i % 2 == 0 ? Mat.Acento : Mat.Acero, new Vector3(mx, 0.05f + h * (i + 0.5f) / n, z), new Vector3(w - 0.01f, h / n - 0.02f, i % 2 == 0 ? 0.12f : 0.07f), 0.03f);
                }
                else
                {
                    c.Caja(Mat.Acento, new Vector3(mx, my, z), new Vector3(w, h, 0.1f), 0.03f);
                    if (panel == "ojo")
                    {
                        float r = Mathf.Min(0.3f, w * 0.34f);
                        c.Anillo(Mat.Acero, new Vector3(mx, H * 0.67f, z + 0.055f), r, 0.09f, Eje.Z, 18, 5);
                        c.Cilindro(Mat.Vidrio, new Vector3(mx, H * 0.67f, z + 0.045f), r, 0.03f, Eje.Z, 18);
                        c.Caja(Mat.MetalOscuro, new Vector3(mx, H * 0.2f, z + 0.05f), new Vector3(w * 0.8f, H * 0.22f, 0.04f), 0.015f);
                    }
                    else
                    {
                        c.Caja(Mat.MetalOscuro, new Vector3(mx, H * 0.3f, z + 0.052f), new Vector3(w * 0.75f, H * 0.34f, 0.025f), 0.008f);
                        c.Caja(Mat.Amarillo, new Vector3(mx, H * 0.56f, z + 0.055f), new Vector3(w * 0.96f, 0.12f, 0.025f), 0.006f);
                    }
                }
                float xt = tirador > 0f ? x1 - 0.13f : x0 + 0.13f;
                c.Barra(Mat.MetalOscuro, new Vector3(xt, 0.95f, z + 0.11f), new Vector3(xt, 1.35f, z + 0.11f), 0.025f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(xt, 1.15f, z + 0.07f), new Vector3(0.05f, 0.08f, 0.08f), 0.01f);
            });
        }
    }
}
