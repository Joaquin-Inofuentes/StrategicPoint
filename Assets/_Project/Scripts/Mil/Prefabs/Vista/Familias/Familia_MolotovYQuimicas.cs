using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Botellas incendiarias y botes quimicos. E: envase(vino|cuadrada|matraz|anfora|lata|aerosol|damajuana|viales|garrafa), mecha(trapo|cuerda|encendedor|corcho|ninguna), extras.
    [FamiliaMil("molotov_y_quimicas", "arrojadizas")]
    public sealed class Familia_MolotovYQuimicas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string envase = f.Texto("envase", "vino");
            var v = Vector3.zero;
            float boca = 0.3f;
            if (envase == "vino")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0.030f, 0f), new Vector2(0.040f, 0.010f), new Vector2(0.040f, 0.165f), new Vector2(0.033f, 0.195f), new Vector2(0.015f, 0.225f), new Vector2(0.014f, 0.290f));
                c.Cilindro(Mat.Blanco, new Vector3(0f, 0.09f, 0f), 0.0415f, 0.07f, Eje.Y, 14);
                c.Cilindro(Mat.Rojo, new Vector3(0f, 0.09f, 0f), 0.0425f, 0.018f, Eje.Y, 14);
                c.Anillo(Mat.Acento, new Vector3(0f, 0.29f, 0f), 0.016f, 0.008f, Eje.Y, 10);
                boca = 0.292f;
            }
            else if (envase == "cuadrada")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.085f, 0f), new Vector3(0.115f, 0.17f, 0.065f), 0.018f);
                c.Cono(Mat.Acento, new Vector3(0f, 0.185f, 0f), 0.040f, 0.018f, 0.032f, Eje.Y, 10);
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.215f, 0f), 0.018f, 0.036f, Eje.Y, 10);
                c.Caja(Mat.Negro, new Vector3(0f, 0.08f, 0.034f), new Vector3(0.085f, 0.08f, 0.006f), 0.001f);
                c.Caja(Mat.Laton, new Vector3(0f, 0.08f, 0.038f), new Vector3(0.06f, 0.022f, 0.004f));
                c.Anillo(Mat.Laton, new Vector3(0f, 0.232f, 0f), 0.019f, 0.008f, Eje.Y, 10);
                boca = 0.232f;
            }
            else if (envase == "matraz")
            {
                c.Revolucion(Mat.Vidrio, v, Eje.Y, 16, new Vector2(0.070f, 0f), new Vector2(0.078f, 0.012f), new Vector2(0.020f, 0.135f), new Vector2(0.019f, 0.185f), new Vector2(0.028f, 0.192f), new Vector2(0.028f, 0.200f));
                c.Revolucion(Mat.Acento, v, Eje.Y, 16, new Vector2(0.076f, 0.004f), new Vector2(0.081f, 0.016f), new Vector2(0.050f, 0.078f));
                c.Repetir(5, i => { float g = i * 1.3f; c.Esfera(Mat.Acento, new Vector3(Mathf.Sin(g) * (0.052f - i * 0.006f), 0.085f + i * 0.016f, Mathf.Cos(g) * (0.052f - i * 0.006f)), 0.011f, 8, 4); });
                boca = 0.198f;
            }
            else if (envase == "anfora")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0.040f, 0f), new Vector2(0.075f, 0.040f), new Vector2(0.082f, 0.080f), new Vector2(0.062f, 0.135f), new Vector2(0.030f, 0.160f), new Vector2(0.028f, 0.185f), new Vector2(0.040f, 0.200f));
                c.Simetrico(s => c.Cable(Mat.Acento, 0.011f, 8, new Vector3(s * 0.028f, 0.182f, 0f), new Vector3(s * 0.075f, 0.172f, 0f), new Vector3(s * 0.082f, 0.135f, 0f), new Vector3(s * 0.064f, 0.11f, 0f)));
                c.Anillo(Mat.MaderaOscura, new Vector3(0f, 0.085f, 0f), 0.081f, 0.012f, Eje.Y, 16);
                boca = 0.198f;
            }
            else if (envase == "lata")
            {
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.06f, 0f), 0.055f, 0.12f, Eje.Y, 16);
                c.Repetir(3, i => c.Anillo(Mat.Metal, new Vector3(0f, 0.008f + i * 0.052f, 0f), 0.055f, 0.009f, Eje.Y, 16));
                c.Cable(Mat.Metal, 0.004f, 6, new Vector3(-0.056f, 0.095f, 0f), new Vector3(-0.05f, 0.155f, 0f), new Vector3(0f, 0.178f, 0f), new Vector3(0.05f, 0.155f, 0f), new Vector3(0.056f, 0.095f, 0f));
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.06f, 0.055f), new Vector3(0.042f, 0.042f, 0.006f), 0f, new Vector3(0f, 0f, 45f));
                boca = 0.12f;
            }
            else if (envase == "aerosol")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0.033f, 0f), new Vector2(0.033f, 0.20f), new Vector2(0.022f, 0.218f), new Vector2(0.010f, 0.222f));
                c.Cilindro(Mat.Amarillo, new Vector3(0f, 0.12f, 0f), 0.0345f, 0.05f, Eje.Y, 14);
                c.Cilindro(Mat.Blanco, new Vector3(0f, 0.232f, 0f), 0.009f, 0.022f, Eje.Y, 8);
                // empunadura de pistola y encendedor delante de la boquilla
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.17f, 0f), 0.035f, 0.014f, Eje.Y, 14);
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.03f, 0.175f), new Vector2(-0.075f, 0.17f), new Vector2(-0.095f, 0.07f), new Vector2(-0.065f, 0.065f), new Vector2(-0.05f, 0.14f), new Vector2(-0.03f, 0.15f) }, 0.022f, 0f, 0.8f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.17f, 0.03f), new Vector3(0f, 0.20f, 0.085f), 0.006f, 8);
                c.Caja(Mat.Rojo, new Vector3(0f, 0.208f, 0.09f), new Vector3(0.022f, 0.04f, 0.018f), 0.005f);
                c.Cono(Mat.LuzAmbar, new Vector3(0f, 0.248f, 0.09f), 0.012f, 0f, 0.04f, Eje.Y, 8);
                c.Cono(Mat.LuzAmbar, new Vector3(0f, 0.236f, 0.055f), 0.010f, 0.026f, 0.08f, Eje.Z, 8);
                boca = 0.24f;
            }
            else if (envase == "damajuana")
            {
                c.Revolucion(Mat.Vidrio, v, Eje.Y, 16, new Vector2(0.07f, 0f), new Vector2(0.115f, 0.05f), new Vector2(0.118f, 0.11f), new Vector2(0.085f, 0.175f), new Vector2(0.03f, 0.20f), new Vector2(0.028f, 0.25f));
                c.Revolucion(Mat.Acento, v, Eje.Y, 16, new Vector2(0.076f, 0f), new Vector2(0.121f, 0.05f), new Vector2(0.123f, 0.095f));
                c.Repetir(3, i => c.Anillo(Mat.Cuero, new Vector3(0f, 0.025f + i * 0.036f, 0f), i == 0 ? 0.099f : 0.123f, 0.012f, Eje.Y, 16));
                c.Repetir(12, i => { float g = i * Mathf.PI / 6f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.Cuero, d * 0.078f + Vector3.up * 0.004f, d * 0.124f + Vector3.up * 0.098f, 0.005f, 5); });
                c.Anillo(Mat.Cuero, new Vector3(0f, 0.248f, 0f), 0.030f, 0.012f, Eje.Y, 12);
                boca = 0.25f;
            }
            else if (envase == "viales")
            {
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.012f, 0f), new Vector3(0.20f, 0.024f, 0.07f), 0.006f);
                c.Caja(Mat.Madera, new Vector3(0f, 0.09f, 0f), new Vector3(0.20f, 0.014f, 0.06f), 0.004f);
                c.Simetrico(s => c.Caja(Mat.Madera, new Vector3(s * 0.095f, 0.055f, 0f), new Vector3(0.012f, 0.09f, 0.05f), 0.003f));
                c.Repetir(3, i =>
                {
                    float x = (i - 1) * 0.055f, alto = i == 1 ? 0.19f : 0.155f;
                    c.Cilindro(Mat.Vidrio, new Vector3(x, alto * 0.5f + 0.02f, 0f), 0.019f, alto, Eje.Y, 10);
                    c.Cilindro(i == 0 ? Mat.LuzAmbar : i == 1 ? Mat.Acento : Mat.LuzCian, new Vector3(x, 0.058f, 0f), 0.021f, 0.062f, Eje.Y, 10);
                    c.Cilindro(Mat.Negro, new Vector3(x, alto + 0.032f, 0f), 0.022f, 0.026f, Eje.Y, 10);
                });
                boca = 0.235f;
            }
            else // garrafa: bidon plano con asa y pico inclinado
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.09f, 0f), new Vector3(0.07f, 0.18f, 0.14f), 0.018f);
                c.Simetrico(s => { c.Caja(Mat.MetalOscuro, new Vector3(s * 0.036f, 0.09f, 0f), new Vector3(0.006f, 0.17f, 0.016f), 0f, new Vector3(40f, 0f, 0f)); c.Caja(Mat.MetalOscuro, new Vector3(s * 0.036f, 0.09f, 0f), new Vector3(0.006f, 0.17f, 0.016f), 0f, new Vector3(-40f, 0f, 0f)); });
                c.Cable(Mat.Acento, 0.010f, 8, new Vector3(0f, 0.175f, -0.055f), new Vector3(0f, 0.22f, -0.045f), new Vector3(0f, 0.22f, 0.015f), new Vector3(0f, 0.175f, 0.025f));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.17f, 0.05f), new Vector3(0f, 0.225f, 0.085f), 0.015f, 10);
                boca = 0.228f;
            }

            float bz = envase == "garrafa" ? 0.087f : 0f;
            string mecha = f.Texto("mecha", "trapo");
            void Llama(Vector3 p, float t)
            {
                c.Revolucion(Mat.LuzAmbar, p, Eje.Y, 8, new Vector2(0.008f * t, 0f), new Vector2(0.022f * t, 0.025f * t), new Vector2(0.012f * t, 0.055f * t), new Vector2(0f, 0.085f * t));
                c.Revolucion(Mat.LuzRoja, p + new Vector3(0.016f * t, 0f, 0f), Eje.Y, 6, new Vector2(0.008f * t, 0f), new Vector2(0.012f * t, 0.02f * t), new Vector2(0f, 0.055f * t));
            }
            if (mecha == "trapo")
            {
                c.Cable(Mat.Tela, 0.015f, 8, new Vector3(0f, boca - 0.015f, bz), new Vector3(0.006f, boca + 0.025f, bz), new Vector3(0.045f, boca + 0.03f, bz), new Vector3(0.062f, boca - 0.035f, bz));
                Llama(new Vector3(0.006f, boca + 0.035f, bz), 1.1f);
            }
            else if (mecha == "cuerda")
            {
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, boca + 0.01f, bz), 0.028f, 0.022f, Eje.Y, 10);
                c.Cable(Mat.Cuero, 0.006f, 6, new Vector3(0f, boca + 0.02f, bz), new Vector3(-0.02f, boca + 0.06f, bz), new Vector3(-0.06f, boca + 0.055f, bz), new Vector3(-0.075f, boca + 0.085f, bz));
                Llama(new Vector3(-0.075f, boca + 0.085f, bz), 0.7f);
            }
            else if (mecha == "corcho")
            {
                if (envase != "viales") c.Cono(Mat.Madera, new Vector3(0f, boca + 0.014f, bz), 0.022f, 0.028f, 0.032f, Eje.Y, 10);
                c.Repetir(3, i => c.Esfera(Mat.Acento, new Vector3((i - 1) * 0.022f, boca + 0.055f + i * 0.022f, bz), 0.012f + i * 0.004f, 8, 4));
            }
            if (f.Si("cinta"))
            {
                float y = 0.05f;
                c.Anillo(Mat.Negro, new Vector3(0f, y, 0f), 0.058f, 0.016f, Eje.Y, 14);
                c.Caja(Mat.Rojo, new Vector3(0.068f, y + 0.02f, 0f), new Vector3(0.024f, 0.07f, 0.03f), 0.006f);
                c.Cable(Mat.Rojo, 0.003f, 5, new Vector3(0.068f, y + 0.055f, 0f), new Vector3(0.05f, y + 0.12f, 0f), new Vector3(0.012f, boca, bz));
            }
        }
    }
}
