using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Minas grandes y trampas. E: modelo(plato|barras|cepo|hilo|estacas|varilla|lanzador|abrojos|concertina).
    [FamiliaMil("minas_antitanque_y_trampas", "arrojadizas")]
    public sealed class Familia_MinasAntitanqueYTrampas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string modelo = f.Texto("modelo", "plato");
            if (modelo == "plato")
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 20, new Vector2(0.15f, 0f), new Vector2(0.17f, 0.02f), new Vector2(0.17f, 0.065f), new Vector2(0.12f, 0.09f));
                c.Cilindro(Mat.MetalOscuro, Y(0.10f), 0.075f, 0.025f, Eje.Y, 18);
                c.Cilindro(Mat.Amarillo, Y(0.117f), 0.028f, 0.014f, Eje.Y, 10);
                c.Repetir(8, i => { float g = i * Mathf.PI / 4f; c.Caja(Mat.Metal, new Vector3(Mathf.Sin(g) * 0.125f, 0.088f, Mathf.Cos(g) * 0.125f), new Vector3(0.022f, 0.012f, 0.055f), 0.003f, new Vector3(0f, i * 45f, 0f)); });
                c.Cable(Mat.MetalOscuro, 0.01f, 8, new Vector3(-0.06f, 0.04f, 0.16f), new Vector3(-0.05f, 0.04f, 0.215f), new Vector3(0.05f, 0.04f, 0.215f), new Vector3(0.06f, 0.04f, 0.16f));
            }
            else if (modelo == "barras")
            {
                c.Caja(Mat.Acento, Y(0.05f), new Vector3(0.36f, 0.10f, 0.30f), 0.025f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.155f, s * 0.085f), new Vector3(0.40f, 0.03f, 0.05f), 0.010f);
                    c.Simetrico(t => c.Cilindro(Mat.Metal, new Vector3(t * 0.14f, 0.12f, s * 0.085f), 0.018f, 0.05f, Eje.Y, 10));
                    c.Cable(Mat.MetalOscuro, 0.009f, 6, new Vector3(s * 0.18f, 0.07f, -0.06f), new Vector3(s * 0.23f, 0.07f, -0.05f), new Vector3(s * 0.23f, 0.07f, 0.05f), new Vector3(s * 0.18f, 0.07f, 0.06f));
                });
                c.Cilindro(Mat.Amarillo, Y(0.11f), 0.04f, 0.024f, Eje.Y, 12);
            }
            else if (modelo == "cepo")
            {
                c.Caja(Mat.MetalOscuro, Y(0.012f), new Vector3(0.40f, 0.022f, 0.045f), 0.006f);
                c.Cilindro(Mat.Acento, Y(0.032f), 0.075f, 0.014f, Eje.Y, 14);
                c.Simetrico(s =>
                {
                    Vector3 P(float t) { float g = Mathf.PI * t; return new Vector3(-Mathf.Cos(g) * 0.18f, 0.03f + Mathf.Sin(g) * 0.12f, s * (0.015f + Mathf.Sin(g) * 0.14f)); }
                    for (int i = 0; i < 10; i++) c.Barra(Mat.Acento, P(i / 10f), P((i + 1) / 10f), 0.013f, 6);
                    for (int i = 1; i < 10; i++) c.Revolucion(Mat.Acero, P(i / 10f), new Vector3(0f, 0.9f, -s * 0.55f), 5, new Vector2(0.015f, 0f), new Vector2(0f, 0.07f));
                    c.Anillo(Mat.Metal, new Vector3(s * 0.19f, 0.03f, 0f), 0.028f, 0.012f, Eje.X, 10);
                });
                c.Repetir(5, i =>
                {
                    var o = new Vector3(0.23f + i * 0.033f, 0.014f, i * 0.012f);
                    Vector3 E(int k) { float g = k * Mathf.PI / 3f; return o + new Vector3(Mathf.Cos(g) * 0.023f, i % 2 == 0 ? 0f : Mathf.Sin(g) * 0.014f, i % 2 == 0 ? Mathf.Sin(g) * 0.016f : 0f); }
                    for (int k = 0; k < 6; k++) c.Barra(Mat.Metal, E(k), E(k + 1), 0.005f, 5);
                });
                c.Barra(Mat.MaderaOscura, new Vector3(0.40f, 0f, 0.06f), new Vector3(0.40f, 0.08f, 0.06f), 0.018f, 8);
            }
            else if (modelo == "hilo")
            {
                c.Simetrico(s =>
                {
                    c.Revolucion(Mat.Madera, new Vector3(s * 0.45f, 0f, 0f), Eje.Y, 8, new Vector2(0.012f, 0f), new Vector2(0.028f, 0.05f), new Vector2(0.028f, 0.30f), new Vector2(0.01f, 0.32f));
                    c.Anillo(Mat.MetalOscuro, new Vector3(s * 0.45f, 0.19f, 0f), 0.029f, 0.014f, Eje.Y, 10);
                });
                c.Barra(Mat.Acero, new Vector3(-0.45f, 0.19f, 0f), new Vector3(0.45f, 0.19f, 0f), 0.005f, 6);
                c.Cilindro(Mat.Acento, new Vector3(-0.39f, 0.21f, 0.0f), 0.045f, 0.12f, Eje.Y, 12);
                c.Cilindro(Mat.Metal, new Vector3(-0.39f, 0.285f, 0f), 0.022f, 0.035f, Eje.Y, 8);
                c.Anillo(Mat.Laton, new Vector3(-0.355f, 0.29f, 0f), 0.022f, 0.006f, Eje.Z, 10);
                c.Repetir(3, i => c.Caja(Mat.Rojo, new Vector3(-0.1f + i * 0.17f, 0.16f, 0f), new Vector3(0.04f, 0.06f, 0.006f), 0f, new Vector3(0f, 0f, 45f)));
            }
            else if (modelo == "estacas")
            {
                c.Caja(Mat.MaderaOscura, Y(0.02f), new Vector3(0.50f, 0.04f, 0.36f), 0.008f);
                c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(0f, 0.035f, s * 0.19f), new Vector3(0.54f, 0.07f, 0.05f), 0.012f));
                for (int i = 0; i < 4; i++)
                    for (int k = 0; k < 3; k++)
                    {
                        var p = new Vector3(-0.18f + i * 0.12f, 0.035f, -0.10f + k * 0.10f);
                        var d = new Vector3(c.Rango(-0.18f, 0.18f), 1f, c.Rango(-0.18f, 0.18f));
                        c.Revolucion(Mat.Madera, p, d, 6, new Vector2(0.022f, 0f), new Vector2(0.016f, 0.10f), new Vector2(0f, c.Rango(0.17f, 0.23f)));
                        c.Anillo(Mat.Cuero, p + Y(0.012f), 0.022f, 0.01f, Eje.Y, 8, 4);
                    }
            }
            else if (modelo == "varilla")
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 8, new Vector2(0.14f, 0f), new Vector2(0.15f, 0.03f), new Vector2(0.11f, 0.13f), new Vector2(0.05f, 0.15f));
                c.Cilindro(Mat.MetalOscuro, Y(0.165f), 0.04f, 0.045f, Eje.Y, 10);
                c.Barra(Mat.Acero, Y(0.18f), new Vector3(0.05f, 0.58f, 0.03f), 0.01f, 8);
                c.Esfera(Mat.Rojo, new Vector3(0.05f, 0.59f, 0.03f), 0.025f, 10, 5);
                c.Repetir(4, i => { float g = i * Mathf.PI / 2f + 0.4f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.Metal, d * 0.135f + Y(0.035f), d * 0.21f + Y(0.012f), 0.012f, 8); c.Cilindro(Mat.Metal, d * 0.21f + Y(0.007f), 0.025f, 0.014f, Eje.Y, 8); });
                c.Anillo(Mat.Amarillo, Y(0.085f), 0.131f, 0.016f, Eje.Y, 16);
            }
            else if (modelo == "lanzador")
            {
                c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.MetalOscuro, d * 0.20f, Y(0.24f), 0.014f, 8); c.Cilindro(Mat.MetalOscuro, d * 0.20f, 0.03f, 0.014f, Eje.Y, 8); });
                c.Cilindro(Mat.Metal, Y(0.26f), 0.032f, 0.07f, Eje.Y, 10);
                c.Tubo(Mat.Acento, Y(0.33f), 0.068f, 0.052f, 0.55f, Eje.Z, 14);
                c.Simetrico(s => c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0.33f, s * 0.26f), 0.070f, 0.022f, Eje.Z, 16));
                c.Revolucion(Mat.Verde, new Vector3(0f, 0.33f, 0.24f), Eje.Z, 10, new Vector2(0.05f, 0f), new Vector2(0.05f, 0.06f), new Vector2(0f, 0.13f));
                c.Caja(Mat.Gris, new Vector3(0.095f, 0.34f, 0f), new Vector3(0.06f, 0.08f, 0.14f), 0.014f);
                c.Cilindro(Mat.LuzRoja, new Vector3(0.095f, 0.345f, 0.075f), 0.018f, 0.014f, Eje.Z, 8);
                c.Boca(new Vector3(0f, 0.33f, 0.37f));
            }
            else if (modelo == "abrojos")
            {
                var dirs = new[] { new Vector3(0f, 1f, 0f), new Vector3(0.943f, -0.333f, 0f), new Vector3(-0.471f, -0.333f, 0.816f), new Vector3(-0.471f, -0.333f, -0.816f) };
                for (int k = 0; k < 7; k++)
                {
                    float g = k * Mathf.PI / 3f;
                    var p = k == 6 ? Y(0.04f) : new Vector3(Mathf.Sin(g) * 0.19f, 0.04f, Mathf.Cos(g) * 0.19f);
                    var q = Quaternion.Euler(0f, c.Rango(0f, 120f), 0f);
                    c.Esfera(Mat.MetalOscuro, p, 0.022f, 6, 3);
                    foreach (var d in dirs) c.Revolucion(Mat.Acento, p, q * d, 5, new Vector2(0.015f, 0f), new Vector2(0f, 0.11f));
                }
            }
            else // concertina: espiral de alambre de puas con postes
            {
                const int vueltas = 6, pasos = 10;
                Vector3 P(int i) { float g = i * Mathf.PI * 2f / pasos; return new Vector3(-0.55f + 1.1f * i / (vueltas * pasos), 0.19f + Mathf.Cos(g) * 0.18f, Mathf.Sin(g) * 0.18f); }
                for (int i = 0; i < vueltas * pasos; i++)
                {
                    c.Barra(Mat.Acento, P(i), P(i + 1), 0.009f, 4);
                    if (i % 4 == 1) c.Caja(Mat.Acero, P(i), new Vector3(0.012f, 0.045f, 0.012f), 0f, new Vector3(35f, 0f, 35f));
                }
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MaderaOscura, new Vector3(s * 0.58f, 0f, 0f), new Vector3(s * 0.58f, 0.46f, 0f), 0.022f, 8);
                    c.Barra(Mat.MaderaOscura, new Vector3(s * 0.58f, 0.25f, 0f), new Vector3(s * 0.58f, 0f, 0.20f), 0.014f, 6);
                });
                c.Barra(Mat.Acero, new Vector3(-0.58f, 0.40f, 0f), new Vector3(0.58f, 0.40f, 0f), 0.005f, 5);
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.37f, 0.01f), new Vector3(0.12f, 0.08f, 0.01f), 0.002f);
            }
        }
        static Vector3 Y(float y) => new Vector3(0f, y, 0f);
    }
}
