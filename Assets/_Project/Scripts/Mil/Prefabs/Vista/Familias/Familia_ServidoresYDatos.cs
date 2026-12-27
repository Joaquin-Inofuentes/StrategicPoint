using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Servidores, maletines de datos y archivos.
    // E: cuerpo(rack|torre|maletin|cintas|discos|mainframe|cubo), modulos(1..3), puerta(nada|reja|abierta),
    //    techo(nada|antena|ventiladores|bandeja|baliza), extra(nada|cables|monitor|ruedas|carrito).
    [FamiliaMil("servidores_y_datos", "objetivos")]
    public sealed class Familia_ServidoresYDatos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string cuerpo = f.Texto("cuerpo", "rack"), puerta = f.Texto("puerta", "nada"), techo = f.Texto("techo", "nada"), extra = f.Texto("extra", "nada");
            int n = f.Entero("modulos", 1);
            float y0 = extra == "ruedas" ? 0.2f : extra == "carrito" ? 0.72f : 0f;
            float w = 0.6f, h = 1f, d = 0.6f, frente = 0.3f;
            if (cuerpo == "rack")
            {
                h = 1.8f; w = n * 0.62f;
                for (int k = 0; k < n; k++)
                {
                    float x = (k - (n - 1) * 0.5f) * 0.62f;
                    c.Caja(Mat.MetalOscuro, new Vector3(x, y0 + h * 0.5f, -0.02f), new Vector3(0.58f, h, 0.56f), 0.03f);
                    c.Caja(Mat.Acento, new Vector3(x, y0 + h - 0.06f, 0.0f), new Vector3(0.6f, 0.1f, 0.62f), 0.02f);
                    for (int i = 0; i < 5; i++)
                    {
                        float y = y0 + 0.22f + i * 0.29f;
                        c.Caja(Mat.Metal, new Vector3(x, y, 0.27f), new Vector3(0.48f, 0.2f, 0.05f), 0f);
                        c.Caja(i % 2 == 0 ? Mat.LuzVerde : Mat.LuzCian, new Vector3(x - 0.14f + (i % 3) * 0.1f, y, 0.3f), new Vector3(0.07f, 0.04f, 0.02f), 0f);
                    }
                }
            }
            else if (cuerpo == "torre")
            {
                h = 1.5f; w = 0.5f + n * 0.16f;
                c.Revolucion(Mat.MetalOscuro, new Vector3(0f, y0, 0f), Eje.Y, 8, new Vector2(w * 0.7f, 0f), new Vector2(w * 0.7f, 0.12f), new Vector2(w * 0.5f, 0.16f));
                for (int i = 0; i < n + 2; i++)
                {
                    float alto = (h - 0.16f) / (n + 2), y = y0 + 0.16f + alto * (i + 0.5f);
                    c.Cilindro(Mat.Acento, new Vector3(0f, y, 0f), w * 0.5f, alto - 0.07f, Eje.Y, 8);
                    c.Cilindro(Mat.LuzCian, new Vector3(0f, y + alto * 0.5f, 0f), w * 0.36f, 0.075f, Eje.Y, 8);
                }
                c.Cupula(Mat.MetalOscuro, new Vector3(0f, y0 + h, 0f), w * 0.45f, 0.18f, 8, 3);
                h += 0.15f; frente = w * 0.5f; d = w;
            }
            else if (cuerpo == "maletin")
            {
                h = 0.2f; w = 0.7f + n * 0.1f; d = 0.45f; frente = d * 0.5f;
                if (y0 <= 0f) { c.Caja(Mat.Hormigon, new Vector3(0f, 0.04f, 0f), new Vector3(w + 0.1f, 0.08f, d + 0.1f), 0.02f); y0 = 0.08f; }
                c.Caja(Mat.Acento, new Vector3(0f, y0 + 0.09f, 0f), new Vector3(w, 0.18f, d), 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.185f, 0.03f), new Vector3(w - 0.1f, 0.02f, d - 0.16f), 0f);
                for (int i = 0; i < n * 3; i++) c.Caja(i % 3 == 0 ? Mat.LuzAmbar : Mat.Metal, new Vector3((i - (n * 3 - 1) * 0.5f) * 0.075f, y0 + 0.21f, 0.08f), new Vector3(0.055f, 0.04f, 0.09f), 0f);
                c.Cable(Mat.Metal, 0.018f, 6, new Vector3(-0.14f, y0 + 0.09f, frente), new Vector3(-0.1f, y0 + 0.09f, frente + 0.09f), new Vector3(0.1f, y0 + 0.09f, frente + 0.09f), new Vector3(0.14f, y0 + 0.09f, frente));
                var bisagra = new Vector3(0f, y0 + 0.19f, -d * 0.5f);
                var tapa = c.NuevoGrupo("Tapa", bisagra, Mov.Rota, Vector3.right, 100f);
                var ang = new Vector3(puerta == "abierta" ? -100f : -12f, 0f, 0f); var q = Quaternion.Euler(ang);
                c.En(tapa, () =>
                {
                    c.Caja(Mat.Acento, bisagra + q * new Vector3(0f, 0.035f, d * 0.5f), new Vector3(w, 0.07f, d), 0.025f, ang);
                    c.Caja(Mat.LuzCian, bisagra + q * new Vector3(0f, -0.006f, d * 0.5f), new Vector3(w - 0.14f, 0.012f, d - 0.12f), 0f, ang);
                });
                h = puerta == "abierta" ? 0.65f : 0.3f;
            }
            else if (cuerpo == "cintas")
            {
                h = 1.6f; w = 0.4f + n * 0.4f; d = 0.5f; frente = 0.25f;
                c.Caja(Mat.Blanco, new Vector3(0f, y0 + h * 0.5f, 0f), new Vector3(w, h, d), 0.05f);
                c.Caja(Mat.Acento, new Vector3(0f, y0 + 0.4f, 0.255f), new Vector3(w - 0.12f, 0.6f, 0.02f), 0.005f);
                for (int k = 0; k < n; k++)
                {
                    float x = (k - (n - 1) * 0.5f) * 0.4f;
                    var p = new Vector3(x, y0 + 1.22f, 0.29f);
                    var g = c.NuevoGrupo("Carrete" + k, p, Mov.Giro, Vector3.forward, 0.5f);
                    c.En(g, () =>
                    {
                        c.Cilindro(Mat.MetalOscuro, p, 0.19f, 0.07f, Eje.Z, 14);
                        for (int i = 0; i < 3; i++) c.Caja(Mat.Acero, p + Vector3.forward * 0.04f, new Vector3(0.32f, 0.045f, 0.02f), 0f, new Vector3(0f, 0f, i * 60f));
                    });
                    c.Caja(Mat.MetalOscuro, new Vector3(x, y0 + 0.9f, 0.26f), new Vector3(0.24f, 0.09f, 0.03f), 0f);
                }
            }
            else if (cuerpo == "discos")
            {
                h = 0.25f + n * 0.36f; w = 0.9f; d = 0.9f; frente = 0.45f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y0 + 0.1f, 0f), 0.48f, 0.2f, Eje.Y, 14);
                c.Cilindro(Mat.Metal, new Vector3(0f, y0 + h * 0.5f, 0f), 0.09f, h, Eje.Y, 8);
                for (int i = 0; i < n * 2; i++)
                {
                    float y = y0 + 0.3f + i * 0.18f;
                    c.Cilindro(i % 2 == 0 ? Mat.Acero : Mat.Acento, new Vector3(0f, y, 0f), 0.42f, 0.09f, Eje.Y, 16);
                }
                for (int i = 0; i < 3; i++) { var p = Quaternion.Euler(0f, i * 120f + 60f, 0f) * Vector3.forward * 0.47f; c.Barra(Mat.MetalOscuro, p + Vector3.up * (y0 + 0.15f), p + Vector3.up * (y0 + h), 0.035f, 6); }
                c.Cupula(Mat.LuzCian, new Vector3(0f, y0 + h, 0f), 0.14f, 0.12f, 10, 3);
            }
            else if (cuerpo == "mainframe")
            {
                h = 1.25f; w = 1f + n * 0.4f; d = 0.7f; frente = 0.35f;
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.08f, 0f), new Vector3(w - 0.1f, 0.16f, d - 0.1f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, y0 + 0.5f, 0f), new Vector3(w, 0.72f, d), 0.05f);
                c.Perfil(Mat.Gris, new[] { new Vector2(-0.35f, y0 + 0.86f), new Vector2(0.35f, y0 + 0.86f), new Vector2(0.14f, y0 + 1.25f), new Vector2(-0.35f, y0 + 1.25f) }, w, 0f, 0.96f);
                for (int i = 0; i < n * 3 + 2; i++)
                {
                    float x = (i - (n * 3 + 1) * 0.5f) * 0.12f;
                    c.Caja(i % 3 == 0 ? Mat.LuzRoja : Mat.LuzVerde, new Vector3(x, y0 + 1.07f, 0.245f), new Vector3(0.065f, 0.065f, 0.04f), 0f, new Vector3(-28f, 0f, 0f));
                    c.Caja(Mat.MetalOscuro, new Vector3(x, y0 + 0.5f, 0.355f), new Vector3(0.05f, 0.48f, 0.02f), 0f);
                }
            }
            else
            {
                h = 0.9f + n * 0.1f; w = h; d = h; frente = h * 0.5f;
                var o = new Vector3(0f, y0 + h * 0.5f, 0f);
                c.Caja(Mat.LuzCian, o, Vector3.one * h * 0.62f, 0f);
                for (int a = 0; a < 3; a++)
                    c.Simetrico(s => c.Simetrico(t =>
                    {
                        var p = Vector3.zero; p[(a + 1) % 3] = s * h * 0.42f; p[(a + 2) % 3] = t * h * 0.42f;
                        var tam = Vector3.one * h * 0.16f; tam[a] = h;
                        c.Caja(Mat.MetalOscuro, o + p, tam, h * 0.03f);
                    }));
                for (int i = 0; i < n + 1; i++) c.Caja(Mat.Acento, o + Vector3.up * ((i - n * 0.5f) * h * 0.2f), new Vector3(h * 0.72f, h * 0.06f, h * 0.72f), 0f);
            }
            float top = y0 + h;
            if (puerta == "reja")
            {
                var bis = new Vector3(-w * 0.5f, y0 + h * 0.5f, frente + 0.06f);
                var g = c.NuevoGrupo("Puerta", bis, Mov.Rota, Vector3.up, -105f);
                c.En(g, () =>
                {
                    c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(0f, y0 + h * 0.5f + s * (h * 0.5f - 0.05f), bis.z), new Vector3(w, 0.06f, 0.04f), 0.01f));
                    int barras = Mathf.RoundToInt(w / 0.14f) + 1;
                    for (int i = 0; i < barras; i++) c.Caja(Mat.Acero, new Vector3(-w * 0.5f + 0.02f + i * (w - 0.04f) / (barras - 1), y0 + h * 0.5f, bis.z), new Vector3(0.03f, h - 0.1f, 0.03f), 0f);
                    c.Caja(Mat.Amarillo, new Vector3(w * 0.3f, y0 + h * 0.55f, bis.z + 0.04f), new Vector3(0.09f, 0.16f, 0.05f), 0.015f);
                });
            }
            else if (puerta == "abierta" && cuerpo != "maletin")
            {
                var ang = new Vector3(0f, -110f, 0f); var q = Quaternion.Euler(ang);
                var bis = new Vector3(-w * 0.5f, y0 + h * 0.5f, frente);
                var g = c.NuevoGrupo("Puerta", bis, Mov.Rota, Vector3.up, 110f);
                c.En(g, () =>
                {
                    c.Caja(Mat.Metal, bis + q * new Vector3(w * 0.5f, 0f, 0.03f), new Vector3(w, h * 0.96f, 0.05f), 0.015f, ang);
                    c.Caja(Mat.Vidrio, bis + q * new Vector3(w * 0.5f, h * 0.1f, 0.065f), new Vector3(w * 0.7f, h * 0.55f, 0.02f), 0f, ang);
                });
            }
            if (techo == "antena")
            {
                c.Barra(Mat.Acero, new Vector3(w * 0.3f, top - 0.05f, -0.1f), new Vector3(w * 0.3f, top + 0.7f, -0.1f), 0.025f, 6);
                c.Esfera(Mat.LuzRoja, new Vector3(w * 0.3f, top + 0.72f, -0.1f), 0.055f, 8, 4);
                c.Revolucion(Mat.Blanco, new Vector3(-w * 0.2f, top + 0.22f, 0f), new Vector3(0f, 0.5f, 1f), 12, new Vector2(0.02f, -0.04f), new Vector2(0.26f, 0.08f), new Vector2(0.24f, 0.1f), new Vector2(0f, 0f));
                c.Barra(Mat.Metal, new Vector3(-w * 0.2f, top - 0.05f, 0f), new Vector3(-w * 0.2f, top + 0.2f, 0f), 0.035f, 6);
            }
            else if (techo == "ventiladores")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * w * 0.25f, top + 0.07f, 0f);
                    c.Tubo(Mat.Metal, p, Mathf.Min(0.22f, w * 0.23f), Mathf.Min(0.17f, w * 0.18f), 0.14f, Eje.Y, 12);
                    var g = c.NuevoGrupo(s < 0 ? "VentiladorI" : "VentiladorD", p, Mov.Giro, Vector3.up, 2f);
                    c.En(g, () => { for (int i = 0; i < 3; i++) c.Caja(Mat.Negro, p + Vector3.up * 0.05f, new Vector3(Mathf.Min(0.36f, w * 0.4f), 0.04f, 0.06f), 0f, new Vector3(0f, i * 60f, 0f)); });
                });
            else if (techo == "bandeja")
            {
                c.Simetrico(s => { c.Barra(Mat.Metal, new Vector3(s * w * 0.4f, top - 0.05f, 0f), new Vector3(s * w * 0.4f, top + 0.28f, 0f), 0.03f, 6); c.Caja(Mat.Amarillo, new Vector3(s * w * 0.55f, top + 0.3f, 0f), new Vector3(0.05f, 0.14f, 0.5f), 0f); });
                c.Caja(Mat.Amarillo, new Vector3(0f, top + 0.25f, 0f), new Vector3(w * 1.1f, 0.04f, 0.5f), 0f);
                for (int i = 0; i < 3; i++) c.Barra(Mat.Negro, new Vector3(-w * 0.55f, top + 0.31f, -0.16f + i * 0.16f), new Vector3(w * 0.55f, top + 0.31f, -0.16f + i * 0.16f), 0.045f, 6);
            }
            else if (techo == "baliza")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, top + 0.04f, 0f), 0.13f, 0.1f, Eje.Y, 10);
                c.Cupula(Mat.LuzRoja, new Vector3(0f, top + 0.09f, 0f), 0.11f, 0.2f, 10, 3);
            }
            if (extra == "cables")
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Negro, 0.035f, 6, new Vector3(s * w * 0.4f, y0 + h * 0.6f, -d * 0.4f), new Vector3(s * (w * 0.5f + 0.25f), y0 + h * 0.3f, -d * 0.3f), new Vector3(s * (w * 0.5f + 0.35f), 0.04f, 0f), new Vector3(s * (w * 0.5f + 0.55f), 0.04f, d * 0.6f));
                    c.Caja(Mat.Amarillo, new Vector3(s * (w * 0.5f + 0.56f), 0.07f, d * 0.65f), new Vector3(0.18f, 0.14f, 0.24f), 0.03f);
                });
            else if (extra == "monitor")
            {
                float x = w * 0.5f + 0.42f;
                c.Caja(Mat.MetalOscuro, new Vector3(x, 0.03f, 0.1f), new Vector3(0.45f, 0.06f, 0.4f), 0.02f);
                c.Barra(Mat.Metal, new Vector3(x, 0f, 0.1f), new Vector3(x, 1.05f, 0.1f), 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(x, 1.2f, 0.12f), new Vector3(0.55f, 0.4f, 0.07f), 0.02f, new Vector3(-8f, -12f, 0f));
                c.Caja(Mat.LuzCian, new Vector3(x, 1.2f, 0.165f), new Vector3(0.47f, 0.32f, 0.012f), 0f, new Vector3(-8f, -12f, 0f));
                c.Cable(Mat.Negro, 0.02f, 5, new Vector3(x, 0.6f, 0.06f), new Vector3(w * 0.5f, 0.45f, -0.05f));
            }
            else if (extra == "ruedas")
            {
                c.Caja(Mat.Metal, new Vector3(0f, y0 - 0.02f, 0f), new Vector3(w + 0.1f, 0.06f, d), 0.01f);
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var p = new Vector3(s * (w * 0.45f), 0.08f, t * d * 0.38f);
                    c.Cilindro(Mat.Goma, p, 0.08f, 0.06f, Eje.X, 10);
                    c.Barra(Mat.MetalOscuro, p, p + Vector3.up * 0.1f, 0.025f, 6);
                }));
                c.Cable(Mat.Amarillo, 0.025f, 6, new Vector3(w * 0.5f, y0, -d * 0.45f), new Vector3(w * 0.5f + 0.2f, y0 + 0.8f, -d * 0.45f), new Vector3(w * 0.5f + 0.2f, y0 + 0.8f, d * 0.45f), new Vector3(w * 0.5f, y0, d * 0.45f));
            }
            else if (extra == "carrito")
            {
                float an = w + 0.2f, pr = d + 0.15f;
                c.Caja(Mat.Metal, new Vector3(0f, y0 - 0.03f, 0f), new Vector3(an, 0.06f, pr), 0.015f);
                c.Caja(Mat.Metal, new Vector3(0f, 0.26f, 0f), new Vector3(an - 0.1f, 0.04f, pr - 0.1f), 0.01f);
                c.Simetrico(s => c.Simetrico(t =>
                {
                    var p = new Vector3(s * (an * 0.5f - 0.05f), 0.07f, t * (pr * 0.5f - 0.05f));
                    c.Barra(Mat.MetalOscuro, p, new Vector3(p.x, y0 - 0.03f, p.z), 0.025f, 6);
                    c.Cilindro(Mat.Goma, p, 0.07f, 0.05f, Eje.X, 10);
                }));
            }
        }
    }
}
