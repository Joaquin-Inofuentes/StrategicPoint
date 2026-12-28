using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Tableros electricos. E: montaje(pared|postes|piso|doble|carro), tapa(simple|doble|abajo|reja|sin), contenido(fusibles|llaves|bobinas|medidores),
    // conductos(arriba|abajo|lados|arco|ninguno), remate(techo|luz|sirena|aisladores|chimenea|ninguno), palanca(0|1), semiabierta(0|1).
    [FamiliaMil("paneles_electricos", "mecanismos")]
    public sealed class Familia_PanelesElectricos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string montaje = f.Texto("montaje", "pared"), tapa = f.Texto("tapa", "simple"), cont = f.Texto("contenido", "fusibles");
            string cond = f.Texto("conductos", "arriba"), remate = f.Texto("remate", "ninguno");
            float W = f.Num("ancho", 0.7f), H = f.Num("alto", 0.9f), F = 0.22f;
            float yc = montaje == "piso" ? H * 0.5f + 0.16f : montaje == "carro" ? H * 0.5f + 0.34f : 0.82f + H * 0.5f;
            float a = W * 0.5f, y0 = yc - H * 0.5f, y1 = yc + H * 0.5f;
            float total = montaje == "doble" ? W * 1.7f : W;

            // ---- soporte
            if (montaje == "pared")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, (y1 + 0.35f) * 0.5f, -F * 0.5f - 0.08f), new Vector3(W + 0.5f, y1 + 0.35f, 0.16f), 0.025f);
                c.Colision(new Vector3(0f, (y1 + 0.35f) * 0.5f, -F * 0.5f - 0.08f), new Vector3(W + 0.5f, y1 + 0.35f, 0.16f));
            }
            else if (montaje == "postes")
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(s * (a - 0.06f), (y1 - 0.05f) * 0.5f, -F * 0.5f - 0.03f), new Vector3(0.08f, y1 - 0.05f, 0.08f), 0.015f);
                    c.Cilindro(Mat.Hormigon, new Vector3(s * (a - 0.06f), 0.05f, -F * 0.5f - 0.03f), 0.13f, 0.1f, Eje.Y, 8);
                });
            else if (montaje == "piso" || montaje == "doble")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.06f, 0f), new Vector3(total + 0.2f, 0.12f, F + 0.24f), 0.03f);
                if (montaje == "doble") c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.8f, y0 * 0.5f, 0f), new Vector3(W * 0.55f, y0, F * 0.8f), 0.02f));
            }
            else
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 - 0.05f, 0f), new Vector3(W + 0.14f, 0.08f, F + 0.2f), 0.02f);
                c.Simetrico(s =>
                {
                    c.Rueda(s < 0 ? "RuedaIzq" : "RuedaDer", new Vector3(s * (a + 0.12f), 0.19f, 0f), 0.19f, 0.1f, Mat.Goma, Mat.Amarillo, 8);
                    c.Barra(Mat.Acero, new Vector3(s * a * 0.6f, y0 - 0.05f, 0f), new Vector3(s * (a + 0.12f), 0.19f, 0f), 0.03f, 6);
                    c.Barra(Mat.Acero, new Vector3(s * a * 0.8f, y0, -F * 0.5f), new Vector3(s * a * 0.8f, y1 + 0.1f, -F * 0.5f - 0.1f), 0.025f, 6);
                });
                c.Barra(Mat.Goma, new Vector3(-a * 0.8f, y1 + 0.1f, -F * 0.5f - 0.1f), new Vector3(a * 0.8f, y1 + 0.1f, -F * 0.5f - 0.1f), 0.035f, 8);
                c.Barra(Mat.Acero, new Vector3(0f, y0 - 0.08f, 0.14f), new Vector3(0f, 0.02f, 0.3f), 0.03f, 6);
            }

            // ---- gabinetes
            int cajas = montaje == "doble" ? 2 : 1;
            for (int k = 0; k < cajas; k++)
            {
                float x = cajas == 1 ? 0f : (k == 0 ? -a * 0.87f : a * 0.87f);
                float w = cajas == 1 ? W : W * 0.82f;
                float h = k == 1 ? H * 0.8f : H;
                float cy = y0 + h * 0.5f;
                Gabinete(c, x, cy, w, h, F, cajas == 2 && k == 1 ? "medidores" : cont, cajas == 2);
                Tapa(c, tapa, x, cy, w, h, F, k, f.Si("semiabierta"));
            }

            // ---- conductos
            float tx = montaje == "doble" ? a * 1.65f : a;
            if (cond == "arriba")
                c.Repetir(3, i => { float x = (i - 1) * W * 0.26f; c.Cilindro(Mat.Acero, new Vector3(x, y1 + 0.24f, -0.03f), 0.04f, 0.5f, Eje.Y, 6); c.Cilindro(Mat.MetalOscuro, new Vector3(x, y1 + 0.02f, -0.03f), 0.058f, 0.07f, Eje.Y, 6); });
            else if (cond == "abajo")
                c.Repetir(3, i => { float x = (i - 1) * W * 0.26f; c.Cable(i == 1 ? Mat.Amarillo : Mat.Negro, 0.032f, 5, new Vector3(x, y0 + 0.03f, -0.02f), new Vector3(x * 1.3f, y0 * 0.5f, 0.02f + i * 0.03f), new Vector3(x * 2.4f, 0.03f, 0.24f)); });
            else if (cond == "lados")
                c.Simetrico(s => c.Repetir(2, i => { float y = y0 + H * (0.25f + i * 0.4f); c.Cable(Mat.Acero, 0.04f, 5, new Vector3(s * (tx - 0.02f), y, -0.03f), new Vector3(s * (tx + 0.24f - i * 0.08f), y, -0.03f), new Vector3(s * (tx + 0.24f - i * 0.08f), 0.02f, -0.03f)); }));
            else if (cond == "arco")
                c.Repetir(2, i => { float r = 0.34f + i * 0.14f; c.Cable(i == 0 ? Mat.Naranja : Mat.Negro, 0.04f, 5, new Vector3(-a * (0.3f + i * 0.4f), y1, -0.03f), new Vector3(-a * (0.3f + i * 0.4f), y1 + r * 0.6f, -0.03f), new Vector3(0f, y1 + r, -0.03f), new Vector3(a * (0.3f + i * 0.4f), y1 + r * 0.6f, -0.03f), new Vector3(a * (0.3f + i * 0.4f), y1, -0.03f)); });

            // ---- remate
            if (remate == "techo")
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-F * 0.5f - 0.06f, y1 + 0.02f), new Vector2(F * 0.5f + 0.2f, y1 + 0.02f), new Vector2(F * 0.5f + 0.2f, y1 + 0.06f), new Vector2(-F * 0.5f - 0.06f, y1 + 0.2f) }, total + 0.18f);
            else if (remate == "luz")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(a * 0.6f, y1 + 0.05f, 0.02f), 0.085f, 0.1f, Eje.Y, 10);
                c.Cupula(Mat.LuzAmbar, new Vector3(a * 0.6f, y1 + 0.09f, 0.02f), 0.075f, 0.14f, 10, 3);
            }
            else if (remate == "sirena")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(-a * 0.55f, y1 + 0.08f, 0f), 0.03f, 0.16f, Eje.Y, 8);
                c.Cono(Mat.Rojo, new Vector3(-a * 0.55f, y1 + 0.2f, 0.08f), 0.045f, 0.16f, 0.3f, Eje.Z, 12);
                c.Esfera(Mat.MetalOscuro, new Vector3(-a * 0.55f, y1 + 0.2f, -0.08f), 0.07f, 8, 4);
            }
            else if (remate == "aisladores")
                c.Repetir(3, i =>
                {
                    float x = (i - 1) * W * 0.34f;
                    c.Cilindro(Mat.Acero, new Vector3(x, y1 + 0.16f, 0f), 0.022f, 0.34f, Eje.Y, 5);
                    for (int j = 0; j < 2; j++) c.Cono(Mat.Naranja, new Vector3(x, y1 + 0.09f + j * 0.11f, 0f), 0.095f - j * 0.015f, 0.035f, 0.07f, Eje.Y, 6);
                    c.Caja(Mat.Laton, new Vector3(x, y1 + 0.34f, 0f), new Vector3(0.06f, 0.06f, 0.06f));
                });
            else if (remate == "chimenea")
            {
                c.Caja(Mat.Gris, new Vector3(0f, y1 + 0.09f, 0f), new Vector3(W * 0.7f, 0.18f, F * 0.85f), 0.04f);
                c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3((i - 1.5f) * W * 0.14f, y1 + 0.09f, F * 0.43f), new Vector3(W * 0.07f, 0.11f, 0.015f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y1 + 0.21f, 0f), new Vector3(W * 0.8f, 0.06f, F), 0.02f);
            }

            if (f.Si("palanca"))
            {
                var eje = new Vector3(tx + 0.07f, yc, 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(tx + 0.035f, yc, 0.04f), new Vector3(0.09f, 0.22f, 0.14f), 0.02f);
                var g = c.NuevoGrupo("Palanca", eje, Mov.Rota, Vector3.right, 100f);
                c.En(g, () =>
                {
                    var punta = eje + new Vector3(0.05f, 0.28f, 0.14f);
                    c.Barra(Mat.Acero, eje, eje + new Vector3(0.05f, 0f, 0f), 0.04f, 8);
                    c.Barra(Mat.Acero, eje + new Vector3(0.05f, 0f, 0f), punta, 0.028f, 6);
                    c.Esfera(Mat.Rojo, punta, 0.06f, 6, 4);
                });
            }

            // ---- piloto de estado
            var p = new Vector3(total * 0.5f - 0.1f, y0 - 0.055f, F * 0.5f - 0.04f);
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.01f, -0.01f), new Vector3(0.11f, 0.09f, 0.06f), 0.015f);
            c.Esfera(Mat.LuzRoja, p + new Vector3(0f, 0f, 0.025f), 0.035f, 6, 3);
            var on = c.NuevoGrupo("Piloto", p, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, p + new Vector3(0f, 0f, 0.032f), 0.04f, 6, 3));
            if (montaje != "pared") c.Colision(new Vector3(0f, y1 * 0.5f, 0f), new Vector3(total + 0.1f, y1, F + 0.1f));
        }

        // Gabinete hueco (fondo + 4 paredes) con su contenido.
        static void Gabinete(ConstructorDePieza c, float x, float y, float w, float h, float F, string cont, bool chico)
        {
            c.Caja(Mat.Gris, new Vector3(x, y, -F * 0.5f + 0.025f), new Vector3(w, h, 0.05f));
            c.Simetrico(s =>
            {
                c.Caja(Mat.Acento, new Vector3(x + s * (w * 0.5f - 0.022f), y, 0f), new Vector3(0.044f, h, F), chico ? 0f : 0.012f);
                c.Caja(Mat.Acento, new Vector3(x, y + s * (h * 0.5f - 0.022f), 0f), new Vector3(w - 0.08f, 0.044f, F));
            });
            float zi = -F * 0.5f + 0.08f;
            if (cont == "fusibles")
                for (int j = 0; j < 2; j++)
                    for (int i = 0; i < 4; i++)
                    {
                        var p = new Vector3(x + (i - 1.5f) * w * 0.2f, y + (0.5f - j) * h * 0.44f, zi);
                        c.Cilindro(Mat.Blanco, p, Mathf.Min(0.05f, w * 0.08f), 0.07f, Eje.Z, 6);
                        c.Caja(Mat.Laton, p + Vector3.forward * 0.045f, new Vector3(0.035f, 0.035f, 0.02f));
                    }
            else if (cont == "llaves")
                for (int j = 0; j < 2; j++)
                {
                    float yy = y + (j == 0 ? 0.22f : -0.22f) * h;
                    c.Caja(Mat.MetalOscuro, new Vector3(x, yy, zi - 0.01f), new Vector3(w * 0.8f, h * 0.26f, 0.05f));
                    for (int i = 0; i < 5; i++) c.Caja(Mat.Negro, new Vector3(x + (i - 2) * w * 0.15f, yy + (i % 2 == 0 ? 0.02f : -0.02f), zi + 0.04f), new Vector3(w * 0.09f, h * 0.11f, 0.07f));
                }
            else if (cont == "bobinas")
                for (int i = -1; i <= 1; i += chico ? 2 : 1)
                {
                    var p = new Vector3(x + i * w * 0.27f, y, zi + 0.03f);
                    c.Cilindro(Mat.Laton, p, Mathf.Min(0.075f, w * 0.11f), h * 0.55f, Eje.Y, 8);
                    for (int j = -1; j <= 1; j++) c.Cilindro(Mat.MetalOscuro, p + Vector3.up * j * h * 0.18f, Mathf.Min(0.085f, w * 0.125f), 0.025f, Eje.Y, 6);
                    c.Barra(Mat.Rojo, p + Vector3.up * h * 0.27f, new Vector3(x, y + h * 0.4f, zi), 0.015f, 5);
                }
            else
                for (int i = 0; i < (chico ? 2 : 4); i++)
                {
                    var p = new Vector3(x + (i % 2 == 0 ? -0.22f : 0.22f) * w, y + (i < 2 ? 0.2f : -0.24f) * h, zi);
                    float r = Mathf.Min(w, h) * 0.17f;
                    c.Cilindro(Mat.MetalOscuro, p, r, 0.06f, Eje.Z, 8);
                    c.Cilindro(Mat.Blanco, p + Vector3.forward * 0.035f, r * 0.78f, 0.012f, Eje.Z, 8);
                    c.Barra(Mat.Rojo, p + Vector3.forward * 0.047f, p + new Vector3(r * 0.5f * (i % 2 == 0 ? 1f : -1f), r * 0.45f, 0.047f), 0.008f, 5);
                }
        }

        static void Tapa(ConstructorDePieza c, string tapa, float x, float y, float w, float h, float F, int k, bool semi)
        {
            if (tapa == "sin") return;
            float z = F * 0.5f + 0.015f;
            if (tapa == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    var g = c.NuevoGrupo("Tapa" + k + (s < 0 ? "Izq" : "Der"), new Vector3(x + s * w * 0.5f, y, z), Mov.Rota, Vector3.up, s * 115f);
                    int lado = s;
                    c.En(g, () => Hoja(c, x + lado * w * 0.25f, y, w * 0.5f - 0.008f, h - 0.01f, z, x + lado * 0.05f));
                }
            }
            else if (tapa == "abajo")
            {
                var g = c.NuevoGrupo("Tapa" + k, new Vector3(x, y - h * 0.5f, z), Mov.Rota, Vector3.right, 105f);
                c.En(g, () => { Hoja(c, x, y, w - 0.01f, h - 0.01f, z, x); c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(x + s * w * 0.3f, y - h * 0.5f, z + 0.015f), 0.028f, 0.14f, Eje.X, 6)); });
            }
            else
            {
                // entreabierta: la hoja en reposo ya deja ver el interior
                float ab = semi ? 58f : 0f;
                var piv = new Vector3(x - w * 0.5f, y, z);
                var q = Quaternion.Euler(0f, -ab, 0f);
                var g = c.NuevoGrupo("Tapa" + k, piv, Mov.Rota, Vector3.up, -(125f - ab));
                c.En(g, () =>
                {
                    var giro = new Vector3(0f, -ab, 0f);
                    System.Action<Mat, Vector3, Vector3, float> caja = (m, p, t, b) => c.Caja(m, piv + q * (p - piv), t, b, giro);
                    if (tapa == "reja")
                    {
                        caja(Mat.Amarillo, new Vector3(x, y + h * 0.5f - 0.03f, z), new Vector3(w, 0.05f, 0.03f), 0f);
                        caja(Mat.Amarillo, new Vector3(x, y - h * 0.5f + 0.03f, z), new Vector3(w, 0.05f, 0.03f), 0f);
                        for (int i = 0; i <= 5; i++) caja(Mat.Amarillo, new Vector3(x - w * 0.5f + 0.02f + (w - 0.04f) * i / 5f, y, z), new Vector3(0.025f, h - 0.05f, 0.025f), 0f);
                        caja(Mat.Negro, new Vector3(x, y, z + 0.022f), new Vector3(w * 0.4f, w * 0.26f, 0.015f), 0.004f);
                    }
                    else
                    {
                        caja(Mat.Acento, new Vector3(x, y, z), new Vector3(w - 0.01f, h - 0.01f, 0.035f), 0.012f);
                        caja(Mat.Amarillo, new Vector3(x, y + h * 0.18f, z + 0.022f), new Vector3(w * 0.34f, w * 0.34f, 0.012f), 0.003f);
                        caja(Mat.Negro, new Vector3(x + 0.015f, y + h * 0.18f + 0.035f, z + 0.031f), new Vector3(0.04f, w * 0.16f, 0.008f), 0f);
                        caja(Mat.Negro, new Vector3(x - 0.015f, y + h * 0.18f - 0.035f, z + 0.031f), new Vector3(0.04f, w * 0.16f, 0.008f), 0f);
                        caja(Mat.MetalOscuro, new Vector3(x + w * 0.38f, y - 0.05f, z + 0.035f), new Vector3(0.04f, 0.14f, 0.045f), 0.01f);
                    }
                });
            }
        }

        static void Hoja(ConstructorDePieza c, float x, float y, float w, float h, float z, float xm)
        {
            c.Caja(Mat.Acento, new Vector3(x, y, z), new Vector3(w, h, 0.035f), 0.012f);
            c.Caja(Mat.MetalOscuro, new Vector3(xm, y, z + 0.035f), new Vector3(0.035f, 0.14f, 0.045f), 0.01f);
            c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(x, y - h * 0.25f - i * 0.045f, z + 0.02f), new Vector3(w * 0.6f, 0.018f, 0.012f)));
        }
    }
}
