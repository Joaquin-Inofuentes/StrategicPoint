using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Armas de rayo o riel (ficcion), largas y finas. E: emisor(rieles|bobinas|triple|solenoide|lente|aguja), bobinas(n),
    // fuente(capacitores|bateria|tanques|tambor|anillo|celda), culata(no|esqueleto|solida|hueca), mira(no|larga|pantalla), apoyo(no|bipode|mango).
    [FamiliaMil("energia_rayo", "ligeras")]
    public sealed class Familia_EnergiaRayo : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro; var metal = Mat.Acero;
            var luz = f.Texto("luz") == "ambar" ? Mat.LuzAmbar : f.Texto("luz") == "roja" ? Mat.LuzRoja : Mat.LuzCian;
            float largo = f.Num("largo", 0.62f), y = 0.10f, z0 = -0.10f, z1 = 0.20f;
            float aba = y - 0.042f, arr = y + 0.042f;

            c.Perfil(cuerpo, new[] { V(z0, aba + 0.01f), V(z0, arr - 0.01f), V(z0 + 0.05f, arr), V(z1 - 0.04f, arr), V(z1, arr - 0.02f), V(z1, aba + 0.015f), V(z1 - 0.06f, aba), V(z0 + 0.02f, aba) }, 0.064f, 0f, 0.84f);
            c.Perfil(Mat.Negro, new[] { V(-0.050f, aba + 0.01f), V(-0.002f, aba + 0.01f), V(-0.026f, -0.048f), V(-0.074f, -0.040f) }, 0.032f, 0f, 0.82f);
            c.Cable(osc, 0.005f, 6, new Vector3(0f, aba, 0.040f), new Vector3(0f, 0.012f, 0.030f), new Vector3(0f, 0.012f, -0.012f));
            c.Simetrico(s => c.Caja(luz, new Vector3(s * 0.031f, y, 0.06f), new Vector3(0.008f, 0.020f, 0.09f)));

            string emisor = f.Texto("emisor", "rieles");
            int n = f.Entero("bobinas", 4);
            float zf = z1 + largo;
            float Zn(int i) => z1 + 0.05f + (largo - 0.11f) * (n <= 1 ? 0.5f : i / (float)(n - 1));
            if (emisor == "rieles")
            {
                c.Simetrico(s => c.Perfil(metal, new[] { V(z1 - 0.02f, y + s * 0.018f), V(z1 - 0.02f, y + s * 0.052f), V(zf - 0.08f, y + s * 0.046f), V(zf, y + s * 0.030f), V(zf, y + s * 0.018f) }, 0.030f, 0f, 0.85f));
                c.Repetir(n, i => c.Caja(osc, new Vector3(0f, y, Zn(i)), new Vector3(0.048f, 0.122f, 0.030f), 0.008f));
                c.Barra(luz, new Vector3(0f, y, z1), new Vector3(0f, y, zf - 0.04f), 0.007f, 6);
            }
            else if (emisor == "bobinas")
            {
                c.Cilindro(osc, new Vector3(0f, y, z1 + largo * 0.5f), 0.018f, largo, Eje.Z, 10);
                c.Repetir(n, i =>
                {
                    c.Cilindro(metal, new Vector3(0f, y, Zn(i)), 0.050f, 0.042f, Eje.Z, 12);
                    c.Anillo(luz, new Vector3(0f, y, Zn(i)), 0.051f, 0.011f, Eje.Z, 12, 4);
                });
                c.Tubo(metal, new Vector3(0f, y, zf), 0.030f, 0.012f, 0.04f, Eje.Z, 10);
            }
            else if (emisor == "triple")
            {
                for (int k = 0; k < 3; k++)
                {
                    var d = Quaternion.Euler(0f, 0f, k * 120f) * Vector3.up;
                    c.Barra(metal, new Vector3(0f, y, z1 - 0.01f) + d * 0.048f, new Vector3(0f, y, zf - 0.07f) + d * 0.048f, 0.012f, 6);
                    c.Barra(metal, new Vector3(0f, y, zf - 0.07f) + d * 0.048f, new Vector3(0f, y, zf) + d * 0.022f, 0.012f, 6);
                }
                c.Repetir(n, i => c.Anillo(osc, new Vector3(0f, y, Zn(i)), 0.054f, 0.020f, Eje.Z, 14, 5));
                c.Barra(luz, new Vector3(0f, y, z1), new Vector3(0f, y, zf - 0.08f), 0.013f, 8);
            }
            else if (emisor == "solenoide")
            {
                c.Cilindro(osc, new Vector3(0f, y, z1 + largo * 0.5f), 0.022f, largo, Eje.Z, 8);
                int vueltas = 9 + n;
                var pts = new Vector3[vueltas * 6 + 1];
                for (int i = 0; i < pts.Length; i++)
                {
                    float g = i * Mathf.PI / 3f, t = i / (float)(pts.Length - 1);
                    pts[i] = new Vector3(Mathf.Cos(g) * 0.043f, y + Mathf.Sin(g) * 0.043f, z1 + 0.02f + (largo - 0.08f) * t);
                }
                for (int i = 0; i + 1 < pts.Length; i++) c.Barra(Mat.Laton, pts[i], pts[i + 1], 0.0085f, 5);
                c.Cilindro(metal, new Vector3(0f, y, zf - 0.035f), 0.056f, 0.035f, Eje.Z, 12);
                c.Cilindro(luz, new Vector3(0f, y, zf), 0.016f, 0.05f, Eje.Z, 8);
            }
            else if (emisor == "lente")
            {
                c.Revolucion(cuerpo, new Vector3(0f, y, z1 - 0.005f), Eje.Z, 14, new Vector2(0.040f, 0f), new Vector2(0.040f, largo * 0.55f), new Vector2(0.074f, largo * 0.80f), new Vector2(0.074f, largo), new Vector2(0.050f, largo));
                c.Cilindro(luz, new Vector3(0f, y, zf - 0.004f), 0.048f, 0.014f, Eje.Z, 14);
                c.Repetir(n, i => c.Anillo(metal, new Vector3(0f, y, z1 + 0.04f + i * largo * 0.45f / n), 0.044f, 0.018f, Eje.Z, 14, 5));
                c.Simetrico(s => c.Cable(Mat.Negro, 0.009f, 6, new Vector3(s * 0.030f, y, z1 - 0.04f), new Vector3(s * 0.080f, y, z1 + largo * 0.3f), new Vector3(s * 0.062f, y, z1 + largo * 0.80f)));
            }
            else // aguja
            {
                c.Cono(metal, new Vector3(0f, y, z1 + largo * 0.5f), 0.026f, 0.007f, largo, Eje.Z, 8);
                c.Repetir(n, i =>
                {
                    float r = 0.082f - 0.048f * i / Mathf.Max(1, n - 1);
                    c.Cilindro(osc, new Vector3(0f, y, Zn(i)), r, 0.012f, Eje.Z, 14);
                    c.Anillo(luz, new Vector3(0f, y, Zn(i)), r, 0.008f, Eje.Z, 14, 4);
                });
                c.Esfera(luz, new Vector3(0f, y, zf), 0.022f, 8, 5);
            }
            c.Boca(new Vector3(0f, y, zf + 0.02f));

            string fuente = f.Texto("fuente", "bateria");
            if (fuente == "capacitores")
                c.Repetir(3, i =>
                {
                    float z = z0 + 0.075f + i * 0.072f;
                    c.Cilindro(osc, new Vector3(0f, arr + 0.035f, z), 0.028f, 0.08f, Eje.Y, 10);
                    c.Cilindro(luz, new Vector3(0f, arr + 0.080f, z), 0.016f, 0.016f, Eje.Y, 8);
                });
            else if (fuente == "bateria")
            {
                c.Caja(osc, new Vector3(0f, aba - 0.055f, 0.105f), new Vector3(0.050f, 0.13f, 0.085f), 0.012f);
                c.Caja(luz, new Vector3(0f, aba - 0.065f, 0.105f), new Vector3(0.056f, 0.07f, 0.022f));
            }
            else if (fuente == "tanques")
                c.Simetrico(s =>
                {
                    var p = new Vector3(s * 0.070f, aba - 0.005f, 0.09f);
                    c.Cilindro(Mat.Acero, p, 0.036f, 0.19f, Eje.Z, 10);
                    c.Cono(osc, p + new Vector3(0f, 0f, 0.112f), 0.036f, 0.012f, 0.036f, Eje.Z, 10);
                    c.Anillo(luz, p, 0.037f, 0.012f, Eje.Z, 12, 4);
                    c.Barra(osc, p, new Vector3(0f, aba + 0.02f, 0.09f), 0.012f, 6);
                });
            else if (fuente == "tambor")
            {
                var p = new Vector3(0f, aba - 0.055f, 0.11f);
                c.Cilindro(osc, p, 0.078f, 0.060f, Eje.X, 14);
                c.Anillo(luz, p, 0.050f, 0.014f, Eje.X, 14, 4);
                c.Cilindro(metal, p, 0.028f, 0.08f, Eje.X, 10);
            }
            else if (fuente == "anillo")
            {
                var p = new Vector3(0f, arr + 0.075f, -0.01f);
                var giro = c.NuevoGrupo("Acumulador", p, Mov.Giro, Vector3.right, 1.5f);
                c.En(giro, () =>
                {
                    c.Anillo(osc, p, 0.066f, 0.030f, Eje.X, 16, 6);
                    c.Anillo(luz, p, 0.040f, 0.012f, Eje.X, 14, 4);
                    c.Repetir(3, i => { var d = Quaternion.Euler(i * 60f, 0f, 0f) * Vector3.up * 0.062f; c.Barra(metal, p - d, p + d, 0.006f, 5); });
                });
                c.Simetrico(s => c.Barra(osc, new Vector3(s * 0.026f, arr - 0.01f, p.z), new Vector3(s * 0.020f, p.y, p.z), 0.009f, 6));
            }
            else // celda trasera superior
            {
                c.Cilindro(Mat.Acero, new Vector3(0f, arr + 0.040f, z0 + 0.06f), 0.040f, 0.20f, Eje.Z, 12);
                c.Cilindro(luz, new Vector3(0f, arr + 0.040f, z0 - 0.042f), 0.028f, 0.014f, Eje.Z, 10);
                c.Cable(Mat.Negro, 0.010f, 6, new Vector3(0f, arr + 0.060f, z0 + 0.15f), new Vector3(0f, arr + 0.085f, z1 - 0.05f), new Vector3(0f, y + 0.02f, z1 + 0.03f));
            }

            string culata = f.Texto("culata", "no");
            if (culata == "esqueleto")
            {
                c.Barra(osc, new Vector3(0f, y + 0.015f, z0 + 0.01f), new Vector3(0f, y + 0.015f, z0 - 0.27f), 0.012f, 8);
                c.Barra(osc, new Vector3(0f, aba + 0.02f, z0 + 0.01f), new Vector3(0f, y - 0.080f, z0 - 0.27f), 0.012f, 8);
                c.Caja(Mat.Negro, new Vector3(0f, y - 0.030f, z0 - 0.275f), new Vector3(0.036f, 0.145f, 0.028f), 0.008f);
            }
            else if (culata == "solida")
                c.Perfil(cuerpo, new[] { V(z0 + 0.01f, y + 0.030f), V(z0 - 0.27f, y + 0.015f), V(z0 - 0.29f, y - 0.11f), V(z0 - 0.21f, y - 0.11f), V(z0 - 0.09f, aba), V(z0 + 0.01f, aba + 0.01f) }, 0.050f, 0f, 0.8f);
            else if (culata == "hueca")
            {
                c.Perfil(cuerpo, new[] { V(z0 + 0.01f, arr - 0.01f), V(z0 - 0.26f, arr), V(z0 - 0.28f, y - 0.11f), V(z0 - 0.21f, y - 0.12f), V(z0 - 0.21f, y + 0.01f), V(z0 + 0.01f, y + 0.012f) }, 0.050f, 0f, 0.8f);
                c.Barra(cuerpo, new Vector3(0f, -0.030f, -0.060f), new Vector3(0f, y - 0.10f, z0 - 0.23f), 0.015f, 6);
            }

            string mira = f.Texto("mira", "no");
            float ym = fuente == "capacitores" ? arr + 0.11f : fuente == "celda" ? arr + 0.10f : arr + 0.015f;
            float zm = fuente == "anillo" ? 0.16f : 0.02f;
            if (mira == "larga")
            {
                c.Tubo(Mat.Negro, new Vector3(0f, ym + 0.035f, zm + 0.02f), 0.024f, 0.018f, 0.24f, Eje.Z, 12);
                c.Tubo(Mat.Negro, new Vector3(0f, ym + 0.035f, zm + 0.15f), 0.036f, 0.028f, 0.05f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(osc, new Vector3(0f, (ym + 0.02f + arr) * 0.5f, zm + 0.02f + s * 0.07f), new Vector3(0.016f, ym + 0.02f - arr + 0.01f, 0.018f)));
            }
            else if (mira == "pantalla")
            {
                c.Caja(Mat.Negro, new Vector3(-0.062f, ym + 0.040f, zm), new Vector3(0.085f, 0.070f, 0.022f), 0.006f);
                c.Caja(luz, new Vector3(-0.062f, ym + 0.040f, zm - 0.012f), new Vector3(0.068f, 0.052f, 0.004f));
                c.Barra(Mat.Negro, new Vector3(0f, arr - 0.01f, zm), new Vector3(-0.045f, ym + 0.02f, zm), 0.009f, 6);
            }
            string apoyo = f.Texto("apoyo", "no");
            if (apoyo == "bipode")
            {
                float z = z1 + largo * 0.45f;
                c.Caja(osc, new Vector3(0f, y - 0.040f, z), new Vector3(0.05f, 0.05f, 0.04f), 0.01f);
                c.Simetrico(s => c.Barra(metal, new Vector3(s * 0.015f, y - 0.05f, z), new Vector3(s * 0.13f, -0.09f, z + 0.05f), 0.010f, 6));
            }
            else if (apoyo == "mango")
            {
                c.Caja(osc, new Vector3(0f, aba - 0.008f, z1 + 0.02f), new Vector3(0.040f, 0.034f, 0.11f), 0.01f);
                c.Barra(Mat.Negro, new Vector3(0f, aba - 0.01f, z1 + 0.045f), new Vector3(0f, aba - 0.11f, z1 + 0.060f), 0.019f, 8);
            }
        }

        static Vector2 V(float z, float y) => new Vector2(z, y);
    }
}
