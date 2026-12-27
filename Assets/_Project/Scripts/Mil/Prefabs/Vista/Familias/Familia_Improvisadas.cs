using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Armas de fuego improvisadas con canos, maderas y cinta. E: cano(simple|doble_h|doble_v|racimo|embudo|grueso),
    // culata(tabla|tubo|muleta|pistola|horqueta), cargador(no|lata|lateral|tolva|disco), mira(no|clavos|catalejo), apoyo(no|palos|manija), bayoneta, mecha.
    [FamiliaMil("improvisadas", "ligeras")]
    public sealed class Familia_Improvisadas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var madera = Mat.Acento; var cano = Mat.Metal; var cinta = f.Texto("cinta") == "negra" ? Mat.Negro : Mat.Tela; var ferro = Mat.MetalOscuro;
            float largo = f.Num("largo", 0.45f), y = 0.10f, z0 = -0.09f;

            // cuerpo de madera tosco bajo el cano
            float zm = Mathf.Min(0.24f, largo * 0.7f);
            c.Perfil(madera, new[] { V(z0, 0.045f), V(z0, 0.092f), V(zm, 0.095f), V(zm + 0.02f, 0.078f), V(zm * 0.55f, 0.055f), V(0.05f, 0.042f) }, 0.046f, 0f, 0.86f);
            c.Cable(ferro, 0.005f, 6, new Vector3(0f, 0.045f, 0.055f), new Vector3(0f, 0.008f, 0.040f), new Vector3(0f, 0.012f, -0.010f));
            c.Barra(Mat.Laton, new Vector3(0f, 0.045f, 0.022f), new Vector3(0f, 0.022f, 0.012f), 0.005f, 6);
            // martillo casero
            c.Barra(ferro, new Vector3(0f, y, z0 + 0.03f), new Vector3(0f, y + 0.055f, z0 - 0.015f), 0.009f, 6);
            c.Esfera(ferro, new Vector3(0f, y + 0.058f, z0 - 0.018f), 0.014f, 8, 4);

            string tipo = f.Texto("cano", "simple");
            float zf = largo, rr = 0.020f;
            float zc = (z0 + 0.02f + largo) * 0.5f, lc = largo - z0 - 0.02f;
            if (tipo == "doble_h") c.Simetrico(s => c.Tubo(cano, new Vector3(s * 0.022f, y + 0.008f, zc), 0.021f, 0.013f, lc, Eje.Z, 10));
            else if (tipo == "doble_v")
            {
                c.Tubo(cano, new Vector3(0f, y + 0.006f, zc), 0.022f, 0.013f, lc, Eje.Z, 10);
                c.Tubo(Mat.MaderaOscura, new Vector3(0f, y + 0.066f, zc - 0.03f), 0.022f, 0.013f, lc - 0.06f, Eje.Z, 10);
                c.Repetir(2, i => c.Caja(ferro, new Vector3(0f, y + 0.036f, i == 0 ? 0.02f : largo - 0.10f), new Vector3(0.030f, 0.040f, 0.026f), 0.005f));
            }
            else if (tipo == "racimo")
            {
                var g = c.NuevoGrupo("Racimo", new Vector3(0f, y + 0.02f, 0.1f));
                c.En(g, () =>
                {
                    for (int i = 0; i < 6; i++)
                    {
                        var d = Quaternion.Euler(0f, 0f, i * 60f) * Vector3.up * 0.038f;
                        c.Tubo(cano, new Vector3(0f, y + 0.022f, (largo + 0.02f) * 0.5f) + d, 0.018f, 0.011f, largo - 0.02f + (i % 2) * 0.02f, Eje.Z, 8);
                    }
                    c.Cilindro(cinta, new Vector3(0f, y + 0.022f, 0.06f), 0.062f, 0.04f, Eje.Z, 10);
                    c.Cilindro(cinta, new Vector3(0f, y + 0.022f, largo - 0.07f), 0.062f, 0.03f, Eje.Z, 10);
                });
                rr = 0.058f;
            }
            else if (tipo == "embudo")
            {
                c.Tubo(cano, new Vector3(0f, y + 0.008f, zc), 0.028f, 0.018f, lc, Eje.Z, 10);
                c.Revolucion(Mat.Laton, new Vector3(0f, y + 0.008f, largo - 0.02f), Eje.Z, 12, new Vector2(0.028f, 0f), new Vector2(0.085f, 0.13f), new Vector2(0.070f, 0.13f), new Vector2(0.018f, 0.01f), new Vector2(0.028f, 0f));
                zf = largo + 0.11f;
            }
            else if (tipo == "grueso")
            {
                c.Tubo(cano, new Vector3(0f, y + 0.035f, zc - 0.02f), 0.058f, 0.046f, lc + 0.04f, Eje.Z, 14);
                c.Anillo(Mat.MaderaOscura, new Vector3(0f, y + 0.035f, largo - 0.01f), 0.060f, 0.022f, Eje.Z, 14, 5);
                c.Anillo(Mat.MaderaOscura, new Vector3(0f, y + 0.035f, z0 + 0.0f), 0.060f, 0.022f, Eje.Z, 14, 5);
                rr = 0.058f;
            }
            else
            {
                c.Tubo(cano, new Vector3(0f, y + 0.008f, zc), 0.022f, 0.013f, lc, Eje.Z, 10);
                c.Cilindro(Mat.MaderaOscura, new Vector3(0f, y + 0.008f, largo - 0.02f), 0.030f, 0.045f, Eje.Z, 6);
            }
            float yb = tipo == "grueso" ? y + 0.035f : tipo == "racimo" ? y + 0.022f : y + 0.008f;
            c.Boca(new Vector3(0f, yb, zf));
            // vueltas de cinta sujetando cano y madera
            if (tipo != "racimo")
                c.Repetir(f.Entero("vueltas", 2), i =>
                {
                    float z = Mathf.Lerp(0.06f, zm - 0.02f, f.Entero("vueltas", 2) <= 1 ? 0.5f : i / (float)(f.Entero("vueltas", 2) - 1));
                    float w = tipo == "doble_h" ? 0.094f : tipo == "grueso" ? 0.122f : 0.064f;
                    float top = tipo == "grueso" ? y + 0.098f : y + 0.037f;
                    c.Caja(cinta, new Vector3(0f, (top + 0.062f) * 0.5f, z), new Vector3(w, top - 0.062f, 0.028f), 0.012f, new Vector3(0f, 0f, c.Rango(-5f, 5f)));
                });

            string culata = f.Texto("culata", "pistola");
            if (culata == "pistola")
            {
                c.Perfil(madera, new[] { V(-0.050f, 0.055f), V(0.000f, 0.050f), V(-0.040f, -0.070f), V(-0.095f, -0.055f) }, 0.038f, 0f, 0.8f);
                c.Caja(cinta, new Vector3(0f, -0.015f, -0.045f), new Vector3(0.046f, 0.050f, 0.058f), 0.012f, new Vector3(22f, 0f, 0f));
            }
            else
            {
                c.Perfil(Mat.MaderaOscura, new[] { V(-0.045f, 0.055f), V(0.000f, 0.050f), V(-0.025f, -0.045f), V(-0.070f, -0.038f) }, 0.034f, 0f, 0.82f);
                if (culata == "tabla")
                    c.Perfil(madera, new[] { V(z0 + 0.02f, 0.095f), V(z0 - 0.27f, 0.075f), V(z0 - 0.28f, -0.05f), V(z0 - 0.20f, -0.05f), V(z0 - 0.11f, 0.040f), V(z0 + 0.02f, 0.048f) }, 0.038f, 0f, 0.9f);
                else if (culata == "tubo")
                {
                    c.Cable(cano, 0.015f, 8, new Vector3(0f, 0.075f, z0 + 0.01f), new Vector3(0f, 0.075f, z0 - 0.26f), new Vector3(0f, -0.050f, z0 - 0.26f), new Vector3(0f, 0.048f, z0 + 0.01f));
                    c.Caja(cinta, new Vector3(0f, 0.012f, z0 - 0.26f), new Vector3(0.040f, 0.09f, 0.040f), 0.012f);
                }
                else if (culata == "muleta")
                {
                    c.Barra(madera, new Vector3(0f, 0.090f, z0 + 0.01f), new Vector3(0f, 0.050f, z0 - 0.29f), 0.016f, 8);
                    c.Barra(madera, new Vector3(0f, 0.050f, z0 + 0.01f), new Vector3(0f, -0.070f, z0 - 0.29f), 0.016f, 8);
                    c.Barra(madera, new Vector3(0f, 0.070f, z0 - 0.13f), new Vector3(0f, -0.003f, z0 - 0.13f), 0.012f, 6);
                    c.Caja(cinta, new Vector3(0f, -0.010f, z0 - 0.305f), new Vector3(0.052f, 0.17f, 0.036f), 0.014f);
                }
                else // horqueta: rama en Y
                {
                    c.Barra(madera, new Vector3(0f, 0.070f, z0 + 0.01f), new Vector3(0f, 0.045f, z0 - 0.15f), 0.028f, 7);
                    c.Barra(madera, new Vector3(0f, 0.045f, z0 - 0.14f), new Vector3(0f, 0.125f, z0 - 0.30f), 0.020f, 7);
                    c.Barra(madera, new Vector3(0f, 0.045f, z0 - 0.14f), new Vector3(0f, -0.085f, z0 - 0.29f), 0.022f, 7);
                    c.Cable(cinta, 0.008f, 5, new Vector3(0f, 0.125f, z0 - 0.30f), new Vector3(0f, 0.015f, z0 - 0.325f), new Vector3(0f, -0.085f, z0 - 0.29f));
                }
            }

            string carg = f.Texto("cargador", "no");
            if (carg == "lata")
            {
                var p = new Vector3(0f, -0.010f, 0.115f);
                c.Cilindro(Mat.Rojo, p, 0.045f, 0.12f, Eje.Y, 12);
                c.Repetir(3, i => c.Anillo(cano, p + new Vector3(0f, -0.055f + i * 0.055f, 0f), 0.046f, 0.008f, Eje.Y, 12, 4));
            }
            else if (carg == "lateral")
            {
                c.Caja(ferro, new Vector3(-0.105f, y, 0.085f), new Vector3(0.17f, 0.035f, 0.060f), 0.006f);
                c.Caja(cinta, new Vector3(-0.10f, y, 0.085f), new Vector3(0.035f, 0.045f, 0.070f), 0.008f);
                c.Caja(Mat.Laton, new Vector3(-0.195f, y, 0.085f), new Vector3(0.014f, 0.040f, 0.066f), 0.004f);
            }
            else if (carg == "tolva")
            {
                float yt = tipo == "grueso" ? y + 0.085f : tipo == "doble_v" ? y + 0.078f : y + 0.025f;
                c.Cilindro(cano, new Vector3(0f, yt, 0.055f), 0.022f, 0.050f, Eje.Y, 8);
                c.Cono(Mat.Oliva, new Vector3(0f, yt + 0.065f, 0.055f), 0.018f, 0.070f, 0.11f, Eje.Y, 8);
                c.Cilindro(Mat.Oliva, new Vector3(0f, yt + 0.140f, 0.055f), 0.070f, 0.040f, Eje.Y, 8);
                c.Cilindro(Mat.Laton, new Vector3(0f, yt + 0.165f, 0.055f), 0.020f, 0.016f, Eje.Y, 8);
            }
            else if (carg == "disco")
            {
                var p = new Vector3(0f, -0.030f, 0.125f);
                c.Cilindro(Mat.MaderaOscura, p, 0.080f, 0.055f, Eje.X, 10);
                c.Cilindro(ferro, p, 0.030f, 0.070f, Eje.X, 8);
                c.Caja(ferro, new Vector3(0f, 0.045f, 0.125f), new Vector3(0.034f, 0.035f, 0.045f), 0.005f);
            }

            float ytop = yb + rr;
            string mira = f.Texto("mira", "no");
            if (mira == "clavos")
            {
                c.Barra(Mat.Laton, new Vector3(0f, ytop - 0.01f, largo - 0.05f), new Vector3(0f, ytop + 0.05f, largo - 0.05f), 0.007f, 6);
                c.Simetrico(s => c.Barra(Mat.Laton, new Vector3(0f, ytop - 0.01f, 0.01f), new Vector3(s * 0.022f, ytop + 0.05f, 0.01f), 0.007f, 6));
            }
            else if (mira == "catalejo")
            {
                float ym = (tipo == "doble_v" ? y + 0.088f : ytop) + 0.052f;
                c.Tubo(Mat.Laton, new Vector3(0f, ym, 0.01f), 0.022f, 0.017f, 0.13f, Eje.Z, 10);
                c.Tubo(Mat.Laton, new Vector3(0f, ym, 0.115f), 0.033f, 0.026f, 0.09f, Eje.Z, 10);
                c.Simetrico(s => c.Caja(cinta, new Vector3(0f, ym - 0.038f, 0.02f + s * 0.035f), new Vector3(0.030f, 0.045f, 0.018f), 0.004f));
            }

            string apoyo = f.Texto("apoyo", "no");
            if (apoyo == "palos")
            {
                float z = largo * 0.62f;
                c.Caja(cinta, new Vector3(0f, yb - rr, z), new Vector3(0.055f, 0.040f, 0.045f), 0.012f);
                c.Simetrico(s => c.Barra(Mat.MaderaOscura, new Vector3(s * 0.010f, yb - rr, z), new Vector3(s * 0.14f, -0.12f, z + 0.04f), 0.012f, 6));
            }
            else if (apoyo == "manija")
            {
                float z = Mathf.Min(zm - 0.015f, 0.20f);
                c.Barra(cano, new Vector3(0f, 0.075f, z), new Vector3(0f, -0.050f, z + 0.01f), 0.017f, 8);
                c.Cilindro(cinta, new Vector3(0f, -0.025f, z + 0.008f), 0.023f, 0.060f, Eje.Y, 8);
            }
            if (f.Si("bayoneta"))
            {
                float yh = yb - rr - 0.012f;
                c.Perfil(Mat.Acero, new[] { V(largo - 0.10f, yh + 0.030f), V(largo + 0.17f, yh + 0.012f), V(largo + 0.23f, yh - 0.012f), V(largo - 0.02f, yh - 0.038f), V(largo - 0.10f, yh - 0.012f) }, 0.010f);
                c.Caja(cinta, new Vector3(0f, yh + 0.012f, largo - 0.07f), new Vector3(0.050f, 0.050f, 0.040f), 0.012f);
            }
            if (f.Si("garrafa"))
            {
                var p = new Vector3(0f, -0.045f, zm - 0.04f);
                c.Cilindro(Mat.Naranja, p, 0.052f, 0.13f, Eje.Z, 10);
                c.Cilindro(Mat.Laton, p + new Vector3(0f, 0f, 0.072f), 0.018f, 0.022f, Eje.Z, 8);
                c.Cable(ferro, 0.008f, 6, p + new Vector3(0f, 0f, -0.07f), p + new Vector3(0.05f, 0.02f, -0.11f), new Vector3(0.028f, y, z0 + 0.03f));
                c.Barra(ferro, p, new Vector3(0f, 0.07f, p.z), 0.011f, 6);
            }
        }

        static Vector2 V(float z, float y) => new Vector2(z, y);
    }
}
