using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Subfusiles cortos con el cargador dentro de la empunadura.
    // E: cuerpo(cajon|tubo|cuna|alto), canon(corto|silenciador|camisa|largo), culata(ninguna|alambre|plegada|solida|bucle),
    //    cargador(recto|largo|tambor|doble), mira(hierro|punto|asa|tubo), delantera(ninguna|vertical|correa|linterna|angular).
    [FamiliaMil("subfusiles_compactos", "ligeras")]
    public sealed class Familia_SubfusilesCompactos : IFamiliaDePieza
    {
        static Vector2 V(float z, float y) => new Vector2(z, y);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro;
            string cuerpo = f.Texto("cuerpo", "cajon"), canon = f.Texto("canon", "corto"), culata = f.Texto("culata", "ninguna");
            string cargador = f.Texto("cargador", "recto"), mira = f.Texto("mira", "hierro"), delantera = f.Texto("delantera", "ninguna");

            // empunadura (lleva el cargador) y gatillo
            c.Perfil(piel, new[] { V(-0.040f, 0.078f), V(0.022f, 0.078f), V(0.004f, -0.055f), V(-0.058f, -0.050f) }, 0.040f, 0f, 0.85f);
            c.Caja(Mat.Goma, new Vector3(0f, 0.012f, -0.020f), new Vector3(0.044f, 0.075f, 0.040f), 0.006f, new Vector3(-8f, 0f, 0f));
            c.Cable(metal, 0.0045f, 6, new Vector3(0f, 0.072f, 0.075f), new Vector3(0f, 0.030f, 0.064f), new Vector3(0f, 0.030f, 0.012f));
            c.Barra(Mat.Acero, new Vector3(0f, 0.075f, 0.034f), new Vector3(0f, 0.048f, 0.028f), 0.005f, 6);

            float frente, ejeY = 0.108f, tope, atras = -0.095f;
            if (cuerpo == "tubo")
            {
                c.Cilindro(piel, new Vector3(0f, 0.114f, 0.040f), 0.033f, 0.270f, Eje.Z, 14);
                c.Caja(metal, new Vector3(0f, 0.082f, 0.035f), new Vector3(0.038f, 0.026f, 0.210f), 0.005f);
                c.Cilindro(metal, new Vector3(0f, 0.114f, -0.103f), 0.026f, 0.022f, Eje.Z, 12);
                frente = 0.175f; ejeY = 0.114f; tope = 0.147f;
            }
            else if (cuerpo == "cuna")
            {
                c.Perfil(piel, new[] { V(-0.095f, 0.140f), V(0.090f, 0.140f), V(0.205f, 0.108f), V(0.205f, 0.078f), V(0.140f, 0.040f), V(0.095f, 0.042f), V(0.085f, 0.072f), V(-0.095f, 0.072f) }, 0.050f, 0f, 0.82f);
                c.Caja(metal, new Vector3(0f, 0.102f, -0.010f), new Vector3(0.053f, 0.012f, 0.150f), 0.002f);
                frente = 0.200f; ejeY = 0.095f; tope = 0.140f;
            }
            else if (cuerpo == "alto")
            {
                c.Caja(piel, new Vector3(0f, 0.127f, 0.030f), new Vector3(0.046f, 0.105f, 0.200f), 0.010f);
                c.Caja(metal, new Vector3(0f, 0.090f, 0.035f), new Vector3(0.050f, 0.028f, 0.215f), 0.005f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.0235f, 0.145f, 0.045f), new Vector3(0.003f, 0.028f, 0.100f)));
                frente = 0.135f; ejeY = 0.115f; tope = 0.180f;
            }
            else
            {
                c.Caja(piel, new Vector3(0f, 0.108f, 0.035f), new Vector3(0.048f, 0.064f, 0.260f), 0.008f);
                c.Caja(metal, new Vector3(0f, 0.080f, 0.065f), new Vector3(0.051f, 0.018f, 0.180f), 0.003f);
                frente = 0.165f; tope = 0.140f;
            }
            // ventana de eyeccion y palanca de carga
            c.Caja(Mat.Negro, new Vector3(0.0245f, ejeY + 0.006f, 0.040f), new Vector3(0.016f, 0.018f, 0.060f), 0.002f);
            var palanca = c.NuevoGrupo("Palanca", new Vector3(-0.030f, ejeY + 0.012f, 0.050f), Mov.Retroceso, Vector3.back, 0.030f);
            c.En(palanca, () => c.Cilindro(Mat.Acero, new Vector3(-0.034f, ejeY + 0.012f, 0.050f), 0.009f, 0.028f, Eje.X, 8));

            // canon
            float boca = frente;
            if (canon == "silenciador")
            {
                c.Cilindro(metal, new Vector3(0f, ejeY, frente + 0.015f), 0.015f, 0.040f, Eje.Z, 10);
                c.Cilindro(Mat.Negro, new Vector3(0f, ejeY, frente + 0.140f), 0.031f, 0.220f, Eje.Z, 14);
                c.Anillo(Mat.Acero, new Vector3(0f, ejeY, frente + 0.045f), 0.030f, 0.008f, Eje.Z, 14, 5);
                c.Anillo(Mat.Acero, new Vector3(0f, ejeY, frente + 0.235f), 0.030f, 0.008f, Eje.Z, 14, 5);
                boca = frente + 0.250f;
            }
            else if (canon == "camisa")
            {
                c.Tubo(metal, new Vector3(0f, ejeY, frente + 0.075f), 0.027f, 0.020f, 0.150f, Eje.Z, 14);
                c.Cilindro(Mat.Acero, new Vector3(0f, ejeY, frente + 0.090f), 0.012f, 0.180f, Eje.Z, 10);
                c.Repetir(3, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.025f, ejeY, frente + 0.035f + i * 0.040f), new Vector3(0.006f, 0.014f, 0.022f), 0.002f)));
                boca = frente + 0.180f;
            }
            else if (canon == "largo")
            {
                c.Cilindro(metal, new Vector3(0f, ejeY, frente + 0.135f), 0.015f, 0.270f, Eje.Z, 10);
                c.Cilindro(Mat.Acero, new Vector3(0f, ejeY, frente + 0.015f), 0.023f, 0.030f, Eje.Z, 12);
                c.Cono(Mat.Acero, new Vector3(0f, ejeY, frente + 0.285f), 0.018f, 0.027f, 0.050f, Eje.Z, 10);
                c.Caja(metal, new Vector3(0f, ejeY + 0.028f, frente + 0.235f), new Vector3(0.008f, 0.040f, 0.016f), 0.002f);
                boca = frente + 0.310f;
            }
            else
            {
                c.Cilindro(Mat.Acero, new Vector3(0f, ejeY, frente + 0.012f), 0.021f, 0.024f, Eje.Z, 12);
                c.Tubo(metal, new Vector3(0f, ejeY, frente + 0.042f), 0.015f, 0.008f, 0.040f, Eje.Z, 10);
                boca = frente + 0.062f;
            }
            c.Boca(new Vector3(0f, ejeY, boca));

            // cargador
            var cg = c.NuevoGrupo("Cargador", new Vector3(0f, -0.050f, -0.025f));
            c.En(cg, () =>
            {
                if (cargador == "largo")
                {
                    c.Perfil(Mat.Negro, new[] { V(-0.050f, -0.045f), V(0.000f, -0.048f), V(-0.018f, -0.200f), V(-0.068f, -0.195f) }, 0.028f, 0f, 0.85f);
                    c.Caja(metal, new Vector3(0f, -0.201f, -0.044f), new Vector3(0.036f, 0.014f, 0.062f), 0.003f, new Vector3(-6f, 0f, 0f));
                }
                else if (cargador == "tambor")
                {
                    c.Caja(metal, new Vector3(0f, -0.065f, -0.030f), new Vector3(0.028f, 0.040f, 0.046f), 0.003f);
                    c.Cilindro(Mat.Negro, new Vector3(0f, -0.135f, -0.028f), 0.068f, 0.056f, Eje.X, 16);
                    c.Cilindro(Mat.Acero, new Vector3(0f, -0.135f, -0.028f), 0.022f, 0.064f, Eje.X, 10);
                }
                else if (cargador == "doble")
                {
                    c.Perfil(Mat.Negro, new[] { V(-0.050f, -0.045f), V(-0.008f, -0.047f), V(-0.050f, -0.170f), V(-0.094f, -0.158f) }, 0.028f);
                    c.Perfil(Mat.Negro, new[] { V(-0.016f, -0.047f), V(0.012f, -0.049f), V(0.066f, -0.150f), V(0.030f, -0.170f) }, 0.028f);
                    c.Caja(Mat.Acero, new Vector3(0f, -0.085f, -0.022f), new Vector3(0.034f, 0.020f, 0.080f), 0.003f);
                }
                else
                    c.Perfil(Mat.Negro, new[] { V(-0.052f, -0.045f), V(0.000f, -0.050f), V(-0.008f, -0.105f), V(-0.062f, -0.098f) }, 0.030f, 0f, 0.85f);
            });

            // culata
            if (culata == "alambre")
            {
                c.Barra(metal, new Vector3(0.018f, 0.120f, atras), new Vector3(0.018f, 0.110f, -0.330f), 0.007f, 8);
                c.Barra(metal, new Vector3(-0.018f, 0.120f, atras), new Vector3(-0.018f, 0.110f, -0.330f), 0.007f, 8);
                c.Caja(Mat.Goma, new Vector3(0f, 0.075f, -0.338f), new Vector3(0.052f, 0.120f, 0.020f), 0.006f);
            }
            else if (culata == "plegada")
            {
                float y = tope + 0.026f;
                c.Simetrico(s => c.Cable(Mat.Acero, 0.007f, 6, new Vector3(s * 0.030f, ejeY, atras + 0.010f), new Vector3(s * 0.030f, y, atras - 0.035f), new Vector3(s * 0.030f, y, 0.120f)));
                c.Caja(Mat.Goma, new Vector3(0f, y, 0.130f), new Vector3(0.080f, 0.022f, 0.045f), 0.006f);
            }
            else if (culata == "solida")
            {
                c.Perfil(piel, new[] { V(atras + 0.010f, 0.138f), V(-0.360f, 0.128f), V(-0.365f, -0.005f), V(-0.305f, 0.000f), V(-0.200f, 0.080f), V(atras + 0.010f, 0.082f) }, 0.038f, 0f, 0.82f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.062f, -0.370f), new Vector3(0.042f, 0.140f, 0.018f), 0.005f);
            }
            else if (culata == "bucle")
                c.Cable(metal, 0.009f, 8, new Vector3(0f, 0.125f, atras), new Vector3(0f, 0.135f, -0.230f), new Vector3(0f, 0.090f, -0.275f), new Vector3(0f, -0.030f, -0.215f), new Vector3(0f, -0.045f, -0.050f));
            else c.Caja(metal, new Vector3(0f, ejeY, atras - 0.008f), new Vector3(0.036f, 0.044f, 0.022f), 0.006f);

            // miras
            if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, tope + 0.008f, 0.020f), new Vector3(0.034f, 0.018f, 0.070f), 0.004f);
                c.Tubo(Mat.Negro, new Vector3(0f, tope + 0.040f, 0.025f), 0.028f, 0.021f, 0.035f, Eje.Z, 12);
                c.Esfera(Mat.LuzRoja, new Vector3(0f, tope + 0.040f, 0.025f), 0.006f, 8, 4);
            }
            else if (mira == "asa")
            {
                c.Cable(metal, 0.009f, 8, new Vector3(0f, tope - 0.005f, -0.060f), new Vector3(0f, tope + 0.050f, -0.035f), new Vector3(0f, tope + 0.050f, 0.085f), new Vector3(0f, tope - 0.005f, 0.115f));
                c.Caja(Mat.Acero, new Vector3(0f, tope + 0.066f, -0.030f), new Vector3(0.016f, 0.022f, 0.012f), 0.002f);
            }
            else if (mira == "tubo")
            {
                c.Caja(metal, new Vector3(0f, tope + 0.012f, 0.020f), new Vector3(0.018f, 0.028f, 0.060f), 0.003f);
                c.Tubo(Mat.Negro, new Vector3(0f, tope + 0.048f, 0.020f), 0.024f, 0.018f, 0.170f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, tope + 0.048f, 0.092f), 0.019f, 0.008f, Eje.Z, 12);
            }
            else
            {
                c.Caja(metal, new Vector3(0f, tope + 0.012f, frente - 0.030f), new Vector3(0.010f, 0.026f, 0.012f), 0.002f);
                c.Simetrico(s => c.Caja(metal, new Vector3(s * 0.012f, tope + 0.010f, -0.050f), new Vector3(0.008f, 0.024f, 0.016f), 0.002f));
            }

            // delantera
            if (delantera == "vertical")
            {
                c.Caja(metal, new Vector3(0f, 0.070f, 0.130f), new Vector3(0.034f, 0.020f, 0.050f), 0.003f);
                c.Cilindro(Mat.Goma, new Vector3(0f, 0.010f, 0.130f), 0.022f, 0.105f, Eje.Y, 10);
            }
            else if (delantera == "correa")
                c.Cable(Mat.Cuero, 0.009f, 6, new Vector3(0f, 0.080f, 0.150f), new Vector3(0f, 0.000f, 0.200f), new Vector3(0f, -0.010f, 0.120f), new Vector3(0f, 0.075f, 0.095f));
            else if (delantera == "linterna")
            {
                c.Caja(metal, new Vector3(0f, 0.070f, 0.140f), new Vector3(0.026f, 0.020f, 0.045f), 0.003f);
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.042f, 0.165f), 0.026f, 0.110f, Eje.Z, 12);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0f, 0.042f, 0.223f), 0.020f, 0.008f, Eje.Z, 12);
            }
            else if (delantera == "angular")
                c.Perfil(Mat.Goma, new[] { V(0.075f, 0.076f), V(0.175f, 0.076f), V(0.165f, 0.050f), V(0.140f, -0.005f), V(0.115f, -0.005f) }, 0.040f, 0f, 0.82f);
        }
    }
}
