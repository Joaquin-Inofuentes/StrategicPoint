using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Radares y platos grandes como objetivo.
    // E: plato(parabolica|pantalla|domo|yagi|doble|matriz|barra), soporte(pedestal|tripode|celosia|caseta|remolque|columnas),
    //    extra(nada|generador|escalera|cerca|cables|consola).
    [FamiliaMil("radares_objetivo", "objetivos")]
    public sealed class Familia_RadaresObjetivo : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string plato = f.Texto("plato", "parabolica"), soporte = f.Texto("soporte", "pedestal"), extra = f.Texto("extra", "nada");
            float r = f.Num("plato_m", 3.2f) * 0.5f, h;
            if (soporte == "pedestal")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.15f, 0f), new Vector3(2f, 0.3f, 2f), 0.06f);
                c.Revolucion(Mat.Acento, new Vector3(0f, 0.3f, 0f), Eje.Y, 10, new Vector2(0.65f, 0f), new Vector2(0.32f, 0.5f), new Vector2(0.28f, 1.4f), new Vector2(0.42f, 1.5f));
                h = 1.8f;
            }
            else if (soporte == "tripode")
            {
                h = 2.1f;
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 1.45f;
                    c.Barra(Mat.Metal, d + Vector3.up * 0.1f, new Vector3(0f, h, 0f), 0.1f);
                    c.Barra(Mat.MetalOscuro, d * 0.55f + Vector3.up * h * 0.47f, new Vector3(0f, h * 0.45f, 0f), 0.05f, 6);
                    c.Cilindro(Mat.Acento, d + Vector3.up * 0.08f, 0.28f, 0.16f, Eje.Y, 8);
                }
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h, 0f), 0.22f, 0.3f, Eje.Y, 10);
            }
            else if (soporte == "celosia")
            {
                h = 3.6f;
                c.Simetrico(s => c.Simetrico(t =>
                {
                    c.Barra(Mat.Acento, new Vector3(s * 1.05f, 0f, t * 1.05f), new Vector3(s * 0.45f, h, t * 0.45f), 0.07f, 6);
                    c.Caja(Mat.Hormigon, new Vector3(s * 1.05f, 0.1f, t * 1.05f), new Vector3(0.45f, 0.2f, 0.45f), 0f);
                }));
                for (int i = 0; i < 3; i++)
                {
                    float y0 = 0.2f + i * 1.1f, y1 = y0 + 1.1f, a = Mathf.Lerp(1.05f, 0.45f, y0 / h), b = Mathf.Lerp(1.05f, 0.45f, y1 / h);
                    c.Simetrico(s =>
                    {
                        c.Barra(Mat.Metal, new Vector3(-a * s, y0, s * a), new Vector3(b * s, y1, s * b), 0.035f, 5);
                        c.Barra(Mat.Metal, new Vector3(s * a, y0, a * s), new Vector3(s * b, y1, -b * s), 0.035f, 5);
                    });
                }
                c.Caja(Mat.MetalOscuro, new Vector3(0f, h, 0f), new Vector3(1.3f, 0.14f, 1.3f), 0.03f);
                h += 0.3f;
                c.Cilindro(Mat.Metal, new Vector3(0f, h - 0.15f, 0f), 0.2f, 0.3f, Eje.Y, 8);
            }
            else if (soporte == "caseta")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.85f, 0f), new Vector3(3f, 1.7f, 2.4f), 0.1f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.76f, 0f), new Vector3(3.2f, 0.14f, 2.6f), 0.04f);
                c.Caja(Mat.MetalOscuro, new Vector3(-0.7f, 0.65f, 1.21f), new Vector3(0.65f, 1.3f, 0.04f), 0f);
                c.Caja(Mat.Vidrio, new Vector3(0.65f, 1.05f, 1.21f), new Vector3(1.1f, 0.55f, 0.04f), 0f);
                c.Cilindro(Mat.Metal, new Vector3(0f, 2.05f, 0f), 0.35f, 0.5f, Eje.Y, 10);
                h = 2.35f;
            }
            else if (soporte == "remolque")
            {
                c.Caja(Mat.Acento, new Vector3(0f, 0.75f, 0f), new Vector3(1.7f, 0.35f, 3.2f), 0.08f);
                c.Simetrico(s => c.Simetrico(t =>
                {
                    c.Cilindro(Mat.Goma, new Vector3(s * 0.98f, 0.45f, t * 0.95f), 0.45f, 0.3f, Eje.X, 12);
                    c.Cilindro(Mat.Metal, new Vector3(s * 1.12f, 0.45f, t * 0.95f), 0.2f, 0.06f, Eje.X, 8);
                }));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.7f, 1.5f), new Vector3(0f, 0.45f, 2.5f), 0.09f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.45f, 2.5f), new Vector3(0f, 0.02f, 2.5f), 0.07f, 6);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.25f, -0.2f), 0.3f, 0.7f, Eje.Y, 10);
                h = 1.75f;
            }
            else
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.1f, 0f), new Vector3(3.4f, 0.2f, 1.4f), 0.04f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Metal, new Vector3(s * 1.35f, 1.5f, 0f), new Vector3(0.3f, 2.8f, 0.5f), 0.07f);
                    c.Caja(Mat.Acento, new Vector3(s * 1.35f, 2.9f, 0f), new Vector3(0.45f, 0.35f, 0.65f), 0.08f);
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 2.78f, 0f), new Vector3(2.7f, 0.26f, 0.36f), 0.05f);
                h = 2.9f;
            }
            var eje = new Vector3(0f, h, 0f);
            float giro = f.Num("giro", 0.12f);
            var g = c.NuevoGrupo("Antena", eje, Mov.Giro, Vector3.up, giro);
            c.En(g, () =>
            {
                if (plato == "parabolica")
                {
                    var o = eje + new Vector3(0f, r * 0.75f, 0.15f); var dir = new Vector3(0f, 0.45f, 1f).normalized;
                    c.Revolucion(Mat.Blanco, o, dir, 16, new Vector2(0f, -0.1f), new Vector2(r * 0.6f, 0.05f), new Vector2(r, r * 0.35f), new Vector2(r * 0.95f, r * 0.38f), new Vector2(r * 0.55f, 0.14f), new Vector2(0f, 0.02f));
                    for (int i = 0; i < 3; i++)
                    {
                        var v = Quaternion.AngleAxis(i * 120f, dir) * Vector3.Cross(dir, Vector3.right).normalized;
                        c.Barra(Mat.MetalOscuro, o + dir * r * 0.35f + v * r * 0.9f, o + dir * r * 0.85f, 0.035f, 5);
                    }
                    c.Esfera(Mat.LuzRoja, o + dir * r * 0.88f, 0.12f, 8, 4);
                    c.Barra(Mat.Metal, eje, o - dir * 0.1f, 0.14f, 8);
                }
                else if (plato == "pantalla")
                {
                    var o = eje + Vector3.up * r * 0.65f;
                    for (int i = -2; i <= 2; i++) c.Caja(Mat.Acento, o + new Vector3(i * r * 0.4f, 0f, i * i * r * 0.05f), new Vector3(r * 0.42f, r * 1.2f, 0.08f), 0.02f, new Vector3(0f, -i * 12f, 0f));
                    for (int k = -1; k <= 1; k++) c.Barra(Mat.MetalOscuro, o + new Vector3(-r, k * r * 0.45f, 0.14f), o + new Vector3(r, k * r * 0.45f, 0.14f), 0.035f, 5);
                    c.Barra(Mat.Metal, eje, o + Vector3.back * 0.1f, 0.14f, 8);
                    c.Barra(Mat.Metal, o - Vector3.up * r * 0.5f, o + new Vector3(0f, -r * 0.2f, r * 0.8f), 0.05f, 6);
                    c.Cono(Mat.MetalOscuro, o + new Vector3(0f, -r * 0.2f, r * 0.8f), 0.2f, 0.08f, 0.3f, Eje.Z, 8);
                }
                else if (plato == "domo")
                {
                    c.Cilindro(Mat.MetalOscuro, eje + Vector3.up * 0.12f, r * 0.8f, 0.24f, Eje.Y, 16);
                    c.Esfera(Mat.Blanco, eje + Vector3.up * (0.2f + r * 0.8f), r, 14, 10);
                    c.Cilindro(Mat.Acento, eje + Vector3.up * (0.2f + r * 0.8f), r * 1.02f, 0.14f, Eje.Y, 14);
                    c.Barra(Mat.Acero, eje + Vector3.up * (r * 1.7f), eje + Vector3.up * (r * 1.8f + 0.7f), 0.035f, 5);
                }
                else if (plato == "yagi")
                {
                    c.Barra(Mat.Metal, eje, eje + Vector3.up * 1.3f, 0.09f, 8);
                    c.Simetrico(s =>
                    {
                        var a = eje + new Vector3(s * r * 0.55f, 1.3f, -r);
                        c.Barra(Mat.Acero, a, a + Vector3.forward * r * 2f, 0.05f, 6);
                        for (int i = 0; i < 6; i++)
                        {
                            var p = a + Vector3.forward * (i * r * 0.39f);
                            c.Barra(i == 0 ? Mat.Rojo : Mat.Acento, p - Vector3.up * (r * (0.6f - i * 0.05f)), p + Vector3.up * (r * (0.6f - i * 0.05f)), 0.04f, 5);
                        }
                    });
                    c.Barra(Mat.MetalOscuro, eje + new Vector3(-r * 0.55f, 1.3f, 0f), eje + new Vector3(r * 0.55f, 1.3f, 0f), 0.07f, 6);
                }
                else if (plato == "doble")
                {
                    c.Caja(Mat.MetalOscuro, eje + Vector3.up * 0.2f, new Vector3(r * 1.5f, 0.22f, 0.3f), 0.05f);
                    c.Simetrico(s =>
                    {
                        var o = eje + new Vector3(s * r * 0.72f, r * 0.85f, 0.1f); var dir = new Vector3(s * 0.25f, 0.3f, 1f).normalized;
                        c.Revolucion(Mat.Blanco, o, dir, 14, new Vector2(0f, -0.08f), new Vector2(r * 0.68f, r * 0.2f), new Vector2(r * 0.64f, r * 0.23f), new Vector2(0f, 0.01f));
                        c.Barra(Mat.Metal, o, o + dir * r * 0.55f, 0.04f, 5);
                        c.Esfera(Mat.LuzAmbar, o + dir * r * 0.55f, 0.1f, 8, 4);
                        c.Barra(Mat.Metal, eje + new Vector3(s * r * 0.72f, 0.2f, 0f), o - dir * 0.05f, 0.08f, 6);
                    });
                }
                else if (plato == "matriz")
                {
                    var q = Quaternion.Euler(-20f, 0f, 0f); var o = eje + Vector3.up * r * 0.85f;
                    c.Frente(Mat.Acento, new[] { new Vector2(-r * 0.5f, o.y - r * 0.9f), new Vector2(r * 0.5f, o.y - r * 0.9f), new Vector2(r, o.y - r * 0.3f), new Vector2(r, o.y + r * 0.35f), new Vector2(r * 0.55f, o.y + r * 0.85f), new Vector2(-r * 0.55f, o.y + r * 0.85f), new Vector2(-r, o.y + r * 0.35f), new Vector2(-r, o.y - r * 0.3f) }, 0.4f, 0f, 0.9f);
                    for (int i = -2; i <= 2; i++)
                        for (int j = -2; j <= 2; j++)
                            if (Mathf.Abs(i) + Mathf.Abs(j) < 4) c.Caja(Mat.LuzCian, o + new Vector3(i * r * 0.3f, j * r * 0.28f, 0.22f), new Vector3(r * 0.14f, r * 0.12f, 0.04f), 0f);
                    c.Barra(Mat.Metal, eje, o + Vector3.back * 0.3f, 0.17f, 8);
                }
                else
                {
                    var o = eje + Vector3.up * 0.7f;
                    c.Barra(Mat.Metal, eje, o, 0.12f, 8);
                    c.Casco(Mat.Blanco, 0f, (-0.1f, r * 2.2f, o.y - 0.14f, o.y + 0.14f, 0.3f), (0.22f, r * 2.4f, o.y - 0.3f, o.y + 0.3f, 0.3f));
                    c.Caja(Mat.Acento, o + new Vector3(0f, 0f, 0.24f), new Vector3(r * 2.3f, 0.18f, 0.05f), 0.01f);
                    c.Simetrico(s => c.Caja(Mat.Rojo, o + new Vector3(s * r * 1.24f, 0f, 0.05f), new Vector3(0.14f, 0.7f, 0.4f), 0.04f));
                }
            });
            if (extra == "generador")
            {
                c.Caja(Mat.Amarillo, new Vector3(2.35f, 0.5f, 0.2f), new Vector3(1f, 0.8f, 1.4f), 0.1f);
                c.Caja(Mat.MetalOscuro, new Vector3(2.35f, 0.06f, 0.2f), new Vector3(1.15f, 0.12f, 1.55f), 0.02f);
                c.Barra(Mat.MetalOscuro, new Vector3(2.55f, 0.85f, -0.2f), new Vector3(2.55f, 1.4f, -0.2f), 0.08f, 6);
                c.Cable(Mat.Negro, 0.06f, 5, new Vector3(1.9f, 0.4f, 0.2f), new Vector3(1.2f, 0.06f, 0.2f), new Vector3(0.2f, 0.35f, 0.2f));
            }
            else if (extra == "escalera")
            {
                float z = soporte == "caseta" ? 1.45f : soporte == "celosia" ? 1.2f : 1.1f, z1 = soporte == "caseta" ? 1.3f : soporte == "celosia" ? 0.65f : 0.3f, y1 = soporte == "caseta" ? 1.95f : h;
                c.Simetrico(s => c.Barra(Mat.Amarillo, new Vector3(1.0f + s * 0.25f, 0f, z), new Vector3((soporte == "caseta" ? 1.0f : 0f) + s * 0.25f, y1, z1), 0.04f, 6));
                for (int i = 1; i < 10; i++)
                {
                    float t = i / 10f, x = soporte == "caseta" ? 1.0f : 1.0f - t;
                    c.Barra(Mat.Amarillo, new Vector3(x - 0.25f, y1 * t, Mathf.Lerp(z, z1, t)), new Vector3(x + 0.25f, y1 * t, Mathf.Lerp(z, z1, t)), 0.025f, 5);
                }
            }
            else if (extra == "cerca")
            {
                float l = 2.4f;
                for (int lado = 0; lado < 4; lado++)
                {
                    var q = Quaternion.Euler(0f, lado * 90f, 0f);
                    c.Barra(Mat.Acero, q * new Vector3(-l, 0.9f, l), q * new Vector3(l, 0.9f, l), 0.035f, 5);
                    c.Barra(Mat.Acero, q * new Vector3(-l, 0.5f, l), q * new Vector3(l, 0.5f, l), 0.035f, 5);
                    for (int i = 0; i < 4; i++) c.Barra(Mat.MetalOscuro, q * new Vector3(-l + i * l * 0.5f, 0f, l), q * new Vector3(-l + i * l * 0.5f, 1.05f, l), 0.055f, 5);
                }
            }
            else if (extra == "cables")
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward * 2.6f;
                    c.Barra(Mat.Negro, d, new Vector3(0f, h * 0.85f, 0f), 0.025f, 5);
                    c.Caja(Mat.Hormigon, d + Vector3.up * 0.1f, new Vector3(0.35f, 0.2f, 0.35f), 0.04f);
                }
            else if (extra == "consola")
            {
                var p = new Vector3(-2.1f, 0f, 0.9f);
                c.Caja(Mat.MetalOscuro, p + Vector3.up * 0.45f, new Vector3(0.7f, 0.9f, 0.45f), 0.06f);
                c.Caja(Mat.Metal, p + new Vector3(0f, 1.05f, -0.05f), new Vector3(0.8f, 0.5f, 0.12f), 0.03f, new Vector3(-20f, 0f, 0f));
                c.Caja(Mat.LuzVerde, p + new Vector3(0f, 1.07f, 0.02f), new Vector3(0.66f, 0.36f, 0.02f), 0f, new Vector3(-20f, 0f, 0f));
                c.Cable(Mat.Negro, 0.05f, 5, p + new Vector3(0.3f, 0.2f, 0f), new Vector3(-0.9f, 0.05f, 0.4f), new Vector3(0f, 0.4f, 0f));
            }
            var restos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(restos, () => { for (int i = 0; i < 6; i++) c.Caja(i % 2 == 0 ? Mat.MetalOscuro : Mat.Blanco, new Vector3(c.Rango(-1.6f, 1.6f), 0.15f, c.Rango(-1.6f, 1.6f)), new Vector3(c.Rango(0.3f, 0.8f), 0.12f, c.Rango(0.2f, 0.6f)), 0f, new Vector3(c.Rango(-25f, 25f), c.Rango(0f, 90f), c.Rango(-25f, 25f))); });
        }
    }
}
