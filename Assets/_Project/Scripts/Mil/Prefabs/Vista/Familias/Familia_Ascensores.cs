using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Plataformas elevadoras. E: tipo(tijera|columnas|mastil|hidraulico|jaula|cremallera), planta(rect|redonda|larga|octogonal),
    // baranda(completa|tres|malla|ninguna), control(poste|consola|colgante|ninguno), techo(0|1), extra(rampa|motor|topes|contrapeso|ninguno).
    [FamiliaMil("ascensores", "mecanismos")]
    public sealed class Familia_Ascensores : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "tijera"), planta = f.Texto("planta", "rect"), baranda = f.Texto("baranda", "completa");
            string control = f.Texto("control", "poste"), extra = f.Texto("extra", "ninguno");
            float W = f.Num("ancho", 2f), L = planta == "larga" ? W * 1.7f : planta == "rect" ? W * 1.2f : W;
            float R = f.Num("recorrido", 2.5f);
            float y = tipo == "tijera" ? 0.95f : tipo == "hidraulico" ? 0.6f : 0.36f;   // cara superior de la plataforma
            float a = W * 0.5f, b = L * 0.5f;
            var sube = c.NuevoGrupo("Plataforma", new Vector3(0f, y, 0f), Mov.Desliza, Vector3.up, R);

            // ---- base
            c.Caja(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), new Vector3(W + 0.3f, 0.1f, L + 0.3f), 0.03f);
            if (tipo == "tijera")
            {
                var bajo = c.NuevoGrupo("TijeraBaja", new Vector3(0f, 0.1f, 0f), Mov.Oculta);
                var alto = c.NuevoGrupo("TijeraAlta", new Vector3(0f, 0.1f, 0f), Mov.Muestra);
                c.En(bajo, () => Tijera(c, a, b, 0.14f, y - 0.14f, 1));
                c.En(alto, () => Tijera(c, a, b, 0.14f, y + R - 0.14f, Mathf.Max(2, Mathf.RoundToInt(R / 0.9f) + 1)));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (a - 0.14f), 0.14f, 0f), new Vector3(0.12f, 0.1f, L * 0.86f), 0.02f));
            }
            else if (tipo == "hidraulico")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.27f, 0f), W * 0.2f, 0.36f, Eje.Y, 14);
                c.Anillo(Mat.Amarillo, new Vector3(0f, 0.45f, 0f), W * 0.2f, 0.07f, Eje.Y, 14, 5);
                c.Cilindro(Mat.Acero, new Vector3(0f, (y - 0.12f + 0.45f) * 0.5f, 0f), W * 0.11f, y - 0.5f, Eje.Y, 10);
                var embolo = c.NuevoGrupo("Embolo", new Vector3(0f, 0.45f, 0f), Mov.Muestra);
                c.En(embolo, () => c.Cilindro(Mat.Acero, new Vector3(0f, 0.45f + (y + R - 0.57f) * 0.5f, 0f), W * 0.1f, y + R - 0.57f, Eje.Y, 10));
                for (int i = 0; i < 4; i++)
                {
                    float g = (i + 0.5f) * Mathf.PI * 0.5f;
                    var d = new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g));
                    c.Barra(Mat.MetalOscuro, d * W * 0.48f + Vector3.up * 0.1f, d * W * 0.2f + Vector3.up * 0.42f, 0.05f, 6);
                }
            }
            else if (tipo == "columnas")
            {
                float h = y + R + 0.5f;
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    var p = new Vector3(sx * (a + 0.16f), 0f, sz * (b - 0.12f));
                    c.Caja(Mat.Amarillo, p + Vector3.up * h * 0.5f, new Vector3(0.16f, h, 0.16f), 0.035f);
                    c.Caja(Mat.MetalOscuro, p + Vector3.up * 0.13f, new Vector3(0.32f, 0.08f, 0.32f), 0.02f);
                    c.Caja(Mat.MetalOscuro, p + Vector3.up * h, new Vector3(0.24f, 0.14f, 0.24f), 0.04f);
                }));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * (a + 0.16f), h, 0f), new Vector3(0.1f, 0.1f, L - 0.24f), 0.02f));
                c.En(sube, () => c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.MetalOscuro, new Vector3(sx * (a + 0.16f), y - 0.06f, sz * (b - 0.12f)), new Vector3(0.26f, 0.26f, 0.26f), 0.05f))));
            }
            else if (tipo == "mastil")
            {
                float h = y + R + 1.5f;
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Amarillo, new Vector3(s * a * 0.45f, h * 0.5f, -b - 0.2f), new Vector3(0.16f, h, 0.2f), 0.035f);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * a * 0.45f, h * 0.4f, -b - 0.3f), new Vector3(s * a * 0.7f, 0.1f, -b - 0.9f), 0.05f, 6);
                });
                c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, h * (i + 1) / 4f - 0.05f, -b - 0.22f), new Vector3(a * 0.9f, 0.1f, 0.1f), 0.02f));
                c.Cilindro(Mat.Acero, new Vector3(0f, h + 0.08f, -b - 0.16f), 0.18f, 0.12f, Eje.X, 12);
                c.En(sube, () =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, y + 0.3f, -b - 0.04f), new Vector3(a * 1.3f, 0.8f, 0.1f), 0.025f);
                    c.Simetrico(s => c.Barra(Mat.Acero, new Vector3(s * a * 0.6f, y + 0.7f, -b), new Vector3(s * a * 0.6f, y - 0.04f, b * 0.3f), 0.03f, 6));
                });
            }
            else if (tipo == "jaula")
            {
                float h = y + R + 2.6f;
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(s * (a + 0.55f), 0.1f, 0f), new Vector3(s * (a + 0.14f), h, 0f), 0.08f, 8);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * (a + 0.14f), 0.1f, 0f), new Vector3(s * (a + 0.14f), h, 0f), 0.06f, 8);
                    c.Repetir(3, i => c.Barra(Mat.Gris, new Vector3(s * (a + 0.14f), h * (i + 1) / 4f, 0f), new Vector3(s * (a + 0.55f - 0.41f * (i + 1) / 4f), h * (i + 1) / 4f, 0f), 0.035f, 6));
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, h, 0f), new Vector3(W + 0.5f, 0.2f, 0.24f), 0.05f);
                c.Cilindro(Mat.Amarillo, new Vector3(0f, h + 0.24f, 0f), 0.24f, 0.14f, Eje.Z, 14);
                c.En(sube, () =>
                {
                    float ht = y + 2.15f;
                    c.Simetrico(sx => c.Simetrico(sz => c.Caja(Mat.Acento, new Vector3(sx * (a - 0.05f), (y + ht) * 0.5f, sz * (b - 0.05f)), new Vector3(0.09f, ht - y, 0.09f), 0.02f)));
                    c.Caja(Mat.Acento, new Vector3(0f, ht + 0.05f, 0f), new Vector3(W, 0.12f, L), 0.035f);
                });
                // cable: corto en reposo mas una extension abajo que se oculta al subir
                c.Barra(Mat.Acero, new Vector3(0f, h, 0f), new Vector3(0f, y + R + 2.2f, 0f), 0.025f, 6);
                var cable = c.NuevoGrupo("Cable", new Vector3(0f, y + R + 2.2f, 0f), Mov.Oculta);
                c.En(cable, () => c.Barra(Mat.Acero, new Vector3(0f, y + R + 2.2f, 0f), new Vector3(0f, y + 2.2f, 0f), 0.025f, 6));
            }
            else   // cremallera: torre reticulada detras
            {
                float h = y + R + 1.6f, z = -b - 0.36f, t = 0.24f;
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.Rojo, new Vector3(sx * t, 0.1f, z + sz * t), new Vector3(sx * t, h, z + sz * t), 0.045f, 6)));
                int n = Mathf.Max(4, (int)(h / 0.55f));
                for (int i = 0; i < n; i++)
                {
                    float y0 = 0.1f + (h - 0.1f) * i / n, y1 = 0.1f + (h - 0.1f) * (i + 1) / n, s = i % 2 == 0 ? 1f : -1f;
                    c.Barra(Mat.Rojo, new Vector3(-t * s, y0, z + t), new Vector3(t * s, y1, z + t), 0.025f, 5);
                    c.Simetrico(sx => c.Barra(Mat.Rojo, new Vector3(sx * t, y0, z - t * s), new Vector3(sx * t, y1, z + t * s), 0.025f, 5));
                }
                c.Repetir((int)(h / 0.18f), i => c.Caja(Mat.Acero, new Vector3(0f, 0.2f + i * 0.18f, z + t + 0.06f), new Vector3(0.1f, 0.08f, 0.08f)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, h, z), new Vector3(0.66f, 0.14f, 0.66f), 0.04f);
                c.En(sube, () =>
                {
                    c.Caja(Mat.Amarillo, new Vector3(0f, y + 0.25f, -b - 0.01f), new Vector3(0.66f, 0.6f, 0.14f), 0.035f);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 0.66f, -b + 0.02f), 0.14f, 0.34f, Eje.X, 10);
                });
            }

            // ---- plataforma
            c.En(sube, () =>
            {
                Vector2[] xz;
                if (planta == "redonda") { xz = new Vector2[16]; for (int i = 0; i < 16; i++) { float g = i * Mathf.PI / 8f; xz[i] = new Vector2(Mathf.Cos(g) * a * 1.08f, Mathf.Sin(g) * a * 1.08f); } }
                else if (planta == "octogonal") xz = new[] { new Vector2(-a * 0.5f, -b), new Vector2(a * 0.5f, -b), new Vector2(a, -b * 0.5f), new Vector2(a, b * 0.5f), new Vector2(a * 0.5f, b), new Vector2(-a * 0.5f, b), new Vector2(-a, b * 0.5f), new Vector2(-a, -b * 0.5f) };
                else xz = new[] { new Vector2(-a, -b), new Vector2(a, -b), new Vector2(a, b), new Vector2(-a, b) };
                c.Planta(Mat.Acento, xz, 0.16f, y - 0.08f, 0.96f);
                c.Planta(Mat.MetalOscuro, xz, 0.03f, y + 0.012f, 1f);
                c.Repetir(5, i => c.Caja(Mat.Acero, new Vector3(0f, y + 0.035f, (i - 2) * L * 0.14f), new Vector3(W * 0.66f, 0.016f, 0.07f), 0.004f));
                c.Caja(Mat.Amarillo, new Vector3(0f, y + 0.035f, b - 0.07f), new Vector3(planta == "rect" || planta == "larga" ? W - 0.1f : a * 0.9f, 0.018f, 0.1f), 0.004f);

                if (baranda != "ninguna")
                {
                    // aristas protegidas: todas menos la del frente (+Z); 'tres' deja ademas libre la de atras
                    int n = xz.Length;
                    for (int i = 0; i < n; i++)
                    {
                        var p = xz[i] * 0.95f; var q = xz[(i + 1) % n] * 0.95f; var m = (p + q) * 0.5f;
                        if (m.y > b * 0.7f && Mathf.Abs(m.x) < a * 0.45f) continue;
                        if (baranda == "tres" && m.y < -b * 0.7f && Mathf.Abs(m.x) < a * 0.45f) continue;
                        var p3 = new Vector3(p.x, y, p.y); var q3 = new Vector3(q.x, y, q.y);
                        var up = Vector3.up * 1f;
                        c.Barra(Mat.Amarillo, p3, p3 + up, 0.032f, 6);
                        c.Barra(Mat.Amarillo, q3, q3 + up, 0.032f, 6);
                        c.Barra(Mat.Amarillo, p3 + up, q3 + up, 0.038f, 6);
                        if (baranda == "malla")
                        {
                            var d = q - p; float ang = -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                            c.Caja(Mat.Gris, new Vector3(m.x, y + 0.34f, m.y), new Vector3(d.magnitude, 0.64f, 0.035f), 0f, new Vector3(0f, ang, 0f));
                        }
                        else c.Barra(Mat.Amarillo, p3 + up * 0.55f, q3 + up * 0.55f, 0.025f, 5);
                    }
                }
                float xc = a * 0.78f, zc = b * 0.6f;
                if (planta == "redonda" || planta == "octogonal") { xc = a * 0.62f; zc = b * 0.55f; }
                if (control == "poste")
                {
                    c.Cilindro(Mat.MetalOscuro, new Vector3(xc, y + 0.5f, zc), 0.045f, 1f, Eje.Y, 8);
                    c.Caja(Mat.Gris, new Vector3(xc, y + 1.05f, zc), new Vector3(0.24f, 0.26f, 0.18f), 0.045f);
                    Botones(c, new Vector3(xc, y + 1.05f, zc + 0.09f));
                }
                else if (control == "consola")
                {
                    c.Perfil(Mat.Gris, new[] { new Vector2(zc - 0.2f, y), new Vector2(zc + 0.14f, y), new Vector2(zc + 0.2f, y + 0.82f), new Vector2(zc - 0.14f, y + 1.04f), new Vector2(zc - 0.2f, y + 1.04f) }, 0.46f, xc - 0.12f, 0.9f);
                    Botones(c, new Vector3(xc - 0.12f, y + 0.66f, zc + 0.185f));
                }
                else if (control == "colgante")
                {
                    float zp = -b * 0.6f;
                    c.Barra(Mat.MetalOscuro, new Vector3(xc, y, zp), new Vector3(xc, y + 1.85f, zp), 0.035f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(xc, y + 1.85f, zp), new Vector3(xc - 0.4f, y + 1.85f, zc * 0.3f), 0.03f, 6);
                    c.Cable(Mat.Negro, 0.014f, 5, new Vector3(xc - 0.4f, y + 1.85f, zc * 0.3f), new Vector3(xc - 0.4f, y + 1.3f, zc * 0.3f));
                    c.Caja(Mat.Amarillo, new Vector3(xc - 0.4f, y + 1.15f, zc * 0.3f), new Vector3(0.16f, 0.34f, 0.11f), 0.035f);
                    Botones(c, new Vector3(xc - 0.4f, y + 1.15f, zc * 0.3f + 0.055f));
                }
                if (f.Si("techo") && tipo != "jaula")
                {
                    c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * a * 0.66f, y, sz * b * 0.66f), new Vector3(sx * a * 0.66f, y + 2.1f, sz * b * 0.66f), 0.035f, 6)));
                    c.Perfil(Mat.Acento, new[] { new Vector2(-b * 0.85f, y + 2.08f), new Vector2(0f, y + 2.34f), new Vector2(b * 0.85f, y + 2.08f), new Vector2(0f, y + 2.18f) }, W * 0.88f);
                }
            });

            // ---- extras fijos
            float fz = L * 0.5f + 0.15f;
            if (extra == "rampa")
            {
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(fz - 0.02f, 0f), new Vector2(fz + 1f, 0f), new Vector2(fz - 0.02f, y * 0.94f) }, W * 0.75f);
                c.Simetrico(s => c.Perfil(Mat.Amarillo, new[] { new Vector2(fz - 0.02f, 0f), new Vector2(fz + 1.05f, 0f), new Vector2(fz + 1.05f, 0.06f), new Vector2(fz - 0.02f, y) }, 0.09f, s * (W * 0.375f + 0.04f)));
            }
            else if (extra == "motor")
            {
                float x = a + 0.62f;
                c.Caja(Mat.Verde, new Vector3(x, 0.3f, 0f), new Vector3(0.44f, 0.5f, 0.7f), 0.08f);
                c.Cilindro(Mat.Acero, new Vector3(x, 0.68f, -0.05f), 0.16f, 0.5f, Eje.Z, 12);
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, 0.68f, 0.24f), 0.12f, 0.1f, Eje.Z, 10);
                c.Cable(Mat.Negro, 0.035f, 6, new Vector3(x, 0.45f, 0.36f), new Vector3(x - 0.2f, 0.12f, 0.6f), new Vector3(a * 0.5f, 0.12f, b * 0.4f));
                c.Caja(Mat.Hormigon, new Vector3(x, 0.03f, 0f), new Vector3(0.6f, 0.06f, 0.86f), 0.015f);
            }
            else if (extra == "topes")
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    var p = new Vector3(sx * (a + 0.55f), 0f, sz * (b + 0.15f));
                    c.Cilindro(Mat.Amarillo, p + Vector3.up * 0.42f, 0.09f, 0.84f, Eje.Y, 8);
                    c.Cilindro(Mat.Negro, p + Vector3.up * 0.62f, 0.096f, 0.14f, Eje.Y, 8);
                    c.Cilindro(Mat.MetalOscuro, p + Vector3.up * 0.03f, 0.18f, 0.06f, Eje.Y, 8);
                }));
            else if (extra == "contrapeso")
            {
                float x = a + 0.62f, h = y + R + 0.6f;
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(x + s * 0.2f, 0f, 0f), new Vector3(x + s * 0.2f, h, 0f), 0.04f, 6));
                c.Caja(Mat.MetalOscuro, new Vector3(x, h, 0f), new Vector3(0.56f, 0.12f, 0.18f), 0.03f);
                var peso = c.NuevoGrupo("Contrapeso", new Vector3(x, R, 0f), Mov.Desliza, Vector3.down, R);
                c.En(peso, () => c.Repetir(4, i => c.Caja(i % 2 == 0 ? Mat.Gris : Mat.Amarillo, new Vector3(x, R - 0.3f + i * 0.17f, 0f), new Vector3(0.34f, 0.16f, 0.3f), 0.035f)));
                c.Barra(Mat.Acero, new Vector3(x, h, 0f), new Vector3(x, R + 0.3f, 0f), 0.018f, 5);
            }

            // ---- piloto en el borde de la plataforma
            var pl = new Vector3(a * 0.3f, y - 0.08f, (planta == "redonda" ? a * 1.06f : b) + 0.005f);
            c.En(sube, () => c.Caja(Mat.LuzRoja, pl, new Vector3(0.18f, 0.08f, 0.04f), 0.012f));
            var on = c.NuevoGrupo("Piloto", pl, Mov.Muestra, padre: sube);
            c.En(on, () => c.Caja(Mat.LuzVerde, pl + Vector3.forward * 0.012f, new Vector3(0.19f, 0.09f, 0.04f), 0.012f));

            c.Colision(new Vector3(0f, y * 0.5f, 0f), new Vector3(W, y, L));
        }

        static void Tijera(ConstructorDePieza c, float a, float b, float y0, float y1, int pisos)
        {
            float h = (y1 - y0) / pisos, z = b * 0.8f;
            for (int k = 0; k < pisos; k++)
            {
                float p = y0 + h * k, q = p + h;
                c.Simetrico(s =>
                {
                    float x = s * (a - 0.14f);
                    c.Barra(Mat.Acero, new Vector3(x, p, -z), new Vector3(x, q - 0.05f, z), 0.05f, 6);
                    c.Barra(Mat.Acero, new Vector3(x - s * 0.08f, p, z), new Vector3(x - s * 0.08f, q - 0.05f, -z), 0.05f, 6);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x - s * 0.04f, p + h * 0.5f - 0.025f, 0f), 0.08f, 0.2f, Eje.X, 8);
                });
                c.Barra(Mat.MetalOscuro, new Vector3(-a + 0.14f, q - 0.05f, z), new Vector3(a - 0.14f, q - 0.05f, z), 0.035f, 6);
                c.Barra(Mat.MetalOscuro, new Vector3(-a + 0.14f, q - 0.05f, -z), new Vector3(a - 0.14f, q - 0.05f, -z), 0.035f, 6);
            }
        }

        static void Botones(ConstructorDePieza c, Vector3 p)
        {
            c.Cilindro(Mat.Verde, p + Vector3.up * 0.05f, 0.04f, 0.04f, Eje.Z, 8);
            c.Cilindro(Mat.Rojo, p - Vector3.up * 0.05f, 0.04f, 0.04f, Eje.Z, 8);
        }
    }
}
