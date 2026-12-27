using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Barreras y controles de paso. E: tipo(brazo|doble|pilonas|cuna|corredizo|batiente|cadena|portico),
    // caseta(0|1), luz(semaforo|baliza|ninguna), faldon(reja|flecos|disco|ninguno), pinchos(0|1), pilones(1..6).
    [FamiliaMil("barreras_vehiculares", "mecanismos")]
    public sealed class Familia_BarrerasVehiculares : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "brazo"), luz = f.Texto("luz", "baliza"), faldon = f.Texto("faldon", "ninguno");
            float L = f.Num("ancho", 4f), a = L * 0.5f;
            float xLuz = a + 0.25f, yLuz = 1.2f;

            if (tipo == "brazo" || tipo == "doble" || tipo == "portico")
            {
                int s0 = -1, s1 = tipo == "doble" ? 1 : -1;
                for (int s = s0; s <= s1; s += 2)
                {
                    float largo = tipo == "doble" ? a - 0.06f : L;
                    Brazo(c, s, a, largo, faldon, tipo == "doble" ? "Brazo" + (s + 1) / 2 : "Brazo");
                }
                if (tipo != "doble")
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(a, 0.45f, -0.02f), 0.08f, 0.9f, Eje.Y, 10);
                    c.Caja(Mat.MetalOscuro, new Vector3(a, 0.03f, -0.02f), new Vector3(0.4f, 0.06f, 0.4f), 0.015f);
                    c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(a, 0.98f, s * 0.11f), new Vector3(0.14f, 0.2f, 0.05f), 0.012f));
                }
                xLuz = -a - 0.02f; yLuz = 1.42f;
                if (tipo == "portico")
                {
                    float h = 3.4f;
                    c.Simetrico(s =>
                    {
                        c.Caja(Mat.Gris, new Vector3(s * (a + 0.75f), h * 0.5f, 0f), new Vector3(0.34f, h, 0.34f), 0.06f);
                        c.Caja(Mat.Hormigon, new Vector3(s * (a + 0.75f), 0.15f, 0f), new Vector3(0.7f, 0.3f, 0.9f), 0.07f);
                    });
                    c.Caja(Mat.Gris, new Vector3(0f, h + 0.12f, 0f), new Vector3(L + 2f, 0.3f, 0.4f), 0.07f);
                    c.Caja(Mat.Amarillo, new Vector3(0f, h - 0.35f, 0.04f), new Vector3(L * 0.72f, 0.5f, 0.1f), 0.03f);
                    c.Repetir(6, i => c.Caja(Mat.Negro, new Vector3(-L * 0.3f + i * L * 0.12f, h - 0.35f, 0.1f), new Vector3(0.14f, 0.42f, 0.02f), 0.003f, new Vector3(0f, 0f, -30f)));
                    xLuz = 0f; yLuz = h + 0.55f;
                }
            }
            else if (tipo == "pilonas")
            {
                int n = Mathf.Clamp(f.Entero("pilones", 4), 2, 7);
                float paso = L / (n - 1);
                var g = c.NuevoGrupo("Pilonas", Vector3.zero, Mov.Desliza, Vector3.down, 0.72f);
                for (int i = 0; i < n; i++)
                {
                    float x = -a + i * paso;
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x, 0.05f, 0f), 0.3f, 0.1f, Eje.Y, 14);
                    c.Anillo(Mat.Amarillo, new Vector3(x, 0.11f, 0f), 0.24f, 0.05f, Eje.Y, 14, 4);
                    c.En(g, () =>
                    {
                        c.Revolucion(Mat.Acento, new Vector3(x, 0f, 0f), Eje.Y, 14, new Vector2(0.18f, 0.08f), new Vector2(0.18f, 0.85f), new Vector2(0.13f, 0.94f), new Vector2(0f, 0.96f));
                        c.Cilindro(Mat.Blanco, new Vector3(x, 0.72f, 0f), 0.188f, 0.1f, Eje.Y, 14);
                    });
                }
                xLuz = a + 0.75f; yLuz = 1.25f;
                Poste(c, xLuz, yLuz - 0.06f);
            }
            else if (tipo == "cuna")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.06f, 0f), new Vector3(L + 0.3f, 0.12f, 1.5f), 0.04f);
                var g = c.NuevoGrupo("Rampa", new Vector3(0f, 0.12f, -0.6f), Mov.Rota, Vector3.right, -30f);
                c.En(g, () =>
                {
                    c.Perfil(Mat.Acento, new[] { new Vector2(-0.6f, 0.12f), new Vector2(0.6f, 0.12f), new Vector2(0.6f, 0.26f), new Vector2(0.42f, 0.6f), new Vector2(0.25f, 0.6f) }, L);
                    int n = Mathf.Max(3, (int)(L / 0.55f));
                    for (int i = 0; i < n; i++) c.Caja(Mat.Negro, new Vector3(-a + L * (i + 0.5f) / n, 0.405f, -0.17f), new Vector3(L / n * 0.45f, 0.02f, 0.93f), 0.004f, new Vector3(-29.5f, 0f, 0f));
                });
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Amarillo, new Vector3(s * (a + 0.35f), 0.3f, 0f), new Vector3(0.36f, 0.6f, 1.3f), 0.09f);
                    c.Barra(Mat.Acero, new Vector3(s * (a + 0.12f), 0.3f, -0.1f), new Vector3(s * (a + 0.12f), 0.45f, 0.35f), 0.04f, 6);
                });
                xLuz = a + 0.35f; yLuz = 1.35f;
                Poste(c, xLuz, yLuz - 0.06f);
            }
            else if (tipo == "corredizo")
            {
                var g = c.NuevoGrupo("Porton", Vector3.zero, Mov.Desliza, Vector3.right, L - 0.2f);
                c.En(g, () =>
                {
                    foreach (var y in new[] { 0.28f, 1.1f, 1.95f }) c.Caja(Mat.Acento, new Vector3(0f, y, 0f), new Vector3(L, 0.12f, 0.1f), 0.025f);
                    int n = (int)(L / 0.28f);
                    for (int i = 0; i <= n; i++)
                    {
                        float x = -a + 0.04f + (L - 0.08f) * i / n;
                        c.Barra(Mat.Acento, new Vector3(x, 0.25f, 0f), new Vector3(x, 2.1f, 0f), 0.028f, 6);
                        c.Cono(Mat.Acero, new Vector3(x, 2.18f, 0f), 0.04f, 0.002f, 0.18f, Eje.Y, 6);
                    }
                    c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * a * 0.7f, 0.13f, 0f), 0.11f, 0.12f, Eje.Z, 10));
                });
                c.Caja(Mat.Acero, new Vector3(a * 0.9f, 0.015f, 0f), new Vector3(L * 2f, 0.03f, 0.08f), 0.006f);
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * (a + 0.24f), 1.1f, -0.24f), new Vector3(0.36f, 2.2f, 0.36f), 0.07f));
                xLuz = -a - 0.24f; yLuz = 2.36f;
            }
            else if (tipo == "batiente")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    int lado = s;
                    var g = c.NuevoGrupo(s < 0 ? "HojaIzq" : "HojaDer", new Vector3(s * a, 0f, 0f), Mov.Rota, Vector3.up, s * 95f);
                    c.En(g, () =>
                    {
                        float x0 = lado * a, x1 = lado * 0.04f;
                        c.Barra(Mat.Acento, new Vector3(x0, 0.35f, 0f), new Vector3(x1, 0.35f, 0f), 0.065f, 8);
                        c.Barra(Mat.Acento, new Vector3(x0, 1.25f, 0f), new Vector3(x1, 1.25f, 0f), 0.065f, 8);
                        c.Barra(Mat.Acento, new Vector3(x1, 0.3f, 0f), new Vector3(x1, 1.3f, 0f), 0.065f, 8);
                        c.Barra(Mat.Acento, new Vector3(x0, 0.35f, 0f), new Vector3(x1, 1.25f, 0f), 0.05f, 8);
                        c.Barra(Mat.Acento, new Vector3(x0, 1.25f, 0f), new Vector3(x1, 0.35f, 0f), 0.05f, 8);
                        c.Caja(Mat.Blanco, new Vector3((x0 + x1) * 0.5f, 0.8f, 0.07f), new Vector3(a * 0.34f, a * 0.34f, 0.04f), 0.01f, new Vector3(0f, 0f, 45f));
                    });
                    c.Cilindro(Mat.MetalOscuro, new Vector3(s * (a + 0.08f), 0.8f, 0f), 0.13f, 1.6f, Eje.Y, 10);
                    c.Cupula(Mat.Acero, new Vector3(s * (a + 0.08f), 1.6f, 0f), 0.15f, 0.12f, 10, 3);
                    c.Caja(Mat.Hormigon, new Vector3(s * (a + 0.08f), 0.08f, 0f), new Vector3(0.55f, 0.16f, 0.55f), 0.05f);
                }
                xLuz = -a - 0.08f; yLuz = 1.82f;
            }
            else   // cadena
            {
                c.Simetrico(s =>
                {
                    c.Cilindro(Mat.Acento, new Vector3(s * a, 0.55f, 0f), 0.11f, 1.1f, Eje.Y, 10);
                    c.Cupula(Mat.Negro, new Vector3(s * a, 1.1f, 0f), 0.13f, 0.11f, 10, 3);
                    c.Cono(Mat.Hormigon, new Vector3(s * a, 0.11f, 0f), 0.34f, 0.2f, 0.22f, Eje.Y, 12);
                });
                var g = c.NuevoGrupo("Cadena", new Vector3(-a, 0.95f, 0f), Mov.Oculta);
                var suelta = c.NuevoGrupo("CadenaSuelta", new Vector3(-a, 0.95f, 0f), Mov.Muestra);
                c.En(suelta, () =>
                {
                    // suelta: cuelga del poste izquierdo y queda tendida en el piso
                    c.Cable(Mat.Acero, 0.035f, 5, new Vector3(-a + 0.1f, 0.97f, 0f), new Vector3(-a + 0.35f, 0.04f, 0.1f), new Vector3(0f, 0.04f, 0.3f), new Vector3(a - 0.4f, 0.04f, 0.15f));
                    c.Caja(Mat.Rojo, new Vector3(0f, 0.08f, 0.3f), new Vector3(0.7f, 0.06f, 0.34f), 0.02f);
                });
                c.En(g, () =>
                {
                    int n = Mathf.Min(24, (int)(L / 0.17f));
                    for (int i = 0; i < n; i++)
                    {
                        float t = (i + 0.5f) / n, x = -a + L * t, y = 0.97f - 0.32f * 4f * t * (1f - t);
                        float pend = Mathf.Atan(-0.32f * 4f * (1f - 2f * t) / L) * Mathf.Rad2Deg;
                        c.Caja(i % 2 == 0 ? Mat.Acero : Mat.MetalOscuro, new Vector3(x, y, 0f), new Vector3(L / n * 1.25f, i % 2 == 0 ? 0.1f : 0.04f, i % 2 == 0 ? 0.04f : 0.1f), 0.012f, new Vector3(0f, 0f, pend));
                    }
                    c.Caja(Mat.Rojo, new Vector3(0f, 0.45f, 0f), new Vector3(0.7f, 0.34f, 0.06f), 0.02f);
                    c.Caja(Mat.Blanco, new Vector3(0f, 0.45f, 0.035f), new Vector3(0.52f, 0.09f, 0.02f), 0.004f);
                });
                xLuz = a; yLuz = 1.3f;
            }

            // ---- luz de estado
            var p = new Vector3(xLuz, yLuz, 0f);
            if (luz == "semaforo")
            {
                c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.3f, 0.045f, 0.6f, Eje.Y, 8);
                c.Caja(Mat.Negro, p + Vector3.up * 0.85f, new Vector3(0.34f, 0.7f, 0.26f), 0.07f);
                c.Cilindro(Mat.LuzRoja, p + new Vector3(0f, 1.02f, 0.14f), 0.1f, 0.04f, Eje.Z, 10);
                c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.72f, 0.14f), 0.1f, 0.04f, Eje.Z, 10);
                var on = c.NuevoGrupo("LuzAbierta", p, Mov.Muestra);
                c.En(on, () => c.Cilindro(Mat.LuzVerde, p + new Vector3(0f, 0.72f, 0.16f), 0.105f, 0.04f, Eje.Z, 10));
            }
            else if (luz == "baliza")
            {
                c.Cilindro(Mat.MetalOscuro, p, 0.11f, 0.12f, Eje.Y, 10);
                c.Cupula(Mat.LuzAmbar, p + Vector3.up * 0.05f, 0.1f, 0.18f, 10, 3);
                var on = c.NuevoGrupo("LuzAbierta", p, Mov.Muestra);
                c.En(on, () => c.Cupula(Mat.LuzVerde, p + Vector3.up * 0.052f, 0.104f, 0.185f, 10, 3));
            }

            if (f.Si("caseta"))
            {
                float x = -a - (tipo == "portico" ? 2.2f : 1.45f);
                c.Caja(Mat.Hormigon, new Vector3(x, 0.08f, 0f), new Vector3(1.6f, 0.16f, 1.6f), 0.04f);
                c.Caja(Mat.Arena, new Vector3(x, 0.65f, 0f), new Vector3(1.3f, 1f, 1.3f), 0.07f);
                c.Caja(Mat.Vidrio, new Vector3(x, 1.55f, 0f), new Vector3(1.2f, 0.8f, 1.2f), 0.02f);
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.Arena, new Vector3(x + sx * 0.6f, 1.55f, sz * 0.6f), new Vector3(0.12f, 0.82f, 0.12f), 0.02f)));
                c.Caja(Mat.MetalOscuro, new Vector3(x, 2.06f, 0f), new Vector3(1.7f, 0.22f, 1.7f), 0.08f);
                c.Colision(new Vector3(x, 1.1f, 0f), new Vector3(1.4f, 2.2f, 1.4f));
            }
            if (f.Si("pinchos"))
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.03f, 0.8f), new Vector3(L * 0.95f, 0.06f, 0.42f), 0.015f);
                int n = (int)(L / 0.26f);
                for (int i = 0; i < n; i++) c.Cono(Mat.Acero, new Vector3(-a * 0.92f + L * 0.92f * i / (n - 1), 0.17f, 0.8f), 0.06f, 0.002f, 0.24f, Eje.Y, 6);
            }

            c.Colision(new Vector3(0f, 0.6f, 0f), new Vector3(L, tipo == "cadena" || tipo == "cuna" ? 0.6f : 1.2f, tipo == "cuna" ? 1.3f : 0.4f));
        }

        static void Brazo(ConstructorDePieza c, int s, float a, float largo, string faldon, string nombre)
        {
            var piv = new Vector3(s * (a + 0.02f), 1.05f, 0.24f);
            float x = s * (a + 0.3f);
            c.Caja(Mat.Acento, new Vector3(x, 0.62f, 0f), new Vector3(0.5f, 1.12f, 0.46f), 0.09f);
            c.Caja(Mat.MetalOscuro, new Vector3(x, 0.04f, 0f), new Vector3(0.72f, 0.08f, 0.66f), 0.02f);
            c.Caja(Mat.MetalOscuro, new Vector3(x, 1.2f, 0f), new Vector3(0.56f, 0.08f, 0.52f), 0.025f);
            var g = c.NuevoGrupo(nombre, piv, Mov.Rota, Vector3.forward, -s * 82f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.Acero, piv + new Vector3(0f, 0f, 0.05f), 0.11f, 0.14f, Eje.Z, 10);
                int n = Mathf.Max(4, (int)(largo / 0.5f));
                for (int i = 0; i < n; i++)
                    c.Caja(i % 2 == 0 ? Mat.Blanco : Mat.Rojo, new Vector3(piv.x - s * largo * (i + 0.5f) / n, piv.y, piv.z + 0.03f), new Vector3(largo / n, 0.13f, 0.08f), 0.012f);
                c.Caja(Mat.MetalOscuro, new Vector3(piv.x + s * 0.4f, piv.y, piv.z + 0.03f), new Vector3(0.5f, 0.26f, 0.14f), 0.04f);
                if (faldon == "reja")
                {
                    int k = (int)(largo / 0.3f);
                    for (int i = 1; i < k; i++) { float xx = piv.x - s * largo * i / k; c.Barra(Mat.Rojo, new Vector3(xx, piv.y - 0.05f, piv.z + 0.03f), new Vector3(xx, 0.34f, piv.z + 0.03f), 0.018f, 5); }
                    c.Caja(Mat.Rojo, new Vector3(piv.x - s * largo * 0.5f, 0.34f, piv.z + 0.03f), new Vector3(largo * (k - 2f) / k, 0.05f, 0.04f), 0.008f);
                }
                else if (faldon == "flecos")
                {
                    int k = (int)(largo / 0.34f);
                    for (int i = 0; i < k; i++) { float xx = piv.x - s * (0.4f + (largo - 0.55f) * i / (k - 1)); c.Caja(i % 2 == 0 ? Mat.Rojo : Mat.Blanco, new Vector3(xx, piv.y - 0.3f, piv.z + 0.03f), new Vector3(0.14f, 0.48f, 0.02f), 0.004f); }
                }
                else if (faldon == "disco")
                {
                    var p = new Vector3(piv.x - s * largo * 0.6f, piv.y, piv.z + 0.09f);
                    c.Cilindro(Mat.Rojo, p, 0.42f, 0.04f, Eje.Z, 8);
                    c.Caja(Mat.Blanco, p + new Vector3(0f, 0f, 0.03f), new Vector3(0.56f, 0.14f, 0.02f), 0.004f);
                }
            });
        }

        static void Poste(ConstructorDePieza c, float x, float alto)
        {
            c.Cilindro(Mat.MetalOscuro, new Vector3(x, alto * 0.5f, 0f), 0.07f, alto, Eje.Y, 8);
            c.Caja(Mat.MetalOscuro, new Vector3(x, 0.03f, 0f), new Vector3(0.4f, 0.06f, 0.4f), 0.015f);
            c.Caja(Mat.Gris, new Vector3(x, alto * 0.72f, 0.09f), new Vector3(0.22f, 0.3f, 0.12f), 0.035f);
        }
    }
}
