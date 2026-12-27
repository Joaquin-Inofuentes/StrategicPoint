using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Ametralladoras ligeras. E: culata(fija|esqueleto|tubular|corta), caja(cubo|tambor|saco|doble_tambor|disco|curvo),
    // canon(liso|perforado|aletas|camisa), bipode(punta|medio|plegado|no), asa(arco|te|no), mira(hierro|tubo|punto|aro),
    // boca(cono|freno|silenciador), frente_mango.
    [FamiliaMil("ametralladoras_ligeras", "pesadas")]
    public sealed class Familia_AmetralladorasLigeras : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.48f);
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro;
            // receptor, tapa de alimentacion y empunadura
            c.Caja(osc, new Vector3(0f, 0.095f, 0.03f), new Vector3(0.070f, 0.085f, 0.36f), 0.012f);
            c.Caja(cuerpo, new Vector3(0f, 0.150f, 0.06f), new Vector3(0.074f, 0.032f, 0.22f), 0.012f);
            c.Perfil(Mat.Negro, new[] { new Vector2(-0.095f, 0.060f), new Vector2(-0.040f, 0.060f), new Vector2(-0.085f, -0.070f), new Vector2(-0.140f, -0.060f) }, 0.045f, 0f, 0.82f);
            c.Cable(Mat.Metal, 0.006f, 6, new Vector3(0f, 0.058f, 0.035f), new Vector3(0f, 0.005f, 0.015f), new Vector3(0f, 0.005f, -0.065f));
            // culata
            string culata = f.Texto("culata", "fija");
            if (culata == "fija")
                c.Perfil(cuerpo, new[] { new Vector2(-0.15f, 0.135f), new Vector2(-0.46f, 0.130f), new Vector2(-0.47f, -0.035f), new Vector2(-0.40f, -0.035f), new Vector2(-0.26f, 0.055f), new Vector2(-0.15f, 0.058f) }, 0.055f, 0f, 0.82f);
            else if (culata == "esqueleto")
            {
                c.Barra(osc, new Vector3(0f, 0.125f, -0.15f), new Vector3(0f, 0.122f, -0.45f), 0.014f);
                c.Barra(osc, new Vector3(0f, 0.065f, -0.15f), new Vector3(0f, -0.035f, -0.45f), 0.013f);
                c.Caja(Mat.Goma, new Vector3(0f, 0.045f, -0.458f), new Vector3(0.052f, 0.20f, 0.03f), 0.009f);
                c.Caja(cuerpo, new Vector3(0f, 0.140f, -0.34f), new Vector3(0.045f, 0.028f, 0.12f), 0.009f);
            }
            else if (culata == "tubular")
            {
                c.Cilindro(osc, new Vector3(0f, 0.100f, -0.28f), 0.022f, 0.27f, Eje.Z, 10);
                c.Perfil(cuerpo, new[] { new Vector2(-0.33f, 0.135f), new Vector2(-0.45f, 0.135f), new Vector2(-0.455f, 0.005f), new Vector2(-0.41f, 0.010f), new Vector2(-0.33f, 0.075f) }, 0.052f, 0f, 0.82f);
            }
            else
            {
                c.Caja(cuerpo, new Vector3(0f, 0.095f, -0.175f), new Vector3(0.062f, 0.075f, 0.05f), 0.014f);
                c.Cilindro(Mat.Goma, new Vector3(0f, 0.095f, -0.215f), 0.040f, 0.04f, Eje.Z, 12);
            }
            // canon
            float z0 = 0.21f, z1 = z0 + canon;
            c.Cilindro(Mat.Metal, new Vector3(0f, 0.110f, (z0 + z1) * 0.5f), 0.018f, canon, Eje.Z, 10);
            c.Barra(osc, new Vector3(0f, 0.068f, z0 - 0.02f), new Vector3(0f, 0.068f, z0 + canon * 0.65f), 0.013f);
            c.Caja(osc, new Vector3(0f, 0.090f, z0 + canon * 0.65f), new Vector3(0.034f, 0.066f, 0.04f), 0.008f);
            string tipo = f.Texto("canon", "liso");
            if (tipo == "perforado")
            {
                c.Tubo(cuerpo, new Vector3(0f, 0.110f, z0 + canon * 0.32f), 0.044f, 0.032f, canon * 0.60f, Eje.Z, 10);
                c.Repetir(4, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.041f, 0.110f, z0 + canon * (0.10f + i * 0.14f)), new Vector3(0.006f, 0.026f, canon * 0.08f))));
            }
            else if (tipo == "aletas")
                c.Repetir(8, i => c.Cilindro(osc, new Vector3(0f, 0.110f, z0 + 0.025f + i * canon * 0.065f), 0.040f, canon * 0.030f, Eje.Z, 10));
            else if (tipo == "camisa")
            {
                c.Cilindro(cuerpo, new Vector3(0f, 0.110f, z0 + canon * 0.40f), 0.052f, canon * 0.78f, Eje.Z, 14);
                c.Simetrico(s => c.Cilindro(osc, new Vector3(0f, 0.110f, z0 + canon * (0.40f + s * 0.36f)), 0.057f, 0.03f, Eje.Z, 14));
            }
            else
                c.Perfil(cuerpo, new[] { new Vector2(z0, 0.110f), new Vector2(z0 + 0.20f, 0.100f), new Vector2(z0 + 0.19f, 0.052f), new Vector2(z0, 0.045f) }, 0.060f, 0f, 0.8f);
            // boca
            string boca = f.Texto("boca", "cono");
            float fin = z1;
            if (boca == "cono") { c.Cono(osc, new Vector3(0f, 0.110f, z1 + 0.04f), 0.020f, 0.040f, 0.09f, Eje.Z, 10); fin = z1 + 0.085f; }
            else if (boca == "freno")
            {
                c.Caja(osc, new Vector3(0f, 0.110f, z1 + 0.035f), new Vector3(0.062f, 0.044f, 0.08f), 0.01f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.031f, 0.110f, z1 + 0.035f), new Vector3(0.006f, 0.028f, 0.02f)));
                fin = z1 + 0.075f;
            }
            else { c.Cilindro(osc, new Vector3(0f, 0.110f, z1 + 0.11f), 0.037f, 0.23f, Eje.Z, 12); fin = z1 + 0.225f; }
            c.Boca(new Vector3(0f, 0.110f, fin));
            // alimentacion
            string caja = f.Texto("caja", "cubo");
            var cargador = c.NuevoGrupo("Cargador", new Vector3(0f, 0.05f, 0.08f));
            c.En(cargador, () =>
            {
                if (caja == "cubo")
                {
                    c.Caja(cuerpo, new Vector3(-0.012f, -0.040f, 0.085f), new Vector3(0.115f, 0.145f, 0.17f), 0.016f);
                    c.Caja(osc, new Vector3(-0.012f, 0.038f, 0.085f), new Vector3(0.122f, 0.018f, 0.178f), 0.005f);
                }
                else if (caja == "tambor")
                {
                    c.Cilindro(cuerpo, new Vector3(0f, -0.045f, 0.085f), 0.105f, 0.095f, Eje.X, 16);
                    c.Cilindro(osc, new Vector3(0f, -0.045f, 0.085f), 0.040f, 0.108f, Eje.X, 10);
                    c.Caja(osc, new Vector3(0f, 0.045f, 0.085f), new Vector3(0.05f, 0.04f, 0.07f), 0.008f);
                }
                else if (caja == "doble_tambor")
                {
                    c.Simetrico(s => c.Cilindro(cuerpo, new Vector3(s * 0.085f, -0.010f, 0.085f), 0.080f, 0.085f, Eje.Z, 14));
                    c.Simetrico(s => c.Cilindro(osc, new Vector3(s * 0.085f, -0.010f, 0.085f), 0.030f, 0.10f, Eje.Z, 8));
                    c.Caja(osc, new Vector3(0f, 0.035f, 0.085f), new Vector3(0.11f, 0.045f, 0.065f), 0.01f);
                }
                else if (caja == "saco")
                {
                    c.Casco(cuerpo, -0.01f, (-0.015f, 0.07f, -0.10f, 0.03f, 0.3f), (0.04f, 0.14f, -0.165f, 0.04f, 0.3f), (0.14f, 0.14f, -0.150f, 0.04f, 0.3f), (0.19f, 0.07f, -0.08f, 0.03f, 0.3f));
                    c.Cable(Mat.Laton, 0.014f, 6, new Vector3(-0.04f, 0.02f, 0.09f), new Vector3(-0.085f, 0.08f, 0.09f), new Vector3(-0.036f, 0.135f, 0.09f));
                }
                else if (caja == "disco")
                {
                    c.Cilindro(cuerpo, new Vector3(0f, 0.190f, 0.07f), 0.135f, 0.042f, Eje.Y, 18);
                    c.Cilindro(osc, new Vector3(0f, 0.215f, 0.07f), 0.045f, 0.022f, Eje.Y, 10);
                    c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Cilindro(osc, new Vector3(Mathf.Cos(g) * 0.09f, 0.214f, 0.07f + Mathf.Sin(g) * 0.09f), 0.012f, 0.012f, Eje.Y, 6); });
                }
                else
                {
                    c.Perfil(cuerpo, new[] { new Vector2(0.045f, 0.055f), new Vector2(0.135f, 0.055f), new Vector2(0.165f, -0.08f), new Vector2(0.235f, -0.20f), new Vector2(0.155f, -0.235f), new Vector2(0.080f, -0.10f) }, 0.045f, 0f, 0.8f);
                }
            });
            // bipode
            string bip = f.Texto("bipode", "punta");
            if (bip != "no")
            {
                float z = bip == "medio" ? z0 + 0.05f : z1 - 0.05f;
                c.Cilindro(osc, new Vector3(0f, 0.095f, z), 0.030f, 0.045f, Eje.Z, 10);
                c.Simetrico(s =>
                {
                    var pie = bip == "plegado" ? new Vector3(s * 0.045f, 0.050f, z - 0.30f) : new Vector3(s * 0.17f, -0.18f, z + 0.04f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.020f, 0.085f, z), pie, 0.012f);
                    if (bip != "plegado") c.Caja(Mat.Goma, pie, new Vector3(0.035f, 0.018f, 0.075f), 0.006f);
                });
            }
            string asa = f.Texto("asa", "no");
            if (asa == "arco")
                c.Cable(Mat.Negro, 0.011f, 6, new Vector3(0f, 0.12f, z0 + 0.03f), new Vector3(-0.03f, 0.235f, z0 + 0.02f), new Vector3(-0.03f, 0.235f, z0 + 0.13f), new Vector3(0f, 0.12f, z0 + 0.12f));
            else if (asa == "te")
            {
                c.Barra(Mat.Metal, new Vector3(0f, 0.075f, z0 + 0.11f), new Vector3(0f, -0.06f, z0 + 0.11f), 0.012f);
                c.Cilindro(Mat.Negro, new Vector3(0f, -0.035f, z0 + 0.11f), 0.026f, 0.10f, Eje.Y, 10);
            }
            string mira = f.Texto("mira", "hierro");
            float mz = caja == "disco" ? -0.11f : -0.05f;
            float my = caja == "disco" ? 0.245f : 0.215f;
            if (mira == "hierro")
            {
                c.Caja(osc, new Vector3(0f, 0.178f, -0.08f), new Vector3(0.04f, 0.035f, 0.025f), 0.005f);
                c.Caja(osc, new Vector3(0f, 0.158f, z1 - 0.03f), new Vector3(0.012f, 0.075f, 0.018f), 0.003f);
            }
            else if (mira == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(0f, my, mz + 0.03f), 0.034f, 0.025f, 0.19f, Eje.Z, 12);
                c.Caja(osc, new Vector3(0f, (my + 0.13f) * 0.5f, mz), new Vector3(0.022f, my - 0.13f - 0.04f, 0.05f), 0.004f);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, my, mz + 0.11f), 0.027f, 0.008f, Eje.Z, 12);
            }
            else if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, my - 0.035f, mz), new Vector3(0.050f, 0.035f, 0.08f), 0.008f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.024f, my + 0.015f, mz + 0.02f), new Vector3(0.008f, 0.07f, 0.018f)));
                c.Caja(Mat.Negro, new Vector3(0f, my + 0.052f, mz + 0.02f), new Vector3(0.056f, 0.01f, 0.018f));
                c.Esfera(Mat.LuzRoja, new Vector3(0f, my + 0.015f, mz + 0.02f), 0.008f, 8, 4);
            }
            else
            {
                float zA = z1 - 0.05f;
                c.Barra(osc, new Vector3(0f, 0.12f, zA), new Vector3(0f, 0.22f, zA), 0.008f);
                c.Anillo(osc, new Vector3(0f, 0.27f, zA), 0.058f, 0.011f, Eje.Z, 16, 5);
                c.Barra(osc, new Vector3(-0.055f, 0.27f, zA), new Vector3(0.055f, 0.27f, zA), 0.004f, 5);
                c.Caja(osc, new Vector3(0f, 0.19f, -0.08f), new Vector3(0.025f, 0.06f, 0.02f), 0.004f);
            }
        }
    }
}
