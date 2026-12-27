using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Faroles, bengalas y lamparas. E: tipo(queroseno|camping|bengala|antorcha|poste|tripode|reflector|quimicas|velas|caja), faroles(1..2), estaca.
    [FamiliaMil("faroles_y_bengalas", "desplegables")]
    public sealed class Familia_FarolesYBengalas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "queroseno");
            var color = Mat.Acento;
            var luz = f.Texto("luz", "LuzAmbar") == "LuzRoja" ? Mat.LuzRoja : f.Texto("luz", "LuzAmbar") == "LuzCian" ? Mat.LuzCian : f.Texto("luz", "LuzAmbar") == "LuzVerde" ? Mat.LuzVerde : Mat.LuzAmbar;

            Grupo Brillo(string n, Vector3 p, Mov m) => c.NuevoGrupo(n, p, m);
            void Llama(Vector3 b, float r, float alto, Mov mov, string n, Mat m)
            {
                var g = Brillo(n, b, mov);
                c.En(g, () =>
                {
                    c.Revolucion(m, b, Eje.Y, 8, new Vector2(0f, 0f), new Vector2(r, alto * 0.28f), new Vector2(r * 0.55f, alto * 0.6f), new Vector2(0f, alto));
                    c.Cono(Mat.Blanco, b + Vector3.up * alto * 0.3f, r * 0.45f, 0f, alto * 0.45f, Eje.Y, 6);
                });
            }
            // farol clasico apoyado (o colgado) en 'b'
            void Farol(Vector3 b)
            {
                c.Revolucion(color, b, Eje.Y, 12, new Vector2(0.085f, 0f), new Vector2(0.095f, 0.02f), new Vector2(0.095f, 0.07f), new Vector2(0.05f, 0.095f), new Vector2(0f, 0.095f));
                c.Revolucion(luz, b, Eje.Y, 10, new Vector2(0.04f, 0.095f), new Vector2(0.066f, 0.16f), new Vector2(0.04f, 0.25f), new Vector2(0f, 0.25f));
                c.Revolucion(color, b, Eje.Y, 12, new Vector2(0f, 0.245f), new Vector2(0.075f, 0.255f), new Vector2(0.035f, 0.3f), new Vector2(0.045f, 0.33f), new Vector2(0f, 0.34f));
                c.Simetrico(s => c.Cable(color, 0.011f, 5, b + new Vector3(s * 0.08f, 0.07f, 0f), b + new Vector3(s * 0.105f, 0.17f, 0f), b + new Vector3(s * 0.065f, 0.27f, 0f)));
                c.Cable(Mat.Acero, 0.006f, 5, b + new Vector3(-0.07f, 0.265f, 0f), b + new Vector3(-0.055f, 0.4f, 0f), b + new Vector3(0f, 0.43f, 0f), b + new Vector3(0.055f, 0.4f, 0f), b + new Vector3(0.07f, 0.265f, 0f));
                c.Cilindro(Mat.Laton, b + new Vector3(0.102f, 0.05f, 0f), 0.02f, 0.025f, Eje.X, 8);
            }

            if (tipo == "queroseno") Farol(Vector3.zero);
            else if (tipo == "camping")
            {
                c.Cilindro(color, new Vector3(0f, 0.04f, 0f), 0.1f, 0.08f, Eje.Y, 8);
                c.Cilindro(luz, new Vector3(0f, 0.18f, 0f), 0.072f, 0.21f, Eje.Y, 12);
                c.Repetir(4, i => { float a = i * Mathf.PI * 0.5f + 0.6f; var d = new Vector3(Mathf.Cos(a) * 0.083f, 0f, Mathf.Sin(a) * 0.083f); c.Barra(color, d + Vector3.up * 0.07f, d + Vector3.up * 0.3f, 0.012f, 6); });
                c.Revolucion(color, Vector3.zero, Eje.Y, 8, new Vector2(0.105f, 0.29f), new Vector2(0.1f, 0.34f), new Vector2(0.05f, 0.37f), new Vector2(0f, 0.37f));
                c.Cable(Mat.MetalOscuro, 0.01f, 6, new Vector3(-0.09f, 0.33f, 0f), new Vector3(-0.07f, 0.45f, 0f), new Vector3(0.07f, 0.45f, 0f), new Vector3(0.09f, 0.33f, 0f));
                c.Caja(Mat.Negro, new Vector3(0f, 0.04f, 0.1f), new Vector3(0.045f, 0.035f, 0.02f), 0.006f);
            }
            else if (tipo == "bengala")
            {
                var a = new Vector3(0f, 0.025f, -0.17f); var d = new Vector3(0f, 0.5f, 0.87f);
                c.Barra(Mat.Negro, a, a + d * 0.09f, 0.027f, 8);
                c.Barra(color, a + d * 0.09f, a + d * 0.32f, 0.024f, 8);
                c.Barra(Mat.Blanco, a + d * 0.17f, a + d * 0.22f, 0.0255f, 8);
                c.Barra(Mat.MetalOscuro, a + d * 0.32f, a + d * 0.35f, 0.018f, 8);
                c.Simetrico(s => c.Caja(Mat.Hormigon, new Vector3(s * 0.05f, 0.05f, 0.05f), new Vector3(0.06f, 0.1f, 0.08f), 0.02f));
                Llama(a + d * 0.35f, 0.055f, 0.22f, Mov.Oculta, "Llama", Mat.LuzRoja);
                if (f.Si("repuestos")) c.Repetir(3, i => { float x = 0.14f + i * 0.055f; c.Barra(color, new Vector3(x, 0.024f, -0.14f), new Vector3(x, 0.024f, 0.14f), 0.024f, 8); c.Barra(Mat.Negro, new Vector3(x, 0.024f, 0.14f), new Vector3(x, 0.024f, 0.19f), 0.026f, 8); });
            }
            else if (tipo == "antorcha")
            {
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Barra(Mat.MetalOscuro, d * 0.25f, Vector3.up * 0.28f, 0.022f, 6); });
                c.Barra(Mat.Madera, new Vector3(0f, 0.16f, 0f), new Vector3(0f, 1.2f, 0f), 0.038f, 8);
                c.Cono(Mat.Tela, new Vector3(0f, 1.27f, 0f), 0.055f, 0.085f, 0.18f, Eje.Y, 10);
                c.Repetir(3, i => c.Cilindro(color, new Vector3(0f, 1.21f + i * 0.06f, 0f), 0.069f + i * 0.01f, 0.018f, Eje.Y, 10));
                Llama(new Vector3(0f, 1.36f, 0f), 0.15f, 0.48f, Mov.Oculta, "Llama", Mat.Naranja);
            }
            else if (tipo == "poste")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), 0.19f, 0.1f, Eje.Y, 10);
                c.Barra(Mat.MaderaOscura, new Vector3(0f, 0f, 0f), new Vector3(0f, 1.9f, 0f), 0.05f, 8);
                int n = f.Entero("faroles", 1);
                for (int i = 0; i < n; i++)
                {
                    float s = i == 0 ? 1f : -1f;
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.82f, 0f), new Vector3(s * 0.45f, 1.82f, 0f), 0.022f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.55f, 0f), new Vector3(s * 0.28f, 1.82f, 0f), 0.018f, 6);
                    Farol(new Vector3(s * 0.4f, 1.36f, 0f));
                }
            }
            else if (tipo == "tripode")
            {
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f - Mathf.PI / 2f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); c.Barra(Mat.MetalOscuro, d * 0.5f, Vector3.up * 0.62f, 0.028f, 7); });
                c.Barra(Mat.Metal, new Vector3(0f, 0.55f, 0f), new Vector3(0f, 1.55f, 0f), 0.028f, 8);
                c.Barra(Mat.Metal, new Vector3(-0.3f, 1.55f, 0f), new Vector3(0.3f, 1.55f, 0f), 0.028f, 8);
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * 0.3f, 1.74f, 0f);
                    c.Caja(color, p, new Vector3(0.48f, 0.36f, 0.2f), 0.06f);
                    c.Caja(Mat.Blanco, p + Vector3.forward * 0.102f, new Vector3(0.39f, 0.27f, 0.012f));
                    var g = c.NuevoGrupo(s < 0f ? "LuzIzq" : "LuzDer", p, Mov.Muestra);
                    c.En(g, () => c.Caja(luz, p + Vector3.forward * 0.112f, new Vector3(0.4f, 0.28f, 0.014f)));
                });
                c.Cable(Mat.Negro, 0.014f, 5, new Vector3(0f, 1.5f, -0.04f), new Vector3(0.08f, 0.9f, -0.08f), new Vector3(0.1f, 0.03f, -0.3f));
            }
            else if (tipo == "reflector")
            {
                c.Caja(color, new Vector3(0f, 0.09f, 0f), new Vector3(0.22f, 0.18f, 0.3f), 0.04f);
                c.Revolucion(color, new Vector3(0f, 0.3f, 0f), Eje.Z, 14, new Vector2(0f, -0.14f), new Vector2(0.08f, -0.11f), new Vector2(0.15f, 0.11f), new Vector2(0.165f, 0.16f), new Vector2(0f, 0.16f));
                c.Cilindro(luz, new Vector3(0f, 0.3f, 0.166f), 0.135f, 0.014f, Eje.Z, 14);
                c.Cable(Mat.Negro, 0.024f, 7, new Vector3(0f, 0.38f, -0.09f), new Vector3(0f, 0.52f, -0.08f), new Vector3(0f, 0.53f, 0.07f), new Vector3(0f, 0.43f, 0.08f));
                c.Caja(Mat.Rojo, new Vector3(0.115f, 0.09f, 0.05f), new Vector3(0.02f, 0.05f, 0.07f), 0.006f);
            }
            else if (tipo == "quimicas")
            {
                c.Cilindro(Mat.Gris, new Vector3(0f, 0.015f, 0f), 0.13f, 0.03f, Eje.Y, 10);
                var p = new[] { new Vector3(-0.3f, 0.025f, 0.08f), new Vector3(-0.08f, 0.04f, 0.2f), new Vector3(0.16f, 0.025f, -0.18f), new Vector3(0.3f, 0.025f, 0.1f) };
                var q = new[] { new Vector3(-0.16f, 0.025f, -0.16f), new Vector3(0.18f, 0.04f, 0.2f), new Vector3(0.31f, 0.025f, -0.06f), new Vector3(0.14f, 0.025f, 0.27f) };
                for (int i = 0; i < p.Length; i++) { var d = (q[i] - p[i]).normalized; c.Barra(luz, p[i], q[i], 0.023f, 7); c.Barra(color, p[i] - d * 0.04f, p[i], 0.027f, 7); c.Barra(color, q[i], q[i] + d * 0.025f, 0.027f, 7); }
                c.Repetir(3, i => { float a = i * Mathf.PI * 2f / 3f; var b = new Vector3(Mathf.Cos(a) * 0.05f, 0.02f, Mathf.Sin(a) * 0.05f); var t = new Vector3(b.x * 2.4f, 0.3f, b.z * 2.4f); c.Barra(luz, b, t, 0.022f, 7); c.Barra(color, t, t + (t - b).normalized * 0.05f, 0.027f, 7); });
            }
            else if (tipo == "velas")
            {
                c.Cilindro(color, new Vector3(0f, 0.012f, 0f), 0.2f, 0.024f, Eje.Y, 14);
                var p = new[] { new Vector3(-0.08f, 0.02f, 0.02f), new Vector3(0.06f, 0.02f, -0.07f), new Vector3(0.08f, 0.02f, 0.08f) };
                var al = new[] { 0.28f, 0.19f, 0.11f };
                for (int i = 0; i < 3; i++)
                {
                    c.Cilindro(Mat.Blanco, p[i] + Vector3.up * al[i] * 0.5f, 0.038f, al[i], Eje.Y, 10);
                    c.Cilindro(Mat.Blanco, p[i] + new Vector3(0.03f, al[i] - 0.04f, 0.015f), 0.012f, 0.07f, Eje.Y, 6);
                    c.Barra(Mat.Negro, p[i] + Vector3.up * al[i], p[i] + Vector3.up * (al[i] + 0.025f), 0.006f, 5);
                    Llama(p[i] + Vector3.up * (al[i] + 0.015f), 0.022f, 0.08f, Mov.Oculta, "Llama" + i, Mat.Naranja);
                }
                c.Cable(color, 0.014f, 5, new Vector3(-0.19f, 0.02f, 0f), new Vector3(-0.27f, 0.06f, 0f), new Vector3(-0.26f, 0.11f, 0f), new Vector3(-0.19f, 0.03f, 0f));
            }
            else // caja de bengalas
            {
                c.Caja(Mat.Madera, new Vector3(0f, 0.02f, 0f), new Vector3(0.6f, 0.04f, 0.4f), 0.008f);
                c.Simetrico(s => { c.Caja(Mat.Madera, new Vector3(0f, 0.13f, s * 0.19f), new Vector3(0.6f, 0.22f, 0.03f), 0.008f); c.Caja(Mat.Madera, new Vector3(s * 0.285f, 0.13f, 0f), new Vector3(0.03f, 0.22f, 0.35f), 0.008f); });
                c.Caja(Mat.Amarillo, new Vector3(0f, 0.13f, 0.21f), new Vector3(0.3f, 0.11f, 0.012f));
                for (int i = 0; i < 10; i++)
                {
                    float x = -0.2f + (i % 5) * 0.1f, z = i < 5 ? -0.08f : 0.08f, al = c.Rango(0.36f, 0.45f);
                    c.Cilindro(color, new Vector3(x, al * 0.5f + 0.03f, z), 0.032f, al, Eje.Y, 7);
                    c.Cilindro(Mat.Negro, new Vector3(x, al + 0.05f, z), 0.035f, 0.05f, Eje.Y, 7);
                }
                var tapa = c.NuevoGrupo("Tapa", new Vector3(0f, 0.24f, -0.2f), Mov.Rota, Vector3.right, 60f);
                c.En(tapa, () => c.Caja(Mat.Madera, new Vector3(0f, 0.43f, -0.29f), new Vector3(0.62f, 0.42f, 0.03f), 0.008f, new Vector3(-25f, 0f, 0f)));
            }

            if (f.Si("estaca"))
            {
                c.Barra(Mat.Metal, new Vector3(-0.2f, 0f, 0f), new Vector3(-0.2f, 0.66f, 0f), 0.016f, 6);
                c.Cable(Mat.Metal, 0.012f, 5, new Vector3(-0.2f, 0.65f, 0f), new Vector3(-0.08f, 0.7f, 0f), new Vector3(0f, 0.62f, 0f), new Vector3(0f, 0.43f, 0f));
            }
            if (f.Si("bidon"))
            {
                var p = new Vector3(0.24f, 0.11f, -0.04f);
                c.Caja(Mat.Rojo, p, new Vector3(0.14f, 0.22f, 0.22f), 0.035f);
                c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.13f, 0.06f), 0.025f, 0.05f, Eje.Y, 8);
                c.Cable(Mat.Rojo, 0.015f, 6, p + new Vector3(0f, 0.1f, 0f), p + new Vector3(0f, 0.16f, -0.02f), p + new Vector3(0f, 0.1f, -0.08f));
            }
        }
    }
}
