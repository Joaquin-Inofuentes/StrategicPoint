using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Barricadas rompibles. E: forma(tablones|muebles|sacos|alambre|erizos|neumaticos|chapa|caballetes|estacas),
    // modulos, remate(ninguno|cartel|faroles|alambre|tronera).
    [FamiliaMil("barricadas", "destructibles")]
    public sealed class Familia_Barricadas : IFamiliaDePieza
    {
        ConstructorDePieza c;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            string forma = f.Texto("forma", "tablones"), remate = f.Texto("remate", "ninguno");
            int n = f.Entero("modulos", 2);
            var sano = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            var m = Mat.Acento;
            float largo = 2.2f, alto = 1.1f;
            if (forma == "tablones")
            {
                largo = n * 0.95f;
                for (int i = 0; i <= n; i++)
                {
                    float x = -largo * 0.5f + i * 0.95f;
                    c.Caja(Mat.MaderaOscura, new Vector3(x, 0.12f, -0.02f), new Vector3(0.15f, 0.24f, 0.15f), 0.02f);
                    c.En(sano, () => { c.Caja(Mat.MaderaOscura, new Vector3(x, 0.72f, -0.02f), new Vector3(0.13f, 1.04f, 0.13f), 0.02f); c.Barra(Mat.MaderaOscura, new Vector3(x, 0.9f, -0.05f), new Vector3(x, 0.02f, -0.6f), 0.055f, 6); });
                }
                c.En(sano, () =>
                {
                    float[] ys = { 0.32f, 0.58f, 0.86f, 1.12f };
                    for (int i = 0; i < 4; i++)
                        c.Caja(i == 1 ? Mat.Madera : m, new Vector3(c.Rango(-0.08f, 0.08f), ys[i], 0.08f + i % 2 * 0.015f), new Vector3(largo + c.Rango(0.02f, 0.3f), 0.19f, 0.06f), 0.012f, new Vector3(0f, 0f, c.Rango(-4f, 4f)));
                    c.Caja(m, new Vector3(0f, 0.7f, 0.15f), new Vector3(Mathf.Min(largo, 1.9f), 0.14f, 0.045f), 0.01f, new Vector3(0f, 0f, 24f));
                });
                alto = 1.2f;
            }
            else if (forma == "muebles")
            {
                c.En(sano, () =>
                {
                    // mesa volcada
                    c.Caja(m, new Vector3(-0.55f, 0.48f, 0.2f), new Vector3(1.3f, 0.92f, 0.08f), 0.025f, new Vector3(-6f, 6f, 0f));
                    c.Simetrico(x => c.Simetrico(y => c.Barra(Mat.MaderaOscura, new Vector3(-0.55f + x * 0.55f, 0.5f + y * 0.36f, 0.16f), new Vector3(-0.55f + x * 0.55f, 0.5f + y * 0.36f, -0.52f), 0.045f, 6)));
                    // ropero acostado y cajones
                    c.Caja(Mat.Madera, new Vector3(0.72f, 0.3f, -0.05f), new Vector3(1.15f, 0.6f, 0.6f), 0.04f, new Vector3(0f, -10f, 0f));
                    c.Simetrico(s => c.Caja(Mat.MaderaOscura, new Vector3(0.75f + s * 0.27f, 0.3f, 0.275f + s * 0.047f), new Vector3(0.45f, 0.46f, 0.03f), 0.01f, new Vector3(0f, -10f, 0f)));
                    // colchon
                    c.Caja(Mat.Tela, new Vector3(0.55f, 0.95f, -0.1f), new Vector3(1.2f, 0.72f, 0.17f), 0.07f, new Vector3(-12f, -8f, 13f));
                    // silla patas arriba
                    var s0 = new Vector3(-0.55f, 1.0f, 0.08f);
                    c.Caja(Mat.Madera, s0, new Vector3(0.46f, 0.06f, 0.44f), 0.015f, new Vector3(0f, 25f, -12f));
                    c.Simetrico(x => c.Simetrico(z => c.Barra(Mat.MaderaOscura, s0 + new Vector3(x * 0.18f, 0f, z * 0.16f), s0 + new Vector3(x * 0.24f + 0.1f, 0.44f, z * 0.2f), 0.025f, 5)));
                    c.Caja(Mat.Madera, s0 + new Vector3(-0.02f, -0.2f, 0.26f), new Vector3(0.44f, 0.34f, 0.045f), 0.012f, new Vector3(8f, 25f, -12f));
                });
                largo = 2.5f; alto = 1.4f;
            }
            else if (forma == "sacos")
            {
                largo = n * 0.56f; int pisos = 5;
                for (int p = 0; p < pisos; p++)
                {
                    int cant = n - p % 2;
                    for (int i = 0; i < cant; i++)
                    {
                        float x = (i - (cant - 1) * 0.5f) * 0.56f;
                        if (remate == "tronera" && p >= 3 && Mathf.Abs(x) < 0.4f) continue;
                        var pos = new Vector3(x, 0.11f + p * 0.205f, c.Rango(-0.03f, 0.03f));
                        var tam = new Vector3(0.57f, 0.23f, 0.46f - p * 0.02f);
                        float g = c.Rango(-5f, 5f);
                        if (p == 0) c.Caja(m, pos, tam, 0.09f, new Vector3(0f, g, 0f));
                        else c.En(sano, () => c.Caja(m, pos, tam, 0.09f, new Vector3(0f, g, 0f)));
                    }
                }
                if (remate == "tronera") c.En(sano, () => c.Caja(Mat.Madera, new Vector3(0f, 1.14f, 0f), new Vector3(1.15f, 0.09f, 0.4f), 0.015f));
                alto = 1.15f;
            }
            else if (forma == "alambre")
            {
                largo = n * 1.1f;
                for (int i = 0; i <= n; i++)
                {
                    float x = -largo * 0.5f + i * 1.1f;
                    c.Caja(Mat.MaderaOscura, new Vector3(x, 0.05f, 0f), new Vector3(0.16f, 0.1f, 0.9f), 0.02f);
                    c.En(sano, () => c.Simetrico(s => c.Barra(m, new Vector3(x + s * 0.035f, 0.05f, -0.42f * s), new Vector3(x + s * 0.035f, 1.05f, 0.42f * s), 0.05f, 6)));
                }
                c.En(sano, () =>
                {
                    c.Barra(m, new Vector3(-largo * 0.5f - 0.1f, 0.55f, 0f), new Vector3(largo * 0.5f + 0.1f, 0.55f, 0f), 0.055f, 6);
                    Espiral(new Vector3(-largo * 0.5f, 0.55f, 0f), largo, 0.44f, n * 4, 8);
                });
            }
            else if (forma == "erizos")
            {
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 1.15f, z = (i % 2) * 0.25f;
                    var o = new Vector3(x, 0.52f, z);
                    var q = Quaternion.Euler(0f, i * 38f + 15f, 0f);
                    var dirs = new[] { new Vector3(0.82f, 0.58f, 0f), new Vector3(-0.41f, 0.58f, 0.71f), new Vector3(-0.41f, 0.58f, -0.71f) };
                    foreach (var d0 in dirs)
                    {
                        var d = q * d0;
                        var a = o - d * 0.82f; var b = o + d * 0.82f;
                        c.En(sano, () => Viga(a, b, 0.16f, m));
                        c.Caja(Mat.Metal, a + d * 0.1f, new Vector3(0.16f, 0.1f, 0.16f), 0.02f);
                    }
                    c.En(sano, () => c.Esfera(Mat.MetalOscuro, o, 0.13f, 8, 4));
                }
                if (remate == "alambre") c.En(sano, () => { for (int i = 0; i < 2; i++) c.Cable(Mat.Metal, 0.016f, 5, new Vector3(-n * 0.58f, 0.5f + i * 0.3f, 0.1f), new Vector3(-n * 0.3f, 0.38f + i * 0.3f, 0.2f), new Vector3(0f, 0.55f + i * 0.3f, 0.15f), new Vector3(n * 0.3f, 0.4f + i * 0.3f, 0.2f), new Vector3(n * 0.58f, 0.52f + i * 0.3f, 0.1f)); });
                largo = n * 1.15f;
            }
            else if (forma == "neumaticos")
            {
                largo = n * 0.66f;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.66f;
                    int pila = i % 2 == 0 ? 4 : 3;
                    for (int p = 0; p < pila; p++)
                    {
                        var pos = new Vector3(x + c.Rango(-0.04f, 0.04f), 0.13f + p * 0.255f, c.Rango(-0.05f, 0.05f));
                        if (p == 0) Neumatico(pos, Vector3.up);
                        else c.En(sano, () => Neumatico(pos, Vector3.up));
                    }
                    if (i % 2 == 0) c.En(sano, () => c.Barra(Mat.Madera, new Vector3(x, 0.1f, 0f), new Vector3(x + 0.03f, 1.38f, 0f), 0.05f, 6));
                }
                c.En(sano, () => { c.Caja(m, new Vector3(0f, 0.84f, 0.34f), new Vector3(largo, 0.16f, 0.05f), 0.012f, new Vector3(0f, 0f, 5f)); Neumatico(new Vector3(0f, 0.34f, 0.44f), new Vector3(0f, 0.35f, 1f).normalized); });
                alto = 1.2f;
            }
            else if (forma == "chapa")
            {
                largo = n * 0.9f;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.9f, h = i % 2 == 0 ? 1.75f : 1.45f;
                    c.Caja(Mat.MetalOscuro, new Vector3(x, 0.08f, 0f), new Vector3(0.9f, 0.16f, 0.14f), 0.02f);
                    c.En(sano, () =>
                    {
                        // chapa acanalada: planta en zigzag
                        var pts = new Vector2[14];
                        for (int k = 0; k < 7; k++) { float px = x - 0.45f + k * 0.15f, pz = k % 2 == 0 ? -0.035f : 0.035f; pts[k] = new Vector2(px, pz); pts[13 - k] = new Vector2(px, pz + 0.04f); }
                        c.Planta(i % 2 == 0 ? m : Mat.Metal, pts, h - 0.12f, 0.12f + (h - 0.12f) * 0.5f);
                        c.Barra(Mat.Madera, new Vector3(x - 0.3f, 1.1f, -0.07f), new Vector3(x - 0.3f, 0.03f, -0.7f), 0.05f, 6);
                    });
                }
                c.En(sano, () =>
                {
                    c.Caja(Mat.Madera, new Vector3(0f, 0.55f, 0.11f), new Vector3(largo + 0.1f, 0.14f, 0.05f), 0.012f, new Vector3(0f, 0f, -4f));
                    c.Caja(Mat.Madera, new Vector3(0f, 1.15f, 0.11f), new Vector3(largo + 0.15f, 0.14f, 0.05f), 0.012f, new Vector3(0f, 0f, 3f));
                });
                alto = 1.75f;
            }
            else if (forma == "caballetes")
            {
                largo = n * 1.5f;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 1.5f, z = (i % 2) * 0.18f;
                    foreach (var dx in new[] { -0.55f, 0.55f })
                    {
                        c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(x + dx, 0.03f, z + s * 0.32f), new Vector3(x + dx, 0.55f, z), 0.035f, 6));
                        c.Caja(Mat.Negro, new Vector3(x + dx, 0.03f, z), new Vector3(0.1f, 0.06f, 0.74f), 0.015f);
                        c.En(sano, () => c.Barra(Mat.Metal, new Vector3(x + dx, 0.5f, z), new Vector3(x + dx, 1.08f, z), 0.035f, 6));
                    }
                    c.En(sano, () =>
                    {
                        foreach (var y in new[] { 0.62f, 0.95f })
                        {
                            c.Caja(Mat.Blanco, new Vector3(x, y, z), new Vector3(1.36f, 0.22f, 0.07f), 0.015f);
                            for (int k = 0; k < 4; k++)
                            {
                                float px = x - 0.6f + k * 0.34f;
                                c.Frente(m, new[] { new Vector2(px, y - 0.105f), new Vector2(px + 0.15f, y - 0.105f), new Vector2(px + 0.27f, y + 0.105f), new Vector2(px + 0.12f, y + 0.105f) }, 0.084f, z);
                            }
                        }
                    });
                }
                alto = 1.08f;
            }
            else // estacas
            {
                largo = n * 0.7f;
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.08f, -0.05f), new Vector3(largo + 0.2f, 0.16f, 0.5f), 0.04f);
                for (int i = 0; i < n * 2 + 1; i++)
                {
                    float x = -largo * 0.5f + i * largo / (n * 2), h = c.Rango(1.15f, 1.6f);
                    var b = new Vector3(x, 0.1f, -0.2f); var d = new Vector3(c.Rango(-0.06f, 0.06f), 1f, 0.55f).normalized;
                    c.En(sano, () => c.Revolucion(m, b, d, 7, new Vector2(0.095f, 0f), new Vector2(0.085f, h - 0.32f), new Vector2(0f, h)));
                    c.Revolucion(Mat.MaderaOscura, b, d, 7, new Vector2(0.105f, 0f), new Vector2(0.105f, 0.2f));
                    if (i % 2 == 0 && i < n * 2) c.En(sano, () => c.Revolucion(m, new Vector3(x + 0.35f, 0.1f, -0.02f), new Vector3(0f, 0.6f, 1f), 6, new Vector2(0.07f, 0f), new Vector2(0.065f, 0.55f), new Vector2(0f, 0.8f)));
                }
                c.En(sano, () => c.Barra(Mat.MaderaOscura, new Vector3(-largo * 0.5f - 0.05f, 0.62f, 0.2f), new Vector3(largo * 0.5f + 0.05f, 0.62f, 0.2f), 0.07f, 7));
                alto = 1.35f;
            }

            if (remate == "cartel")
            {
                c.En(sano, () =>
                {
                    var o = new Vector3(largo * 0.22f, alto + 0.28f, 0.13f);
                    c.Barra(Mat.MaderaOscura, new Vector3(o.x, alto * 0.5f, 0.1f), o, 0.04f, 6);
                    c.Caja(Mat.Amarillo, o, new Vector3(0.7f, 0.42f, 0.05f), 0.015f, new Vector3(0f, 0f, -7f));
                    c.Caja(Mat.Negro, o + new Vector3(0f, 0.06f, 0.03f), new Vector3(0.5f, 0.07f, 0.012f), 0f, new Vector3(0f, 0f, -7f));
                    c.Caja(Mat.Rojo, o + new Vector3(0f, -0.09f, 0.03f), new Vector3(0.38f, 0.07f, 0.012f), 0f, new Vector3(0f, 0f, -7f));
                });
            }
            else if (remate == "faroles")
            {
                c.En(sano, () => c.Simetrico(s =>
                {
                    var o = new Vector3(s * largo * 0.38f, alto, 0f);
                    c.Barra(Mat.MetalOscuro, o - Vector3.up * 0.1f, o + Vector3.up * 0.1f, 0.04f, 6);
                    c.Cilindro(Mat.MetalOscuro, o + Vector3.up * 0.11f, 0.1f, 0.05f, Eje.Y, 8);
                    c.Cupula(Mat.LuzAmbar, o + Vector3.up * 0.13f, 0.085f, 0.15f, 8, 3);
                }));
            }
            else if (remate == "alambre" && forma != "erizos")
                c.En(sano, () => Espiral(new Vector3(-largo * 0.5f, alto + 0.14f, 0f), largo, 0.17f, Mathf.Max(5, Mathf.RoundToInt(largo * 3.5f)), 7));

            Restos(largo, forma);
        }

        // Concertina: vueltas de alambre a lo largo de X.
        void Espiral(Vector3 inicio, float largo, float r, int vueltas, int tramos)
        {
            int total = vueltas * tramos;
            var antes = inicio + new Vector3(0f, r, 0f);
            for (int i = 1; i <= total; i++)
            {
                float g = i * Mathf.PI * 2f / tramos;
                var p = inicio + new Vector3(largo * i / total, Mathf.Cos(g) * r, Mathf.Sin(g) * r);
                c.Barra(Mat.Metal, antes, p, 0.012f, 5);
                antes = p;
            }
        }

        // Perfil en T aproximado: dos alas cruzadas.
        void Viga(Vector3 a, Vector3 b, float ancho, Mat m)
        {
            var d = (b - a).normalized; float l = (b - a).magnitude;
            var u = Vector3.Cross(d, Vector3.up).normalized; var v = Vector3.Cross(d, u);
            c.Barra(m, a, b, ancho * 0.45f, 6);
            c.Barra(m, a + u * (ancho * 0.45f), b + u * (ancho * 0.45f), ancho * 0.22f, 5);
            c.Barra(m, a - u * (ancho * 0.45f), b - u * (ancho * 0.45f), ancho * 0.22f, 5);
        }

        void Neumatico(Vector3 p, Vector3 eje)
        {
            c.Revolucion(Mat.Goma, p, eje, 11, new Vector2(0.17f, -0.09f), new Vector2(0.28f, -0.13f), new Vector2(0.33f, -0.07f), new Vector2(0.33f, 0.07f), new Vector2(0.28f, 0.13f), new Vector2(0.17f, 0.09f));
            c.Revolucion(Mat.Negro, p, eje, 11, new Vector2(0.172f, -0.095f), new Vector2(0.172f, 0.095f));
        }

        void Restos(float largo, string forma)
        {
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            bool metal = forma == "erizos" || forma == "alambre";
            c.En(rotos, () =>
            {
                int k = Mathf.RoundToInt(largo * 7f);
                for (int i = 0; i < k; i++)
                {
                    var p = new Vector3(c.Rango(-largo * 0.55f, largo * 0.55f), 0.03f + (i % 4) * 0.03f, c.Rango(-0.75f, 0.75f));
                    var giro = new Vector3(c.Rango(-7f, 7f), c.Rango(0f, 180f), c.Rango(-10f, 10f));
                    if (forma == "sacos") { if (i % 2 == 0) c.Caja(Mat.Acento, p + Vector3.up * 0.05f, new Vector3(0.5f, 0.15f, 0.4f), 0.065f, giro); else c.Cupula(Mat.Arena, new Vector3(p.x, 0f, p.z), 0.24f, 0.13f, 8, 2); }
                    else if (forma == "neumaticos" && i % 3 == 0) Neumatico(new Vector3(p.x, 0.13f, p.z), Vector3.up);
                    else if (metal) c.Barra(i % 3 == 0 ? Mat.Metal : Mat.Acento, p, p + Quaternion.Euler(0f, giro.y, 0f) * new Vector3(c.Rango(0.25f, 0.6f), 0f, 0f), 0.035f, 5);
                    else c.Caja(i % 3 == 0 ? Mat.MaderaOscura : Mat.Acento, p, new Vector3(c.Rango(0.25f, 0.65f), 0.04f, c.Rango(0.07f, 0.17f)), 0f, giro);
                }
            });
        }
    }
}
