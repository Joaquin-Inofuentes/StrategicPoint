using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles pesados de calibre grande. E: culata(fija|hueca|alambre|regulable), guarda(madera|ventilada|riel|tubo), cargador(recto|curvo|tambor),
    // boca(freno|apagallamas|silenciador), mira(hierro|optica|compacta), bipode(no|plegado|abierto), asa, canon(corto|largo), lanzador.
    [FamiliaMil("fusiles_batalla", "ligeras")]
    public sealed class Familia_FusilesBatalla : IFamiliaDePieza
    {
        static Vector2 P(float z, float y) => new Vector2(z, y);
        static Vector3 V(float y, float z) => new Vector3(0f, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var pintura = Mat.Acento; var metal = Mat.MetalOscuro; var acero = Mat.Acero; var negro = Mat.Negro;
            // cajon robusto
            c.Perfil(metal, new[] { P(-0.13f, 0.055f), P(0.16f, 0.055f), P(0.16f, 0.140f), P(-0.10f, 0.140f), P(-0.13f, 0.120f) }, 0.062f, 0f, 0.88f);
            c.Perfil(pintura, new[] { P(-0.11f, 0.040f), P(0.14f, 0.040f), P(0.15f, 0.085f), P(-0.12f, 0.085f) }, 0.068f, 0f, 0.9f);
            c.Caja(acero, new Vector3(0.033f, 0.112f, 0.02f), new Vector3(0.006f, 0.026f, 0.09f), 0.002f);
            var cerrojo = c.NuevoGrupo("Manija", V(0.12f, 0.08f), Mov.Retroceso, Vector3.back, 0.06f);
            c.En(cerrojo, () => c.Caja(acero, new Vector3(0.046f, 0.112f, 0.085f), new Vector3(0.036f, 0.016f, 0.020f), 0.004f));
            // empunadura y gatillo
            c.Perfil(negro, new[] { P(-0.095f, 0.050f), P(-0.035f, 0.050f), P(-0.070f, -0.075f), P(-0.125f, -0.065f) }, 0.042f, 0f, 0.82f);
            c.Cable(metal, 0.006f, 6, V(0.045f, 0.035f), V(-0.010f, 0.025f), V(-0.012f, -0.035f), V(0.040f, -0.055f));
            c.Barra(acero, V(0.042f, -0.010f), V(0.010f, -0.016f), 0.005f, 6);

            string culata = f.Texto("culata", "fija");
            if (culata == "fija")
                c.Perfil(pintura, new[] { P(-0.45f, -0.045f), P(-0.13f, 0.050f), P(-0.13f, 0.125f), P(-0.45f, 0.110f) }, 0.052f, 0f, 0.82f);
            else if (culata == "hueca")
            {
                c.Perfil(pintura, new[] { P(-0.45f, 0.070f), P(-0.13f, 0.085f), P(-0.13f, 0.130f), P(-0.45f, 0.125f) }, 0.052f, 0f, 0.82f);
                c.Perfil(pintura, new[] { P(-0.45f, -0.050f), P(-0.40f, -0.050f), P(-0.13f, 0.055f), P(-0.13f, 0.090f), P(-0.45f, -0.010f) }, 0.046f, 0f, 0.82f);
                c.Caja(pintura, V(0.04f, -0.43f), new Vector3(0.048f, 0.13f, 0.040f), 0.01f);
            }
            else if (culata == "alambre")
            {
                c.Barra(acero, V(0.120f, -0.12f), V(0.110f, -0.44f), 0.011f);
                c.Barra(acero, V(0.065f, -0.12f), V(-0.030f, -0.44f), 0.011f);
                c.Barra(acero, V(0.115f, -0.44f), V(-0.035f, -0.44f), 0.012f);
            }
            else
            {
                c.Cilindro(metal, V(0.105f, -0.22f), 0.022f, 0.20f, Eje.Z, 10);
                c.Perfil(pintura, new[] { P(-0.45f, -0.010f), P(-0.37f, 0.000f), P(-0.25f, 0.080f), P(-0.25f, 0.130f), P(-0.45f, 0.130f) }, 0.056f, 0f, 0.82f);
                c.Caja(negro, V(0.150f, -0.35f), new Vector3(0.050f, 0.040f, 0.13f), 0.01f);
            }
            c.Caja(Mat.Negro, V(culata == "fija" ? 0.032f : culata == "regulable" ? 0.060f : 0.040f, -0.462f), new Vector3(0.056f, culata == "regulable" ? 0.16f : 0.17f, 0.028f), 0.008f);

            string canon = f.Texto("canon", "largo");
            float punta = canon == "corto" ? 0.52f : 0.70f;
            c.Cilindro(metal, V(0.105f, (0.16f + punta) * 0.5f), 0.018f, punta - 0.16f, Eje.Z, 10);

            string guarda = f.Texto("guarda", "madera");
            float fg = canon == "corto" ? 0.38f : 0.44f;
            float zg = (0.16f + fg) * 0.5f, lg = fg - 0.16f;
            if (guarda == "madera")
            {
                c.Perfil(Mat.Madera, new[] { P(0.16f, 0.045f), P(fg - 0.02f, 0.065f), P(fg, 0.090f), P(fg, 0.135f), P(0.16f, 0.140f) }, 0.066f, 0f, 0.80f);
                c.Caja(acero, V(0.102f, fg - 0.02f), new Vector3(0.072f, 0.080f, 0.016f), 0.004f);
            }
            else if (guarda == "ventilada")
            {
                c.Perfil(pintura, new[] { P(0.16f, 0.050f), P(fg, 0.060f), P(fg, 0.150f), P(0.16f, 0.150f) }, 0.070f, 0f, 0.82f);
                c.Simetrico(s => c.Repetir(4, i => c.Caja(negro, new Vector3(s * 0.035f, 0.110f, 0.19f + i * (lg - 0.06f) / 3f), new Vector3(0.004f, 0.050f, 0.022f))));
            }
            else if (guarda == "riel")
            {
                c.Caja(metal, V(0.105f, zg), new Vector3(0.058f, 0.072f, lg), 0.010f);
                c.Repetir(7, i =>
                {
                    float z = 0.175f + i * (lg - 0.03f) / 6f;
                    c.Caja(metal, V(0.149f, z), new Vector3(0.030f, 0.014f, 0.018f));
                    c.Caja(metal, V(0.060f, z), new Vector3(0.030f, 0.020f, 0.018f));
                });
                c.Cilindro(pintura, V(0.000f, fg - 0.07f), 0.022f, 0.10f, Eje.Y, 10);
            }
            else
            {
                c.Cilindro(pintura, V(0.105f, zg), 0.050f, lg, Eje.Z, 12);
                c.Repetir(3, i => c.Anillo(metal, V(0.105f, 0.19f + i * (lg - 0.06f) * 0.5f), 0.052f, 0.012f, Eje.Z, 12, 4));
            }

            string boca = f.Texto("boca", "freno");
            float y = 0.105f;
            if (boca == "freno")
            {
                c.Caja(acero, V(y, punta + 0.045f), new Vector3(0.080f, 0.050f, 0.09f), 0.012f);
                c.Repetir(3, i => c.Caja(negro, V(y, punta + 0.022f + i * 0.024f), new Vector3(0.083f, 0.026f, 0.011f)));
                c.Boca(V(y, punta + 0.09f));
            }
            else if (boca == "apagallamas")
            {
                c.Cilindro(acero, V(y, punta + 0.02f), 0.025f, 0.05f, Eje.Z, 10);
                c.Repetir(4, i => { float g = i * Mathf.PI * 0.5f + Mathf.PI * 0.25f; var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f) * 0.022f; c.Barra(acero, V(y, punta + 0.04f) + d * 0.8f, V(y, punta + 0.12f) + d * 0.8f, 0.007f, 6); });
                c.Tubo(acero, V(y, punta + 0.115f), 0.026f, 0.012f, 0.014f, Eje.Z, 10);
                c.Boca(V(y, punta + 0.12f));
            }
            else
            {
                c.Cilindro(negro, V(y, punta + 0.11f), 0.040f, 0.24f, Eje.Z, 14);
                c.Cilindro(acero, V(y, punta + 0.01f), 0.043f, 0.03f, Eje.Z, 14);
                c.Boca(V(y, punta + 0.23f));
            }

            string carg = f.Texto("cargador", "recto");
            var mag = c.NuevoGrupo("Cargador", V(0.04f, 0.07f));
            c.En(mag, () =>
            {
                if (carg == "recto") c.Perfil(metal, new[] { P(0.020f, 0.050f), P(0.125f, 0.050f), P(0.125f, -0.085f), P(0.025f, -0.075f) }, 0.044f, 0f, 0.86f);
                else if (carg == "curvo") c.Perfil(metal, new[] { P(0.025f, 0.050f), P(0.120f, 0.050f), P(0.145f, -0.060f), P(0.205f, -0.165f), P(0.125f, -0.200f), P(0.060f, -0.085f) }, 0.044f, 0f, 0.86f);
                else
                {
                    c.Caja(metal, V(0.020f, 0.07f), new Vector3(0.044f, 0.07f, 0.070f), 0.006f);
                    c.Cilindro(metal, V(-0.080f, 0.07f), 0.105f, 0.085f, Eje.Z, 18);
                    c.Cilindro(pintura, V(-0.080f, 0.07f), 0.070f, 0.095f, Eje.Z, 14);
                    c.Cilindro(acero, V(-0.080f, 0.07f), 0.022f, 0.105f, Eje.Z, 10);
                }
            });

            string mira = f.Texto("mira", "hierro");
            bool asa = f.Si("asa");
            if (mira == "hierro")
            {
                c.Caja(metal, V(0.162f, -0.07f), new Vector3(0.036f, 0.046f, 0.030f), 0.006f);
                c.Barra(metal, V(0.105f, punta - 0.05f), V(0.180f, punta - 0.05f), 0.007f, 6);
                c.Anillo(metal, V(0.185f, punta - 0.05f), 0.017f, 0.008f, Eje.Z, 10, 4);
            }
            else if (mira == "optica")
            {
                c.Revolucion(negro, V(0.215f, 0.01f), Eje.Z, 14, P(0.034f, -0.16f), P(0.034f, -0.11f), P(0.020f, -0.08f), P(0.020f, 0.11f), P(0.042f, 0.16f), P(0.042f, 0.22f));
                c.Cilindro(Mat.Vidrio, V(0.215f, 0.231f), 0.035f, 0.004f, Eje.Z, 14);
                c.Caja(acero, V(0.165f, -0.05f), new Vector3(0.026f, 0.055f, 0.026f), 0.004f);
                c.Caja(acero, V(0.165f, 0.09f), new Vector3(0.026f, 0.055f, 0.026f), 0.004f);
                c.Cilindro(metal, V(0.242f, 0.02f), 0.013f, 0.030f, Eje.Y, 8);
            }
            else
            {
                c.Caja(negro, V(0.160f, 0.02f), new Vector3(0.040f, 0.040f, 0.10f), 0.006f);
                c.Perfil(negro, new[] { P(-0.07f, 0.175f), P(0.11f, 0.175f), P(0.11f, 0.245f), P(0.02f, 0.245f), P(-0.07f, 0.220f) }, 0.050f, 0f, 0.82f);
                c.Cilindro(Mat.LuzRoja, V(0.212f, -0.070f), 0.016f, 0.004f, Eje.Z, 10);
                c.Caja(acero, V(0.248f, 0.04f), new Vector3(0.012f, 0.008f, 0.08f), 0.002f);
            }
            if (asa)
            {
                c.Cable(metal, 0.011f, 8, V(0.145f, 0.17f), new Vector3(-0.075f, 0.215f, 0.19f), new Vector3(-0.075f, 0.215f, 0.33f), V(0.140f, 0.35f));
                c.Cilindro(Mat.Negro, new Vector3(-0.075f, 0.215f, 0.26f), 0.018f, 0.10f, Eje.Z, 8);
            }

            string bi = f.Texto("bipode", "no");
            if (bi != "no")
            {
                float z = punta - 0.09f;
                c.Cilindro(acero, V(0.105f, z), 0.030f, 0.04f, Eje.Z, 10);
                c.Simetrico(s =>
                {
                    var pie = bi == "abierto" ? new Vector3(s * 0.14f, -0.150f, z + 0.05f) : new Vector3(s * 0.035f, 0.060f, z - 0.30f);
                    c.Barra(acero, new Vector3(s * 0.020f, 0.085f, z), pie, 0.010f, 6);
                    c.Caja(Mat.Negro, pie, new Vector3(0.030f, 0.018f, 0.045f), 0.004f);
                });
            }
            if (f.Si("lanzador"))
            {
                c.Tubo(metal, V(-0.005f, 0.30f), 0.044f, 0.033f, 0.22f, Eje.Z, 14);
                c.Caja(metal, V(0.040f, 0.23f), new Vector3(0.034f, 0.030f, 0.08f), 0.005f);
                c.Cilindro(Mat.Laton, V(-0.005f, 0.385f), 0.032f, 0.03f, Eje.Z, 12);
                c.Perfil(negro, new[] { P(0.180f, -0.005f), P(0.215f, -0.005f), P(0.19f, -0.085f), P(0.160f, -0.080f) }, 0.030f, 0f, 0.8f);
            }
        }
    }
}
