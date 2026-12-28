using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Armas de pulso (ficcion), rechonchas y con emisor ancho. E: cuerpo(pistola|carabina|bullpup|pesado), boca(campana|doble|horquilla|puas|disco|racimo),
    // celda(inferior|tambor|lateral|dorsal|trasera), culata(no|esqueleto|solida), mira(no|holo|tubo), anillos(0-3), aletas, asidero.
    [FamiliaMil("energia_pulso", "ligeras")]
    public sealed class Familia_EnergiaPulso : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro; var luz = f.Texto("luz") == "verde" ? Mat.LuzVerde : f.Texto("luz") == "ambar" ? Mat.LuzAmbar : Mat.LuzCian;
            string tipo = f.Texto("cuerpo", "carabina");
            float y = 0.10f, z0 = -0.08f, z1 = 0.26f, alto = 0.085f, ancho = 0.062f;
            if (tipo == "pistola") { z0 = -0.07f; z1 = 0.13f; alto = 0.070f; ancho = 0.052f; }
            else if (tipo == "bullpup") { z0 = -0.30f; z1 = 0.22f; alto = 0.095f; }
            else if (tipo == "pesado") { z0 = -0.12f; z1 = 0.30f; alto = 0.150f; ancho = 0.12f; }
            float arr = y + alto * 0.5f, aba = y - alto * 0.5f;

            // receptor anguloso
            c.Perfil(cuerpo, new[] { V(z0, aba + 0.015f), V(z0, arr - 0.015f), V(z0 + 0.04f, arr), V(z1 - 0.07f, arr), V(z1, arr - 0.03f), V(z1, aba + 0.02f), V(z1 - 0.05f, aba) , V(z0 + 0.03f, aba) }, ancho, 0f, 0.86f);
            c.Simetrico(s => c.Caja(luz, new Vector3(s * ancho * 0.49f, y + 0.008f, (z0 + z1) * 0.5f), new Vector3(0.008f, 0.012f, (z1 - z0) * 0.55f)));
            // empunadura y guardamonte
            c.Perfil(Mat.Negro, new[] { V(-0.045f, aba + 0.01f), V(0.002f, aba + 0.01f), V(-0.022f, -0.045f), V(-0.070f, -0.038f) }, 0.034f, 0f, 0.82f);
            c.Cable(osc, 0.005f, 6, new Vector3(0f, aba, 0.045f), new Vector3(0f, 0.012f, 0.035f), new Vector3(0f, 0.012f, -0.008f));

            // boca
            string boca = f.Texto("boca", "campana");
            float zf = z1;
            if (boca == "campana")
            {
                c.Cilindro(osc, new Vector3(0f, y, z1 + 0.035f), 0.026f, 0.08f, Eje.Z, 10);
                c.Revolucion(Mat.Acero, new Vector3(0f, y, z1 + 0.07f), Eje.Z, 14, new Vector2(0.028f, 0f), new Vector2(0.075f, 0.11f), new Vector2(0.060f, 0.11f), new Vector2(0.020f, 0.02f), new Vector2(0.028f, 0f));
                c.Esfera(luz, new Vector3(0f, y, z1 + 0.11f), 0.026f, 8, 5);
                zf = z1 + 0.18f;
            }
            else if (boca == "doble")
            {
                c.Simetrico(s =>
                {
                    var p = new Vector3(0f, y + s * 0.030f, z1 + 0.09f);
                    c.Tubo(osc, p, 0.024f, 0.014f, 0.19f, Eje.Z, 10);
                    c.Tubo(luz, p + new Vector3(0f, 0f, 0.098f), 0.026f, 0.014f, 0.016f, Eje.Z, 10);
                });
                c.Caja(Mat.Acero, new Vector3(0f, y, z1 + 0.13f), new Vector3(0.055f, 0.11f, 0.025f), 0.008f);
                zf = z1 + 0.20f;
            }
            else if (boca == "horquilla")
            {
                c.Simetrico(s => c.Perfil(Mat.Acero, new[] { V(z1 - 0.02f, y + s * 0.015f), V(z1 - 0.02f, y + s * 0.065f), V(z1 + 0.10f, y + s * 0.075f), V(z1 + 0.24f, y + s * 0.038f), V(z1 + 0.22f, y + s * 0.020f), V(z1 + 0.09f, y + s * 0.040f) }, 0.038f, 0f, 0.85f));
                c.Esfera(luz, new Vector3(0f, y, z1 + 0.14f), 0.026f, 10, 6);
                c.Cilindro(osc, new Vector3(0f, y, z1 + 0.04f), 0.016f, 0.08f, Eje.Z, 8);
                zf = z1 + 0.25f;
            }
            else if (boca == "puas")
            {
                c.Cilindro(osc, new Vector3(0f, y, z1 + 0.02f), 0.050f, 0.05f, Eje.Z, 12);
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, 0f, i * 120f) * Vector3.up;
                    var a = new Vector3(0f, y, z1 + 0.04f) + d * 0.040f;
                    var b = a + d * 0.055f + Vector3.forward * 0.07f;
                    var e = new Vector3(0f, y, z1 + 0.22f) + d * 0.030f;
                    c.Cable(Mat.Acero, 0.011f, 6, a, b, e);
                    c.Esfera(luz, e, 0.015f, 6, 4);
                }
                c.Esfera(luz, new Vector3(0f, y, z1 + 0.07f), 0.028f, 8, 5);
                zf = z1 + 0.23f;
            }
            else if (boca == "disco")
            {
                c.Cilindro(osc, new Vector3(0f, y, z1 + 0.05f), 0.022f, 0.11f, Eje.Z, 8);
                c.Cilindro(Mat.Acero, new Vector3(0f, y, z1 + 0.11f), 0.095f, 0.028f, Eje.Z, 16);
                c.Anillo(luz, new Vector3(0f, y, z1 + 0.13f), 0.062f, 0.016f, Eje.Z, 16, 5);
                c.Anillo(luz, new Vector3(0f, y, z1 + 0.13f), 0.028f, 0.014f, Eje.Z, 12, 5);
                zf = z1 + 0.14f;
            }
            else // racimo
            {
                var giro = c.NuevoGrupo("Racimo", new Vector3(0f, y, z1 + 0.08f), Mov.Giro, Vector3.forward, 2f);
                c.En(giro, () =>
                {
                    for (int i = 0; i < 5; i++)
                    {
                        var d = Quaternion.Euler(0f, 0f, i * 72f) * Vector3.up * 0.040f;
                        c.Tubo(osc, new Vector3(0f, y, z1 + 0.11f) + d, 0.017f, 0.009f, 0.22f, Eje.Z, 8);
                        c.Cilindro(luz, new Vector3(0f, y, z1 + 0.222f) + d, 0.012f, 0.008f, Eje.Z, 8);
                    }
                    c.Cilindro(Mat.Acero, new Vector3(0f, y, z1 + 0.17f), 0.060f, 0.025f, Eje.Z, 12);
                });
                c.Cilindro(Mat.Acero, new Vector3(0f, y, z1 + 0.015f), 0.064f, 0.035f, Eje.Z, 12);
                zf = z1 + 0.23f;
            }
            c.Boca(new Vector3(0f, y, zf));

            int anillos = f.Entero("anillos", 0);
            c.Repetir(anillos, i => c.Anillo(luz, new Vector3(0f, y, z1 + 0.012f + i * 0.036f), boca == "doble" ? 0.068f : 0.048f - i * 0.004f, 0.012f, Eje.Z, 14, 5));

            // celda de energia
            string celda = f.Texto("celda", "inferior");
            if (celda == "inferior")
            {
                c.Perfil(osc, new[] { V(0.060f, aba + 0.01f), V(0.130f, aba + 0.01f), V(0.118f, aba - 0.115f), V(0.045f, aba - 0.105f) }, 0.038f, 0f, 0.82f);
                c.Simetrico(s => c.Caja(luz, new Vector3(s * 0.019f, aba - 0.055f, 0.088f), new Vector3(0.006f, 0.075f, 0.018f), 0f, new Vector3(5f, 0f, 0f)));
            }
            else if (celda == "tambor")
            {
                var p = new Vector3(0f, aba - 0.040f, 0.10f);
                c.Cilindro(osc, p, 0.070f, 0.075f, Eje.X, 14);
                c.Cilindro(Mat.Acero, p, 0.040f, 0.09f, Eje.X, 12);
                c.Cilindro(luz, p, 0.020f, 0.098f, Eje.X, 10);
            }
            else if (celda == "lateral")
            {
                var p = new Vector3(-ancho * 0.5f - 0.075f, y, 0.06f);
                c.Cilindro(osc, p + new Vector3(0.052f, 0f, 0f), 0.022f, 0.075f, Eje.X, 8);
                c.Cilindro(Mat.Vidrio, p, 0.042f, 0.13f, Eje.Z, 12);
                c.Cilindro(luz, p, 0.028f, 0.142f, Eje.Z, 10);
                c.Simetrico(s => c.Cilindro(osc, p + new Vector3(0f, 0f, s * 0.078f), 0.046f, 0.022f, Eje.Z, 12));
            }
            else if (celda == "dorsal")
            {
                float yc = arr + 0.052f, zc = z0 + (z1 - z0) * 0.55f;
                c.Cilindro(luz, new Vector3(0f, yc, zc), 0.038f, 0.17f, Eje.Z, 12);
                c.Repetir(3, i => c.Cilindro(osc, new Vector3(0f, yc, zc - 0.085f + i * 0.085f), 0.046f, 0.022f, Eje.Z, 12));
                c.Simetrico(s => c.Caja(osc, new Vector3(0f, arr + 0.008f, zc + s * 0.085f), new Vector3(0.03f, 0.032f, 0.018f)));
            }
            else // trasera
            {
                var p = new Vector3(0f, y + 0.005f, z0 - 0.045f);
                c.Cilindro(osc, p, alto * 0.62f, 0.11f, Eje.Z, 12);
                c.Anillo(luz, p, alto * 0.62f, 0.018f, Eje.Z, 14, 5);
                c.Cable(Mat.Negro, 0.009f, 6, p + new Vector3(0f, alto * 0.55f, -0.02f), new Vector3(0f, arr + 0.055f, z0 - 0.02f), new Vector3(0f, arr + 0.045f, z0 + 0.08f), new Vector3(0f, arr - 0.01f, z0 + 0.12f));
            }

            string culata = f.Texto("culata", "no");
            float zc0 = celda == "trasera" ? z0 - 0.09f : z0;
            if (culata == "esqueleto")
            {
                c.Barra(osc, new Vector3(0f, y + 0.02f, zc0 + 0.01f), new Vector3(0f, y + 0.02f, zc0 - 0.24f), 0.012f, 8);
                c.Barra(osc, new Vector3(0f, aba + 0.02f, zc0 + 0.01f), new Vector3(0f, y - 0.075f, zc0 - 0.24f), 0.012f, 8);
                c.Caja(Mat.Negro, new Vector3(0f, y - 0.025f, zc0 - 0.245f), new Vector3(0.038f, 0.145f, 0.028f), 0.008f);
            }
            else if (culata == "solida")
                c.Perfil(cuerpo, new[] { V(zc0 + 0.01f, y + 0.035f), V(zc0 - 0.24f, y + 0.025f), V(zc0 - 0.26f, y - 0.105f), V(zc0 - 0.19f, y - 0.105f), V(zc0 - 0.08f, aba), V(zc0 + 0.01f, aba + 0.01f) }, ancho * 0.75f, 0f, 0.8f);

            string mira = f.Texto("mira", "no");
            float ym = celda == "dorsal" ? arr + 0.095f : arr;
            float zm = 0.0f;
            if (mira == "holo")
            {
                c.Caja(Mat.Negro, new Vector3(0f, ym + 0.008f, zm), new Vector3(0.036f, 0.018f, 0.070f), 0.004f);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.020f, ym + 0.040f, zm + 0.02f), new Vector3(0.006f, 0.055f, 0.014f)));
                c.Caja(Mat.Negro, new Vector3(0f, ym + 0.068f, zm + 0.02f), new Vector3(0.046f, 0.006f, 0.014f));
                c.Caja(luz, new Vector3(0f, ym + 0.040f, zm + 0.02f), new Vector3(0.030f, 0.030f, 0.003f));
                if (celda == "dorsal") c.Barra(Mat.Negro, new Vector3(0f, arr, zm), new Vector3(0f, ym, zm), 0.012f, 6);
            }
            else if (mira == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(0f, ym + 0.042f, zm), 0.026f, 0.020f, 0.17f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(0f, ym + 0.012f, zm + s * 0.05f), new Vector3(0.018f, 0.030f, 0.016f)));
                c.Cilindro(luz, new Vector3(0f, ym + 0.042f, zm + 0.07f), 0.021f, 0.006f, Eje.Z, 10);
            }
            if (f.Si("aletas"))
                c.Repetir(4, i => c.Caja(Mat.Acero, new Vector3(0f, y, z1 - 0.115f + i * 0.028f), new Vector3(ancho + 0.045f, alto * 0.72f, 0.009f), 0.002f));
            if (f.Si("asidero"))
            {
                c.Barra(Mat.Negro, new Vector3(0f, aba + 0.01f, z1 - 0.04f), new Vector3(0f, aba - 0.085f, z1 - 0.015f), 0.020f, 8);
                c.Cilindro(luz, new Vector3(0f, aba - 0.09f, z1 - 0.014f), 0.022f, 0.012f, Eje.Y, 8);
            }
        }

        static Vector2 V(float z, float y) => new Vector2(z, y);
    }
}
