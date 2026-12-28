using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Chatarra y piezas saqueables. E: forma(monton|neumaticos|motor|estante|auto|volquete|banco|vigas|engranajes).
    [FamiliaMil("chatarra_y_piezas", "suministro")]
    public sealed class Familia_ChatarraYPiezas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "monton");
            if (forma == "monton")
            {
                c.Revolucion(Mat.Cuero, Vector3.zero, Eje.Y, 11, new Vector2(1.0f, 0f), new Vector2(0.72f, 0.2f), new Vector2(0.35f, 0.42f), new Vector2(0f, 0.55f));
                for (int i = 0; i < 16; i++)
                {
                    float g = i * 2.4f, r = 0.12f + (i % 5) * 0.16f, y = 0.55f - r * 0.5f;
                    var p = new Vector3(Mathf.Cos(g) * r, y, Mathf.Sin(g) * r);
                    var giro = new Vector3(c.Rango(-40f, 40f), c.Rango(0f, 180f), c.Rango(-40f, 40f));
                    var m = i % 3 == 0 ? Mat.Acento : i % 3 == 1 ? Mat.Metal : Mat.Acero;
                    if (i % 4 == 0) c.Barra(m, p, p + Quaternion.Euler(giro) * new Vector3(0f, 0.55f, 0f), 0.04f, 6);
                    else c.Caja(m, p, new Vector3(c.Rango(0.2f, 0.45f), 0.045f, c.Rango(0.15f, 0.35f)), 0f, giro);
                }
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => c.Anillo(Mat.Goma, new Vector3(0.6f, 0.3f, 0.35f), 0.2f, 0.11f, Eje.Z, 12, 6));
                c.Cable(Mat.Acero, 0.05f, 8, new Vector3(-0.3f, 0.3f, 0f), new Vector3(-0.55f, 0.75f, 0.1f), new Vector3(-0.3f, 0.95f, 0.15f));
            }
            else if (forma == "neumaticos")
            {
                for (int i = 0; i < 4; i++) if (i == 3) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Goma(c, new Vector3(-0.38f + (i % 2) * 0.03f, 0.13f + i * 0.25f, (i % 3 - 1) * 0.03f), Vector3.up, i == 3)); else Goma(c, new Vector3(-0.38f + (i % 2) * 0.03f, 0.13f + i * 0.25f, (i % 3 - 1) * 0.03f), Vector3.up, i == 3);
                for (int i = 0; i < 2; i++) Goma(c, new Vector3(0.45f, 0.13f + i * 0.25f, 0.1f), Vector3.up, false);
                Goma(c, new Vector3(0.45f, 0.4f, 0.55f), new Vector3(0f, 0.35f, 1f), true);
            }
            else if (forma == "motor")
            {
                for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * 0.48f, 0.05f, 0f), new Vector3(0.13f, 0.1f, 0.86f));
                for (int i = -2; i <= 2; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.12f, i * 0.19f), new Vector3(1.12f, 0.04f, 0.12f));
                c.Caja(Mat.Metal, new Vector3(0f, 0.32f, 0f), new Vector3(0.86f, 0.32f, 0.42f), 0.07f);
                var tapas = c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.57f, s * 0.15f), new Vector3(0.74f, 0.3f, 0.2f), 0.035f, new Vector3(s * 28f, 0f, 0f));
                    c.En(tapas, () => c.Caja(Mat.Acento, new Vector3(0f, 0.72f, s * 0.24f), new Vector3(0.76f, 0.1f, 0.22f), 0.035f, new Vector3(s * 28f, 0f, 0f)));
                    for (int i = 0; i < 3; i++) c.Cable(Mat.Cuero, 0.033f, 6, new Vector3(-0.25f + i * 0.25f, 0.6f, s * 0.25f), new Vector3(-0.25f + i * 0.25f, 0.45f, s * 0.38f), new Vector3(-0.15f + i * 0.25f, 0.25f, s * 0.36f));
                });
                c.Cilindro(Mat.Acero, new Vector3(0.48f, 0.34f, 0f), 0.17f, 0.09f, Eje.X, 12);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0.54f, 0.34f, 0f), 0.06f, 0.08f, Eje.X, 8);
                c.Cilindro(Mat.Acero, new Vector3(-0.05f, 0.76f, 0f), 0.13f, 0.12f, Eje.Y, 12);
            }
            else if (forma == "estante")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.Acento, new Vector3(sx * 0.76f, 0.95f, sz * 0.25f), new Vector3(0.06f, 1.9f, 0.06f))));
                for (int k = 0; k < 4; k++) c.Caja(Mat.Metal, new Vector3(0f, 0.15f + k * 0.55f, 0f), new Vector3(1.58f, 0.045f, 0.56f), 0.01f);
                for (int i = 0; i < 4; i++) c.Cilindro(Mat.Goma, new Vector3(-0.55f + i * 0.37f, 0.36f, 0f), 0.18f, 0.2f, Eje.X, 10);
                Engranaje(c, new Vector3(-0.45f, 0.92f, 0.05f), Eje.Z, 0.2f, Mat.Laton);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => c.Caja(Mat.Acento, new Vector3(0.1f, 0.85f, 0f), new Vector3(0.42f, 0.26f, 0.38f), 0.03f));
                for (int i = 0; i < 3; i++) c.Cilindro(Mat.Acero, new Vector3(0.44f + i * 0.11f, 0.89f, 0f), 0.045f, 0.34f, Eje.Y, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(-0.35f, 1.4f, 0f), new Vector3(0.5f, 0.24f, 0.36f), 0.05f);
                c.Anillo(Mat.Negro, new Vector3(0.35f, 1.31f, 0f), 0.18f, 0.06f, Eje.Y, 12, 4);
                c.Anillo(Mat.Negro, new Vector3(0.35f, 1.37f, 0f), 0.15f, 0.05f, Eje.Y, 12, 4);
                for (int i = 0; i < 3; i++) c.Barra(Mat.Acero, new Vector3(-0.7f, 1.86f + i * 0.015f, -0.15f + i * 0.14f), new Vector3(0.7f, 1.86f + i * 0.015f, -0.18f + i * 0.14f), 0.035f, 6);
            }
            else if (forma == "auto")
            {
                c.Simetrico(sz => c.Caja(Mat.Hormigon, new Vector3(0f, 0.12f, sz * 0.9f), new Vector3(1.3f, 0.24f, 0.28f), 0.04f));
                c.Perfil(Mat.Acento, new[] { new Vector2(-1.6f, 0.26f), new Vector2(1.5f, 0.26f), new Vector2(1.6f, 0.5f), new Vector2(1.45f, 0.75f), new Vector2(0.55f, 0.82f), new Vector2(-1.55f, 0.82f) }, 1.4f, 0f, 0.93f);
                // cabina sin vidrios: parantes y techo
                c.Simetrico(sx =>
                {
                    c.Barra(Mat.Acento, new Vector3(sx * 0.62f, 0.8f, 0.55f), new Vector3(sx * 0.55f, 1.32f, 0.15f), 0.045f, 5);
                    c.Barra(Mat.Acento, new Vector3(sx * 0.62f, 0.8f, -0.25f), new Vector3(sx * 0.55f, 1.32f, -0.25f), 0.045f, 5);
                    c.Barra(Mat.Acento, new Vector3(sx * 0.62f, 0.8f, -0.95f), new Vector3(sx * 0.55f, 1.32f, -0.7f), 0.05f, 5);
                    c.Simetrico(sz => c.Cilindro(Mat.Negro, new Vector3(sx * 0.71f, 0.45f, sz * 1.05f), 0.27f, 0.03f, Eje.X, 10));
                    c.Cilindro(Mat.MetalOscuro, new Vector3(sx * 0.74f, 0.45f, -1.05f), 0.1f, 0.1f, Eje.X, 8);
                    c.Caja(Mat.Negro, new Vector3(sx * 0.42f, 0.6f, 1.55f), new Vector3(0.24f, 0.13f, 0.08f), 0.02f);
                });
                c.Caja(Mat.Acento, new Vector3(0f, 1.35f, -0.28f), new Vector3(1.18f, 0.09f, 0.95f), 0.035f);
                var capo = c.NuevoGrupo("Capo", new Vector3(0f, 0.83f, 0.55f), Mov.Rota, Vector3.right, -55f);
                c.En(capo, () => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.845f, 1.0f), new Vector3(1.18f, 0.05f, 0.9f), 0.015f, new Vector3(4.5f, 0f, 0f)));
                c.Caja(Mat.Metal, new Vector3(0f, 0.79f, 1.0f), new Vector3(0.6f, 0.12f, 0.5f), 0.03f);
                Goma(c, new Vector3(1.1f, 0.13f, 0.4f), Vector3.up, false);
            }
            else if (forma == "volquete")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.55f, 0.07f, 0f), new Vector3(0.14f, 0.14f, 1.2f), 0.03f));
                c.Caja(Mat.Acento, new Vector3(0f, 0.18f, 0f), new Vector3(1.6f, 0.08f, 1.1f), 0.02f);
                c.Simetrico(s => c.Perfil(Mat.Acento, new[] { new Vector2(0.55f, 0.14f), new Vector2(0.7f, 0.95f), new Vector2(0.62f, 0.95f), new Vector2(0.48f, 0.14f) }, 1.75f));
                c.Perfil(Mat.Acento, new[] { new Vector2(-0.55f, 0.14f), new Vector2(-0.7f, 0.95f), new Vector2(-0.62f, 0.95f), new Vector2(-0.48f, 0.14f) }, 1.75f);
                c.Simetrico(s => c.Frente(Mat.Acento, new[] { new Vector2(s * 0.78f, 0.14f), new Vector2(s * 0.93f, 0.95f), new Vector2(s * 0.85f, 0.95f), new Vector2(s * 0.71f, 0.14f) }, 1.3f));
                c.Simetrico(s => c.Caja(Mat.Amarillo, new Vector3(0f, 0.96f, s * 0.66f), new Vector3(1.86f, 0.07f, 0.1f), 0.015f));
                for (int i = 0; i < 9; i++)
                {
                    var p = new Vector3((i % 3 - 1) * 0.45f + c.Rango(-0.1f, 0.1f), c.Rango(0.75f, 0.98f), (i / 3 - 1) * 0.32f);
                    var giro = new Vector3(c.Rango(-35f, 35f), c.Rango(0f, 180f), c.Rango(-35f, 35f));
                    c.Caja(i % 2 == 0 ? Mat.Metal : Mat.Cuero, p, new Vector3(0.45f, 0.08f, 0.26f), 0f, giro);
                }
                c.Barra(Mat.Acero, new Vector3(-0.5f, 0.5f, 0f), new Vector3(-1.05f, 1.45f, 0.2f), 0.05f, 7);
                c.Barra(Mat.Cuero, new Vector3(0.2f, 0.5f, -0.2f), new Vector3(0.75f, 1.35f, -0.4f), 0.06f, 7);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Engranaje(c, new Vector3(0.15f, 1.12f, 0.1f), Eje.Z, 0.26f, Mat.Acero));
            }
            else if (forma == "banco")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.87f, 0f), new Vector3(1.7f, 0.1f, 0.75f), 0.02f);
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(sx * 0.77f, 0.41f, sz * 0.3f), new Vector3(0.09f, 0.82f, 0.09f), 0.012f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.22f, 0f), new Vector3(1.55f, 0.05f, 0.55f));
                c.Caja(Mat.Acento, new Vector3(0f, 1.35f, -0.35f), new Vector3(1.7f, 0.86f, 0.05f), 0.01f);
                for (int i = 0; i < 3; i++)
                {
                    float x = -0.55f + i * 0.2f;
                    c.Barra(Mat.Acero, new Vector3(x, 1.2f, -0.3f), new Vector3(x, 1.6f - i * 0.06f, -0.3f), 0.025f, 6);
                    c.Anillo(Mat.Acero, new Vector3(x, 1.65f - i * 0.06f, -0.3f), 0.055f, 0.035f, Eje.Z, 8, 4);
                }
                Engranaje(c, new Vector3(0.45f, 1.42f, -0.29f), Eje.Z, 0.22f, Mat.Laton);
                // morsa
                c.Caja(Mat.Rojo, new Vector3(0.65f, 0.98f, 0.25f), new Vector3(0.2f, 0.12f, 0.16f), 0.025f);
                c.Simetrico(s => c.Caja(Mat.Rojo, new Vector3(0.65f, 1.09f, 0.25f + s * 0.07f), new Vector3(0.22f, 0.13f, 0.06f), 0.012f));
                c.Barra(Mat.Acero, new Vector3(0.65f, 1.0f, 0.35f), new Vector3(0.65f, 1.0f, 0.48f), 0.022f, 6);
                c.Barra(Mat.Acero, new Vector3(0.55f, 1.0f, 0.46f), new Vector3(0.75f, 1.0f, 0.46f), 0.014f, 5);
                c.En(c.NuevoGrupo("Pieza", Vector3.zero, Mov.Muestra), () =>
                {
                    c.Caja(Mat.LuzAmbar, new Vector3(0.2f, 0.95f, 0.1f), new Vector3(0.24f, 0.07f, 0.2f), 0.02f);
                });
                c.Cilindro(Mat.Metal, new Vector3(-0.35f, 1.03f, 0.05f), 0.11f, 0.3f, Eje.X, 10);
                c.Cilindro(Mat.Laton, new Vector3(-0.15f, 1.03f, 0.05f), 0.07f, 0.1f, Eje.X, 8);
                Goma(c, new Vector3(-0.3f, 0.38f, 0f), Vector3.up, false);
                c.Caja(Mat.Acento, new Vector3(0.35f, 0.38f, 0f), new Vector3(0.5f, 0.26f, 0.4f), 0.03f);
            }
            else if (forma == "vigas")
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.75f, 0.07f, 0f), new Vector3(0.14f, 0.14f, 1.1f), 0.025f));
                for (int i = 0; i < 3; i++) Viga(c, new Vector3(c.Rango(-0.12f, 0.12f), 0.24f, -0.32f + i * 0.32f), 2.3f);
                for (int i = 0; i < 2; i++) Viga(c, new Vector3(c.Rango(-0.2f, 0.2f), 0.44f, -0.16f + i * 0.32f), 2.1f);
                for (int i = 0; i < 3; i++) c.Tubo(Mat.Metal, new Vector3(c.Rango(-0.2f, 0.2f), 0.63f, -0.24f + i * 0.21f), 0.1f, 0.072f, 1.9f, Eje.X, 9);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => c.Tubo(Mat.Cuero, new Vector3(0f, 0.8f, -0.13f), 0.1f, 0.072f, 1.7f, Eje.X, 9));
                c.Cable(Mat.Acero, 0.016f, 5, new Vector3(-0.3f, 0.1f, 0.47f), new Vector3(-0.3f, 0.74f, 0.25f), new Vector3(-0.3f, 0.92f, -0.13f), new Vector3(-0.3f, 0.6f, -0.45f), new Vector3(-0.3f, 0.1f, -0.47f));
            }
            else
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.04f, 0f), new Vector3(1.3f, 0.08f, 1.0f), 0.02f);
                Engranaje(c, new Vector3(-0.2f, 0.17f, 0f), Eje.Y, 0.46f, Mat.Acento);
                Engranaje(c, new Vector3(-0.15f, 0.32f, 0.02f), Eje.Y, 0.3f, Mat.Acero);
                c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Engranaje(c, new Vector3(0.45f, 0.45f, -0.15f), Eje.Z, 0.37f, Mat.Laton));
                Engranaje(c, new Vector3(0.38f, 0.17f, 0.3f), Eje.Y, 0.2f, Mat.Acero);
                c.Barra(Mat.Acero, new Vector3(-0.25f, 0.3f, 0f), new Vector3(-0.55f, 1.0f, -0.1f), 0.05f, 8);
                c.Cilindro(Mat.Metal, new Vector3(-0.53f, 0.95f, -0.09f), 0.09f, 0.1f, Eje.Y, 8);
                c.Anillo(Mat.MetalOscuro, new Vector3(0.45f, 0.13f, -0.35f), 0.17f, 0.09f, Eje.Y, 12, 5);
            }
        }

        static void Goma(ConstructorDePieza c, Vector3 p, Vector3 eje, bool llanta)
        {
            c.Revolucion(Mat.Goma, p, eje, 12, new Vector2(0.2f, -0.12f), new Vector2(0.33f, -0.12f), new Vector2(0.37f, -0.06f), new Vector2(0.37f, 0.06f), new Vector2(0.33f, 0.12f), new Vector2(0.2f, 0.12f), new Vector2(0.2f, -0.12f));
            if (llanta) c.Revolucion(Mat.Acero, p, eje, 10, new Vector2(0.21f, -0.07f), new Vector2(0.21f, 0.07f), new Vector2(0.07f, 0.04f), new Vector2(0.07f, 0.13f));
        }

        static void Engranaje(ConstructorDePieza c, Vector3 p, Eje eje, float r, Mat m)
        {
            c.Cilindro(m, p, r * 0.82f, 0.1f, eje, 12);
            c.Cilindro(Mat.MetalOscuro, p, r * 0.25f, 0.16f, eje, 8);
            for (int i = 0; i < 8; i++)
            {
                float g = i * Mathf.PI * 0.25f, a = g * Mathf.Rad2Deg;
                var q = eje == Eje.Y ? new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)) : new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f);
                c.Caja(m, p + q * (r * 0.9f), eje == Eje.Y ? new Vector3(r * 0.24f, 0.1f, r * 0.22f) : new Vector3(r * 0.24f, r * 0.22f, 0.1f), 0f, eje == Eje.Y ? new Vector3(0f, -a, 0f) : new Vector3(0f, 0f, a));
            }
        }

        static void Viga(ConstructorDePieza c, Vector3 p, float l)
        {
            c.Caja(Mat.Acento, p, new Vector3(l, 0.17f, 0.045f));
            c.Simetrico(s => c.Caja(Mat.Acento, p + new Vector3(0f, s * 0.085f, 0f), new Vector3(l, 0.035f, 0.18f)));
        }
    }
}
