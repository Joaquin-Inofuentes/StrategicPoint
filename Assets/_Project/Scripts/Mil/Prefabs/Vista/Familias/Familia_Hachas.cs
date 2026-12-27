using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Hachas y hachuelas (mango sobre Z, filo principal hacia +Y). E: cabeza(hachuela|lenador|doble|barbuda|tomahawk|bombero|media_luna|hendedora|tactica),
    // contra(nada|martillo|pico|espiga|clavo), mango(recto|curvo|metalico|reforzado|tubo), remate(taco|correa|regaton|gancho), punta(0|1).
    [FamiliaMil("hachas", "cuerpo_a_cuerpo")]
    public sealed class Familia_Hachas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 0.6f), k = f.Num("cabeza_tam", 1f);
            float zc = l - 0.05f * k;
            Vector2 P(float z, float y) => new Vector2(zc + z * k, y * k);
            void Cuerpo(Mat mat, float g, params Vector2[] p) => c.Perfil(mat, p, g);
            float g0 = 0.030f * k;
            switch (f.Texto("cabeza", "hachuela"))
            {
                case "hachuela":
                    Cuerpo(Mat.Acento, g0, P(-0.035f, -0.025f), P(0.035f, -0.025f), P(0.030f, 0.030f), P(0.052f, 0.085f), P(-0.055f, 0.085f), P(-0.030f, 0.030f));
                    Cuerpo(Mat.Acero, g0 * 0.45f, P(-0.055f, 0.085f), P(0.052f, 0.085f), P(0.038f, 0.108f), P(-0.008f, 0.115f), P(-0.045f, 0.105f));
                    break;
                case "lenador":
                    Cuerpo(Mat.Acento, g0 * 1.2f, P(-0.045f, -0.035f), P(0.045f, -0.035f), P(0.040f, 0.040f), P(0.070f, 0.140f), P(-0.070f, 0.140f), P(-0.040f, 0.040f));
                    Cuerpo(Mat.Acero, g0 * 0.55f, P(-0.070f, 0.140f), P(0.070f, 0.140f), P(0.060f, 0.175f), P(0f, 0.192f), P(-0.060f, 0.175f));
                    break;
                case "doble":
                    c.Caja(Mat.Acento, new Vector3(0f, 0f, zc), new Vector3(0.040f, 0.070f, 0.070f) * k, 0.008f);
                    c.Simetrico(s =>
                    {
                        Cuerpo(Mat.Acento, g0 * 0.8f, P(-0.028f, s * 0.020f), P(0.028f, s * 0.020f), P(0.095f, s * 0.140f), P(-0.095f, s * 0.140f));
                        Cuerpo(Mat.Acero, g0 * 0.4f, P(-0.095f, s * 0.140f), P(0.095f, s * 0.140f), P(0.072f, s * 0.175f), P(0f, s * 0.192f), P(-0.072f, s * 0.175f));
                    });
                    break;
                case "barbuda":
                    Cuerpo(Mat.Acento, g0, P(-0.030f, -0.030f), P(0.040f, -0.030f), P(0.045f, 0.040f), P(0.060f, 0.125f), P(-0.200f, 0.125f), P(-0.195f, 0.085f), P(-0.070f, 0.065f), P(-0.030f, 0.030f));
                    Cuerpo(Mat.Acero, g0 * 0.45f, P(-0.200f, 0.125f), P(0.060f, 0.125f), P(0.040f, 0.160f), P(-0.070f, 0.172f), P(-0.175f, 0.155f));
                    break;
                case "tomahawk":
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0f, zc), 0.026f * k, 0.075f * k, Eje.Z, 10);
                    Cuerpo(Mat.MetalOscuro, g0 * 0.6f, P(-0.018f, 0.018f), P(0.018f, 0.018f), P(0.016f, 0.085f), P(0.045f, 0.135f), P(-0.050f, 0.135f), P(-0.016f, 0.085f));
                    Cuerpo(Mat.Acero, g0 * 0.3f, P(-0.050f, 0.135f), P(0.045f, 0.135f), P(0.030f, 0.160f), P(-0.035f, 0.160f));
                    break;
                case "bombero":
                    Cuerpo(Mat.Acento, g0 * 1.2f, P(-0.050f, -0.040f), P(0.050f, -0.040f), P(0.050f, 0.045f), P(0.100f, 0.115f), P(-0.060f, 0.115f), P(-0.050f, 0.045f));
                    Cuerpo(Mat.Acero, g0 * 0.55f, P(-0.060f, 0.115f), P(0.100f, 0.115f), P(0.110f, 0.140f), P(0.030f, 0.162f), P(-0.050f, 0.145f));
                    break;
                case "media_luna":
                    // cuello central y dos brazos que llegan hasta el filo: la medialuna va enmangada, no flotando
                    Cuerpo(Mat.MetalOscuro, g0 * 0.85f, P(-0.032f, -0.022f), P(0.032f, -0.022f), P(0.022f, 0.080f), P(0.038f, 0.165f), P(-0.038f, 0.165f), P(-0.022f, 0.080f));
                    c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.012f * k, 8, new Vector3(0f, 0.010f, zc + s * 0.050f * k), new Vector3(0f, 0.135f * k, zc + s * 0.100f * k)));
                    Cuerpo(Mat.Acento, g0 * 0.7f, P(-0.160f, 0.050f), P(-0.110f, 0.115f), P(-0.055f, 0.140f), P(0f, 0.148f), P(0.055f, 0.140f), P(0.110f, 0.115f), P(0.160f, 0.050f), P(0.135f, 0.155f), P(0.075f, 0.205f), P(0f, 0.222f), P(-0.075f, 0.205f), P(-0.135f, 0.155f));
                    Cuerpo(Mat.Acero, g0 * 0.35f, P(-0.135f, 0.155f), P(-0.075f, 0.205f), P(0f, 0.222f), P(0.075f, 0.205f), P(0.135f, 0.155f), P(0.092f, 0.225f), P(0f, 0.252f), P(-0.092f, 0.225f));
                    break;
                case "hendedora":
                    c.Caja(Mat.Acento, new Vector3(0f, 0f, zc), new Vector3(0.080f, 0.090f, 0.100f) * k, 0.014f);
                    c.Frente(Mat.Acento, new[] { new Vector2(-0.038f * k, 0.040f * k), new Vector2(0.038f * k, 0.040f * k), new Vector2(0.006f * k, 0.150f * k), new Vector2(-0.006f * k, 0.150f * k) }, 0.095f * k, zc);
                    c.Caja(Mat.Acero, new Vector3(0f, 0.157f * k, zc), new Vector3(0.010f, 0.022f, 0.098f) * k);
                    break;
                default: // tactica
                    Cuerpo(Mat.Acento, g0 * 0.6f, P(-0.075f, -0.022f), P(0.040f, -0.022f), P(0.040f, 0.030f), P(0.070f, 0.050f), P(0.055f, 0.105f), P(0.005f, 0.085f), P(-0.045f, 0.105f), P(-0.050f, 0.045f), P(-0.075f, 0.025f));
                    Cuerpo(Mat.Acero, g0 * 0.3f, P(-0.045f, 0.105f), P(0.005f, 0.085f), P(0.055f, 0.105f), P(0.085f, 0.128f), P(-0.025f, 0.135f));
                    c.Repetir(2, i => c.Cilindro(Mat.Negro, new Vector3(0f, 0.012f * k, zc + (-0.045f + i * 0.055f) * k), 0.012f * k, g0 * 0.7f, Eje.X, 8));
                    break;
            }
            switch (f.Texto("contra", "nada"))
            {
                case "martillo":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, -0.055f * k, zc), new Vector3(0.040f, 0.060f, 0.050f) * k, 0.006f);
                    c.Caja(Mat.Metal, new Vector3(0f, -0.095f * k, zc), new Vector3(0.050f, 0.028f, 0.062f) * k, 0.006f);
                    break;
                case "pico":
                    Cuerpo(Mat.Metal, 0.020f * k, P(-0.028f, -0.025f), P(0.028f, -0.025f), P(0.004f, -0.100f), P(-0.070f, -0.175f), P(-0.030f, -0.090f));
                    break;
                case "espiga":
                    c.Cono(Mat.Metal, new Vector3(0f, -0.090f * k, zc), 0f, 0.024f * k, 0.120f * k, Eje.Y, 8);
                    break;
                case "clavo":
                    c.Cable(Mat.MetalOscuro, 0.010f * k, 8, new Vector3(0f, -0.020f, zc), new Vector3(0f, -0.085f * k, zc), new Vector3(0f, -0.105f * k, zc - 0.045f * k));
                    break;
            }
            // abrazaderas del ojo de la cabeza
            c.Simetrico(s => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, zc + s * 0.042f * k), 0.025f, 0.012f, Eje.Z, 10, 4));
            string mango = f.Texto("mango", "recto");
            float fin = l + 0.01f;
            switch (mango)
            {
                case "curvo":
                    c.Cable(Mat.Madera, 0.022f, 10, new Vector3(0f, -0.055f, 0f), new Vector3(0f, -0.012f, l * 0.15f), new Vector3(0f, 0.022f, l * 0.45f), new Vector3(0f, 0.006f, l * 0.75f), new Vector3(0f, 0f, fin));
                    c.Cable(Mat.Cuero, 0.025f, 10, new Vector3(0f, -0.055f, 0f), new Vector3(0f, -0.012f, l * 0.15f), new Vector3(0f, 0.005f, l * 0.26f));
                    break;
                case "metalico":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, fin * 0.5f), 0.016f, fin, Eje.Z, 10);
                    c.Caja(Mat.Goma, new Vector3(0f, 0f, l * 0.16f), new Vector3(0.032f, 0.048f, l * 0.32f), 0.012f);
                    c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(0f, 0f, l * (0.04f + i * 0.06f)), new Vector3(0.036f, 0.052f, 0.012f), 0.004f));
                    break;
                case "reforzado":
                    c.Cilindro(Mat.Madera, new Vector3(0f, 0f, fin * 0.5f), 0.021f, fin, Eje.Z, 10);
                    c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0f, s * 0.022f, l * 0.76f), new Vector3(0.016f, 0.008f, l * 0.34f), 0.002f));
                    c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, l * (0.62f + i * 0.11f)), 0.024f, 0.010f, Eje.Z, 10, 4));
                    c.Cilindro(Mat.Cuero, new Vector3(0f, 0f, l * 0.14f), 0.025f, l * 0.24f, Eje.Z, 10);
                    break;
                case "tubo":
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, fin * 0.5f), 0.022f, fin, Eje.Z, 10);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 0f, l * 0.13f), 0.027f, l * 0.25f, Eje.Z, 10);
                    break;
                default:
                    c.Revolucion(Mat.Madera, Vector3.zero, Eje.Z, 10, new Vector2(0.024f, 0f), new Vector2(0.018f, l * 0.3f), new Vector2(0.022f, fin));
                    c.Cilindro(Mat.Cuero, new Vector3(0f, 0f, l * 0.14f), 0.024f, l * 0.2f, Eje.Z, 10);
                    break;
            }
            float y0 = mango == "curvo" ? -0.055f : 0f;
            switch (f.Texto("remate", "taco"))
            {
                case "taco": c.Caja(Mat.Madera, new Vector3(0f, y0, -0.012f), new Vector3(0.042f, 0.062f, 0.034f), 0.010f); break;
                case "correa":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y0, -0.008f), 0.027f, 0.022f, Eje.Z, 10);
                    c.Anillo(Mat.Cuero, new Vector3(0f, y0 - 0.052f, -0.030f), 0.048f, 0.010f, Eje.X, 16, 5);
                    break;
                case "regaton": c.Cono(Mat.Metal, new Vector3(0f, y0, -0.050f), 0f, 0.026f, 0.105f, Eje.Z, 10); break;
                case "gancho": c.Cable(Mat.MetalOscuro, 0.012f, 8, new Vector3(0f, y0, 0.01f), new Vector3(0f, y0, -0.035f), new Vector3(0f, y0 - 0.055f, -0.045f), new Vector3(0f, y0 - 0.075f, -0.005f)); break;
            }
            if (f.Si("punta"))
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l + 0.015f), 0.028f, 0.04f, Eje.Z, 10);
                c.Revolucion(Mat.Acero, Vector3.zero, Eje.Z, 6, new Vector2(0.020f, l + 0.03f), new Vector2(0.028f, l + 0.075f), new Vector2(0f, l + 0.21f));
            }
            c.Boca(new Vector3(0f, 0.1f * k, zc));
        }
    }
}
