using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Botes, canoas y barcazas. E: tipo(inflable|canoa|balancines|desembarco|ponton|carguera|semirrigido|balsa),
    // motor(fuera|doble|cola_larga|chorro|paletas|ninguno), cubierta(ninguna|toldo|arco|casilla|consola|techo_paja), carga(ninguna|sacos|cajones|contenedores|barriles|remos),
    // armas(ninguna|metralleta|canon).
    [FamiliaMil("botes", "agua")]
    public sealed class Familia_Botes : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string tipo = f.Texto("tipo", "inflable"), motor = f.Texto("motor", "fuera"), cubierta = f.Texto("cubierta", "ninguna");
            string carga = f.Texto("carga", "ninguna"), arma = f.Texto("armas", "ninguna");
            float l = f.Num("largo", 4.5f), a = f.Num("ancho", 2f);
            var chapa = Mat.Acento;
            float z0 = -l * 0.5f, piso, borda, zPopa = z0;

            if (tipo == "inflable" || tipo == "semirrigido")
            {
                float r = a * 0.16f, x = a * 0.5f - r;
                float yt = tipo == "semirrigido" ? 0.72f : r + 0.04f;
                if (tipo == "semirrigido")
                {
                    c.Casco(Mat.Blanco, 0f, (z0 + 0.1f, a * 0.66f, 0.12f, 0.68f, 0.3f), (l * 0.15f, a * 0.66f, 0f, 0.68f, 0.4f), (l * 0.38f, a * 0.3f, 0.2f, 0.72f, 0.4f), (l * 0.46f, a * 0.04f, 0.5f, 0.74f, 0.3f));
                }
                else c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.12f, -l * 0.08f), new Vector3(x * 2f, 0.16f, l * 0.72f), 0.04f);
                piso = tipo == "semirrigido" ? 0.68f : 0.2f;
                borda = yt + r;
                var pts = new[]
                {
                    new Vector3(-x, yt, z0), new Vector3(-x, yt, l * 0.16f), new Vector3(-x * 0.72f, yt + 0.06f, l * 0.34f), new Vector3(0f, yt + 0.14f, l * 0.5f - r),
                    new Vector3(x * 0.72f, yt + 0.06f, l * 0.34f), new Vector3(x, yt, l * 0.16f), new Vector3(x, yt, z0)
                };
                c.Cable(chapa, r, 14, pts);
                c.Simetrico(s =>
                {
                    c.Cono(Mat.MetalOscuro, new Vector3(s * x, yt, z0 - 0.17f), r * 0.45f, r, 0.34f, Eje.Z, 14);
                    c.Cable(Mat.MetalOscuro, 0.022f, 6, new Vector3(s * (x + r * 0.75f), yt + r * 0.7f, z0 + 0.2f), new Vector3(s * (x + r * 0.95f), yt + r * 0.35f, -l * 0.08f), new Vector3(s * (x + r * 0.75f), yt + r * 0.7f, l * 0.14f));
                    c.Repetir(3, i => c.Cilindro(Mat.MetalOscuro, new Vector3(s * x, yt + r, z0 + 0.3f + i * l * 0.22f), r * 0.28f, 0.05f, Eje.Y, 10));
                });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yt, z0 + 0.12f), new Vector3(x * 2f, r * 1.7f, 0.1f), 0.025f);
                zPopa = z0 + 0.05f;
                c.Colision(new Vector3(0f, borda * 0.5f, 0f), new Vector3(a, borda, l));
            }
            else if (tipo == "canoa" || tipo == "balancines")
            {
                piso = 0.16f; borda = 0.62f;
                Cascara(c, chapa, (z0, a * 0.04f, 0.45f, 0.95f), (z0 + l * 0.14f, a * 0.34f, 0.08f, 0.68f), (-l * 0.15f, a * 0.5f, 0f, 0.6f), (l * 0.2f, a * 0.48f, 0f, 0.6f), (l * 0.37f, a * 0.3f, 0.08f, 0.72f), (l * 0.5f, a * 0.04f, 0.5f, 1.05f));
                c.Repetir(4, i => c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.47f, -l * 0.27f + i * l * 0.17f), new Vector3(a * (i == 0 || i == 3 ? 0.8f : 0.96f), 0.07f, 0.24f), 0.02f));
                c.Repetir(9, i => c.Caja(Mat.Madera, new Vector3(0f, 0.15f, -l * 0.24f + i * l * 0.06f), new Vector3(a * 0.5f, 0.06f, 0.1f), 0.015f));
                zPopa = z0 + l * 0.12f;
                if (tipo == "balancines")
                {
                    float xo = a * 1.55f;
                    c.Simetrico(s =>
                    {
                        c.Revolucion(Mat.Madera, new Vector3(s * xo, 0.2f, 0f), Eje.Z, 12, new Vector2(0f, -l * 0.34f), new Vector2(0.17f, -l * 0.2f), new Vector2(0.19f, l * 0.2f), new Vector2(0f, l * 0.36f));
                        c.Simetrico(t => c.Cable(Mat.MaderaOscura, 0.055f, 8, new Vector3(s * a * 0.3f, 0.66f, t * l * 0.15f), new Vector3(s * xo * 0.75f, 0.82f, t * l * 0.15f), new Vector3(s * xo, 0.28f, t * l * 0.15f)));
                    });
                }
                c.Colision(new Vector3(0f, 0.35f, 0f), new Vector3(tipo == "balancines" ? a * 3.3f : a, 0.7f, l));
            }
            else if (tipo == "desembarco")
            {
                piso = 0.5f; borda = 1.55f;
                c.Casco(Mat.MetalOscuro, 0f, (z0, a * 0.95f, 0.1f, 0.52f, 0.1f), (l * 0.3f, a * 0.95f, 0f, 0.52f, 0.15f), (l * 0.42f, a * 0.95f, 0.3f, 0.52f, 0.1f));
                c.Simetrico(s =>
                {
                    c.Caja(chapa, new Vector3(s * a * 0.46f, 1.0f, -l * 0.04f), new Vector3(a * 0.08f, 1.1f, l * 0.92f), 0.04f);
                    c.Repetir(7, i => c.Caja(chapa, new Vector3(s * a * 0.51f, 0.95f, -l * 0.42f + i * l * 0.13f), new Vector3(0.08f, 1.0f, 0.14f), 0.025f));
                });
                c.Caja(chapa, new Vector3(0f, 1.0f, z0 + 0.1f), new Vector3(a * 0.9f, 1.1f, 0.18f), 0.05f);
                // rampa de proa levantada
                c.Caja(Mat.Metal, new Vector3(0f, 1.15f, l * 0.46f), new Vector3(a * 0.84f, 1.55f, 0.14f), 0.045f, new Vector3(22f, 0f, 0f));
                c.Repetir(4, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.68f + i * 0.33f, l * 0.46f - 0.19f + i * 0.133f + 0.29f), new Vector3(a * 0.8f, 0.07f, 0.07f), 0.02f, new Vector3(22f, 0f, 0f)));
                c.Caja(chapa, new Vector3(-a * 0.28f, 1.55f, z0 + 0.75f), new Vector3(a * 0.36f, 1.6f, 1.2f), 0.14f);
                c.Caja(Mat.Vidrio, new Vector3(-a * 0.28f, 2.12f, z0 + 1.34f), new Vector3(a * 0.3f, 0.32f, 0.06f), 0.015f);
                c.Colision(new Vector3(0f, 0.8f, 0f), new Vector3(a, 1.6f, l));
                zPopa = z0;
            }
            else if (tipo == "ponton")
            {
                piso = 0.72f; borda = 0.72f;
                c.Simetrico(s =>
                {
                    c.Revolucion(Mat.Metal, new Vector3(s * a * 0.33f, 0.28f, 0f), Eje.Z, 16, new Vector2(0.25f, -l * 0.47f), new Vector2(0.28f, -l * 0.3f), new Vector2(0.28f, l * 0.3f), new Vector2(0f, l * 0.5f));
                    c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(s * a * 0.33f, 0.56f, -l * 0.3f + i * l * 0.28f), new Vector3(0.2f, 0.18f, 0.3f), 0.04f));
                });
                c.Caja(chapa, new Vector3(0f, 0.65f, -l * 0.03f), new Vector3(a, 0.14f, l * 0.9f), 0.04f);
                c.Simetrico(s =>
                {
                    float x = s * a * 0.47f;
                    c.Repetir(6, i => c.Barra(Mat.Metal, new Vector3(x, 0.7f, -l * 0.46f + i * l * 0.17f), new Vector3(x, 1.45f, -l * 0.46f + i * l * 0.17f), 0.035f));
                    c.Barra(Mat.Metal, new Vector3(x, 1.45f, -l * 0.46f), new Vector3(x, 1.45f, l * 0.39f), 0.045f);
                });
                c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * a * 0.3f, 0.95f, -l * 0.05f), new Vector3(0.55f, 0.45f, l * 0.3f), 0.12f));
                c.Colision(new Vector3(0f, 0.6f, 0f), new Vector3(a, 1.2f, l));
            }
            else if (tipo == "carguera")
            {
                piso = 1.05f; borda = 1.3f;
                c.Casco(Mat.MetalOscuro, 0f, (z0, a * 0.85f, 0.2f, 0.62f, 0.12f), (-l * 0.3f, a * 0.94f, 0f, 0.62f, 0.18f), (l * 0.34f, a * 0.94f, 0f, 0.62f, 0.18f), (l * 0.5f, a * 0.55f, 0.4f, 0.66f, 0.2f));
                c.Casco(chapa, 0f, (z0, a * 0.95f, 0.6f, 1.05f, 0.05f), (l * 0.34f, a, 0.6f, 1.05f, 0.05f), (l * 0.52f, a * 0.62f, 0.64f, 1.15f, 0.1f));
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * a * 0.47f, 1.15f, -l * 0.07f), new Vector3(0.12f, 0.26f, l * 0.8f), 0.04f));
                c.Simetrico(s => c.Repetir(6, i => c.Cilindro(Mat.Goma, new Vector3(s * a * 0.52f, 0.75f, -l * 0.4f + i * l * 0.14f), 0.3f, 0.16f, Eje.X, 14)));
                c.Colision(new Vector3(0f, 0.65f, 0f), new Vector3(a, 1.3f, l));
            }
            else   // balsa de bidones
            {
                piso = 0.72f; borda = 0.72f;
                c.Simetrico(s => c.Repetir(4, i =>
                {
                    float z = -l * 0.34f + i * l * 0.22f;
                    c.Cilindro(Mat.Metal, new Vector3(s * a * 0.3f, 0.34f, z), 0.33f, a * 0.34f, Eje.X, 14);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(s * a * 0.3f, 0.34f, z), 0.345f, 0.09f, Eje.X, 14);
                }));
                c.Repetir(11, i => c.Caja(i % 2 == 0 ? Mat.Madera : Mat.MaderaOscura, new Vector3(c.Rango(-0.08f, 0.08f), 0.65f, -l * 0.44f + i * l * 0.088f), new Vector3(a * 0.96f, 0.12f, l * 0.083f), 0.02f));
                c.Colision(new Vector3(0f, 0.4f, 0f), new Vector3(a, 0.8f, l));
                zPopa = -l * 0.46f;
            }

            // ---- propulsion
            if (motor == "fuera" || motor == "doble")
            {
                int n = motor == "doble" ? 2 : 1;
                for (int i = 0; i < n; i++)
                {
                    float x = (i - (n - 1) * 0.5f) * 0.55f, y = borda + 0.02f;
                    float z = zPopa - 0.36f;
                    c.Caja(Mat.Metal, new Vector3(x, borda - 0.1f, zPopa - 0.12f), new Vector3(0.2f, 0.16f, 0.4f), 0.04f);
                    c.Caja(Mat.Goma, new Vector3(x, y + 0.12f, z), new Vector3(0.38f, 0.46f, 0.5f), 0.15f);
                    c.Barra(Mat.Metal, new Vector3(x, y, z), new Vector3(x, 0.16f, z), 0.085f);
                    Helice(c, "Helice_" + i, new Vector3(x, 0.16f, z - 0.18f));
                    c.Caja(Mat.Metal, new Vector3(x, 0.16f, z), new Vector3(0.1f, 0.13f, 0.32f), 0.04f);
                    c.Barra(Mat.MetalOscuro, new Vector3(x, y + 0.05f, z + 0.2f), new Vector3(x + 0.12f, y + 0.1f, z + 0.75f), 0.035f);
                }
            }
            else if (motor == "cola_larga")
            {
                var m = new Vector3(0f, 1.05f, zPopa + 0.2f);
                c.Barra(Mat.Metal, new Vector3(0f, 0.6f, m.z), m, 0.08f);
                c.Caja(Mat.MetalOscuro, m + new Vector3(0f, 0.12f, 0f), new Vector3(0.4f, 0.4f, 0.55f), 0.1f);
                c.Cilindro(Mat.Metal, m + new Vector3(0f, 0.38f, 0.08f), 0.13f, 0.14f, Eje.Y, 12);
                var fin = new Vector3(0f, 0.2f, z0 - l * 0.24f);
                c.Barra(Mat.Metal, m + new Vector3(0f, 0.05f, -0.2f), fin, 0.045f);
                c.Barra(Mat.MetalOscuro, m + new Vector3(0f, 0.1f, 0.2f), m + new Vector3(0f, 0.3f, 1.0f), 0.035f);
                Helice(c, "Helice", fin);
                Butaca(c, new Vector3(0f, 0.45f, zPopa + 0.95f));
                c.Cilindro(Mat.Arena, new Vector3(a * 0.18f, 0.3f, zPopa + 0.55f), 0.14f, 0.34f, Eje.Y, 12);
            }
            else if (motor == "chorro")
                c.Simetrico(s => { c.Tubo(Mat.MetalOscuro, new Vector3(s * a * 0.2f, 0.45f, z0 - 0.1f), 0.2f, 0.13f, 0.45f, Eje.Z, 14); });
            else if (motor == "paletas")
            {
                var p = new Vector3(0f, 0.75f, z0 - 0.45f);
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(s * a * 0.44f, 0.65f, z0 + 0.4f), new Vector3(s * a * 0.44f, p.y, p.z), 0.09f));
                var g = c.NuevoGrupo("RuedaPaletas", p, Mov.Giro, Vector3.right, 0.8f);
                c.En(g, () =>
                {
                    c.Cilindro(Mat.Metal, p, 0.09f, a * 0.96f, Eje.X, 10);
                    for (int i = 0; i < 8; i++)
                    {
                        var rot = Quaternion.Euler(i * 45f, 0f, 0f);
                        c.Caja(Mat.Madera, p + rot * new Vector3(0f, 0.55f, 0f), new Vector3(a * 0.68f, 0.32f, 0.07f), 0.02f, new Vector3(i * 45f, 0f, 0f));
                        c.Simetrico(s => c.Barra(Mat.MaderaOscura, p + new Vector3(s * a * 0.3f, 0f, 0f), p + new Vector3(s * a * 0.3f, 0f, 0f) + rot * new Vector3(0f, 0.55f, 0f), 0.04f));
                    }
                });
            }

            // ---- superestructura
            if (cubierta == "toldo" || cubierta == "techo_paja")
            {
                float y = piso + 1.6f, x = a * 0.4f, z1 = tipo == "ponton" ? -l * 0.32f : -l * 0.2f, z2 = tipo == "ponton" ? l * 0.2f : l * 0.14f;
                c.Simetrico(s => { c.Barra(Mat.Metal, new Vector3(s * x, piso, z1), new Vector3(s * x, y, z1), 0.035f); c.Barra(Mat.Metal, new Vector3(s * x, piso, z2), new Vector3(s * x, y, z2), 0.035f); });
                if (cubierta == "toldo") c.Casco(tipo == "ponton" ? Mat.Blanco : chapa, 0f, (z1 - 0.2f, a * 0.92f, y - 0.03f, y + 0.14f, 0.3f), (z2 + 0.2f, a * 0.92f, y - 0.03f, y + 0.14f, 0.3f));
                else
                {
                    c.Simetrico(s => c.Caja(Mat.Arena, new Vector3(s * a * 0.3f, y + 0.18f, (z1 + z2) * 0.5f), new Vector3(a * 0.72f, 0.14f, z2 - z1 + 0.6f), 0.04f, new Vector3(0f, 0f, -s * 25f)));
                    c.Barra(Mat.MaderaOscura, new Vector3(0f, y + 0.34f, z1 - 0.4f), new Vector3(0f, y + 0.34f, z2 + 0.4f), 0.07f);
                }
            }
            else if (cubierta == "arco")
            {
                float y = borda + 1.0f, x = a * 0.36f, z = -l * 0.34f;
                c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.055f, 10, new Vector3(s * x, borda - 0.08f, z + 0.3f), new Vector3(s * x * 0.8f, y, z), new Vector3(0f, y, z)));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * x, borda - 0.08f, z - 0.3f), new Vector3(s * x * 0.8f, y, z), 0.045f));
                c.Esfera(Mat.Blanco, new Vector3(0f, y + 0.14f, z), 0.17f, 12, 6);
                c.Barra(Mat.Metal, new Vector3(x * 0.6f, y, z), new Vector3(x * 0.8f, y + 0.9f, z - 0.3f), 0.02f, 6);
            }
            else if (cubierta == "casilla")
            {
                float w = a * (tipo == "balsa" ? 0.6f : 0.66f), d = l * (tipo == "balsa" ? 0.3f : 0.17f);
                float z = tipo == "balsa" ? -l * 0.18f : -l * 0.34f, y = piso - 0.05f;
                var pared = tipo == "balsa" ? Mat.Madera : chapa;
                c.Caja(pared, new Vector3(0f, y + 0.75f, z), new Vector3(w, 1.5f, d), 0.08f);
                c.Simetrico(s => c.Caja(tipo == "balsa" ? Mat.Metal : Mat.Blanco, new Vector3(s * w * 0.27f, y + 1.68f, z), new Vector3(w * 0.62f, 0.1f, d * 1.18f), 0.03f, new Vector3(0f, 0f, -s * (tipo == "balsa" ? 18f : 5f))));
                c.Caja(Mat.Vidrio, new Vector3(0f, y + 1.1f, z + d * 0.5f), new Vector3(w * 0.75f, 0.4f, 0.05f), 0.015f);
                c.Caja(Mat.MetalOscuro, new Vector3(w * 0.5f, y + 0.6f, z), new Vector3(0.05f, 1.1f, 0.6f), 0.015f);
                c.Barra(Mat.MetalOscuro, new Vector3(-w * 0.3f, y + 1.55f, z - d * 0.2f), new Vector3(-w * 0.3f, y + 2.4f, z - d * 0.2f), 0.09f);
            }
            else if (cubierta == "consola")
            {
                c.Caja(chapa, new Vector3(0f, piso + 0.45f, l * 0.02f), new Vector3(0.6f, 0.9f, 0.55f), 0.12f);
                c.Caja(Mat.Vidrio, new Vector3(0f, piso + 1.05f, l * 0.02f + 0.22f), new Vector3(0.58f, 0.4f, 0.05f), 0.015f, new Vector3(-22f, 0f, 0f));
                c.Repetir(2, i => { float z = -l * 0.14f - i * 0.75f; c.Caja(Mat.MetalOscuro, new Vector3(0f, piso + 0.3f, z), new Vector3(0.4f, 0.6f, 0.55f), 0.1f); c.Caja(Mat.Goma, new Vector3(0f, piso + 0.7f, z - 0.24f), new Vector3(0.42f, 0.35f, 0.1f), 0.04f); });
                Butaca(c, new Vector3(0f, piso + 0.3f, -l * 0.12f));
            }

            // cornamusas
            float bx = tipo == "canoa" || tipo == "balancines" ? a * 0.47f : tipo == "desembarco" ? a * 0.46f : a * 0.4f;
            float by = tipo == "canoa" || tipo == "balancines" ? 0.64f : borda + 0.02f;
            if (tipo != "inflable" && tipo != "semirrigido" && tipo != "balsa")
                c.Simetrico(t => c.Repetir(2, i => c.Cilindro(Mat.MetalOscuro, new Vector3(t * bx, by, -l * 0.12f + i * l * 0.3f), 0.05f, 0.12f, Eje.Y, 8)));

            // ---- carga
            if (carga == "sacos")
                c.Repetir(6, i => c.Caja(Mat.Arena, new Vector3(c.Rango(-0.12f, 0.12f), piso + 0.18f + (i / 3) * 0.24f, l * 0.02f + (i % 3) * 0.52f - (i / 3) * 0.1f), new Vector3(a * 0.55f, 0.28f, 0.48f), 0.12f, new Vector3(0f, c.Rango(-15f, 15f), 0f)));
            else if (carga == "cajones")
            {
                float z = tipo == "balsa" ? l * 0.2f : l * 0.08f;
                c.Repetir(4, i => c.Caja(Mat.Madera, new Vector3(-a * 0.14f + (i % 2) * a * 0.28f, piso + 0.24f, z + (i / 2) * 0.62f), new Vector3(a * 0.24f, 0.5f, 0.55f), 0.04f, new Vector3(0f, c.Rango(-10f, 10f), 0f)));
                c.Caja(Mat.MaderaOscura, new Vector3(0f, piso + 0.69f, z + 0.3f), new Vector3(a * 0.3f, 0.42f, 0.55f), 0.04f, new Vector3(0f, 20f, 0f));
            }
            else if (carga == "contenedores")
            {
                var tonos = new[] { Mat.Rojo, Mat.Blanco, Mat.Rojo, Mat.Blanco };
                for (int i = 0; i < 4; i++)
                {
                    float x = i < 2 ? (i == 0 ? -1f : 1f) * a * 0.22f : (i == 2 ? -a * 0.22f : a * 0.22f);
                    float z = i < 2 ? l * 0.2f : -l * 0.07f;
                    float alto = i == 2 ? 2.2f : 1.1f;
                    c.Caja(tonos[i], new Vector3(x, piso + alto * 0.5f - 0.02f, z), new Vector3(a * 0.4f, alto, l * 0.24f), 0.05f);
                    c.Simetrico(s => c.Repetir(6, k => c.Caja(Mat.MetalOscuro, new Vector3(x + s * a * 0.2f, piso + alto * 0.5f, z - l * 0.1f + k * l * 0.04f), new Vector3(0.04f, alto * 0.86f, 0.09f), 0.012f)));
                }
            }
            else if (carga == "barriles")
                c.Repetir(5, i =>
                {
                    var p = new Vector3(-a * 0.2f + (i % 2) * a * 0.4f, piso + 0.4f, l * 0.06f + (i / 2) * 0.75f);
                    c.Cilindro(Mat.Rojo, p, 0.29f, 0.84f, Eje.Y, 14);
                    c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, s * 0.22f, 0f), 0.305f, 0.06f, Eje.Y, 14));
                });
            else if (carga == "remos")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * a * 0.5f, borda + 0.06f, -l * 0.03f);
                    var mango = new Vector3(s * a * 0.12f, borda + 0.2f, -l * 0.03f);
                    var punta = new Vector3(s * a * 1.15f, 0.3f, -l * 0.12f);
                    c.Cable(Mat.Madera, 0.04f, 8, mango, p, punta);
                    c.Caja(Mat.MaderaOscura, punta, new Vector3(0.55f, 0.06f, 0.22f), 0.02f, new Vector3(0f, -s * 10f, -s * 30f));
                    c.Cilindro(Mat.Metal, p, 0.07f, 0.12f, Eje.Y, 8);
                });

            // ---- asientos y armas
            int asientos = f.Entero("asientos", 2);
            for (int i = 0; i < asientos; i++) c.Asiento(new Vector3((i % 2 == 0 ? -1f : 1f) * a * 0.15f, piso + 0.45f, -l * 0.28f + (i / 2) * 0.8f));
            if (arma != "ninguna")
            {
                bool canon = arma == "canon";
                float z = tipo == "balsa" ? l * 0.36f : l * 0.28f;
                var piv = new Vector3(0f, piso + (canon ? 0.95f : tipo == "desembarco" ? 1.45f : 0.95f), z);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, (piso - 0.1f + piv.y) * 0.5f, z), canon ? 0.3f : 0.075f, piv.y - piso + 0.1f, Eje.Y, 12);
                var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0.1f, 0.3f), !canon);
                c.En(pivote, () =>
                {
                    c.Caja(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0f), canon ? new Vector3(0.6f, 0.4f, 0.7f) : new Vector3(0.2f, 0.2f, 0.55f), 0.07f);
                    c.Caja(canon ? chapa : Mat.Metal, piv + new Vector3(0f, 0.16f, 0.3f), new Vector3(canon ? 0.95f : 0.62f, 0.5f, 0.07f), 0.02f);
                });
                float largo = canon ? 1.5f : 0.95f;
                c.En(cano, () =>
                {
                    c.Tubo(Mat.MetalOscuro, piv + new Vector3(0f, 0.1f, 0.3f + largo * 0.5f), canon ? 0.11f : 0.042f, canon ? 0.07f : 0.022f, largo, Eje.Z, 10);
                    c.Cilindro(Mat.Goma, piv + new Vector3(0f, 0.1f, 0.3f + largo), canon ? 0.14f : 0.062f, 0.14f, Eje.Z, 10);
                });
                c.Boca(piv + new Vector3(0f, 0.1f, 0.4f + largo));
            }
        }

        // casco abierto: cada seccion es (z, semiancho, fondo, borda)
        static void Cascara(ConstructorDePieza c, Mat mat, params (float z, float w, float y0, float y1)[] s)
        {
            var ext = c.Actual.De(mat); var inte = c.Actual.De(Mat.MaderaOscura); var canto = c.Actual.De(Mat.Madera);
            void Q(Malla m, Vector3 a, Vector3 b, Vector3 cc, Vector3 d, Vector3 fuera) { m.Tri(a, b, cc, fuera); m.Tri(a, cc, d, fuera); }
            for (int k = 0; k + 1 < s.Length; k++)
            {
                var p = s[k]; var q = s[k + 1];
                float gp = Mathf.Min(0.07f, p.w * 0.5f), gq = Mathf.Min(0.07f, q.w * 0.5f);
                for (int l = -1; l <= 1; l += 2)
                {
                    Vector3 B((float z, float w, float y0, float y1) r) => new Vector3(l * r.w, r.y1, r.z);
                    Vector3 M((float z, float w, float y0, float y1) r) => new Vector3(l * r.w * 0.85f, r.y0 + (r.y1 - r.y0) * 0.35f, r.z);
                    Vector3 F((float z, float w, float y0, float y1) r) => new Vector3(l * r.w * 0.45f, r.y0, r.z);
                    var fu = new Vector3(l, -0.3f, 0f);
                    Q(ext, B(p), B(q), M(q), M(p), fu);
                    Q(ext, M(p), M(q), F(q), F(p), new Vector3(l * 0.5f, -1f, 0f));
                    var dp = new Vector3(-l * gp, 0f, 0f); var dq = new Vector3(-l * gq, 0f, 0f); var up = new Vector3(0f, 0.08f, 0f);
                    Q(inte, B(p) + dp, B(q) + dq, M(q) + dq + up, M(p) + dp + up, -fu);
                    Q(inte, M(p) + dp + up, M(q) + dq + up, F(q) + up, F(p) + up, Vector3.up);
                    Q(canto, B(p), B(q), B(q) + dq, B(p) + dp, Vector3.up);
                }
                Vector3 I((float z, float w, float y0, float y1) r, float l) => new Vector3(l * r.w * 0.45f, r.y0, r.z);
                Q(ext, I(p, -1), I(p, 1), I(q, 1), I(q, -1), Vector3.down);
                Q(inte, I(p, -1) + Vector3.up * 0.08f, I(p, 1) + Vector3.up * 0.08f, I(q, 1) + Vector3.up * 0.08f, I(q, -1) + Vector3.up * 0.08f, Vector3.up);
            }
            // tapas de popa y proa
            for (int e = 0; e < 2; e++)
            {
                var r = e == 0 ? s[0] : s[s.Length - 1]; var fuera = new Vector3(0f, 0f, e == 0 ? -1f : 1f);
                float ym = r.y0 + (r.y1 - r.y0) * 0.35f;
                Q(ext, new Vector3(-r.w, r.y1, r.z), new Vector3(r.w, r.y1, r.z), new Vector3(r.w * 0.85f, ym, r.z), new Vector3(-r.w * 0.85f, ym, r.z), fuera);
                Q(ext, new Vector3(-r.w * 0.85f, ym, r.z), new Vector3(r.w * 0.85f, ym, r.z), new Vector3(r.w * 0.45f, r.y0, r.z), new Vector3(-r.w * 0.45f, r.y0, r.z), fuera);
            }
        }

        static void Helice(ConstructorDePieza c, string nombre, Vector3 p)
        {
            var g = c.NuevoGrupo(nombre, p, Mov.Giro, Vector3.forward, 8f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.Metal, p, 0.055f, 0.16f, Eje.Z, 8);
                for (int k = 0; k < 3; k++) { float an = k * 120f + 90f; c.Caja(Mat.Metal, p + Quaternion.Euler(0f, 0f, an) * Vector3.right * 0.11f, new Vector3(0.2f, 0.09f, 0.03f), 0.01f, new Vector3(0f, 0f, an)); }
            });
        }

        // butaca vacia (los tripulantes los pone el juego)
        static void Butaca(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.08f, 0f), new Vector3(0.38f, 0.14f, 0.38f), 0.05f);
            c.Caja(Mat.Goma, p + new Vector3(0f, 0.38f, -0.2f), new Vector3(0.4f, 0.5f, 0.11f), 0.04f, new Vector3(-10f, 0f, 0f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.68f, -0.26f), new Vector3(0.22f, 0.16f, 0.1f), 0.04f);
        }
    }
}
