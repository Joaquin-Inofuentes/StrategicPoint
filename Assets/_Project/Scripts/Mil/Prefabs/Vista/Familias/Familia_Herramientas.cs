using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Herramientas usadas como arma (a lo largo de Z). E: tipo(pala|pala_plegable|llave|stilson|cruz|serrucho|motosierra|hoz|cizalla),
    // boca(redonda|cuadrada|abierta|...), empunadura(d|t|recta|goma|arco|barra|torneada|doble), extra(0|1).
    [FamiliaMil("herramientas", "cuerpo_a_cuerpo")]
    public sealed class Familia_Herramientas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 0.8f);
            string tipo = f.Texto("tipo", "pala"), boca = f.Texto("boca", "redonda"), emp = f.Texto("empunadura", "d");
            bool extra = f.Si("extra");
            Vector3 punta = new Vector3(0f, 0f, l);
            switch (tipo)
            {
                case "pala":
                case "pala_plegable":
                {
                    bool plegable = tipo == "pala_plegable";
                    float zc = plegable ? l * 0.62f : l * 0.70f, w = plegable ? 0.21f : 0.24f;
                    c.Cilindro(plegable ? Mat.MetalOscuro : Mat.Madera, new Vector3(0f, 0f, zc * 0.5f), 0.021f, zc, Eje.Z, 10);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, zc), 0.030f, 0.12f, Eje.Z, 10);
                    // hoja de la pala de canto (plano ZY)
                    var z = zc + 0.04f; float h = l - zc;
                    if (boca == "cuadrada")
                        c.Perfil(Mat.Acento, new[] { new Vector2(z, -w * 0.5f), new Vector2(z + h, -w * 0.56f), new Vector2(z + h, w * 0.56f), new Vector2(z, w * 0.5f) }, 0.016f);
                    else
                        c.Perfil(Mat.Acento, new[] { new Vector2(z, -w * 0.5f), new Vector2(z + h * 0.55f, -w * 0.5f), new Vector2(z + h * 0.85f, -w * 0.32f), new Vector2(z + h * 1.08f, 0f), new Vector2(z + h * 0.85f, w * 0.32f), new Vector2(z + h * 0.55f, w * 0.5f), new Vector2(z, w * 0.5f) }, 0.016f);
                    c.Simetrico(s => c.Caja(Mat.Acento, new Vector3(0f, s * w * 0.5f, z + h * 0.28f), new Vector3(0.036f, 0.016f, h * 0.55f), 0.004f));
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z + h * 0.2f), new Vector3(0.030f, 0.040f, h * 0.4f), 0.008f);
                    if (extra) // dientes de sierra en un lado
                        c.Repetir(5, i => c.Perfil(Mat.Acero, new[] { new Vector2(z + h * (0.05f + i * 0.1f), w * 0.5f), new Vector2(z + h * (0.15f + i * 0.1f), w * 0.5f), new Vector2(z + h * (0.05f + i * 0.1f), w * 0.72f) }, 0.010f));
                    if (plegable)
                    {
                        c.Cilindro(Mat.Acero, new Vector3(0f, 0f, zc - 0.03f), 0.040f, 0.028f, Eje.Z, 12);
                        c.Cilindro(Mat.Negro, new Vector3(0f, 0f, zc + 0.03f), 0.014f, 0.085f, Eje.X, 8);
                    }
                    punta = new Vector3(0f, 0f, l);
                    break;
                }
                case "llave":
                {
                    float r = 0.075f;
                    c.Perfil(Mat.Acento, new[] { new Vector2(0f, -0.035f), new Vector2(l * 0.72f, -0.026f), new Vector2(l * 0.80f, -0.050f), new Vector2(l * 0.80f, 0.050f), new Vector2(l * 0.72f, 0.026f), new Vector2(0f, 0.035f), new Vector2(-0.030f, 0f) }, 0.028f, 0f, 0.92f);
                    c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, -0.045f), 0.030f, 0.016f, Eje.X, 14, 6);
                    c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, l * (0.12f + i * 0.05f)), new Vector3(0.032f, 0.044f, 0.012f), 0.003f));
                    float z = l * 0.84f;
                    Vector2 P(float u, float v) => new Vector2(z + u * r, v * r);
                    c.Perfil(Mat.Metal, new[] { P(-0.8f, -0.8f), P(0f, -1.15f), P(1.2f, -1.0f), P(1.75f, -0.55f), P(0.2f, -0.45f), P(0.2f, 0.20f), P(-0.8f, 0.45f) }, 0.032f);
                    c.Perfil(Mat.Metal, new[] { P(-0.8f, 0.45f), P(0.2f, 0.45f), P(1.35f, 0.45f), P(1.7f, 0.75f), P(1.1f, 1.2f), P(0f, 1.25f), P(-0.8f, 0.85f) }, 0.032f);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.012f, z - 0.3f * r), 0.022f, 0.048f, Eje.X, 10);
                    punta = new Vector3(0f, 0f, z + r);
                    break;
                }
                case "stilson":
                {
                    c.Caja(Mat.Acento, new Vector3(0f, 0f, l * 0.34f), new Vector3(0.036f, 0.052f, l * 0.68f), 0.012f);
                    c.Caja(Mat.Acento, new Vector3(0f, 0.005f, l * 0.76f), new Vector3(0.050f, 0.095f, l * 0.18f), 0.012f);
                    c.Caja(Mat.Metal, new Vector3(0f, 0.095f, l * 0.82f), new Vector3(0.030f, 0.190f, 0.040f), 0.006f);
                    c.Perfil(Mat.Metal, new[] { new Vector2(l * 0.80f, 0.160f), new Vector2(l * 0.98f, 0.155f), new Vector2(l, 0.185f), new Vector2(l * 0.98f, 0.215f), new Vector2(l * 0.80f, 0.215f) }, 0.036f);
                    c.Perfil(Mat.Metal, new[] { new Vector2(l * 0.84f, 0.030f), new Vector2(l * 0.97f, 0.045f), new Vector2(l * 0.97f, 0.085f), new Vector2(l * 0.84f, 0.085f) }, 0.036f);
                    c.Repetir(4, i => { float z = l * (0.855f + i * 0.03f); c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.090f, z), new Vector3(0.030f, 0.014f, 0.010f)); c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.151f, z), new Vector3(0.030f, 0.014f, 0.010f)); });
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0.058f, l * 0.74f), 0.026f, 0.06f, Eje.Y, 10);
                    punta = new Vector3(0f, 0.1f, l);
                    break;
                }
                case "cruz":
                {
                    float z = l * 0.5f, b = l * 0.5f;
                    c.Barra(Mat.Acento, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, l), 0.020f, 10);
                    c.Barra(Mat.Acento, new Vector3(0f, -b, z), new Vector3(0f, b, z), 0.020f, 10);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z), new Vector3(0.050f, 0.075f, 0.075f), 0.012f);
                    c.Tubo(Mat.Metal, new Vector3(0f, 0f, l + 0.02f), 0.040f, 0.024f, 0.075f, Eje.Z, 8);
                    c.Tubo(Mat.Metal, new Vector3(0f, 0f, -0.02f), 0.034f, 0.020f, 0.075f, Eje.Z, 8);
                    c.Tubo(Mat.Metal, new Vector3(0f, b + 0.02f, z), 0.038f, 0.022f, 0.075f, Eje.Y, 8);
                    c.Tubo(Mat.Metal, new Vector3(0f, -b - 0.02f, z), 0.030f, 0.018f, 0.075f, Eje.Y, 8);
                    punta = new Vector3(0f, 0f, l);
                    break;
                }
                case "serrucho":
                {
                    float a = 0.17f;
                    c.Perfil(Mat.Acero, new[] { new Vector2(0.02f, -a * 0.6f), new Vector2(l, -a * 0.10f), new Vector2(l, a * 0.25f), new Vector2(0.02f, a * 0.42f) }, 0.008f);
                    int n = 16;
                    c.Repetir(n, i =>
                    {
                        float t = i / (float)n, u = (i + 1f) / n, z0 = 0.02f + (l - 0.02f) * t, z1 = 0.02f + (l - 0.02f) * u;
                        float y0 = -a * 0.6f + a * 0.5f * t, y1 = -a * 0.6f + a * 0.5f * u;
                        c.Perfil(Mat.Metal, new[] { new Vector2(z0, y0 + 0.004f), new Vector2(z0, y0 - 0.026f), new Vector2(z1, y1 + 0.004f) }, 0.007f);
                    });
                    if (extra) c.Caja(Mat.MetalOscuro, new Vector3(0f, a * 0.34f, l * 0.42f), new Vector3(0.022f, 0.030f, l * 0.84f), 0.006f, new Vector3(1.5f, 0f, 0f));
                    break;
                }
                case "motosierra":
                {
                    c.Caja(Mat.Acento, new Vector3(0f, 0f, 0.14f), new Vector3(0.15f, 0.18f, 0.26f), 0.035f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, -0.085f, 0.14f), new Vector3(0.13f, 0.05f, 0.22f), 0.012f);
                    c.Cilindro(Mat.Negro, new Vector3(0.082f, -0.01f, 0.14f), 0.062f, 0.020f, Eje.X, 14);
                    c.Cilindro(Mat.Acero, new Vector3(0.096f, -0.01f, 0.14f), 0.018f, 0.014f, Eje.X, 8);
                    c.Cable(Mat.Negro, 0.016f, 8, new Vector3(-0.07f, 0.06f, 0.24f), new Vector3(-0.06f, 0.175f, 0.22f), new Vector3(0.06f, 0.175f, 0.22f), new Vector3(0.07f, 0.06f, 0.24f));
                    float z0 = 0.26f, a = 0.055f;
                    c.Perfil(Mat.Metal, new[] { new Vector2(z0, -a), new Vector2(l - a, -a), new Vector2(l - a * 0.3f, -a * 0.7f), new Vector2(l, 0f), new Vector2(l - a * 0.3f, a * 0.7f), new Vector2(l - a, a), new Vector2(z0, a) }, 0.022f);
                    int n = 10;
                    c.Repetir(n, i =>
                    {
                        float z = z0 + (l - z0 - a) * (i + 0.2f) / n;
                        c.Perfil(Mat.MetalOscuro, new[] { new Vector2(z, a), new Vector2(z + 0.028f, a), new Vector2(z, a + 0.022f) }, 0.016f);
                        c.Perfil(Mat.MetalOscuro, new[] { new Vector2(z, -a), new Vector2(z + 0.028f, -a), new Vector2(z + 0.028f, -a - 0.022f) }, 0.016f);
                    });
                    break;
                }
                case "hoz":
                {
                    const int n = 14;
                    float r = 0.19f * l / 0.5f, zc = l * 0.35f, yc = r * 0.85f, inicio = -105f;
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 0f, 0f), new Vector3(0f, yc - r * 0.966f, zc - r * 0.259f), 0.012f, 8);
                    Vector2 Arco(float t, float radio) { float g = Mathf.Deg2Rad * (inicio + 215f * t); return new Vector2(zc + Mathf.Cos(g) * radio, yc + Mathf.Sin(g) * radio); }
                    c.Repetir(n, i =>
                    {
                        float t = i / (float)n, u = (i + 1f) / n;
                        float a0 = 0.062f * (1f - t * 0.95f), a1 = 0.062f * (1f - u * 0.95f);
                        c.Perfil(Mat.Acento, new[] { Arco(t, r), Arco(u, r), Arco(u, r - a1 * 0.55f), Arco(t, r - a0 * 0.55f) }, 0.012f);
                        c.Perfil(Mat.Acero, new[] { Arco(t, r - a0 * 0.55f), Arco(u, r - a1 * 0.55f), Arco(u, r - a1), Arco(t, r - a0) }, 0.006f);
                    });
                    var fin = Arco(1f, r); punta = new Vector3(0f, fin.y, fin.x);
                    break;
                }
                default: // cizalla
                {
                    float zc = l * 0.74f;
                    c.Simetrico(s =>
                    {
                        c.Barra(Mat.Acento, new Vector3(0f, s * 0.115f, 0.16f), new Vector3(0f, s * 0.030f, zc - 0.03f), 0.018f, 8);
                        c.Barra(Mat.Goma, new Vector3(0f, s * 0.135f, 0f), new Vector3(0f, s * 0.100f, 0.22f), 0.027f, 10);
                        c.Anillo(Mat.Negro, new Vector3(0f, s * 0.104f, 0.19f), 0.028f, 0.012f, Eje.Z, 10, 4);
                        c.Anillo(Mat.MetalOscuro, new Vector3(0f, s * 0.132f, 0.015f), 0.028f, 0.012f, Eje.Z, 10, 4);
                        c.Perfil(Mat.Metal, new[] { new Vector2(zc - 0.07f, s * 0.045f), new Vector2(zc + 0.02f, -s * 0.035f), new Vector2(zc + 0.05f, -s * 0.015f), new Vector2(zc, s * 0.055f) }, 0.030f);
                        c.Perfil(Mat.Acero, new[] { new Vector2(zc, -s * 0.010f), new Vector2(l, s * 0.008f), new Vector2(l - 0.03f, s * 0.050f), new Vector2(zc, s * 0.055f) }, 0.022f);
                    });
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, zc), 0.026f, 0.050f, Eje.X, 12);
                    break;
                }
            }
            switch (emp)
            {
                case "d":
                    c.Cable(Mat.MetalOscuro, 0.016f, 8, new Vector3(0f, 0f, 0.02f), new Vector3(0f, 0.055f, -0.04f), new Vector3(0f, 0.055f, -0.11f), new Vector3(0f, -0.055f, -0.11f), new Vector3(0f, -0.055f, -0.04f), new Vector3(0f, 0f, 0.02f));
                    break;
                case "t":
                    c.Cilindro(Mat.Goma, new Vector3(0f, 0f, 0f), 0.024f, 0.16f, Eje.Y, 10);
                    c.Simetrico(s => c.Esfera(Mat.Acento, new Vector3(0f, s * 0.085f, 0f), 0.028f, 8, 5));
                    break;
                case "goma":
                    c.Caja(Mat.Goma, new Vector3(0f, 0f, l * 0.16f), new Vector3(0.050f, 0.078f, l * 0.30f), 0.018f);
                    c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(0f, 0f, l * (0.06f + i * 0.065f)), new Vector3(0.054f, 0.082f, 0.012f), 0.004f));
                    break;
                case "arco": // mango de serrucho
                    c.Perfil(Mat.Madera, new[] { new Vector2(0.06f, -0.115f), new Vector2(0.03f, 0.085f), new Vector2(-0.05f, 0.095f), new Vector2(-0.035f, 0.035f), new Vector2(-0.075f, -0.075f), new Vector2(-0.040f, -0.135f) }, 0.036f, 0f, 0.85f);
                    c.Caja(Mat.Negro, new Vector3(0f, -0.020f, -0.012f), new Vector3(0.038f, 0.085f, 0.030f), 0.008f, new Vector3(-12f, 0f, 0f));
                    c.Repetir(3, i => c.Cilindro(Mat.Laton, new Vector3(0f, -0.07f + i * 0.065f, 0.030f - i * 0.004f), 0.009f, 0.040f, Eje.X, 8));
                    break;
                case "trasera": // asidero cerrado de maquina
                    c.Cable(Mat.Negro, 0.022f, 8, new Vector3(0f, 0.06f, 0.03f), new Vector3(0f, 0.07f, -0.12f), new Vector3(0f, -0.06f, -0.14f), new Vector3(0f, -0.07f, 0.02f));
                    break;
                case "torneada":
                    c.Revolucion(Mat.Madera, Vector3.zero, Eje.Z, 12, new Vector2(0f, -0.155f), new Vector2(0.028f, -0.145f), new Vector2(0.021f, -0.09f), new Vector2(0.026f, -0.02f), new Vector2(0.018f, 0.01f));
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0f, 0.0f), 0.024f, 0.022f, Eje.Z, 12);
                    break;
            }
            c.Boca(punta);
        }
    }
}
