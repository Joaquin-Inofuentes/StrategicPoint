using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Ballestas. E: arco(recurvo|compuesto|doble|recto|invertido|vertical), culata(madera|esqueleto|pistola|chasis), tension(estribo|torno|palanca|libre),
    // carga(virote|repetidor|tambor|explosivo|arpon|triple), mira(ninguna|hierro|punto|tubo), carcaj, bipode.
    [FamiliaMil("ballestas", "ligeras")]
    public sealed class Familia_Ballestas : IFamiliaDePieza
    {
        const float Yr = 0.135f;   // cara superior del riel

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var cuerpo = Mat.Acento; var oscuro = Mat.MetalOscuro; var metal = Mat.Metal; var negro = Mat.Negro;
            string arco = f.Texto("arco", "recurvo"), culata = f.Texto("culata", "madera"), tension = f.Texto("tension", "estribo");
            string carga = f.Texto("carga", "virote"), mira = f.Texto("mira", "hierro");
            float zF = f.Num("frente", 0.40f);        // donde se sujeta el arco
            float env = f.Num("envergadura", 0.34f);  // media envergadura

            // riel
            c.Caja(oscuro, new Vector3(0f, Yr - 0.018f, (zF - 0.08f) * 0.5f + 0.02f), new Vector3(0.042f, 0.036f, zF + 0.10f), 0.008f);
            c.Caja(metal, new Vector3(0f, Yr, zF * 0.5f + 0.02f), new Vector3(0.016f, 0.008f, zF - 0.02f));
            // nuez (retiene la cuerda) y disparador
            c.Cilindro(metal, new Vector3(0f, Yr, 0.000f), 0.020f, 0.050f, Eje.X, 10);
            c.Cable(oscuro, 0.006f, 6, new Vector3(0f, 0.085f, 0.050f), new Vector3(0f, 0.040f, 0.040f), new Vector3(0f, 0.040f, -0.010f), new Vector3(0f, 0.060f, -0.030f));
            c.Barra(metal, new Vector3(0f, 0.085f, 0.012f), new Vector3(0f, 0.052f, 0.004f), 0.005f, 6);

            // culata
            if (culata == "madera")
                c.Perfil(cuerpo, new[] { new Vector2(-0.330f, 0.128f), new Vector2(-0.080f, 0.120f), new Vector2(0.000f, 0.118f), new Vector2(zF * 0.72f, 0.108f), new Vector2(zF * 0.72f, 0.075f), new Vector2(0.050f, 0.072f),
                    new Vector2(-0.030f, 0.065f), new Vector2(-0.080f, -0.010f), new Vector2(-0.135f, 0.000f), new Vector2(-0.140f, 0.045f), new Vector2(-0.340f, -0.035f) }, 0.052f, 0f, 0.78f);
            else if (culata == "esqueleto")
            {
                c.Caja(cuerpo, new Vector3(0f, 0.090f, 0.030f), new Vector3(0.050f, 0.045f, 0.230f), 0.010f);
                c.Perfil(oscuro, new[] { new Vector2(-0.070f, 0.075f), new Vector2(-0.015f, 0.075f), new Vector2(-0.050f, -0.045f), new Vector2(-0.100f, -0.035f) }, 0.040f, 0f, 0.82f);
                c.Cable(cuerpo, 0.017f, 8, new Vector3(0f, 0.100f, -0.070f), new Vector3(0f, 0.110f, -0.320f), new Vector3(0f, -0.010f, -0.320f), new Vector3(0f, 0.040f, -0.085f));
                c.Caja(negro, new Vector3(0f, 0.050f, -0.342f), new Vector3(0.050f, 0.175f, 0.026f), 0.008f);
            }
            else if (culata == "pistola")
            {
                c.Caja(cuerpo, new Vector3(0f, 0.092f, -0.005f), new Vector3(0.056f, 0.044f, 0.180f), 0.012f);
                c.Perfil(cuerpo, new[] { new Vector2(-0.080f, 0.080f), new Vector2(-0.020f, 0.080f), new Vector2(-0.060f, -0.060f), new Vector2(-0.115f, -0.050f) }, 0.044f, 0f, 0.82f);
                c.Anillo(metal, new Vector3(0f, 0.095f, -0.120f), 0.024f, 0.010f, Eje.X, 12, 5);
            }
            else   // chasis tactico
            {
                c.Caja(cuerpo, new Vector3(0f, 0.086f, zF * 0.35f), new Vector3(0.064f, 0.052f, zF * 0.72f), 0.012f);
                c.Repetir(3, i => c.Caja(negro, new Vector3(0f, 0.086f, zF * (0.24f + i * 0.14f)), new Vector3(0.068f, 0.020f, zF * 0.07f)));
                c.Perfil(oscuro, new[] { new Vector2(-0.070f, 0.075f), new Vector2(-0.015f, 0.075f), new Vector2(-0.050f, -0.050f), new Vector2(-0.100f, -0.040f) }, 0.042f, 0f, 0.82f);
                c.Barra(oscuro, new Vector3(0f, 0.100f, -0.080f), new Vector3(0f, 0.095f, -0.250f), 0.020f, 8);
                c.Perfil(cuerpo, new[] { new Vector2(-0.340f, 0.145f), new Vector2(-0.180f, 0.135f), new Vector2(-0.240f, 0.070f), new Vector2(-0.290f, -0.025f), new Vector2(-0.340f, -0.030f) }, 0.050f, 0f, 0.82f);
                c.Caja(negro, new Vector3(0f, 0.055f, -0.350f), new Vector3(0.056f, 0.185f, 0.022f), 0.006f);
            }

            // arco y cuerda
            float ya = Yr - 0.030f;
            var nuez = new Vector3(0f, Yr + 0.006f, 0f);
            void Pala(float s, float y, float z, float punta, float largo)
            {
                // tres tramos que se afinan, curvados hacia atras
                var a = new Vector3(s * 0.035f, y, z); var b = new Vector3(s * largo * 0.55f, y, z - 0.015f);
                var d = new Vector3(s * largo, y, z - punta);
                c.Barra(cuerpo, a, b, 0.022f, 8); c.Barra(cuerpo, b, d, 0.015f, 8); c.Esfera(cuerpo, b, 0.022f, 8, 4);
            }
            var cuerda = c.NuevoGrupo("Cuerda", nuez, Mov.Retroceso, Vector3.forward, 0.02f);
            void Cuerda(float s, Vector3 punta) => c.En(cuerda, () => c.Barra(Mat.Blanco, punta, nuez, 0.0055f, 5));
            c.Caja(oscuro, new Vector3(0f, ya + 0.004f, zF), new Vector3(0.095f, 0.060f, 0.060f), 0.012f);
            if (arco == "recurvo")
                c.Simetrico(s =>
                {
                    Pala(s, ya, zF, 0.110f, env);
                    c.Barra(cuerpo, new Vector3(s * env, ya, zF - 0.110f), new Vector3(s * (env + 0.055f), ya, zF - 0.070f), 0.012f, 6);
                    Cuerda(s, new Vector3(s * (env + 0.050f), ya, zF - 0.074f));
                });
            else if (arco == "compuesto")
                c.Simetrico(s =>
                {
                    float e = env * 0.80f;
                    c.Simetrico(t => c.Barra(cuerpo, new Vector3(s * 0.040f, ya + t * 0.022f, zF), new Vector3(s * e, ya + t * 0.016f, zF - 0.050f), 0.012f, 6));
                    var p = new Vector3(s * e, ya, zF - 0.055f);
                    c.Cilindro(metal, p, 0.062f, 0.022f, Eje.Y, 14);
                    c.Cilindro(negro, p, 0.022f, 0.050f, Eje.Y, 8);
                    Cuerda(s, p + new Vector3(0f, 0.012f, -0.060f));
                    c.Barra(Mat.Blanco, p + new Vector3(0f, -0.014f, 0.055f), new Vector3(0f, ya - 0.020f, zF - 0.110f), 0.004f, 4);
                });
            else if (arco == "doble")
                c.Simetrico(s =>
                {
                    Pala(s, ya + 0.004f, zF + 0.010f, 0.110f, env);
                    Pala(s, ya - 0.012f, zF - 0.130f, 0.070f, env * 0.72f);
                    Cuerda(s, new Vector3(s * env, ya + 0.004f, zF - 0.100f));
                    c.En(cuerda, () => c.Barra(Mat.Blanco, new Vector3(s * env * 0.72f, ya - 0.012f, zF - 0.200f), new Vector3(0f, Yr, -0.010f), 0.0045f, 4));
                });
            else if (arco == "recto")
            {
                c.Simetrico(s =>
                {
                    c.Planta(cuerpo, new[] { new Vector2(s * 0.030f, zF - 0.035f), new Vector2(s * env, zF - 0.045f), new Vector2(s * (env + 0.02f), zF - 0.022f), new Vector2(s * env, zF - 0.012f), new Vector2(s * 0.030f, zF + 0.030f) }, 0.026f, ya, 0.9f);
                    c.Caja(metal, new Vector3(s * env, ya, zF - 0.030f), new Vector3(0.026f, 0.048f, 0.050f), 0.006f);
                    Cuerda(s, new Vector3(s * env, ya + 0.016f, zF - 0.040f));
                });
                c.Caja(metal, new Vector3(0f, ya, zF + 0.035f), new Vector3(0.150f, 0.036f, 0.016f), 0.004f);
            }
            else if (arco == "invertido")
                c.Simetrico(s =>
                {
                    float z = zF - 0.200f;
                    c.Barra(cuerpo, new Vector3(s * 0.035f, ya, z), new Vector3(s * env * 0.6f, ya, z + 0.060f), 0.023f, 8);
                    var p = new Vector3(s * env * 0.95f, ya, zF + 0.040f);
                    c.Barra(cuerpo, new Vector3(s * env * 0.6f, ya, z + 0.060f), p, 0.015f, 8);
                    c.Cilindro(metal, p, 0.040f, 0.026f, Eje.Y, 12);
                    Cuerda(s, p + new Vector3(s * 0.030f, 0f, -0.020f));
                    c.Barra(oscuro, new Vector3(s * 0.020f, ya, zF), p, 0.009f, 6);
                });
            else   // vertical: palas arriba y abajo, cuerda por los lados del riel
                c.Simetrico(s =>
                {
                    var a = new Vector3(0f, ya + s * 0.030f, zF); var b = new Vector3(0f, ya + s * env * 0.55f, zF - 0.015f);
                    var d = new Vector3(0f, ya + s * env * 0.85f, zF - 0.090f);
                    c.Barra(cuerpo, a, b, 0.022f, 8); c.Barra(cuerpo, b, d, 0.015f, 8); c.Esfera(cuerpo, b, 0.022f, 8, 4);
                    c.Cilindro(metal, d, 0.028f, 0.030f, Eje.X, 10);
                    c.En(cuerda, () => c.Barra(Mat.Blanco, d, nuez, 0.0055f, 5));
                });

            // sistema de tension
            float zPunta = zF + (arco == "recto" ? 0.040f : 0.030f);
            if (tension == "estribo")
                c.Cable(metal, 0.010f, 6, new Vector3(-0.030f, ya, zPunta), new Vector3(-0.065f, ya - 0.008f, zPunta + 0.095f), new Vector3(-0.035f, ya - 0.010f, zPunta + 0.135f),
                    new Vector3(0.035f, ya - 0.010f, zPunta + 0.135f), new Vector3(0.065f, ya - 0.008f, zPunta + 0.095f), new Vector3(0.030f, ya, zPunta));
            else if (tension == "torno")
            {
                float z = culata == "pistola" ? 0.050f : -0.190f;
                float y = culata == "pistola" ? 0.045f : 0.070f;
                c.Cilindro(metal, new Vector3(0f, y, z), 0.040f, 0.100f, Eje.X, 12);
                c.Simetrico(s =>
                {
                    var eje = new Vector3(s * 0.062f, y, z); var man = new Vector3(s * 0.062f, y - s * 0.085f, z);
                    c.Barra(oscuro, new Vector3(s * 0.040f, y, z), eje, 0.012f, 6);
                    c.Barra(oscuro, eje, man, 0.011f, 6);
                    c.Barra(negro, man, man + new Vector3(s * 0.055f, 0f, 0f), 0.014f, 8);
                });
            }
            else if (tension == "palanca")
            {
                c.Simetrico(s => c.Cable(metal, 0.010f, 6, new Vector3(s * 0.030f, 0.100f, zF * 0.65f), new Vector3(s * 0.040f, -0.015f, 0.120f), new Vector3(s * 0.020f, -0.070f, 0.075f)));
                c.Barra(negro, new Vector3(-0.040f, -0.072f, 0.075f), new Vector3(0.040f, -0.072f, 0.075f), 0.016f, 8);
            }
            else c.Caja(metal, new Vector3(0f, ya - 0.004f, zF + 0.038f), new Vector3(0.070f, 0.040f, 0.030f), 0.010f);

            // proyectil y alimentacion
            var municion = c.NuevoGrupo("Virote", new Vector3(0f, Yr + 0.014f, 0.022f), Mov.Retroceso, Vector3.forward, 0.05f);
            void Virote(float x, float giro) => c.En(municion, () =>
            {
                float largo = Mathf.Min(0.36f, zF + 0.02f);
                var a = new Vector3(x * 0.25f, Yr + 0.014f, 0.022f); var b = a + new Vector3(Mathf.Sin(giro) * largo, 0f, Mathf.Cos(giro) * largo);
                c.Barra(Mat.Madera, a, b, 0.0075f, 6);
                c.Cono(metal, b + new Vector3(0f, 0f, 0.025f), 0.018f, 0.001f, 0.055f, Eje.Z, 6);
                c.Caja(Mat.Blanco, a + new Vector3(0f, 0.012f, 0.035f), new Vector3(0.004f, 0.022f, 0.055f));
            });
            float zTip = zPunta;
            if (carga == "virote") Virote(0f, 0f);
            else if (carga == "triple")
            {
                c.Planta(oscuro, new[] { new Vector2(-0.030f, 0.060f), new Vector2(0.030f, 0.060f), new Vector2(0.095f, zF - 0.040f), new Vector2(-0.095f, zF - 0.040f) }, 0.016f, Yr - 0.010f);
                for (int i = -1; i <= 1; i++) Virote(i * 0.040f, i * 0.19f);
            }
            else if (carga == "repetidor")
            {
                float l = Mathf.Min(0.24f, zF - 0.10f);
                c.Perfil(cuerpo, new[] { new Vector2(0.040f, Yr + 0.022f), new Vector2(0.040f + l, Yr + 0.022f), new Vector2(0.040f + l, Yr + 0.105f), new Vector2(0.070f, Yr + 0.130f), new Vector2(0.040f, Yr + 0.115f) }, 0.050f, 0f, 0.82f);
                c.Caja(negro, new Vector3(0f, Yr + 0.070f, 0.040f + l * 0.55f), new Vector3(0.054f, 0.018f, l * 0.6f));
                c.Simetrico(s => c.Caja(oscuro, new Vector3(s * 0.020f, Yr + 0.012f, 0.050f), new Vector3(0.006f, 0.030f, 0.030f)));
                Virote(0f, 0f);
            }
            else if (carga == "tambor")
            {
                float z = zF * 0.45f;
                c.Cilindro(oscuro, new Vector3(0f, Yr - 0.085f, z), 0.070f, 0.110f, Eje.Z, 14);
                c.Repetir(5, i =>
                {
                    float g = i * Mathf.PI * 2f / 5f + 0.3f; var o = new Vector3(Mathf.Cos(g) * 0.052f, Mathf.Sin(g) * 0.052f, 0f);
                    c.Barra(Mat.Madera, new Vector3(0f, Yr - 0.085f, z - 0.085f) + o, new Vector3(0f, Yr - 0.085f, z + 0.095f) + o, 0.0065f, 5);
                    c.Cono(metal, new Vector3(0f, Yr - 0.085f, z + 0.112f) + o, 0.013f, 0.001f, 0.035f, Eje.Z, 5);
                });
                Virote(0f, 0f);
            }
            else if (carga == "explosivo")
            {
                Virote(0f, 0f);
                float z = Mathf.Min(0.36f, zF + 0.02f) + 0.022f;
                c.Revolucion(Mat.Rojo, new Vector3(0f, Yr + 0.016f, z), Eje.Z, 10, new Vector2(0.012f, 0f), new Vector2(0.042f, 0.030f), new Vector2(0.042f, 0.095f), new Vector2(0.002f, 0.140f));
                c.Tubo(Mat.Laton, new Vector3(0f, Yr + 0.016f, z + 0.062f), 0.045f, 0.030f, 0.014f, Eje.Z, 10);
                zTip = z + 0.140f;
            }
            else   // arpon con puas y carrete de cable
            {
                float z1 = zF + 0.170f;
                c.Barra(metal, new Vector3(0f, Yr + 0.018f, 0.022f), new Vector3(0f, Yr + 0.018f, z1), 0.012f, 8);
                c.Cono(metal, new Vector3(0f, Yr + 0.018f, z1 + 0.040f), 0.028f, 0.001f, 0.085f, Eje.Z, 8);
                c.Simetrico(s => c.Barra(metal, new Vector3(0f, Yr + 0.018f, z1 + 0.035f), new Vector3(s * 0.060f, Yr + 0.018f, z1 - 0.040f), 0.008f, 5));
                var r = new Vector3(0.078f, 0.075f, 0.170f);
                c.Cilindro(Mat.Laton, r, 0.050f, 0.050f, Eje.X, 12);
                c.Simetrico(s => c.Cilindro(oscuro, r + new Vector3(s * 0.030f, 0f, 0f), 0.072f, 0.012f, Eje.X, 14));
                c.Barra(oscuro, new Vector3(0.010f, 0.090f, 0.170f), r, 0.012f, 6);
                c.Cable(Mat.Laton, 0.004f, 4, r + new Vector3(0f, 0.050f, 0f), new Vector3(0.040f, Yr + 0.018f, zF - 0.070f), new Vector3(0.010f, Yr + 0.018f, z1 - 0.050f));
                zTip = z1 + 0.080f;
            }
            c.Boca(new Vector3(0f, Yr + 0.014f, Mathf.Max(zTip, Mathf.Min(0.36f, zF + 0.02f) + 0.07f)));

            // mira (con el repetidor va sobre el cargador)
            float yt = carga == "repetidor" ? Yr + 0.122f : Yr + 0.004f;
            float zs = -0.050f;
            if (carga == "repetidor") zs = 0.085f;
            if (mira == "hierro")
            {
                c.Caja(oscuro, new Vector3(0f, yt + 0.030f, zs), new Vector3(0.040f, 0.016f, 0.012f), 0.002f);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(s * 0.020f, yt + 0.026f, zs), new Vector3(0.008f, 0.060f, 0.016f), 0.002f));
            }
            else if (mira == "punto")
            {
                c.Caja(negro, new Vector3(0f, yt + 0.022f, zs), new Vector3(0.036f, 0.040f, 0.060f), 0.006f);
                c.Tubo(negro, new Vector3(0f, yt + 0.068f, zs), 0.034f, 0.026f, 0.040f, Eje.Z, 12);
                c.Cilindro(Mat.LuzRoja, new Vector3(0f, yt + 0.068f, zs), 0.008f, 0.006f, Eje.Z, 8);
            }
            else if (mira == "tubo")
            {
                c.Revolucion(negro, new Vector3(0f, yt + 0.072f, zs + 0.030f), Eje.Z, 12, new Vector2(0.028f, -0.130f), new Vector2(0.028f, -0.085f), new Vector2(0.018f, -0.060f), new Vector2(0.018f, 0.050f), new Vector2(0.036f, 0.085f), new Vector2(0.036f, 0.130f));
                c.Cilindro(Mat.Vidrio, new Vector3(0f, yt + 0.072f, zs + 0.162f), 0.028f, 0.006f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(oscuro, new Vector3(0f, yt + 0.030f, zs + 0.030f + s * 0.045f), new Vector3(0.022f, 0.070f, 0.016f), 0.003f));
            }

            if (f.Si("carcaj"))
            {
                float x = -0.085f, z = zF * 0.35f;
                c.Caja(oscuro, new Vector3(x, 0.070f, z - 0.090f), new Vector3(0.050f, 0.100f, 0.090f), 0.012f);
                c.Caja(oscuro, new Vector3(x * 0.55f, 0.080f, z - 0.090f), new Vector3(0.050f, 0.020f, 0.040f));
                c.Repetir(3, i =>
                {
                    float y = 0.040f + i * 0.030f;
                    c.Barra(Mat.Madera, new Vector3(x - 0.008f, y, z - 0.080f), new Vector3(x - 0.008f, y, z + 0.170f), 0.0065f, 5);
                    c.Cono(metal, new Vector3(x - 0.008f, y, z + 0.190f), 0.013f, 0.001f, 0.040f, Eje.Z, 5);
                });
            }
            if (f.Si("bipode"))
            {
                float z = zF * 0.65f;
                c.Caja(oscuro, new Vector3(0f, 0.078f, z), new Vector3(0.046f, 0.044f, 0.036f), 0.006f);
                c.Simetrico(s =>
                {
                    c.Barra(metal, new Vector3(s * 0.020f, 0.070f, z), new Vector3(s * 0.140f, -0.130f, z + 0.030f), 0.010f, 6);
                    c.Caja(negro, new Vector3(s * 0.140f, -0.132f, z + 0.030f), new Vector3(0.034f, 0.016f, 0.050f), 0.004f);
                });
            }
        }
    }
}
