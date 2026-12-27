using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Troncos caídos y tocones. E: tipo (tocon|astillado|tronco|hueco|pila|arrancado|hacha|hongos|lenera|apoyado|partido)
    [FamiliaMil("tronco_caido", "vegetacion")]
    public sealed class Familia_TroncoCaido : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("tipo", "tronco");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var az = c.Azar(1);

            if (tipo == "tocon")
            {
                float r = a * 0.55f;
                Tocon(c, Vector3.zero, r, h, 1);
                Raices(c, Vector3.zero, r, a, h * 0.45f, 6, 15f);
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(r * 2f, h, r * 2f));
            }
            else if (tipo == "astillado")
            {
                float r = a * 0.55f;
                c.Tronco("corteza", new Vector3(0f, h * 0.25f, 0f), r * 1.15f, r, h * 0.5f, default, 14, 0.02f);
                c.Cilindro("madera", new Vector3(0f, h * 0.5f, 0f), r * 0.9f, h * 0.04f, default, 14);
                for (int i = 0; i < 11; i++)
                {
                    float g = i * 360f / 11f;
                    var d = G.Eje(Vector3.up, g) * Vector3.forward;
                    float al = h * (i < 4 ? az.Azar(0.35f, 0.5f) : az.Azar(0.08f, 0.22f));
                    c.Tronco(i % 3 == 0 ? "madera" : "corteza", d * r * 0.82f + Vector3.up * (h * 0.48f + al * 0.5f), r * 0.27f, 0.005f, al, new Vector3(0f, g, 0f), 5, 0f);
                }
                Raices(c, Vector3.zero, r, a, h * 0.22f, 5, 0f);
                c.ColisionCaja(new Vector3(0f, h * 0.35f, 0f), new Vector3(r * 2f, h * 0.7f, r * 2f));
            }
            else if (tipo == "tronco")
            {
                float r = h * 0.36f;
                Rollizo(c, new Vector3(-a, r * 0.95f, 0f), new Vector3(a, r * 0.85f, 0f), r, r * 0.8f, 1);
                Rama(c, new Vector3(-a * 0.35f, r, 0f), new Vector3(-a * 0.15f, h * 1.02f, z * 0.5f), r * 0.35f);
                Rama(c, new Vector3(a * 0.3f, r, 0f), new Vector3(a * 0.6f, h * 0.78f, -z), r * 0.3f);
                Rama(c, new Vector3(a * 0.55f, r, 0f), new Vector3(a * 0.72f, r * 0.2f, z), r * 0.22f);
                using (c.Detalle())
                    for (int i = 0; i < 4; i++) c.Roca("musgo", new Vector3(-a * 0.6f + i * a * 0.36f, r * 1.8f, az.Azar(-0.2f, 0.2f) * r), new Vector3(a * 0.14f, r * 0.2f, r * 0.55f), i, 0.3f, default, 0.7f, 1);
                c.ColisionCaja(new Vector3(0f, r, 0f), new Vector3(a * 2f, r * 1.9f, r * 1.9f));
            }
            else if (tipo == "hueco")
            {
                float r = h * 0.5f;
                Hueco(c, a, r * 0.96f, r * 0.66f, r);
                Rama(c, new Vector3(-a * 0.4f, r * 1.7f, 0f), new Vector3(-a * 0.55f, r * 2.55f, r * 0.3f), r * 0.2f);
                using (c.Detalle())
                {
                    for (int i = 0; i < 3; i++) c.Roca("musgo", new Vector3(-a * 0.3f + i * a * 0.42f, r * 1.9f, 0f), new Vector3(a * 0.18f, r * 0.17f, r * 0.6f), i, 0.3f, default, 0.7f, 1);
                    for (int i = 0; i < 6; i++) c.Roca("madera", new Vector3(a * (-0.8f + i * 0.32f), r * 0.07f, r * (1.2f + (i % 2) * 0.3f)), new Vector3(r * 0.28f, r * 0.12f, r * 0.13f), 40 + i, 0.3f, new Vector3(0f, i * 49f, 0f), 0.5f, 0);
                }
                for (int s = -1; s <= 1; s += 2) c.ColisionCaja(new Vector3(0f, r, s * r * 0.82f), new Vector3(a * 2f, r * 2f, r * 0.3f));
                c.ColisionCaja(new Vector3(0f, r * 1.82f, 0f), new Vector3(a * 2f, r * 0.3f, r * 1.5f));
            }
            else if (tipo == "pila")
            {
                float r = z * 2f / 6.2f > h / 5.4f ? h / 5.4f : z * 2f / 6.2f;
                for (int fila = 0; fila < 3; fila++)
                    for (int i = 0; i < 3 - fila; i++)
                    {
                        float x = az.Azar(-0.08f, 0.08f) * a, zz = (i - (2 - fila) * 0.5f) * r * 2.04f, y = r + fila * r * 1.72f;
                        Rollizo(c, new Vector3(-a * 0.94f + x, y, zz), new Vector3(a * 0.94f + x, y, zz), r * 1.02f, r * 0.94f, fila * 3 + i);
                    }
                for (int i = 0; i < 4; i++)
                    c.Cilindro("madera_oscura", new Vector3((i % 2 * 2 - 1) * a * 0.55f, r * 1.3f, (i / 2 * 2 - 1) * r * 3.15f), r * 0.2f, r * 2.6f, default, 8);
            }
            else if (tipo == "arrancado")
            {
                float r = h * 0.17f, x0 = -a * 0.62f, y0 = h * 0.42f;
                Rollizo(c, new Vector3(x0, y0, 0f), new Vector3(a, r * 0.7f, 0f), r, r * 0.6f, 1);
                c.Roca("tierra", new Vector3(x0 - r * 0.3f, h * 0.4f, 0f), new Vector3(r * 0.8f, h * 0.45f, z * 0.8f), 2, 0.3f, default, 0.9f, 2);
                for (int i = 0; i < 9; i++)
                {
                    float g = i * 40f * Mathf.Deg2Rad;
                    var d = new Vector3(0f, Mathf.Sin(g), Mathf.Cos(g));
                    var p0 = new Vector3(x0 - r * 0.4f, h * 0.4f, 0f);
                    var p2 = p0 + new Vector3(-r * az.Azar(0.8f, 2f), d.y * h * 0.55f, d.z * z * 1.05f);
                    if (p2.y < r * 0.1f) p2.y = r * 0.1f;
                    c.Tubo("corteza", new[] { p0, Vector3.Lerp(p0, p2, 0.55f) + new Vector3(-r * 0.7f, 0f, 0f), p2 }, r * 0.28f, 5, r * 0.04f);
                }
                Rama(c, new Vector3(a * 0.35f, y0 * 0.5f, 0f), new Vector3(a * 0.55f, h * 0.55f, z * 0.6f), r * 0.3f);
                Rama(c, new Vector3(a * 0.6f, y0 * 0.35f, 0f), new Vector3(a * 0.85f, h * 0.3f, -z * 0.8f), r * 0.25f);
                c.ColisionCaja(new Vector3(x0 - r * 0.5f, h * 0.4f, 0f), new Vector3(r * 2f, h * 0.8f, z * 1.5f));
                c.ColisionCaja(new Vector3((x0 + a) * 0.5f, h * 0.2f, 0f), new Vector3(a - x0, h * 0.4f, r * 2f));
            }
            else if (tipo == "hacha")
            {
                float r = a * 0.42f, al = h * 0.48f;
                Tocon(c, new Vector3(-a * 0.3f, 0f, 0f), r, al, 1);
                var cabeza = new Vector3(-a * 0.3f, al + h * 0.06f, 0f);
                c.Extrusion("acero", cabeza, new[] { new Vector2(-h * 0.04f, -h * 0.085f), new Vector2(h * 0.05f, -h * 0.085f), new Vector2(h * 0.028f, h * 0.06f), new Vector2(-h * 0.028f, h * 0.06f) }, h * 0.05f, default, 0.008f);
                c.Tubo("madera", new[] { cabeza + new Vector3(0f, h * 0.02f, 0f), cabeza + new Vector3(h * 0.22f, h * 0.2f, 0f), cabeza + new Vector3(h * 0.4f, h * 0.43f, 0f) }, h * 0.028f, 7);
                for (int i = 0; i < 5; i++)
                {
                    var p = new Vector3(a * (0.4f + (i % 3) * 0.2f), r * 0.2f, z * (-0.6f + i * 0.3f));
                    float g = az.Azar(0f, 180f);
                    var d = G.Eje(Vector3.up, g) * Vector3.right * r * 0.75f;
                    Astilla(c, p - d, p + d, r * 0.38f, az.Azar(-30f, 30f));
                }
                c.ColisionCaja(new Vector3(-a * 0.3f, al * 0.5f, 0f), new Vector3(r * 2f, al, r * 2f));
            }
            else if (tipo == "hongos")
            {
                float r = a * 0.5f;
                Tocon(c, Vector3.zero, r, h, 2);
                Raices(c, Vector3.zero, r, a, h * 0.18f, 4, 40f);
                for (int i = 0; i < 6; i++)
                {
                    var d = G.Eje(Vector3.up, -60f + i * 47f) * Vector3.forward;
                    float y = h * (0.22f + i * 0.12f), s = r * az.Azar(0.45f, 0.65f);
                    c.Revolucion("arena", d * r * 0.98f + Vector3.up * y, new[] { new Vector2(0f, -s * 0.22f), new Vector2(s, 0f), new Vector2(s * 0.7f, s * 0.18f), new Vector2(0f, s * 0.26f) }, default, 12);
                }
                for (int i = 0; i < 4; i++) Hongo(c, new Vector3(a * (0.55f + (i % 2) * 0.2f), 0f, z * (-0.3f + i * 0.27f)), h * az.Azar(0.14f, 0.22f));
                c.ColisionCaja(new Vector3(0f, h * 0.5f, 0f), new Vector3(r * 2f, h, r * 2f));
            }
            else if (tipo == "lenera")
            {
                float r = h / 8f;
                for (int fila = 0; fila < 4; fila++)
                {
                    int n = Mathf.FloorToInt((a * 1.8f - (fila % 2) * r) / (r * 2f));
                    for (int i = 0; i < n; i++)
                    {
                        var p = new Vector3((i - (n - 1) * 0.5f) * r * 2.02f, r + fila * r * 1.76f + h * 0.07f, az.Azar(-0.08f, 0.08f) * z);
                        float rr = r * az.Azar(0.92f, 1.08f);
                        c.Cilindro(i % 4 == 1 ? "madera" : "corteza", p, rr, z * 1.7f, new Vector3(90f, 0f, 0f), 8, 0f);
                        c.Cilindro("madera", p, rr * 0.82f, z * 1.74f, new Vector3(90f, 0f, 0f), 8, 0f);
                    }
                }
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Caja("madera_oscura", new Vector3(s * a * 0.95f, h * 0.5f, 0f), new Vector3(a * 0.07f, h, z * 0.3f), 0.02f);
                    c.Caja("madera_oscura", new Vector3(0f, h * 0.04f, s * z * 0.6f), new Vector3(a * 1.9f, h * 0.08f, z * 0.2f), 0.02f);
                }
            }
            else if (tipo == "apoyado")
            {
                float r = z * 0.45f;
                Tocon(c, new Vector3(-a * 0.62f, 0f, 0f), r, h * 0.7f, 1);
                Rollizo(c, new Vector3(-a * 0.6f, h * 0.7f + r * 0.75f, 0f), new Vector3(a * 0.95f, r * 0.8f, 0f), r * 0.82f, r * 0.7f, 2);
                Rama(c, new Vector3(a * 0.15f, h * 0.55f, 0f), new Vector3(a * 0.3f, h * 1.15f, z * 0.6f), r * 0.25f);
                c.ColisionCaja(new Vector3(-a * 0.62f, h * 0.35f, 0f), new Vector3(r * 2f, h * 0.7f, r * 2f));
                c.ColisionCaja(new Vector3(a * 0.17f, h * 0.55f, 0f), new Vector3(a * 1.7f, r * 1.4f, r * 1.6f), new Vector3(0f, 0f, -Mathf.Atan2(h * 0.7f, a * 1.55f) * Mathf.Rad2Deg));
            }
            else   // partido
            {
                float r = h * 0.42f;
                Rollizo(c, new Vector3(-a, r, -z * 0.45f), new Vector3(-a * 0.1f, r, -z * 0.05f), r, r * 0.92f, 1);
                Rollizo(c, new Vector3(a * 0.14f, r * 0.85f, z * 0.05f), new Vector3(a * 0.92f, r * 0.75f, z * 0.6f), r * 0.86f, r * 0.7f, 2);
                for (int i = 0; i < 10; i++)
                {
                    var p = new Vector3(a * (i % 2 == 0 ? -0.11f : 0.15f), r * az.Azar(0.55f, 1.35f), z * (i % 2 == 0 ? -0.055f : 0.057f) + r * az.Azar(-0.45f, 0.45f));
                    c.Tronco("madera", p + new Vector3((i % 2 == 0 ? 1f : -1f) * r * 0.25f, 0f, 0f), r * 0.2f, 0.004f, r * az.Azar(0.6f, 1f), new Vector3(0f, 0f, i % 2 == 0 ? -90f : 90f), 5, 0f);
                }
                using (c.Detalle())
                    for (int i = 0; i < 6; i++) c.Roca("madera", new Vector3(a * az.Azar(-0.15f, 0.2f), r * 0.1f, z * az.Azar(-0.8f, 0.8f)), new Vector3(r * 0.35f, r * 0.14f, r * 0.14f), 20 + i, 0.3f, new Vector3(0f, i * 57f, 0f), 0.5f, 0);
                c.ColisionCaja(new Vector3(-a * 0.55f, r, -z * 0.25f), new Vector3(a * 0.9f, r * 2f, r * 2f), new Vector3(0f, -Mathf.Atan2(z * 0.4f, a * 0.9f) * Mathf.Rad2Deg, 0f));
                c.ColisionCaja(new Vector3(a * 0.53f, r * 0.8f, z * 0.32f), new Vector3(a * 0.8f, r * 1.6f, r * 1.6f), new Vector3(0f, -Mathf.Atan2(z * 0.55f, a * 0.78f) * Mathf.Rad2Deg, 0f));
            }
        }

        // Rollizo acostado: corteza irregular y cortes de madera con duramen.
        static void Rollizo(ConstructorGeo c, Vector3 p0, Vector3 p1, float r0, float r1, int clave)
        {
            var d = (p1 - p0).normalized;
            var lado = Vector3.Cross(Vector3.up, d).normalized; var arriba = Vector3.Cross(d, lado);
            var az = c.Azar(200 + clave);
            const int m = 11;
            var ruido = new float[m];
            for (int k = 0; k < m; k++) ruido[k] = az.Azar(0.9f, 1.08f);
            var an = new Vector3[5][];
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f, r = Mathf.Lerp(r0, r1, t) * az.Azar(0.95f, 1.05f);
                an[i] = new Vector3[m];
                for (int k = 0; k < m; k++)
                {
                    float g = k * Mathf.PI * 2f / m;
                    an[i][k] = Vector3.Lerp(p0, p1, t) + (lado * Mathf.Cos(g) + arriba * Mathf.Sin(g)) * r * ruido[k];
                }
            }
            c.Loft("corteza", an);
            var giro = new Vector3(0f, Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg, Mathf.Asin(d.y) * Mathf.Rad2Deg - 90f);   // eje Y del grupo = d
            float largo = (p1 - p0).magnitude;
            var centro = (p0 + p1) * 0.5f;
            using (c.Grupo(centro, giro))
            {
                c.Cilindro("madera", new Vector3(0f, -largo * 0.5f, 0f), r0 * 0.82f, 0.05f, default, 12, 0.005f);
                c.Cilindro("madera", new Vector3(0f, largo * 0.5f, 0f), r1 * 0.82f, 0.05f, default, 12, 0.005f);
                using (c.Detalle())
                {
                    c.Cilindro("madera_oscura", new Vector3(0f, -largo * 0.5f - 0.02f, 0f), r0 * 0.25f, 0.025f, default, 8, 0f);
                    c.Cilindro("madera_oscura", new Vector3(0f, largo * 0.5f + 0.02f, 0f), r1 * 0.25f, 0.025f, default, 8, 0f);
                }
            }
        }

        static void Tocon(ConstructorGeo c, Vector3 p, float r, float alto, int clave)
        {
            c.Revolucion("corteza", p, new[] { new Vector2(r * 1.3f, 0f), new Vector2(r * 1.08f, alto * 0.18f), new Vector2(r, alto * 0.55f), new Vector2(r * 0.96f, alto) }, default, 14);
            c.Cilindro("madera", p + Vector3.up * alto, r * 0.86f, 0.04f, default, 14, 0.008f);
            using (c.Detalle())
            {
                for (int i = 1; i <= 2; i++) c.Toro("madera_oscura", p + Vector3.up * (alto + 0.018f), r * i * 0.27f, Mathf.Max(0.006f, r * 0.025f), default, 14, 3);
                c.Caja("madera_oscura", p + new Vector3(r * 0.35f, alto + 0.016f, r * 0.2f), new Vector3(r * 0.8f, 0.014f, r * 0.05f), 0.003f, new Vector3(0f, -30f + clave * 40f, 0f));
            }
        }

        static void Raices(ConstructorGeo c, Vector3 p, float r, float alcance, float alto, int n, float fase)
        {
            var az = c.Azar(77);
            for (int i = 0; i < n; i++)
            {
                var d = G.Eje(Vector3.up, i * 360f / n + fase + az.Azar(-15f, 15f)) * Vector3.forward;
                float l = alcance * az.Azar(0.85f, 1.15f);
                c.Tubo("corteza", new[] { p + d * r * 0.7f + Vector3.up * alto, p + d * r * 1.3f + Vector3.up * alto * 0.3f, p + d * l + Vector3.up * r * 0.04f }, r * 0.28f, 6, r * 0.05f);
            }
        }

        static void Rama(ConstructorGeo c, Vector3 a, Vector3 b, float r)
        {
            var m = Vector3.Lerp(a, b, 0.5f) + Vector3.up * (b - a).magnitude * 0.1f;
            c.Tubo("corteza", new[] { a, m, b }, r, 7, r * 0.55f);
            using (c.Detalle()) c.Esfera("madera", b, Vector3.one * r * 0.58f, default, 7);
        }

        static void Hueco(ConstructorGeo c, float a, float re, float ri, float y)
        {
            int m = c.Lod == 0 ? 16 : c.Lod == 1 ? 8 : 6;
            var az = c.Azar(9);
            var ruido = new float[16];
            for (int k = 0; k < 16; k++) ruido[k] = az.Azar(0.92f, 1.08f);
            var afuera = new Forma { Curva = true }; var adentro = new Forma { Curva = true }; var cortes = new Forma();
            for (int k = 0; k < m; k++)
            {
                float g0 = k * Mathf.PI * 2f / m, g1 = (k + 1) * Mathf.PI * 2f / m;
                Vector3 P(float x, float g, float r) => new Vector3(x, y + Mathf.Sin(g) * r, Mathf.Cos(g) * r);
                float r0 = re * ruido[k * 16 / m], r1 = re * ruido[(k + 1) % m * 16 / m];
                Cara(afuera, P(-a, g0, r0), P(a, g0, r0), P(a, g1, r1), P(-a, g1, r1), P(0f, (g0 + g1) * 0.5f, 1f) - new Vector3(0f, y, 0f));
                Cara(adentro, P(-a, g0, ri), P(a, g0, ri), P(a, g1, ri), P(-a, g1, ri), new Vector3(0f, y, 0f) - P(0f, (g0 + g1) * 0.5f, 1f));
                for (int s = -1; s <= 1; s += 2)
                    Cara(cortes, P(a * s, g0, ri), P(a * s, g0, r0), P(a * s, g1, r1), P(a * s, g1, ri), new Vector3(s, 0f, 0f));
            }
            c.Pieza(afuera, "corteza"); c.Pieza(adentro, "madera_oscura"); c.Pieza(cortes, "madera");
        }

        static void Cara(Forma f, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
        {
            int i = f.P(a); f.P(b); f.P(c); f.P(d);
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) >= 0f) f.Cuad(i, i + 1, i + 2, i + 3); else f.Cuad(i, i + 3, i + 2, i + 1);
        }

        static void Astilla(ConstructorGeo c, Vector3 a, Vector3 b, float r, float roll)
        {
            var d = (b - a).normalized;
            var lado = Vector3.Cross(Vector3.up, d).normalized;
            var an = new Vector3[2][];
            for (int i = 0; i < 2; i++)
            {
                var p = i == 0 ? a : b;
                an[i] = new[] { p - lado * r - Vector3.up * r * 0.5f, p + lado * r - Vector3.up * r * 0.5f, p + Vector3.up * r * 0.9f };
            }
            c.Loft("madera", an);
        }

        static void Hongo(ConstructorGeo c, Vector3 p, float s)
        {
            c.Cilindro("arena", p + Vector3.up * s * 0.4f, s * 0.2f, s * 0.8f, default, 6, 0f);
            c.Cupula("madera_oscura", p + Vector3.up * s * 0.7f, s * 0.6f, s * 0.45f, default, 8);
        }
    }
}
