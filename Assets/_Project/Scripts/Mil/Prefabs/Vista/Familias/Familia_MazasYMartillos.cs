using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Mazas, martillos y bates (mango sobre Z). E: cabeza(bate|bate_clavos|bridas|mangual|estrella|guerra|almadena|tonfa|garrote),
    // puas(0..n), mango(torneado|cuero|metal|nudoso|goma), remate(perilla|esfera|correa|punta|anillo), punta(0|1).
    [FamiliaMil("mazas_y_martillos", "cuerpo_a_cuerpo")]
    public sealed class Familia_MazasYMartillos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 0.8f), r = f.Num("grosor", 0.07f);
            int puas = f.Entero("puas", 0);
            string cabeza = f.Texto("cabeza", "bate");
            Vector3 boca = new Vector3(0f, 0f, l);
            switch (cabeza)
            {
                case "bate":
                case "bate_clavos":
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 14, new Vector2(0.020f, l * 0.3f), new Vector2(0.028f, l * 0.5f), new Vector2(r * 0.9f, l * 0.72f), new Vector2(r, l * 0.95f), new Vector2(r * 0.8f, l), new Vector2(0f, l + 0.012f));
                    c.Repetir(2, i => c.Anillo(cabeza == "bate" ? Mat.Blanco : Mat.MetalOscuro, new Vector3(0f, 0f, l * (0.52f + i * 0.06f)), 0.030f + i * 0.014f, 0.012f, Eje.Z, 14, 4));
                    c.Repetir(puas, i =>
                    {
                        float g = i * 2.4f; float z = l * (0.68f + 0.28f * i / Mathf.Max(1, puas));
                        var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f);
                        var b = d * (r * 0.8f) + new Vector3(0f, 0f, z);
                        c.Barra(Mat.Acero, b, b + d * 0.075f + new Vector3(0f, 0f, 0.012f), 0.0065f, 5);
                    });
                    break;
                case "bridas":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l - 0.07f), r * 0.42f, 0.17f, Eje.Z, 12);
                    c.Repetir(puas, i =>
                    {
                        float g = i * Mathf.PI * 2f / puas + Mathf.PI * 0.5f;
                        var d = new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f);
                        float z = l - 0.07f;
                        // aleta en plano radial
                        var p0 = new Vector3(0f, 0f, z - 0.085f); var p1 = d * (r * 1.35f) + new Vector3(0f, 0f, z + 0.01f); var p2 = new Vector3(0f, 0f, z + 0.085f);
                        c.Barra(Mat.Acento, d * (r * 0.3f) + p0, p1, 0.011f, 5);
                        c.Barra(Mat.Acento, p1, d * (r * 0.3f) + p2, 0.011f, 5);
                        c.Barra(Mat.Acento, d * (r * 0.7f) + new Vector3(0f, 0f, z - 0.045f), d * (r * 0.7f) + new Vector3(0f, 0f, z + 0.045f), 0.022f, 4);
                    });
                    break;
                case "mangual":
                {
                    var a = new Vector3(0f, 0f, l * 0.62f);
                    var bola = new Vector3(0f, -l * 0.30f, l * 0.98f);
                    c.Cilindro(Mat.Metal, a, 0.030f, 0.055f, Eje.Z, 10);
                    int n = 9;
                    c.Repetir(n, i =>
                    {
                        float t = (i + 0.5f) / (n + 0.6f);
                        var p = Vector3.Lerp(a, bola, t); p.y += Mathf.Sin(t * Mathf.PI) * 0.07f;
                        c.Anillo(Mat.Metal, p, 0.024f, 0.010f, i % 2 == 0 ? Eje.X : Eje.Y, 10, 4);
                    });
                    Bola(c, bola, r, puas);
                    boca = bola;
                    break;
                }
                case "estrella":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l - r * 1.3f), 0.032f, 0.07f, Eje.Z, 10);
                    Bola(c, new Vector3(0f, 0f, l - 0.02f), r, puas);
                    break;
                case "guerra":
                {
                    float z = l - 0.05f;
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, z), new Vector3(0.055f, 0.070f, 0.085f), 0.008f);
                    c.Caja(Mat.Acento, new Vector3(0f, 0.070f, z), new Vector3(0.055f, 0.080f, 0.075f), 0.008f);
                    c.Caja(Mat.Metal, new Vector3(0f, 0.125f, z), new Vector3(0.075f, 0.032f, 0.095f), 0.006f);
                    c.Simetrico(s => c.Simetrico(t => c.Cono(Mat.Acero, new Vector3(s * 0.022f, 0.153f, z + t * 0.028f), 0.014f, 0f, 0.028f, Eje.Y, 4)));
                    c.Perfil(Mat.Acento, new[] { new Vector2(z - 0.032f, -0.030f), new Vector2(z + 0.032f, -0.030f), new Vector2(z + 0.006f, -0.130f), new Vector2(z - 0.065f, -0.210f), new Vector2(z - 0.028f, -0.115f) }, 0.028f);
                    boca = new Vector3(0f, 0.13f, z);
                    break;
                }
                case "almadena":
                {
                    float z = l - r;
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, z), r, r * 3.6f, Eje.Y, 8);
                    c.Simetrico(s => c.Cilindro(Mat.Acero, new Vector3(0f, s * r * 1.95f, z), r * 1.14f, r * 0.45f, Eje.Y, 8));
                    c.Simetrico(s => c.Anillo(Mat.MetalOscuro, new Vector3(0f, s * r * 1.0f, z), r * 1.02f, r * 0.22f, Eje.Y, 8, 4));
                    boca = new Vector3(0f, r * 2.2f, z);
                    break;
                }
                case "tonfa":
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, l * 0.5f), r, l, Eje.Z, 12);
                    c.Esfera(Mat.Acento, new Vector3(0f, 0f, l), r, 12, 6);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 0.075f, l * 0.24f), r * 0.9f, 0.15f, Eje.Y, 10);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.155f, l * 0.24f), r * 1.25f, 0.03f, Eje.Y, 10);
                    c.Repetir(3, i => c.Anillo(Mat.Acero, new Vector3(0f, 0f, l * (0.55f + i * 0.14f)), r * 1.02f, 0.012f, Eje.Z, 12, 4));
                    break;
                default: // garrote
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 9, new Vector2(0.025f, l * 0.35f), new Vector2(r * 0.55f, l * 0.6f), new Vector2(r * 1.25f, l * 0.78f), new Vector2(r * 1.05f, l * 0.87f), new Vector2(r * 1.4f, l * 0.95f), new Vector2(r * 0.7f, l * 1.04f), new Vector2(0f, l * 1.05f));
                    c.Repetir(9, i =>
                    {
                        float g = i * 2.4f; float z = l * (0.62f + 0.4f * ((i * 5) % 9) / 9f);
                        float radio = z < l * 0.78f ? r * 0.7f : r * 1.05f;
                        c.Esfera(Mat.MaderaOscura, new Vector3(Mathf.Cos(g) * radio, Mathf.Sin(g) * radio, z), r * c.Rango(0.35f, 0.55f), 7, 4);
                    });
                    break;
            }
            float tope = cabeza == "bate" || cabeza == "bate_clavos" ? l * 0.31f : cabeza == "garrote" ? l * 0.37f : cabeza == "mangual" ? l * 0.62f : cabeza == "tonfa" ? l * 0.45f : l - 0.04f;
            switch (f.Texto("mango", "torneado"))
            {
                case "torneado":
                    c.Cilindro(Mat.Madera, new Vector3(0f, 0f, tope * 0.5f), 0.020f, tope, Eje.Z, 12);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 0f, l * 0.11f), 0.023f, l * 0.2f, Eje.Z, 12);
                    break;
                case "cuero":
                    c.Cilindro(Mat.Madera, new Vector3(0f, 0f, tope * 0.5f), 0.022f, tope, Eje.Z, 10);
                    c.Repetir(6, i => c.Anillo(Mat.Cuero, new Vector3(0f, 0f, 0.02f + i * 0.034f), 0.023f, 0.014f, Eje.Z, 10, 4));
                    break;
                case "metal":
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0f, tope * 0.5f), 0.018f, tope, Eje.Z, 10);
                    c.Cilindro(Mat.Cuero, new Vector3(0f, 0f, 0.11f), 0.024f, 0.2f, Eje.Z, 10);
                    c.Anillo(Mat.Laton, new Vector3(0f, 0f, 0.22f), 0.028f, 0.014f, Eje.Z, 12, 4);
                    break;
                case "nudoso":
                    c.Cable(Mat.MaderaOscura, 0.024f, 8, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.022f, tope * 0.35f), new Vector3(0f, -0.018f, tope * 0.7f), new Vector3(0f, 0f, tope + 0.02f));
                    c.Cilindro(Mat.Tela, new Vector3(0f, 0.006f, tope * 0.12f), 0.031f, tope * 0.2f, Eje.Z, 8);
                    break;
                case "goma":
                    c.Cilindro(Mat.Goma, new Vector3(0f, 0f, l * 0.13f), r * 1.15f, l * 0.24f, Eje.Z, 12);
                    c.Repetir(5, i => c.Anillo(Mat.Negro, new Vector3(0f, 0f, l * (0.04f + i * 0.045f)), r * 1.17f, 0.007f, Eje.Z, 12, 4));
                    break;
            }
            switch (f.Texto("remate", "perilla"))
            {
                case "perilla": c.Revolucion(Mat.MaderaOscura, Vector3.zero, Eje.Z, 12, new Vector2(0f, -0.030f), new Vector2(0.036f, -0.022f), new Vector2(0.036f, -0.006f), new Vector2(0.020f, 0.012f)); break;
                case "esfera": c.Esfera(Mat.Laton, new Vector3(0f, 0f, -0.022f), 0.033f, 10, 6); break;
                case "correa":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, -0.006f), 0.028f, 0.024f, Eje.Z, 10);
                    c.Anillo(Mat.Cuero, new Vector3(0f, -0.060f, -0.030f), 0.055f, 0.012f, Eje.X, 16, 5);
                    break;
                case "punta": c.Cono(Mat.MetalOscuro, new Vector3(0f, 0f, -0.050f), 0f, 0.028f, 0.10f, Eje.Z, 8); break;
                case "anillo": c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, -0.040f), 0.040f, 0.018f, Eje.X, 16, 6); break;
            }
            if (f.Si("punta"))
            {
                c.Cono(Mat.Acero, new Vector3(0f, 0f, l + 0.075f), 0.024f, 0f, 0.17f, Eje.Z, 8);
                boca = new Vector3(0f, 0f, l + 0.16f);
            }
            c.Boca(boca);
        }

        // Bola de hierro con puas repartidas (espiral de Fibonacci).
        static void Bola(ConstructorDePieza c, Vector3 p, float r, int puas)
        {
            c.Esfera(Mat.Acento, p, r, 12, 7);
            c.Repetir(puas, i =>
            {
                float y = 1f - 2f * (i + 0.5f) / puas, h = Mathf.Sqrt(1f - y * y), g = i * 2.39996f;
                var d = new Vector3(Mathf.Cos(g) * h, y, Mathf.Sin(g) * h);
                c.Revolucion(Mat.Acero, p, d, 6, new Vector2(r * 0.26f, r * 0.85f), new Vector2(0f, r * 1.75f));
            });
        }
    }
}
