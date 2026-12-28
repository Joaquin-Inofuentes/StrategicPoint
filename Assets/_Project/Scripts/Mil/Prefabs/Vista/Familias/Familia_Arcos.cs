using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Arcos. E: tipo(largo|recurvo|compuesto|corto|asimetrico|reflejo|doble), punta(caza|explosiva|triple|gancho|fuego|roma|ninguna),
    // mira(no|pines|tubo), estab(0-2), carcaj(no|lateral|arriba), cuchillas, guarda, plumas.
    [FamiliaMil("arcos", "ligeras")]
    public sealed class Familia_Arcos : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float alto = f.Num("alto", 1.3f), h = alto * 0.5f;
            string tipo = f.Texto("tipo", "largo");
            var pala = Mat.Acento;

            // perfil de cada pala (z, y relativa a la media altura); la superior va hacia +y
            Vector2[] curva; float grosor = 0.022f, ancho = 0.030f;
            switch (tipo)
            {
                case "recurvo": curva = new[] { V(0f, 0.14f), V(-0.02f, 0.40f), V(-0.12f, 0.68f), V(-0.20f, 0.84f), V(-0.17f, 0.95f), V(-0.07f, 1.0f) }; grosor = 0.028f; break;
                case "compuesto": curva = new[] { V(0f, 0.22f), V(-0.05f, 0.45f), V(-0.13f, 0.66f), V(-0.22f, 0.80f) }; grosor = 0.030f; ancho = 0.045f; break;
                case "corto": curva = new[] { V(0f, 0.14f), V(0.06f, 0.42f), V(0.00f, 0.70f), V(-0.20f, 0.90f), V(-0.10f, 1.02f) }; grosor = 0.040f; ancho = 0.045f; break;
                case "reflejo": curva = new[] { V(0f, 0.14f), V(-0.20f, 0.45f), V(-0.22f, 0.62f), V(-0.06f, 0.84f), V(0.10f, 1.0f) }; grosor = 0.030f; break;
                default: curva = new[] { V(0f, 0.14f), V(-0.025f, 0.38f), V(-0.08f, 0.62f), V(-0.17f, 0.84f), V(-0.27f, 1.0f) }; break;
            }
            float hArriba = h, hAbajo = h;
            if (tipo == "asimetrico") { hArriba = h * 1.35f; hAbajo = h * 0.68f; }

            Vector2 punta1 = default, punta2 = default;
            for (int s = -1; s <= 1; s += 2)
            {
                float k = s > 0 ? hArriba : hAbajo;
                var p = new Vector2[curva.Length];
                for (int i = 0; i < p.Length; i++) p[i] = new Vector2(curva[i].x * h, curva[i].y * k * s);
                for (int i = 0; i + 1 < p.Length; i++)
                {
                    float t0 = i / (float)(p.Length - 1), t1 = (i + 1) / (float)(p.Length - 1);
                    float g0 = grosor * (1.15f - 0.6f * t0), g1 = grosor * (1.15f - 0.6f * t1);
                    Tramo(c, pala, p[i], p[i + 1], g0, g1, ancho * (1.1f - 0.45f * t0), 0f);
                }
                var fin = p[p.Length - 1];
                if (tipo == "doble")
                {
                    // segunda pala delantera, separada, unida en la punta
                    var m1 = new Vector2(0.10f * h, 0.45f * k * s);
                    var m2 = new Vector2(0.03f * h, 0.74f * k * s);
                    var ini = new Vector2(0.01f, 0.14f * k * s);
                    Tramo(c, pala, ini, m1, grosor, grosor * 0.8f, ancho, 0f);
                    Tramo(c, pala, m1, m2, grosor * 0.8f, grosor * 0.7f, ancho * 0.9f, 0f);
                    Tramo(c, pala, m2, p[p.Length - 2], grosor * 0.7f, grosor * 0.6f, ancho * 0.8f, 0f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, m1.y, m1.x), new Vector3(0f, m1.y, p[2].x), 0.008f, 6);
                }
                if (tipo == "compuesto")
                {
                    var eje = new Vector3(0f, fin.y, fin.x - 0.01f);
                    float r = h * 0.11f;
                    c.Tubo(Mat.Acero, eje, r, r * 0.6f, 0.016f, Eje.X, 14);
                    c.Cilindro(Mat.MetalOscuro, eje, r * 0.22f, 0.07f, Eje.X, 8);
                    c.Barra(Mat.Acero, eje + new Vector3(0f, -r * 0.7f, 0f), eje + new Vector3(0f, r * 0.7f, 0f), 0.006f, 6);
                    c.Barra(Mat.Acero, eje + new Vector3(0f, 0f, -r * 0.7f), eje + new Vector3(0f, 0f, r * 0.7f), 0.006f, 6);
                    fin = new Vector2(fin.x - 0.01f - r, fin.y);
                }
                else c.Caja(Mat.MaderaOscura, new Vector3(0f, fin.y, fin.x), new Vector3(0.024f, 0.035f, 0.022f), 0.005f);
                if (f.Si("cuchillas"))
                {
                    var q = p[p.Length - 1];
                    c.Perfil(Mat.Acero, new[] { new Vector2(q.x - 0.02f, q.y - s * 0.10f), new Vector2(q.x + 0.09f, q.y - s * 0.03f), new Vector2(q.x + 0.11f, q.y + s * 0.17f), new Vector2(q.x - 0.01f, q.y + s * 0.02f) }, 0.010f);
                }
                if (s > 0) punta1 = fin; else punta2 = fin;
            }

            // empunadura
            float yg = 0.15f * Mathf.Min(hArriba, hAbajo);
            if (tipo == "compuesto")
            {
                float y1 = 0.24f * h;
                c.Perfil(Mat.MetalOscuro, new[] { V(-0.030f, y1), V(0.020f, y1), V(0.070f, y1 * 0.45f), V(0.030f, 0.05f), V(0.030f, -y1 * 0.5f), V(0.060f, -y1), V(0.000f, -y1), V(-0.025f, -y1 * 0.45f), V(-0.025f, 0.07f), V(0.010f, y1 * 0.4f) }, 0.032f, 0f, 0.85f);
                c.Caja(Mat.Negro, new Vector3(0f, -0.045f, 0.004f), new Vector3(0.042f, 0.13f, 0.058f), 0.014f);
                // cables cruzados
                c.Barra(Mat.Negro, new Vector3(0.012f, punta1.y, punta1.x + h * 0.11f), new Vector3(0.012f, punta2.y, punta2.x + h * 0.14f), 0.0035f, 5);
                c.Barra(Mat.Negro, new Vector3(-0.012f, punta1.y, punta1.x + h * 0.14f), new Vector3(-0.012f, punta2.y, punta2.x + h * 0.11f), 0.0035f, 5);
            }
            else
            {
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0f, 0.002f), new Vector3(0.042f, yg * 2.1f, 0.048f), 0.012f);
                c.Caja(Mat.MaderaOscura, new Vector3(0f, -0.04f, 0.002f), new Vector3(0.048f, 0.11f, 0.055f), 0.014f);
            }

            // cuerda y flecha
            string punta = f.Texto("punta", "caza");
            float yf = 0.035f;
            float zc = Mathf.Min(punta1.x, punta2.x);
            if (punta == "ninguna")
                c.Barra(Mat.Acero, new Vector3(0f, punta1.y, punta1.x), new Vector3(0f, punta2.y, punta2.x), 0.004f, 5);
            else
            {
                var nock = new Vector3(0f, yf, zc - f.Num("tension", 0.10f));
                c.Cable(Mat.Acero, 0.004f, 5, new Vector3(0f, punta1.y, punta1.x), nock, new Vector3(0f, punta2.y, punta2.x));
                var flecha = c.NuevoGrupo("Flecha", nock, Mov.Retroceso, Vector3.back, 0.04f);
                c.En(flecha, () => Flecha(f, c, nock, Mathf.Max(0.62f, 0.20f - nock.z), punta));
            }

            string mira = f.Texto("mira", "no");
            if (mira == "pines")
            {
                var m = new Vector3(0.06f, 0.14f, 0.07f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.14f, 0f), m, 0.008f, 6);
                c.Anillo(Mat.Negro, m, 0.045f, 0.010f, Eje.Z, 14, 5);
                c.Repetir(3, i => c.Barra(i == 1 ? Mat.LuzAmbar : Mat.Rojo, m + new Vector3(0.045f, 0.022f - i * 0.022f, 0f), m + new Vector3(0f, 0.022f - i * 0.022f, 0f), 0.004f, 5));
            }
            else if (mira == "tubo")
            {
                var m = new Vector3(0.055f, 0.17f, 0.04f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 0.13f, 0f), m, 0.010f, 6);
                c.Tubo(Mat.Negro, m + new Vector3(0f, 0.02f, 0f), 0.030f, 0.022f, 0.17f, Eje.Z, 12);
                c.Cilindro(Mat.Acero, m + new Vector3(0f, 0.02f, 0.06f), 0.023f, 0.006f, Eje.Z, 12);
            }
            int estab = f.Entero("estab", 0);
            if (estab >= 1)
            {
                c.Barra(Mat.MetalOscuro, new Vector3(0f, -0.12f, 0.02f), new Vector3(0f, -0.14f, 0.45f), 0.010f, 8);
                c.Cilindro(Mat.Negro, new Vector3(0f, -0.141f, 0.47f), 0.028f, 0.08f, Eje.Z, 10);
            }
            if (estab >= 2)
                c.Simetrico(s =>
                {
                    var fin = new Vector3(s * 0.20f, -0.20f, -0.22f);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, -0.13f, 0.02f), fin, 0.008f, 6);
                    c.Cilindro(Mat.Negro, fin, 0.024f, 0.06f, Eje.Z, 8);
                });
            string carcaj = f.Texto("carcaj", "no");
            if (carcaj != "no")
            {
                float y0 = carcaj == "arriba" ? 0.16f : -0.22f, x = 0.085f;
                c.Caja(Mat.MaderaOscura, new Vector3(x, y0, -0.02f), new Vector3(0.085f, 0.11f, 0.075f), 0.02f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y0 < 0 ? -0.12f : 0.14f, 0f), new Vector3(x, y0, -0.02f), 0.012f, 6);
                c.Repetir(4, i =>
                {
                    var a = new Vector3(x - 0.028f + i * 0.019f, y0, -0.02f + (i % 2) * 0.02f);
                    var b = a + new Vector3((i - 1.5f) * 0.02f, 0.38f, -0.02f);
                    c.Barra(Mat.Madera, a, b, 0.006f, 5);
                    c.Caja(Mat.Rojo, b + new Vector3(0f, -0.035f, 0f), new Vector3(0.004f, 0.09f, 0.035f));
                });
            }
            if (f.Si("guarda"))
            {
                c.Perfil(Mat.MetalOscuro, new[] { V(0.02f, -0.16f), V(0.10f, -0.09f), V(0.12f, 0.02f), V(0.09f, 0.02f), V(0.075f, -0.065f), V(0.02f, -0.11f) }, 0.070f, 0f, 0.8f);
            }
            c.Boca(new Vector3(0f, yf, 0.35f));
        }

        static Vector2 V(float z, float y) => new Vector2(z, y);

        static void Tramo(ConstructorDePieza c, Mat m, Vector2 a, Vector2 b, float ga, float gb, float ancho, float x)
        {
            var d = (b - a).normalized; var n = new Vector2(-d.y, d.x);
            a -= d * 0.008f; b += d * 0.008f;
            c.Perfil(m, new[] { a + n * ga * 0.5f, b + n * gb * 0.5f, b - n * gb * 0.5f, a - n * ga * 0.5f }, ancho, x);
        }

        static void Flecha(FichaDePieza f, ConstructorDePieza c, Vector3 nock, float largo, string punta)
        {
            var fin = nock + Vector3.forward * largo;
            c.Barra(Mat.Madera, nock, fin, 0.0085f, 6);
            var mp = f.Texto("plumas", "tres");
            var colorP = Mat.Rojo;
            float lp = mp == "largas" ? 0.22f : 0.11f, ap = mp == "largas" ? 0.038f : 0.032f;
            for (int i = 0; i < 3; i++)
            {
                float g = i * 120f;
                var dir = Quaternion.Euler(0f, 0f, g) * Vector3.up;
                c.Caja(colorP, nock + Vector3.forward * (lp * 0.5f + 0.02f) + dir * (ap * 0.5f), new Vector3(0.004f, ap, lp), 0f, new Vector3(0f, 0f, g));
            }
            if (punta == "caza")
                c.Perfil(Mat.Acero, new[] { V(fin.z - 0.02f, fin.y + 0.032f), V(fin.z + 0.085f, fin.y), V(fin.z - 0.02f, fin.y - 0.032f), V(fin.z + 0.01f, fin.y) }, 0.008f);
            else if (punta == "explosiva")
            {
                c.Cilindro(Mat.Oliva, fin + Vector3.forward * 0.035f, 0.032f, 0.08f, Eje.Z, 10);
                c.Cono(Mat.Rojo, fin + Vector3.forward * 0.105f, 0.032f, 0.004f, 0.06f, Eje.Z, 10);
                c.Esfera(Mat.Rojo, fin + new Vector3(0f, 0.035f, 0.035f), 0.010f, 6, 4);
            }
            else if (punta == "triple")
            {
                for (int i = -1; i <= 1; i++)
                {
                    var p = fin + new Vector3(0f, i * 0.055f, 0.08f);
                    c.Barra(Mat.Acero, fin, p, 0.007f, 6);
                    c.Cono(Mat.Acero, p + Vector3.forward * 0.03f, 0.018f, 0.001f, 0.06f, Eje.Z, 6);
                }
            }
            else if (punta == "gancho")
            {
                c.Cono(Mat.MetalOscuro, fin + Vector3.forward * 0.03f, 0.022f, 0.004f, 0.07f, Eje.Z, 8);
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, 0f, i * 90f) * Vector3.up;
                    c.Cable(Mat.Acero, 0.008f, 6, fin, fin + d * 0.075f + Vector3.forward * 0.02f, fin + d * 0.085f + Vector3.back * 0.05f);
                }
            }
            else if (punta == "fuego")
            {
                c.Cilindro(Mat.MaderaOscura, fin + Vector3.forward * 0.01f, 0.028f, 0.075f, Eje.Z, 8);
                c.Revolucion(Mat.Naranja, fin + Vector3.forward * 0.02f, new Vector3(0f, 1f, -0.5f), 8, new Vector2(0.022f, 0f), new Vector2(0.036f, 0.04f), new Vector2(0.001f, 0.15f));
                c.Revolucion(Mat.LuzAmbar, fin + Vector3.forward * 0.045f, new Vector3(0f, 1f, -0.2f), 6, new Vector2(0.018f, 0f), new Vector2(0.001f, 0.10f));
            }
            else
                c.Esfera(Mat.Negro, fin + Vector3.forward * 0.02f, 0.035f, 10, 6);
        }
    }
}
