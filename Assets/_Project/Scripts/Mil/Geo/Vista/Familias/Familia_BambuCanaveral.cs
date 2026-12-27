using System;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Cañas y bambú. E: forma (mata|hilera|gigante|brotes|cortado|vencido|carrizo|cerco|abanico|tripode|caido)
    [FamiliaMil("bambu_canaveral", "vegetacion")]
    public sealed class Familia_BambuCanaveral : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "mata"), cana = c.Mat("m1", "pintura_verde"), follaje = c.Mat("m2", "hoja");
            float w = f.Ancho, h = f.Alto, d = f.Fondo;
            var az = c.Azar(1);
            int clave = 30;

            // Caña con nudos: barrido de base a punta con escala que se ensancha en cada nudo.
            void Cana(Vector3 a, Vector3 b, Vector3 curva, float r, int nudos, string mat = null)
            {
                if (lod > 0) nudos = lod == 1 ? Math.Max(1, nudos / 2) : 1;
                int n = nudos * 3 + 1;
                var p = new Vector3[n]; var e = new float[n];
                for (int i = 0; i < n; i++)
                {
                    float t = i / (n - 1f);
                    p[i] = Punto(a, b, curva, t);
                    e[i] = (i % 3 == 0 ? 1.28f : 1f) * Mathf.Lerp(1f, 0.6f, t);
                }
                var m = MallasMil.Barrido(MallasMil.Circulo(r, lod == 0 ? 5 : lod == 1 ? 4 : 3), p, e); m.Curva = true;
                c.Pieza(m, mat ?? cana);
            }
            // Penacho: hojas lanceoladas saliendo de un punto.
            void Penacho(Vector3 p, int n, float largo, string mat = null)
            {
                var r = c.Azar(clave++);
                var m = new Forma { DosCaras = true, Curva = true };
                if (lod > 0) n = lod == 1 ? (n + 1) / 2 : 2;
                for (int i = 0; i < n; i++)
                {
                    var q = G.Euler(new Vector3(r.Azar(-35f, 45f), i * 137f + r.Azar(0f, 40f), r.Azar(-30f, 30f)));
                    Lanza(m, p, q, largo * r.Azar(0.7f, 1.2f), largo * (lod == 0 ? 0.12f : 0.18f));
                }
                c.Pieza(m, mat ?? follaje);
            }
            void Suelo(float rx, float rz) => c.Esfera("tierra", new Vector3(0f, 0f, 0f), new Vector3(rx, 0.1f, rz), default, 10);

            if (forma == "mata" || forma == "gigante" || forma == "abanico")
            {
                int n = forma == "mata" ? 12 : forma == "gigante" ? 6 : 11;
                float r = forma == "gigante" ? 0.12f : 0.045f;
                Suelo(forma == "abanico" ? 0.6f : w * 0.3f, d * 0.3f);
                for (int i = 0; i < n; i++)
                {
                    Vector3 a, b;
                    if (forma == "abanico")
                    {
                        float t = i / (n - 1f) * 2f - 1f;
                        a = new Vector3(t * 0.4f, 0f, az.Azar(-0.15f, 0.15f));
                        b = new Vector3(t * w * 0.45f, h * (0.95f - 0.4f * t * t), az.Azar(-0.2f, 0.2f));
                    }
                    else
                    {
                        var v = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward * Mathf.Sqrt((i + 0.5f) / n);
                        a = new Vector3(v.x * w * 0.22f, 0f, v.z * d * 0.22f);
                        b = new Vector3(v.x * w * (forma == "gigante" ? 0.3f : 0.4f), h * az.Azar(0.65f, 0.96f), v.z * d * 0.38f);
                    }
                    var curva = new Vector3((b.x - a.x) * -0.25f, 0f, (b.z - a.z) * -0.25f);
                    Cana(a, b, curva, r, forma == "gigante" ? 8 : 4);
                    float largo = forma == "gigante" ? 0.65f : 0.45f;
                    Penacho(b, 8, largo);
                    Penacho(Punto(a, b, curva, 0.75f), 3, largo * 0.8f);
                }
                c.ColisionCapsula(new Vector3(0f, h * 0.4f, 0f), Mathf.Min(w, d) * 0.22f, h * 0.8f);
            }
            else if (forma == "hilera")
            {
                Suelo(w * 0.5f, d * 0.4f);
                for (int i = 0; i < 13; i++)
                {
                    float x = Mathf.Lerp(-w * 0.45f, w * 0.45f, i / 12f);
                    var a = new Vector3(x, 0f, az.Azar(-0.2f, 0.2f) * d);
                    var b = new Vector3(x + az.Azar(-0.2f, 0.2f), h * az.Azar(0.7f, 0.95f), a.z * 1.3f);
                    Cana(a, b, Vector3.zero, 0.04f, 3);
                    Penacho(b, 6, 0.42f); Penacho(Vector3.Lerp(a, b, 0.55f + (i % 3) * 0.12f), 4, 0.35f);
                }
                c.ColisionCaja(new Vector3(0f, h * 0.4f, 0f), new Vector3(w * 0.95f, h * 0.8f, d * 0.5f));
            }
            else if (forma == "brotes")
            {
                Suelo(w * 0.5f, d * 0.5f);
                for (int i = 0; i < 9; i++)
                {
                    var v = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward * Mathf.Sqrt((i + 0.3f) / 9f);
                    var p = new Vector3(v.x * w * 0.4f, 0f, v.z * d * 0.4f);
                    float alto = h * az.Azar(0.35f, 1f);
                    // brote: conos de vainas solapadas
                    for (int k = 0; k < 4; k++)
                        c.Tronco(k % 2 == 0 ? "corteza" : cana, p + new Vector3(0f, alto * (k * 0.22f + 0.14f), 0f), 0.12f * (1f - k * 0.2f), 0.035f * (1f - k * 0.2f), alto * 0.3f, default, 8);
                    if (i % 3 == 0) Penacho(p + new Vector3(0f, alto * 0.92f, 0f), 4, 0.25f);
                }
            }
            else if (forma == "cortado")
            {
                Suelo(w * 0.5f, d * 0.5f);
                for (int i = 0; i < 11; i++)
                {
                    var v = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward * Mathf.Sqrt((i + 0.5f) / 11f);
                    var a = new Vector3(v.x * w * 0.4f, 0f, v.z * d * 0.4f);
                    var b = a + new Vector3(v.x * 0.15f, h * az.Azar(0.3f, 1f), v.z * 0.15f);
                    Cana(a, b, Vector3.zero, 0.06f, 2);
                    c.Cilindro("madera", b, 0.04f, 0.025f, default, 8);
                }
                for (int i = 0; i < 3; i++) Cana(new Vector3(-w * 0.45f, 0.1f, (i - 1) * d * 0.25f), new Vector3(w * 0.45f, 0.1f, (i - 1) * d * 0.1f + 0.15f), Vector3.zero, 0.05f, 3, "hoja_seca");
                Penacho(new Vector3(w * 0.2f, 0.15f, 0f), 8, 0.4f, "hoja_seca");
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(w * 0.7f, h * 0.7f, d * 0.7f));
            }
            else if (forma == "vencido")
            {
                c.Esfera("tierra", new Vector3(-w * 0.4f, 0f, 0f), new Vector3(0.6f, 0.12f, d * 0.45f), default, 10);
                for (int i = 0; i < 9; i++)
                {
                    var a = new Vector3(-w * 0.4f + az.Azar(-0.3f, 0.3f), 0f, az.Azar(-0.35f, 0.35f) * d);
                    var b = new Vector3(w * az.Azar(0.15f, 0.48f), h * az.Azar(0.35f, 0.75f), a.z * 1.6f);
                    var curva = new Vector3(-w * 0.15f, h * 0.65f, 0f);
                    Cana(a, b, curva, 0.045f, 5);
                    Penacho(b, 8, 0.55f); Penacho(Punto(a, b, curva, 0.7f), 4, 0.45f);
                }
                c.ColisionCapsula(new Vector3(-w * 0.35f, h * 0.35f, 0f), 0.4f, h * 0.7f);
            }
            else if (forma == "carrizo")
            {
                c.Esfera("agua", Vector3.zero, new Vector3(w * 0.5f, 0.05f, d * 0.5f), default, 16);
                for (int i = 0; i < 34; i++)
                {
                    var v = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward * Mathf.Sqrt((i + 0.5f) / 34f);
                    var a = new Vector3(v.x * w * 0.4f, 0f, v.z * d * 0.4f);
                    var b = a + new Vector3(v.x * 0.25f + az.Azar(-0.1f, 0.1f), h * az.Azar(0.55f, 1f), v.z * 0.25f);
                    c.Tubo("hoja_seca", new[] { a, (a + b) * 0.5f + new Vector3(0.04f, 0f, 0f), b }, 0.012f, 4);
                    if (i % 2 == 0) c.Esfera("corteza", b, new Vector3(0.035f, 0.14f, 0.035f), default, 6);
                    if (i % 3 == 0) Penacho(a + new Vector3(0f, 0.05f, 0f), 5, h * 0.3f);
                }
            }
            else if (forma == "cerco")
            {
                int n = Mathf.RoundToInt(w / 0.14f);
                for (int i = 0; i < n; i++)
                {
                    float x = -w * 0.5f + (i + 0.5f) * w / n, alto = h * (i % 2 == 0 ? 1f : 0.9f);
                    Cana(new Vector3(x, 0f, 0f), new Vector3(x, alto, 0f), Vector3.zero, 0.052f, 1, "madera");
                }
                foreach (float y in new[] { h * 0.25f, h * 0.72f })
                {
                    Cana(new Vector3(-w * 0.5f, y, 0.08f), new Vector3(w * 0.5f, y, 0.08f), Vector3.zero, 0.04f, 4);
                    for (int i = 0; i < 5; i++) c.Toro("corteza", new Vector3(-w * 0.4f + i * w * 0.2f, y, 0.05f), 0.075f, 0.012f, new Vector3(0f, 0f, 90f), 8, 4);
                }
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(w, h, 0.2f));
            }
            else if (forma == "tripode")
            {
                for (int k = 0; k < 2; k++)
                {
                    float x = (k - 0.5f) * w * 0.7f;
                    for (int i = 0; i < 3; i++)
                    {
                        var v = G.Eje(Vector3.up, i * 120f + 30f) * Vector3.forward;
                        var a = new Vector3(x + v.x * d * 0.45f, 0f, v.z * d * 0.45f);
                        var top = new Vector3(x, h * 0.82f, 0f);
                        Cana(a, a + (top - a) * 1.2f, Vector3.zero, 0.04f, 5);
                    }
                    c.Toro("corteza", new Vector3(x, h * 0.82f, 0f), 0.07f, 0.025f, default, 8, 4);
                }
                Cana(new Vector3(-w * 0.5f, h * 0.85f, 0f), new Vector3(w * 0.5f, h * 0.85f, 0f), Vector3.zero, 0.04f, 6);
                for (int i = 0; i < 6; i++) Penacho(new Vector3(-w * 0.28f + i * w * 0.11f, h * 0.8f, 0f), 6, 0.35f, "hoja_seca");
                c.ColisionCaja(new Vector3(0f, h * 0.45f, 0f), new Vector3(w * 0.8f, h * 0.9f, d * 0.4f));
            }
            else   // caido: atado de cañas cortadas apiladas
            {
                float r = 0.075f;
                int fila = Mathf.Max(3, Mathf.RoundToInt(d / (r * 2f)));
                for (int y = 0; y * r * 1.7f < h - r * 2f && y < fila; y++)
                    for (int i = 0; i < fila - y; i++)
                    {
                        float z = (i - (fila - y - 1) * 0.5f) * r * 2f, dx = az.Azar(-0.15f, 0.15f);
                        Cana(new Vector3(-w * 0.45f + dx, r + y * r * 1.7f, z), new Vector3(w * 0.45f + dx, r + y * r * 1.7f, z), Vector3.zero, r * 0.9f, 2, (i + y) % 3 == 0 ? "hoja_seca" : cana);
                    }
                foreach (float x in new[] { -w * 0.3f, w * 0.3f }) c.Caja("madera", new Vector3(x, h * 0.3f, d * 0.5f + 0.04f), new Vector3(0.1f, h * 0.6f, 0.08f));
                foreach (float x in new[] { -w * 0.3f, w * 0.3f }) c.Caja("madera", new Vector3(x, h * 0.3f, -d * 0.5f - 0.04f), new Vector3(0.1f, h * 0.6f, 0.08f));
            }
        }

        static Vector3 Punto(Vector3 a, Vector3 b, Vector3 curva, float t) => Vector3.Lerp(a, b, t) + curva * (4f * t * (1f - t));

        static void Lanza(Forma f, Vector3 p, Quaternion q, float largo, float ancho)
        {
            Vector3 m = p + q * new Vector3(0f, 0f, largo * 0.45f), l = q * new Vector3(ancho, 0f, 0f), t = p + q * new Vector3(0f, -largo * 0.22f, largo), n = q * new Vector3(0f, 0.004f, 0f);
            int i = f.P(p + n); f.P(m - l + n); f.P(t + n); f.P(m + l + n);
            f.Cuad(i, i + 1, i + 2, i + 3);
            int k = f.P(p - n); f.P(m - l - n); f.P(t - n); f.P(m + l - n);
            f.Cuad(k, k + 3, k + 2, k + 1);
        }
    }
}
