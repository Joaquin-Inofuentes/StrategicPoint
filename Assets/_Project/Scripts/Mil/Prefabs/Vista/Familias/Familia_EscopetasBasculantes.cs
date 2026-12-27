using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Escopetas de dos canos que se quiebran (grupo "Canos" con bisagra). E: disposicion(paralelos|superpuestos), canon(recortado|medio|largo),
    // culata(completa|pistola|recortada|montecarlo), martillos, guarda(fina|castor|vertical), mira(perla|banda|hierro|optica), portacartuchos, correa, bayoneta, boca(lisa|trabuco|freno).
    [FamiliaMil("escopetas_basculantes", "ligeras")]
    public sealed class Familia_EscopetasBasculantes : IFamiliaDePieza
    {
        static Vector2 P(float z, float y) => new Vector2(z, y);
        static Vector3 V(float y, float z) => new Vector3(0f, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var madera = Mat.Acento; var metal = Mat.MetalOscuro; var acero = Mat.Acero; var laton = Mat.Laton;
            bool sup = f.Texto("disposicion") == "superpuestos";
            string canon = f.Texto("canon", "medio");
            float punta = canon == "recortado" ? 0.28f : canon == "medio" ? 0.50f : 0.74f;
            float r = 0.022f;
            float yAlto = sup ? 0.128f : 0.108f;

            // bascula
            c.Perfil(acero, new[] { P(-0.09f, 0.040f), P(0.075f, 0.040f), P(0.075f, 0.080f), P(0.030f, 0.085f), P(0.020f, yAlto + 0.018f), P(-0.05f, yAlto + 0.012f), P(-0.09f, 0.095f) }, sup ? 0.056f : 0.082f, 0f, 0.86f);
            c.Cilindro(laton, V(0.058f, 0.060f), 0.012f, sup ? 0.064f : 0.090f, Eje.X, 10);
            c.Caja(laton, V(yAlto + 0.022f, -0.035f), new Vector3(0.012f, 0.010f, 0.050f), 0.003f);
            // gatillos
            c.Cable(metal, 0.006f, 6, V(0.042f, 0.040f), V(-0.008f, 0.025f), V(-0.008f, -0.070f), V(0.040f, -0.095f));
            c.Barra(laton, V(0.040f, 0.000f), V(0.008f, -0.008f), 0.005f, 6);
            c.Barra(laton, V(0.040f, -0.035f), V(0.008f, -0.043f), 0.005f, 6);

            var canos = c.NuevoGrupo("Canos", V(0.055f, 0.070f), Mov.Rota, Vector3.right, 30f);
            string boca = f.Texto("boca", "lisa");
            c.En(canos, () =>
            {
                void Cano(float x, float y)
                {
                    c.Cilindro(metal, new Vector3(x, y, (0.03f + punta) * 0.5f), r, punta - 0.03f, Eje.Z, 12);
                    if (boca == "trabuco") c.Revolucion(laton, new Vector3(x, y, punta - 0.04f), Eje.Z, 12, P(r + 0.003f, 0f), P(r + 0.006f, 0.04f), P(r + 0.028f, 0.10f), P(r + 0.020f, 0.102f), P(0.010f, 0.06f));
                    else c.Tubo(acero, new Vector3(x, y, punta - 0.006f), r + 0.003f, r - 0.008f, 0.016f, Eje.Z, 12);
                }
                if (sup) { Cano(0f, 0.128f); Cano(0f, 0.082f); c.Caja(metal, V(0.105f, punta * 0.5f + 0.02f), new Vector3(0.020f, 0.02f, punta - 0.08f), 0.002f); }
                else { Cano(-0.023f, 0.108f); Cano(0.023f, 0.108f); c.Caja(metal, V(0.126f, punta * 0.5f + 0.02f), new Vector3(0.018f, 0.012f, punta - 0.06f), 0.002f); }

                string guarda = f.Texto("guarda", "fina");
                float fg = Mathf.Min(punta - 0.04f, 0.32f);
                float w = sup ? 0.056f : 0.090f;
                if (guarda == "fina") c.Perfil(madera, new[] { P(0.078f, 0.045f), P(fg - 0.02f, 0.052f), P(fg, 0.085f), P(0.078f, 0.085f) }, w * 0.86f, 0f, 0.80f);
                else if (guarda == "castor") c.Perfil(madera, new[] { P(0.078f, 0.020f), P(0.12f, 0.005f), P(fg - 0.01f, 0.025f), P(fg + 0.02f, 0.095f), P(0.078f, 0.095f) }, w + 0.014f, 0f, 0.76f);
                else
                {
                    c.Perfil(madera, new[] { P(0.078f, 0.045f), P(fg, 0.055f), P(fg, 0.085f), P(0.078f, 0.085f) }, w * 0.86f, 0f, 0.80f);
                    c.Perfil(madera, new[] { P(0.150f, 0.055f), P(0.215f, 0.055f), P(0.195f, -0.075f), P(0.145f, -0.065f) }, 0.040f, 0f, 0.8f);
                }

                if (boca == "freno")
                {
                    float y = sup ? 0.105f : 0.108f;
                    var tam = sup ? new Vector3(0.054f, 0.10f, 0.07f) : new Vector3(0.10f, 0.052f, 0.07f);
                    c.Caja(acero, V(y, punta + 0.038f), tam, 0.012f);
                    c.Repetir(2, i => c.Caja(Mat.Negro, V(y, punta + 0.022f + i * 0.030f), new Vector3(tam.x + 0.004f, tam.y * 0.55f, 0.012f)));
                }

                string mira = f.Texto("mira", "perla");
                float ym = sup ? 0.150f : 0.132f;
                if (mira == "perla") c.Esfera(laton, V(ym + 0.004f, punta - 0.02f), 0.009f, 8, 4);
                else if (mira == "banda")
                {
                    c.Caja(acero, V(ym + 0.022f, punta * 0.5f), new Vector3(0.020f, 0.008f, punta - 0.02f), 0.002f);
                    c.Repetir(5, i => c.Caja(acero, V(ym + 0.008f, 0.04f + i * (punta - 0.08f) / 4f), new Vector3(0.010f, 0.026f, 0.014f)));
                    c.Esfera(Mat.LuzRoja, V(ym + 0.032f, punta - 0.02f), 0.008f, 8, 4);
                }
                else if (mira == "hierro")
                {
                    c.Perfil(metal, new[] { P(punta - 0.07f, ym - 0.012f), P(punta - 0.015f, ym - 0.012f), P(punta - 0.035f, ym + 0.045f), P(punta - 0.05f, ym + 0.045f) }, 0.012f);
                    c.Simetrico(s => c.Caja(metal, new Vector3(s * 0.016f, ym + 0.014f, 0.05f), new Vector3(0.012f, 0.040f, 0.020f), 0.002f));
                }
                else
                {
                    c.Revolucion(metal, V(ym + 0.052f, 0.08f), Eje.Z, 12, P(0.028f, -0.11f), P(0.028f, -0.07f), P(0.018f, -0.05f), P(0.018f, 0.08f), P(0.032f, 0.11f), P(0.032f, 0.14f));
                    c.Caja(acero, V(ym + 0.012f, 0.05f), new Vector3(0.020f, 0.046f, 0.030f), 0.003f);
                    c.Caja(acero, V(ym + 0.012f, 0.14f), new Vector3(0.020f, 0.046f, 0.030f), 0.003f);
                }

                if (f.Si("bayoneta"))
                {
                    c.Caja(metal, V(0.060f, punta - 0.06f), new Vector3(0.024f, 0.060f, 0.05f), 0.004f);
                    c.Perfil(acero, new[] { P(punta - 0.04f, 0.050f), P(punta + 0.20f, 0.040f), P(punta + 0.28f, 0.022f), P(punta + 0.18f, -0.005f), P(punta - 0.04f, 0.010f) }, 0.010f, 0f, 0.6f);
                }
            });

            string culata = f.Texto("culata", "completa");
            if (culata == "completa")
                c.Perfil(madera, new[] { P(-0.45f, -0.095f), P(-0.18f, 0.010f), P(-0.085f, 0.042f), P(-0.085f, 0.100f), P(-0.17f, 0.085f), P(-0.45f, 0.060f) }, 0.054f, 0f, 0.80f);
            else if (culata == "montecarlo")
                c.Perfil(madera, new[] { P(-0.45f, -0.085f), P(-0.25f, -0.020f), P(-0.19f, -0.070f), P(-0.135f, -0.055f), P(-0.10f, 0.042f), P(-0.085f, 0.100f), P(-0.19f, 0.078f), P(-0.23f, 0.125f), P(-0.45f, 0.110f) }, 0.056f, 0f, 0.80f);
            else if (culata == "pistola")
            {
                c.Perfil(madera, new[] { P(-0.085f, 0.100f), P(-0.085f, 0.042f), P(-0.135f, -0.105f), P(-0.205f, -0.090f), P(-0.175f, 0.040f), P(-0.135f, 0.095f) }, 0.048f, 0f, 0.82f);
                c.Cilindro(laton, V(-0.100f, -0.172f), 0.030f, 0.022f, Eje.Y, 10);
            }
            else
            {
                c.Perfil(madera, new[] { P(-0.25f, -0.065f), P(-0.12f, 0.020f), P(-0.085f, 0.042f), P(-0.085f, 0.100f), P(-0.16f, 0.085f), P(-0.25f, 0.050f) }, 0.052f, 0f, 0.80f);
                c.Cable(Mat.Cuero, 0.009f, 6, V(0.045f, -0.245f), V(-0.060f, -0.300f), V(-0.095f, -0.230f), V(-0.035f, -0.170f));
            }
            bool larga = culata == "completa" || culata == "montecarlo";
            if (larga) c.Caja(Mat.Negro, V(culata == "montecarlo" ? 0.012f : -0.018f, -0.458f), new Vector3(0.056f, culata == "montecarlo" ? 0.205f : 0.165f, 0.022f), 0.008f);

            if (f.Si("martillos"))
                c.Simetrico(s =>
                {
                    c.Caja(laton, new Vector3(s * 0.026f, yAlto + 0.025f, -0.058f), new Vector3(0.012f, 0.050f, 0.016f), 0.003f, new Vector3(-28f, 0f, 0f));
                    c.Caja(laton, new Vector3(s * 0.026f, yAlto + 0.050f, -0.080f), new Vector3(0.014f, 0.012f, 0.034f), 0.003f);
                });
            if (f.Si("portacartuchos"))
            {
                float z0 = larga ? -0.34f : culata == "recortada" ? -0.20f : -0.05f;
                float y0 = culata == "pistola" ? 0.072f : 0.030f;
                if (culata == "pistola") z0 = -0.035f;
                c.Caja(Mat.Cuero, V(y0, z0), new Vector3(sup && culata == "pistola" ? 0.070f : 0.090f, 0.050f, 0.13f), 0.008f);
                float xs = sup && culata == "pistola" ? 0.040f : 0.052f;
                c.Simetrico(s => c.Repetir(4, i => { float z = z0 - 0.046f + i * 0.031f; c.Cilindro(Mat.Rojo, new Vector3(s * xs, y0 + 0.014f, z), 0.012f, 0.064f, Eje.Y, 8); c.Cilindro(laton, new Vector3(s * xs, y0 - 0.024f, z), 0.0125f, 0.014f, Eje.Y, 8); }));
            }
            if (f.Si("correa") && larga)
                c.Cable(Mat.Cuero, 0.009f, 6, V(0.060f, Mathf.Min(punta - 0.08f, 0.30f)), V(-0.080f, 0.14f), V(-0.150f, -0.06f), V(-0.120f, -0.24f), V(-0.050f, -0.37f));
            c.Boca(V(sup ? 0.105f : 0.108f, punta + (boca == "trabuco" ? 0.065f : boca == "freno" ? 0.08f : 0.005f)));
        }
    }
}
