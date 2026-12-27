using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Raciones y agua. E: forma(cajas|bidones|cisterna|mesa|olla|barril|botellones|sacos|bomba).
    [FamiliaMil("raciones_y_agua", "suministro")]
    public sealed class Familia_RacionesYAgua : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "cajas");
            if (forma == "cajas")
            {
                for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * 0.48f, 0.045f, 0f), new Vector3(0.11f, 0.09f, 0.8f));
                for (int i = -2; i <= 2; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.105f, i * 0.17f), new Vector3(1.1f, 0.035f, 0.11f));
                var t = new Vector3(0.48f, 0.3f, 0.62f);
                Carton(c, new Vector3(-0.26f, 0.122f, 0f), t); Carton(c, new Vector3(0.26f, 0.122f, 0f), t);
                Carton(c, new Vector3(-0.26f, 0.424f, 0f), t); Carton(c, new Vector3(0.24f, 0.424f, -0.03f), t);
                Carton(c, new Vector3(-0.2f, 0.726f, 0f), t);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => { Lata(c, new Vector3(0.14f, 0.725f, 0.1f)); Lata(c, new Vector3(0.3f, 0.725f, -0.06f)); Lata(c, new Vector3(0.36f, 0.725f, 0.15f)); });
            }
            else if (forma == "bidones")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.03f, 0f), new Vector3(1.04f, 0.06f, 0.54f), 0.015f);
                for (int i = 0; i < 4; i++) Bidon(c, new Vector3((i - 1.5f) * 0.24f, 0.06f, 0f), i == 3);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.5f, 0.22f, 0f), new Vector3(0.035f, 0.34f, 0.5f), 0.008f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(-0.5f, 0.3f, s * 0.24f), new Vector3(0.5f, 0.3f, s * 0.24f), 0.018f, 6));
            }
            else if (forma == "cisterna")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * 0.62f, 0f, sz * 0.62f), new Vector3(sx * 0.42f, 1.35f, sz * 0.42f), 0.05f, 6)));
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(-0.58f, 0.25f, s * 0.58f), new Vector3(0.46f, 1.1f, s * 0.46f), 0.022f, 5); c.Barra(Mat.MetalOscuro, new Vector3(s * 0.58f, 0.25f, -0.58f), new Vector3(s * 0.46f, 1.1f, 0.46f), 0.022f, 5); });
                c.Caja(Mat.Madera, new Vector3(0f, 1.38f, 0f), new Vector3(1.2f, 0.09f, 1.2f), 0.02f);
                c.Cilindro(Mat.Acento, new Vector3(0f, 1.93f, 0f), 0.6f, 1.0f, Eje.Y, 14);
                c.Simetrico(s => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 1.93f + s * 0.34f, 0f), 0.61f, 0.045f, Eje.Y, 14, 4));
                c.Cono(Mat.Metal, new Vector3(0f, 2.58f, 0f), 0.66f, 0.06f, 0.3f, Eje.Y, 14);
                c.Cable(Mat.Metal, 0.035f, 6, new Vector3(0f, 1.4f, 0.3f), new Vector3(0f, 1.1f, 0.62f), new Vector3(0f, 0.9f, 0.66f), new Vector3(0f, 0.9f, 0.8f), new Vector3(0f, 0.8f, 0.82f));
                Canilla(c, new Vector3(0f, 0.9f, 0.7f));
                c.En(c.NuevoGrupo("Chorro", Vector3.zero, Mov.Muestra), () => c.Cono(Mat.LuzCian, new Vector3(0f, 0.42f, 0.72f), 0.05f, 0.02f, 0.78f, Eje.Y, 6));
            }
            else if (forma == "mesa")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.8f, 0f), new Vector3(1.8f, 0.07f, 0.8f), 0.015f);
                c.Simetrico(s =>
                {
                    c.Simetrico(k => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.74f, 0f, k * 0.34f), new Vector3(s * 0.74f, 0.78f, -k * 0.12f), 0.028f, 6));
                    c.Caja(Mat.Madera, new Vector3(0f, 0.45f, s * 0.68f), new Vector3(1.7f, 0.06f, 0.26f), 0.015f);
                    c.Simetrico(k => c.Caja(Mat.MetalOscuro, new Vector3(k * 0.65f, 0.22f, s * 0.68f), new Vector3(0.07f, 0.44f, 0.2f)));
                });
                var comida = c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta);
                c.Repetir(3, i =>
                {
                    var p = new Vector3(-0.6f + i * 0.45f, 0.835f, i % 2 == 0 ? 0.15f : -0.15f);
                    c.Cilindro(Mat.Metal, p + new Vector3(0f, 0.02f, 0f), 0.14f, 0.035f, Eje.Y, 10);
                    c.En(comida, () => c.Cupula(Mat.Cuero, p + new Vector3(0f, 0.035f, 0f), 0.085f, 0.06f, 8, 2));
                    c.Cilindro(Mat.Blanco, p + new Vector3(0.17f, 0.07f, 0f), 0.045f, 0.13f, Eje.Y, 8);
                });
                c.Cilindro(Mat.Oliva, new Vector3(0.68f, 0.98f, 0f), 0.14f, 0.3f, Eje.Y, 10);
                c.Cupula(Mat.Metal, new Vector3(0.68f, 1.13f, 0f), 0.15f, 0.07f, 10, 2);
            }
            else if (forma == "olla")
            {
                c.Repetir(9, i => { float g = i * Mathf.PI * 2f / 9f; c.Caja(Mat.Hormigon, new Vector3(Mathf.Cos(g) * 0.46f, 0.07f, Mathf.Sin(g) * 0.46f), new Vector3(0.2f, 0.14f, 0.16f), 0.04f, new Vector3(0f, -g * Mathf.Rad2Deg + 90f, 0f)); });
                c.Repetir(3, i => { float g = i * Mathf.PI / 3f; var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)) * 0.36f; c.Barra(Mat.MaderaOscura, new Vector3(0f, 0.06f + i * 0.03f, 0f) - d, new Vector3(0f, 0.06f + i * 0.03f, 0f) + d, 0.045f, 6); });
                var llama = c.NuevoGrupo("Fuego", new Vector3(0f, 0.1f, 0f), Mov.Muestra);
                c.En(llama, () => c.Repetir(4, i => { float g = i * Mathf.PI * 0.5f; c.Cono(i % 2 == 0 ? Mat.LuzAmbar : Mat.Naranja, new Vector3(Mathf.Cos(g) * 0.14f, 0.26f, Mathf.Sin(g) * 0.14f), 0.09f, 0f, 0.24f, Eje.Y, 6); }));
                c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f + 0.5f; c.Barra(Mat.MetalOscuro, new Vector3(Mathf.Cos(g) * 0.62f, 0f, Mathf.Sin(g) * 0.62f), new Vector3(0f, 1.45f, 0f), 0.028f, 6); });
                c.Barra(Mat.Metal, new Vector3(0f, 1.42f, 0f), new Vector3(0f, 0.86f, 0f), 0.014f, 5);
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.34f, 0f), Eje.Y, 14, new Vector2(0f, 0f), new Vector2(0.24f, 0.03f), new Vector2(0.31f, 0.18f), new Vector2(0.27f, 0.36f), new Vector2(0.3f, 0.4f), new Vector2(0.24f, 0.4f), new Vector2(0.23f, 0.34f), new Vector2(0f, 0.34f));
                c.Cable(Mat.MetalOscuro, 0.014f, 5, new Vector3(-0.29f, 0.72f, 0f), new Vector3(-0.18f, 0.86f, 0f), new Vector3(0.18f, 0.86f, 0f), new Vector3(0.29f, 0.72f, 0f));
                c.Barra(Mat.Madera, new Vector3(0.08f, 0.66f, 0f), new Vector3(0.45f, 1.0f, 0.1f), 0.022f, 6);
            }
            else if (forma == "barril")
            {
                c.Simetrico(sx =>
                {
                    c.Simetrico(sz => c.Barra(Mat.MaderaOscura, new Vector3(sx * 0.28f, 0f, sz * 0.36f), new Vector3(sx * 0.28f, 0.6f, -sz * 0.18f), 0.04f, 6));
                });
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.28f, 0.54f, 0f), new Vector3(0.09f, 0.1f, 0.54f), 0.02f));
                var o = new Vector3(0f, 0.88f, 0f);
                c.Revolucion(Mat.Acento, o, Eje.Z, 14, new Vector2(0.28f, -0.46f), new Vector2(0.34f, -0.25f), new Vector2(0.36f, 0f), new Vector2(0.34f, 0.25f), new Vector2(0.28f, 0.46f));
                c.Simetrico(s => { c.Anillo(Mat.MetalOscuro, o + new Vector3(0f, 0f, s * 0.3f), 0.34f, 0.045f, Eje.Z, 14, 4); c.Anillo(Mat.MetalOscuro, o + new Vector3(0f, 0f, s * 0.44f), 0.29f, 0.04f, Eje.Z, 14, 4); });
                Canilla(c, new Vector3(0f, 0.72f, 0.52f));
                c.En(c.NuevoGrupo("Chorro", Vector3.zero, Mov.Muestra), () => c.Cono(Mat.LuzAmbar, new Vector3(0f, 0.4f, 0.54f), 0.035f, 0.015f, 0.44f, Eje.Y, 6));
                c.Cilindro(Mat.Metal, new Vector3(0f, 0.09f, 0.56f), 0.11f, 0.18f, Eje.Y, 10);
            }
            else if (forma == "botellones")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(sx * 0.56f, 0.75f, sz * 0.22f), new Vector3(0.05f, 1.5f, 0.05f))));
                for (int k = 0; k < 3; k++)
                {
                    float y = 0.18f + k * 0.55f;
                    c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(0f, y, s * 0.22f), new Vector3(1.16f, 0.06f, 0.06f)));
                    if (k == 2) break;
                    for (int i = 0; i < 3; i++)
                    {
                        var p = new Vector3((i - 1) * 0.36f, y + 0.19f, 0f);
                        c.Revolucion(Mat.Vidrio, p, Eje.Z, 9, new Vector2(0.1f, -0.27f), new Vector2(0.16f, -0.22f), new Vector2(0.16f, 0.18f), new Vector2(0.055f, 0.26f), new Vector2(0.055f, 0.31f));
                        c.Cilindro(Mat.Azul, p + new Vector3(0f, 0f, 0.33f), 0.065f, 0.05f, Eje.Z, 8);
                    }
                }
                var q = new Vector3(0.1f, 1.31f, 0f);
                var alto = c.NuevoGrupo("Tomado", q, Mov.Oculta);
                c.En(alto, () => { c.Revolucion(Mat.Vidrio, q, Eje.Y, 10, new Vector2(0.13f, 0f), new Vector2(0.16f, 0.05f), new Vector2(0.16f, 0.34f), new Vector2(0.055f, 0.42f), new Vector2(0.055f, 0.47f));
                c.Cilindro(Mat.Azul, q + new Vector3(0f, 0.49f, 0f), 0.065f, 0.05f, Eje.Y, 8); });
            }
            else if (forma == "sacos")
            {
                Saco(c, new Vector3(-0.34f, 0f, 0f), 0f); Saco(c, new Vector3(0.34f, 0f, 0.04f), 8f);
                Saco(c, new Vector3(0f, 0.25f, -0.02f), 90f); c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Saco(c, new Vector3(-0.05f, 0.5f, 0f), -12f));
                var p = new Vector3(0.82f, 0f, 0.2f);
                c.Revolucion(Mat.Acento, p, Eje.Y, 10, new Vector2(0.2f, 0f), new Vector2(0.26f, 0.2f), new Vector2(0.24f, 0.48f), new Vector2(0.16f, 0.56f), new Vector2(0.2f, 0.66f), new Vector2(0f, 0.62f));
                c.Anillo(Mat.MaderaOscura, p + new Vector3(0f, 0.56f, 0f), 0.165f, 0.04f, Eje.Y, 10, 4);
            }
            else
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.08f, 0.1f), new Vector3(1.0f, 0.16f, 1.1f), 0.035f);
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.6f, -0.15f), 0.11f, 0.9f, Eje.Y, 10);
                c.Cupula(Mat.Acento, new Vector3(0f, 1.2f, -0.15f), 0.13f, 0.14f, 10, 3);
                c.Cilindro(Mat.Acento, new Vector3(0f, 1.11f, -0.15f), 0.135f, 0.18f, Eje.Y, 10);
                c.Cable(Mat.Acento, 0.05f, 8, new Vector3(0f, 0.9f, -0.1f), new Vector3(0f, 0.98f, 0.2f), new Vector3(0f, 0.8f, 0.32f));
                var m = c.NuevoGrupo("Manija", new Vector3(0f, 1.2f, -0.24f), Mov.Rota, Vector3.right, 45f);
                c.En(m, () => c.Cable(Mat.MetalOscuro, 0.035f, 6, new Vector3(0f, 1.2f, -0.2f), new Vector3(0f, 1.36f, -0.45f), new Vector3(0f, 1.05f, -0.78f)));
                c.Revolucion(Mat.Metal, new Vector3(0f, 0.16f, 0.32f), Eje.Y, 10, new Vector2(0.14f, 0f), new Vector2(0.19f, 0.32f), new Vector2(0.17f, 0.32f), new Vector2(0.13f, 0.03f));
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.48f, 0.32f), 0.19f, 0.025f, Eje.Y, 10, 4);
            }
        }

        static void Carton(ConstructorDePieza c, Vector3 p, Vector3 t)
        {
            var o = p + new Vector3(0f, t.y * 0.5f, 0f);
            c.Caja(Mat.Acento, o, t, 0.012f);
            c.Caja(Mat.Tela, o, new Vector3(0.08f, t.y + 0.008f, t.z + 0.008f));
            c.Caja(Mat.Blanco, o + new Vector3(0.13f, 0f, t.z * 0.5f), new Vector3(0.13f, 0.09f, 0.012f));
        }

        static void Lata(ConstructorDePieza c, Vector3 p)
        {
            c.Cilindro(Mat.Metal, p + new Vector3(0f, 0.08f, 0f), 0.065f, 0.16f, Eje.Y, 9);
            c.Cilindro(Mat.Rojo, p + new Vector3(0f, 0.08f, 0f), 0.069f, 0.09f, Eje.Y, 9);
        }

        static void Bidon(ConstructorDePieza c, Vector3 p, bool suelto)
        {
            c.Caja(Mat.Acento, p + new Vector3(0f, 0.24f, 0f), new Vector3(0.21f, 0.48f, 0.4f), 0.055f);
            c.Caja(Mat.Azul, p + new Vector3(0f, 0.3f, 0f), new Vector3(0.2f, 0.07f, 0.41f));
            c.Simetrico(s => c.Caja(Mat.Acento, p + new Vector3(0f, 0.52f, -0.04f + s * 0.09f), new Vector3(0.05f, 0.09f, 0.035f)));
            c.Caja(Mat.Acento, p + new Vector3(0f, 0.575f, -0.04f), new Vector3(0.055f, 0.04f, 0.23f), 0.012f);
            var g = suelto ? c.NuevoGrupo("Tapon", p + new Vector3(0f, 0.5f, 0.15f), Mov.Oculta) : c.Actual;
            c.En(g, () => c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.505f, 0.14f), 0.045f, 0.06f, Eje.Y, 8));
        }

        static void Saco(ConstructorDePieza c, Vector3 p, float giro)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            c.Caja(Mat.Tela, p + new Vector3(0f, 0.13f, 0f), new Vector3(0.52f, 0.26f, 0.76f), 0.11f, new Vector3(0f, giro, 0f));
            c.Caja(Mat.Blanco, p + new Vector3(0f, 0.262f, 0f), new Vector3(0.24f, 0.014f, 0.3f), 0f, new Vector3(0f, giro, 0f));
            c.Caja(Mat.Cuero, p + q * new Vector3(0f, 0.13f, 0.39f), new Vector3(0.34f, 0.07f, 0.07f), 0.02f, new Vector3(0f, giro, 0f));
        }

        static void Canilla(ConstructorDePieza c, Vector3 p)
        {
            c.Barra(Mat.Laton, p + new Vector3(0f, 0f, -0.1f), p + new Vector3(0f, 0f, 0.03f), 0.028f, 6);
            c.Barra(Mat.Laton, p, p + new Vector3(0f, -0.09f, 0.02f), 0.022f, 6);
            c.Barra(Mat.Rojo, p + new Vector3(-0.05f, 0.05f, 0f), p + new Vector3(0.05f, 0.05f, 0f), 0.015f, 5);
        }
    }
}
