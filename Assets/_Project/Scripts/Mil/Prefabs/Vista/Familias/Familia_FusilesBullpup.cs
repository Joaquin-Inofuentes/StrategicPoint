using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles bullpup (cargador detras de la empunadura). E: cuerpo(recto|curvo|esqueleto|anguloso), mira(asa|optica|holo|hierro),
    // cargador(curvo|recto|tambor|caja), canon(corto|medio|largo), boca(apagallamas|freno|silenciador), delantero(nada|vertical|angulada|lanzagranadas),
    // bipode, bayoneta, guardamano_total.
    [FamiliaMil("fusiles_bullpup", "ligeras")]
    public sealed class Familia_FusilesBullpup : IFamiliaDePieza
    {
        static Vector2 P(float z, float y) => new Vector2(z, y);
        static Vector3 V(float y, float z) => new Vector3(0f, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var piel = Mat.Acento; var metal = Mat.MetalOscuro; var negro = Mat.Negro;
            string cuerpo = f.Texto("cuerpo", "recto");
            float tope = 0.135f;
            // carcasa: llega desde la cantonera hasta delante de la empunadura
            if (cuerpo == "recto")
                c.Perfil(piel, new[] { P(-0.34f, 0.005f), P(-0.10f, 0.045f), P(0.19f, 0.060f), P(0.21f, 0.130f), P(-0.31f, tope), P(-0.34f, 0.120f) }, 0.062f, 0f, 0.86f);
            else if (cuerpo == "curvo")
                c.Perfil(piel, new[] { P(-0.34f, -0.015f), P(-0.27f, -0.02f), P(-0.20f, 0.035f), P(-0.06f, 0.055f), P(0.07f, 0.040f), P(0.17f, 0.062f), P(0.23f, 0.105f), P(0.15f, 0.140f), P(-0.02f, 0.160f), P(-0.20f, 0.150f), P(-0.34f, 0.115f) }, 0.064f, 0f, 0.82f);
            else if (cuerpo == "anguloso")
            {
                c.Perfil(piel, new[] { P(-0.34f, -0.035f), P(-0.27f, -0.035f), P(-0.22f, 0.050f), P(0.12f, 0.055f), P(0.27f, 0.085f), P(0.27f, 0.118f), P(0.08f, tope), P(-0.28f, tope), P(-0.34f, 0.100f) }, 0.066f, 0f, 0.9f);
                c.Simetrico(s => c.Caja(negro, new Vector3(s * 0.033f, 0.092f, 0.07f), new Vector3(0.004f, 0.012f, 0.14f), 0f, new Vector3(-8f, 0f, 0f)));
            }
            else
            {
                c.Caja(piel, V(0.105f, -0.02f), new Vector3(0.056f, 0.060f, 0.40f), 0.012f);
                c.Barra(metal, V(0.085f, -0.20f), V(0.005f, -0.33f), 0.011f);
                c.Barra(metal, V(0.010f, -0.33f), V(0.050f, -0.13f), 0.010f);
                c.Barra(metal, V(0.110f, -0.21f), V(0.115f, -0.33f), 0.013f);
            }
            c.Caja(Mat.Negro, V(cuerpo == "esqueleto" ? 0.06f : (cuerpo == "recto" ? 0.065f : 0.050f), -0.350f), new Vector3(0.060f, cuerpo == "esqueleto" ? 0.15f : (cuerpo == "recto" ? 0.13f : 0.15f), 0.028f), 0.008f);
            // expulsion y palanca
            c.Caja(Mat.Acero, new Vector3(0.032f, 0.100f, -0.17f), new Vector3(0.006f, 0.022f, 0.065f), 0.002f);
            c.Caja(Mat.Acero, new Vector3(-0.038f, 0.112f, 0.05f), new Vector3(0.020f, 0.012f, 0.018f), 0.003f);
            // empunadura y arco
            c.Perfil(negro, new[] { P(-0.050f, 0.060f), P(0.010f, 0.060f), P(-0.015f, -0.060f), P(-0.065f, -0.050f) }, 0.042f, 0f, 0.82f);
            c.Cable(metal, 0.0055f, 6, V(0.050f, 0.085f), V(-0.015f, 0.070f), V(-0.022f, -0.005f));
            c.Barra(Mat.Acero, V(0.050f, 0.025f), V(0.020f, 0.020f), 0.005f, 6);

            // cargador detras de la empunadura
            string carg = f.Texto("cargador", "curvo");
            var mag = c.NuevoGrupo("Cargador", V(0.04f, -0.18f));
            c.En(mag, () =>
            {
                if (carg == "curvo")
                    c.Perfil(metal, new[] { P(-0.215f, 0.055f), P(-0.140f, 0.055f), P(-0.130f, -0.040f), P(-0.095f, -0.120f), P(-0.160f, -0.140f), P(-0.195f, -0.055f) }, 0.036f, 0f, 0.85f);
                else if (carg == "recto")
                    c.Perfil(metal, new[] { P(-0.205f, 0.050f), P(-0.140f, 0.050f), P(-0.135f, -0.085f), P(-0.200f, -0.085f) }, 0.036f, 0f, 0.85f);
                else if (carg == "tambor")
                {
                    c.Caja(metal, V(0.020f, -0.175f), new Vector3(0.036f, 0.07f, 0.055f), 0.006f);
                    c.Cilindro(metal, V(-0.055f, -0.175f), 0.078f, 0.075f, Eje.X, 16);
                    c.Cilindro(Mat.Acero, V(-0.055f, -0.175f), 0.030f, 0.085f, Eje.X, 10);
                }
                else
                {
                    c.Caja(metal, V(-0.035f, -0.175f), new Vector3(0.085f, 0.145f, 0.110f), 0.014f);
                    c.Caja(piel, V(-0.035f, -0.175f), new Vector3(0.090f, 0.030f, 0.114f), 0.004f);
                }
            });

            string canon = f.Texto("canon", "medio");
            float punta = canon == "corto" ? 0.31f : canon == "medio" ? 0.42f : 0.56f;
            float yc = 0.095f;
            c.Cilindro(metal, V(yc, (0.18f + punta) * 0.5f), canon == "largo" ? 0.015f : 0.017f, punta - 0.18f, Eje.Z, 10);
            if (f.Si("guardamano_total"))
            {
                c.Caja(metal, V(yc, 0.27f), new Vector3(0.056f, 0.062f, 0.14f), 0.014f);
                c.Simetrico(s => c.Repetir(3, i => c.Caja(negro, new Vector3(s * 0.029f, yc, 0.23f + i * 0.04f), new Vector3(0.003f, 0.022f, 0.022f))));
            }
            if (canon == "largo") c.Tubo(metal, V(yc, 0.34f), 0.025f, 0.015f, 0.08f, Eje.Z, 10);

            string boca = f.Texto("boca", "apagallamas");
            if (boca == "apagallamas") { c.Tubo(Mat.Acero, V(yc, punta + 0.025f), 0.024f, 0.012f, 0.05f, Eje.Z, 8); c.Boca(V(yc, punta + 0.05f)); }
            else if (boca == "freno")
            {
                c.Caja(Mat.Acero, V(yc, punta + 0.035f), new Vector3(0.064f, 0.046f, 0.070f), 0.008f);
                c.Repetir(3, i => c.Caja(negro, V(yc, punta + 0.015f + i * 0.020f), new Vector3(0.066f, 0.022f, 0.008f)));
                c.Boca(V(yc, punta + 0.07f));
            }
            else { c.Cilindro(negro, V(yc, punta + 0.09f), 0.033f, 0.20f, Eje.Z, 14); c.Cilindro(metal, V(yc, punta + 0.19f), 0.024f, 0.012f, Eje.Z, 12); c.Boca(V(yc, punta + 0.20f)); }

            string del = f.Texto("delantero", "nada");
            if (del == "vertical") { c.Caja(metal, V(0.052f, 0.13f), new Vector3(0.034f, 0.016f, 0.07f), 0.004f); c.Cilindro(negro, V(-0.005f, 0.13f), 0.019f, 0.11f, Eje.Y, 10); }
            else if (del == "angulada") c.Perfil(negro, new[] { P(0.055f, 0.062f), P(0.20f, 0.065f), P(0.19f, 0.040f), P(0.08f, -0.005f) }, 0.038f, 0f, 0.8f);
            else if (del == "lanzagranadas")
            {
                c.Tubo(metal, V(0.030f, 0.23f), 0.038f, 0.028f, 0.20f, Eje.Z, 14);
                c.Caja(metal, V(0.062f, 0.17f), new Vector3(0.030f, 0.030f, 0.07f), 0.005f);
                c.Cilindro(Mat.Laton, V(0.030f, 0.30f), 0.028f, 0.02f, Eje.Z, 12);
                c.Perfil(negro, new[] { P(0.11f, 0.030f), P(0.14f, 0.030f), P(0.115f, -0.045f), P(0.090f, -0.040f) }, 0.028f, 0f, 0.8f);
            }

            string mira = f.Texto("mira", "hierro");
            float ym = cuerpo == "curvo" ? 0.155f : tope;
            if (mira == "asa")
            {
                c.Perfil(metal, new[] { P(-0.16f, ym - 0.01f), P(-0.12f, ym + 0.065f), P(0.08f, ym + 0.065f), P(0.14f, ym - 0.015f), P(0.10f, ym - 0.015f), P(0.06f, ym + 0.038f), P(-0.10f, ym + 0.038f), P(-0.125f, ym - 0.01f) }, 0.022f, 0f, 0.8f);
                c.Cilindro(negro, V(ym + 0.078f, -0.02f), 0.017f, 0.09f, Eje.Z, 12);
            }
            else if (mira == "optica")
            {
                c.Caja(metal, V(ym + 0.012f, -0.03f), new Vector3(0.028f, 0.034f, 0.13f), 0.004f);
                c.Revolucion(negro, V(ym + 0.054f, -0.03f), Eje.Z, 14, P(0.024f, -0.13f), P(0.028f, -0.085f), P(0.020f, -0.07f), P(0.020f, 0.07f), P(0.037f, 0.10f), P(0.037f, 0.15f));
                c.Cilindro(Mat.Vidrio, V(ym + 0.054f, 0.122f), 0.030f, 0.004f, Eje.Z, 14);
                c.Cilindro(metal, V(ym + 0.082f, -0.02f), 0.011f, 0.022f, Eje.Y, 8);
            }
            else if (mira == "holo")
            {
                c.Caja(negro, V(ym + 0.012f, 0.00f), new Vector3(0.042f, 0.026f, 0.11f), 0.006f);
                c.Simetrico(s => c.Caja(negro, new Vector3(s * 0.024f, ym + 0.052f, 0.02f), new Vector3(0.008f, 0.060f, 0.045f), 0.002f));
                c.Caja(negro, V(ym + 0.086f, 0.02f), new Vector3(0.056f, 0.010f, 0.045f), 0.003f);
                c.Caja(Mat.LuzCian, V(ym + 0.052f, 0.02f), new Vector3(0.040f, 0.050f, 0.004f));
            }
            else
            {
                c.Caja(metal, V(ym + 0.004f, -0.06f), new Vector3(0.022f, 0.010f, 0.26f), 0.002f);
                c.Perfil(metal, new[] { P(0.12f, ym - 0.012f), P(0.19f, ym - 0.012f), P(0.165f, ym + 0.055f), P(0.150f, ym + 0.055f) }, 0.014f);
                c.Caja(metal, V(ym + 0.028f, -0.17f), new Vector3(0.028f, 0.045f, 0.020f), 0.004f);
            }

            if (f.Si("bipode"))
            {
                float z = Mathf.Min(punta - 0.04f, 0.38f);
                c.Cilindro(Mat.Acero, V(yc, z), 0.024f, 0.03f, Eje.Z, 8);
                c.Simetrico(s => { c.Barra(Mat.Acero, V(yc - 0.015f, z), new Vector3(s * 0.10f, -0.13f, z + 0.04f), 0.008f, 6); c.Caja(Mat.Negro, new Vector3(s * 0.10f, -0.133f, z + 0.04f), new Vector3(0.026f, 0.014f, 0.05f), 0.003f); });
            }
            if (f.Si("bayoneta"))
            {
                float z = punta - 0.06f;
                c.Caja(metal, V(yc - 0.030f, z), new Vector3(0.022f, 0.040f, 0.05f), 0.003f);
                c.Perfil(Mat.Acero, new[] { P(z + 0.02f, yc - 0.020f), P(z + 0.22f, yc - 0.025f), P(z + 0.27f, yc - 0.035f), P(z + 0.20f, yc - 0.062f), P(z + 0.02f, yc - 0.055f) }, 0.010f, 0f, 0.6f);
            }
        }
    }
}
