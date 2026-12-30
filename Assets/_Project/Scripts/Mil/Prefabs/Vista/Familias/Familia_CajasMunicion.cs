using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cajas de municion. E: forma(lata|pila|cajon|tambor|carrito|caballete|escalonada|cofre), contenido(balas|cartuchos|cohetes|cinta|granadas), tapa(bisagra|apoyada), base(ninguna|pallet|patines).
    [FamiliaMil("cajas_municion", "suministro")]
    public sealed class Familia_CajasMunicion : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "lata"), cont = f.Texto("contenido", "balas"), tapa = f.Texto("tapa", "bisagra"), baseT = f.Texto("base", "ninguna");
            float y = 0f;
            if (baseT == "pallet") y = Pallet(c, 1.0f, 0.7f);
            else if (baseT == "patines")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.24f, 0.035f, 0f), new Vector3(0.08f, 0.07f, 0.66f), 0.025f));
                y = 0.07f;
            }
            if (forma == "lata") Lata(c, new Vector3(0f, y, 0f), 0.34f, 0.34f, 0.56f, true, cont);
            else if (forma == "pila")
            {
                Lata(c, new Vector3(-0.2f, y, 0f), 0.3f, 0.3f, 0.52f, false, cont);
                Lata(c, new Vector3(0.2f, y, 0f), 0.3f, 0.3f, 0.52f, false, cont);
                Lata(c, new Vector3(0f, y + 0.36f, 0f), 0.3f, 0.3f, 0.52f, true, cont);
            }
            else if (forma == "cajon") Cajon(c, y, 1.1f, 0.34f, 0.46f, tapa, cont);
            else if (forma == "cofre") Cajon(c, y, 0.66f, 0.5f, 0.6f, tapa, cont);
            else if (forma == "tambor") Tambor(c, y);
            else if (forma == "carrito")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.22f, 0f), new Vector3(0.66f, 0.06f, 0.8f), 0.015f);
                c.Rueda("rueda_i", new Vector3(-0.38f, 0.17f, -0.22f), 0.17f, 0.08f, Mat.Goma, Mat.Metal, 10);
                c.Rueda("rueda_d", new Vector3(0.38f, 0.17f, -0.22f), 0.17f, 0.08f, Mat.Goma, Mat.Metal, 10);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0f, 0.34f), new Vector3(0f, 0.22f, 0.34f), 0.03f, 6);
                c.Cable(Mat.Metal, 0.025f, 6, new Vector3(-0.28f, 0.22f, -0.38f), new Vector3(-0.28f, 0.95f, -0.62f), new Vector3(0.28f, 0.95f, -0.62f), new Vector3(0.28f, 0.22f, -0.38f));
                Lata(c, new Vector3(-0.16f, 0.25f, 0f), 0.28f, 0.32f, 0.54f, false, cont);
                Lata(c, new Vector3(0.16f, 0.25f, 0f), 0.28f, 0.32f, 0.54f, true, cont);
            }
            else if (forma == "caballete")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * 0.4f, 0f, sz * 0.32f), new Vector3(sx * 0.22f, 0.62f, sz * 0.08f), 0.028f, 6)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.64f, 0f), new Vector3(0.56f, 0.05f, 0.3f), 0.012f);
                Lata(c, new Vector3(0f, 0.665f, 0f), 0.46f, 0.3f, 0.26f, false, cont);
                // cinta que cuelga hasta el piso
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => { for (int i = 0; i < 16; i++)
                {
                    float t = i / 15f;
                    var p = new Vector3(0.28f + Mathf.Sin(t * 1.5f) * 0.28f, Mathf.Lerp(0.98f, 0.05f, t * t * 0.4f + t * 0.6f), 0f);
                    Bala(c, p, new Vector3(0f, 0f, 1f), 0.028f, 0.2f);
                } });
                c.Cable(Mat.MetalOscuro, 0.015f, 5, new Vector3(0.2f, 0.96f, 0f), new Vector3(0.3f, 0.99f, 0f));
            }
            else
            {
                Cerrado(c, new Vector3(-0.34f, y, 0f), new Vector3(0.62f, 0.3f, 0.5f));
                Cerrado(c, new Vector3(0.34f, y, 0f), new Vector3(0.62f, 0.3f, 0.5f));
                Cerrado(c, new Vector3(-0.2f, y + 0.3f, 0f), new Vector3(0.62f, 0.3f, 0.5f));
                Lata(c, new Vector3(0.34f, y + 0.3f, 0f), 0.24f, 0.26f, 0.42f, false, cont);
                Lata(c, new Vector3(-0.2f, y + 0.6f, 0f), 0.24f, 0.26f, 0.42f, true, cont);
            }
        }

        static float Pallet(ConstructorDePieza c, float an, float fo)
        {
            for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * (an * 0.5f - 0.06f), 0.045f, 0f), new Vector3(0.11f, 0.09f, fo), 0f);
            for (int i = -2; i <= 2; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.105f, i * (fo - 0.1f) / 4f), new Vector3(an, 0.035f, 0.1f), 0f);
            return 0.122f;
        }

        static void Bala(ConstructorDePieza c, Vector3 p, Vector3 dir, float r, float l)
        {
            c.Revolucion(Mat.Laton, p, dir, 6, new Vector2(r, -l * 0.5f), new Vector2(r, l * 0.18f), new Vector2(r * 0.6f, l * 0.28f), new Vector2(0f, l * 0.5f));
        }

        // Lata metalica vertical; si 'abre', la tapa gira y muestra los cartuchos.
        static void Lata(ConstructorDePieza c, Vector3 p, float an, float al, float fo, bool abre, string cont)
        {
            float yt = p.y + al;
            c.Caja(Mat.Acento, p + new Vector3(0f, al * 0.46f, 0f), new Vector3(an, al * 0.92f, fo), 0.018f);
            c.Caja(Mat.Amarillo, p + new Vector3(0f, al * 0.55f, fo * 0.5f), new Vector3(an * 0.7f, al * 0.16f, 0.012f), 0f);
            var bisagra = new Vector3(p.x - an * 0.5f, yt - al * 0.07f, p.z);
            var g = abre ? c.NuevoGrupo("Tapa", bisagra, Mov.Rota, Vector3.forward, 110f) : c.Actual;
            c.En(g, () =>
            {
                c.Caja(Mat.Acento, new Vector3(p.x, yt - al * 0.04f, p.z), new Vector3(an + 0.025f, al * 0.1f, fo + 0.025f), 0.012f);
                c.Cable(Mat.MetalOscuro, 0.014f, 5, new Vector3(p.x, yt, p.z - fo * 0.22f), new Vector3(p.x, yt + 0.055f, p.z - fo * 0.16f), new Vector3(p.x, yt + 0.055f, p.z + fo * 0.16f), new Vector3(p.x, yt, p.z + fo * 0.22f));
            });
            c.Caja(Mat.Metal, new Vector3(p.x, yt - al * 0.14f, p.z + fo * 0.5f + 0.012f), new Vector3(an * 0.22f, al * 0.22f, 0.025f), 0.006f);
            if (!abre) return;
            for (int i = 0; i < 6; i++) Bala(c, new Vector3(p.x + (i % 2 - 0.5f) * an * 0.4f, yt - al * 0.1f, p.z + (i / 2 - 1) * fo * 0.28f), Vector3.up, an * 0.07f, al * 0.18f);
        }

        static void Cerrado(ConstructorDePieza c, Vector3 p, Vector3 t)
        {
            c.Caja(Mat.Acento, p + new Vector3(0f, t.y * 0.5f, 0f), t, 0.02f);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, p + new Vector3(s * t.x * 0.3f, t.y * 0.5f, 0f), new Vector3(0.05f, t.y + 0.012f, t.z + 0.012f), 0f));
        }

        static void Cajon(ConstructorDePieza c, float y, float an, float al, float fo, string tapa, string cont)
        {
            float g = 0.04f, yt = y + al;
            c.Caja(Mat.MaderaOscura, new Vector3(0f, y + g * 0.5f, 0f), new Vector3(an, g, fo), 0f);
            c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(0f, y + al * 0.5f, s * (fo - g) * 0.5f), new Vector3(an, al, g), 0.01f));
            c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(s * (an - g) * 0.5f, y + al * 0.5f, 0f), new Vector3(g, al, fo - 2f * g), 0f));
            c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(sx * (an * 0.5f - 0.025f), y + al * 0.5f, sz * (fo * 0.5f - 0.025f)), new Vector3(0.065f, al + 0.01f, 0.065f), 0.008f)));
            c.Simetrico(s => c.Cable(Mat.Tela, 0.018f, 5, new Vector3(s * an * 0.5f, y + al * 0.7f, -0.1f), new Vector3(s * (an * 0.5f + 0.08f), y + al * 0.5f, -0.06f), new Vector3(s * (an * 0.5f + 0.08f), y + al * 0.5f, 0.06f), new Vector3(s * an * 0.5f, y + al * 0.7f, 0.1f)));
            // contenido (con la tapa apoyada se vacia al recogerlo)
            var dentro = tapa == "apoyada" ? c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta) : c.Actual;
            c.En(dentro, () =>
            {
            if (cont == "cohetes")
                for (int i = -1; i <= 1; i++)
                {
                    var p = new Vector3(i * an * 0.28f, y + al * 0.85f, 0f);
                    c.Revolucion(Mat.Oliva, p, Vector3.up, 8, new Vector2(0.05f, -al * 0.7f), new Vector2(0.065f, al * 0.25f), new Vector2(0.085f, al * 0.45f), new Vector2(0f, al * 0.85f));
                    c.Cilindro(Mat.Rojo, p + new Vector3(0f, al * 0.25f, 0f), 0.072f, 0.04f, Eje.Y, 8);
                }
            else if (cont == "granadas")
                for (int i = 0; i < 8; i++)
                {
                    var p = new Vector3((i % 4 - 1.5f) * an * 0.21f, yt - 0.02f, (i / 4 - 0.5f) * fo * 0.42f);
                    c.Esfera(Mat.Oliva, p, 0.075f, 7, 4);
                    c.Cilindro(Mat.Laton, p + new Vector3(0f, 0.085f, 0f), 0.025f, 0.04f, Eje.Y, 6);
                }
            else if (cont == "cartuchos")
                for (int i = 0; i < 12; i++)
                {
                    var p = new Vector3((i % 6 - 2.5f) * an * 0.14f, yt - 0.03f, (i / 6 - 0.5f) * fo * 0.4f);
                    c.Cilindro(Mat.Rojo, p, 0.038f, 0.13f, Eje.Y, 7);
                    c.Cilindro(Mat.Laton, p + new Vector3(0f, 0.08f, 0f), 0.04f, 0.03f, Eje.Y, 7);
                }
            else
                for (int i = 0; i < 10; i++) Bala(c, new Vector3((i - 4.5f) * an * 0.085f, yt - 0.05f, 0f), Vector3.forward, an * 0.032f, fo * 0.72f);
            });
            if (tapa == "bisagra")
            {
                var h = new Vector3(0f, yt, -fo * 0.5f);
                var t = c.NuevoGrupo("Tapa", h, Mov.Rota, Vector3.right, -105f);
                float alto = cont == "cohetes" ? al * 0.85f : cont == "granadas" ? 0.14f : 0.07f;
                c.En(t, () =>
                {
                    c.Caja(Mat.Acento, new Vector3(0f, yt + alto * 0.5f, 0f), new Vector3(an + 0.03f, alto, fo + 0.03f), 0.03f);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * an * 0.3f, yt + alto * 0.5f, 0f), new Vector3(0.06f, alto + 0.012f, fo + 0.045f), 0f));
                    for (int i = -1; i <= 1; i++) Bala(c, new Vector3(i * 0.07f, yt + alto + 0.012f, 0f), Vector3.forward, 0.025f, fo * 0.6f);
                });
            }
            else
            {
                float a = 72f * Mathf.Deg2Rad;
                var centro = new Vector3(0f, y > 0f ? y + Mathf.Sin(a) * fo * 0.5f : Mathf.Sin(a) * fo * 0.5f, fo * 0.5f + 0.05f + Mathf.Cos(a) * fo * 0.5f);
                var giro = new Vector3(72f, 0f, 0f);
                c.Caja(Mat.Acento, centro, new Vector3(an, 0.05f, fo), 0.012f, giro);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, centro + new Vector3(s * an * 0.3f, 0f, 0f), new Vector3(0.06f, 0.064f, fo + 0.012f), 0f, giro));
            }
        }

        static void Tambor(ConstructorDePieza c, float y)
        {
            var o = new Vector3(0f, y + 0.36f, 0f);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 0.07f, s * 0.14f), new Vector3(0.52f, 0.14f, 0.07f), 0.02f));
            c.Revolucion(Mat.Acento, o, Eje.Z, 16, new Vector2(0.27f, -0.2f), new Vector2(0.31f, -0.16f), new Vector2(0.31f, 0.16f), new Vector2(0.27f, 0.2f));
            c.Simetrico(s => c.Anillo(Mat.MetalOscuro, o + new Vector3(0f, 0f, s * 0.1f), 0.315f, 0.03f, Eje.Z, 16, 4));
            var tapa = c.NuevoGrupo("Tapa", o + new Vector3(0f, 0f, 0.2f), Mov.Rota, Vector3.forward, 120f);
            c.En(tapa, () =>
            {
                c.Cilindro(Mat.Metal, o + new Vector3(0f, 0f, 0.215f), 0.19f, 0.035f, Eje.Z, 14);
                c.Caja(Mat.Amarillo, o + new Vector3(0f, 0f, 0.245f), new Vector3(0.24f, 0.045f, 0.025f), 0.008f);
            });
            c.Caja(Mat.MetalOscuro, o + new Vector3(0.17f, 0.3f, 0f), new Vector3(0.14f, 0.1f, 0.26f), 0.02f);
            for (int i = 0; i < 12; i++)
            {
                float t = i / 11f;
                var p = o + new Vector3(0.2f + t * 0.42f, 0.36f + Mathf.Sin(t * 3.1f) * 0.09f - t * t * 0.55f, 0f);
                Bala(c, p, Vector3.forward, 0.028f, 0.19f);
            }
            c.Cable(Mat.Metal, 0.022f, 6, o + new Vector3(-0.2f, 0.22f, 0f), o + new Vector3(-0.14f, 0.45f, 0f), o + new Vector3(0.06f, 0.45f, 0f), o + new Vector3(0.1f, 0.28f, 0f));
        }
    }
}
