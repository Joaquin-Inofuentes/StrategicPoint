using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Arbustos y setos. E: tipo (redondo|seto|cono|bolas|seco|florido|varas|rastrero|seto_l|arco|almenado)
    [FamiliaMil("arbusto", "vegetacion")]
    public sealed class Familia_Arbusto : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "redondo"), verde = c.Mat("m1", "hoja"), claro = c.Mat("m2", "musgo");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var az = c.Azar(1);

            if (tipo == "redondo" || tipo == "florido")
            {
                var centros = new[] { new Vector3(0f, h * 0.55f, 0f), new Vector3(-a * 0.5f, h * 0.34f, z * 0.22f), new Vector3(a * 0.48f, h * 0.38f, -z * 0.2f), new Vector3(a * 0.1f, h * 0.3f, z * 0.5f) };
                var radios = new[] { new Vector3(a * 0.66f, h * 0.45f, z * 0.66f), new Vector3(a * 0.5f, h * 0.36f, z * 0.6f), new Vector3(a * 0.52f, h * 0.4f, z * 0.6f), new Vector3(a * 0.45f, h * 0.3f, z * 0.45f) };
                for (int i = 0; i < centros.Length; i++)
                {
                    c.Roca(verde, centros[i], radios[i] * 0.9f, i, 0.22f, default, 0.75f, i == 0 ? 2 : 1, 2.8f);
                    Follaje(c, claro, centros[i], radios[i], 34, h * 0.075f, 10 + i);
                }
                if (tipo == "florido")
                    for (int i = 0; i < centros.Length; i++) Follaje(c, "pintura_roja", centros[i], radios[i] * 1.06f, 16, h * 0.055f, 30 + i);
                c.Cilindro("corteza", new Vector3(0f, h * 0.15f, 0f), a * 0.08f, h * 0.3f, default, 8);
            }
            else if (tipo == "seto" || tipo == "almenado" || tipo == "seto_l")
            {
                int n = tipo == "almenado" ? 5 : 1;
                if (tipo == "seto") { Bloque(c, verde, claro, new Vector3(0f, h * 0.54f, 0f), new Vector3(a * 2f, h * 0.92f, z * 2f), 190, 1); }
                else if (tipo == "almenado")
                {
                    Bloque(c, verde, claro, new Vector3(0f, h * 0.31f, 0f), new Vector3(a * 2f, h * 0.62f, z * 2f), 110, 1);
                    for (int i = 0; i < n; i += 2) Bloque(c, verde, claro, new Vector3(-a + a * 0.2f + i * a * 0.4f, h * 0.77f, 0f), new Vector3(a * 0.4f, h * 0.42f, z * 1.8f), 30, 2 + i);
                }
                else
                {
                    float g = a * 0.42f;
                    Bloque(c, verde, claro, new Vector3(0f, h * 0.52f, -z + g * 0.5f), new Vector3(a * 2f, h * 0.92f, g), 110, 1);
                    Bloque(c, verde, claro, new Vector3(-a + g * 0.5f, h * 0.52f, g * 0.4f), new Vector3(g, h * 0.92f, z * 2f - g * 0.8f), 100, 2);
                    c.ColisionCaja(new Vector3(0f, h * 0.5f, -z + g * 0.5f), new Vector3(a * 2f, h, g));
                    c.ColisionCaja(new Vector3(-a + g * 0.5f, h * 0.5f, g * 0.4f), new Vector3(g, h, z * 2f - g * 0.8f));
                }
                using (c.Detalle())
                    for (int i = 0; i < 6; i++) c.Cilindro("corteza", new Vector3(-a * 0.85f + i * a * 0.34f, h * 0.06f, tipo == "seto_l" ? -z + a * 0.21f : 0f), h * 0.035f, h * 0.12f, default, 6);
            }
            else if (tipo == "arco")
            {
                for (int s = -1; s <= 1; s += 2)
                {
                    Bloque(c, verde, claro, new Vector3(s * a * 0.74f, h * 0.34f, 0f), new Vector3(a * 0.5f, h * 0.68f, z * 2f), 55, 2 + s);
                    c.ColisionCaja(new Vector3(s * a * 0.74f, h * 0.34f, 0f), new Vector3(a * 0.5f, h * 0.68f, z * 2f));
                }
                for (int i = 0; i <= 6; i++)
                {
                    float g = i * Mathf.PI / 6f;
                    var p = new Vector3(-Mathf.Cos(g) * a * 0.72f, h * 0.64f + Mathf.Sin(g) * h * 0.25f, 0f);
                    var r = new Vector3(a * 0.25f, h * 0.11f, z * 0.95f);
                    c.Roca(verde, p, r, i, 0.22f, default, 0.9f, 1, 2.6f);
                    Follaje(c, claro, p, r, 16, h * 0.035f, 20 + i);
                }
            }
            else if (tipo == "cono")
            {
                c.Tronco("ladrillo", new Vector3(0f, h * 0.09f, 0f), a * 0.55f, a * 0.72f, h * 0.18f, default, 16);
                c.Toro("ladrillo", new Vector3(0f, h * 0.18f, 0f), a * 0.7f, h * 0.022f);
                c.Cilindro("corteza", new Vector3(0f, h * 0.22f, 0f), a * 0.1f, h * 0.12f, default, 8);
                c.Tronco(verde, new Vector3(0f, h * 0.62f, 0f), a * 0.92f, a * 0.04f, h * 0.76f, default, 16);
                for (int i = 0; i < 7; i++)
                {
                    float t = i / 7f, r = a * Mathf.Lerp(0.95f, 0.14f, t);
                    Follaje(c, claro, new Vector3(0f, h * (0.3f + t * 0.66f), 0f), new Vector3(r, h * 0.035f, r), 26 - i * 2, h * 0.035f, 10 + i);
                }
            }
            else if (tipo == "bolas")
            {
                c.Caja("madera_oscura", new Vector3(0f, h * 0.08f, 0f), new Vector3(a * 1.5f, h * 0.16f, z * 1.5f), 0.03f);
                c.Tubo("corteza", new[] { new Vector3(0f, h * 0.14f, 0f), new Vector3(a * 0.08f, h * 0.45f, 0f), new Vector3(-a * 0.05f, h * 0.7f, 0f), new Vector3(0f, h * 0.9f, 0f) }, a * 0.09f, 8);
                float[] y = { 0.33f, 0.62f, 0.87f }, r = { 0.92f, 0.7f, 0.5f };
                for (int i = 0; i < 3; i++)
                {
                    var p = new Vector3(0f, h * y[i], 0f); var rad = new Vector3(a * r[i], Mathf.Min(h * 0.12f, a * r[i]), z * r[i]);
                    c.Roca(verde, p, rad, i, 0.12f, default, 0.95f, 2, 3f);
                    Follaje(c, claro, p, rad * 1.03f, 34 - i * 6, h * 0.035f, 10 + i);
                }
            }
            else if (tipo == "seco")
            {
                for (int i = 0; i < 11; i++)
                {
                    var d = G.Eje(Vector3.up, i * 33f + az.Azar(-10f, 10f)) * Vector3.forward;
                    float al = az.Azar(0.55f, 1f), ab = az.Azar(0.45f, 1f);
                    var m = new Vector3(d.x * a * ab * 0.4f, h * al * 0.55f, d.z * z * ab * 0.4f);
                    var p = new Vector3(d.x * a * ab, h * al, d.z * z * ab);
                    c.Tubo("corteza", new[] { d * a * 0.05f, m, p }, h * 0.03f, 5, h * 0.008f);
                    var d2 = G.Eje(Vector3.up, 55f) * d;
                    c.Tubo("corteza", new[] { m, m + new Vector3(d2.x * a * 0.35f, h * 0.14f, d2.z * z * 0.35f), m + new Vector3(d2.x * a * 0.45f, h * 0.32f, d2.z * z * 0.45f) }, h * 0.016f, 4, h * 0.006f);
                    using (c.Detalle()) Follaje(c, "hoja_seca", p * 0.9f, new Vector3(a * 0.16f, h * 0.09f, z * 0.16f), 8, h * 0.05f, 10 + i);
                }
                c.Roca("tierra", new Vector3(0f, h * 0.02f, 0f), new Vector3(a * 0.45f, h * 0.08f, z * 0.45f), 3, 0.2f, default, 0.4f, 1);
            }
            else if (tipo == "varas")
            {
                for (int i = 0; i < 13; i++)
                {
                    var d = G.Eje(Vector3.up, i * 137.5f) * Vector3.forward;
                    float rr = Mathf.Sqrt((i + 0.5f) / 13f), al = az.Azar(0.72f, 1f) * (1.1f - rr * 0.35f);
                    var p = new Vector3(d.x * a * rr, h * Mathf.Min(1f, al), d.z * z * rr);
                    var b = new Vector3(p.x * 0.2f, 0f, p.z * 0.2f);
                    var m = new Vector3(p.x * 0.55f, p.y * 0.55f, p.z * 0.55f);
                    c.Tubo("corteza", new[] { b, m, p }, h * 0.014f, 4, h * 0.005f);
                    for (int k = 0; k < 3; k++)
                        Follaje(c, k == 2 ? claro : verde, Vector3.Lerp(m, p, k * 0.45f), new Vector3(a * 0.14f, h * 0.1f, z * 0.14f), 11, h * 0.035f, 40 + i * 3 + k);
                }
            }
            else   // rastrero
            {
                for (int i = 0; i < 9; i++)
                {
                    float ang = i * 40f + az.Azar(-12f, 12f);
                    var d = G.Eje(Vector3.up, ang) * Vector3.forward;
                    float l = az.Azar(0.65f, 1f);
                    var p = new Vector3(d.x * a * l * 0.62f, h * 0.35f, d.z * z * l * 0.62f);
                    var rad = new Vector3(a * 0.14f, h * 0.24f, a * l * 0.38f);
                    c.Tubo("corteza", new[] { new Vector3(0f, h * 0.15f, 0f), p * 0.6f + Vector3.up * h * 0.25f, p }, h * 0.06f, 5, h * 0.02f);
                    c.Roca(verde, p, rad, i, 0.35f, new Vector3(-6f, ang, 0f), 0.7f, 1, 3f);
                    Follaje(c, claro, p, new Vector3(a * 0.22f, h * 0.3f, z * 0.22f), 14, h * 0.11f, 10 + i);
                }
                c.Roca(verde, new Vector3(0f, h * 0.45f, 0f), new Vector3(a * 0.4f, h * 0.5f, z * 0.4f), 30, 0.3f, default, 0.7f, 1, 3f);
            }
        }

        static void Bloque(ConstructorGeo c, string verde, string claro, Vector3 p, Vector3 t, int hojas, int clave)
        {
            c.CajaRedonda(verde, p, t * 0.94f, Mathf.Min(t.x, Mathf.Min(t.y, t.z)) * 0.22f);
            var az = c.Azar(100 + clave);
            float s = Mathf.Min(t.y, t.z) * 0.085f;
            var f = new Forma { DosCaras = true, Curva = true };
            float sup = t.x * t.z, fr = t.x * t.y, la = t.y * t.z;
            for (int i = 0; i < hojas; i++)
            {
                float q = az.Azar(0f, sup + fr * 2f + la * 2f), u = az.Azar(-0.46f, 0.46f), v = az.Azar(-0.46f, 0.46f), g = az.Azar(0f, 360f), inc = az.Azar(-35f, 35f);
                Vector3 pos, n;
                if (q < sup) { n = Vector3.up; pos = new Vector3(u * t.x, t.y * 0.47f, v * t.z); }
                else if (q < sup + fr * 2f) { n = q < sup + fr ? Vector3.forward : Vector3.back; pos = new Vector3(u * t.x, v * t.y, n.z * t.z * 0.47f); }
                else { n = q < sup + fr * 2f + la ? Vector3.right : Vector3.left; pos = new Vector3(n.x * t.x * 0.47f, v * t.y, u * t.z); }
                if (c.Lod == 1 && i % 3 != 0) continue;
                if (c.Lod == 2 && i % 12 != 0) continue;
                HojaSuelta(f, p + pos + n * s * 0.25f, n, g, inc, s * (c.Lod == 0 ? 1f : 1.6f));
            }
            c.Pieza(f, claro);
        }

        static void Follaje(ConstructorGeo c, string mat, Vector3 centro, Vector3 radios, int cuantas, float s, int clave)
        {
            var az = c.Azar(clave);
            var f = new Forma { DosCaras = true, Curva = true };
            for (int i = 0; i < cuantas; i++)
            {
                float y = 1f - 1.7f * (i + 0.5f) / cuantas, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                float g = i * 2.39996f + az.Azar(-0.3f, 0.3f), giro = az.Azar(0f, 360f), inc = az.Azar(-40f, 40f);
                var n = new Vector3(Mathf.Cos(g) * r, y, Mathf.Sin(g) * r);
                if (c.Lod == 1 && i % 3 != 0) continue;
                if (c.Lod == 2 && i % 10 != 0) continue;
                HojaSuelta(f, centro + Vector3.Scale(n, radios), n, giro, inc, s * (c.Lod == 0 ? 1f : 1.6f));
            }
            c.Pieza(f, mat);
        }

        // Rombo de dos caras, casi tangente a la superficie.
        static void HojaSuelta(Forma f, Vector3 p, Vector3 n, float giro, float inclinacion, float s)
        {
            var q = G.Hacia(Vector3.up, n) * G.Euler(new Vector3(inclinacion, giro, 0f));
            Vector3 x = q * Vector3.right * s * 0.6f, z = q * Vector3.forward * s;
            for (int k = 0; k < 2; k++)
            {
                int b = f.P(p - z); f.P(p + x); f.P(p + z); f.P(p - x);
                if (k == 0) f.Cuad(b, b + 1, b + 2, b + 3); else f.Cuad(b, b + 3, b + 2, b + 1);
            }
        }
    }
}
