using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Minas antipersona. E: modelo(disco|saltadora|direccional|mariposa|estaca|cajon|erizo|sensor|piedra), y variantes de detalle.
    [FamiliaMil("minas_antipersona", "arrojadizas")]
    public sealed class Familia_MinasAntipersona : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string modelo = f.Texto("modelo", "disco");
            if (modelo == "disco")
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 18, new Vector2(0.058f, 0f), new Vector2(0.065f, 0.008f), new Vector2(0.065f, 0.045f), new Vector2(0.055f, 0.053f));
                c.Anillo(Mat.MetalOscuro, Y(0.022f), 0.065f, 0.01f, Eje.Y, 18);
                c.Cilindro(Mat.Goma, Y(0.058f), 0.050f, 0.012f, Eje.Y, 18);
                c.Simetrico(s => c.Caja(Mat.Negro, Y(0.067f), new Vector3(0.095f, 0.010f, 0.022f), 0.003f, new Vector3(0f, s * 45f, 0f)));
                c.Cilindro(Mat.Metal, new Vector3(0.075f, 0.026f, 0f), 0.014f, 0.03f, Eje.X, 8);
                c.Anillo(Mat.Laton, new Vector3(0.103f, 0.026f, 0f), 0.015f, 0.004f, Eje.Y, 10);
            }
            else if (modelo == "saltadora")
            {
                c.Cilindro(Mat.MetalOscuro, Y(0.02f), 0.062f, 0.04f, Eje.Y, 14);
                c.Cilindro(Mat.Acento, Y(0.11f), 0.05f, 0.15f, Eje.Y, 14);
                c.Anillo(Mat.Amarillo, Y(0.15f), 0.051f, 0.012f, Eje.Y, 14);
                c.Cilindro(Mat.Metal, Y(0.192f), 0.035f, 0.022f, Eje.Y, 12);
                c.Cilindro(Mat.Metal, Y(0.22f), 0.012f, 0.04f, Eje.Y, 8);
                c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.Acero, Y(0.235f), d * 0.055f + Y(0.31f), 0.005f, 6); c.Esfera(Mat.Acero, d * 0.055f + Y(0.31f), 0.008f, 6, 3); });
            }
            else if (modelo == "direccional")
            {
                const int n = 8;
                var p = new Vector2[(n + 1) * 2];
                for (int i = 0; i <= n; i++) { float x = -0.13f + 0.26f * i / n, z = -2.2f * x * x; p[i] = new Vector2(x, z - 0.02f); p[p.Length - 1 - i] = new Vector2(x, z + 0.02f); }
                c.Planta(Mat.Acento, p, 0.11f, 0.135f, 0.96f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.135f, 0.022f), new Vector3(0.11f, 0.035f, 0.006f));
                c.Simetrico(s =>
                {
                    var q = new Vector3(s * 0.085f, 0.085f, -0.016f);
                    c.Barra(Mat.MetalOscuro, q, new Vector3(s * 0.10f, 0f, 0.055f), 0.006f, 8);
                    c.Barra(Mat.MetalOscuro, q, new Vector3(s * 0.10f, 0f, -0.085f), 0.006f, 8);
                    c.Cilindro(Mat.Negro, new Vector3(s * 0.035f, 0.20f, 0f), 0.012f, 0.025f, Eje.Y, 8);
                });
                c.Cable(Mat.Negro, 0.005f, 6, new Vector3(0.035f, 0.21f, 0f), new Vector3(0.09f, 0.22f, -0.05f), new Vector3(0.14f, 0.008f, -0.11f), new Vector3(0.22f, 0.008f, -0.09f));
            }
            else if (modelo == "mariposa")
            {
                c.Cilindro(Mat.MetalOscuro, Y(0.018f), 0.022f, 0.036f, Eje.Y, 12);
                c.Cilindro(Mat.Metal, new Vector3(0f, 0.018f, 0.045f), 0.010f, 0.06f, Eje.Z, 8);
                c.Planta(Mat.Acento, new[] { new Vector2(0.015f, -0.03f), new Vector2(0.06f, -0.055f), new Vector2(0.14f, -0.04f), new Vector2(0.15f, 0.005f), new Vector2(0.09f, 0.04f), new Vector2(0.015f, 0.025f) }, 0.022f, 0.016f, 0.9f);
                c.Planta(Mat.Acento, new[] { new Vector2(-0.015f, -0.028f), new Vector2(-0.06f, -0.033f), new Vector2(-0.075f, 0f), new Vector2(-0.055f, 0.028f), new Vector2(-0.015f, 0.025f) }, 0.038f, 0.022f, 0.85f);
                c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(0.04f + i * 0.025f, 0.029f, -0.008f), new Vector3(0.007f, 0.006f, 0.055f - i * 0.006f)));
                c.Cupula(Mat.Metal, Y(0.036f), 0.015f, 0.014f, 10, 3);
                c.Anillo(Mat.Amarillo, Y(0.036f), 0.022f, 0.007f, Eje.Y, 10, 5);
            }
            else if (modelo == "estaca")
            {
                c.Revolucion(Mat.Madera, Vector3.zero, Eje.Y, 8, new Vector2(0f, 0f), new Vector2(0.018f, 0.05f), new Vector2(0.018f, 0.16f));
                c.Cilindro(Mat.Acento, Y(0.23f), 0.033f, 0.14f, Eje.Y, 10);
                for (int k = 0; k < 4; k++)
                    for (int i = 0; i < 8; i++)
                    {
                        float g = i * Mathf.PI / 4f;
                        c.Caja(Mat.Acento, new Vector3(Mathf.Sin(g) * 0.036f, 0.18f + k * 0.033f, Mathf.Cos(g) * 0.036f), new Vector3(0.022f, 0.024f, 0.012f), 0.004f, new Vector3(0f, i * 45f, 0f));
                    }
                c.Cilindro(Mat.Metal, Y(0.315f), 0.014f, 0.035f, Eje.Y, 8);
                c.Anillo(Mat.Laton, new Vector3(0.022f, 0.325f, 0f), 0.012f, 0.004f, Eje.Z, 10);
                c.Cable(Mat.Acero, 0.003f, 5, new Vector3(0.03f, 0.325f, 0f), new Vector3(0.14f, 0.20f, 0f), new Vector3(0.24f, 0.09f, 0f));
                c.Barra(Mat.MaderaOscura, new Vector3(0.24f, 0f, 0f), new Vector3(0.24f, 0.11f, 0f), 0.010f, 6);
            }
            else if (modelo == "cajon")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.035f, 0f), new Vector3(0.14f, 0.07f, 0.20f), 0.006f);
                var tapa = new Vector3(0f, 0.092f, 0.01f);
                c.Caja(Mat.Madera, tapa, new Vector3(0.15f, 0.018f, 0.21f), 0.004f, new Vector3(9f, 0f, 0f));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.035f, s * 0.06f), new Vector3(0.146f, 0.074f, 0.016f), 0.002f));
                c.Simetrico(s => c.Cilindro(Mat.Metal, new Vector3(s * 0.045f, 0.075f, -0.095f), 0.01f, 0.035f, Eje.X, 8));
                c.Cilindro(Mat.Laton, new Vector3(0f, 0.04f, 0.115f), 0.014f, 0.035f, Eje.Z, 10);
                c.Cable(Mat.Acero, 0.003f, 5, new Vector3(0f, 0.04f, 0.13f), new Vector3(0.03f, 0.03f, 0.15f), new Vector3(0.04f, 0.075f, 0.11f));
                c.Repetir(12, i => c.Cilindro(Mat.Acero, new Vector3((i % 2 == 0 ? -0.055f : 0.055f), 0.103f - ((i / 2) - 2.5f) * 0.0052f, 0.01f + ((i / 2) - 2.5f) * 0.033f), 0.006f, 0.006f, Eje.Y, 6));
            }
            else if (modelo == "erizo")
            {
                c.Cilindro(Mat.MetalOscuro, Y(0.01f), 0.085f, 0.02f, Eje.Y, 16);
                c.Cupula(Mat.Acento, Y(0.02f), 0.075f, 0.065f, 16, 4);
                c.Barra(Mat.Acero, Y(0.08f), Y(0.17f), 0.007f, 6);
                c.Repetir(6, i =>
                {
                    float g = i * Mathf.PI / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g));
                    c.Barra(Mat.Acero, d * 0.05f + Y(0.06f), d * 0.115f + Y(0.125f), 0.006f, 6);
                    c.Esfera(Mat.Rojo, d * 0.115f + Y(0.125f), 0.01f, 6, 3);
                });
                c.Esfera(Mat.Rojo, Y(0.172f), 0.013f, 8, 4);
            }
            else if (modelo == "sensor")
            {
                c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.MetalOscuro, d * 0.11f, Y(0.11f), 0.008f, 8); c.Cilindro(Mat.Goma, d * 0.11f, 0.016f, 0.012f, Eje.Y, 8); });
                c.Cilindro(Mat.MetalOscuro, Y(0.13f), 0.022f, 0.06f, Eje.Y, 10);
                c.Caja(Mat.Acento, Y(0.195f), new Vector3(0.11f, 0.085f, 0.08f), 0.022f);
                c.Cilindro(Mat.Negro, new Vector3(0f, 0.195f, 0.047f), 0.028f, 0.022f, Eje.Z, 14);
                c.Esfera(Mat.LuzRoja, new Vector3(0f, 0.195f, 0.057f), 0.016f, 10, 5);
                c.Barra(Mat.Metal, new Vector3(0.035f, 0.23f, -0.02f), new Vector3(0.045f, 0.33f, -0.02f), 0.004f, 6);
            }
            else // piedra falsa
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 9, new Vector2(0.11f, 0f), new Vector2(0.125f, 0.025f), new Vector2(0.09f, 0.075f), new Vector2(0.035f, 0.10f), new Vector2(0f, 0.105f));
                c.Revolucion(Mat.Acento, new Vector3(0.09f, 0f, 0.035f), Eje.Y, 6, new Vector2(0.055f, 0f), new Vector2(0.06f, 0.02f), new Vector2(0.025f, 0.055f), new Vector2(0f, 0.06f));
                c.Revolucion(Mat.Hormigon, new Vector3(-0.10f, 0f, -0.04f), Eje.Y, 5, new Vector2(0.04f, 0f), new Vector2(0.035f, 0.03f), new Vector2(0f, 0.045f));
                c.Cilindro(Mat.Negro, new Vector3(-0.01f, 0.06f, 0.095f), 0.016f, 0.03f, Eje.Z, 10);
                c.Esfera(Mat.LuzAmbar, new Vector3(-0.01f, 0.06f, 0.112f), 0.008f, 8, 4);
                c.Anillo(Mat.Negro, new Vector3(-0.01f, 0.06f, 0.11f), 0.019f, 0.007f, Eje.Z, 10, 5);
                c.Repetir(3, i => c.Barra(Mat.Verde, new Vector3(-0.075f, 0f, 0.108f), new Vector3(-0.105f + i * 0.028f, 0.065f - i * 0.008f, 0.12f), 0.004f, 5));
            }
        }
        static Vector3 Y(float y) => new Vector3(0f, y, 0f);
    }
}
