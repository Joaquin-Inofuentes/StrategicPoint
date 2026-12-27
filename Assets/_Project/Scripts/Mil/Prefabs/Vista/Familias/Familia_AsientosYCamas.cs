using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Camas, camillas, bancos y sillas. E: tipo(catre|litera|camilla|rodante|banco|director|hamaca|saco|sillon|articulada), suero, manta, mochila, respaldo.
    [FamiliaMil("asientos_y_camas", "desplegables")]
    public sealed class Familia_AsientosYCamas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "catre");
            var color = Mat.Acento;
            float xl = 0.5f, yl = 0.4f;   // costado libre y altura del lecho (para accesorios)

            void Almohada(float y, float z, float an) => c.Caja(Mat.Blanco, new Vector3(0f, y, z), new Vector3(an, 0.11f, 0.34f), 0.045f);
            void Manta(float y, float z, float an, float largo)
            {
                var g = c.NuevoGrupo("Manta" + Mathf.RoundToInt(y * 100f), new Vector3(0f, y, z), Mov.Desliza, Vector3.back, -0.25f);
                c.En(g, () =>
                {
                    c.Caja(Mat.Rojo, new Vector3(0f, y, z), new Vector3(an, 0.07f, largo), 0.028f);
                    c.Caja(Mat.Blanco, new Vector3(0f, y + 0.008f, z - largo * 0.5f + 0.09f), new Vector3(an + 0.012f, 0.072f, 0.13f), 0.022f);
                });
            }

            if (tipo == "catre")
            {
                c.Caja(color, new Vector3(0f, 0.4f, 0f), new Vector3(0.82f, 0.07f, 1.95f), 0.025f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.43f, 0.4f, -1.02f), new Vector3(s * 0.43f, 0.4f, 1.02f), 0.03f, 8));
                for (int i = -1; i <= 1; i++)
                {
                    float z = i * 0.82f;
                    c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 0.42f, 0.4f, z), new Vector3(-s * 0.36f, 0f, z), 0.025f, 7));
                }
                Almohada(0.48f, 0.74f, 0.55f);
                if (f.Si("manta")) Manta(0.465f, -0.38f, 0.87f, 1.05f);
                else c.Cilindro(Mat.Verde, new Vector3(0f, 0.55f, -0.75f), 0.13f, 0.72f, Eje.X, 12);
            }
            else if (tipo == "litera")
            {
                c.Simetrico(sx => c.Simetrico(sz => { c.Barra(color, new Vector3(sx * 0.46f, 0f, sz * 1f), new Vector3(sx * 0.46f, 1.75f, sz * 1f), 0.04f, 8); c.Esfera(Mat.Laton, new Vector3(sx * 0.46f, 1.78f, sz * 1f), 0.055f, 8, 4); }));
                foreach (float y in new[] { 0.36f, 1.22f })
                {
                    c.Caja(color, new Vector3(0f, y - 0.05f, 0f), new Vector3(0.96f, 0.07f, 2.02f), 0.015f);
                    c.Caja(Mat.Tela, new Vector3(0f, y + 0.05f, 0f), new Vector3(0.86f, 0.15f, 1.9f), 0.05f);
                    Almohada(y + 0.16f, 0.7f, 0.6f);
                    Manta(y + 0.14f, -0.4f, 0.9f, 1.05f);
                    c.Simetrico(sz => c.Barra(color, new Vector3(-0.46f, y + 0.27f, sz * 1f), new Vector3(0.46f, y + 0.27f, sz * 1f), 0.025f, 7));
                }
                c.Barra(color, new Vector3(-0.46f, 1.5f, -0.4f), new Vector3(-0.46f, 1.5f, 1f), 0.028f, 7);
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(0.52f, 0f, -0.55f + s * 0.18f), new Vector3(0.52f, 1.4f, -0.55f + s * 0.18f), 0.022f, 7));
                c.Repetir(4, i => c.Barra(Mat.Metal, new Vector3(0.52f, 0.27f + i * 0.31f, -0.73f), new Vector3(0.52f, 0.27f + i * 0.31f, -0.37f), 0.02f, 6));
                xl = 0.55f; yl = 1.2f;
            }
            else if (tipo == "camilla")
            {
                c.Caja(color, new Vector3(0f, 0.2f, 0f), new Vector3(0.6f, 0.045f, 1.8f), 0.015f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * 0.33f, 0.2f, -1.2f), new Vector3(s * 0.33f, 0.2f, 1.2f), 0.028f, 8);
                    c.Simetrico(sz => c.Barra(Mat.Goma, new Vector3(s * 0.33f, 0.2f, sz * 1.02f), new Vector3(s * 0.33f, 0.2f, sz * 1.26f), 0.04f, 8));
                    c.Simetrico(sz => c.Cable(Mat.MetalOscuro, 0.022f, 6, new Vector3(s * 0.33f, 0.2f, sz * 0.72f), new Vector3(s * 0.33f, 0.022f, sz * 0.72f), new Vector3(s * 0.33f, 0.022f, sz * 0.52f)));
                });
                c.Cuna(Mat.Tela, new Vector3(0f, 0.28f, 0.72f), new Vector3(0.5f, 0.13f, 0.36f), new Vector3(0f, 180f, 0f));
                c.Simetrico(sz => c.Caja(Mat.Negro, new Vector3(0f, 0.23f, sz * 0.35f), new Vector3(0.68f, 0.03f, 0.09f), 0.006f));
                c.Caja(Mat.Rojo, new Vector3(0f, 0.228f, 0f), new Vector3(0.34f, 0.012f, 0.11f));
                c.Caja(Mat.Rojo, new Vector3(0f, 0.229f, 0f), new Vector3(0.11f, 0.012f, 0.34f));
                xl = 0.4f; yl = 0.2f;
            }
            else if (tipo == "rodante")
            {
                c.Caja(Mat.Acero, new Vector3(0f, 0.68f, 0f), new Vector3(0.72f, 0.06f, 1.9f), 0.015f);
                c.Caja(color, new Vector3(0f, 0.77f, -0.2f), new Vector3(0.66f, 0.13f, 1.45f), 0.045f);
                var resp = c.NuevoGrupo("Respaldo", new Vector3(0f, 0.74f, 0.52f), Mov.Rota, Vector3.right, -35f);
                c.En(resp, () => { c.Caja(color, new Vector3(0f, 0.83f, 0.74f), new Vector3(0.66f, 0.12f, 0.5f), 0.045f, new Vector3(-18f, 0f, 0f)); c.Caja(Mat.Blanco, new Vector3(0f, 0.95f, 0.8f), new Vector3(0.46f, 0.1f, 0.28f), 0.04f, new Vector3(-18f, 0f, 0f)); });
                c.Simetrico(s =>
                {
                    c.Simetrico(sz =>
                    {
                        c.Barra(Mat.Metal, new Vector3(s * 0.3f, 0.18f, sz * 0.75f), new Vector3(s * 0.3f, 0.66f, sz * 0.75f), 0.028f, 8);
                        c.Cilindro(Mat.Goma, new Vector3(s * 0.3f, 0.1f, sz * 0.75f), 0.1f, 0.06f, Eje.X, 10);
                        c.Cilindro(Mat.Acero, new Vector3(s * 0.3f, 0.1f, sz * 0.75f), 0.035f, 0.09f, Eje.X, 6);
                    });
                    c.Barra(Mat.Metal, new Vector3(s * 0.3f, 0.3f, -0.75f), new Vector3(s * 0.3f, 0.3f, 0.75f), 0.022f, 7);
                    c.Cable(Mat.Acero, 0.018f, 6, new Vector3(s * 0.38f, 0.68f, -0.55f), new Vector3(s * 0.38f, 0.93f, -0.45f), new Vector3(s * 0.38f, 0.93f, 0.25f), new Vector3(s * 0.38f, 0.68f, 0.35f));
                });
                c.Caja(Mat.Oliva, new Vector3(0f, 0.38f, 0f), new Vector3(0.5f, 0.16f, 0.6f), 0.03f);
                xl = 0.46f; yl = 0.8f;
            }
            else if (tipo == "banco")
            {
                c.Repetir(3, i => c.Caja(color, new Vector3(0f, 0.45f, -0.14f + i * 0.14f), new Vector3(1.8f, 0.05f, 0.125f), 0.012f));
                c.Simetrico(s =>
                {
                    c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.28f, 0f), new Vector2(-0.18f, 0f), new Vector2(-0.12f, 0.35f), new Vector2(0.12f, 0.35f), new Vector2(0.18f, 0f), new Vector2(0.28f, 0f), new Vector2(0.21f, 0.43f), new Vector2(-0.21f, 0.43f) }, 0.09f, s * 0.72f);
                    if (f.Si("respaldo")) c.Barra(Mat.MetalOscuro, new Vector3(s * 0.72f, 0.4f, -0.2f), new Vector3(s * 0.72f, 0.96f, -0.34f), 0.035f, 8);
                });
                if (f.Si("respaldo")) c.Repetir(2, i => c.Caja(color, new Vector3(0f, 0.68f + i * 0.19f, -0.235f - i * 0.047f), new Vector3(1.8f, 0.14f, 0.045f), 0.012f, new Vector3(-14f, 0f, 0f)));
                c.Caja(Mat.Laton, new Vector3(0f, 0.87f, -0.24f), new Vector3(0.26f, 0.07f, 0.03f), 0.008f, new Vector3(-14f, 0f, 0f));
                c.Simetrico(s => c.Repetir(3, i => c.Cilindro(Mat.Acero, new Vector3(s * 0.72f, 0.478f, -0.14f + i * 0.14f), 0.018f, 0.012f, Eje.Y, 6)));
                xl = 0.95f; yl = 0.47f;
            }
            else if (tipo == "director")
            {
                c.Simetrico(s =>
                {
                    c.Simetrico(k => c.Barra(Mat.Madera, new Vector3(s * 0.28f, 0f, k * 0.24f), new Vector3(s * 0.28f, 0.5f, -k * 0.2f), 0.025f, 7));
                    c.Barra(Mat.Madera, new Vector3(s * 0.3f, 0.46f, -0.22f), new Vector3(s * 0.3f, 1f, -0.3f), 0.026f, 7);
                    c.Caja(Mat.Madera, new Vector3(s * 0.31f, 0.68f, -0.01f), new Vector3(0.07f, 0.04f, 0.52f), 0.012f);
                    c.Barra(Mat.Madera, new Vector3(s * 0.29f, 0.48f, 0.2f), new Vector3(s * 0.31f, 0.68f, 0.2f), 0.022f, 6);
                });
                c.Caja(color, new Vector3(0f, 0.49f, 0f), new Vector3(0.56f, 0.04f, 0.45f), 0.012f);
                c.Caja(color, new Vector3(0f, 0.87f, -0.28f), new Vector3(0.62f, 0.2f, 0.035f), 0.01f, new Vector3(-8f, 0f, 0f));
                xl = 0.36f; yl = 0.51f;
            }
            else if (tipo == "hamaca")
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MaderaOscura, new Vector3(0f, 0f, s * 1.45f), new Vector3(0f, 1.25f, s * 1.55f), 0.055f, 9);
                    c.Barra(Mat.MaderaOscura, new Vector3(-0.45f, 0.04f, s * 1.45f), new Vector3(0.45f, 0.04f, s * 1.45f), 0.045f, 8);
                    c.Barra(Mat.Arena, new Vector3(0f, 1.18f, s * 1.54f), new Vector3(0f, 0.8f, s * 1f), 0.018f, 6);
                    c.Barra(Mat.MaderaOscura, new Vector3(-0.38f, 0.8f, s * 1f), new Vector3(0.38f, 0.8f, s * 1f), 0.028f, 7);
                });
                c.Barra(Mat.MaderaOscura, new Vector3(0f, 0.05f, -1.45f), new Vector3(0f, 0.05f, 1.45f), 0.05f, 8);
                var tela = c.NuevoGrupo("Tela", new Vector3(0f, 0.8f, 0f), Mov.Rota, Vector3.forward, 14f);
                c.En(tela, () =>
                {
                    var y = new[] { 0.8f, 0.58f, 0.46f, 0.43f, 0.46f, 0.58f, 0.8f };
                    for (int i = 0; i < 6; i++)
                    {
                        float z = -1f + i / 3f; var m = i % 2 == 0 ? color : Mat.Blanco;
                        c.Perfil(m, new[] { new Vector2(z, y[i]), new Vector2(z + 0.34f, y[i + 1]), new Vector2(z + 0.34f, y[i + 1] + 0.04f), new Vector2(z, y[i] + 0.04f) }, 0.78f);
                    }
                    c.Caja(Mat.Tela, new Vector3(0f, 0.58f, 0.62f), new Vector3(0.48f, 0.1f, 0.26f), 0.04f, new Vector3(-24f, 0f, 0f));
                });
                xl = 0.5f; yl = 0.5f;
            }
            else if (tipo == "saco")
            {
                c.Planta(Mat.Tela, new[] { new Vector2(-0.48f, -1.05f), new Vector2(0.48f, -1.05f), new Vector2(0.48f, 1.05f), new Vector2(-0.48f, 1.05f) }, 0.05f, 0.025f, 0.96f);
                c.Planta(color, new[] { new Vector2(-0.22f, -0.95f), new Vector2(0.22f, -0.95f), new Vector2(0.4f, 0.25f), new Vector2(0.38f, 0.62f), new Vector2(-0.38f, 0.62f), new Vector2(-0.4f, 0.25f) }, 0.19f, 0.14f, 0.82f);
                c.Planta(Mat.Negro, new[] { new Vector2(-0.33f, 0.5f), new Vector2(0.33f, 0.5f), new Vector2(0.22f, 0.63f), new Vector2(-0.22f, 0.63f) }, 0.015f, 0.238f);
                c.Barra(Mat.Negro, new Vector3(0.02f, 0.238f, -0.8f), new Vector3(0.02f, 0.238f, 0.5f), 0.012f, 5);
                c.Caja(Mat.Blanco, new Vector3(0f, 0.14f, 0.84f), new Vector3(0.52f, 0.17f, 0.3f), 0.07f);
                c.Simetrico(s =>
                {
                    float x = 0.66f + s * 0.09f;   // par de botas al costado
                    c.Caja(Mat.Negro, new Vector3(x, 0.02f, -0.45f), new Vector3(0.14f, 0.04f, 0.32f), 0.012f);
                    c.Caja(Mat.Cuero, new Vector3(x, 0.08f, -0.43f), new Vector3(0.125f, 0.1f, 0.27f), 0.045f);
                    c.Cilindro(Mat.Cuero, new Vector3(x, 0.2f, -0.52f), 0.062f, 0.2f, Eje.Y, 8);
                });
                xl = 0.55f; yl = 0.1f;
            }
            else if (tipo == "sillon")
            {
                c.Caja(color, new Vector3(0f, 0.28f, 0f), new Vector3(0.82f, 0.32f, 0.82f), 0.07f);
                c.Caja(Mat.Cuero, new Vector3(0f, 0.49f, 0.06f), new Vector3(0.66f, 0.14f, 0.68f), 0.06f);
                c.Caja(color, new Vector3(0f, 0.78f, -0.36f), new Vector3(0.82f, 0.8f, 0.22f), 0.1f, new Vector3(-9f, 0f, 0f));
                c.Simetrico(s => { c.Caja(color, new Vector3(s * 0.47f, 0.48f, 0.02f), new Vector3(0.18f, 0.42f, 0.84f), 0.07f); c.Cilindro(color, new Vector3(s * 0.47f, 0.7f, 0.02f), 0.11f, 0.86f, Eje.Z, 10); });
                c.Simetrico(sx => c.Simetrico(sz => c.Cono(Mat.MaderaOscura, new Vector3(sx * 0.44f, 0.065f, sz * 0.33f), 0.03f, 0.055f, 0.13f, Eje.Y, 8)));
                c.Caja(Mat.Tela, new Vector3(0.12f, 0.67f, -0.18f), new Vector3(0.34f, 0.3f, 0.12f), 0.055f, new Vector3(-14f, 0f, 14f));
                xl = 0.6f; yl = 0.56f;
            }
            else // cama articulada de hospital
            {
                c.Caja(Mat.Acero, new Vector3(0f, 0.45f, 0f), new Vector3(0.94f, 0.1f, 2.05f), 0.025f);
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.Acero, new Vector3(sx * 0.4f, 0.2f, sz * 0.92f), new Vector3(0.09f, 0.4f, 0.09f), 0.02f)));
                c.Simetrico(sz =>
                {
                    float al = sz > 0f ? 1.12f : 0.9f;
                    c.Caja(color, new Vector3(0f, al - 0.18f, sz * 1.07f), new Vector3(0.98f, 0.34f, 0.06f), 0.025f);
                    c.Simetrico(sx => c.Barra(Mat.Acero, new Vector3(sx * 0.46f, 0.45f, sz * 1.07f), new Vector3(sx * 0.46f, al, sz * 1.07f), 0.025f, 7));
                });
                c.Caja(Mat.Blanco, new Vector3(0f, 0.57f, -0.35f), new Vector3(0.86f, 0.16f, 1.3f), 0.05f);
                var resp = c.NuevoGrupo("Respaldo", new Vector3(0f, 0.55f, 0.32f), Mov.Rota, Vector3.right, -25f);
                c.En(resp, () => { c.Caja(Mat.Blanco, new Vector3(0f, 0.72f, 0.65f), new Vector3(0.86f, 0.15f, 0.72f), 0.05f, new Vector3(-24f, 0f, 0f)); c.Caja(Mat.Blanco, new Vector3(0f, 0.95f, 0.82f), new Vector3(0.55f, 0.12f, 0.3f), 0.05f, new Vector3(-24f, 0f, 0f)); });
                Manta(0.66f, -0.45f, 0.9f, 1.1f);
                xl = 0.58f; yl = 0.65f;
            }

            if (f.Si("suero"))
            {
                var b = new Vector3(-xl - 0.22f, 0f, 0.6f);
                c.Repetir(4, i => { float a = i * Mathf.PI * 0.5f + 0.78f; c.Barra(Mat.MetalOscuro, b + new Vector3(Mathf.Cos(a) * 0.22f, 0.02f, Mathf.Sin(a) * 0.22f), b + Vector3.up * 0.1f, 0.018f, 6); });
                c.Barra(Mat.Acero, b + Vector3.up * 0.08f, b + Vector3.up * 1.7f, 0.018f, 8);
                c.Barra(Mat.Acero, b + new Vector3(-0.13f, 1.7f, 0f), b + new Vector3(0.13f, 1.7f, 0f), 0.014f, 6);
                c.Caja(Mat.Vidrio, b + new Vector3(0.11f, 1.54f, 0f), new Vector3(0.11f, 0.22f, 0.06f), 0.025f);
                c.Cable(Mat.Rojo, 0.009f, 5, b + new Vector3(0.11f, 1.43f, 0f), b + new Vector3(0.14f, yl + 0.35f, 0f), new Vector3(-xl + 0.15f, yl + 0.13f, 0.3f));
            }
            if (f.Si("mochila"))
            {
                var p = new Vector3(xl + 0.28f, 0.26f, -0.35f);
                c.Caja(Mat.Oliva, p, new Vector3(0.34f, 0.52f, 0.28f), 0.09f);
                c.Caja(Mat.Tela, p + new Vector3(0f, -0.1f, 0.15f), new Vector3(0.24f, 0.2f, 0.09f), 0.035f);
                c.Cilindro(Mat.Arena, p + Vector3.up * 0.33f, 0.09f, 0.42f, Eje.X, 10);
            }
            if (f.Si("mesita"))
            {
                var p = new Vector3(xl + 0.3f, 0f, 0.55f);
                c.Caja(Mat.Madera, p + Vector3.up * 0.25f, new Vector3(0.4f, 0.5f, 0.4f), 0.025f);
                c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.52f, 0.08f, 0.04f, Eje.Y, 8);
                c.Cilindro(Mat.LuzAmbar, p + Vector3.up * 0.62f, 0.06f, 0.16f, Eje.Y, 8);
                c.Cono(Mat.MetalOscuro, p + Vector3.up * 0.74f, 0.09f, 0.03f, 0.08f, Eje.Y, 8);
            }
        }
    }
}
