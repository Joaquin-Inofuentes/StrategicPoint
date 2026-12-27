using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Coníferas por pisos. E: forma (conico|cipres|ancho|parasol|abierto|grupo|viento|bifido|enano|pelado)
    [FamiliaMil("pino", "vegetacion")]
    public sealed class Familia_Pino : IFamiliaGeo
    {
        string tronco, verde, verde2;
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        // Faldón de ramas: estrella que cae hacia las puntas y sube hacia el eje.
        void Piso(ConstructorGeo c, Vector3 en, float rx, float rz, float alto, int puntas, int clave, bool claro = false)
        {
            var r = c.Azar(clave);
            int m = puntas * 2;
            var abajo = new Vector3[m]; var borde = new Vector3[m]; var medio = new Vector3[m]; var arriba = new Vector3[m];
            for (int i = 0; i < m; i++)
            {
                float g = i * Mathf.PI * 2f / m + clave * 0.9f, k = (i % 2 == 0 ? 1f : 0.62f) * r.Azar(0.9f, 1.08f);
                var d = P(Mathf.Cos(g) * rx, 0, Mathf.Sin(g) * rz);
                abajo[i] = en + d * 0.2f + P(0, alto * 0.18f, 0);
                borde[i] = en + d * k + P(0, i % 2 == 0 ? -alto * 0.08f : alto * 0.1f, 0);
                medio[i] = en + d * k * 0.48f + P(0, alto * 0.5f, 0);
                arriba[i] = en + d * 0.04f + P(0, alto, 0);
            }
            c.Loft(claro ? verde2 : verde, new[] { abajo, borde, medio, arriba });
        }

        void Fuste(ConstructorGeo c, Vector3 pie, Vector3 punta, float r)
        {
            c.Tubo(tronco, new[] { pie, Vector3.Lerp(pie, punta, 0.5f), punta }, r, 8, r * 0.3f);
        }

        void Conifera(ConstructorGeo c, Vector3 pie, float a, float z, float h, int pisos, float base0, int clave)
        {
            Fuste(c, pie, pie + P(0, h * 0.9f, 0), h * 0.032f);
            float tramo = (h - base0 * h) / (pisos * 0.62f + 0.6f);
            for (int i = 0; i < pisos; i++)
            {
                float t = i / (float)pisos, k = 1f - t * 0.78f, y = base0 * h + tramo * 0.62f * i + tramo * 0.08f;
                Piso(c, pie + P(0, y, 0), a * k, z * k, tramo * 1.18f, 8, clave + i, i % 2 == 1);
            }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "conico");
            int pisos = f.I("pisos", 5);
            tronco = c.Mat("m1", "corteza"); verde = c.Mat("m2", "hoja"); verde2 = c.Mat("m3", "musgo");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f, rt = h * 0.032f;
            var r = c.Azar(77);

            if (forma == "conico" || forma == "ancho") Conifera(c, default, a, z, h, pisos, forma == "ancho" ? 0.08f : 0.18f, 1);
            else if (forma == "cipres")
            {
                Fuste(c, default, P(0, h * 0.5f, 0), rt);
                var anillos = new Vector3[9][];
                float[] perfil = { 0.25f, 0.82f, 1f, 0.92f, 0.95f, 0.75f, 0.6f, 0.35f, 0.03f };
                for (int i = 0; i < 9; i++)
                {
                    anillos[i] = new Vector3[12];
                    for (int j = 0; j < 12; j++)
                    {
                        float g = j * Mathf.PI / 6f + i * 0.3f, k = perfil[i] * ((i + j) % 2 == 0 ? 1.08f : 0.85f);
                        anillos[i][j] = P(Mathf.Cos(g) * a * k, h * (0.09f + 0.91f * i / 8f) + r.Azar(-0.02f, 0.02f) * h, Mathf.Sin(g) * z * k);
                    }
                }
                c.Loft(verde, anillos);
                using (c.Detalle()) c.Tronco(tronco, P(0, rt, 0), rt * 1.8f, rt, rt * 2f, default, 8);
            }
            else if (forma == "parasol")
            {
                Fuste(c, default, P(a * 0.1f, h * 0.55f, 0), rt * 1.6f);
                for (int i = 0; i < 4; i++)
                {
                    float g = i * Mathf.PI * 0.5f + 0.4f;
                    var p = P(Mathf.Cos(g) * a * 0.55f, h * (0.72f + (i % 2) * 0.05f), Mathf.Sin(g) * z * 0.55f);
                    c.Tubo(tronco, new[] { P(a * 0.07f, h * 0.45f, 0), Vector3.Lerp(P(0, h * 0.55f, 0), p, 0.5f), p + P(0, h * 0.03f, 0) }, rt * 0.7f, 6, rt * 0.3f);
                    Piso(c, p, a * 0.5f, z * 0.5f, h * 0.17f, 8, 5 + i, i % 2 == 0);
                }
                c.Tubo(tronco, new[] { P(a * 0.1f, h * 0.53f, 0), P(0, h * 0.86f, 0) }, rt * 0.8f, 6, rt * 0.3f);
                Piso(c, P(0, h * 0.82f, 0), a * 0.65f, z * 0.65f, h * 0.18f, 10, 20);
            }
            else if (forma == "abierto")
            {
                Fuste(c, default, P(0, h * 0.97f, 0), rt * 1.1f);
                for (int i = 0; i < pisos; i++)
                {
                    float t = i / (float)(pisos - 1), g = i * 2.6f, k = 1f - t * 0.55f, y = h * (0.3f + 0.62f * t);
                    var p = P(Mathf.Cos(g) * a * 0.42f * k, y, Mathf.Sin(g) * z * 0.42f * k);
                    c.Tubo(tronco, new[] { P(0, y - h * 0.03f, 0), p + P(0, h * 0.02f, 0) }, rt * 0.4f, 5);
                    Piso(c, p, a * 0.6f * k, z * 0.6f * k, h * 0.075f, 7, 3 + i, i % 2 == 1);
                }
                Piso(c, P(0, h * 0.93f, 0), a * 0.2f, z * 0.2f, h * 0.1f, 6, 40);
            }
            else if (forma == "grupo")
            {
                Conifera(c, P(-a * 0.42f, 0, 0), a * 0.58f, z * 0.8f, h, 5, 0.16f, 1);
                Conifera(c, P(a * 0.52f, 0, z * 0.25f), a * 0.48f, z * 0.65f, h * 0.7f, 4, 0.15f, 20);
                Conifera(c, P(a * 0.08f, 0, -z * 0.55f), a * 0.34f, z * 0.45f, h * 0.45f, 3, 0.12f, 40);
                c.ColisionCapsula(P(-a * 0.42f, h * 0.3f, 0), h * 0.04f, h * 0.6f);
                c.ColisionCapsula(P(a * 0.52f, h * 0.21f, z * 0.25f), h * 0.03f, h * 0.42f);
                return;
            }
            else if (forma == "viento")
            {
                // inclinado, con ramas solo a sotavento
                c.Tubo(tronco, new[] { P(0, 0, 0), P(a * 0.05f, h * 0.3f, 0), P(a * 0.3f, h * 0.6f, 0), P(a * 0.75f, h * 0.92f, 0) }, rt * 1.5f, 8, rt * 0.35f);
                for (int i = 0; i < pisos; i++)
                {
                    float t = i / (float)(pisos - 1), y = h * (0.35f + 0.55f * t), x = a * Mathf.Lerp(0.08f, 0.73f, t);
                    var p = P(x + a * 0.45f * (1f - t * 0.6f), y, 0);
                    c.Tubo(tronco, new[] { P(x, y, 0), p }, rt * 0.4f, 5);
                    Piso(c, p, a * 0.75f * (1f - t * 0.45f), z * (1f - t * 0.45f), h * 0.11f, 7, 3 + i, i % 2 == 1);
                }
            }
            else if (forma == "bifido")
            {
                Fuste(c, default, P(0, h * 0.35f, 0), rt * 1.5f);
                for (int s = -1; s <= 1; s += 2)
                {
                    float alt = s < 0 ? 1f : 0.82f;
                    c.Tubo(tronco, new[] { P(0, h * 0.2f, 0), P(s * a * 0.4f, h * 0.4f, 0), P(s * a * 0.52f, h * alt * 0.92f, 0) }, rt, 8, rt * 0.25f);
                    for (int i = 0; i < 4; i++)
                        Piso(c, P(s * a * 0.52f, h * alt * (0.4f + 0.15f * i), 0), a * 0.48f * (1f - i * 0.18f), z * (1f - i * 0.18f), h * alt * 0.19f, 7, (s + 2) * 10 + i, i % 2 == 1);
                }
            }
            else if (forma == "enano")
            {
                Fuste(c, default, P(0, h * 0.4f, 0), rt * 2f);
                Piso(c, P(0, h * 0.05f, 0), a, z, h * 0.5f, 11, 1);
                Piso(c, P(a * 0.08f, h * 0.3f, 0), a * 0.75f, z * 0.75f, h * 0.45f, 9, 2, true);
                Piso(c, P(-a * 0.05f, h * 0.55f, 0), a * 0.48f, z * 0.48f, h * 0.45f, 8, 3);
                Piso(c, P(-a * 0.62f, h * 0.02f, z * 0.4f), a * 0.38f, z * 0.38f, h * 0.35f, 7, 4, true);
            }
            else   // pelado: fuste alto, muñones y penacho arriba
            {
                Fuste(c, default, P(0, h * 0.94f, 0), rt * 1.3f);
                for (int i = 0; i < 9; i++)
                {
                    float g = i * 2.3f, y = h * (0.2f + i * 0.055f), l = a * r.Azar(0.35f, 0.75f);
                    c.Tubo(tronco, new[] { P(0, y, 0), P(Mathf.Cos(g) * l, y - l * 0.3f, Mathf.Sin(g) * l * z / a) }, rt * 0.3f, 5, rt * 0.08f);
                }
                for (int i = 0; i < 3; i++) Piso(c, P(0, h * (0.7f + 0.09f * i), 0), a * (1f - i * 0.25f), z * (1f - i * 0.25f), h * 0.12f, 8, 5 + i, i == 1);
            }
            c.ColisionCapsula(P(0, h * 0.3f, 0), rt * 1.4f, h * 0.6f);
        }
    }
}
