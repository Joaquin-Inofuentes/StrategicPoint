using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles semiautomaticos de tirador. E: culata(fija|regulable|esqueleto|clasica|tubo), frente(riel|madera|perforado|octogonal|corto),
    // mira(tubo|prisma|doble|termica|alta), cargador(recto|curvo|corto|tambor|doble), boca(freno|silenciador|bocacha|lisa|compensador), bipode, empunadura_vert, laser.
    [FamiliaMil("rifles_tirador", "ligeras")]
    public sealed class Familia_RiflesTirador : IFamiliaDePieza
    {
        const float Yc = 0.110f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.50f);
            var cuerpo = Mat.Acento; var oscuro = Mat.MetalOscuro; var metal = Mat.Metal; var negro = Mat.Negro;
            string culata = f.Texto("culata", "fija"), frente = f.Texto("frente", "riel"), mira = f.Texto("mira", "tubo");
            string cargador = f.Texto("cargador", "recto"), boca = f.Texto("boca", "lisa");
            bool clasica = culata == "clasica";
            float z0 = 0.19f, zFin = z0 + canon;

            // receptor superior e inferior
            c.Perfil(clasica ? oscuro : cuerpo, new[] { new Vector2(-0.100f, 0.095f), new Vector2(z0, 0.095f), new Vector2(z0, 0.140f), new Vector2(0.165f, 0.150f), new Vector2(-0.080f, 0.150f), new Vector2(-0.100f, 0.130f) }, 0.052f, 0f, 0.82f);
            if (!clasica)
            {
                c.Perfil(cuerpo, new[] { new Vector2(-0.100f, 0.097f), new Vector2(0.175f, 0.097f), new Vector2(0.175f, 0.052f), new Vector2(0.080f, 0.052f), new Vector2(0.065f, 0.068f), new Vector2(-0.085f, 0.065f) }, 0.058f, 0f, 0.85f);
                c.Perfil(oscuro, new[] { new Vector2(-0.058f, 0.068f), new Vector2(-0.006f, 0.068f), new Vector2(-0.038f, -0.052f), new Vector2(-0.092f, -0.045f) }, 0.040f, 0f, 0.82f);
                c.Caja(metal, new Vector3(0f, 0.155f, 0.035f), new Vector3(0.030f, 0.012f, 0.240f), 0.002f);
            }
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0.03f, 0.115f, 0.08f), Mov.Retroceso, Vector3.back, 0.05f);
            c.En(cerrojo, () =>
            {
                c.Caja(negro, new Vector3(0.027f, 0.118f, 0.060f), new Vector3(0.006f, 0.026f, 0.080f));
                c.Barra(metal, new Vector3(0.026f, 0.118f, 0.085f), new Vector3(0.062f, 0.118f, 0.085f), 0.008f, 6);
            });
            c.Cable(oscuro, 0.0055f, 6, new Vector3(0f, 0.070f, 0.055f), new Vector3(0f, 0.026f, 0.045f), new Vector3(0f, 0.026f, -0.004f), new Vector3(0f, 0.045f, -0.022f));
            c.Barra(metal, new Vector3(0f, 0.070f, 0.018f), new Vector3(0f, 0.040f, 0.011f), 0.0045f, 6);

            // culata
            if (culata == "fija")
            {
                c.Perfil(cuerpo, new[] { new Vector2(-0.095f, 0.142f), new Vector2(-0.355f, 0.145f), new Vector2(-0.365f, -0.015f), new Vector2(-0.310f, -0.010f), new Vector2(-0.190f, 0.080f), new Vector2(-0.095f, 0.085f) }, 0.050f, 0f, 0.8f);
                c.Caja(negro, new Vector3(0f, 0.065f, -0.372f), new Vector3(0.054f, 0.170f, 0.022f), 0.007f);
            }
            else if (culata == "regulable")
            {
                c.Cilindro(oscuro, new Vector3(0f, 0.115f, -0.190f), 0.019f, 0.200f, Eje.Z, 10);
                c.Repetir(4, i => c.Cilindro(metal, new Vector3(0f, 0.115f, -0.120f - i * 0.028f), 0.022f, 0.008f, Eje.Z, 10));
                c.Perfil(cuerpo, new[] { new Vector2(-0.210f, 0.150f), new Vector2(-0.350f, 0.155f), new Vector2(-0.358f, -0.010f), new Vector2(-0.305f, -0.005f), new Vector2(-0.215f, 0.085f) }, 0.052f, 0f, 0.82f);
                c.Caja(metal, new Vector3(0f, 0.168f, -0.265f), new Vector3(0.042f, 0.024f, 0.100f), 0.008f);
                c.Caja(negro, new Vector3(0f, 0.070f, -0.364f), new Vector3(0.056f, 0.175f, 0.020f), 0.006f);
            }
            else if (culata == "esqueleto")
            {
                c.Barra(oscuro, new Vector3(0f, 0.130f, -0.095f), new Vector3(0f, 0.130f, -0.370f), 0.015f, 8);
                c.Cable(oscuro, 0.012f, 6, new Vector3(0f, 0.080f, -0.095f), new Vector3(0f, 0.060f, -0.180f), new Vector3(0f, -0.020f, -0.370f));
                c.Caja(cuerpo, new Vector3(0f, 0.152f, -0.260f), new Vector3(0.046f, 0.030f, 0.130f), 0.010f);
                c.Caja(negro, new Vector3(0f, 0.058f, -0.378f), new Vector3(0.048f, 0.175f, 0.024f), 0.007f);
            }
            else if (clasica)
            {
                c.Perfil(cuerpo, new[] { new Vector2(-0.370f, 0.118f), new Vector2(-0.100f, 0.112f), new Vector2(-0.060f, 0.100f), new Vector2(0.190f, 0.100f), new Vector2(0.190f, 0.055f), new Vector2(-0.010f, 0.055f), new Vector2(-0.070f, -0.008f), new Vector2(-0.115f, 0.005f), new Vector2(-0.135f, 0.035f), new Vector2(-0.370f, -0.040f) }, 0.052f, 0f, 0.78f);
                c.Caja(metal, new Vector3(0f, 0.038f, -0.376f), new Vector3(0.054f, 0.158f, 0.018f), 0.005f);
            }
            else   // tubo: culata de tubo con carrillera alta
            {
                c.Barra(metal, new Vector3(0f, 0.105f, -0.095f), new Vector3(0f, 0.105f, -0.345f), 0.024f, 10);
                c.Caja(negro, new Vector3(0f, 0.070f, -0.360f), new Vector3(0.052f, 0.150f, 0.040f), 0.014f);
                c.Cilindro(negro, new Vector3(0f, 0.118f, -0.235f), 0.033f, 0.120f, Eje.Z, 10);
            }

            // guardamano y canon
            float largoG = frente == "corto" ? 0.11f : canon * 0.62f;
            float zg = z0 + largoG * 0.5f, zgf = z0 + largoG;
            c.Cilindro(oscuro, new Vector3(0f, Yc + 0.006f, z0 + canon * 0.5f), 0.017f, canon, Eje.Z, 10);
            if (frente == "riel")
            {
                c.Caja(cuerpo, new Vector3(0f, Yc + 0.004f, zg), new Vector3(0.064f, 0.072f, largoG), 0.016f);
                c.Caja(metal, new Vector3(0f, 0.155f, zg), new Vector3(0.030f, 0.012f, largoG), 0.002f);
                c.Repetir(4, i => c.Simetrico(s => c.Caja(negro, new Vector3(s * 0.031f, Yc + 0.004f, z0 + largoG * (0.15f + i * 0.23f)), new Vector3(0.006f, 0.022f, largoG * 0.13f))));
            }
            else if (frente == "madera")
            {
                c.Casco(cuerpo, 0f, (z0 - 0.005f, 0.062f, 0.055f, 0.120f, 0.25f), (zgf - 0.03f, 0.052f, 0.072f, 0.118f, 0.25f), (zgf, 0.042f, 0.085f, 0.115f, 0.25f));
                c.Casco(cuerpo, 0f, (z0, 0.044f, 0.120f, 0.148f, 0.3f), (zgf - 0.05f, 0.038f, 0.120f, 0.140f, 0.3f));
                c.Caja(metal, new Vector3(0f, Yc, zgf - 0.020f), new Vector3(0.058f, 0.060f, 0.018f), 0.008f);
                c.Cilindro(oscuro, new Vector3(0f, 0.140f, z0 + canon * 0.55f), 0.010f, canon * 0.60f, Eje.Z, 8);
            }
            else if (frente == "perforado")
            {
                c.Tubo(cuerpo, new Vector3(0f, Yc + 0.006f, zg), 0.040f, 0.028f, largoG, Eje.Z, 12);
                c.Repetir(5, i =>
                {
                    float z = z0 + largoG * (0.12f + i * 0.19f);
                    c.Simetrico(s => c.Caja(negro, new Vector3(s * 0.038f, Yc + 0.006f, z), new Vector3(0.006f, 0.022f, 0.022f)));
                    c.Caja(negro, new Vector3(0f, Yc + 0.044f, z), new Vector3(0.022f, 0.006f, 0.022f));
                });
            }
            else if (frente == "octogonal")
            {
                c.Revolucion(cuerpo, new Vector3(0f, Yc + 0.006f, 0f), Eje.Z, 8, new Vector2(0.046f, z0 - 0.004f), new Vector2(0.046f, z0 + largoG * 0.7f), new Vector2(0.034f, zgf));
                c.Simetrico(s => c.Caja(metal, new Vector3(s * 0.043f, Yc + 0.006f, zg - 0.02f), new Vector3(0.010f, 0.014f, largoG * 0.55f), 0.002f));
            }
            else
            {
                c.Caja(cuerpo, new Vector3(0f, Yc, zg), new Vector3(0.060f, 0.070f, largoG), 0.014f);
                c.Cilindro(metal, new Vector3(0f, Yc + 0.006f, zgf + 0.012f), 0.030f, 0.028f, Eje.Z, 10);
            }

            // boca
            float yB = Yc + 0.006f, zBoca = zFin;
            if (boca == "freno")
            {
                c.Caja(metal, new Vector3(0f, yB, zFin + 0.035f), new Vector3(0.054f, 0.044f, 0.075f), 0.012f);
                c.Repetir(3, i => c.Caja(negro, new Vector3(0f, yB, zFin + 0.015f + i * 0.021f), new Vector3(0.058f, 0.022f, 0.008f)));
                zBoca += 0.072f;
            }
            else if (boca == "silenciador")
            {
                c.Revolucion(negro, new Vector3(0f, yB, zFin), Eje.Z, 12, new Vector2(0.020f, -0.02f), new Vector2(0.034f, 0.005f), new Vector2(0.034f, 0.210f), new Vector2(0.022f, 0.225f));
                c.Tubo(metal, new Vector3(0f, yB, zFin + 0.030f), 0.037f, 0.022f, 0.016f, Eje.Z, 12);
                zBoca += 0.225f;
            }
            else if (boca == "bocacha")
            {
                c.Revolucion(metal, new Vector3(0f, yB, zFin), Eje.Z, 10, new Vector2(0.020f, -0.01f), new Vector2(0.022f, 0.070f), new Vector2(0.035f, 0.115f), new Vector2(0.026f, 0.118f), new Vector2(0.012f, 0.070f));
                zBoca += 0.118f;
            }
            else if (boca == "compensador")
            {
                c.Cilindro(metal, new Vector3(0f, yB, zFin + 0.030f), 0.030f, 0.070f, Eje.Z, 12);
                c.Repetir(3, i => c.Caja(negro, new Vector3(0f, yB + 0.029f, zFin + 0.010f + i * 0.020f), new Vector3(0.026f, 0.006f, 0.010f)));
                c.Tubo(oscuro, new Vector3(0f, yB, zFin + 0.070f), 0.024f, 0.012f, 0.016f, Eje.Z, 10);
                zBoca += 0.078f;
            }
            else
            {
                c.Tubo(metal, new Vector3(0f, yB, zFin), 0.022f, 0.011f, 0.028f, Eje.Z, 10);
                c.Perfil(oscuro, new[] { new Vector2(zFin - 0.070f, yB), new Vector2(zFin - 0.035f, yB), new Vector2(zFin - 0.048f, yB + 0.060f), new Vector2(zFin - 0.064f, yB + 0.060f) }, 0.010f);
                zBoca += 0.014f;
            }
            c.Boca(new Vector3(0f, yB, zBoca));

            // cargador
            var mag = c.NuevoGrupo("Cargador", new Vector3(0f, 0.055f, 0.125f));
            c.En(mag, () =>
            {
                if (cargador == "recto") c.Perfil(oscuro, new[] { new Vector2(0.090f, 0.062f), new Vector2(0.165f, 0.062f), new Vector2(0.180f, -0.085f), new Vector2(0.110f, -0.095f) }, 0.040f, 0f, 0.85f);
                else if (cargador == "curvo") c.Perfil(oscuro, new[] { new Vector2(0.090f, 0.062f), new Vector2(0.162f, 0.062f), new Vector2(0.185f, -0.040f), new Vector2(0.250f, -0.135f), new Vector2(0.192f, -0.175f), new Vector2(0.125f, -0.075f) }, 0.040f, 0f, 0.85f);
                else if (cargador == "corto") c.Perfil(oscuro, new[] { new Vector2(0.092f, 0.062f), new Vector2(0.165f, 0.062f), new Vector2(0.167f, 0.010f), new Vector2(0.096f, 0.006f) }, 0.042f, 0f, 0.85f);
                else if (cargador == "tambor")
                {
                    c.Caja(oscuro, new Vector3(0f, 0.035f, 0.128f), new Vector3(0.038f, 0.060f, 0.064f), 0.006f);
                    c.Cilindro(oscuro, new Vector3(0f, -0.050f, 0.128f), 0.075f, 0.074f, Eje.X, 16);
                    c.Cilindro(metal, new Vector3(0f, -0.050f, 0.128f), 0.030f, 0.088f, Eje.X, 10);
                }
                else   // dos cargadores unidos
                {
                    c.Simetrico(s => c.Perfil(oscuro, new[] { new Vector2(0.090f, 0.062f), new Vector2(0.165f, 0.062f), new Vector2(0.188f, -0.110f), new Vector2(0.118f, -0.122f) }, 0.036f, s * 0.024f, 0.85f));
                    c.Caja(cuerpo, new Vector3(0f, -0.030f, 0.140f), new Vector3(0.094f, 0.030f, 0.086f), 0.004f);
                }
            });

            // mira
            float yr = clasica ? 0.150f : 0.160f;
            void Visor(float y, float zc, float largo, float r, Mat m)
            {
                float h = largo * 0.5f;
                c.Revolucion(m, new Vector3(0f, y, zc), Eje.Z, 12, new Vector2(r * 1.35f, -h), new Vector2(r * 1.35f, -h * 0.6f), new Vector2(r * 0.85f, -h * 0.42f), new Vector2(r * 0.85f, h * 0.4f), new Vector2(r * 1.55f, h * 0.65f), new Vector2(r * 1.55f, h));
                c.Cilindro(Mat.Vidrio, new Vector3(0f, y, zc + h + 0.002f), r * 1.2f, 0.006f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(0f, (yr + y - r * 0.6f) * 0.5f, zc + s * h * 0.3f), new Vector3(0.026f, y - yr - r * 0.3f, 0.018f), 0.003f));
            }
            if (mira == "tubo")
            {
                Visor(yr + 0.048f, 0.040f, 0.300f, 0.022f, negro);
                c.Cilindro(metal, new Vector3(0f, yr + 0.074f, 0.040f), 0.012f, 0.022f, Eje.Y, 8);
            }
            else if (mira == "prisma")
            {
                c.Caja(negro, new Vector3(0f, yr + 0.016f, 0.020f), new Vector3(0.044f, 0.034f, 0.100f), 0.008f);
                c.Cono(negro, new Vector3(0f, yr + 0.055f, 0.050f), 0.028f, 0.040f, 0.090f, Eje.Z, 10);
                c.Cilindro(negro, new Vector3(0f, yr + 0.052f, -0.020f), 0.026f, 0.050f, Eje.Z, 10);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, yr + 0.055f, 0.097f), 0.032f, 0.006f, Eje.Z, 10);
                c.Caja(Mat.LuzAmbar, new Vector3(0f, yr + 0.091f, 0.020f), new Vector3(0.010f, 0.012f, 0.060f));
            }
            else if (mira == "doble")
            {
                Visor(yr + 0.046f, 0.030f, 0.240f, 0.022f, negro);
                c.Caja(oscuro, new Vector3(0f, yr + 0.078f, 0.030f), new Vector3(0.028f, 0.024f, 0.055f), 0.004f);
                c.Simetrico(s => c.Caja(negro, new Vector3(s * 0.017f, yr + 0.110f, 0.040f), new Vector3(0.006f, 0.046f, 0.012f)));
                c.Caja(negro, new Vector3(0f, yr + 0.135f, 0.040f), new Vector3(0.042f, 0.006f, 0.014f));
                c.Esfera(Mat.LuzRoja, new Vector3(0f, yr + 0.108f, 0.038f), 0.007f, 6, 3);
            }
            else if (mira == "termica")
            {
                c.Caja(oscuro, new Vector3(0f, yr + 0.044f, 0.045f), new Vector3(0.085f, 0.075f, 0.170f), 0.020f);
                c.Cilindro(negro, new Vector3(0f, yr + 0.048f, 0.150f), 0.040f, 0.050f, Eje.Z, 12);
                c.Cilindro(Mat.LuzAmbar, new Vector3(0f, yr + 0.048f, 0.177f), 0.024f, 0.006f, Eje.Z, 10);
                c.Cilindro(negro, new Vector3(0f, yr + 0.048f, -0.060f), 0.030f, 0.045f, Eje.Z, 10);
            }
            else   // alta: visor largo de poste, muy elevado
            {
                Visor(yr + 0.090f, 0.070f, 0.420f, 0.017f, metal);
                c.Simetrico(s => c.Anillo(oscuro, new Vector3(0f, yr + 0.090f, 0.070f + s * 0.063f), 0.022f, 0.012f, Eje.Z, 12, 5));
                c.Barra(oscuro, new Vector3(0f, yr, 0.007f), new Vector3(0f, yr + 0.080f, 0.133f), 0.007f, 6);
            }

            if (f.Si("bipode"))
            {
                float zb = Mathf.Min(zgf - 0.040f, zFin - 0.10f);
                c.Caja(oscuro, new Vector3(0f, 0.076f, zb), new Vector3(0.042f, 0.040f, 0.036f), 0.006f);
                c.Simetrico(s =>
                {
                    c.Barra(metal, new Vector3(s * 0.020f, 0.070f, zb), new Vector3(s * 0.120f, -0.150f, zb + 0.025f), 0.009f, 6);
                    c.Caja(negro, new Vector3(s * 0.120f, -0.152f, zb + 0.025f), new Vector3(0.030f, 0.014f, 0.045f), 0.004f);
                });
            }
            if (f.Si("empunadura_vert"))
            {
                float z = z0 + Mathf.Min(0.09f, largoG * 0.6f);
                c.Cilindro(negro, new Vector3(0f, 0.030f, z), 0.020f, 0.100f, Eje.Y, 10);
                c.Cilindro(metal, new Vector3(0f, -0.022f, z), 0.023f, 0.012f, Eje.Y, 10);
            }
            if (f.Si("laser"))
            {
                float z = z0 + largoG * 0.65f;
                c.Caja(metal, new Vector3(-0.050f, Yc, z), new Vector3(0.030f, 0.040f, 0.090f), 0.006f);
                c.Cilindro(Mat.LuzRoja, new Vector3(-0.050f, Yc + 0.006f, z + 0.048f), 0.007f, 0.006f, Eje.Z, 8);
            }
        }
    }
}
