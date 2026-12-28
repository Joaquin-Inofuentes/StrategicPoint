using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Granadas de mano. E: cuerpo(pina|lata|hexagonal|palo|esfera|huevo|disco|impacto|racimo), espoleta(palanca|cordon|boton|ninguna), extras.
    [FamiliaMil("granadas", "arrojadizas")]
    public sealed class Familia_Granadas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string cuerpo = f.Texto("cuerpo", "pina");
            var v = Vector3.zero;
            float tope = 0.1f; // altura donde va la espoleta
            if (cuerpo == "pina")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 12, new Vector2(0.018f, 0f), new Vector2(0.034f, 0.012f), new Vector2(0.040f, 0.050f), new Vector2(0.034f, 0.088f), new Vector2(0.018f, 0.100f));
                for (int k = 0; k < 3; k++)
                    for (int i = 0; i < 8; i++)
                    {
                        float g = i * Mathf.PI / 4f, r = k == 1 ? 0.040f : 0.036f;
                        c.Caja(Mat.Acento, new Vector3(Mathf.Sin(g) * r, 0.024f + k * 0.026f, Mathf.Cos(g) * r), new Vector3(0.023f, 0.021f, 0.012f), 0.004f, new Vector3(0f, g * Mathf.Rad2Deg, 0f));
                    }
            }
            else if (cuerpo == "lata")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0.028f, 0f), new Vector2(0.033f, 0.006f), new Vector2(0.033f, 0.114f), new Vector2(0.028f, 0.120f));
                c.Cilindro(Mat.Blanco, new Vector3(0f, 0.075f, 0f), 0.0345f, 0.018f, Eje.Y, 14);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.008f, 0f), 0.035f, 0.008f, Eje.Y, 14);
                c.Repetir(4, i => { float g = i * Mathf.PI / 2f + 0.7f; c.Cilindro(Mat.Negro, new Vector3(Mathf.Cos(g) * 0.021f, 0.121f, Mathf.Sin(g) * 0.021f), 0.006f, 0.003f, Eje.Y, 8); });
                tope = 0.12f;
            }
            else if (cuerpo == "hexagonal")
            {
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.018f, 0f), 0.038f, 0.036f, Eje.Y, 6);
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.122f, 0f), 0.038f, 0.036f, Eje.Y, 6);
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.07f, 0f), 0.020f, 0.07f, Eje.Y, 10);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Barra(Mat.Metal, new Vector3(Mathf.Sin(g) * 0.029f, 0.03f, Mathf.Cos(g) * 0.029f), new Vector3(Mathf.Sin(g) * 0.029f, 0.11f, Mathf.Cos(g) * 0.029f), 0.006f, 6); });
                c.Anillo(Mat.Metal, new Vector3(0f, 0.07f, 0f), 0.029f, 0.009f, Eje.Y, 12);
                tope = 0.14f;
            }
            else if (cuerpo == "palo")
            {
                c.Revolucion(Mat.Madera, v, Eje.Y, 10, new Vector2(0.018f, 0f), new Vector2(0.020f, 0.015f), new Vector2(0.015f, 0.05f), new Vector2(0.017f, 0.22f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.012f, 0f), 0.024f, 0.024f, Eje.Y, 12);
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.21f, 0f), Eje.Y, 14, new Vector2(0.026f, 0f), new Vector2(0.040f, 0.012f), new Vector2(0.040f, 0.105f), new Vector2(0.030f, 0.115f));
                c.Anillo(Mat.Metal, new Vector3(0f, 0.232f, 0f), 0.040f, 0.008f, Eje.Y, 14);
                c.Anillo(Mat.Metal, new Vector3(0f, 0.305f, 0f), 0.040f, 0.008f, Eje.Y, 14);
                tope = 0.325f;
            }
            else if (cuerpo == "esfera")
            {
                c.Esfera(Mat.Acento, new Vector3(0f, 0.05f, 0f), 0.05f, 16, 10);
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.05f, 0f), 0.050f, 0.012f, Eje.Y, 18);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Esfera(Mat.LuzRoja, new Vector3(Mathf.Sin(g) * 0.055f, 0.05f, Mathf.Cos(g) * 0.055f), 0.006f, 6, 3); });
                tope = 0.098f;
            }
            else if (cuerpo == "huevo")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0f, 0f), new Vector2(0.022f, 0.006f), new Vector2(0.034f, 0.028f), new Vector2(0.033f, 0.055f), new Vector2(0.022f, 0.086f), new Vector2(0.012f, 0.098f));
                c.Anillo(Mat.Amarillo, new Vector3(0f, 0.064f, 0f), 0.0305f, 0.008f, Eje.Y, 16);
                tope = 0.096f;
            }
            else if (cuerpo == "disco")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 18, new Vector2(0.03f, 0f), new Vector2(0.075f, 0.014f), new Vector2(0.075f, 0.026f), new Vector2(0.045f, 0.044f), new Vector2(0f, 0.048f));
                c.Anillo(Mat.Negro, new Vector3(0f, 0.020f, 0f), 0.074f, 0.014f, Eje.Y, 20);
                c.Repetir(5, i => { float g = i * Mathf.PI * 0.4f; c.Caja(Mat.LuzCian, new Vector3(Mathf.Sin(g) * 0.056f, 0.038f, Mathf.Cos(g) * 0.056f), new Vector3(0.022f, 0.008f, 0.009f), 0.002f, new Vector3(0f, g * Mathf.Rad2Deg, 0f)); });
                tope = 0.046f;
            }
            else if (cuerpo == "impacto")
            {
                c.Revolucion(Mat.Acento, v, Eje.Y, 14, new Vector2(0.015f, 0.06f), new Vector2(0.022f, 0.08f), new Vector2(0.042f, 0.15f), new Vector2(0.042f, 0.17f), new Vector2(0.026f, 0.19f), new Vector2(0f, 0.198f));
                c.Cilindro(Mat.Rojo, new Vector3(0f, 0.16f, 0f), 0.044f, 0.012f, Eje.Y, 14);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.045f, 0f), 0.011f, 0.09f, Eje.Y, 8);
                c.Repetir(4, i =>
                {
                    var q = Quaternion.Euler(0f, i * 90f, 0f);
                    c.Caja(Mat.Metal, q * new Vector3(0f, 0.035f, 0.028f), new Vector3(0.004f, 0.07f, 0.040f), 0f, new Vector3(0f, i * 90f, 0f));
                });
                c.Anillo(Mat.Metal, new Vector3(0f, 0.012f, 0f), 0.046f, 0.006f, Eje.Y, 14);
                tope = 0.195f;
            }
            else // racimo: varias latas atadas alrededor de un mango
            {
                c.Cilindro(Mat.Madera, new Vector3(0f, 0.08f, 0f), 0.017f, 0.16f, Eje.Y, 10);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.012f, 0f), 0.023f, 0.024f, Eje.Y, 10);
                c.Repetir(4, i =>
                {
                    float g = i * Mathf.PI / 2f;
                    var p = new Vector3(Mathf.Sin(g) * 0.045f, 0.20f, Mathf.Cos(g) * 0.045f);
                    c.Cilindro(Mat.Acento, p, 0.033f, 0.11f, Eje.Y, 10);
                    c.Cilindro(Mat.Metal, p + new Vector3(0f, 0.06f, 0f), 0.024f, 0.012f, Eje.Y, 10);
                });
                c.Cilindro(Mat.Acento, new Vector3(0f, 0.23f, 0f), 0.033f, 0.14f, Eje.Y, 10);
                c.Anillo(Mat.Cuero, new Vector3(0f, 0.17f, 0f), 0.076f, 0.014f, Eje.Y, 16);
                c.Anillo(Mat.Cuero, new Vector3(0f, 0.23f, 0f), 0.076f, 0.014f, Eje.Y, 16);
                tope = 0.30f;
            }

            string espoleta = f.Texto("espoleta", "palanca");
            if (espoleta == "palanca")
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, tope + 0.010f, 0f), 0.017f, 0.022f, Eje.Y, 10);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, tope + 0.027f, 0f), 0.011f, 0.014f, Eje.Y, 8);
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.01f, tope + 0.034f), new Vector2(0.020f, tope + 0.030f), new Vector2(0.052f, tope - 0.055f), new Vector2(0.041f, tope - 0.058f), new Vector2(0.014f, tope + 0.018f), new Vector2(-0.01f, tope + 0.022f) }, 0.018f, 0f, 0.8f);
                // anilla hueca armada con tramos (Anillo cierra el centro)
                for (int i = 0; i < 10; i++)
                {
                    float g0 = i * Mathf.PI / 5f, g1 = (i + 1) * Mathf.PI / 5f;
                    var o = new Vector3(-0.034f, tope + 0.020f, 0f);
                    c.Barra(Mat.Laton, o + new Vector3(Mathf.Cos(g0), Mathf.Sin(g0), 0f) * 0.018f, o + new Vector3(Mathf.Cos(g1), Mathf.Sin(g1), 0f) * 0.018f, 0.003f, 5);
                }
                c.Barra(Mat.Laton, new Vector3(-0.017f, tope + 0.020f, 0f), new Vector3(0f, tope + 0.022f, 0f), 0.003f, 6);
            }
            else if (espoleta == "cordon")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, tope + 0.006f, 0f), 0.018f, 0.018f, Eje.Y, 10);
                c.Cable(Mat.Tela, 0.004f, 6, new Vector3(0f, tope + 0.012f, 0f), new Vector3(0.03f, tope + 0.035f, 0f), new Vector3(0.06f, tope + 0.01f, 0f), new Vector3(0.065f, tope - 0.04f, 0f));
                c.Esfera(Mat.Blanco, new Vector3(0.065f, tope - 0.05f, 0f), 0.012f, 8, 4);
            }
            else if (espoleta == "boton")
            {
                c.Cilindro(Mat.Metal, new Vector3(0f, tope + 0.006f, 0f), 0.022f, 0.016f, Eje.Y, 12);
                c.Cupula(Mat.LuzRoja, new Vector3(0f, tope + 0.012f, 0f), 0.013f, 0.014f, 10, 3);
            }
            if (f.Si("antena"))
            {
                c.Barra(Mat.MetalOscuro, new Vector3(0.012f, tope, 0f), new Vector3(0.04f, tope + 0.075f, 0f), 0.0035f, 6);
                c.Esfera(Mat.LuzVerde, new Vector3(0.04f, tope + 0.078f, 0f), 0.008f, 8, 4);
            }
        }
    }
}
