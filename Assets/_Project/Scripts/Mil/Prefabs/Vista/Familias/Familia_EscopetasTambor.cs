using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Escopetas de tambor o cargador. E: cargador(tambor|disco|doble|caja|curvo|gemelo|superior), culata(fija|esqueleto|bullpup|pistola|plegada),
    // frente(liso|riel|vertical|camisa), mira(hierro|punto|asa|tubo), boca(lisa|freno|dientes|silenciador|ancha), linterna, bayoneta, cartuchos.
    [FamiliaMil("escopetas_tambor", "ligeras")]
    public sealed class Familia_EscopetasTambor : IFamiliaDePieza
    {
        const float Yc = 0.105f;   // eje del canon

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon", 0.34f);
            var cuerpo = Mat.Acento; var oscuro = Mat.MetalOscuro;
            string culata = f.Texto("culata", "fija"), frente = f.Texto("frente", "liso"), cargador = f.Texto("cargador", "tambor");
            string mira = f.Texto("mira", "hierro"), boca = f.Texto("boca", "lisa");
            bool bull = culata == "bullpup";
            float zRec = 0.20f;   // fin del receptor

            // receptor
            c.Perfil(cuerpo, new[] { new Vector2(-0.09f, 0.062f), new Vector2(0.19f, 0.062f), new Vector2(zRec, 0.085f), new Vector2(zRec, 0.135f), new Vector2(0.17f, 0.150f), new Vector2(-0.07f, 0.150f), new Vector2(-0.09f, 0.130f) }, 0.064f, 0f, 0.80f);
            c.Caja(Mat.Negro, new Vector3(0.031f, 0.115f, 0.060f), new Vector3(0.008f, 0.030f, 0.085f), 0.002f);
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0.04f, 0.115f, 0.09f), Mov.Retroceso, Vector3.back, 0.04f);
            c.En(cerrojo, () => c.Barra(Mat.Metal, new Vector3(0.030f, 0.115f, 0.09f), new Vector3(0.062f, 0.115f, 0.09f), 0.009f, 8));

            // empunadura y guardamonte
            float zg = 0f;
            c.Perfil(oscuro, new[] { new Vector2(zg - 0.060f, 0.064f), new Vector2(zg - 0.005f, 0.064f), new Vector2(zg - 0.035f, -0.055f), new Vector2(zg - 0.090f, -0.048f) }, 0.042f, 0f, 0.82f);
            c.Cable(oscuro, 0.006f, 6, new Vector3(0f, 0.062f, 0.055f), new Vector3(0f, 0.022f, 0.045f), new Vector3(0f, 0.022f, -0.005f), new Vector3(0f, 0.035f, -0.022f));
            c.Barra(Mat.Metal, new Vector3(0f, 0.062f, 0.014f), new Vector3(0f, 0.036f, 0.008f), 0.005f, 6);

            // canon y tubo de gas
            float zFin = zRec + canon;
            c.Cilindro(oscuro, new Vector3(0f, Yc, zRec + canon * 0.5f), 0.020f, canon, Eje.Z, 10);

            if (frente == "liso")
            {
                c.Casco(oscuro, 0f, (zRec - 0.01f, 0.070f, 0.062f, 0.138f, 0.25f), (zRec + canon * 0.55f, 0.058f, 0.070f, 0.132f, 0.25f), (zRec + canon * 0.62f, 0.042f, 0.085f, 0.125f, 0.25f));
                c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(0f, 0.102f, zRec + 0.04f + i * canon * 0.14f), new Vector3(0.072f, 0.012f, canon * 0.08f)));
            }
            else if (frente == "riel")
            {
                c.Caja(oscuro, new Vector3(0f, Yc, zRec + canon * 0.32f), new Vector3(0.072f, 0.072f, canon * 0.66f), 0.014f);
                c.Repetir(6, i =>
                {
                    float z = zRec + 0.025f + i * canon * 0.105f;
                    c.Caja(Mat.Metal, new Vector3(0f, Yc + 0.042f, z), new Vector3(0.026f, 0.014f, 0.018f));
                    c.Caja(Mat.Metal, new Vector3(0f, Yc - 0.042f, z), new Vector3(0.026f, 0.014f, 0.018f));
                });
            }
            else if (frente == "vertical")
            {
                c.Caja(oscuro, new Vector3(0f, 0.092f, zRec + canon * 0.25f), new Vector3(0.060f, 0.055f, canon * 0.52f), 0.012f);
                c.Perfil(Mat.Negro, new[] { new Vector2(zRec + 0.07f, 0.068f), new Vector2(zRec + 0.12f, 0.068f), new Vector2(zRec + 0.135f, -0.040f), new Vector2(zRec + 0.092f, -0.045f) }, 0.038f, 0f, 0.8f);
            }
            else
            {
                c.Tubo(Mat.Metal, new Vector3(0f, Yc, zRec + canon * 0.38f), 0.043f, 0.030f, canon * 0.76f, Eje.Z, 14);
                c.Repetir(5, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.041f, Yc, zRec + 0.045f + i * canon * 0.135f), new Vector3(0.008f, 0.024f, canon * 0.065f))));
            }

            // culata
            if (culata == "fija")
            {
                c.Perfil(cuerpo, new[] { new Vector2(-0.085f, 0.150f), new Vector2(-0.340f, 0.135f), new Vector2(-0.350f, -0.010f), new Vector2(-0.300f, -0.005f), new Vector2(-0.180f, 0.070f), new Vector2(-0.085f, 0.072f) }, 0.050f, 0f, 0.78f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.062f, -0.358f), new Vector3(0.054f, 0.155f, 0.022f), 0.007f);
            }
            else if (culata == "esqueleto")
            {
                c.Barra(oscuro, new Vector3(0f, 0.132f, -0.085f), new Vector3(0f, 0.132f, -0.335f), 0.014f, 8);
                c.Barra(oscuro, new Vector3(0f, 0.070f, -0.085f), new Vector3(0f, -0.005f, -0.335f), 0.012f, 8);
                c.Barra(oscuro, new Vector3(0f, 0.132f, -0.210f), new Vector3(0f, 0.035f, -0.210f), 0.009f, 6);
                c.Caja(Mat.Negro, new Vector3(0f, 0.065f, -0.345f), new Vector3(0.050f, 0.170f, 0.028f), 0.008f);
                c.Caja(cuerpo, new Vector3(0f, 0.150f, -0.230f), new Vector3(0.040f, 0.022f, 0.120f), 0.007f);
            }
            else if (culata == "bullpup")
            {
                c.Perfil(cuerpo, new[] { new Vector2(-0.085f, 0.155f), new Vector2(-0.330f, 0.150f), new Vector2(-0.340f, -0.015f), new Vector2(-0.200f, -0.015f), new Vector2(-0.120f, 0.050f), new Vector2(-0.085f, 0.062f) }, 0.070f, 0f, 0.82f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.068f, -0.346f), new Vector3(0.070f, 0.170f, 0.020f), 0.007f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.085f, -0.240f), new Vector3(0.074f, 0.020f, 0.100f), 0.003f);
            }
            else if (culata == "pistola")
            {
                c.Caja(oscuro, new Vector3(0f, 0.105f, -0.108f), new Vector3(0.058f, 0.070f, 0.045f), 0.014f);
                c.Anillo(Mat.Metal, new Vector3(0f, 0.105f, -0.145f), 0.022f, 0.008f, Eje.X, 12, 6);
            }
            else   // plegada sobre el receptor
            {
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 0.040f, 0.145f, -0.085f), new Vector3(s * 0.040f, 0.205f, 0.150f), 0.009f, 8));
                c.Caja(Mat.Negro, new Vector3(0f, 0.205f, 0.162f), new Vector3(0.100f, 0.035f, 0.035f), 0.010f);
                c.Barra(Mat.Metal, new Vector3(-0.040f, 0.145f, -0.085f), new Vector3(0.040f, 0.145f, -0.085f), 0.012f, 8);
            }

            // cargador
            var mag = c.NuevoGrupo("Cargador", new Vector3(0f, 0.062f, 0.11f));
            float zm = bull ? -0.175f : 0.115f;
            float yTecho = bull ? 0.010f : 0.062f;
            c.En(mag, () =>
            {
                void Tambor(float x, float r, float y, float largo)
                {
                    c.Cilindro(oscuro, new Vector3(x, y, zm), r, largo, Eje.Z, 16);
                    c.Cilindro(Mat.Metal, new Vector3(x, y, zm), r * 0.62f, largo + 0.012f, Eje.Z, 12);
                    c.Cilindro(Mat.Negro, new Vector3(x, y, zm), r * 0.22f, largo + 0.024f, Eje.Z, 8);
                }
                if (cargador == "tambor") { c.Caja(oscuro, new Vector3(0f, yTecho - 0.015f, zm), new Vector3(0.040f, 0.040f, 0.060f), 0.006f); Tambor(0f, 0.092f, yTecho - 0.095f, 0.085f); }
                else if (cargador == "disco")
                {
                    float y = yTecho - 0.080f;
                    c.Caja(oscuro, new Vector3(0f, yTecho - 0.010f, zm), new Vector3(0.040f, 0.036f, 0.070f), 0.006f);
                    c.Cilindro(oscuro, new Vector3(0f, y, zm), 0.088f, 0.055f, Eje.X, 18);
                    c.Anillo(Mat.Metal, new Vector3(0f, y, zm), 0.062f, 0.012f, Eje.X, 16, 5);
                    c.Cilindro(Mat.Metal, new Vector3(0f, y, zm), 0.020f, 0.072f, Eje.X, 8);
                    c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; c.Barra(Mat.Metal, new Vector3(0.028f, y, zm), new Vector3(0.028f, y + Mathf.Sin(g) * 0.060f, zm + Mathf.Cos(g) * 0.060f), 0.006f, 5); });
                }
                else if (cargador == "doble")
                {
                    c.Caja(oscuro, new Vector3(0f, yTecho - 0.025f, zm), new Vector3(0.110f, 0.040f, 0.050f), 0.010f);
                    Tambor(-0.072f, 0.070f, yTecho - 0.075f, 0.072f); Tambor(0.072f, 0.070f, yTecho - 0.075f, 0.072f);
                }
                else if (cargador == "caja")
                {
                    c.Perfil(oscuro, new[] { new Vector2(zm - 0.045f, yTecho + 0.005f), new Vector2(zm + 0.045f, yTecho + 0.005f), new Vector2(zm + 0.055f, yTecho - 0.165f), new Vector2(zm - 0.035f, yTecho - 0.170f) }, 0.048f, 0f, 0.85f);
                    c.Caja(Mat.Metal, new Vector3(0f, yTecho - 0.175f, zm + 0.010f), new Vector3(0.056f, 0.018f, 0.105f), 0.004f);
                }
                else if (cargador == "curvo")
                {
                    c.Perfil(oscuro, new[] { new Vector2(zm - 0.045f, yTecho + 0.005f), new Vector2(zm + 0.040f, yTecho + 0.005f), new Vector2(zm + 0.070f, yTecho - 0.110f), new Vector2(zm + 0.150f, yTecho - 0.220f), new Vector2(zm + 0.085f, yTecho - 0.265f), new Vector2(zm + 0.000f, yTecho - 0.140f) }, 0.046f, 0f, 0.85f);
                    c.Repetir(3, i => c.Caja(Mat.Metal, new Vector3(0f, yTecho - 0.050f - i * 0.050f, zm + 0.006f + i * 0.024f), new Vector3(0.052f, 0.010f, 0.070f), 0f, new Vector3(-18f - i * 9f, 0f, 0f)));
                }
                else if (cargador == "gemelo")
                {
                    for (int s = -1; s <= 1; s += 2)
                    {
                        float z = zm + s * 0.035f;
                        c.Caja(s < 0 ? oscuro : Mat.Metal, new Vector3(s * 0.030f, yTecho - 0.095f, zm), new Vector3(0.042f, 0.190f, 0.075f), 0.008f, new Vector3(0f, 0f, s * 14f));
                    }
                    c.Caja(Mat.Laton, new Vector3(0f, yTecho - 0.075f, zm), new Vector3(0.105f, 0.028f, 0.085f), 0.004f);
                }
                else   // superior: tolva tubular acostada sobre el receptor
                {
                    c.Cilindro(oscuro, new Vector3(0f, 0.205f, 0.075f), 0.050f, 0.250f, Eje.Z, 14);
                    c.Cilindro(Mat.Metal, new Vector3(0f, 0.205f, 0.205f), 0.038f, 0.020f, Eje.Z, 12);
                    c.Repetir(3, i => c.Tubo(Mat.Metal, new Vector3(0f, 0.205f, -0.01f + i * 0.085f), 0.055f, 0.045f, 0.014f, Eje.Z, 14));
                    c.Caja(oscuro, new Vector3(0f, 0.155f, 0.05f), new Vector3(0.040f, 0.030f, 0.090f), 0.006f);
                }
            });

            // miras
            float techo = cargador == "superior" ? 0.255f : 0.150f;
            if (culata == "plegada" && cargador != "superior") techo = 0.150f;
            float zmi = culata == "plegada" ? -0.020f : 0.040f;
            if (mira == "hierro")
            {
                c.Perfil(oscuro, new[] { new Vector2(zFin - 0.055f, Yc), new Vector2(zFin - 0.020f, Yc), new Vector2(zFin - 0.030f, 0.180f), new Vector2(zFin - 0.044f, 0.180f) }, 0.012f);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(s * 0.016f, techo + 0.018f, -0.050f), new Vector3(0.010f, 0.040f, 0.016f), 0.002f));
            }
            else if (mira == "punto")
            {
                c.Caja(Mat.Negro, new Vector3(0f, techo + 0.010f, zmi), new Vector3(0.046f, 0.022f, 0.070f), 0.005f);
                c.Tubo(Mat.Negro, new Vector3(0f, techo + 0.048f, zmi), 0.032f, 0.024f, 0.045f, Eje.Z, 14);
                c.Cilindro(Mat.LuzRoja, new Vector3(0f, techo + 0.048f, zmi), 0.007f, 0.006f, Eje.Z, 8);
            }
            else if (mira == "asa")
            {
                c.Cable(Mat.Negro, 0.012f, 8, new Vector3(0f, techo - 0.005f, -0.060f), new Vector3(0f, techo + 0.070f, -0.035f), new Vector3(0f, techo + 0.070f, 0.150f), new Vector3(0f, techo - 0.005f, 0.185f));
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.012f, techo + 0.088f, -0.028f), new Vector3(0.008f, 0.024f, 0.014f)));
                c.Caja(Mat.LuzAmbar, new Vector3(0f, techo + 0.088f, 0.145f), new Vector3(0.008f, 0.026f, 0.012f));
            }
            else
            {
                c.Revolucion(Mat.Negro, new Vector3(0f, techo + 0.052f, zmi + 0.02f), Eje.Z, 12, new Vector2(0.028f, -0.13f), new Vector2(0.028f, -0.085f), new Vector2(0.017f, -0.065f), new Vector2(0.017f, 0.055f), new Vector2(0.034f, 0.085f), new Vector2(0.034f, 0.13f));
                c.Cilindro(Mat.Vidrio, new Vector3(0f, techo + 0.052f, zmi + 0.152f), 0.027f, 0.006f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(0f, techo + 0.018f, zmi + 0.02f + s * 0.05f), new Vector3(0.022f, 0.042f, 0.018f), 0.003f));
            }

            // boca
            float zBoca = zFin;
            if (boca == "lisa") { c.Tubo(Mat.Metal, new Vector3(0f, Yc, zFin), 0.025f, 0.015f, 0.030f, Eje.Z, 12); zBoca += 0.015f; }
            else if (boca == "freno")
            {
                c.Caja(Mat.Metal, new Vector3(0f, Yc, zFin + 0.040f), new Vector3(0.076f, 0.056f, 0.090f), 0.012f);
                c.Repetir(2, i => c.Caja(Mat.Negro, new Vector3(0f, Yc, zFin + 0.020f + i * 0.036f), new Vector3(0.080f, 0.030f, 0.016f)));
                zBoca += 0.085f;
            }
            else if (boca == "dientes")
            {
                c.Tubo(Mat.Metal, new Vector3(0f, Yc, zFin + 0.020f), 0.032f, 0.020f, 0.050f, Eje.Z, 12);
                c.Repetir(5, i => { float g = i * Mathf.PI * 2f / 5f + Mathf.PI * 0.5f; var o = new Vector3(Mathf.Cos(g) * 0.027f, Mathf.Sin(g) * 0.027f, 0f); c.Barra(Mat.Metal, new Vector3(0f, Yc, zFin + 0.040f) + o, new Vector3(0f, Yc, zFin + 0.095f) + o * 1.5f, 0.007f, 6); });
                zBoca += 0.095f;
            }
            else if (boca == "silenciador")
            {
                c.Revolucion(Mat.Negro, new Vector3(0f, Yc, zFin), Eje.Z, 14, new Vector2(0.024f, -0.01f), new Vector2(0.046f, 0.02f), new Vector2(0.046f, 0.235f), new Vector2(0.032f, 0.255f));
                c.Repetir(2, i => c.Tubo(Mat.Metal, new Vector3(0f, Yc, zFin + 0.070f + i * 0.110f), 0.049f, 0.030f, 0.018f, Eje.Z, 14));
                zBoca += 0.255f;
            }
            else   // ancha: boca de pato
            {
                c.Planta(Mat.Metal, new[] { new Vector2(-0.024f, zFin - 0.01f), new Vector2(0.024f, zFin - 0.01f), new Vector2(0.085f, zFin + 0.11f), new Vector2(-0.085f, zFin + 0.11f) }, 0.045f, Yc, 0.9f);
                c.Caja(Mat.Negro, new Vector3(0f, Yc, zFin + 0.110f), new Vector3(0.130f, 0.018f, 0.006f));
                zBoca += 0.115f;
            }
            c.Boca(new Vector3(0f, Yc, zBoca));

            if (f.Si("linterna"))
            {
                c.Cilindro(Mat.Negro, new Vector3(0.062f, Yc, zRec + canon * 0.40f), 0.022f, 0.110f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0.062f, Yc, zRec + canon * 0.40f + 0.058f), 0.017f, 0.008f, Eje.Z, 10);
                c.Caja(oscuro, new Vector3(0.040f, Yc, zRec + canon * 0.40f), new Vector3(0.022f, 0.018f, 0.040f));
            }
            if (f.Si("bayoneta"))
            {
                c.Caja(oscuro, new Vector3(0f, 0.060f, zFin - 0.050f), new Vector3(0.030f, 0.075f, 0.040f), 0.006f);
                c.Perfil(Mat.Metal, new[] { new Vector2(zFin - 0.060f, 0.052f), new Vector2(zFin + 0.170f, 0.048f), new Vector2(zFin + 0.230f, 0.030f), new Vector2(zFin + 0.140f, -0.005f), new Vector2(zFin - 0.060f, 0.005f) }, 0.012f, 0f, 0.7f);
            }
            if (f.Si("cartuchos"))
            {
                c.Caja(Mat.Negro, new Vector3(-0.036f, 0.098f, 0.055f), new Vector3(0.012f, 0.040f, 0.200f), 0.003f);
                c.Repetir(5, i =>
                {
                    float z = -0.020f + i * 0.037f;
                    c.Cilindro(Mat.Rojo, new Vector3(-0.052f, 0.105f, z), 0.014f, 0.075f, Eje.Y, 8);
                    c.Cilindro(Mat.Laton, new Vector3(-0.052f, 0.060f, z), 0.015f, 0.018f, Eje.Y, 8);
                });
            }
        }
    }
}
