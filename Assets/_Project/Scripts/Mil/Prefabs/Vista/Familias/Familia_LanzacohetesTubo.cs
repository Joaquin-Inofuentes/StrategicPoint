using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzacohetes de un tubo. E: tubo(liso|zunchado|telescopico|cuadrado|madera), trasera(recta|campana|venturi|tapa),
    // ojiva(no|bulbo|cono|aguja|aletas), mira(caja|tubo|escalera|aro), agarre(uno|dos|caja), apoyo(no|hombrera|bipode|culata), escudo.
    [FamiliaMil("lanzacohetes_tubo", "pesadas")]
    public sealed class Familia_LanzacohetesTubo : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float largo = f.Num("largo", 1.0f), r = f.Num("calibre", 0.065f);
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro;
            float z0 = -largo * 0.45f, z1 = z0 + largo;
            string tubo = f.Texto("tubo", "liso");
            if (tubo == "liso")
            {
                c.Tubo(cuerpo, new Vector3(0f, 0f, (z0 + z1) * 0.5f), r, r * 0.8f, largo, Eje.Z, 16);
                c.Tubo(osc, new Vector3(0f, 0f, z1 - 0.025f), r + 0.010f, r * 0.8f, 0.05f, Eje.Z, 16);
            }
            else if (tubo == "zunchado")
            {
                c.Tubo(cuerpo, new Vector3(0f, 0f, (z0 + z1) * 0.5f), r, r * 0.8f, largo, Eje.Z, 14);
                c.Repetir(4, i => c.Tubo(osc, new Vector3(0f, 0f, z0 + 0.03f + i * (largo - 0.06f) / 3f), r + 0.022f, r * 0.9f, 0.055f, Eje.Z, 14));
                c.Simetrico(s => c.Barra(osc, new Vector3(s * (r + 0.014f), 0f, z0 + 0.03f), new Vector3(s * (r + 0.014f), 0f, z1 - 0.03f), 0.008f, 6));
            }
            else if (tubo == "telescopico")
            {
                c.Tubo(cuerpo, new Vector3(0f, 0f, z0 + largo * 0.30f), r + 0.012f, r * 0.8f, largo * 0.60f, Eje.Z, 14);
                c.Tubo(osc, new Vector3(0f, 0f, z0 + largo * 0.78f), r - 0.012f, r * 0.62f, largo * 0.44f, Eje.Z, 14);
                c.Tubo(Mat.Negro, new Vector3(0f, 0f, z0 + largo * 0.60f), r + 0.022f, r - 0.012f, 0.05f, Eje.Z, 14);
                c.Tubo(Mat.Amarillo, new Vector3(0f, 0f, z0 + largo * 0.12f), r + 0.015f, r, 0.035f, Eje.Z, 14);
            }
            else if (tubo == "cuadrado")
            {
                c.Caja(cuerpo, new Vector3(0f, 0f, (z0 + z1) * 0.5f), new Vector3(r * 2.1f, r * 2.1f, largo), r * 0.35f);
                c.Simetrico(s => c.Caja(osc, new Vector3(0f, 0f, (z0 + z1) * 0.5f + s * (largo * 0.5f - 0.04f)), new Vector3(r * 2.35f, r * 2.35f, 0.07f), r * 0.3f));
                c.Cilindro(Mat.Negro, new Vector3(0f, 0f, z1 + 0.006f), r * 0.82f, 0.012f, Eje.Z, 14);
            }
            else
            {
                c.Tubo(osc, new Vector3(0f, 0f, (z0 + z1) * 0.5f), r * 0.82f, r * 0.62f, largo, Eje.Z, 12);
                c.Cilindro(Mat.Madera, new Vector3(0f, 0f, z0 + largo * 0.45f), r + 0.012f, largo * 0.45f, Eje.Z, 12);
                c.Repetir(3, i => c.Tubo(Mat.Laton, new Vector3(0f, 0f, z0 + largo * (0.23f + i * 0.22f)), r + 0.020f, r * 0.8f, 0.028f, Eje.Z, 12));
            }
            string tra = f.Texto("trasera", "recta");
            float atras = z0;
            if (tra == "campana")
            {
                c.Revolucion(osc, new Vector3(0f, 0f, z0), Eje.Z, 16, new Vector2(r * 0.8f, 0.02f), new Vector2(r + 0.006f, 0.02f), new Vector2(r * 1.75f, -0.16f), new Vector2(r * 1.55f, -0.16f), new Vector2(r * 0.8f, 0.02f));
                atras = z0 - 0.16f;
            }
            else if (tra == "venturi")
            {
                c.Revolucion(osc, new Vector3(0f, 0f, z0), Eje.Z, 14, new Vector2(r * 0.8f, 0.02f), new Vector2(r + 0.008f, 0.02f), new Vector2(r * 0.65f, -0.07f), new Vector2(r * 1.5f, -0.22f), new Vector2(r * 1.3f, -0.22f), new Vector2(r * 0.45f, -0.07f), new Vector2(r * 0.8f, 0.02f));
                atras = z0 - 0.22f;
            }
            else if (tra == "tapa")
            {
                c.Cilindro(Mat.Goma, new Vector3(0f, 0f, z0 - 0.03f), r + 0.040f, 0.08f, Eje.Z, 10);
                atras = z0 - 0.07f;
            }
            // cabeza del cohete
            string ojiva = f.Texto("ojiva", "no");
            float punta = z1;
            if (ojiva == "bulbo")
            {
                c.Revolucion(Mat.Oliva, new Vector3(0f, 0f, z1), Eje.Z, 14, new Vector2(r * 0.6f, -0.02f), new Vector2(r * 0.7f, 0.07f), new Vector2(r * 1.65f, 0.16f), new Vector2(r * 1.65f, 0.21f), new Vector2(r * 0.35f, 0.40f), new Vector2(0f, 0.42f));
                c.Tubo(Mat.Amarillo, new Vector3(0f, 0f, z1 + 0.185f), r * 1.70f, r * 1.4f, 0.025f, Eje.Z, 14);
                punta = z1 + 0.42f;
            }
            else if (ojiva == "cono")
            {
                c.Revolucion(Mat.Rojo, new Vector3(0f, 0f, z1), Eje.Z, 14, new Vector2(r * 0.78f, -0.02f), new Vector2(r * 0.95f, 0.05f), new Vector2(0f, 0.20f));
                punta = z1 + 0.20f;
            }
            else if (ojiva == "aguja")
            {
                c.Revolucion(Mat.Acero, new Vector3(0f, 0f, z1), Eje.Z, 12, new Vector2(r * 0.78f, -0.02f), new Vector2(r * 0.6f, 0.07f), new Vector2(r * 0.18f, 0.11f), new Vector2(r * 0.18f, 0.27f), new Vector2(r * 0.42f, 0.29f), new Vector2(0f, 0.34f));
                punta = z1 + 0.34f;
            }
            else if (ojiva == "aletas")
            {
                c.Revolucion(Mat.Acero, new Vector3(0f, 0f, z1), Eje.Z, 12, new Vector2(r * 0.7f, -0.02f), new Vector2(r * 0.7f, 0.20f), new Vector2(0f, 0.30f));
                c.Repetir(4, i =>
                {
                    float g = i * 90f + 45f; var q = Quaternion.Euler(0f, 0f, g);
                    c.Caja(Mat.Rojo, new Vector3(0f, 0f, z1 + 0.08f) + q * new Vector3(0f, r * 1.15f, 0f), new Vector3(0.012f, r * 1.2f, 0.09f), 0.003f, new Vector3(0f, 0f, g));
                });
                punta = z1 + 0.30f;
            }
            c.Boca(new Vector3(0f, 0f, punta));
            float abajo = tubo == "cuadrado" ? r * 1.05f : r;
            // empunaduras
            void Puno(float z, bool gatillo)
            {
                c.Perfil(Mat.Negro, new[] { new Vector2(z - 0.028f, -abajo + 0.012f), new Vector2(z + 0.028f, -abajo + 0.012f), new Vector2(z + 0.002f, -abajo - 0.135f), new Vector2(z - 0.050f, -abajo - 0.125f) }, 0.038f, 0f, 0.82f);
                if (gatillo) c.Cable(osc, 0.006f, 6, new Vector3(0f, -abajo, z + 0.090f), new Vector3(0f, -abajo - 0.055f, z + 0.070f), new Vector3(0f, -abajo - 0.055f, z));
            }
            string agarre = f.Texto("agarre", "uno");
            Puno(0f, true);
            if (agarre == "dos") Puno(0.22f, false);
            else if (agarre == "caja")
            {
                c.Caja(osc, new Vector3(0f, -abajo - 0.035f, 0.06f), new Vector3(0.075f, 0.085f, 0.22f), 0.016f);
                c.Cilindro(Mat.LuzVerde, new Vector3(-0.038f, -abajo - 0.03f, 0.04f), 0.012f, 0.008f, Eje.X, 8);
            }
            string apoyo = f.Texto("apoyo", "no");
            if (apoyo == "hombrera")
                c.Perfil(Mat.Goma, new[] { new Vector2(-0.26f, -abajo + 0.01f), new Vector2(-0.09f, -abajo + 0.01f), new Vector2(-0.11f, -abajo - 0.045f), new Vector2(-0.17f, -abajo - 0.02f), new Vector2(-0.24f, -abajo - 0.075f), new Vector2(-0.28f, -abajo - 0.055f) }, r * 1.6f, 0f, 0.85f);
            else if (apoyo == "bipode")
                c.Simetrico(s =>
                {
                    var pie = new Vector3(s * 0.15f, -abajo - 0.24f, z1 - 0.12f);
                    c.Barra(osc, new Vector3(s * r * 0.5f, -abajo * 0.7f, z1 - 0.16f), pie, 0.012f);
                    c.Caja(Mat.Goma, pie, new Vector3(0.03f, 0.018f, 0.07f), 0.005f);
                });
            else if (apoyo == "culata")
            {
                c.Barra(osc, new Vector3(0f, -abajo, -0.10f), new Vector3(0f, -abajo - 0.12f, -0.30f), 0.016f);
                c.Barra(osc, new Vector3(0f, -abajo, -0.30f), new Vector3(0f, -abajo - 0.12f, -0.30f), 0.014f);
                c.Caja(Mat.Goma, new Vector3(0f, -abajo - 0.075f, -0.32f), new Vector3(0.055f, 0.13f, 0.035f), 0.01f);
            }
            string mira = f.Texto("mira", "caja");
            float arriba = abajo;
            if (mira == "caja")
            {
                c.Caja(osc, new Vector3(-r - 0.038f, r * 0.6f, 0.05f), new Vector3(0.07f, 0.10f, 0.15f), 0.016f);
                c.Cilindro(Mat.Vidrio, new Vector3(-r - 0.038f, r * 0.6f, 0.128f), 0.026f, 0.012f, Eje.Z, 10);
                c.Cilindro(Mat.Goma, new Vector3(-r - 0.038f, r * 0.6f, -0.045f), 0.022f, 0.05f, Eje.Z, 10);
            }
            else if (mira == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(0f, arriba + 0.075f, 0.05f), 0.034f, 0.025f, 0.24f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(osc, new Vector3(0f, arriba + 0.025f, 0.05f + s * 0.07f), new Vector3(0.022f, 0.05f, 0.025f), 0.004f));
            }
            else if (mira == "escalera")
            {
                c.Simetrico(s => c.Barra(osc, new Vector3(s * 0.025f, arriba - 0.005f, 0.10f), new Vector3(s * 0.025f, arriba + 0.16f, 0.10f), 0.007f, 6));
                c.Repetir(4, i => c.Barra(osc, new Vector3(-0.025f, arriba + 0.04f + i * 0.038f, 0.10f), new Vector3(0.025f, arriba + 0.04f + i * 0.038f, 0.10f), 0.005f, 5));
                c.Caja(osc, new Vector3(0f, arriba + 0.025f, -0.12f), new Vector3(0.012f, 0.055f, 0.012f), 0.002f);
            }
            else
            {
                c.Barra(osc, new Vector3(0f, arriba - 0.005f, z1 - 0.18f), new Vector3(0f, arriba + 0.05f, z1 - 0.18f), 0.008f);
                c.Anillo(osc, new Vector3(0f, arriba + 0.095f, z1 - 0.18f), 0.048f, 0.012f, Eje.Z, 14, 5);
                c.Caja(osc, new Vector3(0f, arriba + 0.040f, -0.08f), new Vector3(0.012f, 0.09f, 0.014f), 0.002f);
            }
            if (f.Si("escudo"))
            {
                c.Frente(osc, new[] { new Vector2(-0.19f, -0.13f), new Vector2(0.19f, -0.13f), new Vector2(0.21f, 0.12f), new Vector2(0.11f, 0.22f), new Vector2(-0.11f, 0.22f), new Vector2(-0.21f, 0.12f) }, 0.024f, 0.20f);
                c.Cilindro(Mat.Vidrio, new Vector3(-0.12f, 0.11f, 0.214f), 0.035f, 0.01f, Eje.Z, 10);
            }
        }
    }
}
