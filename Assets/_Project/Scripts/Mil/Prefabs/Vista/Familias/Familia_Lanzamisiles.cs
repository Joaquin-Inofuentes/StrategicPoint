using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzamisiles guiados. E: tubo(redondo|cajon|doble|cuadruple|riel), guia(lateral|superior|pantalla|plato|visor),
    // frente(campana|misil|tapas|boca), cola(tobera|lisa|caja), apoyo(hombro|bipode|tripode|monopie).
    [FamiliaMil("lanzamisiles", "pesadas")]
    public sealed class Familia_Lanzamisiles : IFamiliaDePieza
    {
        const float Y = 0.22f;
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var metal = Mat.MetalOscuro;
            string tubo = f.Texto("tubo", "redondo"), guia = f.Texto("guia", "lateral"), frente = f.Texto("frente", "boca"), cola = f.Texto("cola", "lisa"), apoyo = f.Texto("apoyo", "hombro");
            float largo = f.Num("largo", 1.2f), z0 = -largo * 0.5f, z1 = largo * 0.5f;
            float r = 0.075f, semiAncho = r, arriba = r, abajo = r;

            if (tubo == "redondo")
            {
                c.Tubo(cuerpo, new Vector3(0f, Y, 0f), r, r * 0.8f, largo, Eje.Z, 16);
                c.Repetir(3, i => c.Tubo(metal, new Vector3(0f, Y, z0 + 0.09f + i * (largo - 0.18f) * 0.5f), r + 0.012f, r - 0.005f, 0.04f, Eje.Z, 16));
            }
            else if (tubo == "cajon")
            {
                semiAncho = arriba = abajo = 0.09f;
                c.Caja(cuerpo, new Vector3(0f, Y, 0f), new Vector3(0.18f, 0.18f, largo), 0.028f);
                c.Repetir(4, i => c.Caja(metal, new Vector3(0f, Y, z0 + 0.05f + i * (largo - 0.10f) / 3f), new Vector3(0.195f, 0.195f, 0.035f), 0.03f));
            }
            else if (tubo == "doble")
            {
                semiAncho = 0.062f; abajo = arriba = 0.14f;
                for (int i = -1; i <= 1; i += 2) c.Tubo(cuerpo, new Vector3(0f, Y + i * 0.074f, 0f), 0.066f, 0.052f, largo, Eje.Z, 14);
                c.Repetir(3, i => c.Caja(metal, new Vector3(0f, Y, z0 + 0.10f + i * (largo - 0.2f) * 0.5f), new Vector3(0.05f, 0.11f, 0.05f), 0.008f));
            }
            else if (tubo == "cuadruple")
            {
                semiAncho = arriba = abajo = 0.14f;
                for (int i = -1; i <= 1; i += 2)
                    for (int j = -1; j <= 1; j += 2) c.Tubo(cuerpo, new Vector3(i * 0.07f, Y + j * 0.07f, 0f), 0.066f, 0.052f, largo, Eje.Z, 12);
                c.Repetir(2, i => c.Caja(metal, new Vector3(0f, Y, i == 0 ? z0 + 0.16f : z1 - 0.20f), new Vector3(0.10f, 0.10f, 0.08f), 0.01f));
            }
            else // riel: el misil va a la vista sobre una viga
            {
                semiAncho = 0.05f; abajo = 0.06f; arriba = 0.13f;
                c.Caja(cuerpo, new Vector3(0f, Y - 0.025f, 0f), new Vector3(0.085f, 0.07f, largo), 0.015f);
                c.Caja(metal, new Vector3(0f, Y + 0.018f, 0f), new Vector3(0.03f, 0.025f, largo * 0.96f), 0.005f);
                var mis = c.NuevoGrupo("Misil", new Vector3(0f, Y + 0.085f, 0f), Mov.Oculta);
                c.En(mis, () =>
                {
                    float a = z0 + 0.10f, b = z1 + 0.04f;
                    c.Revolucion(Mat.Blanco, new Vector3(0f, Y + 0.085f, 0f), Eje.Z, 12, new Vector2(0.040f, a), new Vector2(0.055f, a + 0.05f), new Vector2(0.055f, b), new Vector2(0.036f, b + 0.09f), new Vector2(0f, b + 0.14f));
                    c.Cilindro(Mat.Rojo, new Vector3(0f, Y + 0.085f, b - 0.07f), 0.058f, 0.04f, Eje.Z, 12);
                    Aletas(c, Y + 0.085f, a + 0.10f, 0.135f, 0.12f);
                    Aletas(c, Y + 0.085f, b - 0.16f, 0.095f, 0.06f);
                });
            }

            // frente
            float zBoca = z1;
            if (frente == "campana")
            {
                c.Revolucion(metal, new Vector3(0f, Y, z1), Eje.Z, 16, new Vector2(semiAncho * 1.02f, -0.05f), new Vector2(semiAncho * 1.65f, 0.11f), new Vector2(semiAncho * 1.45f, 0.11f), new Vector2(semiAncho * 0.8f, -0.02f), new Vector2(semiAncho * 1.02f, -0.05f));
                zBoca = z1 + 0.11f;
            }
            else if (frente == "misil")
            {
                if (tubo == "cuadruple" || tubo == "doble")
                {
                    int n = tubo == "doble" ? 2 : 4;
                    c.Repetir(n, i =>
                    {
                        float x = n == 2 ? 0f : (i % 2 == 0 ? -0.07f : 0.07f);
                        float y = n == 2 ? Y + (i == 0 ? -0.074f : 0.074f) : Y + (i < 2 ? -0.07f : 0.07f);
                        c.Revolucion(Mat.Blanco, new Vector3(x, y, z1), Eje.Z, 10, new Vector2(0.050f, -0.04f), new Vector2(0.050f, 0.02f), new Vector2(0.030f, 0.10f), new Vector2(0f, 0.14f));
                    });
                    zBoca = z1 + 0.14f;
                }
                else
                {
                    var p = c.NuevoGrupo("Ojiva", new Vector3(0f, Y, z1), Mov.Oculta);
                    c.En(p, () =>
                    {
                        c.Revolucion(Mat.Blanco, new Vector3(0f, Y, z1), Eje.Z, 14, new Vector2(semiAncho * 0.75f, -0.05f), new Vector2(semiAncho * 0.75f, 0.07f), new Vector2(semiAncho * 1.15f, 0.12f), new Vector2(semiAncho * 1.15f, 0.19f), new Vector2(semiAncho * 0.55f, 0.30f), new Vector2(0f, 0.34f));
                        c.Cilindro(Mat.Rojo, new Vector3(0f, Y, z1 + 0.155f), semiAncho * 1.18f, 0.03f, Eje.Z, 14);
                    });
                    zBoca = z1 + 0.34f;
                }
            }
            else if (frente == "tapas")
            {
                c.Caja(metal, new Vector3(0f, Y, z1 + 0.012f), new Vector3(semiAncho * 2f + 0.035f, arriba + abajo + 0.035f, 0.05f), 0.012f);
                var tapa = c.NuevoGrupo("Tapa", new Vector3(0f, Y + arriba, z1 + 0.04f), Mov.Rota, Vector3.right, -100f);
                c.En(tapa, () =>
                {
                    c.Caja(cuerpo, new Vector3(0f, Y + 0.035f, z1 + 0.085f), new Vector3(semiAncho * 1.9f, arriba + abajo - 0.01f, 0.018f), 0.006f, new Vector3(-32f, 0f, 0f));
                    c.Barra(metal, new Vector3(-semiAncho, Y + arriba, z1 + 0.03f), new Vector3(semiAncho, Y + arriba, z1 + 0.03f), 0.012f, 8);
                });
                zBoca = z1 + 0.04f;
            }
            else if (tubo != "riel") c.Cilindro(Mat.Negro, new Vector3(0f, Y, z1 - 0.01f), tubo == "redondo" ? r * 0.82f : 0.001f, 0.01f, Eje.Z, 12);
            c.Boca(new Vector3(0f, tubo == "riel" ? Y + 0.085f : Y, zBoca));

            // cola
            if (cola == "tobera")
                c.Revolucion(metal, new Vector3(0f, Y, z0), Eje.Z, 14, new Vector2(semiAncho * 0.95f, 0.04f), new Vector2(semiAncho * 0.7f, -0.04f), new Vector2(semiAncho * 1.45f, -0.18f), new Vector2(semiAncho * 1.2f, -0.18f), new Vector2(semiAncho * 0.5f, -0.04f), new Vector2(semiAncho * 0.95f, 0.04f));
            else if (cola == "caja")
            {
                c.Caja(metal, new Vector3(0f, Y - 0.01f, z0 - 0.04f), new Vector3(semiAncho * 2f + 0.05f, arriba + abajo + 0.07f, 0.14f), 0.035f);
                c.Cilindro(Mat.Laton, new Vector3(0f, Y - 0.01f, z0 - 0.115f), 0.035f, 0.02f, Eje.Z, 10);
            }

            // caja de guiado
            if (guia == "lateral")
            {
                float x = -(semiAncho + 0.055f);
                c.Caja(metal, new Vector3(x, Y + 0.01f, 0.10f), new Vector3(0.095f, 0.13f, 0.24f), 0.022f);
                c.Cilindro(Mat.Vidrio, new Vector3(x, Y + 0.035f, 0.225f), 0.030f, 0.012f, Eje.Z, 12);
                c.Cilindro(Mat.LuzRoja, new Vector3(x, Y - 0.025f, 0.224f), 0.012f, 0.008f, Eje.Z, 8);
                c.Cilindro(Mat.Goma, new Vector3(x, Y + 0.03f, -0.05f), 0.028f, 0.07f, Eje.Z, 10);
            }
            else if (guia == "superior")
            {
                float y = Y + arriba + 0.055f;
                c.Caja(metal, new Vector3(0f, y - 0.04f, 0.06f), new Vector3(0.06f, 0.05f, 0.14f), 0.008f);
                c.Caja(cuerpo, new Vector3(0f, y + 0.03f, 0.08f), new Vector3(0.15f, 0.11f, 0.22f), 0.03f);
                c.Simetrico(s => c.Cilindro(Mat.Vidrio, new Vector3(s * 0.035f, y + 0.035f, 0.195f), 0.026f, 0.016f, Eje.Z, 10));
                c.Caja(Mat.LuzAmbar, new Vector3(0f, y + 0.09f, 0.03f), new Vector3(0.025f, 0.012f, 0.025f), 0.003f);
            }
            else if (guia == "pantalla")
            {
                float x = -(semiAncho + 0.11f);
                c.Barra(metal, new Vector3(-semiAncho * 0.8f, Y, -0.02f), new Vector3(x, Y + 0.05f, -0.02f), 0.018f, 8);
                c.Caja(metal, new Vector3(x, Y + 0.09f, -0.03f), new Vector3(0.18f, 0.14f, 0.05f), 0.014f);
                c.Caja(Mat.LuzVerde, new Vector3(x, Y + 0.09f, -0.058f), new Vector3(0.14f, 0.10f, 0.006f));
                c.Barra(metal, new Vector3(x - 0.07f, Y + 0.15f, -0.03f), new Vector3(x - 0.07f, Y + 0.30f, -0.03f), 0.006f, 6);
            }
            else if (guia == "plato")
            {
                float y = Y + arriba + 0.14f;
                c.Barra(metal, new Vector3(0f, Y + arriba * 0.8f, -0.05f), new Vector3(0f, y, -0.02f), 0.016f, 8);
                var plato = c.NuevoGrupo("Plato", new Vector3(0f, y, 0f), Mov.Giro, Vector3.up, 0.5f);
                c.En(plato, () =>
                {
                    c.Revolucion(Mat.Gris, new Vector3(0f, y, 0.02f), Eje.Z, 14, new Vector2(0f, -0.025f), new Vector2(0.09f, 0f), new Vector2(0.13f, 0.035f), new Vector2(0.115f, 0.035f), new Vector2(0f, 0f));
                    c.Barra(metal, new Vector3(0f, y, 0.02f), new Vector3(0f, y, 0.10f), 0.007f, 6);
                    c.Esfera(Mat.LuzCian, new Vector3(0f, y, 0.105f), 0.018f, 8, 4);
                });
            }
            else // visor largo
            {
                float y = Y + 0.02f, x = -(semiAncho + 0.045f);
                c.Caja(metal, new Vector3(x + 0.025f, y, 0.02f), new Vector3(0.05f, 0.05f, 0.06f), 0.008f);
                c.Tubo(Mat.Negro, new Vector3(x, y + 0.02f, 0.04f), 0.036f, 0.027f, 0.34f, Eje.Z, 12);
                c.Tubo(Mat.Negro, new Vector3(x, y + 0.02f, 0.23f), 0.050f, 0.038f, 0.07f, Eje.Z, 12);
                c.Cilindro(Mat.Vidrio, new Vector3(x, y + 0.02f, 0.245f), 0.039f, 0.006f, Eje.Z, 12);
            }

            // empunaduras
            float yb = Y - abajo;
            c.Caja(metal, new Vector3(0f, yb - 0.01f, 0.09f), new Vector3(0.06f, 0.05f, 0.30f), 0.012f);
            c.Perfil(Mat.Goma, new[] { new Vector2(-0.01f, yb - 0.02f), new Vector2(0.045f, yb - 0.02f), new Vector2(0.02f, yb - 0.14f), new Vector2(-0.035f, yb - 0.135f) }, 0.042f, 0f, 0.82f);
            c.Cable(metal, 0.006f, 6, new Vector3(0f, yb - 0.03f, 0.095f), new Vector3(0f, yb - 0.085f, 0.085f), new Vector3(0f, yb - 0.08f, 0.01f));

            if (apoyo == "hombro")
            {
                c.Barra(Mat.Goma, new Vector3(0f, yb - 0.02f, 0.20f), new Vector3(0f, yb - 0.13f, 0.21f), 0.022f, 10);
                c.Perfil(cuerpo, new[] { new Vector2(-0.26f, yb + 0.02f), new Vector2(-0.10f, yb + 0.02f), new Vector2(-0.13f, yb - 0.06f), new Vector2(-0.23f, yb - 0.06f) }, 0.08f, 0f, 0.85f);
                c.Caja(Mat.Goma, new Vector3(0f, yb - 0.065f, -0.18f), new Vector3(0.10f, 0.025f, 0.13f), 0.008f);
            }
            else if (apoyo == "bipode")
            {
                float z = z1 - 0.18f;
                c.Caja(metal, new Vector3(0f, yb, z), new Vector3(0.08f, 0.05f, 0.05f), 0.01f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Acero, new Vector3(s * 0.035f, yb, z), new Vector3(s * 0.20f, yb - 0.24f, z + 0.05f), 0.013f, 8);
                    c.Caja(Mat.Goma, new Vector3(s * 0.205f, yb - 0.245f, z + 0.05f), new Vector3(0.05f, 0.022f, 0.07f), 0.007f);
                });
                c.Caja(Mat.Goma, new Vector3(0f, yb - 0.035f, -0.22f), new Vector3(0.09f, 0.045f, 0.12f), 0.014f);
            }
            else if (apoyo == "tripode")
            {
                float ysuelo = yb - 0.55f;
                var h = new Vector3(0f, yb - 0.20f, 0.0f);
                c.Barra(metal, new Vector3(0f, yb, 0f), h, 0.030f, 10);
                c.Esfera(metal, h, 0.05f, 10, 5);
                for (int i = 0; i < 3; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f;
                    var pie = new Vector3(Mathf.Sin(g) * 0.36f, ysuelo, Mathf.Cos(g) * 0.36f);
                    c.Barra(Mat.Acero, h, pie, 0.019f, 8);
                    c.Cilindro(metal, pie, 0.045f, 0.02f, Eje.Y, 10);
                }
            }
            else // monopie
            {
                float ysuelo = yb - 0.50f;
                c.Barra(Mat.Acero, new Vector3(0f, yb, -0.08f), new Vector3(0f, ysuelo, -0.08f), 0.016f, 8);
                c.Cilindro(metal, new Vector3(0f, ysuelo, -0.08f), 0.08f, 0.03f, Eje.Y, 12);
                c.Cilindro(metal, new Vector3(0f, yb - 0.25f, -0.08f), 0.026f, 0.05f, Eje.Y, 10);
            }
        }

        // cuatro aletas en X
        static void Aletas(ConstructorDePieza c, float y, float z, float radio, float cuerda)
        {
            for (int i = 0; i < 4; i++)
            {
                float g = 45f + i * 90f;
                var q = Quaternion.Euler(0f, 0f, g);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y, z) + q * new Vector3(0f, radio * 0.62f, 0f), new Vector3(0.012f, radio * 0.75f, cuerda), 0.002f, new Vector3(0f, 0f, g));
            }
        }
    }
}
