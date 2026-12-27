using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // PDW bullpup con cargador superior. E: cuerpo(anillo|bloque|cuna|esqueleto), cargador(largo|corto|caracol|doble|inclinado),
    // mira(hierro|punto|tubo|asa), canon(corto|silenciador|apagallamas|largo), delantera(nada|vertical|linterna|guarda), culatin(taco|extensible|gancho).
    [FamiliaMil("subfusiles_bullpup", "ligeras")]
    public sealed class Familia_SubfusilesBullpup : IFamiliaDePieza
    {
        static Vector2 V(float z, float y) => new Vector2(z, y);
        const float Y = 0.085f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro;
            string cuerpo = f.Texto("cuerpo", "anillo"), cargador = f.Texto("cargador", "largo"), mira = f.Texto("mira", "hierro");
            string canon = f.Texto("canon", "corto"), delantera = f.Texto("delantera", "nada"), culatin = f.Texto("culatin", "taco");

            // parte comun: receptor superior y gatillo
            c.Caja(piel, new Vector3(0f, 0.095f, -0.055f), new Vector3(0.056f, 0.055f, 0.390f), 0.012f);
            c.Barra(Mat.Acero, new Vector3(0f, 0.062f, 0.040f), new Vector3(0f, 0.038f, 0.033f), 0.006f, 6);

            if (cuerpo == "anillo")
            {
                // culata con agujero para el pulgar y empunadura cerrada
                c.Perfil(piel, new[] { V(-0.270f, 0.075f), V(-0.140f, 0.075f), V(-0.110f, 0.020f), V(-0.010f, 0.005f), V(-0.020f, -0.040f), V(-0.150f, -0.030f), V(-0.275f, -0.050f) }, 0.052f, 0f, 0.82f);
                c.Perfil(piel, new[] { V(-0.030f, 0.070f), V(0.020f, 0.070f), V(0.005f, -0.040f), V(-0.045f, -0.040f) }, 0.042f, 0f, 0.85f);
                c.Cable(piel, 0.013f, 8, new Vector3(0f, -0.030f, -0.010f), new Vector3(0f, -0.020f, 0.085f), new Vector3(0f, 0.075f, 0.125f));
            }
            else if (cuerpo == "bloque")
            {
                c.Perfil(piel, new[] { V(-0.270f, 0.080f), V(-0.060f, 0.080f), V(-0.060f, -0.010f), V(-0.110f, -0.050f), V(-0.270f, -0.050f) }, 0.058f, 0f, 0.85f);
                c.Perfil(Mat.Goma, new[] { V(-0.020f, 0.070f), V(0.030f, 0.070f), V(0.000f, -0.070f), V(-0.050f, -0.062f) }, 0.038f, 0f, 0.82f);
                c.Cable(metal, 0.006f, 6, new Vector3(0f, 0.070f, 0.085f), new Vector3(0f, 0.022f, 0.072f), new Vector3(0f, 0.018f, 0.000f));
                c.Caja(piel, new Vector3(0f, 0.070f, 0.095f), new Vector3(0.056f, 0.060f, 0.100f), 0.012f);
            }
            else if (cuerpo == "cuna")
            {
                c.Perfil(piel, new[] { V(-0.280f, 0.080f), V(0.180f, 0.080f), V(0.180f, 0.062f), V(0.045f, 0.030f), V(-0.090f, 0.015f), V(-0.200f, -0.080f), V(-0.280f, -0.080f) }, 0.054f, 0f, 0.82f);
                c.Perfil(Mat.Goma, new[] { V(-0.030f, 0.030f), V(0.025f, 0.035f), V(-0.010f, -0.085f), V(-0.060f, -0.075f) }, 0.038f, 0f, 0.82f);
                c.Cable(piel, 0.008f, 6, new Vector3(0f, 0.050f, 0.095f), new Vector3(0f, -0.010f, 0.065f), new Vector3(0f, -0.075f, -0.020f));
            }
            else
            {
                c.Barra(metal, new Vector3(0f, 0.075f, -0.240f), new Vector3(0f, -0.040f, -0.250f), 0.014f, 8);
                c.Barra(metal, new Vector3(0f, -0.035f, -0.250f), new Vector3(0f, 0.030f, -0.040f), 0.014f, 8);
                c.Caja(metal, new Vector3(0f, 0.055f, -0.045f), new Vector3(0.042f, 0.045f, 0.160f), 0.008f);
                c.Perfil(Mat.Goma, new[] { V(-0.015f, 0.045f), V(0.030f, 0.045f), V(0.012f, -0.075f), V(-0.038f, -0.068f) }, 0.036f, 0f, 0.82f);
                c.Cable(metal, 0.006f, 6, new Vector3(0f, 0.045f, 0.085f), new Vector3(0f, 0.014f, 0.070f), new Vector3(0f, 0.010f, 0.010f));
            }

            // culatin
            if (culatin == "extensible")
            {
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.020f, 0.095f, -0.240f), new Vector3(s * 0.020f, 0.095f, -0.385f), 0.007f, 6));
                c.Caja(Mat.Goma, new Vector3(0f, 0.045f, -0.392f), new Vector3(0.056f, 0.150f, 0.022f), 0.006f);
            }
            else if (culatin == "gancho")
            {
                c.Caja(Mat.Goma, new Vector3(0f, 0.035f, -0.285f), new Vector3(0.060f, 0.180f, 0.026f), 0.006f);
                c.Caja(Mat.Goma, new Vector3(0f, -0.060f, -0.255f), new Vector3(0.050f, 0.022f, 0.070f), 0.005f);
            }
            else c.Caja(Mat.Goma, new Vector3(0f, 0.040f, -0.278f), new Vector3(0.056f, 0.150f, 0.022f), 0.006f);

            // cargador superior
            var cg = c.NuevoGrupo("Cargador", new Vector3(0f, 0.140f, -0.080f));
            c.En(cg, () =>
            {
                if (cargador == "corto")
                {
                    c.Caja(Mat.Negro, new Vector3(0f, 0.146f, -0.170f), new Vector3(0.052f, 0.050f, 0.140f), 0.008f);
                    c.Repetir(4, i => c.Caja(Mat.Laton, new Vector3(0f, 0.146f, -0.215f + i * 0.030f), new Vector3(0.056f, 0.028f, 0.012f)));
                }
                else if (cargador == "caracol")
                {
                    c.Caja(metal, new Vector3(0f, 0.132f, -0.120f), new Vector3(0.042f, 0.026f, 0.170f), 0.005f);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 0.198f, -0.160f), 0.072f, 0.064f, Eje.X, 16);
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0.198f, -0.160f), 0.026f, 0.072f, Eje.X, 10);
                }
                else if (cargador == "doble")
                {
                    c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.033f, 0.142f, -0.070f), new Vector3(0.030f, 0.042f, 0.310f), 0.006f));
                    c.Simetrico(s => c.Caja(Mat.Laton, new Vector3(s * 0.033f, 0.165f, -0.070f), new Vector3(0.012f, 0.006f, 0.270f)));
                    c.Caja(metal, new Vector3(0f, 0.132f, -0.215f), new Vector3(0.100f, 0.040f, 0.040f), 0.006f);
                }
                else if (cargador == "inclinado")
                {
                    c.Perfil(Mat.Negro, new[] { V(-0.140f, 0.115f), V(-0.075f, 0.115f), V(-0.160f, 0.260f), V(-0.210f, 0.300f), V(-0.260f, 0.270f), V(-0.215f, 0.225f) }, 0.034f, 0f, 0.85f);
                    c.Caja(metal, new Vector3(0f, 0.130f, -0.110f), new Vector3(0.048f, 0.022f, 0.090f), 0.004f);
                }
                else
                {
                    c.Caja(Mat.Negro, new Vector3(0f, 0.141f, -0.070f), new Vector3(0.048f, 0.038f, 0.340f), 0.008f);
                    c.Repetir(9, i => c.Caja(Mat.Laton, new Vector3(0f, 0.161f, -0.210f + i * 0.034f), new Vector3(0.030f, 0.005f, 0.018f)));
                    c.Caja(metal, new Vector3(0f, 0.146f, 0.108f), new Vector3(0.052f, 0.048f, 0.030f), 0.006f);
                }
            });

            // canon
            float z0 = cuerpo == "bloque" ? 0.145f : cuerpo == "cuna" ? 0.180f : 0.140f, fin;
            if (canon == "silenciador")
            {
                c.Cilindro(metal, new Vector3(0f, Y, z0 + 0.010f), 0.016f, 0.020f, Eje.Z, 10);
                c.Cilindro(Mat.Negro, new Vector3(0f, Y, z0 + 0.140f), 0.034f, 0.240f, Eje.Z, 14);
                c.Anillo(Mat.Acero, new Vector3(0f, Y, z0 + 0.030f), 0.033f, 0.008f, Eje.Z, 14, 5);
                fin = z0 + 0.260f;
            }
            else if (canon == "apagallamas")
            {
                c.Cilindro(metal, new Vector3(0f, Y, z0 + 0.035f), 0.017f, 0.070f, Eje.Z, 10);
                c.Cono(Mat.Acero, new Vector3(0f, Y, z0 + 0.105f), 0.020f, 0.032f, 0.070f, Eje.Z, 10);
                fin = z0 + 0.140f;
            }
            else if (canon == "largo")
            {
                c.Cilindro(metal, new Vector3(0f, Y, z0 + 0.150f), 0.016f, 0.300f, Eje.Z, 10);
                c.Cilindro(Mat.Acero, new Vector3(0f, Y, z0 + 0.310f), 0.024f, 0.040f, Eje.Z, 10);
                c.Caja(metal, new Vector3(0f, Y + 0.030f, z0 + 0.260f), new Vector3(0.008f, 0.045f, 0.016f), 0.002f);
                fin = z0 + 0.330f;
            }
            else
            {
                c.Cilindro(Mat.Acero, new Vector3(0f, Y, z0 + 0.025f), 0.019f, 0.050f, Eje.Z, 10);
                fin = z0 + 0.050f;
            }
            c.Boca(new Vector3(0f, Y, fin));

            // miras (adelante del cargador, sobre un puente)
            c.Caja(metal, new Vector3(0f, 0.132f, 0.130f), new Vector3(0.034f, 0.024f, 0.030f), 0.004f);
            if (mira == "punto")
            {
                c.Tubo(Mat.Negro, new Vector3(0f, 0.180f, 0.130f), 0.036f, 0.027f, 0.045f, Eje.Z, 12);
                c.Esfera(Mat.LuzRoja, new Vector3(0f, 0.180f, 0.130f), 0.007f, 8, 4);
            }
            else if (mira == "tubo")
            {
                c.Caja(metal, new Vector3(0f, 0.160f, 0.130f), new Vector3(0.020f, 0.040f, 0.040f), 0.004f);
                c.Tubo(Mat.Negro, new Vector3(0f, 0.200f, 0.080f), 0.026f, 0.020f, 0.210f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, 0.200f, 0.170f), 0.021f, 0.008f, Eje.Z, 12);
            }
            else if (mira == "asa")
            {
                c.Cable(piel, 0.012f, 8, new Vector3(0f, 0.135f, 0.135f), new Vector3(0f, 0.230f, 0.075f), new Vector3(0f, 0.230f, -0.140f), new Vector3(0f, 0.100f, -0.265f));
                c.Caja(metal, new Vector3(0f, 0.250f, 0.050f), new Vector3(0.022f, 0.024f, 0.030f), 0.004f);
            }
            else
                c.Caja(metal, new Vector3(0f, 0.160f, 0.130f), new Vector3(0.010f, 0.034f, 0.014f), 0.002f);

            // delantera
            if (delantera == "vertical")
            {
                c.Caja(metal, new Vector3(0f, 0.062f, 0.125f), new Vector3(0.034f, 0.024f, 0.036f), 0.004f);
                c.Cilindro(Mat.Goma, new Vector3(0f, -0.010f, 0.130f), 0.022f, 0.125f, Eje.Y, 10);
            }
            else if (delantera == "linterna")
            {
                c.Cilindro(Mat.Negro, new Vector3(0.050f, 0.085f, 0.110f), 0.024f, 0.110f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0.050f, 0.085f, 0.170f), 0.019f, 0.008f, Eje.Z, 10);
                c.Caja(metal, new Vector3(0f, 0.040f, 0.110f), new Vector3(0.030f, 0.036f, 0.085f), 0.006f);
                c.Caja(Mat.LuzRoja, new Vector3(0f, 0.040f, 0.154f), new Vector3(0.012f, 0.012f, 0.006f));
            }
            else if (delantera == "guarda")
            {
                c.Caja(piel, new Vector3(0f, Y - 0.010f, z0 + 0.030f), new Vector3(0.064f, 0.070f, 0.110f), 0.016f);
                c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(0f, Y - 0.010f, z0 + 0.005f + i * 0.030f), new Vector3(0.068f, 0.030f, 0.012f)));
                fin = Mathf.Max(fin, z0 + 0.090f); c.Boca(new Vector3(0f, Y, fin));
            }
        }
    }
}
