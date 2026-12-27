using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Escopetas de corredera. E: culata(fija|pistola|plegable|sin|tactica), tubo(corto|largo|doble), bomba(estriada|vertical|ancha),
    // boca(lisa|puertas|choke|compensador), mira(perla|fantasma|punto), portacartuchos(no|lateral|culata), escudo, bayoneta, linterna, canon(corto|medio|largo).
    [FamiliaMil("escopetas_corredera", "ligeras")]
    public sealed class Familia_EscopetasCorredera : IFamiliaDePieza
    {
        static Vector2 P(float z, float y) => new Vector2(z, y);
        static Vector3 V(float y, float z) => new Vector3(0f, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var mueble = Mat.Acento; var metal = Mat.MetalOscuro; var acero = Mat.Acero; var negro = Mat.Negro;
            c.Perfil(metal, new[] { P(-0.13f, 0.040f), P(0.11f, 0.040f), P(0.11f, 0.125f), P(-0.07f, 0.125f), P(-0.13f, 0.095f) }, 0.054f, 0f, 0.86f);
            c.Caja(acero, new Vector3(0.028f, 0.095f, 0.01f), new Vector3(0.005f, 0.030f, 0.085f), 0.002f);
            c.Cable(metal, 0.006f, 6, V(0.045f, 0.010f), V(-0.005f, 0.000f), V(-0.008f, -0.055f), V(0.042f, -0.080f));
            c.Barra(acero, V(0.040f, -0.030f), V(0.010f, -0.037f), 0.005f, 6);

            string canon = f.Texto("canon", "medio");
            float punta = canon == "corto" ? 0.42f : canon == "medio" ? 0.56f : 0.74f;
            c.Cilindro(metal, V(0.105f, (0.11f + punta) * 0.5f), 0.020f, punta - 0.11f, Eje.Z, 12);
            string tubo = f.Texto("tubo", "corto");
            float ft = tubo == "largo" ? punta - 0.01f : punta - 0.14f;
            if (tubo == "doble")
                c.Simetrico(s =>
                {
                    c.Cilindro(metal, new Vector3(s * 0.022f, 0.057f, (0.11f + ft) * 0.5f), 0.020f, ft - 0.11f, Eje.Z, 10);
                    c.Cilindro(acero, new Vector3(s * 0.022f, 0.057f, ft), 0.023f, 0.025f, Eje.Z, 10);
                });
            else
            {
                c.Cilindro(metal, V(0.062f, (0.11f + ft) * 0.5f), 0.019f, ft - 0.11f, Eje.Z, 10);
                c.Cilindro(acero, V(0.062f, ft), 0.023f, 0.025f, Eje.Z, 10);
            }
            c.Caja(metal, V(0.085f, ft - 0.035f), new Vector3(0.030f, 0.070f, 0.020f), 0.005f);

            // corredera
            string bomba = f.Texto("bomba", "estriada");
            var g = c.NuevoGrupo("Corredera", V(0.06f, 0.25f), Mov.Retroceso, Vector3.back, 0.09f);
            float ancho = tubo == "doble" ? 0.096f : 0.062f;
            c.En(g, () =>
            {
                if (bomba == "estriada")
                {
                    c.Caja(mueble, V(0.057f, 0.245f), new Vector3(ancho, 0.060f, 0.16f), 0.018f);
                    c.Repetir(5, i => c.Caja(negro, V(0.057f, 0.190f + i * 0.028f), new Vector3(ancho + 0.004f, 0.046f, 0.009f), 0.002f));
                }
                else if (bomba == "vertical")
                {
                    c.Caja(mueble, V(0.057f, 0.245f), new Vector3(ancho, 0.052f, 0.13f), 0.012f);
                    c.Perfil(mueble, new[] { P(0.225f, 0.040f), P(0.285f, 0.040f), P(0.265f, -0.080f), P(0.220f, -0.072f) }, 0.036f, 0f, 0.8f);
                }
                else
                    c.Perfil(mueble, new[] { P(0.155f, 0.020f), P(0.19f, -0.005f), P(0.34f, -0.005f), P(0.375f, 0.035f), P(0.36f, 0.090f), P(0.155f, 0.090f) }, ancho + 0.016f, 0f, 0.78f);
            });

            string culata = f.Texto("culata", "fija");
            if (culata == "fija")
            {
                c.Perfil(mueble, new[] { P(-0.46f, -0.085f), P(-0.19f, 0.015f), P(-0.12f, 0.045f), P(-0.12f, 0.100f), P(-0.20f, 0.085f), P(-0.46f, 0.075f) }, 0.050f, 0f, 0.80f);
                c.Caja(Mat.Negro, V(-0.005f, -0.470f), new Vector3(0.052f, 0.170f, 0.028f), 0.008f);
            }
            else if (culata == "tactica")
            {
                c.Perfil(negro, new[] { P(-0.12f, 0.045f), P(-0.11f, 0.040f), P(-0.15f, -0.085f), P(-0.20f, -0.075f), P(-0.17f, 0.045f) }, 0.040f, 0f, 0.82f);
                c.Cilindro(metal, V(0.085f, -0.25f), 0.020f, 0.24f, Eje.Z, 10);
                c.Perfil(mueble, new[] { P(-0.45f, -0.030f), P(-0.39f, -0.020f), P(-0.28f, 0.060f), P(-0.28f, 0.115f), P(-0.45f, 0.115f) }, 0.050f, 0f, 0.82f);
                c.Caja(Mat.Negro, V(0.042f, -0.462f), new Vector3(0.052f, 0.160f, 0.026f), 0.008f);
            }
            else
            {
                c.Perfil(mueble, new[] { P(-0.12f, 0.095f), P(-0.11f, 0.040f), P(-0.16f, -0.095f), P(-0.22f, -0.080f), P(-0.18f, 0.060f), P(-0.15f, 0.095f) }, 0.044f, 0f, 0.82f);
                if (culata == "plegable")
                {
                    c.Cilindro(acero, V(0.125f, -0.11f), 0.018f, 0.06f, Eje.X, 8);
                    c.Simetrico(s => c.Barra(acero, new Vector3(s * 0.028f, 0.128f, -0.11f), new Vector3(s * 0.028f, 0.160f, 0.14f), 0.008f, 6));
                    c.Caja(metal, V(0.160f, 0.15f), new Vector3(0.080f, 0.016f, 0.060f), 0.004f);
                }
                else if (culata == "sin")
                {
                    c.Cilindro(acero, V(0.075f, -0.14f), 0.026f, 0.025f, Eje.Z, 10);
                    c.Anillo(acero, V(0.060f, -0.165f), 0.022f, 0.010f, Eje.X, 12, 5);
                }
                else
                {
                    c.Barra(acero, V(0.090f, -0.13f), V(0.095f, -0.42f), 0.012f);
                    c.Barra(acero, V(-0.075f, -0.19f), V(0.040f, -0.42f), 0.009f);
                    c.Caja(Mat.Negro, V(0.040f, -0.430f), new Vector3(0.050f, 0.145f, 0.024f), 0.008f);
                }
            }

            string boca = f.Texto("boca", "lisa");
            float y = 0.105f;
            if (boca == "lisa") { c.Tubo(acero, V(y, punta), 0.023f, 0.014f, 0.025f, Eje.Z, 12); c.Boca(V(y, punta + 0.012f)); }
            else if (boca == "puertas")
            {
                c.Tubo(acero, V(y, punta + 0.03f), 0.032f, 0.018f, 0.07f, Eje.Z, 10);
                c.Repetir(6, i => { float a = i * Mathf.PI / 3f; c.Cono(acero, new Vector3(Mathf.Cos(a) * 0.025f, y + Mathf.Sin(a) * 0.025f, punta + 0.085f), 0.010f, 0.001f, 0.045f, Eje.Z, 4); });
                c.Boca(V(y, punta + 0.09f));
            }
            else if (boca == "choke") { c.Cono(acero, V(y, punta + 0.04f), 0.022f, 0.038f, 0.09f, Eje.Z, 12); c.Boca(V(y, punta + 0.085f)); }
            else
            {
                c.Caja(metal, V(y, punta + 0.05f), new Vector3(0.090f, 0.044f, 0.10f), 0.008f);
                c.Repetir(3, i => c.Caja(negro, V(y + 0.024f, punta + 0.025f + i * 0.027f), new Vector3(0.055f, 0.006f, 0.012f)));
                c.Boca(V(y, punta + 0.10f));
            }

            string mira = f.Texto("mira", "perla");
            if (mira == "perla") c.Esfera(Mat.Laton, V(0.130f, punta - 0.02f), 0.008f, 8, 4);
            else if (mira == "fantasma")
            {
                c.Caja(metal, V(0.132f, -0.05f), new Vector3(0.040f, 0.018f, 0.05f), 0.004f);
                c.Anillo(metal, V(0.163f, -0.05f), 0.021f, 0.009f, Eje.Z, 12, 4);
                c.Simetrico(s => c.Caja(metal, new Vector3(s * 0.018f, 0.150f, punta - 0.04f), new Vector3(0.006f, 0.052f, 0.022f), 0.001f, new Vector3(0f, 0f, -s * 14f)));
                c.Caja(metal, V(0.140f, punta - 0.04f), new Vector3(0.008f, 0.035f, 0.010f));
            }
            else
            {
                c.Caja(negro, V(0.136f, -0.02f), new Vector3(0.034f, 0.022f, 0.07f), 0.004f);
                c.Tubo(negro, V(0.174f, -0.02f), 0.033f, 0.026f, 0.055f, Eje.Z, 12);
                c.Esfera(Mat.LuzRoja, V(0.174f, -0.02f), 0.007f, 6, 3);
            }

            string porta = f.Texto("portacartuchos", "no");
            if (porta == "lateral")
            {
                c.Caja(negro, new Vector3(-0.031f, 0.085f, -0.005f), new Vector3(0.010f, 0.036f, 0.17f), 0.002f);
                c.Repetir(5, i => { float z = -0.07f + i * 0.033f; c.Cilindro(Mat.Rojo, new Vector3(-0.047f, 0.092f, z), 0.012f, 0.062f, Eje.Y, 8); c.Cilindro(Mat.Laton, new Vector3(-0.047f, 0.054f, z), 0.0125f, 0.014f, Eje.Y, 8); });
            }
            else if (porta == "culata")
            {
                c.Caja(negro, V(0.025f, -0.30f), new Vector3(0.064f, 0.060f, 0.19f), 0.008f);
                c.Simetrico(s => c.Repetir(5, i => { float z = -0.37f + i * 0.035f; c.Cilindro(Mat.Rojo, new Vector3(s * 0.040f, 0.040f, z), 0.012f, 0.072f, Eje.Y, 6); c.Cilindro(Mat.Laton, new Vector3(s * 0.040f, -0.004f, z), 0.0125f, 0.016f, Eje.Y, 6); }));
            }
            if (f.Si("escudo"))
            {
                float l = punta - 0.20f;
                c.Caja(acero, V(0.135f, 0.14f + l * 0.5f), new Vector3(0.050f, 0.020f, l), 0.008f);
                c.Repetir(5, i => c.Caja(negro, V(0.146f, 0.17f + i * (l - 0.06f) / 4f), new Vector3(0.030f, 0.004f, 0.022f)));
                c.Simetrico(s => c.Caja(acero, new Vector3(s * 0.025f, 0.118f, 0.14f + l * 0.5f), new Vector3(0.006f, 0.030f, l), 0.001f));
            }
            if (f.Si("bayoneta"))
            {
                c.Caja(metal, V(0.070f, punta - 0.07f), new Vector3(0.024f, 0.055f, 0.05f), 0.004f);
                c.Perfil(acero, new[] { P(punta - 0.05f, 0.050f), P(punta + 0.22f, 0.042f), P(punta + 0.29f, 0.028f), P(punta + 0.21f, 0.000f), P(punta - 0.05f, 0.010f) }, 0.010f, 0f, 0.6f);
            }
            if (f.Si("linterna"))
            {
                c.Caja(metal, new Vector3(-0.030f, 0.060f, ft - 0.05f), new Vector3(0.028f, 0.020f, 0.03f), 0.003f);
                c.Cilindro(negro, new Vector3(-0.062f, 0.060f, ft - 0.03f), 0.024f, 0.11f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, new Vector3(-0.062f, 0.060f, ft + 0.028f), 0.018f, 0.006f, Eje.Z, 10);
            }
        }
    }
}
