using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles de asalto clasicos. E: culata(maciza|esqueleto|plegada|muleta|pulgar), cargador(curvo|largo|tambor|corto|doble),
    // guardamano(cerrado|perforado|vertical|lanzagranadas|bipode), boca(nada|inclinado|silenciador|bayoneta|freno), canon(corto|medio|largo), mira(hierro|tubo|punto).
    [FamiliaMil("fusiles_asalto", "ligeras")]
    public sealed class Familia_FusilesAsalto : IFamiliaDePieza
    {
        static Vector2 V(float z, float y) => new Vector2(z, y);
        const float Y = 0.100f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro;
            string culata = f.Texto("culata", "maciza"), cargador = f.Texto("cargador", "curvo"), guarda = f.Texto("guardamano", "cerrado");
            string boca = f.Texto("boca", "nada"), canon = f.Texto("canon", "medio"), mira = f.Texto("mira", "hierro");
            float cz = canon == "corto" ? 0.450f : canon == "largo" ? 0.740f : 0.590f;

            // cajon, tapa superior, empunadura y gatillo
            c.Caja(metal, new Vector3(0f, 0.090f, 0.030f), new Vector3(0.050f, 0.056f, 0.300f), 0.006f);
            c.Perfil(Mat.Metal, new[] { V(-0.115f, 0.116f), V(0.140f, 0.116f), V(0.140f, 0.136f), V(0.100f, 0.146f), V(-0.090f, 0.142f) }, 0.044f, 0f, 0.8f);
            c.Perfil(piel, new[] { V(-0.075f, 0.065f), V(-0.022f, 0.065f), V(-0.060f, -0.055f), V(-0.112f, -0.042f) }, 0.036f, 0f, 0.82f);
            c.Cable(metal, 0.0045f, 6, new Vector3(0f, 0.062f, 0.055f), new Vector3(0f, 0.022f, 0.042f), new Vector3(0f, 0.020f, -0.040f));
            c.Barra(Mat.Acero, new Vector3(0f, 0.062f, 0.005f), new Vector3(0f, 0.035f, -0.002f), 0.005f, 6);
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0.030f, 0.108f, 0.040f), Mov.Retroceso, Vector3.back, 0.060f);
            c.En(cerrojo, () => c.Cilindro(Mat.Acero, new Vector3(0.036f, 0.108f, 0.050f), 0.008f, 0.032f, Eje.X, 8));

            // canon, tubo de gases y alza/punto
            c.Cilindro(metal, new Vector3(0f, Y - 0.005f, (0.170f + cz) * 0.5f), 0.014f, cz - 0.170f, Eje.Z, 10);
            float gz = Mathf.Min(cz - 0.050f, 0.470f);
            c.Cilindro(Mat.Metal, new Vector3(0f, 0.134f, (0.180f + gz) * 0.5f), 0.012f, gz - 0.180f, Eje.Z, 8);
            c.Caja(metal, new Vector3(0f, 0.117f, gz), new Vector3(0.028f, 0.052f, 0.032f), 0.005f);
            c.Caja(metal, new Vector3(0f, 0.145f, 0.170f), new Vector3(0.032f, 0.030f, 0.046f), 0.004f);

            float fin = cz;
            if (boca == "inclinado")
            {
                c.Perfil(Mat.Acero, new[] { V(cz - 0.005f, Y - 0.026f), V(cz + 0.040f, Y - 0.026f), V(cz + 0.075f, Y + 0.016f), V(cz - 0.005f, Y + 0.016f) }, 0.040f, 0f, 0.8f);
                fin = cz + 0.070f;
            }
            else if (boca == "silenciador")
            {
                c.Cilindro(Mat.Negro, new Vector3(0f, Y - 0.005f, cz + 0.100f), 0.033f, 0.220f, Eje.Z, 14);
                c.Anillo(Mat.Acero, new Vector3(0f, Y - 0.005f, cz), 0.032f, 0.008f, Eje.Z, 14, 5);
                fin = cz + 0.210f;
            }
            else if (boca == "bayoneta")
            {
                c.Caja(metal, new Vector3(0f, Y - 0.028f, cz - 0.040f), new Vector3(0.022f, 0.030f, 0.070f), 0.004f);
                c.Perfil(Mat.Acero, new[] { V(cz - 0.010f, Y - 0.020f), V(cz + 0.180f, Y - 0.024f), V(cz + 0.250f, Y - 0.044f), V(cz + 0.170f, Y - 0.058f), V(cz - 0.010f, Y - 0.052f) }, 0.010f);
            }
            else if (boca == "freno")
            {
                c.Caja(Mat.Acero, new Vector3(0f, Y - 0.005f, cz + 0.035f), new Vector3(0.064f, 0.036f, 0.072f), 0.007f);
                c.Simetrico(s => c.Repetir(2, i => c.Caja(Mat.Negro, new Vector3(s * 0.033f, Y - 0.005f, cz + 0.020f + i * 0.030f), new Vector3(0.004f, 0.022f, 0.014f))));
                fin = cz + 0.072f;
            }
            c.Boca(new Vector3(0f, Y - 0.005f, fin));

            // guardamano
            float gf = canon == "corto" ? 0.350f : 0.400f;
            if (guarda == "perforado")
            {
                c.Tubo(piel, new Vector3(0f, 0.108f, (0.175f + gf) * 0.5f), 0.042f, 0.032f, gf - 0.175f, Eje.Z, 8);
                c.Repetir(3, i => c.Simetrico(s => c.Cilindro(Mat.Negro, new Vector3(s * 0.039f, 0.108f, 0.215f + i * 0.055f), 0.014f, 0.008f, Eje.X, 8)));
            }
            else
            {
                c.Perfil(piel, new[] { V(0.175f, 0.116f), V(gf, 0.116f), V(gf, 0.080f), V(gf - 0.040f, 0.060f), V(0.175f, 0.060f) }, 0.056f, 0f, 0.8f);
                c.Caja(piel, new Vector3(0f, 0.136f, (0.195f + gf) * 0.5f - 0.010f), new Vector3(0.040f, 0.028f, gf - 0.215f), 0.008f);
            }
            if (guarda == "vertical")
            {
                c.Caja(metal, new Vector3(0f, 0.050f, 0.300f), new Vector3(0.038f, 0.022f, 0.050f), 0.004f);
                c.Cono(piel, new Vector3(0f, -0.020f, 0.300f), 0.018f, 0.025f, 0.120f, Eje.Y, 10);
            }
            else if (guarda == "lanzagranadas")
            {
                c.Caja(metal, new Vector3(0f, 0.050f, 0.230f), new Vector3(0.036f, 0.030f, 0.100f), 0.004f);
                c.Tubo(metal, new Vector3(0f, 0.008f, 0.305f), 0.040f, 0.029f, 0.230f, Eje.Z, 14);
                c.Cilindro(Mat.Acero, new Vector3(0f, 0.008f, 0.190f), 0.043f, 0.040f, Eje.Z, 14);
                c.Perfil(Mat.Goma, new[] { V(0.165f, 0.000f), V(0.205f, 0.000f), V(0.185f, -0.065f), V(0.150f, -0.060f) }, 0.028f);
            }
            else if (guarda == "bipode")
            {
                c.Caja(metal, new Vector3(0f, 0.065f, gf + 0.015f), new Vector3(0.060f, 0.036f, 0.028f), 0.005f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * 0.022f, 0.060f, gf + 0.015f), new Vector3(s * 0.100f, -0.130f, gf + 0.060f), 0.009f, 6);
                    c.Caja(metal, new Vector3(s * 0.102f, -0.135f, gf + 0.062f), new Vector3(0.030f, 0.012f, 0.050f), 0.003f);
                });
            }

            // cargador
            var cg = c.NuevoGrupo("Cargador", new Vector3(0f, 0.060f, 0.100f));
            c.En(cg, () =>
            {
                if (cargador == "largo")
                    c.Perfil(metal, new[] { V(0.060f, 0.070f), V(0.135f, 0.070f), V(0.160f, -0.040f), V(0.215f, -0.140f), V(0.300f, -0.220f), V(0.255f, -0.260f), V(0.165f, -0.180f), V(0.100f, -0.070f) }, 0.032f);
                else if (cargador == "tambor")
                {
                    c.Caja(metal, new Vector3(0f, 0.035f, 0.095f), new Vector3(0.032f, 0.060f, 0.060f), 0.004f);
                    c.Cilindro(metal, new Vector3(0f, -0.070f, 0.100f), 0.095f, 0.062f, Eje.X, 18);
                    c.Cilindro(Mat.Acero, new Vector3(0f, -0.070f, 0.100f), 0.028f, 0.072f, Eje.X, 10);
                }
                else if (cargador == "corto")
                    c.Perfil(metal, new[] { V(0.060f, 0.070f), V(0.135f, 0.070f), V(0.145f, -0.015f), V(0.075f, -0.020f) }, 0.032f, 0f, 0.85f);
                else if (cargador == "doble")
                {
                    c.Simetrico(s => c.Perfil(metal, new[] { V(0.060f, 0.070f), V(0.135f, 0.070f), V(0.155f, -0.030f), V(0.195f, -0.110f), V(0.140f, -0.138f), V(0.092f, -0.050f) }, 0.028f, s * 0.020f));
                    c.Caja(Mat.Laton, new Vector3(0f, -0.010f, 0.105f), new Vector3(0.076f, 0.028f, 0.092f), 0.004f);
                }
                else
                    c.Perfil(metal, new[] { V(0.060f, 0.070f), V(0.135f, 0.070f), V(0.155f, -0.030f), V(0.205f, -0.130f), V(0.145f, -0.160f), V(0.092f, -0.050f) }, 0.032f);
            });

            // culata
            if (culata == "maciza")
            {
                c.Perfil(piel, new[] { V(-0.115f, 0.118f), V(-0.390f, 0.095f), V(-0.395f, -0.040f), V(-0.340f, -0.035f), V(-0.200f, 0.055f), V(-0.115f, 0.062f) }, 0.044f, 0f, 0.8f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.028f, -0.398f), new Vector3(0.048f, 0.140f, 0.016f), 0.004f);
            }
            else if (culata == "esqueleto")
            {
                c.Barra(metal, new Vector3(0f, 0.112f, -0.115f), new Vector3(0f, 0.100f, -0.385f), 0.012f, 8);
                c.Barra(metal, new Vector3(0f, 0.070f, -0.115f), new Vector3(0f, -0.030f, -0.385f), 0.012f, 8);
                c.Caja(piel, new Vector3(0f, 0.035f, -0.392f), new Vector3(0.042f, 0.170f, 0.026f), 0.006f);
            }
            else if (culata == "plegada")
            {
                c.Caja(metal, new Vector3(0f, 0.095f, -0.130f), new Vector3(0.042f, 0.060f, 0.034f), 0.006f);
                c.Barra(metal, new Vector3(-0.042f, 0.118f, -0.130f), new Vector3(-0.042f, 0.108f, 0.165f), 0.009f, 8);
                c.Barra(metal, new Vector3(-0.042f, 0.072f, -0.130f), new Vector3(-0.042f, 0.098f, 0.165f), 0.009f, 8);
                c.Caja(piel, new Vector3(-0.042f, 0.085f, 0.170f), new Vector3(0.020f, 0.100f, 0.028f), 0.005f);
            }
            else if (culata == "muleta")
            {
                c.Cilindro(metal, new Vector3(0f, 0.095f, -0.255f), 0.017f, 0.280f, Eje.Z, 10);
                c.Perfil(piel, new[] { V(-0.390f, 0.135f), V(-0.360f, 0.130f), V(-0.355f, -0.045f), V(-0.395f, -0.055f) }, 0.046f, 0f, 0.82f);
                c.Cilindro(Mat.Goma, new Vector3(0f, 0.095f, -0.210f), 0.027f, 0.090f, Eje.Z, 10);
            }
            else
            {
                c.Perfil(piel, new[] { V(-0.110f, 0.118f), V(-0.405f, 0.105f), V(-0.410f, 0.045f), V(-0.110f, 0.072f) }, 0.044f, 0f, 0.8f);
                c.Perfil(piel, new[] { V(-0.290f, 0.060f), V(-0.405f, 0.055f), V(-0.410f, -0.075f), V(-0.340f, -0.070f), V(-0.090f, -0.045f), V(-0.090f, -0.020f), V(-0.290f, -0.010f) }, 0.042f, 0f, 0.82f);
            }

            // miras
            if (mira == "tubo")
            {
                c.Simetrico(s => c.Caja(metal, new Vector3(0f, 0.155f, 0.020f + s * 0.055f), new Vector3(0.018f, 0.030f, 0.018f), 0.003f));
                c.Tubo(Mat.Negro, new Vector3(0f, 0.195f, 0.020f), 0.026f, 0.020f, 0.230f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, 0.195f, 0.122f), 0.021f, 0.008f, Eje.Z, 12);
            }
            else if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, 0.153f, 0.000f), new Vector3(0.036f, 0.022f, 0.070f), 0.004f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.022f, 0.188f, 0.020f), new Vector3(0.008f, 0.054f, 0.016f), 0.002f));
                c.Caja(Mat.Negro, new Vector3(0f, 0.217f, 0.020f), new Vector3(0.052f, 0.008f, 0.016f), 0.002f);
                c.Esfera(Mat.LuzRoja, new Vector3(0f, 0.188f, 0.020f), 0.007f, 8, 4);
            }
            c.Caja(metal, new Vector3(0f, 0.160f, gz), new Vector3(0.008f, 0.042f, 0.012f), 0.002f);
        }
    }
}
