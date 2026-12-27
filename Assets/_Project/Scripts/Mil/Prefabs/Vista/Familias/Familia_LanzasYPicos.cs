using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzas, picos, tridentes y barretas (asta sobre Z). E: cabeza(hoja|tridente|pico|barreta|alabarda|arpon|jabalina|horca|guja),
    // asta(madera|bambu|metal|barra|corta|listada), adorno(ninguno|penacho|aletas|soga|banderin|cruceta), regaton(punta|bola|taco|pala|ninguno|anillo).
    [FamiliaMil("lanzas_y_picos", "cuerpo_a_cuerpo")]
    public sealed class Familia_LanzasYPicos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float l = f.Num("largo", 1.8f), k = f.Num("cabeza_tam", 1f);
            string cabeza = f.Texto("cabeza", "hoja");
            float punta = l;
            Vector2 P(float z, float y) => new Vector2(l + z * k, y * k);
            void Pl(Mat mat, float g, params Vector2[] p) => c.Perfil(mat, p, g);
            Vector3 V(float z, float y) => new Vector3(0f, y * k, l + z * k);
            switch (cabeza)
            {
                case "hoja":
                    c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Z, 10, new Vector2(0.030f, l - 0.08f), new Vector2(0.022f, l + 0.06f * k));
                    Pl(Mat.Acero, 0.016f, P(0.04f, 0f), P(0.11f, 0.095f), P(0.19f, 0.115f), P(0.46f, 0f), P(0.19f, -0.115f), P(0.11f, -0.095f));
                    Pl(Mat.Metal, 0.030f, P(0.05f, 0f), P(0.15f, 0.022f), P(0.40f, 0f), P(0.15f, -0.022f));
                    c.Repetir(2, i => c.Anillo(Mat.Laton, new Vector3(0f, 0f, l - 0.06f + i * 0.07f), 0.030f, 0.014f, Eje.Z, 12, 5));
                    punta = l + 0.46f * k;
                    break;
                case "tridente":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l - 0.03f), 0.030f, 0.10f, Eje.Z, 10);
                    c.Cable(Mat.Acento, 0.018f, 8, V(0.14f, 0.170f), V(0.03f, 0.150f), V(0f, 0.05f), V(0f, -0.05f), V(0.03f, -0.150f), V(0.14f, -0.170f));
                    c.Barra(Mat.Acento, V(0f, 0f), V(0.30f, 0f), 0.018f, 8);
                    c.Simetrico(s => c.Revolucion(Mat.Acero, V(0.13f, s * 0.170f), Eje.Z, 6, new Vector2(0.022f, 0f), new Vector2(0.040f, 0.04f), new Vector2(0f, 0.20f * k)));
                    c.Revolucion(Mat.Acero, V(0.28f, 0f), Eje.Z, 6, new Vector2(0.022f, 0f), new Vector2(0.044f, 0.04f), new Vector2(0f, 0.22f * k));
                    punta = l + 0.5f * k;
                    break;
                case "pico":
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0f, l - 0.01f), new Vector3(0.060f, 0.080f, 0.085f), 0.010f);
                    Pl(Mat.Acento, 0.038f, P(-0.038f, 0.030f), P(0.038f, 0.030f), P(0.016f, 0.17f), P(-0.060f, 0.28f), P(-0.150f, 0.34f), P(-0.070f, 0.22f), P(-0.040f, 0.13f));
                    Pl(Mat.Acento, 0.038f, P(-0.038f, -0.030f), P(0.038f, -0.030f), P(0.022f, -0.17f), P(-0.035f, -0.27f), P(-0.100f, -0.31f), P(-0.140f, -0.25f), P(-0.050f, -0.15f));
                    c.Simetrico(s => c.Anillo(Mat.Laton, new Vector3(0f, 0f, l - 0.01f + s * 0.05f), 0.031f, 0.012f, Eje.Z, 10, 4));
                    c.Caja(Mat.Acero, V(-0.118f, -0.285f), new Vector3(0.052f, 0.012f, 0.085f) * k, 0.002f, new Vector3(-48f, 0f, 0f));
                    punta = l + 0.04f;
                    break;
                case "barreta":
                    c.Cable(Mat.Acento, 0.022f, 8, V(-0.02f, 0f), V(0.09f, 0.015f), V(0.14f, 0.075f), V(0.13f, 0.145f), V(0.07f, 0.180f), V(-0.01f, 0.165f));
                    Pl(Mat.Acero, 0.040f, P(-0.005f, 0.186f), P(-0.015f, 0.146f), P(-0.095f, 0.135f));
                    punta = l + 0.15f * k;
                    break;
                case "alabarda":
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0f, l - 0.02f), 0.028f, 0.30f * k, Eje.Z, 10);
                    Pl(Mat.Acento, 0.018f, P(-0.09f, 0.02f), P(0.07f, 0.02f), P(0.06f, 0.09f), P(0.16f, 0.22f), P(-0.19f, 0.22f), P(-0.08f, 0.09f));
                    Pl(Mat.Acero, 0.010f, P(-0.19f, 0.22f), P(0.16f, 0.22f), P(0.09f, 0.275f), P(-0.02f, 0.295f), P(-0.13f, 0.27f));
                    Pl(Mat.Metal, 0.018f, P(-0.04f, -0.02f), P(0.05f, -0.02f), P(0.00f, -0.08f), P(-0.11f, -0.18f), P(-0.05f, -0.07f));
                    c.Revolucion(Mat.Acero, new Vector3(0f, 0f, l + 0.1f * k), Eje.Z, 6, new Vector2(0.020f, 0f), new Vector2(0.030f, 0.05f), new Vector2(0f, 0.34f * k));
                    punta = l + 0.44f * k;
                    break;
                case "arpon":
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0f, l + 0.10f * k), 0.016f, 0.30f * k, Eje.Z, 8);
                    c.Revolucion(Mat.Acero, V(0.22f, 0f), Eje.Z, 4, new Vector2(0.018f, 0f), new Vector2(0.052f * k, 0.03f), new Vector2(0f, 0.17f * k));
                    c.Repetir(3, i => c.Simetrico(s => Pl(Mat.Acero, 0.010f, P(0.02f + i * 0.09f, s * 0.014f), P(0.08f + i * 0.09f, s * 0.010f), P(-0.02f + i * 0.09f, s * 0.090f))));
                    punta = l + 0.39f * k;
                    break;
                case "jabalina":
                    c.Revolucion(Mat.Acento, Vector3.zero, Eje.Z, 8, new Vector2(0.016f, l - 0.02f), new Vector2(0.009f, l + 0.30f * k));
                    c.Revolucion(Mat.Acero, Vector3.zero, Eje.Z, 4, new Vector2(0.009f, l + 0.30f * k), new Vector2(0.028f, l + 0.34f * k), new Vector2(0f, l + 0.46f * k));
                    punta = l + 0.46f * k;
                    break;
                case "horca":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l - 0.01f), 0.028f, 0.09f, Eje.Z, 10);
                    c.Barra(Mat.MetalOscuro, V(0.02f, -0.19f), V(0.02f, 0.19f), 0.018f, 8);
                    c.Repetir(4, i =>
                    {
                        float y = -0.185f + i * 0.1233f;
                        c.Cable(Mat.Acero, 0.012f, 6, V(0.02f, y), V(0.16f, y), V(0.28f, y + 0.040f), V(0.38f, y + 0.095f));
                    });
                    punta = l + 0.38f * k;
                    break;
                default: // guja
                    c.Cilindro(Mat.Laton, new Vector3(0f, 0f, l), 0.034f, 0.05f, Eje.Z, 10);
                    Pl(Mat.Acero, 0.010f, P(0.02f, -0.03f), P(0.20f, -0.06f), P(0.38f, -0.035f), P(0.52f, 0.045f), P(0.60f, 0.16f), P(0.46f, 0.09f), P(0.30f, 0.045f), P(0.02f, 0.035f));
                    Pl(Mat.Metal, 0.020f, P(0.02f, -0.005f), P(0.30f, 0.005f), P(0.46f, 0.070f), P(0.30f, 0.045f), P(0.02f, 0.035f));
                    punta = l + 0.6f * k;
                    break;
            }
            string asta = f.Texto("asta", "madera");
            switch (asta)
            {
                case "madera": c.Cilindro(Mat.Madera, new Vector3(0f, 0f, l * 0.5f), 0.022f, l, Eje.Z, 10); break;
                case "bambu":
                    c.Cilindro(Mat.Arena, new Vector3(0f, 0f, l * 0.5f), 0.021f, l, Eje.Z, 10);
                    c.Repetir(6, i => c.Anillo(Mat.MaderaOscura, new Vector3(0f, 0f, l * (0.08f + i * 0.165f)), 0.023f, 0.012f, Eje.Z, 10, 4));
                    break;
                case "metal":
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, l * 0.5f), 0.019f, l, Eje.Z, 10);
                    c.Cilindro(Mat.Goma, new Vector3(0f, 0f, l * 0.35f), 0.025f, l * 0.18f, Eje.Z, 10);
                    break;
                case "barra":
                    c.Cilindro(Mat.Acento, new Vector3(0f, 0f, l * 0.5f), 0.022f, l, Eje.Z, 6);
                    c.Cilindro(Mat.Goma, new Vector3(0f, 0f, l * 0.24f), 0.028f, l * 0.22f, Eje.Z, 10);
                    break;
                case "corta":
                    c.Revolucion(Mat.Madera, Vector3.zero, Eje.Z, 10, new Vector2(0.028f, 0f), new Vector2(0.022f, l * 0.35f), new Vector2(0.030f, l));
                    c.Cilindro(Mat.Cuero, new Vector3(0f, 0f, l * 0.16f), 0.032f, l * 0.22f, Eje.Z, 10);
                    break;
                default: // listada
                    c.Cilindro(Mat.MaderaOscura, new Vector3(0f, 0f, l * 0.5f), 0.022f, l, Eje.Z, 10);
                    c.Repetir(5, i => c.Cilindro(Mat.Laton, new Vector3(0f, 0f, l * (0.3f + i * 0.14f)), 0.025f, 0.03f, Eje.Z, 10));
                    break;
            }
            switch (f.Texto("adorno", "ninguno"))
            {
                case "penacho": c.Revolucion(Mat.Rojo, Vector3.zero, Eje.Z, 12, new Vector2(0.075f, l - 0.24f), new Vector2(0.040f, l - 0.13f), new Vector2(0.028f, l - 0.08f)); break;
                case "aletas":
                    c.Simetrico(s => c.Perfil(Mat.Rojo, new[] { new Vector2(0.02f, s * 0.012f), new Vector2(0.09f, s * 0.095f), new Vector2(0.28f, s * 0.095f), new Vector2(0.30f, s * 0.012f) }, 0.008f));
                    c.Planta(Mat.Rojo, new[] { new Vector2(0.012f, 0.02f), new Vector2(0.095f, 0.09f), new Vector2(0.095f, 0.28f), new Vector2(0.012f, 0.30f) }, 0.008f, 0f);
                    c.Planta(Mat.Rojo, new[] { new Vector2(-0.012f, 0.02f), new Vector2(-0.095f, 0.09f), new Vector2(-0.095f, 0.28f), new Vector2(-0.012f, 0.30f) }, 0.008f, 0f);
                    break;
                case "soga":
                    c.Repetir(5, i => c.Anillo(Mat.Tela, new Vector3(0f, 0f, l - 0.22f + i * 0.026f), 0.027f, 0.016f, Eje.Z, 10, 4));
                    c.Cable(Mat.Tela, 0.009f, 6, new Vector3(0f, -0.025f, l - 0.2f), new Vector3(0f, -0.17f, l - 0.45f), new Vector3(0f, -0.13f, l - 0.75f), new Vector3(0f, -0.022f, l * 0.3f));
                    break;
                case "banderin":
                    c.Perfil(Mat.Rojo, new[] { new Vector2(l - 0.08f, -0.02f), new Vector2(l - 0.08f, -0.26f), new Vector2(l - 0.42f, -0.20f), new Vector2(l - 0.28f, -0.14f), new Vector2(l - 0.42f, -0.06f), new Vector2(l - 0.38f, -0.02f) }, 0.006f);
                    break;
                case "cruceta":
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, -0.14f, l - 0.07f), new Vector3(0f, 0.14f, l - 0.07f), 0.016f, 8);
                    c.Simetrico(s => c.Esfera(Mat.Laton, new Vector3(0f, s * 0.145f, l - 0.07f), 0.026f, 8, 5));
                    break;
            }
            switch (f.Texto("regaton", "punta"))
            {
                case "punta": c.Cono(Mat.Metal, new Vector3(0f, 0f, -0.07f), 0f, 0.028f, 0.15f, Eje.Z, 8); break;
                case "bola": c.Esfera(Mat.Laton, new Vector3(0f, 0f, -0.02f), 0.040f, 10, 6); break;
                case "taco": c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0f, -0.012f), 0.038f, 0.05f, Eje.Z, 10); break;
                case "pala":
                    c.Perfil(Mat.Acero, new[] { new Vector2(0.01f, 0.024f), new Vector2(-0.07f, 0.030f), new Vector2(-0.16f, 0.055f), new Vector2(-0.16f, -0.055f), new Vector2(-0.07f, -0.030f), new Vector2(0.01f, -0.024f) }, 0.014f);
                    break;
                case "anillo": c.Anillo(Mat.MetalOscuro, new Vector3(0f, 0f, -0.055f), 0.055f, 0.022f, Eje.X, 16, 6); break;
            }
            c.Boca(new Vector3(0f, 0f, punta));
        }
    }
}
