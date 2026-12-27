using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Fusiles antimaterial. E: config(convencional|bullpup|tubular), cargador(caja|lateral|monotiro|tambor|superior), freno(flecha|caja|multiple|supresor|campana),
    // apoyo(bipode|tripode|esquis|monopie|trineo), canon(liso|estriado|camisa|doble), mira(grande|doble|hierro|termica), asa, escudo.
    [FamiliaMil("rifles_antimaterial", "ligeras")]
    public sealed class Familia_RiflesAntimaterial : IFamiliaDePieza
    {
        const float Yc = 0.120f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float canon = f.Num("canon_largo", 0.80f);
            var cuerpo = Mat.Acento; var oscuro = Mat.MetalOscuro; var metal = Mat.Metal;
            string config = f.Texto("config", "convencional"), cargador = f.Texto("cargador", "caja"), freno = f.Texto("freno", "flecha");
            string apoyo = f.Texto("apoyo", "bipode"), tipo = f.Texto("canon", "liso"), mira = f.Texto("mira", "grande");
            bool bull = config == "bullpup";
            float zIni = -0.14f, zRec = 0.30f, zFin = zRec + canon;

            // receptor
            if (config == "tubular")
            {
                c.Cilindro(cuerpo, new Vector3(0f, Yc, (zIni + zRec) * 0.5f), 0.062f, zRec - zIni, Eje.Z, 14);
                c.Simetrico(s => c.Cilindro(oscuro, new Vector3(0f, Yc, s < 0 ? zIni + 0.02f : zRec - 0.02f), 0.072f, 0.040f, Eje.Z, 14));
                c.Caja(oscuro, new Vector3(0f, 0.062f, 0.02f), new Vector3(0.060f, 0.030f, 0.240f), 0.008f);
            }
            else
            {
                c.Perfil(cuerpo, new[] { new Vector2(zIni, 0.065f), new Vector2(0.24f, 0.055f), new Vector2(zRec, 0.090f), new Vector2(zRec, 0.160f), new Vector2(0.26f, 0.180f), new Vector2(zIni, 0.180f) }, 0.090f, 0f, 0.82f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.120f, 0.160f), new Vector3(0.096f, 0.020f, 0.160f), 0.003f);
                c.Caja(oscuro, new Vector3(0f, 0.186f, 0.070f), new Vector3(0.040f, 0.018f, 0.340f), 0.004f);
            }
            var cerrojo = c.NuevoGrupo("Cerrojo", new Vector3(0f, Yc, -0.02f), Mov.Retroceso, Vector3.back, 0.09f);
            c.En(cerrojo, () =>
            {
                c.Barra(metal, new Vector3(0.035f, Yc + 0.015f, -0.050f), new Vector3(0.120f, Yc - 0.010f, -0.060f), 0.013f, 8);
                c.Esfera(metal, new Vector3(0.128f, Yc - 0.013f, -0.060f), 0.025f, 8, 4);
            });

            // empunadura, guardamonte, culata
            float zg = bull ? 0.14f : -0.02f;
            c.Perfil(oscuro, new[] { new Vector2(zg - 0.060f, 0.070f), new Vector2(zg, 0.070f), new Vector2(zg - 0.030f, -0.065f), new Vector2(zg - 0.095f, -0.058f) }, 0.048f, 0f, 0.82f);
            c.Cable(oscuro, 0.007f, 6, new Vector3(0f, 0.070f, zg + 0.070f), new Vector3(0f, 0.025f, zg + 0.055f), new Vector3(0f, 0.025f, zg), new Vector3(0f, 0.045f, zg - 0.022f));
            c.Barra(metal, new Vector3(0f, 0.068f, zg + 0.022f), new Vector3(0f, 0.040f, zg + 0.015f), 0.006f, 6);
            float zCant;
            if (bull)
            {
                zCant = -0.46f;
                c.Perfil(cuerpo, new[] { new Vector2(zIni + 0.01f, 0.182f), new Vector2(-0.440f, 0.175f), new Vector2(-0.450f, -0.030f), new Vector2(-0.260f, -0.030f), new Vector2(-0.150f, 0.055f), new Vector2(zIni + 0.01f, 0.065f) }, 0.084f, 0f, 0.82f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.072f, -0.462f), new Vector3(0.090f, 0.220f, 0.030f), 0.010f);
            }
            else
            {
                zCant = -0.52f;
                c.Barra(oscuro, new Vector3(0f, 0.150f, zIni), new Vector3(0f, 0.145f, -0.490f), 0.022f, 10);
                c.Barra(oscuro, new Vector3(0f, 0.080f, zIni), new Vector3(0f, -0.005f, -0.470f), 0.016f, 8);
                c.Perfil(cuerpo, new[] { new Vector2(-0.510f, 0.190f), new Vector2(-0.310f, 0.180f), new Vector2(-0.360f, 0.115f), new Vector2(-0.440f, 0.090f), new Vector2(-0.445f, -0.030f), new Vector2(-0.510f, -0.035f) }, 0.064f, 0f, 0.8f);
                c.Caja(Mat.Negro, new Vector3(0f, 0.078f, -0.522f), new Vector3(0.080f, 0.235f, 0.030f), 0.010f);
            }

            // canon
            float yB = Yc + 0.005f;
            if (tipo == "doble")
            {
                c.Simetrico(s => c.Cilindro(oscuro, new Vector3(s * 0.030f, yB, zRec + canon * 0.5f), 0.024f, canon, Eje.Z, 10));
                c.Repetir(3, i => c.Caja(metal, new Vector3(0f, yB, zRec + 0.05f + i * (canon - 0.10f) * 0.5f), new Vector3(0.125f, 0.065f, 0.032f), 0.012f));
            }
            else
            {
                c.Cilindro(oscuro, new Vector3(0f, yB, zRec + canon * 0.5f), 0.028f, canon, Eje.Z, 12);
                c.Cilindro(metal, new Vector3(0f, yB, zRec + 0.040f), 0.046f, 0.080f, Eje.Z, 12);
                if (tipo == "estriado")
                    c.Repetir(6, i => { float g = i * Mathf.PI / 3f; var o = new Vector3(Mathf.Cos(g) * 0.031f, Mathf.Sin(g) * 0.031f, 0f); c.Barra(metal, new Vector3(0f, yB, zRec + 0.08f) + o, new Vector3(0f, yB, zFin - 0.10f) + o, 0.010f, 5); });
                else if (tipo == "camisa")
                {
                    float l = canon * 0.58f;
                    c.Tubo(cuerpo, new Vector3(0f, yB, zRec + l * 0.5f), 0.058f, 0.040f, l, Eje.Z, 8);
                    c.Repetir(4, i => c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.053f, yB, zRec + 0.07f + i * l * 0.23f), new Vector3(0.008f, 0.030f, l * 0.12f))));
                }
            }

            // freno de boca
            float zBoca = zFin;
            if (freno == "flecha")
            {
                c.Planta(metal, new[] { new Vector2(-0.030f, zFin - 0.02f), new Vector2(0.030f, zFin - 0.02f), new Vector2(0.030f, zFin + 0.11f), new Vector2(0.100f, zFin + 0.035f), new Vector2(0.115f, zFin + 0.075f), new Vector2(0.030f, zFin + 0.165f), new Vector2(-0.030f, zFin + 0.165f), new Vector2(-0.115f, zFin + 0.075f), new Vector2(-0.100f, zFin + 0.035f), new Vector2(-0.030f, zFin + 0.11f) }, 0.050f, yB, 0.92f);
                zBoca += 0.165f;
            }
            else if (freno == "caja")
            {
                c.Caja(metal, new Vector3(0f, yB, zFin + 0.070f), new Vector3(0.135f, 0.085f, 0.150f), 0.018f);
                c.Repetir(3, i => c.Caja(Mat.Negro, new Vector3(0f, yB, zFin + 0.030f + i * 0.042f), new Vector3(0.140f, 0.052f, 0.018f)));
                zBoca += 0.145f;
            }
            else if (freno == "multiple")
            {
                c.Cilindro(oscuro, new Vector3(0f, yB, zFin + 0.100f), 0.032f, 0.210f, Eje.Z, 10);
                c.Repetir(4, i => c.Cilindro(metal, new Vector3(0f, yB, zFin + 0.025f + i * 0.056f), 0.062f - i * 0.004f, 0.024f, Eje.Z, 12));
                zBoca += 0.205f;
            }
            else if (freno == "supresor")
            {
                c.Revolucion(Mat.Negro, new Vector3(0f, yB, zFin), Eje.Z, 14, new Vector2(0.034f, -0.03f), new Vector2(0.072f, 0.01f), new Vector2(0.072f, 0.360f), new Vector2(0.048f, 0.390f));
                c.Repetir(3, i => c.Tubo(metal, new Vector3(0f, yB, zFin + 0.050f + i * 0.140f), 0.077f, 0.050f, 0.022f, Eje.Z, 14));
                zBoca += 0.390f;
            }
            else   // campana
            {
                c.Revolucion(metal, new Vector3(0f, yB, zFin), Eje.Z, 12, new Vector2(0.030f, -0.02f), new Vector2(0.045f, 0.05f), new Vector2(0.095f, 0.140f), new Vector2(0.080f, 0.145f), new Vector2(0.030f, 0.080f));
                zBoca += 0.145f;
            }
            c.Boca(new Vector3(0f, yB, zBoca));

            // cargador
            var mag = c.NuevoGrupo("Cargador", new Vector3(0f, 0.06f, 0.14f));
            float zm = bull ? -0.180f : 0.155f, yb = bull ? -0.030f : 0.060f;
            c.En(mag, () =>
            {
                if (cargador == "caja")
                    c.Perfil(oscuro, new[] { new Vector2(zm - 0.065f, 0.070f), new Vector2(zm + 0.065f, 0.070f), new Vector2(zm + 0.075f, yb - 0.140f), new Vector2(zm - 0.055f, yb - 0.150f) }, 0.064f, 0f, 0.86f);
                else if (cargador == "lateral")
                {
                    c.Caja(oscuro, new Vector3(-0.130f, Yc, 0.140f), new Vector3(0.190f, 0.070f, 0.110f), 0.012f);
                    c.Caja(metal, new Vector3(-0.232f, Yc, 0.140f), new Vector3(0.022f, 0.082f, 0.122f), 0.006f);
                }
                else if (cargador == "monotiro")
                {
                    c.Cilindro(Mat.Laton, new Vector3(0.062f, Yc, 0.090f), 0.018f, 0.110f, Eje.Z, 8);
                    c.Cono(metal, new Vector3(0.062f, Yc, 0.170f), 0.018f, 0.002f, 0.050f, Eje.Z, 8);
                    c.Caja(oscuro, new Vector3(0.050f, Yc - 0.028f, 0.090f), new Vector3(0.030f, 0.018f, 0.120f), 0.004f);
                }
                else if (cargador == "tambor")
                {
                    c.Cilindro(oscuro, new Vector3(0f, yb - 0.085f, zm), 0.110f, 0.110f, Eje.Z, 16);
                    c.Cilindro(metal, new Vector3(0f, yb - 0.085f, zm), 0.055f, 0.126f, Eje.Z, 10);
                    c.Caja(oscuro, new Vector3(0f, (yb + 0.050f) * 0.5f, zm), new Vector3(0.056f, 0.070f - yb, 0.090f), 0.008f);
                }
                else   // superior: caja sobre el receptor
                {
                    float z = bull ? -0.230f : 0.170f;
                    c.Perfil(oscuro, new[] { new Vector2(z - 0.065f, 0.165f), new Vector2(z + 0.065f, 0.165f), new Vector2(z + 0.040f, 0.340f), new Vector2(z - 0.075f, 0.330f) }, 0.062f, 0f, 0.86f);
                    c.Caja(metal, new Vector3(0f, 0.340f, z - 0.018f), new Vector3(0.070f, 0.022f, 0.125f), 0.005f);
                }
            });

            // mira
            float yt = config == "tubular" ? Yc + 0.070f : 0.195f;
            float xm = cargador == "superior" && !bull ? -0.075f : 0f;
            float zs = bull ? 0.090f : 0.040f;
            if (xm != 0f) c.Caja(oscuro, new Vector3(-0.045f, yt - 0.020f, zs), new Vector3(0.060f, 0.022f, 0.090f), 0.004f);
            void Visor(float y, float r, float largo)
            {
                float h = largo * 0.5f;
                c.Revolucion(Mat.Negro, new Vector3(xm, y, zs), Eje.Z, 12, new Vector2(r * 1.3f, -h), new Vector2(r * 1.3f, -h * 0.65f), new Vector2(r * 0.8f, -h * 0.45f), new Vector2(r * 0.8f, h * 0.35f), new Vector2(r * 1.7f, h * 0.6f), new Vector2(r * 1.7f, h));
                c.Cilindro(Mat.Vidrio, new Vector3(xm, y, zs + h + 0.002f), r * 1.35f, 0.006f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(xm, yt + (y - yt - r * 0.8f) * 0.5f, zs + s * h * 0.3f), new Vector3(0.030f, y - yt - r * 0.4f, 0.024f), 0.003f));
            }
            if (mira == "grande") Visor(yt + 0.065f, 0.030f, 0.380f);
            else if (mira == "doble")
            {
                Visor(yt + 0.060f, 0.027f, 0.300f);
                c.Tubo(Mat.Negro, new Vector3(xm, yt + 0.140f, zs - 0.01f), 0.028f, 0.020f, 0.070f, Eje.Z, 12);
                c.Caja(oscuro, new Vector3(xm, yt + 0.103f, zs - 0.01f), new Vector3(0.018f, 0.040f, 0.040f), 0.003f);
                c.Cilindro(Mat.LuzRoja, new Vector3(xm, yt + 0.140f, zs - 0.01f), 0.006f, 0.006f, Eje.Z, 8);
            }
            else if (mira == "termica")
            {
                c.Caja(oscuro, new Vector3(xm, yt + 0.065f, zs), new Vector3(0.105f, 0.095f, 0.220f), 0.022f);
                c.Cilindro(Mat.Negro, new Vector3(xm, yt + 0.070f, zs + 0.130f), 0.050f, 0.050f, Eje.Z, 12);
                c.Cilindro(Mat.LuzAmbar, new Vector3(xm, yt + 0.070f, zs + 0.157f), 0.030f, 0.006f, Eje.Z, 10);
                c.Caja(Mat.Negro, new Vector3(xm, yt + 0.070f, zs - 0.130f), new Vector3(0.060f, 0.055f, 0.050f), 0.012f);
            }
            else
            {
                c.Perfil(oscuro, new[] { new Vector2(zFin - 0.060f, yB), new Vector2(zFin - 0.015f, yB), new Vector2(zFin - 0.028f, yB + 0.105f), new Vector2(zFin - 0.046f, yB + 0.105f) }, 0.014f);
                c.Anillo(oscuro, new Vector3(0f, yt + 0.062f, -0.07f), 0.030f, 0.014f, Eje.Z, 14, 6);
                c.Caja(oscuro, new Vector3(0f, yt + 0.018f, -0.07f), new Vector3(0.030f, 0.046f, 0.024f), 0.004f);
            }

            if (f.Si("asa"))
                c.Cable(Mat.Negro, 0.013f, 6, new Vector3(0.020f, yB, zRec + 0.10f), new Vector3(0.150f, yB + 0.085f, zRec + 0.11f), new Vector3(0.150f, yB + 0.085f, zRec + 0.24f), new Vector3(0.020f, yB, zRec + 0.25f));
            if (f.Si("escudo"))
            {
                float z = zRec + 0.140f;
                c.Simetrico(s =>
                {
                    c.Frente(cuerpo, new[] { new Vector2(s * 0.035f, 0.050f), new Vector2(s * 0.260f, 0.050f), new Vector2(s * 0.230f, 0.300f), new Vector2(s * 0.080f, 0.330f), new Vector2(s * 0.035f, 0.240f) }, 0.022f, z, 0.9f);
                });
                c.Caja(cuerpo, new Vector3(0f, 0.060f, z), new Vector3(0.090f, 0.050f, 0.024f), 0.004f);
            }

            // apoyo
            float zb = zRec + Mathf.Min(0.20f, canon * 0.3f);
            if (apoyo == "bipode" || apoyo == "esquis")
            {
                bool esq = apoyo == "esquis";
                c.Caja(oscuro, new Vector3(0f, 0.080f, zb), new Vector3(0.075f, 0.050f, 0.055f), 0.010f);
                c.Simetrico(s =>
                {
                    c.Barra(metal, new Vector3(s * 0.030f, 0.075f, zb), new Vector3(s * 0.180f, -0.180f, zb + 0.020f), 0.015f, 8);
                    if (esq) c.Perfil(oscuro, new[] { new Vector2(zb - 0.090f, -0.195f), new Vector2(zb + 0.110f, -0.195f), new Vector2(zb + 0.170f, -0.140f), new Vector2(zb + 0.090f, -0.172f), new Vector2(zb - 0.090f, -0.172f) }, 0.040f, s * 0.180f);
                    else c.Caja(Mat.Negro, new Vector3(s * 0.180f, -0.182f, zb + 0.020f), new Vector3(0.055f, 0.022f, 0.070f), 0.006f);
                });
            }
            else if (apoyo == "tripode")
            {
                float z = 0.230f;
                c.Cilindro(oscuro, new Vector3(0f, 0.035f, z), 0.036f, 0.060f, Eje.Y, 10);
                c.Cilindro(metal, new Vector3(0f, -0.050f, z), 0.022f, 0.150f, Eje.Y, 8);
                Vector3[] pies = { new Vector3(-0.260f, -0.320f, z + 0.170f), new Vector3(0.260f, -0.320f, z + 0.170f), new Vector3(0f, -0.320f, z - 0.330f) };
                foreach (var p in pies)
                {
                    c.Barra(oscuro, new Vector3(0f, -0.090f, z), p, 0.018f, 8);
                    c.Cilindro(Mat.Negro, p, 0.038f, 0.022f, Eje.Y, 8);
                }
            }
            else if (apoyo == "monopie")
            {
                c.Barra(metal, new Vector3(0f, yB, zb), new Vector3(0f, -0.175f, zb), 0.020f, 8);
                c.Cilindro(oscuro, new Vector3(0f, 0.040f, zb), 0.036f, 0.070f, Eje.Y, 10);
                c.Cono(Mat.Negro, new Vector3(0f, -0.180f, zb), 0.090f, 0.030f, 0.040f, Eje.Y, 10);
                c.Barra(metal, new Vector3(0f, 0.000f, zCant + 0.09f), new Vector3(0f, -0.180f, zCant + 0.09f), 0.012f, 6);
                c.Cilindro(Mat.Negro, new Vector3(0f, -0.185f, zCant + 0.09f), 0.030f, 0.025f, Eje.Y, 8);
            }
            else   // trineo
            {
                c.Simetrico(s =>
                {
                    c.Cable(metal, 0.016f, 6, new Vector3(s * 0.160f, -0.135f, -0.120f), new Vector3(s * 0.160f, -0.135f, zb + 0.150f), new Vector3(s * 0.160f, -0.070f, zb + 0.250f));
                    c.Barra(oscuro, new Vector3(s * 0.030f, 0.070f, 0.230f), new Vector3(s * 0.160f, -0.135f, 0.280f), 0.014f, 6);
                    c.Barra(oscuro, new Vector3(s * 0.030f, 0.070f, -0.080f), new Vector3(s * 0.160f, -0.135f, -0.060f), 0.014f, 6);
                });
                c.Barra(oscuro, new Vector3(-0.160f, -0.135f, 0.110f), new Vector3(0.160f, -0.135f, 0.110f), 0.014f, 6);
            }
        }
    }
}
