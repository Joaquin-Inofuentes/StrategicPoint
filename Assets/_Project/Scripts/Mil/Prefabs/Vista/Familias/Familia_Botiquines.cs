using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Botiquines. E: forma(maletin|pared|poste|vitrina|carro|camilla|arcon|heladera|puesto|suero).
    [FamiliaMil("botiquines", "suministro")]
    public sealed class Familia_Botiquines : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "maletin");
            if (forma == "maletin")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.11f, 0f), new Vector3(0.62f, 0.22f, 0.42f), 0.05f);
                var t = c.NuevoGrupo("Tapa", new Vector3(0f, 0.22f, -0.2f), Mov.Rota, Vector3.right, -105f);
                c.En(t, () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0f, 0.28f, 0f), new Vector3(0.63f, 0.11f, 0.43f), 0.045f);
                    Cruz(c, new Vector3(0f, 0.34f, 0f), Vector3.up, 0.26f, Mat.Rojo);
                });
                c.Cable(Mat.MetalOscuro, 0.022f, 6, new Vector3(-0.12f, 0.17f, 0.21f), new Vector3(-0.09f, 0.17f, 0.3f), new Vector3(0.09f, 0.17f, 0.3f), new Vector3(0.12f, 0.17f, 0.21f));
                c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.2f, 0.21f, 0.217f), new Vector3(0.07f, 0.08f, 0.025f), 0.006f));
                c.Repetir(3, i => c.Caja(i == 1 ? Mat.Verde : Mat.Vidrio, new Vector3((i - 1) * 0.15f, 0.235f, 0f), new Vector3(0.1f, 0.03f, 0.22f), 0.008f));
            }
            else if (forma == "pared" || forma == "poste")
            {
                float y = 1.2f;
                if (forma == "pared")
                {
                    c.Caja(Mat.Hormigon, new Vector3(0f, 0.95f, -0.21f), new Vector3(1.0f, 1.9f, 0.14f), 0.02f);
                }
                else
                {
                    c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.06f, 0f), 0.3f, 0.12f, Eje.Y, 10);
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0.95f, -0.17f), 0.055f, 1.85f, Eje.Y, 8);
                    c.Cupula(Mat.LuzVerde, new Vector3(0f, 1.87f, -0.17f), 0.11f, 0.13f, 10, 3);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.86f, -0.17f), 0.13f, 0.05f, Eje.Y, 10);
                }
                c.Caja(Mat.Acento, new Vector3(0f, y, -0.12f), new Vector3(0.66f, 0.7f, 0.04f), 0.008f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.31f, y, -0.03f), new Vector3(0.04f, 0.7f, 0.18f), 0.008f));
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(0f, y + s * 0.33f, -0.03f), new Vector3(0.62f, 0.04f, 0.18f), 0.008f));
                c.Caja(Mat.Metal, new Vector3(0f, y, -0.03f), new Vector3(0.58f, 0.025f, 0.15f), 0f);
                Frascos(c, new Vector3(0f, y + 0.012f, -0.04f), 4, 0.13f);
                Frascos(c, new Vector3(0f, y - 0.31f, -0.04f), 3, 0.15f);
                var p = c.NuevoGrupo("Puerta", new Vector3(-0.33f, y, 0.07f), Mov.Rota, Vector3.up, -110f);
                c.En(p, () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0f, y, 0.085f), new Vector3(0.66f, 0.7f, 0.045f), 0.018f);
                    Cruz(c, new Vector3(0f, y, 0.11f), Vector3.forward, 0.4f, Mat.Rojo);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0.27f, y, 0.125f), 0.025f, 0.05f, Eje.Z, 8);
                });
            }
            else if (forma == "vitrina")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Cilindro(Mat.MetalOscuro, new Vector3(sx * 0.38f, 0.09f, sz * 0.18f), 0.03f, 0.18f, Eje.Y, 6)));
                c.Caja(Mat.Acento, new Vector3(0f, 0.55f, 0f), new Vector3(0.88f, 0.76f, 0.46f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.42f, 1.32f, 0f), new Vector3(0.05f, 0.8f, 0.42f), 0.01f));
                c.Caja(Mat.Acento, new Vector3(0f, 1.32f, -0.19f), new Vector3(0.8f, 0.8f, 0.04f), 0f);
                c.Caja(Mat.Acento, new Vector3(0f, 1.76f, 0f), new Vector3(0.94f, 0.09f, 0.5f), 0.025f);
                for (int i = 0; i < 2; i++)
                {
                    c.Caja(Mat.Metal, new Vector3(0f, 0.95f + i * 0.38f, 0f), new Vector3(0.8f, 0.025f, 0.38f), 0f);
                    Frascos(c, new Vector3(0f, 0.963f + i * 0.38f, 0.04f), 5, 0.14f);
                }
                Cruz(c, new Vector3(0f, 0.55f, 0.24f), Vector3.forward, 0.38f, Mat.Rojo);
                for (int s = -1; s <= 1; s += 2)
                {
                    float sx = s;
                    var p = c.NuevoGrupo(s < 0 ? "PuertaI" : "PuertaD", new Vector3(sx * 0.43f, 1.32f, 0.22f), Mov.Rota, Vector3.up, sx * 110f);
                    c.En(p, () =>
                    {
                        c.Simetrico(k => c.Caja(Mat.Metal, new Vector3(sx * (0.215f + k * 0.19f), 1.32f, 0.22f), new Vector3(0.035f, 0.79f, 0.035f), 0f));
                        c.Simetrico(k => c.Caja(Mat.Metal, new Vector3(sx * 0.215f, 1.32f + k * 0.38f, 0.22f), new Vector3(0.345f, 0.035f, 0.035f), 0f));
                        c.Cilindro(Mat.MetalOscuro, new Vector3(sx * 0.05f, 1.32f, 0.25f), 0.022f, 0.05f, Eje.Z, 8);
                    });
                }
            }
            else if (forma == "carro")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Rueda("rueda_" + (sx < 0 ? "i" : "d") + (sz < 0 ? "t" : "f"), new Vector3(sx * 0.33f, 0.09f, sz * 0.2f), 0.09f, 0.06f, Mat.Goma, Mat.Metal, 8)));
                c.Caja(Mat.Acento, new Vector3(0f, 0.55f, 0f), new Vector3(0.74f, 0.72f, 0.48f), 0.04f);
                c.Caja(Mat.Metal, new Vector3(0f, 0.93f, 0f), new Vector3(0.84f, 0.04f, 0.56f), 0.012f);
                for (int i = 0; i < 3; i++)
                {
                    float y = 0.32f + i * 0.22f;
                    var p = new Vector3(0f, y, 0.25f);
                    var g = i == 2 ? c.NuevoGrupo("Cajon", p, Mov.Desliza, Vector3.forward, 0.2f) : c.Actual;
                    c.En(g, () => { c.Caja(Mat.Blanco, p, new Vector3(0.64f, 0.18f, 0.035f), 0.008f); c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.04f, 0.035f), new Vector3(0.26f, 0.03f, 0.035f), 0.006f); });
                    if (i == 2)
                        c.En(g, () =>
                        {
                            // caja del cajon: queda oculta cerrado y une el frente con el mueble al abrirse
                            c.Caja(Mat.Metal, new Vector3(0f, y - 0.075f, 0.12f), new Vector3(0.6f, 0.02f, 0.23f), 0f);
                            c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.29f, y - 0.01f, 0.12f), new Vector3(0.02f, 0.12f, 0.23f), 0f));
                            Frascos(c, new Vector3(0f, y - 0.065f, 0.15f), 3, 0.15f);
                        });
                }
                c.Cable(Mat.MetalOscuro, 0.018f, 6, new Vector3(0.38f, 0.86f, -0.18f), new Vector3(0.52f, 0.92f, -0.18f), new Vector3(0.52f, 0.92f, 0.18f), new Vector3(0.38f, 0.86f, 0.18f));
                // monitor
                c.Barra(Mat.Metal, new Vector3(-0.2f, 0.93f, -0.1f), new Vector3(-0.2f, 1.1f, -0.1f), 0.025f, 6);
                c.Caja(Mat.MetalOscuro, new Vector3(-0.2f, 1.22f, -0.1f), new Vector3(0.36f, 0.27f, 0.08f), 0.025f);
                c.Caja(Mat.LuzVerde, new Vector3(-0.2f, 1.22f, -0.055f), new Vector3(0.28f, 0.19f, 0.012f), 0f);
                Frascos(c, new Vector3(0.2f, 0.95f, 0f), 2, 0.13f);
                Cruz(c, new Vector3(-0.375f, 0.55f, 0f), Vector3.left, 0.3f, Mat.Rojo);
            }
            else if (forma == "camilla")
            {
                c.Simetrico(sx => c.Barra(Mat.Metal, new Vector3(sx * 0.33f, 0.52f, -1.1f), new Vector3(sx * 0.33f, 0.52f, 1.1f), 0.028f, 6));
                c.Caja(Mat.Tela, new Vector3(0f, 0.52f, 0f), new Vector3(0.66f, 0.04f, 1.8f), 0.01f);
                c.Simetrico(sz =>
                {
                    c.Simetrico(sx => c.Barra(Mat.MetalOscuro, new Vector3(sx * 0.33f, 0f, sz * 0.75f), new Vector3(-sx * 0.33f, 0.5f, sz * 0.75f), 0.022f, 6));
                });
                c.Caja(Mat.Blanco, new Vector3(0f, 0.59f, -0.72f), new Vector3(0.42f, 0.11f, 0.3f), 0.045f);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0.02f, 0.66f, 0.42f), new Vector3(0.48f, 0.24f, 0.36f), 0.05f);
                    Cruz(c, new Vector3(0.02f, 0.79f, 0.42f), Vector3.up, 0.24f, Mat.Rojo);
                });
                c.Caja(Mat.Oliva, new Vector3(0f, 0.55f, -0.1f), new Vector3(0.68f, 0.05f, 0.5f), 0.015f);
                Frascos(c, new Vector3(0f, 0.57f, -0.1f), 3, 0.15f);
            }
            else if (forma == "arcon")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.45f, 0.05f, 0f), new Vector3(0.1f, 0.1f, 0.66f), 0.025f));
                c.Caja(Mat.Acento, new Vector3(0f, 0.34f, 0f), new Vector3(1.2f, 0.48f, 0.6f), 0.06f);
                Cruz(c, new Vector3(0f, 0.34f, 0.3f), Vector3.forward, 0.36f, Mat.Rojo);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.42f, 0.34f, 0f), new Vector3(0.07f, 0.5f, 0.62f), 0.01f));
                var t = c.NuevoGrupo("Tapa", new Vector3(0f, 0.58f, -0.3f), Mov.Rota, Vector3.right, -100f);
                c.En(t, () =>
                {
                    c.Perfil(Mat.Acento, new[] { new Vector2(-0.31f, 0.585f), new Vector2(0.31f, 0.585f), new Vector2(0.31f, 0.66f), new Vector2(0.18f, 0.76f), new Vector2(-0.18f, 0.76f), new Vector2(-0.31f, 0.66f) }, 1.22f, 0f, 0.95f);
                    Cruz(c, new Vector3(0f, 0.765f, 0f), Vector3.up, 0.3f, Mat.Rojo);
                });
                c.Simetrico(s => c.Cable(Mat.Metal, 0.022f, 6, new Vector3(s * 0.6f, 0.45f, -0.13f), new Vector3(s * 0.7f, 0.4f, -0.1f), new Vector3(s * 0.7f, 0.4f, 0.1f), new Vector3(s * 0.6f, 0.45f, 0.13f)));
            }
            else if (forma == "heladera")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.06f, 0f), new Vector3(0.74f, 0.12f, 0.62f), 0.02f);
                c.Caja(Mat.Acento, new Vector3(0f, 0.86f, -0.04f), new Vector3(0.8f, 1.48f, 0.56f), 0.08f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(-0.18f, 1.67f, -0.08f), 0.14f, 0.14f, Eje.Y, 10);
                c.Caja(Mat.LuzCian, new Vector3(0.2f, 1.64f, -0.05f), new Vector3(0.2f, 0.09f, 0.14f), 0.02f);
                c.Cable(Mat.Negro, 0.025f, 6, new Vector3(0.3f, 0.4f, -0.3f), new Vector3(0.5f, 0.2f, -0.36f), new Vector3(0.6f, 0.025f, -0.1f));
                var p = c.NuevoGrupo("Puerta", new Vector3(-0.39f, 0.86f, 0.25f), Mov.Rota, Vector3.up, -105f);
                c.En(p, () =>
                {
                    c.Caja(Mat.Blanco, new Vector3(0f, 0.86f, 0.28f), new Vector3(0.76f, 1.4f, 0.07f), 0.025f);
                    Cruz(c, new Vector3(0f, 1.15f, 0.32f), Vector3.forward, 0.42f, Mat.Rojo);
                    c.Barra(Mat.MetalOscuro, new Vector3(0.28f, 0.6f, 0.36f), new Vector3(0.28f, 1.05f, 0.36f), 0.024f, 6);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0.28f, 0.825f + s * 0.2f, 0.33f), new Vector3(0.04f, 0.04f, 0.06f), 0f));
                });
            }
            else if (forma == "puesto")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.02f, 0f), new Vector3(1.8f, 0.04f, 1.2f), 0f);
                c.Simetrico(sx => c.Simetrico(sz => c.Cilindro(Mat.Metal, new Vector3(sx * 0.82f, 1.0f, sz * 0.52f), 0.035f, 1.96f, Eje.Y, 6)));
                c.Perfil(Mat.Blanco, new[] { new Vector2(-0.68f, 1.9f), new Vector2(0f, 2.32f), new Vector2(0.68f, 1.9f), new Vector2(0.68f, 1.98f), new Vector2(0f, 2.42f), new Vector2(-0.68f, 1.98f) }, 1.9f);
                c.Frente(Mat.Blanco, new[] { new Vector2(-0.34f, 1.55f), new Vector2(0.34f, 1.55f), new Vector2(0.34f, 2.1f), new Vector2(-0.34f, 2.1f) }, 0.04f, 0.68f);
                Cruz(c, new Vector3(0f, 1.82f, 0.705f), Vector3.forward, 0.42f, Mat.Rojo);
                c.Caja(Mat.Acento, new Vector3(0f, 0.78f, 0.3f), new Vector3(1.5f, 0.09f, 0.42f), 0.02f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * 0.66f, 0.4f, 0.3f), new Vector3(0.08f, 0.72f, 0.36f), 0.015f));
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Frascos(c, new Vector3(-0.3f, 0.825f, 0.3f), 4, 0.13f));
                c.Caja(Mat.Acento, new Vector3(0.42f, 0.93f, 0.3f), new Vector3(0.38f, 0.21f, 0.26f), 0.04f);
                Cruz(c, new Vector3(0.42f, 0.93f, 0.435f), Vector3.forward, 0.16f, Mat.Rojo);
            }
            else
            {
                c.Repetir(5, i =>
                {
                    float g = i * Mathf.PI * 0.4f;
                    var p = new Vector3(Mathf.Cos(g) * 0.34f, 0.08f, Mathf.Sin(g) * 0.34f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.14f, 0f), p, 0.028f, 5);
                    c.Esfera(Mat.Goma, new Vector3(p.x, 0.045f, p.z), 0.045f, 6, 3);
                });
                c.Cilindro(Mat.Metal, new Vector3(0f, 0.98f, 0f), 0.025f, 1.7f, Eje.Y, 8);
                c.Barra(Mat.Metal, new Vector3(-0.25f, 1.82f, 0f), new Vector3(0.25f, 1.82f, 0f), 0.018f, 6);
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Metal, 0.012f, 5, new Vector3(s * 0.25f, 1.82f, 0f), new Vector3(s * 0.22f, 1.73f, 0f));
                    c.Caja(Mat.Vidrio, new Vector3(s * 0.22f, 1.55f, 0f), new Vector3(0.18f, 0.34f, 0.08f), 0.035f);
                    c.Cable(Mat.Rojo, 0.01f, 4, new Vector3(s * 0.22f, 1.38f, 0f), new Vector3(s * 0.26f, 1.1f, 0.06f), new Vector3(0.08f, 1.0f, 0.16f));
                });
                c.Caja(Mat.Acento, new Vector3(0f, 1.0f, 0.1f), new Vector3(0.38f, 0.3f, 0.18f), 0.04f);
                Cruz(c, new Vector3(0f, 1.0f, 0.195f), Vector3.forward, 0.2f, Mat.Rojo);
                var luz = c.NuevoGrupo("Luz", new Vector3(0.14f, 1.19f, 0.1f), Mov.Muestra);
                c.En(luz, () => c.Esfera(Mat.LuzVerde, new Vector3(0.14f, 1.19f, 0.1f), 0.04f, 8, 4));
            }
        }

        // Cruz en relieve sobre una cara cuya normal es 'n' (arriba, frente o izquierda).
        static void Cruz(ConstructorDePieza c, Vector3 p, Vector3 n, float t, Mat m)
        {
            float a = t * 0.32f;
            Vector3 h, v;
            if (n.y > 0.5f) { h = new Vector3(t, 0.016f, a); v = new Vector3(a, 0.018f, t); }
            else if (n.z > 0.5f) { h = new Vector3(t, a, 0.016f); v = new Vector3(a, t, 0.018f); }
            else { h = new Vector3(0.016f, a, t); v = new Vector3(0.018f, t, a); }
            c.Caja(m, p, h); c.Caja(m, p, v);
        }

        static void Frascos(ConstructorDePieza c, Vector3 p, int n, float paso)
        {
            for (int i = 0; i < n; i++)
            {
                var q = p + new Vector3((i - (n - 1) * 0.5f) * paso, 0f, 0f);
                float a = c.Rango(0.08f, 0.14f);
                c.Cilindro(i % 2 == 0 ? Mat.Verde : Mat.Vidrio, q + new Vector3(0f, a * 0.5f, 0f), 0.038f, a, Eje.Y, 6);
                c.Cilindro(Mat.Blanco, q + new Vector3(0f, a + 0.015f, 0f), 0.022f, 0.03f, Eje.Y, 6);
            }
        }
    }
}
