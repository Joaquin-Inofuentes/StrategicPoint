using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Rifles de cerrojo. E: culata(clasica|pulgar|chasis|esqueleto|completa|corta), mira(hierro|larga|corta|anilla|lunette), canon(liso|pesado|estriado|silenciador|octogonal),
    // cargador(interno|caja|largo|peine|rotativo), apoyo(ninguno|bipode|bipode_bajo|correa), carrillera, freno, cartuchera.
    [FamiliaMil("rifles_cerrojo", "ligeras")]
    public sealed class Familia_RiflesCerrojo : IFamiliaDePieza
    {
        const float Yc = 0.110f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.56f);
            var madera = Mat.Acento; var oscuro = Mat.MetalOscuro; var metal = Mat.Metal;
            string culata = f.Texto("culata", "clasica"), mira = f.Texto("mira", "larga"), tipo = f.Texto("canon", "liso");
            string cargador = f.Texto("cargador", "interno"), apoyo = f.Texto("apoyo", "ninguno");
            float z0 = 0.17f, zFin = z0 + canon;

            // cajon de mecanismos y cerrojo (palanca con bola a la derecha)
            c.Cilindro(oscuro, new Vector3(0f, Yc + 0.008f, 0.055f), 0.028f, 0.240f, Eje.Z, 12);
            c.Caja(oscuro, new Vector3(0f, 0.094f, 0.060f), new Vector3(0.046f, 0.030f, 0.220f), 0.006f);
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0f, Yc, -0.02f), Mov.Retroceso, Vector3.back, 0.06f);
            c.En(cerrojo, () =>
            {
                c.Cilindro(metal, new Vector3(0f, Yc + 0.008f, -0.078f), 0.018f, 0.050f, Eje.Z, 10);
                c.Barra(metal, new Vector3(0.015f, Yc + 0.008f, -0.040f), new Vector3(0.085f, Yc - 0.028f, -0.048f), 0.010f, 8);
                c.Esfera(metal, new Vector3(0.092f, Yc - 0.032f, -0.048f), 0.020f, 8, 4);
            });
            c.Cable(oscuro, 0.006f, 6, new Vector3(0f, 0.062f, 0.060f), new Vector3(0f, 0.025f, 0.050f), new Vector3(0f, 0.025f, -0.002f), new Vector3(0f, 0.048f, -0.022f));
            c.Barra(metal, new Vector3(0f, 0.066f, 0.022f), new Vector3(0f, 0.040f, 0.014f), 0.005f, 6);

            // culata y guardamano
            float zg = culata == "completa" ? zFin - 0.06f : culata == "corta" ? 0.27f : culata == "chasis" ? 0.43f : 0.45f;
            float zCant = culata == "corta" ? -0.27f : -0.36f;
            if (culata == "clasica" || culata == "completa" || culata == "corta")
            {
                c.Perfil(madera, new[] { new Vector2(zCant, 0.105f), new Vector2(-0.160f, 0.100f), new Vector2(-0.065f, 0.092f), new Vector2(0.000f, 0.100f), new Vector2(zg, 0.103f), new Vector2(zg, 0.068f),
                    new Vector2(0.130f, 0.055f), new Vector2(-0.015f, 0.050f), new Vector2(-0.070f, 0.000f), new Vector2(-0.115f, 0.012f), new Vector2(-0.130f, 0.035f), new Vector2(zCant, -0.035f) }, 0.050f, 0f, 0.78f);
                c.Caja(oscuro, new Vector3(0f, 0.035f, zCant - 0.008f), new Vector3(0.052f, 0.145f, 0.020f), 0.006f);
                if (culata == "completa")
                {
                    c.Perfil(madera, new[] { new Vector2(0.200f, 0.100f), new Vector2(zg, 0.100f), new Vector2(zg, 0.135f), new Vector2(0.200f, 0.138f) }, 0.042f, 0f, 0.8f);
                    c.Repetir(2, i => c.Caja(metal, new Vector3(0f, 0.103f, i == 0 ? zg * 0.55f : zg - 0.015f), new Vector3(0.060f, 0.078f, 0.022f), 0.008f));
                }
            }
            else if (culata == "pulgar")
            {
                c.Perfil(madera, new[] { new Vector2(-0.040f, 0.100f), new Vector2(zg, 0.103f), new Vector2(zg, 0.062f), new Vector2(0.130f, 0.048f), new Vector2(-0.010f, 0.050f), new Vector2(-0.030f, -0.055f), new Vector2(-0.095f, -0.060f), new Vector2(-0.085f, 0.060f) }, 0.052f, 0f, 0.78f);
                c.Perfil(madera, new[] { new Vector2(-0.360f, 0.108f), new Vector2(-0.190f, 0.112f), new Vector2(-0.040f, 0.100f), new Vector2(-0.085f, 0.064f), new Vector2(-0.200f, 0.070f), new Vector2(-0.360f, 0.050f) }, 0.050f, 0f, 0.8f);
                c.Perfil(madera, new[] { new Vector2(-0.360f, 0.052f), new Vector2(-0.280f, 0.062f), new Vector2(-0.075f, -0.035f), new Vector2(-0.070f, -0.062f), new Vector2(-0.360f, -0.050f) }, 0.050f, 0f, 0.8f);
                c.Caja(oscuro, new Vector3(0f, 0.030f, -0.368f), new Vector3(0.054f, 0.165f, 0.022f), 0.007f);
            }
            else if (culata == "chasis")
            {
                c.Perfil(madera, new[] { new Vector2(-0.070f, 0.098f), new Vector2(zg, 0.098f), new Vector2(zg, 0.055f), new Vector2(0.140f, 0.042f), new Vector2(-0.070f, 0.048f) }, 0.060f, 0f, 0.85f);
                c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(0f, 0.076f, 0.230f + i * 0.050f), new Vector3(0.063f, 0.020f, 0.028f), 0.003f));
                c.Perfil(oscuro, new[] { new Vector2(-0.060f, 0.052f), new Vector2(-0.008f, 0.052f), new Vector2(-0.032f, -0.070f), new Vector2(-0.085f, -0.065f) }, 0.040f, 0f, 0.82f);
                c.Barra(oscuro, new Vector3(0f, 0.090f, -0.070f), new Vector3(0f, 0.085f, -0.300f), 0.017f, 8);
                c.Perfil(madera, new[] { new Vector2(-0.370f, 0.125f), new Vector2(-0.180f, 0.120f), new Vector2(-0.200f, 0.070f), new Vector2(-0.310f, 0.055f), new Vector2(-0.315f, -0.035f), new Vector2(-0.370f, -0.040f) }, 0.046f, 0f, 0.8f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.045f, -0.380f), new Vector3(0.056f, 0.170f, 0.022f), 0.006f);
                c.Barra(metal, new Vector3(0f, -0.035f, -0.340f), new Vector3(0f, -0.085f, -0.340f), 0.010f, 6);
            }
            else   // esqueleto
            {
                c.Perfil(madera, new[] { new Vector2(-0.060f, 0.098f), new Vector2(zg, 0.103f), new Vector2(zg, 0.070f), new Vector2(0.130f, 0.052f), new Vector2(-0.020f, 0.052f), new Vector2(-0.040f, -0.040f), new Vector2(-0.095f, -0.035f), new Vector2(-0.085f, 0.070f) }, 0.048f, 0f, 0.8f);
                c.Cable(madera, 0.017f, 8, new Vector3(0f, 0.095f, -0.060f), new Vector3(0f, 0.105f, -0.340f), new Vector3(0f, -0.030f, -0.340f), new Vector3(0f, 0.015f, -0.085f));
                c.Caja(Mat.Negro, new Vector3(0f, 0.035f, -0.362f), new Vector3(0.050f, 0.180f, 0.024f), 0.008f);
            }

            // canon
            float zm = z0 + canon * 0.5f;
            if (tipo == "liso") c.Revolucion(oscuro, new Vector3(0f, Yc + 0.008f, 0f), Eje.Z, 10, new Vector2(0.022f, z0), new Vector2(0.019f, z0 + 0.12f), new Vector2(0.015f, zFin));
            else if (tipo == "pesado") c.Revolucion(oscuro, new Vector3(0f, Yc + 0.008f, 0f), Eje.Z, 12, new Vector2(0.028f, z0), new Vector2(0.026f, zFin - 0.06f), new Vector2(0.032f, zFin - 0.055f), new Vector2(0.032f, zFin));
            else if (tipo == "estriado")
            {
                c.Cilindro(oscuro, new Vector3(0f, Yc + 0.008f, zm), 0.019f, canon, Eje.Z, 10);
                c.Repetir(6, i => { float g = i * Mathf.PI / 3f; c.Barra(metal, new Vector3(Mathf.Cos(g) * 0.022f, Yc + 0.008f + Mathf.Sin(g) * 0.022f, z0 + 0.04f), new Vector3(Mathf.Cos(g) * 0.022f, Yc + 0.008f + Mathf.Sin(g) * 0.022f, zFin - 0.08f), 0.0065f, 5); });
                c.Cilindro(oscuro, new Vector3(0f, Yc + 0.008f, zFin - 0.05f), 0.030f, 0.070f, Eje.Z, 10);
            }
            else if (tipo == "octogonal")
            {
                c.Revolucion(oscuro, new Vector3(0f, Yc + 0.008f, 0f), Eje.Z, 8, new Vector2(0.030f, z0), new Vector2(0.024f, zFin));
                c.Tubo(Mat.Laton, new Vector3(0f, Yc + 0.008f, zFin - 0.015f), 0.030f, 0.012f, 0.022f, Eje.Z, 8);
                c.Tubo(Mat.Laton, new Vector3(0f, Yc + 0.008f, z0 + 0.04f), 0.035f, 0.012f, 0.022f, Eje.Z, 8);
            }
            else   // silenciador integral
            {
                c.Cilindro(oscuro, new Vector3(0f, Yc + 0.008f, z0 + 0.08f), 0.019f, 0.17f, Eje.Z, 10);
                c.Revolucion(Mat.Negro, new Vector3(0f, Yc + 0.008f, 0f), Eje.Z, 12, new Vector2(0.022f, z0 + 0.14f), new Vector2(0.040f, z0 + 0.17f), new Vector2(0.040f, zFin + 0.05f), new Vector2(0.028f, zFin + 0.07f));
                c.Tubo(metal, new Vector3(0f, Yc + 0.008f, z0 + 0.19f), 0.043f, 0.020f, 0.018f, Eje.Z, 12);
            }
            float zBoca = tipo == "silenciador" ? zFin + 0.07f : zFin;
            if (f.Si("freno") && tipo != "silenciador")
            {
                c.Caja(metal, new Vector3(0f, Yc + 0.008f, zFin + 0.038f), new Vector3(0.082f, 0.048f, 0.080f), 0.012f);
                c.Repetir(2, i => c.Caja(Mat.Negro, new Vector3(0f, Yc + 0.008f, zFin + 0.022f + i * 0.032f), new Vector3(0.086f, 0.024f, 0.012f)));
                zBoca += 0.078f;
            }
            c.Boca(new Vector3(0f, Yc + 0.008f, zBoca));

            // cargador
            var mag = c.NuevoGrupo("Cargador", new Vector3(0f, 0.05f, 0.09f));
            c.En(mag, () =>
            {
                if (cargador == "interno") c.Caja(oscuro, new Vector3(0f, 0.049f, 0.095f), new Vector3(0.038f, 0.012f, 0.090f), 0.003f);
                else if (cargador == "caja") c.Perfil(oscuro, new[] { new Vector2(0.062f, 0.060f), new Vector2(0.138f, 0.060f), new Vector2(0.140f, -0.015f), new Vector2(0.066f, -0.020f) }, 0.038f, 0f, 0.85f);
                else if (cargador == "largo") c.Perfil(oscuro, new[] { new Vector2(0.060f, 0.060f), new Vector2(0.138f, 0.060f), new Vector2(0.165f, -0.110f), new Vector2(0.090f, -0.125f) }, 0.040f, 0f, 0.85f);
                else if (cargador == "rotativo")
                {
                    c.Cilindro(metal, new Vector3(0f, 0.030f, 0.100f), 0.048f, 0.095f, Eje.Z, 12);
                    c.Cilindro(Mat.Negro, new Vector3(0f, 0.030f, 0.100f), 0.016f, 0.108f, Eje.Z, 8);
                }
                else   // peine de cartuchos asomando por arriba
                {
                    c.Caja(metal, new Vector3(0f, Yc + 0.068f, 0.000f), new Vector3(0.050f, 0.014f, 0.016f));
                    c.Repetir(5, i => c.Cilindro(Mat.Laton, new Vector3(0f, Yc + 0.045f + (i % 2) * 0.004f, -0.034f + i * 0.017f), 0.0075f, 0.078f, Eje.Y, 6));
                    c.Caja(oscuro, new Vector3(0f, 0.044f, 0.095f), new Vector3(0.042f, 0.026f, 0.100f), 0.006f);
                }
            });

            // miras
            float yt = Yc + 0.036f;
            if (mira == "hierro" || mira == "anilla")
            {
                float yb = Yc + 0.008f;
                c.Perfil(oscuro, new[] { new Vector2(zFin - 0.045f, yb), new Vector2(zFin - 0.012f, yb), new Vector2(zFin - 0.020f, yb + 0.055f), new Vector2(zFin - 0.032f, yb + 0.055f) }, 0.010f);
                if (mira == "hierro") c.Caja(oscuro, new Vector3(0f, yt + 0.012f, z0 + 0.05f), new Vector3(0.028f, 0.032f, 0.014f), 0.003f, new Vector3(20f, 0f, 0f));
                else
                {
                    c.Anillo(oscuro, new Vector3(0f, yt + 0.036f, -0.030f), 0.024f, 0.011f, Eje.Z, 14, 6);
                    c.Caja(oscuro, new Vector3(0f, yt + 0.004f, -0.030f), new Vector3(0.022f, 0.028f, 0.018f), 0.003f);
                    c.Anillo(oscuro, new Vector3(0f, yb + 0.058f, zFin - 0.026f), 0.018f, 0.008f, Eje.Z, 12, 5);
                }
            }
            else if (mira == "larga" || mira == "corta")
            {
                bool l = mira == "larga";
                float h = l ? 0.17f : 0.095f, ys = yt + 0.040f, r = l ? 0.020f : 0.028f;
                c.Revolucion(Mat.Negro, new Vector3(0f, ys, 0.050f), Eje.Z, 12, new Vector2(r * 1.3f, -h), new Vector2(r * 1.3f, -h * 0.65f), new Vector2(r * 0.8f, -h * 0.48f), new Vector2(r * 0.8f, h * 0.42f), new Vector2(r * 1.6f, h * 0.68f), new Vector2(r * 1.6f, h));
                c.Cilindro(Mat.Vidrio, new Vector3(0f, ys, 0.050f + h + 0.002f), r * 1.25f, 0.006f, Eje.Z, 12);
                c.Cilindro(metal, new Vector3(0f, ys + r, 0.050f), 0.012f, 0.024f, Eje.Y, 8);
                c.Cilindro(metal, new Vector3(r, ys, 0.050f), 0.012f, 0.022f, Eje.X, 8);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(0f, yt + 0.010f, 0.050f + s * h * 0.35f), new Vector3(0.026f, 0.034f, 0.018f), 0.003f));
            }
            else   // lunette: visor adelantado, montado sobre el canon
            {
                float ys = yt + 0.045f;
                c.Revolucion(Mat.Laton, new Vector3(0f, ys, 0.27f), Eje.Z, 10, new Vector2(0.019f, -0.15f), new Vector2(0.017f, 0.11f), new Vector2(0.026f, 0.14f), new Vector2(0.026f, 0.16f));
                c.Simetrico(s => c.Caja(oscuro, new Vector3(0f, yt + 0.010f, 0.27f + s * 0.09f), new Vector3(0.018f, 0.054f, 0.014f), 0.003f));
            }

            // apoyo
            float zb = Mathf.Min(zg - 0.04f, zFin - 0.08f);
            if (culata == "completa") zb = 0.44f;
            if (apoyo == "bipode" || apoyo == "bipode_bajo")
            {
                bool bajo = apoyo == "bipode_bajo";
                float yPie = bajo ? -0.055f : -0.170f, ancho = bajo ? 0.170f : 0.110f;
                c.Caja(oscuro, new Vector3(0f, 0.058f, zb), new Vector3(0.048f, 0.030f, 0.040f), 0.006f);
                c.Simetrico(s =>
                {
                    c.Barra(metal, new Vector3(s * 0.020f, 0.055f, zb), new Vector3(s * ancho, yPie, zb + 0.030f), 0.010f, 6);
                    c.Caja(Mat.Negro, new Vector3(s * ancho, yPie, zb + 0.030f), new Vector3(0.035f, 0.016f, 0.050f), 0.004f);
                });
            }
            else if (apoyo == "correa")
            {
                c.Cable(Mat.Cuero, 0.008f, 5, new Vector3(0f, 0.070f, zb), new Vector3(0f, -0.045f, 0.250f), new Vector3(0f, -0.095f, 0.020f), new Vector3(0f, -0.075f, -0.180f), new Vector3(0f, -0.030f, zCant + 0.050f));
            }

            if (f.Si("carrillera"))
            {
                c.Caja(Mat.Cuero, new Vector3(0f, 0.123f, -0.230f), new Vector3(0.060f, 0.045f, 0.130f), 0.015f);
            }
            if (f.Si("cartuchera"))
            {
                c.Caja(Mat.Cuero, new Vector3(0f, 0.045f, -0.245f), new Vector3(0.068f, 0.075f, 0.135f), 0.008f);
                c.Repetir(5, i => c.Simetrico(s => c.Cilindro(Mat.Laton, new Vector3(s * 0.036f, 0.075f, -0.295f + i * 0.025f), 0.008f, 0.060f, Eje.Y, 6)));
            }
        }
    }
}
