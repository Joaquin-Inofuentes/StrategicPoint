using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Carabinas modulares. E: guardamano(corto|largo|esqueleto|redondo|libre), culata(colapsable|fija|precision|alambre),
    // mira(abatible|punto|optica|asa|ampliador), boca(nada|silenciador|freno), bajo(nada|vertical|angular|lanzagranadas|bipode),
    // cargador(estandar|tambor|extendido|corto), lateral(nada|linterna|laser).
    [FamiliaMil("fusiles_modulares", "ligeras")]
    public sealed class Familia_FusilesModulares : IFamiliaDePieza
    {
        static Vector2 V(float z, float y) => new Vector2(z, y);
        const float Y = 0.108f;

        // Riel picatinny: base y dientes.
        static void Riel(ConstructorDePieza c, float z0, float z1, float y)
        {
            c.Caja(Mat.MetalOscuro, new Vector3(0f, y, (z0 + z1) * 0.5f), new Vector3(0.026f, 0.008f, z1 - z0));
            int n = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 0.030f));
            float paso = (z1 - z0) / n;
            c.Repetir(n, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 0.007f, z0 + paso * (i + 0.5f)), new Vector3(0.032f, 0.008f, paso * 0.55f)));
        }

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro;
            string guarda = f.Texto("guardamano", "corto"), culata = f.Texto("culata", "colapsable"), mira = f.Texto("mira", "abatible");
            string boca = f.Texto("boca", "nada"), bajo = f.Texto("bajo", "nada"), cargador = f.Texto("cargador", "estandar"), lateral = f.Texto("lateral", "nada");

            // receptores, brocal, empunadura, gatillo
            c.Caja(piel, new Vector3(0f, 0.112f, 0.030f), new Vector3(0.050f, 0.050f, 0.270f), 0.008f);
            c.Perfil(piel, new[] { V(-0.100f, 0.090f), V(0.150f, 0.090f), V(0.140f, 0.040f), V(0.060f, 0.038f), V(0.040f, 0.066f), V(-0.100f, 0.062f) }, 0.044f, 0f, 0.85f);
            c.Perfil(Mat.Goma, new[] { V(-0.090f, 0.066f), V(-0.040f, 0.066f), V(-0.078f, -0.055f), V(-0.128f, -0.042f) }, 0.036f, 0f, 0.82f);
            c.Cable(metal, 0.0045f, 6, new Vector3(0f, 0.062f, 0.050f), new Vector3(0f, 0.022f, 0.035f), new Vector3(0f, 0.022f, -0.058f));
            c.Barra(Mat.Acero, new Vector3(0f, 0.062f, -0.010f), new Vector3(0f, 0.035f, -0.018f), 0.005f, 6);
            c.Caja(Mat.Negro, new Vector3(0.025f, 0.112f, 0.050f), new Vector3(0.004f, 0.022f, 0.080f));
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0f, 0.135f, -0.110f), Mov.Retroceso, Vector3.back, 0.050f);
            c.En(cerrojo, () => c.Caja(Mat.Acero, new Vector3(0f, 0.130f, -0.110f), new Vector3(0.056f, 0.012f, 0.022f), 0.003f));
            Riel(c, -0.095f, 0.160f, 0.141f);

            // guardamano y canon
            float cz;
            if (guarda == "largo")
            {
                c.Caja(piel, new Vector3(0f, Y, 0.340f), new Vector3(0.056f, 0.062f, 0.360f), 0.014f);
                c.Repetir(5, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.028f, Y, 0.210f + i * 0.064f), new Vector3(0.004f, 0.016f, 0.040f))));
                Riel(c, 0.165f, 0.515f, 0.141f); cz = 0.600f;
            }
            else if (guarda == "esqueleto")
            {
                c.Simetrico(s => c.Barra(piel, new Vector3(s * 0.030f, Y + 0.018f, 0.160f), new Vector3(s * 0.030f, Y + 0.018f, 0.450f), 0.008f, 6));
                c.Barra(piel, new Vector3(0f, Y - 0.038f, 0.160f), new Vector3(0f, Y - 0.038f, 0.450f), 0.010f, 6);
                c.Repetir(3, i => c.Anillo(piel, new Vector3(0f, Y - 0.004f, 0.175f + i * 0.135f), 0.038f, 0.014f, Eje.Z, 8, 4));
                Riel(c, 0.165f, 0.450f, 0.141f); cz = 0.590f;
            }
            else if (guarda == "redondo")
            {
                c.Cono(piel, new Vector3(0f, Y - 0.004f, 0.265f), 0.047f, 0.038f, 0.210f, Eje.Z, 12);
                c.Repetir(5, i => c.Anillo(Mat.Negro, new Vector3(0f, Y - 0.004f, 0.190f + i * 0.037f), 0.045f - i * 0.0017f, 0.006f, Eje.Z, 12, 4));
                c.Cilindro(metal, new Vector3(0f, Y, 0.374f), 0.040f, 0.012f, Eje.Z, 12);
                c.Perfil(metal, new[] { V(0.400f, 0.100f), V(0.470f, 0.100f), V(0.452f, 0.180f), V(0.438f, 0.180f) }, 0.016f);
                cz = 0.530f;
            }
            else if (guarda == "libre")
            {
                c.Cilindro(piel, new Vector3(0f, Y, 0.185f), 0.033f, 0.050f, Eje.Z, 10);
                c.Cilindro(Mat.Acero, new Vector3(0f, Y, 0.400f), 0.022f, 0.380f, Eje.Z, 12);
                c.Repetir(3, i => { float g = (i * 90f) * Mathf.Deg2Rad; c.Barra(Mat.Negro, new Vector3(Mathf.Cos(g) * 0.021f, Y + Mathf.Sin(g) * 0.021f, 0.250f), new Vector3(Mathf.Cos(g) * 0.021f, Y + Mathf.Sin(g) * 0.021f, 0.530f), 0.005f, 5); });
                cz = 0.670f;
            }
            else
            {
                c.Caja(piel, new Vector3(0f, Y, 0.250f), new Vector3(0.062f, 0.072f, 0.170f), 0.016f);
                c.Repetir(3, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.031f, Y, 0.200f + i * 0.048f), new Vector3(0.004f, 0.034f, 0.022f))));
                Riel(c, 0.165f, 0.335f, 0.147f); cz = 0.450f;
            }
            c.Cilindro(metal, new Vector3(0f, Y, (0.165f + cz) * 0.5f), 0.014f, cz - 0.165f, Eje.Z, 10);
            float fin = cz;
            if (boca == "silenciador")
            {
                c.Cilindro(Mat.Negro, new Vector3(0f, Y, cz + 0.095f), 0.034f, 0.210f, Eje.Z, 14);
                c.Anillo(Mat.Acero, new Vector3(0f, Y, cz), 0.033f, 0.008f, Eje.Z, 14, 5);
                fin = cz + 0.200f;
            }
            else if (boca == "freno")
            {
                c.Caja(Mat.Acero, new Vector3(0f, Y, cz + 0.038f), new Vector3(0.048f, 0.048f, 0.080f), 0.010f);
                c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(s * 0.025f, Y, cz + 0.014f + i * 0.024f), new Vector3(0.004f, 0.030f, 0.010f))));
                fin = cz + 0.080f;
            }
            else c.Cilindro(Mat.Acero, new Vector3(0f, Y, cz + 0.022f), 0.020f, 0.048f, Eje.Z, 8);
            if (boca == "nada") fin = cz + 0.046f;
            c.Boca(new Vector3(0f, Y, fin));

            // cargador
            var cg = c.NuevoGrupo("Cargador", new Vector3(0f, 0.040f, 0.100f));
            c.En(cg, () =>
            {
                if (cargador == "tambor")
                {
                    c.Caja(Mat.Negro, new Vector3(0f, 0.012f, 0.100f), new Vector3(0.032f, 0.060f, 0.064f), 0.004f);
                    c.Simetrico(s => c.Cilindro(Mat.Negro, new Vector3(s * 0.058f, -0.065f, 0.100f), 0.062f, 0.060f, Eje.Z, 14));
                    c.Caja(metal, new Vector3(0f, -0.050f, 0.100f), new Vector3(0.070f, 0.050f, 0.050f), 0.006f);
                }
                else if (cargador == "extendido")
                {
                    c.Perfil(Mat.Negro, new[] { V(0.065f, 0.045f), V(0.138f, 0.045f), V(0.150f, -0.080f), V(0.190f, -0.210f), V(0.120f, -0.230f), V(0.078f, -0.085f) }, 0.032f);
                    c.Caja(piel, new Vector3(0f, -0.225f, 0.156f), new Vector3(0.040f, 0.024f, 0.084f), 0.005f, new Vector3(-16f, 0f, 0f));
                }
                else if (cargador == "corto")
                    c.Caja(Mat.Negro, new Vector3(0f, 0.012f, 0.100f), new Vector3(0.032f, 0.062f, 0.068f), 0.004f);
                else
                    c.Perfil(Mat.Negro, new[] { V(0.065f, 0.045f), V(0.138f, 0.045f), V(0.148f, -0.050f), V(0.170f, -0.120f), V(0.100f, -0.135f), V(0.076f, -0.055f) }, 0.032f);
            });

            // culata sobre tubo amortiguador
            if (culata == "colapsable")
            {
                c.Cilindro(metal, new Vector3(0f, 0.110f, -0.190f), 0.018f, 0.180f, Eje.Z, 10);
                c.Perfil(piel, new[] { V(-0.190f, 0.134f), V(-0.335f, 0.134f), V(-0.340f, -0.005f), V(-0.305f, -0.005f), V(-0.190f, 0.085f) }, 0.042f, 0f, 0.82f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.064f, -0.346f), new Vector3(0.046f, 0.145f, 0.018f), 0.004f);
            }
            else if (culata == "fija")
            {
                c.Perfil(piel, new[] { V(-0.100f, 0.132f), V(-0.385f, 0.130f), V(-0.390f, -0.040f), V(-0.340f, -0.038f), V(-0.170f, 0.072f), V(-0.100f, 0.078f) }, 0.044f, 0f, 0.8f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.045f, -0.394f), new Vector3(0.048f, 0.175f, 0.018f), 0.004f);
            }
            else if (culata == "precision")
            {
                c.Caja(piel, new Vector3(0f, 0.110f, -0.230f), new Vector3(0.040f, 0.044f, 0.270f), 0.008f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.163f, -0.250f), new Vector3(0.036f, 0.028f, 0.130f), 0.010f);
                c.Simetrico(s => c.Cilindro(Mat.Acero, new Vector3(0f, 0.140f, -0.250f + s * 0.040f), 0.006f, 0.030f, Eje.Y, 6));
                c.Caja(piel, new Vector3(0f, 0.050f, -0.355f), new Vector3(0.040f, 0.150f, 0.040f), 0.008f);
                c.Barra(piel, new Vector3(0f, -0.015f, -0.350f), new Vector3(0f, 0.090f, -0.140f), 0.012f, 8);
                c.Caja(Mat.Goma, new Vector3(0f, 0.070f, -0.384f), new Vector3(0.048f, 0.180f, 0.022f), 0.005f);
                c.Cilindro(Mat.Acero, new Vector3(0f, -0.045f, -0.350f), 0.010f, 0.050f, Eje.Y, 8);
            }
            else
            {
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.024f, 0.108f, -0.100f), new Vector3(s * 0.024f, 0.108f, -0.270f), 0.007f, 6));
                c.Cable(metal, 0.010f, 6, new Vector3(0f, 0.145f, -0.270f), new Vector3(0f, 0.040f, -0.280f), new Vector3(0f, 0.015f, -0.260f));
                c.Caja(metal, new Vector3(0f, 0.108f, -0.272f), new Vector3(0.062f, 0.030f, 0.024f), 0.006f);
            }

            // miras
            if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, 0.162f, 0.040f), new Vector3(0.034f, 0.022f, 0.060f), 0.004f);
                c.Tubo(Mat.Negro, new Vector3(0f, 0.198f, 0.040f), 0.031f, 0.023f, 0.060f, Eje.Z, 12);
                c.Esfera(Mat.LuzRoja, new Vector3(0f, 0.198f, 0.040f), 0.006f, 8, 4);
            }
            else if (mira == "optica")
            {
                c.Simetrico(s => c.Caja(metal, new Vector3(0f, 0.170f, 0.020f + s * 0.055f), new Vector3(0.020f, 0.038f, 0.022f), 0.003f));
                c.Tubo(Mat.Negro, new Vector3(0f, 0.208f, 0.020f), 0.023f, 0.017f, 0.210f, Eje.Z, 12);
                c.Tubo(Mat.Negro, new Vector3(0f, 0.208f, 0.140f), 0.035f, 0.028f, 0.065f, Eje.Z, 12);
                c.Tubo(Mat.Negro, new Vector3(0f, 0.208f, -0.095f), 0.030f, 0.024f, 0.050f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, 0.208f, 0.165f), 0.029f, 0.006f, Eje.Z, 12);
                c.Cilindro(metal, new Vector3(0f, 0.238f, 0.020f), 0.012f, 0.022f, Eje.Y, 8);
            }
            else if (mira == "asa")
            {
                c.Perfil(metal, new[] { V(-0.085f, 0.150f), V(-0.060f, 0.150f), V(-0.040f, 0.205f), V(0.090f, 0.205f), V(0.120f, 0.150f), V(0.150f, 0.150f), V(0.110f, 0.232f), V(-0.065f, 0.232f) }, 0.026f);
                c.Caja(Mat.Acero, new Vector3(0f, 0.242f, -0.045f), new Vector3(0.034f, 0.022f, 0.028f), 0.004f);
            }
            else if (mira == "ampliador")
            {
                c.Caja(Mat.Negro, new Vector3(0f, 0.160f, 0.090f), new Vector3(0.038f, 0.018f, 0.070f), 0.003f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.205f, 0.095f), new Vector3(0.062f, 0.072f, 0.048f), 0.012f);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, 0.207f, 0.120f), 0.024f, 0.006f, Eje.Z, 10);
                c.Caja(metal, new Vector3(0f, 0.165f, -0.030f), new Vector3(0.022f, 0.030f, 0.030f), 0.003f);
                c.Tubo(Mat.Negro, new Vector3(0f, 0.205f, -0.030f), 0.028f, 0.020f, 0.105f, Eje.Z, 12);
            }
            else
            {
                c.Caja(metal, new Vector3(0f, 0.168f, -0.070f), new Vector3(0.028f, 0.034f, 0.016f), 0.003f);
                c.Caja(metal, new Vector3(0f, 0.168f, 0.130f), new Vector3(0.010f, 0.034f, 0.012f), 0.002f);
            }

            // accesorio inferior
            if (bajo == "vertical")
            {
                c.Caja(metal, new Vector3(0f, 0.064f, 0.280f), new Vector3(0.032f, 0.022f, 0.050f), 0.003f);
                c.Cilindro(Mat.Goma, new Vector3(0f, -0.005f, 0.280f), 0.022f, 0.120f, Eje.Y, 10);
            }
            else if (bajo == "angular")
                c.Perfil(Mat.Goma, new[] { V(0.195f, 0.075f), V(0.335f, 0.075f), V(0.320f, 0.040f), V(0.290f, -0.005f), V(0.260f, -0.005f) }, 0.038f, 0f, 0.82f);
            else if (bajo == "lanzagranadas")
            {
                c.Caja(metal, new Vector3(0f, 0.055f, 0.230f), new Vector3(0.036f, 0.040f, 0.110f), 0.004f);
                c.Tubo(metal, new Vector3(0f, 0.010f, 0.300f), 0.042f, 0.030f, 0.230f, Eje.Z, 14);
                c.Cilindro(Mat.Acero, new Vector3(0f, 0.010f, 0.185f), 0.045f, 0.040f, Eje.Z, 14);
                c.Perfil(Mat.Goma, new[] { V(0.170f, 0.000f), V(0.210f, 0.000f), V(0.192f, -0.070f), V(0.155f, -0.065f) }, 0.028f);
            }
            else if (bajo == "bipode")
            {
                c.Caja(metal, new Vector3(0f, 0.062f, 0.320f), new Vector3(0.050f, 0.034f, 0.040f), 0.005f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * 0.020f, 0.060f, 0.320f), new Vector3(s * 0.105f, -0.150f, 0.350f), 0.010f, 6);
                    c.Caja(Mat.Goma, new Vector3(s * 0.107f, -0.157f, 0.352f), new Vector3(0.030f, 0.016f, 0.050f), 0.003f);
                });
            }

            // accesorio lateral
            if (lateral == "linterna")
            {
                c.Caja(metal, new Vector3(0.038f, Y, 0.270f), new Vector3(0.022f, 0.022f, 0.040f), 0.003f);
                c.Cilindro(Mat.Negro, new Vector3(0.058f, Y, 0.285f), 0.020f, 0.105f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0.058f, Y, 0.342f), 0.017f, 0.010f, Eje.Z, 10);
            }
            else if (lateral == "laser")
            {
                c.Caja(Mat.Arena, new Vector3(0.050f, Y + 0.004f, 0.285f), new Vector3(0.034f, 0.046f, 0.095f), 0.008f);
                c.Cilindro(Mat.LuzVerde, new Vector3(0.050f, Y + 0.012f, 0.336f), 0.008f, 0.008f, Eje.Z, 8);
            }
        }
    }
}
