using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cargas explosivas colocables. E: carga(tubos|ladrillos|mochila|conica|barril|lineal|maletin|bombona|lapa), tubos, disparador(mecha|reloj|radio|ninguno).
    [FamiliaMil("cargas_explosivas", "arrojadizas")]
    public sealed class Familia_CargasExplosivas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string carga = f.Texto("carga", "tubos");
            var cima = new Vector3(0f, 0.1f, 0f);
            if (carga == "tubos")
            {
                int n = f.Entero("tubos", 3);
                var pos = new Vector2[n];
                if (n <= 3) for (int i = 0; i < n; i++) pos[i] = new Vector2((i - (n - 1) * 0.5f) * 0.046f, 0.022f);
                else for (int i = 0; i < n; i++) { float g = i * Mathf.PI * 2f / (n - 1); pos[i] = i == n - 1 ? new Vector2(0f, 0.068f) : new Vector2(Mathf.Sin(g) * 0.046f, 0.068f + Mathf.Cos(g) * 0.046f); }
                foreach (var p in pos)
                {
                    c.Cilindro(Mat.Acento, new Vector3(p.x, p.y, 0f), 0.022f, 0.22f, Eje.Z, 10);
                    c.Cilindro(Mat.Arena, new Vector3(p.x, p.y, 0.113f), 0.018f, 0.008f, Eje.Z, 8);
                    c.Cable(Mat.Cuero, 0.003f, 5, new Vector3(p.x, p.y, 0.11f), new Vector3(p.x * 0.4f, p.y + 0.012f, 0.14f), new Vector3(0f, n > 3 ? 0.075f : 0.05f, 0.155f));
                }
                float w = n <= 3 ? n * 0.047f : 0.145f, h = n <= 3 ? 0.05f : 0.145f;
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(0f, n <= 3 ? 0.022f : 0.068f, s * 0.065f), new Vector3(w, n <= 3 ? h : h * 0.72f, 0.022f), n <= 3 ? 0.012f : 0.035f));
                cima = new Vector3(0f, n <= 3 ? 0.047f : 0.119f, 0f);
                c.Boca(new Vector3(0f, 0.05f, 0.155f));
            }
            else if (carga == "ladrillos")
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * 0.075f;
                    c.Caja(Mat.Acento, new Vector3(x, 0.025f, 0f), new Vector3(0.07f, 0.05f, 0.20f), 0.010f);
                    c.Caja(Mat.Blanco, new Vector3(x, 0.051f, 0.045f), new Vector3(0.045f, 0.004f, 0.05f));
                }
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(0f, 0.027f, s * 0.068f), new Vector3(0.232f, 0.058f, 0.020f), 0.006f));
                cima = new Vector3(0f, 0.052f, -0.015f);
                c.Cable(Mat.Rojo, 0.0045f, 6, cima, new Vector3(-0.06f, 0.085f, 0.02f), new Vector3(-0.075f, 0.055f, 0.08f));
                c.Cable(Mat.Azul, 0.0045f, 6, cima, new Vector3(0.06f, 0.085f, 0.02f), new Vector3(0.075f, 0.055f, 0.08f));
            }
            else if (carga == "mochila")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.14f, 0f), new Vector3(0.30f, 0.28f, 0.14f), 0.045f);
                c.Caja(Mat.Acento, new Vector3(0f, 0.235f, 0.015f), new Vector3(0.31f, 0.11f, 0.15f), 0.03f);
                c.Caja(Mat.Acento, new Vector3(0f, 0.09f, 0.085f), new Vector3(0.20f, 0.13f, 0.05f), 0.02f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Cuero, new Vector3(s * 0.085f, 0.20f, 0.094f), new Vector3(0.035f, 0.14f, 0.012f), 0.003f);
                    c.Caja(Mat.Laton, new Vector3(s * 0.085f, 0.155f, 0.102f), new Vector3(0.045f, 0.03f, 0.012f), 0.003f);
                    c.Cable(Mat.Cuero, 0.014f, 6, new Vector3(s * 0.09f, 0.27f, -0.06f), new Vector3(s * 0.10f, 0.20f, -0.12f), new Vector3(s * 0.10f, 0.06f, -0.11f), new Vector3(s * 0.09f, 0.03f, -0.06f));
                });
                cima = new Vector3(0f, 0.29f, 0f);
            }
            else if (carga == "conica")
            {
                c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Barra(Mat.MetalOscuro, d * 0.15f, d * 0.07f + Vector3.up * 0.15f, 0.010f, 8); c.Cilindro(Mat.MetalOscuro, d * 0.15f, 0.022f, 0.01f, Eje.Y, 8); });
                c.Revolucion(Mat.Acento, v3(0.10f), Eje.Y, 16, new Vector2(0.10f, 0f), new Vector2(0.105f, 0.02f), new Vector2(0.095f, 0.05f), new Vector2(0.038f, 0.17f), new Vector2(0.025f, 0.19f));
                c.Anillo(Mat.Amarillo, v3(0.135f), 0.095f, 0.012f, Eje.Y, 18);
                cima = v3(0.29f);
            }
            else if (carga == "barril")
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 14, new Vector2(0.085f, 0f), new Vector2(0.11f, 0.07f), new Vector2(0.11f, 0.17f), new Vector2(0.085f, 0.24f));
                c.Repetir(4, i => c.Anillo(Mat.MetalOscuro, v3(i == 0 ? 0.015f : i == 1 ? 0.07f : i == 2 ? 0.17f : 0.225f), i == 0 || i == 3 ? 0.092f : 0.111f, 0.013f, Eje.Y, 16));
                c.Caja(Mat.Negro, new Vector3(0f, 0.12f, 0.11f), new Vector3(0.06f, 0.06f, 0.006f), 0f, new Vector3(0f, 0f, 45f));
                cima = v3(0.24f);
            }
            else if (carga == "lineal")
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.012f, 0f), new Vector3(0.07f, 0.024f, 0.90f), 0.006f);
                for (int i = 0; i < 6; i++)
                {
                    float z = -0.37f + i * 0.148f;
                    c.Caja(Mat.Acento, new Vector3(0f, 0.052f, z), new Vector3(0.085f, 0.056f, 0.12f), 0.014f);
                    c.Caja(Mat.Negro, new Vector3(0f, 0.055f, z), new Vector3(0.095f, 0.066f, 0.022f), 0.004f);
                }
                c.Cable(Mat.Rojo, 0.006f, 6, new Vector3(0.02f, 0.082f, -0.40f), new Vector3(-0.02f, 0.10f, -0.22f), new Vector3(0.02f, 0.09f, 0.08f), new Vector3(-0.02f, 0.10f, 0.25f), new Vector3(0f, 0.082f, 0.40f));
                cima = new Vector3(0f, 0.08f, -0.37f);
            }
            else if (carga == "maletin")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.04f, 0f), new Vector3(0.36f, 0.08f, 0.24f), 0.018f);
                var tapa = new Vector3(0f, 0.19f, -0.155f);
                c.Caja(Mat.Acento, tapa, new Vector3(0.36f, 0.235f, 0.035f), 0.012f, new Vector3(-14f, 0f, 0f));
                c.Caja(Mat.Negro, tapa + new Vector3(0f, 0f, 0.019f), new Vector3(0.31f, 0.19f, 0.008f), 0f, new Vector3(-14f, 0f, 0f));
                c.Caja(Mat.LuzRoja, tapa + new Vector3(0f, 0.035f, 0.026f), new Vector3(0.15f, 0.05f, 0.008f), 0f, new Vector3(-14f, 0f, 0f));
                c.Repetir(4, i => c.Cilindro(Mat.Arena, new Vector3(-0.11f, 0.092f, -0.07f + i * 0.047f), 0.019f, 0.11f, Eje.X, 10));
                c.Repetir(9, i => c.Caja(Mat.Metal, new Vector3(0.045f + (i % 3) * 0.045f, 0.086f, -0.04f + (i / 3) * 0.045f), new Vector3(0.03f, 0.014f, 0.03f), 0.004f));
                c.Cable(Mat.Rojo, 0.004f, 6, new Vector3(-0.055f, 0.095f, -0.04f), new Vector3(0f, 0.13f, -0.06f), new Vector3(0.05f, 0.09f, -0.05f));
                c.Cable(Mat.Metal, 0.008f, 6, new Vector3(-0.05f, 0.04f, 0.12f), new Vector3(-0.04f, 0.04f, 0.15f), new Vector3(0.04f, 0.04f, 0.15f), new Vector3(0.05f, 0.04f, 0.12f));
                cima = new Vector3(0.09f, 0.093f, 0.05f);
            }
            else if (carga == "bombona")
            {
                c.Revolucion(Mat.Acento, Vector3.zero, Eje.Y, 14, new Vector2(0.075f, 0f), new Vector2(0.09f, 0.03f), new Vector2(0.09f, 0.30f), new Vector2(0.07f, 0.35f), new Vector2(0.025f, 0.37f));
                c.Cilindro(Mat.Laton, v3(0.385f), 0.022f, 0.05f, Eje.Y, 8);
                c.Anillo(Mat.MetalOscuro, v3(0.43f), 0.055f, 0.012f, Eje.Y, 14);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.055f, 0.355f, 0f), new Vector3(s * 0.055f, 0.43f, 0f), 0.007f, 6));
                c.Caja(Mat.Arena, new Vector3(0f, 0.16f, 0.10f), new Vector3(0.11f, 0.14f, 0.05f), 0.012f);
                c.Simetrico(s => c.Anillo(Mat.Negro, v3(0.16f + s * 0.045f), 0.098f, 0.02f, Eje.Y, 16));
                c.Cable(Mat.Rojo, 0.005f, 6, new Vector3(0f, 0.23f, 0.11f), new Vector3(0.06f, 0.30f, 0.10f), new Vector3(0.02f, 0.385f, 0.02f));
                cima = new Vector3(0f, 0.22f, 0.11f);
            }
            else // lapa magnetica
            {
                c.Cilindro(Mat.MetalOscuro, v3(0.018f), 0.12f, 0.036f, Eje.Y, 18);
                c.Cupula(Mat.Acento, v3(0.036f), 0.105f, 0.065f, 18, 4);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; var d = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)); c.Caja(Mat.Metal, d * 0.13f + v3(0.015f), new Vector3(0.055f, 0.030f, 0.045f), 0.008f, new Vector3(0f, i * 60f, 0f)); c.Cilindro(Mat.Rojo, d * 0.135f + v3(0.033f), 0.012f, 0.01f, Eje.Y, 8); });
                cima = v3(0.098f);
            }

            string disp = f.Texto("disparador", "ninguno");
            if (disp == "mecha")
            {
                c.Cilindro(Mat.Laton, cima + v3(0.006f), 0.016f, 0.016f, Eje.Y, 8);
                c.Cable(Mat.Cuero, 0.006f, 6, cima, cima + new Vector3(0.01f, 0.05f, 0f), cima + new Vector3(0.05f, 0.07f, 0f), cima + new Vector3(0.075f, 0.045f, 0f), cima + new Vector3(0.10f, 0.075f, 0f));
                c.Esfera(Mat.LuzAmbar, cima + new Vector3(0.10f, 0.078f, 0f), 0.016f, 8, 4);
                c.Repetir(5, i => { float g = i * Mathf.PI * 0.4f; c.Barra(Mat.LuzAmbar, cima + new Vector3(0.10f, 0.078f, 0f), cima + new Vector3(0.10f + Mathf.Cos(g) * 0.035f, 0.078f + Mathf.Sin(g) * 0.035f, 0f), 0.003f, 5); });
            }
            else if (disp == "reloj")
            {
                var p = cima + v3(0.035f);
                c.Caja(Mat.MetalOscuro, cima + v3(0.006f), new Vector3(0.055f, 0.014f, 0.04f), 0.004f);
                c.Cilindro(Mat.Metal, p, 0.038f, 0.028f, Eje.Z, 16);
                c.Cilindro(Mat.Blanco, p + new Vector3(0f, 0f, 0.015f), 0.031f, 0.004f, Eje.Z, 16);
                c.Barra(Mat.Negro, p + new Vector3(0f, 0f, 0.019f), p + new Vector3(0f, 0.025f, 0.019f), 0.003f, 5);
                c.Barra(Mat.Negro, p + new Vector3(0f, 0f, 0.019f), p + new Vector3(0.018f, -0.006f, 0.019f), 0.003f, 5);
                c.Simetrico(s => c.Esfera(Mat.Laton, p + new Vector3(s * 0.028f, 0.035f, 0f), 0.015f, 8, 4));
            }
            else if (disp == "radio")
            {
                c.Caja(Mat.Gris, cima + v3(0.018f), new Vector3(0.075f, 0.036f, 0.055f), 0.008f);
                c.Barra(Mat.MetalOscuro, cima + new Vector3(0.025f, 0.03f, -0.015f), cima + new Vector3(0.03f, 0.15f, -0.015f), 0.004f, 6);
                c.Esfera(Mat.LuzRoja, cima + new Vector3(-0.018f, 0.039f, 0f), 0.009f, 8, 4);
                c.Caja(Mat.LuzVerde, cima + new Vector3(0.008f, 0.038f, 0.01f), new Vector3(0.022f, 0.006f, 0.014f), 0.001f);
            }
        }
        static Vector3 v3(float y) => new Vector3(0f, y, 0f);
    }
}
