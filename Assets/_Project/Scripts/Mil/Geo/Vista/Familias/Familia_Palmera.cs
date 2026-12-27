using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Palmeras. E: forma (recta|curva|doble|grupo|abanico|mata|datilera|tronchada|botella|tendida)
    [FamiliaMil("palmera", "vegetacion")]
    public sealed class Familia_Palmera : IFamiliaGeo
    {
        string tronco, verde, verde2;
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

        // Fronda pinnada: lámina en V con borde aserrado, arqueada.
        void Fronda(ConstructorGeo c, string mat, Vector3 en, float yaw, float elev, float largo, float ancho, float caida)
        {
            const int n = 10;
            var g = new Vector3[n + 1, 3];
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, w = ancho * 0.5f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.1f, 0.97f, t)) * (i % 2 == 0 ? 0.35f : 1f);
                var q = P(0, -caida * t * t, largo * t);
                g[i, 0] = q + P(-w, -w * 0.35f, largo * 0.04f); g[i, 1] = q; g[i, 2] = q + P(w, -w * 0.35f, largo * 0.04f);
            }
            // sin decimar en LOD: la sierra se perdería
            var f = MallasMil.Lamina(c.Lod == 0 ? g : new[,] { { g[0, 0], g[0, 1], g[0, 2] }, { g[5, 0], g[5, 1], g[5, 2] }, { g[n, 0], g[n, 1], g[n, 2] } });
            c.Pieza(f, mat, en, P(-elev, yaw, 0));
        }

        void Corona(ConstructorGeo c, Vector3 en, float radio, int hojas, int clave)
        {
            var r = c.Azar(clave);
            for (int i = 0; i < hojas; i++)
            {
                int capa = i % 3;
                float yaw = i * 360f / hojas + r.Azar(-9f, 9f), elev = capa == 0 ? 48f : capa == 1 ? 22f : -2f, l = radio * r.Azar(0.92f, 1.12f) * (capa == 0 ? 0.9f : 1f);
                Fronda(c, capa == 2 ? verde2 : verde, en, yaw, elev, l, radio * 0.42f, l * (capa == 2 ? 0.55f : 0.5f));
            }
            c.Esfera(tronco, en, P(radio * 0.12f, radio * 0.15f, radio * 0.12f), default, 8);
        }

        // Estípite: caño afinado más anillos.
        void Estipite(ConstructorGeo c, Vector3 a, Vector3 medio, Vector3 b, float r, bool anillos = true)
        {
            Vector3 En(float t) => Vector3.Lerp(Vector3.Lerp(a, medio, t), Vector3.Lerp(medio, b, t), t);
            var p = new Vector3[9];
            for (int i = 0; i < 9; i++) p[i] = En(i / 8f);
            c.Tubo(tronco, p, r, 8, r * 0.65f);
            using (c.Detalle())
                for (int i = 1; anillos && i < 8; i++)
                {
                    float t = i / 8f;
                    var dir = En(Mathf.Min(1f, t + 0.05f)) - En(t - 0.05f);
                    var q = G.Hacia(Vector3.up, dir.normalized);
                    var cen = En(t); float rr = Mathf.Lerp(r, r * 0.65f, t);
                    var anillo = new Vector3[9];
                    for (int k = 0; k < 9; k++) anillo[k] = cen + q * P(Mathf.Cos(k * Mathf.PI / 4f) * rr, 0, Mathf.Sin(k * Mathf.PI / 4f) * rr);
                    c.Tubo("madera_oscura", anillo, r * 0.13f, 3);
                }
        }

        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string forma = f.S("forma", "recta");
            int hojas = f.I("hojas", 10);
            tronco = c.Mat("m1", "corteza"); verde = c.Mat("m2", "hoja"); verde2 = c.Mat("m3", "musgo");
            float a = f.Ancho * 0.5f, h = f.Alto, rt = Mathf.Max(0.12f, h * 0.032f);

            if (forma == "recta")
            {
                var top = P(0, h * 0.82f, 0);
                Estipite(c, default, P(0, h * 0.4f, 0), top, rt);
                Corona(c, top, a, hojas, 1);
            }
            else if (forma == "curva" || forma == "tendida")
            {
                bool t = forma == "tendida";
                var top = P(t ? a * 1.5f : a * 0.7f, h * (t ? 0.72f : 0.82f), 0);
                Estipite(c, default, t ? P(a * 1.1f, h * 0.05f, 0) : P(-a * 0.1f, h * 0.5f, 0), top, rt);
                Corona(c, top, a, hojas, 2);
                c.ColisionCapsula(P(t ? a * 0.45f : a * 0.12f, h * 0.18f, 0), rt * 1.6f, h * 0.4f);
                return;
            }
            else if (forma == "doble")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    var top = P(s * a * 0.95f, h * (s < 0 ? 0.84f : 0.6f), 0);
                    Estipite(c, P(s * rt, 0, 0), P(s * a * 0.25f, top.y * 0.5f, 0), top, rt * 0.9f);
                    Corona(c, top, a * 0.72f, hojas, 3 + s);
                }
            }
            else if (forma == "grupo")
            {
                for (int i = 0; i < 3; i++)
                {
                    float g = i * Mathf.PI * 2f / 3f + 0.2f, alt = h * (i == 0 ? 0.85f : i == 1 ? 0.62f : 0.4f);
                    var d = P(Mathf.Cos(g), 0, Mathf.Sin(g));
                    var top = d * a * 0.65f + P(0, alt, 0);
                    Estipite(c, d * 0.25f, d * a * 0.2f + P(0, alt * 0.55f, 0), top, rt * 0.75f, i == 0);
                    Corona(c, top, a * 0.6f, hojas, 5 + i);
                }
            }
            else if (forma == "abanico")
            {
                var top = P(0, h - a, 0);
                Estipite(c, default, P(0, top.y * 0.5f, 0), top, rt * 0.9f);
                // hojas en abanico: disco plegado sobre un pecíolo
                var r = c.Azar(8);
                for (int i = 0; i < hojas; i++)
                {
                    float yaw = i * 137.5f, elev = Mathf.Lerp(-25f, 72f, (i + 0.5f) / hojas);
                    var q = G.Euler(P(-elev, yaw, 0));
                    var cen = top + q * P(0, 0, a * 0.42f);
                    c.Tubo(tronco, new[] { top, cen }, rt * 0.18f, 4);
                    var g = new Vector3[2, 11];
                    for (int k = 0; k < 11; k++)
                    {
                        float ang = Mathf.Lerp(-95f, 95f, k / 10f) * Mathf.Deg2Rad, l = a * (k % 2 == 0 ? 0.6f : 0.44f);
                        g[0, k] = cen;
                        g[1, k] = cen + q * P(Mathf.Sin(ang) * l, (k % 2 == 0 ? 0.07f : -0.07f) * a - Mathf.Abs(Mathf.Sin(ang)) * a * 0.1f, Mathf.Cos(ang) * l);
                    }
                    c.Pieza(MallasMil.Lamina(g), i % 3 == 0 ? verde2 : verde);
                }
                c.Esfera(tronco, top, Vector3.one * rt * 1.5f, default, 8);
            }
            else if (forma == "mata")
            {
                c.Tronco(tronco, P(0, h * 0.12f, 0), rt * 2.6f, rt * 1.5f, h * 0.24f, default, 10);
                for (int i = 0; i < hojas; i++)
                {
                    int capa = i % 3;
                    float elev = capa == 0 ? 72f : capa == 1 ? 50f : 28f, l = capa == 0 ? h * 0.95f : capa == 1 ? a * 1.05f : a * 1.1f;
                    Fronda(c, capa == 2 ? verde2 : verde, P(0, h * 0.2f, 0), i * 360f / hojas, elev, l, a * 0.4f, l * (capa == 0 ? 0.3f : 0.6f));
                }
                c.ColisionCapsula(P(0, h * 0.25f, 0), rt * 2.5f, h * 0.5f);
                return;
            }
            else if (forma == "datilera")
            {
                var top = P(0, h * 0.74f, 0);
                Estipite(c, default, P(0, h * 0.35f, 0), top, rt * 1.6f);
                c.Tronco("madera_oscura", top - P(0, h * 0.04f, 0), rt * 1.1f, rt * 2f, h * 0.1f, default, 10);
                Corona(c, top + P(0, h * 0.02f, 0), a, hojas, 9);
                for (int i = 0; i < 4; i++)
                {
                    var d = G.Eje(Vector3.up, i * 90f + 30f) * Vector3.forward;
                    var p = top + d * rt * 3f - P(0, h * 0.09f, 0);
                    c.Tubo("madera_oscura", new[] { top, top + d * rt * 3f, p }, 0.04f, 4);
                    c.Esfera("madera_oscura", p - P(0, h * 0.03f, 0), P(rt, h * 0.05f, rt), default, 8);
                }
                using (c.Detalle()) c.Tronco(tronco, P(0, rt, 0), rt * 2.6f, rt * 1.6f, rt * 2f, default, 10);
            }
            else if (forma == "tronchada")
            {
                var top = P(a * 0.15f, h * 0.9f, 0);
                Estipite(c, default, P(0, h * 0.45f, 0), top, rt * 1.2f);
                var r = c.Azar(4);
                for (int i = 0; i < 6; i++)
                {
                    float g = i * Mathf.PI / 3f;
                    var p = top + P(Mathf.Cos(g) * rt * 0.5f, 0, Mathf.Sin(g) * rt * 0.5f);
                    c.Tubo("madera", new[] { p - P(0, 0.2f, 0), p + P(0, r.Azar(0.2f, 0.7f), 0) }, rt * 0.25f, 4, 0.01f);
                }
                // corona caída en el piso
                var caida = P(a * 0.55f, 0.18f, 0);
                c.Tubo(tronco, new[] { caida - P(a * 0.3f, 0, 0), caida + P(a * 0.2f, 0.05f, 0) }, rt * 0.8f, 8);
                for (int i = 0; i < hojas; i++) Fronda(c, "hoja_seca", caida + P(a * 0.2f, 0.05f, 0), 20f + i * 140f / Mathf.Max(1, hojas - 1), 12f, a * 0.8f * r.Azar(0.8f, 1.1f), a * 0.3f, a * 0.25f);
                for (int i = 0; i < 4; i++) Fronda(c, "hoja_seca", top - P(0, 0.15f, 0), i * 90f + 25f, -55f, a * 0.55f, a * 0.22f, a * 0.3f);
            }
            else   // botella: estípite hinchado y liso, corona corta
            {
                var perfil = new[] { new Vector2(rt * 1.4f, 0f), new Vector2(rt * 2.6f, h * 0.18f), new Vector2(rt * 2.8f, h * 0.3f), new Vector2(rt * 1.8f, h * 0.48f), new Vector2(rt * 0.9f, h * 0.6f), new Vector2(rt * 0.8f, h * 0.66f) };
                c.Revolucion(tronco, default, perfil, default, 14);
                c.Cilindro(verde2, P(0, h * 0.72f, 0), rt * 0.75f, h * 0.14f, default, 10);
                Corona(c, P(0, h * 0.79f, 0), a, hojas, 12);
                c.ColisionCapsula(P(0, h * 0.3f, 0), rt * 2.6f, h * 0.6f);
                return;
            }
            c.ColisionCapsula(P(0, h * 0.3f, 0), rt * 1.6f, h * 0.6f);
        }
    }
}
