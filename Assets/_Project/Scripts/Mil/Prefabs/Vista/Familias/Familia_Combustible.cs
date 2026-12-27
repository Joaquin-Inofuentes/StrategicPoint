using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Combustible. E: forma(surtidor|estacion|bidones|tambor|piramide|pallet|tanque|vejiga|carro), bomba(0|1).
    [FamiliaMil("combustible", "suministro")]
    public sealed class Familia_Combustible : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string forma = f.Texto("forma", "surtidor");
            if (forma == "surtidor")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.08f, 0f), new Vector3(0.9f, 0.16f, 0.7f), 0.035f);
                Surtidor(c, new Vector3(0f, 0.16f, 0f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.66f, 0f), 0.07f, 0.1f, Eje.Y, 8);
                c.Esfera(Mat.LuzAmbar, new Vector3(0f, 1.87f, 0f), 0.19f, 12, 7);
            }
            else if (forma == "estacion")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.07f, 0f), new Vector3(2.6f, 0.14f, 1.1f), 0.035f);
                c.Simetrico(s => Surtidor(c, new Vector3(s * 0.65f, 0.14f, 0f)));
                c.Cilindro(Mat.Metal, new Vector3(0f, 1.3f, 0f), 0.09f, 2.4f, Eje.Y, 10);
                c.Caja(Mat.Blanco, new Vector3(0f, 2.55f, 0f), new Vector3(3.0f, 0.18f, 1.8f), 0.05f);
                c.Caja(Mat.Acento, new Vector3(0f, 2.55f, 0f), new Vector3(3.04f, 0.08f, 1.84f));
            }
            else if (forma == "bidones")
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.03f, 0f), new Vector3(0.82f, 0.06f, 1.0f), 0.015f);
                for (int i = 0; i < 6; i++) Bidon(c, new Vector3((i % 3 - 1) * 0.25f, 0.06f, (i / 3 - 0.5f) * 0.46f));
                for (int i = 0; i < 2; i++) if (i == 1) c.En(c.NuevoGrupo("Tomado", Vector3.zero, Mov.Oculta), () => Bidon(c, new Vector3((i - 0.5f) * 0.25f, 0.66f, -0.02f))); else Bidon(c, new Vector3((i - 0.5f) * 0.25f, 0.66f, -0.02f));
            }
            else if (forma == "tambor")
            {
                Tambor(c, Vector3.zero, Eje.Y, Mat.Acento);
                if (f.Si("bomba"))
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0.1f, 1.05f, 0f), 0.04f, 0.34f, Eje.Y, 8);
                    c.Cilindro(Mat.Rojo, new Vector3(0.1f, 1.19f, 0f), 0.09f, 0.14f, Eje.Y, 10);
                    var m = c.NuevoGrupo("Manivela", new Vector3(0.1f, 1.2f, 0.1f), Mov.Rota, Vector3.forward, 360f);
                    c.En(m, () => c.Cable(Mat.Metal, 0.022f, 6, new Vector3(0.1f, 1.2f, 0.07f), new Vector3(0.1f, 1.2f, 0.14f), new Vector3(0.28f, 1.34f, 0.14f), new Vector3(0.28f, 1.34f, 0.24f)));
                    c.Cable(Mat.Negro, 0.028f, 6, new Vector3(0.02f, 1.22f, 0f), new Vector3(-0.25f, 1.4f, 0f), new Vector3(-0.48f, 1.1f, 0.05f), new Vector3(-0.46f, 0.55f, 0.2f), new Vector3(-0.33f, 0.62f, 0.3f));
                    c.Barra(Mat.Laton, new Vector3(-0.33f, 0.62f, 0.3f), new Vector3(-0.28f, 0.82f, 0.36f), 0.035f, 6);
                }
            }
            else if (forma == "piramide")
            {
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.28f, 0.06f, 0f), new Vector3(0.12f, 0.12f, 2.1f)));
                Vector3[] p = { new Vector3(0f, 0.41f, -0.62f), new Vector3(0f, 0.41f, 0f), new Vector3(0f, 0.41f, 0.62f), new Vector3(0f, 0.94f, -0.31f), new Vector3(0f, 0.94f, 0.31f), new Vector3(0f, 1.47f, 0f) };
                for (int i = 0; i < p.Length; i++) Tambor(c, p[i], Eje.X, i == 5 ? Mat.Rojo : Mat.Acento);
                c.En(c.NuevoGrupo("Mecha", Vector3.zero, Mov.Muestra), () =>
                {
                    c.Cable(Mat.Negro, 0.018f, 5, new Vector3(0f, 1.47f, 0.2f), new Vector3(0.45f, 1.2f, 0.55f), new Vector3(0.6f, 0.04f, 1.0f));
                    c.Esfera(Mat.LuzAmbar, new Vector3(0.6f, 0.08f, 1.0f), 0.08f, 6, 3);
                });
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.28f, 0.19f, 0.93f), new Vector3(0.12f, 0.18f, 0.12f)));
                c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(s * 0.28f, 0.19f, -0.93f), new Vector3(0.12f, 0.18f, 0.12f)));
            }
            else if (forma == "pallet")
            {
                for (int i = -1; i <= 1; i++) c.Caja(Mat.MaderaOscura, new Vector3(i * 0.6f, 0.05f, 0f), new Vector3(0.14f, 0.1f, 1.36f));
                for (int i = -2; i <= 2; i++) c.Caja(Mat.Madera, new Vector3(0f, 0.12f, i * 0.31f), new Vector3(1.38f, 0.04f, 0.18f));
                c.Simetrico(sx => c.Simetrico(sz => { if (sx < 0f || sz < 0f) Tambor(c, new Vector3(sx * 0.34f, 0.14f, sz * 0.34f), Eje.Y, Mat.Acento); }));
                Tambor(c, new Vector3(0.72f, 0f, 0.72f), Eje.Y, Mat.Rojo);
                var flejes = c.NuevoGrupo("Flejes", Vector3.zero, Mov.Oculta);
                for (int k = 0; k < 2; k++)
                {
                    float y = 0.45f + k * 0.34f;
                    c.En(flejes, () => c.Cable(Mat.Amarillo, 0.02f, 5, new Vector3(-0.66f, y, -0.66f), new Vector3(0.66f, y, -0.66f), new Vector3(0.66f, y, -0.2f), new Vector3(-0.2f, y, 0.66f), new Vector3(-0.66f, y, 0.66f), new Vector3(-0.66f, y, -0.66f)));
                }
            }
            else if (forma == "tanque")
            {
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Hormigon, new Vector3(s * 0.65f, 0.3f, 0f), new Vector3(0.24f, 0.6f, 0.76f), 0.05f);
                    c.Anillo(Mat.MetalOscuro, new Vector3(s * 0.65f, 0.97f, 0f), 0.47f, 0.06f, Eje.X, 14, 4);
                });
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.97f, 0f), Eje.X, 14, new Vector2(0f, -1.12f), new Vector2(0.3f, -1.07f), new Vector2(0.46f, -0.92f), new Vector2(0.46f, 0.92f), new Vector2(0.3f, 1.07f), new Vector2(0f, 1.12f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0.3f, 1.47f, 0f), 0.14f, 0.12f, Eje.Y, 10);
                c.Cable(Mat.Metal, 0.03f, 6, new Vector3(-0.4f, 1.4f, 0f), new Vector3(-0.4f, 1.7f, 0f), new Vector3(-0.25f, 1.7f, 0f));
                var rueda = c.NuevoGrupo("Valvula", new Vector3(-0.22f, 1.7f, 0f), Mov.Rota, Vector3.right, 270f);
                c.En(rueda, () =>
                {
                    c.Anillo(Mat.Rojo, new Vector3(-0.22f, 1.7f, 0f), 0.11f, 0.035f, Eje.X, 10, 4);
                    c.Barra(Mat.Rojo, new Vector3(-0.22f, 1.59f, 0f), new Vector3(-0.22f, 1.81f, 0f), 0.012f, 5);
                });
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.97f, 0.455f), new Vector3(0.4f, 0.26f, 0.03f), 0.008f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.97f, 0.478f), new Vector3(0.1f, 0.16f, 0.015f), 0f, new Vector3(0f, 0f, 30f));
                c.Cable(Mat.Negro, 0.035f, 6, new Vector3(0.9f, 0.62f, 0.15f), new Vector3(0.95f, 0.25f, 0.45f), new Vector3(0.4f, 0.05f, 0.62f), new Vector3(0.05f, 0.35f, 0.52f));
                c.Barra(Mat.Laton, new Vector3(0.05f, 0.35f, 0.52f), new Vector3(0f, 0.6f, 0.5f), 0.045f, 6);
            }
            else if (forma == "vejiga")
            {
                c.Caja(Mat.Arena, new Vector3(0f, 0.025f, 0f), new Vector3(2.5f, 0.05f, 1.9f), 0.015f);
                c.Casco(Mat.Acento, 0f, (-0.8f, 1.5f, 0.05f, 0.18f, 0.3f), (-0.55f, 1.9f, 0.05f, 0.55f, 0.3f), (0f, 2.0f, 0.05f, 0.66f, 0.32f), (0.55f, 1.9f, 0.05f, 0.55f, 0.3f), (0.8f, 1.5f, 0.05f, 0.18f, 0.3f));
                c.Simetrico(s => c.Simetrico(k => c.Barra(Mat.MetalOscuro, new Vector3(s * 1.15f, 0f, k * 0.85f), new Vector3(s * 1.15f, 0.34f, k * 0.85f), 0.035f, 6)));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.69f, 0f), 0.14f, 0.09f, Eje.Y, 10);
                c.Cable(Mat.Negro, 0.04f, 6, new Vector3(0f, 0.68f, 0f), new Vector3(0.45f, 0.75f, 0.3f), new Vector3(0.7f, 0.45f, 0.75f), new Vector3(0.8f, 0.1f, 1.0f), new Vector3(1.3f, 0.09f, 0.9f));
                c.Caja(Mat.Rojo, new Vector3(1.36f, 0.19f, 0.88f), new Vector3(0.3f, 0.28f, 0.36f), 0.05f);
                c.En(c.NuevoGrupo("Testigo", Vector3.zero, Mov.Muestra), () => c.Esfera(Mat.LuzVerde, new Vector3(1.36f, 0.38f, 0.88f), 0.06f, 8, 4));
            }
            else
            {
                c.Rueda("rueda_i", new Vector3(-0.56f, 0.3f, 0f), 0.3f, 0.16f, Mat.Goma, Mat.Metal, 12);
                c.Rueda("rueda_d", new Vector3(0.56f, 0.3f, 0f), 0.3f, 0.16f, Mat.Goma, Mat.Metal, 12);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.42f, 0f), new Vector3(0.84f, 0.1f, 1.3f), 0.025f);
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.82f, 0f), Eje.Z, 14, new Vector2(0f, -0.75f), new Vector2(0.28f, -0.7f), new Vector2(0.38f, -0.56f), new Vector2(0.38f, 0.56f), new Vector2(0.28f, 0.7f), new Vector2(0f, 0.75f));
                c.Simetrico(s => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.82f, s * 0.35f), 0.385f, 0.045f, Eje.Z, 14, 4));
                c.Cilindro(Mat.Rojo, new Vector3(0f, 1.23f, 0f), 0.1f, 0.12f, Eje.Y, 10);
                c.Cable(Mat.MetalOscuro, 0.035f, 6, new Vector3(-0.28f, 0.42f, 0.6f), new Vector3(0f, 0.42f, 1.3f), new Vector3(0.28f, 0.42f, 0.6f));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0f, 0.95f), new Vector3(0f, 0.42f, 0.95f), 0.03f, 6);
                c.En(c.NuevoGrupo("Manguera", Vector3.zero, Mov.Oculta), () => c.Cable(Mat.Negro, 0.03f, 6, new Vector3(0f, 0.7f, -0.74f), new Vector3(0.3f, 0.5f, -0.9f), new Vector3(0.45f, 0.9f, -0.72f), new Vector3(0.4f, 1.0f, -0.55f)));
            }
        }

        static void Surtidor(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.Acento, p + new Vector3(0f, 0.55f, 0f), new Vector3(0.48f, 1.1f, 0.36f), 0.06f);
            c.Caja(Mat.Acento, p + new Vector3(0f, 1.28f, 0f), new Vector3(0.56f, 0.36f, 0.42f), 0.1f);
            c.Caja(Mat.Blanco, p + new Vector3(0f, 1.28f, 0.212f), new Vector3(0.36f, 0.22f, 0.02f));
            c.Caja(Mat.Negro, p + new Vector3(0f, 1.3f, 0.226f), new Vector3(0.24f, 0.07f, 0.014f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.55f, 0.185f), new Vector3(0.3f, 0.5f, 0.02f));
            // La manguera sigue al pico: una version en reposo y otra estirada cuando se toma.
            var lado = p.x < 0f ? "I" : "";
            c.En(c.NuevoGrupo("MangueraColgada" + lado, Vector3.zero, Mov.Oculta), () => c.Cable(Mat.Negro, 0.028f, 6, p + new Vector3(0.23f, 1.0f, 0f), p + new Vector3(0.4f, 0.55f, 0.06f), p + new Vector3(0.4f, 0.25f, 0.12f), p + new Vector3(0.31f, 0.72f, 0.14f)));
            c.En(c.NuevoGrupo("MangueraTirada" + lado, Vector3.zero, Mov.Muestra), () => c.Cable(Mat.Negro, 0.028f, 6, p + new Vector3(0.23f, 1.0f, 0f), p + new Vector3(0.4f, 0.55f, 0.12f), p + new Vector3(0.4f, 0.3f, 0.32f), p + new Vector3(0.31f, 0.72f, 0.44f)));
            var g = c.NuevoGrupo(p.x < 0f ? "PicoI" : "Pico", p + new Vector3(0.28f, 0.8f, 0.14f), Mov.Desliza, Vector3.forward, 0.3f);
            c.En(g, () =>
            {
                c.Caja(Mat.Metal, p + new Vector3(0.29f, 0.8f, 0.14f), new Vector3(0.09f, 0.18f, 0.09f), 0.02f);
                c.Barra(Mat.Laton, p + new Vector3(0.29f, 0.87f, 0.14f), p + new Vector3(0.29f, 0.93f, 0.3f), 0.025f, 6);
            });
        }

        static void Bidon(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.Acento, p + new Vector3(0f, 0.26f, 0f), new Vector3(0.21f, 0.52f, 0.4f), 0.04f);
            c.Simetrico(s => c.Caja(Mat.MetalOscuro, p + new Vector3(s * 0.107f, 0.25f, 0f), new Vector3(0.012f, 0.045f, 0.4f), 0f, new Vector3(45f, 0f, 0f)));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.555f, -0.05f), new Vector3(0.05f, 0.07f, 0.2f), 0.012f);
            c.Cilindro(Mat.Metal, p + new Vector3(0f, 0.545f, 0.13f), 0.04f, 0.06f, Eje.Y, 6);
        }

        // Tambor de 200 litros. Parado (Y): p = base. Acostado (X): p = centro.
        static void Tambor(ConstructorDePieza c, Vector3 p, Eje eje, Mat m)
        {
            var o = eje == Eje.Y ? p + new Vector3(0f, 0.46f, 0f) : p;
            var d = eje == Eje.Y ? Vector3.up : Vector3.right;
            c.Cilindro(m, o, 0.29f, 0.9f, eje, 10);
            c.Simetrico(k => c.Cilindro(Mat.MetalOscuro, o + d * (k * 0.15f), 0.305f, 0.035f, eje, 10));
            c.Simetrico(k => c.Cilindro(Mat.Metal, o + d * (k * 0.435f), 0.302f, 0.04f, eje, 10));
            c.Cilindro(Mat.Metal, o + d * 0.465f + (eje == Eje.Y ? new Vector3(0.12f, 0f, 0f) : new Vector3(0f, 0.12f, 0f)), 0.05f, 0.035f, eje, 6);
        }
    }
}
