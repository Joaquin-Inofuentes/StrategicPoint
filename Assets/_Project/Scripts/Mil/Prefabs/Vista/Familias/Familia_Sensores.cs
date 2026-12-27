using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Sensores. E: soporte(tripode|mastil|estaca|base|pilar), cabeza(camara|domo|radar|sismico|oido|baliza|laser|periscopio|meteo|parabola),
    // energia(nada|solar|bateria|generador), antenas(0..3).
    [FamiliaMil("sensores", "desplegables")]
    public sealed class Familia_Sensores : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string soporte = f.Texto("soporte", "tripode"), cabeza = f.Texto("cabeza", "camara"), energia = f.Texto("energia", "nada");
            float y = f.Num("alto", 1.2f);

            if (soporte == "tripode")
            {
                var nudo = new Vector3(0f, y - 0.16f, 0f);
                c.Repetir(3, i =>
                {
                    var pie = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 0.3f + y * 0.16f);
                    c.Barra(Mat.MetalOscuro, nudo, pie, 0.032f, 6);
                    c.Cilindro(Mat.Goma, pie + new Vector3(0f, 0.025f, 0f), 0.06f, 0.05f, Eje.Y, 8);
                    c.Barra(Mat.Metal, new Vector3(0f, y * 0.4f, 0f), (nudo + pie) * 0.5f, 0.014f, 5);
                });
                c.Cilindro(Mat.Metal, new Vector3(0f, y - 0.13f, 0f), 0.045f, 0.3f, Eje.Y, 8);
                c.Barra(Mat.Metal, new Vector3(0f, y * 0.38f, 0f), nudo, 0.022f, 6);
            }
            else if (soporte == "mastil")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.08f, 0f), new Vector3(0.56f, 0.16f, 0.56f), 0.045f);
                c.Cono(Mat.Metal, new Vector3(0f, y * 0.5f, 0f), 0.07f, 0.045f, y - 0.05f, Eje.Y, 8);
                c.Repetir(3, i => c.Anillo(Mat.MetalOscuro, new Vector3(0f, y * (0.25f + 0.22f * i), 0f), 0.04f, 0.07f, Eje.Y, 8, 4));
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(0f, y * 0.62f, 0f), Quaternion.Euler(0f, i * 120f + 60f, 0f) * new Vector3(0f, 0.02f, 0.62f), 0.01f, 5));
            }
            else if (soporte == "estaca")
            {
                c.Revolucion(Mat.MetalOscuro, Vector3.zero, Eje.Y, 7, new Vector2(0f, 0f), new Vector2(0.05f, 0.18f), new Vector2(0.035f, y - 0.05f));
                c.Caja(Mat.Metal, new Vector3(0f, 0.22f, 0f), new Vector3(0.34f, 0.035f, 0.07f), 0.008f);
                c.Caja(Mat.Tela, new Vector3(0f, 0.015f, 0f), new Vector3(0.3f, 0.03f, 0.3f), 0.01f);
            }
            else if (soporte == "pilar")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), 0.3f, 0.1f, Eje.Y, 12);
                c.Caja(Mat.Acento, new Vector3(0f, y * 0.5f, 0f), new Vector3(0.26f, y - 0.04f, 0.22f), 0.06f);
                c.Caja(Mat.Negro, new Vector3(0f, y * 0.6f, 0.115f), new Vector3(0.16f, 0.22f, 0.012f), 0.003f);
                c.Cilindro(Mat.LuzCian, new Vector3(0f, y * 0.63f, 0.124f), 0.035f, 0.012f, Eje.Z, 8);
            }
            else // base baja
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.07f, 0f), new Vector3(0.62f, 0.14f, 0.5f), 0.045f);
                c.Cilindro(Mat.Metal, new Vector3(0f, (y + 0.1f) * 0.5f, 0f), 0.08f, y - 0.1f, Eje.Y, 10);
                c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(s * 0.34f, 0.035f, 0f), new Vector3(0.1f, 0.07f, 0.62f), 0.02f));
            }

            var top = new Vector3(0f, y, 0f);
            if (cabeza == "camara")
            {
                c.Caja(Mat.MetalOscuro, top, new Vector3(0.1f, 0.1f, 0.12f), 0.02f);
                var p = top + new Vector3(0f, 0.15f, 0.03f);
                c.Caja(Mat.Acento, p, new Vector3(0.24f, 0.2f, 0.4f), 0.05f);
                c.Caja(Mat.Blanco, p + new Vector3(0f, 0.12f, 0.06f), new Vector3(0.3f, 0.03f, 0.44f), 0.008f);
                c.Tubo(Mat.Negro, p + new Vector3(0f, 0f, 0.24f), 0.085f, 0.055f, 0.1f, Eje.Z, 10);
                c.Cilindro(Mat.Vidrio, p + new Vector3(0f, 0f, 0.23f), 0.056f, 0.06f, Eje.Z, 10);
            }
            else if (cabeza == "domo")
            {
                c.Cilindro(Mat.Acento, top + new Vector3(0f, 0.04f, 0f), 0.2f, 0.08f, Eje.Y, 14);
                c.Cupula(Mat.Vidrio, top + new Vector3(0f, 0.08f, 0f), 0.16f, 0.17f, 12, 4);
                c.Cilindro(Mat.Negro, top + new Vector3(0f, 0.13f, 0.14f), 0.045f, 0.06f, Eje.Z, 8);
                c.Cilindro(Mat.MetalOscuro, top + new Vector3(0f, -0.025f, 0f), 0.13f, 0.06f, Eje.Y, 12);
            }
            else if (cabeza == "radar")
            {
                c.Cilindro(Mat.MetalOscuro, top + new Vector3(0f, 0.04f, 0f), 0.11f, 0.1f, Eje.Y, 10);
                var g = c.NuevoGrupo("Antena", top, Mov.Giro, Vector3.up, 0.4f);
                c.En(g, () =>
                {
                    var p = top + new Vector3(0f, 0.3f, 0f);
                    c.Barra(Mat.Metal, top, p, 0.035f, 6);
                    for (int i = -2; i <= 2; i++)
                        c.Caja(Mat.Acento, p + new Vector3(i * 0.17f, 0f, Mathf.Abs(i) * Mathf.Abs(i) * 0.028f), new Vector3(0.18f, 0.3f - Mathf.Abs(i) * 0.035f, 0.035f), 0.01f, new Vector3(0f, -i * 16f, 0f));
                    c.Barra(Mat.Metal, p, p + new Vector3(0f, -0.04f, 0.3f), 0.015f, 5);
                    c.Caja(Mat.Negro, p + new Vector3(0f, -0.04f, 0.3f), new Vector3(0.09f, 0.07f, 0.07f), 0.015f);
                });
            }
            else if (cabeza == "sismico")
            {
                c.Revolucion(Mat.Acento, top, Eje.Y, 10, new Vector2(0.09f, -0.06f), new Vector2(0.17f, 0f), new Vector2(0.17f, 0.09f), new Vector2(0.1f, 0.15f), new Vector2(0f, 0.16f));
                c.Anillo(Mat.MetalOscuro, top + new Vector3(0f, 0.045f, 0f), 0.165f, 0.04f, Eje.Y, 10, 4);
                c.Cupula(Mat.LuzAmbar, top + new Vector3(0f, 0.155f, 0f), 0.04f, 0.04f, 8, 2);
            }
            else if (cabeza == "oido")
            {
                // racimo de bocinas acusticas
                c.Esfera(Mat.MetalOscuro, top, 0.12f, 10, 5);
                c.Repetir(4, i =>
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0.25f, 1f).normalized;
                    c.Barra(Mat.Metal, top, top + d * 0.2f, 0.035f, 6);
                    c.Revolucion(Mat.Acento, top + d * 0.18f, d, 10, new Vector2(0.045f, 0f), new Vector2(0.17f, 0.24f), new Vector2(0.14f, 0.24f), new Vector2(0f, 0.08f));
                });
            }
            else if (cabeza == "baliza")
            {
                c.Cilindro(Mat.MetalOscuro, top + new Vector3(0f, 0.03f, 0f), 0.17f, 0.06f, Eje.Y, 12);
                c.Cilindro(Mat.Vidrio, top + new Vector3(0f, 0.14f, 0f), 0.11f, 0.16f, Eje.Y, 10);
                c.Cono(Mat.Acento, top + new Vector3(0f, 0.27f, 0f), 0.17f, 0.04f, 0.11f, Eje.Y, 12);
                c.Repetir(4, i => { var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0f, 0.13f); c.Barra(Mat.MetalOscuro, top + d, top + d + new Vector3(0f, 0.24f, 0f), 0.014f, 5); });
                var g = c.NuevoGrupo("Destello", top, Mov.Muestra);
                c.En(g, () => c.Cilindro(Mat.LuzRoja, top + new Vector3(0f, 0.14f, 0f), 0.118f, 0.14f, Eje.Y, 10));
            }
            else if (cabeza == "laser")
            {
                // dos postes emisores con haces entre ellos
                float x = 0.85f;
                c.Caja(Mat.MetalOscuro, new Vector3(x, 0.05f, 0f), new Vector3(0.28f, 0.1f, 0.34f), 0.03f);
                c.Caja(Mat.Acento, new Vector3(x, y * 0.5f + 0.05f, 0f), new Vector3(0.14f, y, 0.16f), 0.04f);
                c.Caja(Mat.Acento, top + new Vector3(0f, 0.04f, 0f), new Vector3(0.18f, 0.14f, 0.2f), 0.04f);
                for (int k = 0; k < 3; k++)
                {
                    float h = y * (0.35f + 0.28f * k);
                    c.Cilindro(Mat.LuzRoja, new Vector3(x - 0.09f, h, 0f), 0.035f, 0.05f, Eje.X, 8);
                    c.Cilindro(Mat.LuzRoja, new Vector3(0.14f, h, 0f), 0.035f, 0.05f, Eje.X, 8);
                }
                var g = c.NuevoGrupo("Haces", top, Mov.Muestra);
                c.En(g, () => c.Repetir(3, k => c.Barra(Mat.LuzRoja, new Vector3(0.14f, y * (0.35f + 0.28f * k), 0f), new Vector3(x - 0.09f, y * (0.35f + 0.28f * k), 0f), 0.009f, 5)));
            }
            else if (cabeza == "periscopio")
            {
                c.Cilindro(Mat.MetalOscuro, top, 0.09f, 0.14f, Eje.Y, 10);
                var g = c.NuevoGrupo("Tubo", top, Mov.Desliza, Vector3.up, 0.5f);
                c.En(g, () =>
                {
                    c.Cilindro(Mat.Acero, top + new Vector3(0f, 0.03f, 0f), 0.055f, 1.0f, Eje.Y, 10); // largo: al subir sigue metido en el pilar
                    c.Caja(Mat.Acento, top + new Vector3(0f, 0.6f, 0.04f), new Vector3(0.17f, 0.18f, 0.26f), 0.04f);
                    c.Caja(Mat.Vidrio, top + new Vector3(0f, 0.6f, 0.175f), new Vector3(0.12f, 0.11f, 0.015f), 0.003f);
                    c.Caja(Mat.MetalOscuro, top + new Vector3(0f, 0.71f, 0.08f), new Vector3(0.2f, 0.025f, 0.3f), 0.006f);
                });
                c.Anillo(Mat.Amarillo, top + new Vector3(0f, -0.2f, 0f), 0.13f, 0.03f, Eje.Y, 10, 4);
            }
            else if (cabeza == "meteo")
            {
                c.Caja(Mat.Blanco, top + new Vector3(0f, -0.2f, 0.1f), new Vector3(0.24f, 0.24f, 0.2f), 0.03f);
                c.Repetir(3, i => c.Caja(Mat.MetalOscuro, top + new Vector3(0f, -0.27f + i * 0.07f, 0.205f), new Vector3(0.2f, 0.025f, 0.012f), 0f));
                c.Barra(Mat.Metal, top + new Vector3(-0.36f, 0f, 0f), top + new Vector3(0.36f, 0f, 0f), 0.022f, 6);
                var p = top + new Vector3(-0.34f, 0.15f, 0f);
                c.Barra(Mat.Metal, top + new Vector3(-0.34f, 0f, 0f), p, 0.015f, 5);
                var g = c.NuevoGrupo("Cazoletas", p, Mov.Giro, Vector3.up, 1.2f);
                c.En(g, () => c.Repetir(3, i =>
                {
                    var d = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(0f, 0f, 0.17f);
                    c.Barra(Mat.Metal, p, p + d, 0.01f, 5); c.Esfera(Mat.Acento, p + d, 0.058f, 8, 4);
                }));
                var v = top + new Vector3(0.34f, 0.14f, 0f);
                c.Barra(Mat.Metal, top + new Vector3(0.34f, 0f, 0f), v, 0.015f, 5);
                c.Barra(Mat.Metal, v + new Vector3(0f, 0f, -0.18f), v + new Vector3(0f, 0f, 0.18f), 0.012f, 5);
                c.Perfil(Mat.Rojo, new[] { new Vector2(-0.28f, -0.07f), new Vector2(-0.14f, 0f), new Vector2(-0.28f, 0.1f) }, 0.015f, v.x);
                c.Revolucion(Mat.Metal, top + new Vector3(0f, -0.07f, 0f), Eje.Y, 6, new Vector2(0.06f, 0f), new Vector2(0.03f, 0.1f), new Vector2(0f, 0.2f));
            }
            else // parabola
            {
                c.Caja(Mat.MetalOscuro, top, new Vector3(0.14f, 0.12f, 0.14f), 0.03f);
                var centro = top + new Vector3(0f, 0.22f, 0.02f);
                var d = new Vector3(0f, 0.3f, 1f).normalized;
                c.Barra(Mat.Metal, top, centro, 0.045f, 8);
                c.Revolucion(Mat.Acento, centro, d, 14, new Vector2(0f, 0f), new Vector2(0.24f, 0.05f), new Vector2(0.38f, 0.16f), new Vector2(0.34f, 0.17f), new Vector2(0.2f, 0.08f), new Vector2(0f, 0.04f));
                c.Barra(Mat.MetalOscuro, centro, centro + d * 0.36f, 0.016f, 6);
                c.Esfera(Mat.LuzCian, centro + d * 0.37f, 0.045f, 8, 4);
            }

            if (energia == "solar")
            {
                var p = new Vector3(0f, soporte == "mastil" ? y * 0.55f : 0.42f, -0.4f);
                c.Caja(Mat.Metal, p, new Vector3(0.66f, 0.04f, 0.46f), 0.008f, new Vector3(-35f, 0f, 0f));
                var q = Quaternion.Euler(-35f, 0f, 0f);
                for (int i = -1; i <= 1; i++) c.Caja(Mat.Azul, p + q * new Vector3(i * 0.205f, 0.025f, 0f), new Vector3(0.19f, 0.014f, 0.42f), 0f, new Vector3(-35f, 0f, 0f));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, p.y - 0.05f, 0f), p, 0.022f, 6);
                if (soporte != "mastil") c.Barra(Mat.MetalOscuro, p, new Vector3(0f, 0.02f, -0.46f), 0.022f, 6);
            }
            else if (energia == "bateria")
            {
                var p = new Vector3(0.42f, 0.13f, 0.05f);
                c.Caja(Mat.Oliva, p, new Vector3(0.28f, 0.26f, 0.36f), 0.04f);
                c.Caja(Mat.Amarillo, p + new Vector3(0f, 0.04f, 0.182f), new Vector3(0.18f, 0.07f, 0.01f), 0f);
                c.Simetrico(s => c.Cilindro(Mat.Laton, p + new Vector3(s * 0.07f, 0.15f, 0.09f), 0.025f, 0.05f, Eje.Y, 7));
                c.Cable(Mat.Negro, 0.015f, 5, p + new Vector3(-0.07f, 0.16f, 0.09f), new Vector3(0.2f, 0.36f, 0f), new Vector3(0.02f, y * 0.55f, 0f));
            }
            else if (energia == "generador")
            {
                var p = new Vector3(-0.56f, 0.2f, 0f);
                c.Caja(Mat.Rojo, p, new Vector3(0.36f, 0.26f, 0.42f), 0.05f);
                c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.17f, -0.06f), 0.1f, 0.1f, Eje.Z, 10);
                c.Simetrico(s => c.Caja(Mat.Negro, p + new Vector3(s * 0.14f, -0.16f, 0f), new Vector3(0.06f, 0.08f, 0.46f), 0.015f));
                c.Cable(Mat.Negro, 0.018f, 5, p + new Vector3(0.16f, 0.02f, 0f), new Vector3(-0.22f, 0.04f, 0.08f), new Vector3(-0.02f, y * 0.3f, 0f));
            }

            int antenas = f.Entero("antenas", 0);
            for (int i = 0; i < antenas; i++)
            {
                float x = antenas == 1 ? -0.09f : -0.13f + i * (0.26f / (antenas - 1));
                float largo = i == 1 ? 0.62f : 0.46f;
                var a = new Vector3(x * 0.6f, y - 0.07f, -0.07f); var b = new Vector3(x * 2f, y + largo, -0.14f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y - 0.08f, 0f), a, 0.022f, 5);
                c.Barra(Mat.MetalOscuro, a, b, 0.012f, 5);
                c.Esfera(Mat.Naranja, b, 0.028f, 6, 3);
            }

            var luz = c.NuevoGrupo("Testigo", top, Mov.Muestra);
            var lp = soporte == "pilar" ? new Vector3(0f, y * 0.45f, 0.13f) : new Vector3(0f, y - 0.12f, 0.1f);
            c.En(luz, () => c.Esfera(Mat.LuzVerde, lp, 0.04f, 8, 4));
        }
    }
}
