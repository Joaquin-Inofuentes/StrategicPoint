using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Subfusiles de tubo. E: carga(lateral|lateral_curvo|curvo|recto|tambor), camisa(lisa|perforada|aletas|silenciador|corta),
    // culata(esqueleto|madera|t|bucle|plegada), apoyo(nada|madera|vertical|funda), boca(nada|freno|bayoneta|trompeta), mira(hierro|tubo|aro).
    [FamiliaMil("subfusiles_tubulares", "ligeras")]
    public sealed class Familia_SubfusilesTubulares : IFamiliaDePieza
    {
        static Vector2 V(float z, float y) => new Vector2(z, y);
        const float Y = 0.100f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro;
            string carga = f.Texto("carga", "lateral"), camisa = f.Texto("camisa", "perforada"), culata = f.Texto("culata", "esqueleto");
            string apoyo = f.Texto("apoyo", "nada"), boca = f.Texto("boca", "nada"), mira = f.Texto("mira", "hierro");

            // tubo receptor con tapas y ranura
            c.Cilindro(piel, new Vector3(0f, Y, 0.035f), 0.033f, 0.310f, Eje.Z, 14);
            c.Cilindro(metal, new Vector3(0f, Y, -0.128f), 0.037f, 0.028f, Eje.Z, 14);
            c.Cilindro(metal, new Vector3(0f, Y, 0.192f), 0.037f, 0.024f, Eje.Z, 14);
            c.Caja(Mat.Negro, new Vector3(0.031f, Y + 0.008f, 0.010f), new Vector3(0.008f, 0.012f, 0.150f));
            var palanca = c.NuevoGrupo("Palanca", new Vector3(0.040f, Y + 0.008f, 0.050f), Mov.Retroceso, Vector3.back, 0.060f);
            c.En(palanca, () => c.Cilindro(Mat.Acero, new Vector3(0.046f, Y + 0.008f, 0.060f), 0.009f, 0.034f, Eje.X, 8));
            // caja del gatillo
            c.Caja(metal, new Vector3(0f, 0.060f, -0.040f), new Vector3(0.038f, 0.028f, 0.130f), 0.005f);
            c.Cable(metal, 0.0045f, 6, new Vector3(0f, 0.052f, 0.012f), new Vector3(0f, 0.018f, 0.004f), new Vector3(0f, 0.016f, -0.040f), new Vector3(0f, 0.050f, -0.050f));
            c.Barra(Mat.Acero, new Vector3(0f, 0.050f, -0.020f), new Vector3(0f, 0.028f, -0.027f), 0.005f, 6);
            if (culata != "madera")
                c.Perfil(Mat.MaderaOscura, new[] { V(-0.095f, 0.050f), V(-0.045f, 0.050f), V(-0.072f, -0.060f), V(-0.124f, -0.052f) }, 0.034f, 0f, 0.82f);

            // cargador
            var cg = c.NuevoGrupo("Cargador", new Vector3(0f, Y, 0.110f));
            c.En(cg, () =>
            {
                if (carga == "lateral")
                {
                    c.Caja(metal, new Vector3(-0.045f, Y, 0.110f), new Vector3(0.036f, 0.046f, 0.060f), 0.005f);
                    c.Caja(Mat.Negro, new Vector3(-0.170f, Y, 0.110f), new Vector3(0.220f, 0.030f, 0.042f), 0.004f);
                }
                else if (carga == "lateral_curvo")
                {
                    c.Caja(metal, new Vector3(-0.045f, Y, 0.110f), new Vector3(0.036f, 0.046f, 0.060f), 0.005f);
                    c.Planta(Mat.Negro, new[] { new Vector2(-0.055f, 0.135f), new Vector2(-0.140f, 0.132f), new Vector2(-0.215f, 0.095f), new Vector2(-0.268f, 0.030f), new Vector2(-0.228f, 0.010f), new Vector2(-0.185f, 0.062f), new Vector2(-0.130f, 0.088f), new Vector2(-0.055f, 0.087f) }, 0.030f, Y);
                }
                else if (carga == "curvo")
                {
                    c.Caja(metal, new Vector3(0f, 0.064f, 0.110f), new Vector3(0.040f, 0.034f, 0.062f), 0.005f);
                    c.Perfil(Mat.Negro, new[] { V(0.088f, 0.050f), V(0.134f, 0.050f), V(0.148f, -0.040f), V(0.180f, -0.115f), V(0.215f, -0.165f), V(0.180f, -0.188f), V(0.135f, -0.125f), V(0.103f, -0.045f) }, 0.028f);
                }
                else if (carga == "recto")
                {
                    c.Caja(metal, new Vector3(0f, 0.060f, 0.110f), new Vector3(0.040f, 0.042f, 0.064f), 0.005f);
                    c.Caja(Mat.Negro, new Vector3(0f, -0.075f, 0.110f), new Vector3(0.028f, 0.230f, 0.044f), 0.004f);
                    c.Caja(Mat.Acero, new Vector3(0f, -0.192f, 0.110f), new Vector3(0.034f, 0.014f, 0.052f), 0.003f);
                }
                else
                {
                    c.Caja(metal, new Vector3(0f, 0.058f, 0.110f), new Vector3(0.036f, 0.040f, 0.052f), 0.004f);
                    c.Cilindro(metal, new Vector3(0f, -0.022f, 0.110f), 0.085f, 0.048f, Eje.Z, 18);
                    c.Anillo(Mat.Acero, new Vector3(0f, -0.022f, 0.136f), 0.058f, 0.008f, Eje.Z, 18, 5);
                    c.Cilindro(Mat.Acero, new Vector3(0f, -0.022f, 0.110f), 0.022f, 0.062f, Eje.Z, 10);
                }
            });

            // camisa / canon
            float fin;
            if (camisa == "perforada")
            {
                c.Tubo(piel, new Vector3(0f, Y, 0.314f), 0.029f, 0.022f, 0.220f, Eje.Z, 14);
                c.Repetir(4, i => c.Repetir(3, k => { float g = (k * 90f) * Mathf.Deg2Rad; c.Caja(Mat.Negro, new Vector3(Mathf.Cos(g) * 0.028f, Y + Mathf.Sin(g) * 0.028f, 0.240f + i * 0.050f), new Vector3(0.010f, 0.010f, 0.026f), 0.002f, new Vector3(0f, 0f, k * 90f)); }));
                c.Cilindro(Mat.Acero, new Vector3(0f, Y, 0.330f), 0.013f, 0.260f, Eje.Z, 10);
                fin = 0.460f;
            }
            else if (camisa == "aletas")
            {
                c.Cilindro(metal, new Vector3(0f, Y, 0.340f), 0.016f, 0.280f, Eje.Z, 10);
                c.Repetir(8, i => c.Cilindro(metal, new Vector3(0f, Y, 0.220f + i * 0.021f), 0.031f - i * 0.0012f, 0.010f, Eje.Z, 12));
                fin = 0.480f;
            }
            else if (camisa == "silenciador")
            {
                c.Cilindro(Mat.Negro, new Vector3(0f, Y, 0.355f), 0.040f, 0.300f, Eje.Z, 14);
                c.Repetir(3, i => c.Anillo(Mat.Acero, new Vector3(0f, Y, 0.220f + i * 0.135f), 0.039f, 0.008f, Eje.Z, 14, 5));
                fin = 0.505f;
            }
            else if (camisa == "corta")
            {
                c.Cilindro(Mat.Acero, new Vector3(0f, Y, 0.215f), 0.024f, 0.030f, Eje.Z, 12);
                c.Cilindro(metal, new Vector3(0f, Y, 0.255f), 0.015f, 0.070f, Eje.Z, 10);
                fin = 0.290f;
            }
            else
            {
                c.Cono(metal, new Vector3(0f, Y, 0.245f), 0.026f, 0.017f, 0.080f, Eje.Z, 12);
                c.Cilindro(metal, new Vector3(0f, Y, 0.420f), 0.015f, 0.290f, Eje.Z, 10);
                fin = 0.565f;
            }

            if (boca == "freno")
            {
                c.Caja(Mat.Acero, new Vector3(0f, Y, fin + 0.030f), new Vector3(0.052f, 0.040f, 0.062f), 0.008f);
                c.Repetir(2, i => c.Caja(Mat.Negro, new Vector3(0f, Y + 0.021f, fin + 0.018f + i * 0.026f), new Vector3(0.034f, 0.004f, 0.012f)));
                fin += 0.062f;
            }
            else if (boca == "bayoneta")
            {
                c.Caja(metal, new Vector3(0f, Y - 0.028f, fin - 0.030f), new Vector3(0.022f, 0.028f, 0.060f), 0.004f);
                c.Perfil(Mat.Acero, new[] { V(fin - 0.010f, Y - 0.020f), V(fin + 0.170f, Y - 0.022f), V(fin + 0.235f, Y - 0.038f), V(fin + 0.160f, Y - 0.052f), V(fin - 0.010f, Y - 0.050f) }, 0.010f);
            }
            else if (boca == "trompeta")
            {
                c.Revolucion(Mat.Laton, new Vector3(0f, Y, fin), Eje.Z, 14, new Vector2(0.018f, -0.010f), new Vector2(0.022f, 0.040f), new Vector2(0.052f, 0.095f), new Vector2(0.040f, 0.095f), new Vector2(0.012f, 0.040f));
                fin += 0.095f;
            }
            c.Boca(new Vector3(0f, Y, fin));

            // culata
            if (culata == "esqueleto")
            {
                c.Barra(metal, new Vector3(0f, Y + 0.010f, -0.135f), new Vector3(0f, Y - 0.005f, -0.380f), 0.011f, 8);
                c.Barra(metal, new Vector3(0f, 0.050f, -0.110f), new Vector3(0f, -0.025f, -0.380f), 0.011f, 8);
                c.Caja(metal, new Vector3(0f, 0.038f, -0.388f), new Vector3(0.036f, 0.150f, 0.022f), 0.006f);
            }
            else if (culata == "madera")
            {
                c.Perfil(piel, new[] { V(-0.140f, 0.118f), V(0.000f, 0.070f), V(0.000f, 0.040f), V(-0.085f, 0.030f), V(-0.135f, -0.010f), V(-0.165f, 0.030f), V(-0.200f, 0.040f), V(-0.400f, -0.045f), V(-0.420f, 0.085f), V(-0.200f, 0.110f) }, 0.042f, 0f, 0.8f);
                c.Caja(Mat.Laton, new Vector3(0f, 0.020f, -0.418f), new Vector3(0.044f, 0.134f, 0.014f), 0.003f, new Vector3(-8f, 0f, 0f));
            }
            else if (culata == "t")
            {
                c.Cilindro(metal, new Vector3(0f, Y, -0.260f), 0.019f, 0.250f, Eje.Z, 10);
                c.Caja(metal, new Vector3(0f, Y - 0.035f, -0.388f), new Vector3(0.038f, 0.140f, 0.024f), 0.007f);
                c.Caja(Mat.Goma, new Vector3(0f, Y + 0.030f, -0.260f), new Vector3(0.040f, 0.016f, 0.110f), 0.005f);
            }
            else if (culata == "bucle")
                c.Cable(metal, 0.012f, 8, new Vector3(0f, Y, -0.135f), new Vector3(0f, Y + 0.012f, -0.340f), new Vector3(0f, Y - 0.040f, -0.385f), new Vector3(0f, -0.030f, -0.350f), new Vector3(0f, -0.020f, -0.290f), new Vector3(0f, 0.050f, -0.120f));
            else
            {
                c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * 0.038f, Y - 0.015f, -0.125f), new Vector3(s * 0.038f, 0.055f, 0.120f), 0.007f, 6));
                c.Caja(Mat.Acero, new Vector3(0f, 0.045f, 0.140f), new Vector3(0.092f, 0.024f, 0.050f), 0.006f);
            }

            // apoyo de la mano delantera
            if (apoyo == "madera")
                c.Perfil(Mat.Madera, new[] { V(0.140f, 0.078f), V(0.350f, 0.080f), V(0.335f, 0.040f), V(0.160f, 0.030f) }, 0.050f, 0f, 0.78f);
            else if (apoyo == "vertical")
            {
                c.Caja(metal, new Vector3(0f, 0.062f, 0.220f), new Vector3(0.032f, 0.026f, 0.044f), 0.004f);
                c.Cono(Mat.Madera, new Vector3(0f, -0.010f, 0.220f), 0.019f, 0.025f, 0.125f, Eje.Y, 10);
            }
            else if (apoyo == "funda")
                c.Cilindro(Mat.Cuero, new Vector3(0f, Y, 0.250f), 0.043f, 0.095f, Eje.Z, 12);

            // miras
            if (mira == "tubo")
            {
                c.Simetrico(s => c.Caja(metal, new Vector3(0f, Y + 0.042f, 0.020f + s * 0.055f), new Vector3(0.016f, 0.028f, 0.014f), 0.002f));
                c.Tubo(Mat.Negro, new Vector3(0f, Y + 0.074f, 0.020f), 0.023f, 0.018f, 0.200f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, Y + 0.074f, 0.105f), 0.019f, 0.008f, Eje.Z, 12);
            }
            else if (mira == "aro")
            {
                c.Caja(metal, new Vector3(0f, Y + 0.045f, 0.170f), new Vector3(0.010f, 0.030f, 0.012f), 0.002f);
                // aro octogonal de barras (hueco de verdad)
                c.Repetir(8, i =>
                {
                    float a = i * Mathf.PI * 0.25f, b = (i + 1) * Mathf.PI * 0.25f;
                    c.Barra(Mat.Acero, new Vector3(Mathf.Cos(a) * 0.036f, Y + 0.096f + Mathf.Sin(a) * 0.036f, 0.170f), new Vector3(Mathf.Cos(b) * 0.036f, Y + 0.096f + Mathf.Sin(b) * 0.036f, 0.170f), 0.0045f, 5);
                });
                c.Barra(Mat.Acero, new Vector3(-0.034f, Y + 0.096f, 0.170f), new Vector3(0.034f, Y + 0.096f, 0.170f), 0.003f, 5);
                c.Barra(Mat.Acero, new Vector3(0f, Y + 0.062f, 0.170f), new Vector3(0f, Y + 0.130f, 0.170f), 0.003f, 5);
                c.Caja(metal, new Vector3(0f, Y + 0.044f, -0.085f), new Vector3(0.014f, 0.028f, 0.014f), 0.002f);
            }
            else
            {
                c.Caja(metal, new Vector3(0f, Y + 0.043f, 0.188f), new Vector3(0.008f, 0.030f, 0.012f), 0.002f);
                c.Caja(metal, new Vector3(0f, Y + 0.041f, -0.100f), new Vector3(0.022f, 0.022f, 0.016f), 0.003f);
            }
        }
    }
}
