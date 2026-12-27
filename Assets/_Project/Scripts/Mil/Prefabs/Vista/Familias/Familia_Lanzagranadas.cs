using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzagranadas. E: mecanismo(tambor|quiebre|bomba), culata(fija|tubular|ninguna|bullpup), cano(corto|largo|doble), mira(hoja|escalera|tubo|holo),
    // delantero(0|1), bipode, caja (bomba con cargador), freno.
    [FamiliaMil("lanzagranadas", "pesadas")]
    public sealed class Familia_Lanzagranadas : IFamiliaDePieza
    {
        const float Y = 0.13f;   // eje del cano
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var metal = Mat.MetalOscuro;
            string mec = f.Texto("mecanismo", "tambor"), culata = f.Texto("culata", "fija"), cano = f.Texto("cano", "corto"), mira = f.Texto("mira", "hoja");
            float largo = cano == "largo" ? 0.42f : cano == "doble" ? 0.30f : 0.25f;
            const float rc = 0.036f;

            Empunadura(c, 0f, Mat.Goma);
            float inicio; // z donde empieza el cano
            if (mec == "tambor")
            {
                // bastidor en C alrededor del tambor
                c.Caja(metal, new Vector3(0f, Y - 0.02f, -0.005f), new Vector3(0.055f, 0.085f, 0.09f), 0.012f);
                c.Caja(metal, new Vector3(0f, Y + 0.088f, 0.085f), new Vector3(0.032f, 0.022f, 0.19f), 0.006f);
                c.Caja(metal, new Vector3(0f, Y + 0.05f, 0.005f), new Vector3(0.032f, 0.08f, 0.035f), 0.006f);
                var tambor = c.NuevoGrupo("Tambor", new Vector3(0f, Y - 0.033f, 0.11f));
                c.En(tambor, () =>
                {
                    var o = new Vector3(0f, Y - 0.033f, 0.11f);
                    c.Cilindro(cuerpo, o, 0.085f, 0.125f, Eje.Z, 16);
                    c.Cilindro(metal, o, 0.020f, 0.155f, Eje.Z, 8);
                    c.Repetir(6, i =>
                    {
                        float g = i * Mathf.PI / 3f + Mathf.PI / 2f;
                        var p = o + new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f) * 0.056f;
                        c.Cilindro(Mat.Negro, p, 0.023f, 0.130f, Eje.Z, 8);
                        c.Esfera(Mat.Laton, p + new Vector3(0f, 0f, -0.064f), 0.017f, 8, 4);
                    });
                });
                c.Caja(metal, new Vector3(0f, Y + 0.040f, 0.195f), new Vector3(0.046f, 0.09f, 0.035f), 0.008f);
                inicio = 0.19f;
            }
            else if (mec == "quiebre")
            {
                c.Perfil(metal, new[] { new Vector2(-0.075f, Y - 0.055f), new Vector2(0.075f, Y - 0.055f), new Vector2(0.095f, Y - 0.02f), new Vector2(0.075f, Y + 0.040f), new Vector2(-0.040f, Y + 0.048f), new Vector2(-0.085f, Y + 0.005f) }, 0.058f, 0f, 0.85f);
                c.Cilindro(Mat.Acero, new Vector3(0f, Y - 0.035f, 0.072f), 0.014f, 0.075f, Eje.X, 10);
                c.Caja(Mat.Acero, new Vector3(0f, Y + 0.052f, -0.035f), new Vector3(0.016f, 0.010f, 0.050f), 0.003f);
                inicio = 0.075f;
            }
            else
            {
                c.Caja(cuerpo, new Vector3(0f, Y - 0.005f, 0.04f), new Vector3(0.066f, 0.115f, 0.23f), 0.018f);
                c.Caja(Mat.Negro, new Vector3(0.033f, Y + 0.010f, 0.06f), new Vector3(0.006f, 0.040f, 0.085f), 0.002f);
                inicio = 0.15f;
            }
            c.Cable(metal, 0.0055f, 6, new Vector3(0f, 0.075f, 0.055f), new Vector3(0f, 0.035f, 0.045f), new Vector3(0f, 0.035f, -0.005f), new Vector3(0f, 0.055f, -0.02f));

            float fin = inicio + largo;
            var gCano = c.NuevoGrupo("Cano", new Vector3(0f, Y, inicio), Mov.Retroceso, Vector3.back, 0.03f);
            c.En(gCano, () =>
            {
                if (cano == "doble")
                {
                    c.Simetrico(s => { Cano(c, s * 0.040f, Y, inicio, fin, rc); });
                    c.Caja(metal, new Vector3(0f, Y, inicio + 0.035f), new Vector3(0.05f, 0.05f, 0.06f), 0.008f);
                    c.Caja(metal, new Vector3(0f, Y, fin - 0.06f), new Vector3(0.04f, 0.025f, 0.03f), 0.005f);
                }
                else
                {
                    Cano(c, 0f, Y, inicio, fin, rc);
                    c.Cilindro(cuerpo, new Vector3(0f, Y, inicio + 0.03f), rc + 0.010f, 0.06f, Eje.Z, 14);
                    if (cano == "largo") c.Cilindro(metal, new Vector3(0f, Y, fin - 0.10f), rc + 0.008f, 0.025f, Eje.Z, 14);
                }
                if (f.Si("freno"))
                {
                    c.Cilindro(metal, new Vector3(0f, Y, fin + 0.035f), rc + 0.024f, 0.07f, Eje.Z, 8);
                    c.Repetir(2, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * (rc + 0.021f), Y, fin + 0.02f + i * 0.03f), new Vector3(0.008f, 0.04f, 0.016f))));
                    c.Cilindro(Mat.Negro, new Vector3(0f, Y, fin + 0.07f), rc * 0.7f, 0.004f, Eje.Z, 10);
                }
            });
            c.Boca(new Vector3(0f, Y, fin + (f.Si("freno") ? 0.07f : 0f)));

            if (mec == "bomba")
            {
                if (f.Si("caja"))
                {
                    c.Perfil(Mat.Negro, new[] { new Vector2(0.075f, Y - 0.04f), new Vector2(0.155f, Y - 0.04f), new Vector2(0.175f, Y - 0.20f), new Vector2(0.090f, Y - 0.205f) }, 0.075f, 0f, 0.88f);
                    c.Repetir(3, i => c.Caja(metal, new Vector3(0f, Y - 0.085f - i * 0.035f, 0.128f + i * 0.006f), new Vector3(0.080f, 0.008f, 0.07f), 0.002f));
                }
                else c.Cilindro(metal, new Vector3(0f, Y - 0.064f, inicio + 0.10f), 0.020f, 0.22f, Eje.Z, 10);
                var bomba = c.NuevoGrupo("Corredera", new Vector3(0f, Y - 0.06f, inicio + 0.13f), Mov.Retroceso, Vector3.back, 0.07f);
                c.En(bomba, () =>
                {
                    float z = f.Si("caja") ? inicio + 0.15f : inicio + 0.12f;
                    float y = f.Si("caja") ? Y - 0.045f : Y - 0.064f;
                    c.Caja(Mat.Goma, new Vector3(0f, y, z), new Vector3(0.064f, 0.056f, 0.12f), 0.018f);
                    c.Repetir(4, i => c.Caja(metal, new Vector3(0f, y, z - 0.042f + i * 0.028f), new Vector3(0.069f, 0.040f, 0.008f), 0.002f));
                });
            }
            else if (f.Si("delantero"))
            {
                float z = mec == "tambor" ? 0.245f : inicio + 0.09f;
                c.Caja(metal, new Vector3(0f, Y - 0.040f, z), new Vector3(0.05f, 0.03f, 0.06f), 0.006f);
                c.Barra(Mat.Goma, new Vector3(0f, Y - 0.045f, z), new Vector3(0f, Y - 0.155f, z + 0.015f), 0.022f, 10);
            }
            else if (mec == "quiebre")
                c.Caja(cuerpo, new Vector3(0f, Y - 0.038f, inicio + 0.09f), new Vector3(0.070f, 0.040f, 0.17f), 0.015f);

            // culata
            float zc = mec == "bomba" ? -0.07f : -0.05f;
            if (culata == "fija")
            {
                c.Perfil(cuerpo, new[] { new Vector2(zc, Y + 0.02f), new Vector2(zc - 0.10f, Y - 0.005f), new Vector2(zc - 0.30f, Y - 0.005f), new Vector2(zc - 0.30f, Y - 0.15f), new Vector2(zc - 0.24f, Y - 0.15f), new Vector2(zc, Y - 0.05f) }, 0.05f, 0f, 0.86f);
                c.Caja(Mat.Goma, new Vector3(0f, Y - 0.078f, zc - 0.31f), new Vector3(0.056f, 0.155f, 0.026f), 0.008f);
            }
            else if (culata == "tubular")
            {
                c.Cilindro(metal, new Vector3(0f, Y - 0.012f, zc - 0.13f), 0.017f, 0.26f, Eje.Z, 10);
                c.Barra(metal, new Vector3(0f, Y - 0.04f, zc), new Vector3(0f, Y - 0.14f, zc - 0.24f), 0.011f, 8);
                c.Caja(Mat.Goma, new Vector3(0f, Y - 0.07f, zc - 0.265f), new Vector3(0.048f, 0.17f, 0.03f), 0.009f);
                c.Caja(cuerpo, new Vector3(0f, Y + 0.012f, zc - 0.15f), new Vector3(0.042f, 0.030f, 0.10f), 0.008f);
            }
            else if (culata == "bullpup")
            {
                c.Perfil(cuerpo, new[] { new Vector2(zc + 0.02f, Y + 0.055f), new Vector2(zc - 0.26f, Y + 0.040f), new Vector2(zc - 0.26f, Y - 0.11f), new Vector2(zc - 0.16f, Y - 0.11f), new Vector2(zc - 0.09f, Y - 0.05f), new Vector2(zc + 0.02f, Y - 0.05f) }, 0.072f, 0f, 0.85f);
                c.Caja(Mat.Goma, new Vector3(0f, Y - 0.035f, zc - 0.272f), new Vector3(0.078f, 0.16f, 0.025f), 0.008f);
                c.Caja(metal, new Vector3(0f, Y + 0.065f, -0.01f), new Vector3(0.022f, 0.016f, 0.20f), 0.004f);
                c.Cilindro(metal, new Vector3(0.045f, Y - 0.01f, zc - 0.16f), 0.016f, 0.02f, Eje.X, 10);
            }
            else c.Esfera(metal, new Vector3(0f, Y - 0.015f, zc - 0.025f), 0.024f, 10, 5);

            // mira
            float yt = mec == "tambor" ? Y + 0.099f : mec == "bomba" ? Y + 0.052f : Y + 0.045f;
            if (culata == "bullpup") yt = Y + 0.07f;
            float zm = mec == "tambor" ? 0.07f : mec == "bomba" ? 0.03f : -0.01f;
            if (mira == "hoja")
            {
                c.Caja(metal, new Vector3(0f, yt + 0.018f, zm), new Vector3(0.008f, 0.038f, 0.012f), 0.002f);
                c.Caja(metal, new Vector3(0f, Y + rc + 0.012f, fin - 0.025f), new Vector3(0.010f, 0.030f, 0.014f), 0.002f);
            }
            else if (mira == "escalera")
            {
                c.Simetrico(s => c.Barra(metal, new Vector3(s * 0.028f, yt - 0.02f, zm + 0.02f), new Vector3(s * 0.028f, yt + 0.13f, zm + 0.05f), 0.006f, 6));
                c.Repetir(4, i => c.Caja(Mat.Acero, new Vector3(0f, yt + 0.02f + i * 0.035f, zm + 0.03f + i * 0.007f), new Vector3(0.062f, 0.008f, 0.008f), 0.001f));
            }
            else if (mira == "tubo")
            {
                c.Caja(metal, new Vector3(0f, yt + 0.012f, zm), new Vector3(0.022f, 0.03f, 0.05f), 0.004f);
                c.Tubo(Mat.Negro, new Vector3(0f, yt + 0.052f, zm), 0.030f, 0.023f, 0.16f, Eje.Z, 14);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, yt + 0.052f, zm + 0.072f), 0.024f, 0.006f, Eje.Z, 12);
            }
            else
            {
                c.Caja(Mat.Negro, new Vector3(0f, yt + 0.012f, zm), new Vector3(0.05f, 0.024f, 0.09f), 0.006f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.027f, yt + 0.055f, zm + 0.02f), new Vector3(0.009f, 0.07f, 0.025f), 0.002f));
                c.Caja(Mat.Negro, new Vector3(0f, yt + 0.092f, zm + 0.02f), new Vector3(0.063f, 0.010f, 0.028f), 0.002f);
                c.Caja(Mat.LuzRoja, new Vector3(0f, yt + 0.052f, zm + 0.02f), new Vector3(0.010f, 0.010f, 0.004f));
            }
            if (f.Si("bipode"))
            {
                float z = fin - 0.07f;
                c.Cilindro(metal, new Vector3(0f, Y, z), rc + 0.012f, 0.03f, Eje.Z, 12);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * 0.035f, Y - 0.02f, z), new Vector3(s * 0.14f, Y - 0.24f, z + 0.03f), 0.010f, 8);
                    c.Caja(Mat.Goma, new Vector3(s * 0.143f, Y - 0.245f, z + 0.03f), new Vector3(0.035f, 0.016f, 0.05f), 0.005f);
                });
            }
        }

        static void Cano(ConstructorDePieza c, float x, float y, float z0, float z1, float r)
        {
            float l = z1 - z0;
            c.Tubo(Mat.Metal, new Vector3(x, y, z0 + l * 0.5f), r, r * 0.72f, l, Eje.Z, 14);
            c.Cilindro(Mat.Negro, new Vector3(x, y, z0 + l * 0.5f), r * 0.73f, l - 0.02f, Eje.Z, 10);
            c.Tubo(Mat.MetalOscuro, new Vector3(x, y, z1 - 0.012f), r + 0.008f, r * 0.78f, 0.025f, Eje.Z, 14);
        }

        static void Empunadura(ConstructorDePieza c, float z, Mat m) =>
            c.Perfil(m, new[] { new Vector2(z - 0.050f, 0.090f), new Vector2(z + 0.002f, 0.090f), new Vector2(z - 0.028f, -0.030f), new Vector2(z - 0.082f, -0.022f) }, 0.042f, 0f, 0.82f);
    }
}
