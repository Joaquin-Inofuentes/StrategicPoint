using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles de madera y metal. E: accion(cerrojo|palanca|semi), culata(recta|pistola|ojal|corta), guarda(entera|media|corta),
    // carga(interna|caja|curvo|peine|tambor|lateral), mira(hierro|alza|optica|diopter), bayoneta(no|cuchillo|pica), canon(corto|medio|largo), correa, funda_cuero.
    [FamiliaMil("fusiles_madera", "ligeras")]
    public sealed class Familia_FusilesMadera : IFamiliaDePieza
    {
        static Vector2 P(float z, float y) => new Vector2(z, y);
        static Vector3 V(float y, float z) => new Vector3(0f, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var madera = Mat.Acento; var metal = Mat.MetalOscuro; var acero = Mat.Acero;
            string accion = f.Texto("accion", "cerrojo"), culata = f.Texto("culata", "recta"), guarda = f.Texto("guarda", "media");
            string canon = f.Texto("canon", "medio");
            float punta = canon == "corto" ? 0.46f : canon == "medio" ? 0.62f : 0.80f;

            // culata y caja
            if (culata == "recta")
                c.Perfil(madera, new[] { P(-0.46f, -0.040f), P(-0.10f, 0.040f), P(0.10f, 0.040f), P(0.10f, 0.095f), P(-0.11f, 0.095f), P(-0.17f, 0.075f), P(-0.46f, 0.075f) }, 0.050f, 0f, 0.80f);
            else if (culata == "pistola")
            {
                c.Perfil(madera, new[] { P(-0.46f, -0.065f), P(-0.24f, 0.000f), P(-0.15f, 0.030f), P(-0.135f, -0.050f), P(-0.085f, -0.050f), P(-0.055f, 0.038f), P(0.10f, 0.040f), P(0.10f, 0.095f), P(-0.10f, 0.095f), P(-0.20f, 0.070f), P(-0.46f, 0.070f) }, 0.052f, 0f, 0.80f);
            }
            else if (culata == "ojal")
            {
                c.Perfil(madera, new[] { P(-0.46f, 0.045f), P(-0.20f, 0.055f), P(-0.08f, 0.095f), P(0.10f, 0.095f), P(0.10f, 0.040f), P(-0.08f, 0.040f), P(-0.10f, 0.055f), P(-0.18f, 0.090f), P(-0.30f, 0.105f), P(-0.46f, 0.100f) }, 0.050f, 0f, 0.82f);
                c.Perfil(madera, new[] { P(-0.46f, -0.075f), P(-0.40f, -0.075f), P(-0.08f, -0.020f), P(-0.06f, 0.045f), P(-0.11f, 0.045f), P(-0.13f, 0.010f), P(-0.40f, -0.020f), P(-0.40f, 0.050f), P(-0.46f, 0.050f) }, 0.046f, 0f, 0.82f);
            }
            else
                c.Perfil(madera, new[] { P(-0.27f, -0.050f), P(-0.21f, -0.055f), P(-0.07f, 0.040f), P(0.10f, 0.040f), P(0.10f, 0.095f), P(-0.11f, 0.095f), P(-0.27f, 0.050f) }, 0.048f, 0f, 0.80f);
            float zc = culata == "corta" ? -0.27f : -0.465f;
            c.Caja(culata == "corta" ? acero : metal, V(culata == "recta" ? 0.018f : culata == "corta" ? 0.000f : culata == "ojal" ? 0.012f : 0.003f, zc), new Vector3(0.050f, culata == "corta" ? 0.11f : culata == "ojal" ? 0.175f : 0.135f, 0.018f), 0.005f);

            // cajon de mecanismos y canon
            c.Caja(metal, V(0.108f, 0.00f), new Vector3(0.044f, 0.040f, 0.22f), 0.008f);
            c.Cilindro(metal, V(0.108f, (0.10f + punta) * 0.5f), 0.015f, punta - 0.10f, Eje.Z, 10);
            c.Tubo(acero, V(0.108f, punta - 0.01f), 0.020f, 0.008f, 0.03f, Eje.Z, 10);
            c.Boca(V(0.108f, punta + 0.01f));

            float fin = guarda == "entera" ? punta - 0.07f : guarda == "media" ? 0.38f : 0.23f;
            c.Perfil(madera, new[] { P(0.09f, 0.050f), P(fin, 0.075f), P(fin, 0.100f), P(0.09f, 0.100f) }, 0.050f, 0f, 0.80f);
            if (guarda != "corta") c.Caja(madera, V(0.125f, 0.10f + (fin - 0.12f) * 0.5f), new Vector3(0.036f, 0.020f, fin - 0.12f), 0.007f);
            c.Caja(acero, V(0.100f, fin - 0.012f), new Vector3(0.056f, 0.072f, 0.022f), 0.006f);
            if (guarda == "entera") c.Caja(acero, V(0.100f, fin * 0.55f), new Vector3(0.056f, 0.072f, 0.018f), 0.005f);
            if (guarda == "corta") c.Barra(metal, V(0.082f, 0.20f), V(0.082f, punta - 0.10f), 0.010f);

            // gatillo
            c.Cable(metal, 0.005f, 6, V(0.045f, 0.055f), V(-0.005f, 0.045f), V(-0.005f, -0.030f), V(0.040f, -0.065f));
            c.Barra(acero, V(0.042f, 0.010f), V(0.012f, 0.004f), 0.005f, 6);

            if (accion == "cerrojo")
            {
                var g = c.NuevoGrupo("Cerrojo", V(0.11f, -0.08f), Mov.Retroceso, Vector3.back, 0.06f);
                c.En(g, () =>
                {
                    c.Cilindro(acero, V(0.118f, -0.09f), 0.017f, 0.08f, Eje.Z, 10);
                    c.Barra(acero, V(0.115f, -0.085f), new Vector3(0.065f, 0.072f, -0.095f), 0.008f);
                    c.Esfera(acero, new Vector3(0.068f, 0.070f, -0.095f), 0.017f, 8, 5);
                });
            }
            else if (accion == "palanca")
            {
                var g = c.NuevoGrupo("Palanca", V(0.04f, 0.02f), Mov.Retroceso, Vector3.down, 0.04f);
                c.En(g, () => c.Cable(acero, 0.008f, 6, V(0.045f, 0.035f), V(-0.030f, 0.040f), V(-0.075f, -0.040f), V(-0.075f, -0.150f), V(-0.040f, -0.165f), V(-0.015f, -0.050f)));
                c.Caja(Mat.Laton, V(0.085f, -0.005f), new Vector3(0.052f, 0.075f, 0.17f), 0.012f);
                c.Caja(acero, V(0.148f, -0.095f), new Vector3(0.014f, 0.036f, 0.022f), 0.003f, new Vector3(-30f, 0f, 0f));
                c.Cilindro(metal, V(0.073f, (0.09f + punta - 0.08f) * 0.5f), 0.012f, punta - 0.17f, Eje.Z, 8);
            }
            else
            {
                var g = c.NuevoGrupo("Manija", V(0.11f, 0.02f), Mov.Retroceso, Vector3.back, 0.05f);
                c.En(g, () => { c.Barra(acero, new Vector3(0.022f, 0.108f, 0.04f), new Vector3(0.062f, 0.108f, 0.04f), 0.008f); c.Caja(acero, new Vector3(0.066f, 0.108f, 0.04f), new Vector3(0.014f, 0.022f, 0.022f), 0.004f); });
                c.Cilindro(metal, V(0.135f, 0.30f), 0.009f, 0.36f, Eje.Z, 8);
                c.Caja(metal, V(0.122f, 0.485f), new Vector3(0.030f, 0.046f, 0.030f), 0.004f);
            }

            string carga = f.Texto("carga", "interna");
            if (carga == "interna") c.Caja(metal, V(0.033f, 0.075f), new Vector3(0.034f, 0.020f, 0.09f), 0.004f);
            else if (carga == "caja") c.Perfil(metal, new[] { P(0.040f, 0.050f), P(0.125f, 0.050f), P(0.118f, -0.050f), P(0.048f, -0.040f) }, 0.036f, 0f, 0.85f);
            else if (carga == "curvo") c.Perfil(metal, new[] { P(0.045f, 0.050f), P(0.120f, 0.050f), P(0.145f, -0.050f), P(0.200f, -0.130f), P(0.135f, -0.160f), P(0.075f, -0.075f) }, 0.036f, 0f, 0.85f);
            else if (carga == "peine")
            {
                c.Caja(acero, V(0.140f, 0.02f), new Vector3(0.030f, 0.030f, 0.055f), 0.003f);
                c.Repetir(5, i => { c.Cilindro(Mat.Laton, V(0.175f, -0.003f + i * 0.012f), 0.0055f, 0.065f, Eje.Y, 6); c.Cono(acero, V(0.217f, -0.003f + i * 0.012f), 0.0055f, 0.001f, 0.02f, Eje.Y, 6); });
            }
            else if (carga == "tambor")
            {
                c.Cilindro(metal, V(-0.005f, 0.085f), 0.070f, 0.060f, Eje.X, 16);
                c.Cilindro(acero, V(-0.005f, 0.085f), 0.022f, 0.070f, Eje.X, 10);
            }
            else
            {
                c.Caja(metal, new Vector3(-0.085f, 0.108f, 0.04f), new Vector3(0.13f, 0.036f, 0.060f), 0.006f);
                c.Caja(acero, new Vector3(-0.155f, 0.108f, 0.04f), new Vector3(0.012f, 0.046f, 0.070f), 0.003f);
            }

            string mira = f.Texto("mira", "hierro");
            if (mira != "optica")
            {
                c.Caja(metal, V(0.135f, punta - 0.04f), new Vector3(0.008f, 0.030f, 0.016f), 0.001f);
                if (mira == "hierro") c.Caja(metal, V(0.133f, 0.14f), new Vector3(0.026f, 0.016f, 0.026f), 0.003f);
                else if (mira == "alza")
                {
                    c.Anillo(metal, V(0.142f, punta - 0.04f), 0.022f, 0.008f, Eje.Z, 12, 4);
                    c.Perfil(metal, new[] { P(0.10f, 0.125f), P(0.21f, 0.125f), P(0.20f, 0.140f), P(0.13f, 0.175f), P(0.115f, 0.172f) }, 0.028f);
                }
                else
                {
                    c.Caja(metal, V(0.138f, -0.085f), new Vector3(0.030f, 0.022f, 0.028f), 0.003f);
                    c.Anillo(metal, V(0.165f, -0.085f), 0.018f, 0.010f, Eje.Z, 12, 5);
                }
            }
            else
            {
                c.Revolucion(metal, V(0.180f, 0.03f), Eje.Z, 12, P(0.026f, -0.16f), P(0.026f, -0.12f), P(0.015f, -0.09f), P(0.015f, 0.14f), P(0.026f, 0.17f), P(0.026f, 0.21f));
                c.Cilindro(Mat.Vidrio, V(0.180f, 0.241f), 0.022f, 0.003f, Eje.Z, 12);
                c.Caja(acero, V(0.150f, -0.04f), new Vector3(0.018f, 0.040f, 0.020f), 0.003f);
                c.Caja(acero, V(0.150f, 0.11f), new Vector3(0.018f, 0.040f, 0.020f), 0.003f);
            }

            string bay = f.Texto("bayoneta", "no");
            if (bay == "cuchillo")
            {
                c.Caja(metal, V(0.075f, punta - 0.05f), new Vector3(0.022f, 0.060f, 0.05f), 0.004f);
                c.Perfil(acero, new[] { P(punta - 0.03f, 0.085f), P(punta + 0.23f, 0.078f), P(punta + 0.30f, 0.062f), P(punta + 0.22f, 0.040f), P(punta - 0.03f, 0.048f) }, 0.010f, 0f, 0.6f);
            }
            else if (bay == "pica")
            {
                c.Tubo(acero, V(0.108f, punta - 0.02f), 0.024f, 0.012f, 0.05f, Eje.Z, 10);
                c.Barra(acero, V(0.090f, punta - 0.01f), V(0.060f, punta + 0.03f), 0.009f);
                c.Revolucion(acero, V(0.060f, punta + 0.02f), Eje.Z, 4, P(0.014f, 0f), P(0.012f, 0.22f), P(0.001f, 0.34f));
            }
            if (f.Si("correa"))
            {
                float zf = Mathf.Min(fin - 0.02f, 0.45f);
                c.Cable(Mat.Cuero, 0.008f, 6, V(0.060f, zf), V(-0.070f, zf - 0.14f), V(-0.135f, 0.02f), V(-0.120f, -0.18f), V(-0.025f, culata == "corta" ? -0.24f : -0.36f));
            }
            if (f.Si("funda_cuero") && culata != "corta")
            {
                c.Caja(Mat.Cuero, V(0.040f, -0.33f), new Vector3(0.062f, 0.095f, 0.14f), 0.012f);
                c.Repetir(4, i => c.Cilindro(Mat.Laton, new Vector3(0.036f, 0.055f, -0.38f + i * 0.033f), 0.009f, 0.075f, Eje.Y, 6));
            }
        }
    }
}
