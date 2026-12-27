using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Canteros con flores. E: cantero (piedra|redondo|escalonado|jardinera|neumaticos|macetas|torre|carretilla|ele|barril|espaldera), flor (tulipan|margarita|espiga|mata)
    [FamiliaMil("flores_cantero", "vegetacion")]
    public sealed class Familia_FloresCantero : IFamiliaGeo
    {
        public void Armar(FichaGeo f, ConstructorGeo c, int lod)
        {
            string tipo = f.S("cantero", "piedra"), flor = f.S("flor", "margarita"), color = c.Mat("m1", "pintura_roja");
            float a = f.Ancho * 0.5f, h = f.Alto, z = f.Fondo * 0.5f;
            var az = c.Azar(1);

            if (tipo == "piedra")
            {
                c.Caja("tierra", new Vector3(0f, h * 0.17f, 0f), new Vector3(a * 1.85f, h * 0.34f, z * 1.8f), 0.02f);
                for (int s = -1; s <= 1; s += 2)
                {
                    for (int i = 0; i < 7; i++)
                        c.Caja("piedra", new Vector3(-a * 0.86f + i * a * 0.2867f, h * 0.21f, s * z * 0.9f), new Vector3(a * 0.28f, h * az.Azar(0.36f, 0.46f), z * 0.2f), 0.04f);
                    c.Caja("piedra", new Vector3(s * a * 0.95f, h * 0.2f, 0f), new Vector3(a * 0.1f, h * 0.42f, z * 1.6f), 0.04f);
                }
                Flores(c, flor, color, Vector3.up * h * 0.33f, a * 0.82f, z * 0.68f, h * 0.67f, 33, false, 2);
            }
            else if (tipo == "redondo")
            {
                c.Cilindro("tierra", new Vector3(0f, h * 0.14f, 0f), a * 0.9f, h * 0.28f, default, 18);
                for (int i = 0; i < 14; i++)
                {
                    float g = i * 360f / 14f;
                    var d = G.Eje(Vector3.up, g) * Vector3.forward;
                    c.Caja("ladrillo", d * a * 0.9f + Vector3.up * h * 0.17f, new Vector3(a * 0.4f, h * 0.34f, a * 0.17f), 0.03f, new Vector3(0f, g, 0f));
                }
                Flores(c, flor, color, Vector3.up * h * 0.27f, a * 0.76f, z * 0.76f, h * 0.73f, 40, true, 2);
            }
            else if (tipo == "escalonado")
            {
                for (int i = 0; i < 3; i++)
                {
                    float y = h * (0.18f + i * 0.2f), zz = z * (0.66f - i * 0.66f);
                    c.Caja("madera_oscura", new Vector3(0f, y * 0.5f, zz), new Vector3(a * 2f, y, z * 0.66f), 0.03f);
                    c.Caja("tierra", new Vector3(0f, y, zz), new Vector3(a * 1.85f, h * 0.06f, z * 0.5f), 0.01f);
                    Flores(c, flor, color, new Vector3(0f, y + h * 0.02f, zz), a * 0.86f, z * 0.2f, h * 0.34f, 18, false, 10 + i);
                }
            }
            else if (tipo == "jardinera")
            {
                for (int i = 0; i < 4; i++)
                    c.Caja("madera_oscura", new Vector3((i % 2 * 2 - 1) * a * 0.88f, h * 0.29f, (i / 2 * 2 - 1) * z * 0.75f), new Vector3(a * 0.09f, h * 0.58f, z * 0.22f), 0.01f);
                c.Caja("madera", new Vector3(0f, h * 0.55f, 0f), new Vector3(a * 1.95f, h * 0.2f, z * 1.8f), 0.02f);
                c.Caja("madera_oscura", new Vector3(0f, h * 0.66f, 0f), new Vector3(a * 2f, h * 0.035f, z * 1.9f), 0.008f);
                c.Caja("madera_oscura", new Vector3(0f, h * 0.18f, 0f), new Vector3(a * 1.8f, h * 0.04f, z * 1.7f), 0.008f);
                Flores(c, flor, color, Vector3.up * h * 0.66f, a * 0.88f, z * 0.65f, h * 0.34f, 34, false, 2);
                c.ColisionCaja(new Vector3(0f, h * 0.33f, 0f), new Vector3(a * 2f, h * 0.66f, z * 1.9f));
            }
            else if (tipo == "neumaticos")
            {
                var pos = new[] { new Vector3(-a * 0.5f, 0f, z * 0.12f), new Vector3(a * 0.5f, 0f, z * 0.3f), new Vector3(a * 0.02f, 0f, -z * 0.45f) };
                float r = Mathf.Min(a * 0.4f, z * 0.5f), t = r * 0.27f;
                for (int i = 0; i < 3; i++)
                {
                    int pisos = i == 2 ? 2 : 1;
                    for (int k = 0; k < pisos; k++) c.Toro("goma", pos[i] + Vector3.up * t * (1f + k * 1.8f), r, t, default, 16, 8);
                    float y = t * (pisos * 1.8f);
                    c.Cilindro("tierra", pos[i] + Vector3.up * y * 0.45f, r * 0.9f, y * 0.9f, default, 12);
                    Flores(c, flor, color, pos[i] + Vector3.up * y * 0.85f, r * 0.74f, r * 0.74f, h * 0.5f, 15, true, 10 + i);
                }
            }
            else if (tipo == "macetas")
            {
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3(-a * 0.68f + i * a * 0.45f, 0f, (i % 2 == 0 ? -1f : 1f) * z * 0.35f);
                    float r = a * (i == 1 ? 0.27f : i == 2 ? 0.19f : 0.22f), al = h * (i == 1 ? 0.55f : i == 2 ? 0.28f : 0.4f);
                    c.Tronco("ladrillo", p + Vector3.up * al * 0.5f, r * 0.68f, r, al, default, 14);
                    c.Toro("ladrillo", p + Vector3.up * al, r, r * 0.11f, default, 14, 6);
                    c.Cilindro("tierra", p + Vector3.up * al, r * 0.9f, r * 0.12f, default, 10);
                    Flores(c, flor, color, p + Vector3.up * al, r * 0.85f, r * 0.85f, h - al, 11, true, 10 + i);
                }
            }
            else if (tipo == "torre")
            {
                c.Cilindro("tierra", new Vector3(0f, h * 0.45f, 0f), a * 0.09f, h * 0.9f, default, 10);
                for (int i = 0; i < 3; i++)
                {
                    float y = h * (0.02f + i * 0.34f), r = a * (1f - i * 0.25f);
                    c.Tronco("madera_oscura", new Vector3(0f, y + h * 0.065f, 0f), r * 0.72f, r, h * 0.13f, default, 14);
                    c.Cilindro("madera_oscura", new Vector3(0f, y + h * 0.135f, 0f), r * 0.9f, h * 0.025f, default, 12);
                    Flores(c, flor, color, new Vector3(0f, y + h * 0.14f, 0f), r * 0.82f, r * 0.82f, h * (i == 2 ? 0.2f : 0.15f), 22 - i * 4, true, 10 + i);
                }
            }
            else if (tipo == "carretilla")
            {
                c.Extrusion("pintura_azul", new Vector3(0f, h * 0.45f, 0f), new[] { new Vector2(-a * 0.45f, -h * 0.17f), new Vector2(a * 0.35f, -h * 0.17f), new Vector2(a * 0.65f, h * 0.15f), new Vector2(-a * 0.65f, h * 0.15f) }, z * 1.6f, default, 0.03f);
                c.Toro("madera_oscura", new Vector3(a * 0.62f, h * 0.17f, 0f), h * 0.13f, h * 0.04f, new Vector3(90f, 0f, 0f), 14, 6);
                for (int s = -1; s <= 1; s += 2)
                {
                    c.Tubo("madera_oscura", new[] { new Vector3(a * 0.62f, h * 0.17f, s * z * 0.15f), new Vector3(a * 0.2f, h * 0.33f, s * z * 0.6f), new Vector3(-a * 0.55f, h * 0.36f, s * z * 0.65f), new Vector3(-a, h * 0.52f, s * z * 0.65f) }, h * 0.03f, 7);
                    c.Tubo("madera_oscura", new[] { new Vector3(-a * 0.4f, h * 0.36f, s * z * 0.6f), new Vector3(-a * 0.48f, 0f, s * z * 0.65f) }, h * 0.028f, 6);
                }
                c.Caja("madera_oscura", new Vector3(a * 0.62f, h * 0.17f, 0f), new Vector3(h * 0.05f, h * 0.05f, z * 0.45f), 0.008f);
                Flores(c, flor, color, Vector3.up * h * 0.58f, a * 0.55f, z * 0.68f, h * 0.4f, 34, true, 2);
            }
            else if (tipo == "ele")
            {
                float g = a * 0.6f;
                var centros = new[] { new Vector3(0f, 0f, -z + g * 0.5f), new Vector3(-a + g * 0.5f, 0f, g * 0.5f) };
                var tams = new[] { new Vector2(a * 2f, g), new Vector2(g, z * 2f - g) };
                for (int i = 0; i < 2; i++)
                {
                    c.Caja("hormigon", centros[i] + Vector3.up * h * 0.18f, new Vector3(tams[i].x, h * 0.36f, tams[i].y), 0.05f);
                    c.Caja("tierra", centros[i] + Vector3.up * h * 0.36f, new Vector3(tams[i].x - g * 0.2f, h * 0.05f, tams[i].y - g * 0.2f), 0.01f);
                    Flores(c, flor, color, centros[i] + Vector3.up * h * 0.37f, tams[i].x * 0.42f, tams[i].y * 0.42f, h * 0.63f, 26, false, 10 + i);
                    c.ColisionCaja(centros[i] + Vector3.up * h * 0.19f, new Vector3(tams[i].x, h * 0.38f, tams[i].y));
                }
            }
            else if (tipo == "barril")
            {
                c.Revolucion("madera", Vector3.zero, new[] { new Vector2(a * 0.68f, 0f), new Vector2(a * 0.86f, h * 0.2f), new Vector2(a * 0.88f, h * 0.34f), new Vector2(a * 0.8f, h * 0.46f) }, default, 18);
                c.Toro("acero_oscuro", new Vector3(0f, h * 0.1f, 0f), a * 0.78f, h * 0.018f, default, 18, 6);
                c.Toro("acero_oscuro", new Vector3(0f, h * 0.41f, 0f), a * 0.84f, h * 0.018f, default, 18, 6);
                c.Cilindro("acero_oscuro", new Vector3(0f, h * 0.46f, 0f), a * 0.74f, h * 0.04f, default, 14);
                Flores(c, flor, color, Vector3.up * h * 0.47f, a * 0.85f, z * 0.85f, h * 0.53f, 40, true, 2);
            }
            else   // espaldera
            {
                c.Caja("madera_oscura", new Vector3(0f, h * 0.11f, 0f), new Vector3(a * 2f, h * 0.22f, z * 2f), 0.03f);
                for (int i = 0; i < 4; i++) c.Caja("madera", new Vector3(-a * 0.9f + i * a * 0.6f, h * 0.58f, -z * 0.7f), new Vector3(a * 0.07f, h * 0.82f, z * 0.15f), 0.008f);
                for (int i = 0; i < 4; i++) c.Caja("madera", new Vector3(0f, h * (0.38f + i * 0.19f), -z * 0.7f), new Vector3(a * 1.95f, h * 0.03f, z * 0.18f), 0.006f);
                for (int i = 0; i < 4; i++) Flores(c, flor, color, new Vector3(-a * 0.66f + i * a * 0.44f, h * 0.21f, z * 0.1f), a * 0.2f, z * 0.7f, h * (0.35f + (i % 2) * 0.3f), 10, false, 10 + i);
            }
        }

        // Tallos y hojas en una sola malla, cabezas en otra.
        static void Flores(ConstructorGeo c, string tipo, string color, Vector3 centro, float rx, float rz, float alto, int n, bool redondo, int clave)
        {
            var az = c.Azar(clave);
            n = Mathf.Max(5, Mathf.RoundToInt(n * (tipo == "mata" ? 0.6f : 0.68f)));
            var verde = new Forma { DosCaras = true, Curva = true };
            var cabezas = new Forma { Curva = true };
            int cols = Mathf.Max(1, Mathf.RoundToInt(Mathf.Sqrt(n * rx / Mathf.Max(0.02f, rz)))), filas = Mathf.Max(1, Mathf.CeilToInt(n / (float)cols));
            float s = Mathf.Clamp(alto * 0.16f, 0.035f, 0.09f);
            for (int i = 0; i < n; i++)
            {
                Vector3 b;
                if (redondo) { float r = Mathf.Sqrt((i + 0.5f) / n), g = i * 2.39996f; b = new Vector3(Mathf.Cos(g) * r * rx, 0f, Mathf.Sin(g) * r * rz); }
                else b = new Vector3(((i % cols + 0.5f) / cols * 2f - 1f) * rx, 0f, ((i / cols + 0.5f) / filas * 2f - 1f) * rz);
                b += centro;
                float al = alto * az.Azar(0.6f, 0.95f), dx = az.Azar(-0.1f, 0.1f) * alto, dz = az.Azar(-0.1f, 0.1f) * alto, ang = az.Azar(0f, 360f);
                if (c.Lod == 1 && i % 3 != 0) continue;
                if (c.Lod == 2 && i % 9 != 0) continue;
                float g2 = c.Lod == 0 ? 1f : c.Lod == 1 ? 1.6f : 2.4f;
                var p = b + new Vector3(dx, al, dz);
                Tira(verde, b - Vector3.up * 0.01f, p, 0.012f * g2);
                var d = G.Eje(Vector3.up, ang) * Vector3.forward;
                Tira(verde, b - Vector3.up * 0.01f, b + d * s * 1.5f * g2 + Vector3.up * al * 0.55f, s * 0.35f * g2);
                float t = s * g2;
                if (tipo == "tulipan") Copa(cabezas, p, t * 0.5f, t * 0.85f, t * 1.5f);
                else if (tipo == "espiga") Copa(cabezas, p - Vector3.up * al * 0.22f, t * 0.55f, t * 0.4f, al * 0.34f);
                else if (tipo == "margarita") Estrella(cabezas, p, t * 1.25f, ang, c.Lod == 0 ? 5 : 4);
                else for (int k = 0; k < 2; k++)
                {
                    var q = p + G.Eje(Vector3.up, ang + k * 180f) * Vector3.forward * t * 0.9f - Vector3.up * k * t * 0.25f;
                    Estrella(cabezas, q, t * 0.8f, ang + k * 40f, 4);
                }
            }
            c.Pieza(verde, "hoja");
            c.Pieza(cabezas, color);
        }

        // Cinta de dos caras que se afina hacia la punta.
        static void Tira(Forma f, Vector3 a, Vector3 b, float w)
        {
            var lado = Vector3.Cross(Vector3.up, b - a);
            lado = lado.sqrMagnitude < 1e-8f ? Vector3.right : lado.normalized;
            lado = (lado + Vector3.Cross(lado, Vector3.up) * 0.5f).normalized * w;
            for (int k = 0; k < 2; k++)
            {
                int i = f.P(a - lado); f.P(a + lado); f.P(b + lado * 0.3f); f.P(b - lado * 0.3f);
                if (k == 0) f.Cuad(i, i + 1, i + 2, i + 3); else f.Cuad(i, i + 3, i + 2, i + 1);
            }
        }

        static void Copa(Forma f, Vector3 p, float r0, float r1, float alto)
        {
            const int n = 5;
            var g = new Forma();
            int abajo = g.P(p - Vector3.up * alto * 0.1f), arriba = g.P(p + Vector3.up * alto * 0.75f);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                g.P(p + d * r0 + Vector3.up * alto * 0.15f); g.P(p + d * r1 + Vector3.up * alto);
            }
            for (int i = 0; i < n; i++)
            {
                int a = 2 + i * 2, b = 2 + (i + 1) % n * 2;
                g.Tri(abajo, a, b); g.Cuad(a, a + 1, b + 1, b); g.Tri(arriba, b + 1, a + 1);
            }
            f.Sumar(g.Orientar());
        }

        static void Estrella(Forma f, Vector3 p, float r, float giro, int puntas)
        {
            var g = new Forma();
            int top = g.P(p + Vector3.up * r * 0.45f), bot = g.P(p - Vector3.up * r * 0.25f), m = puntas * 2;
            for (int i = 0; i < m; i++)
            {
                float a = i * Mathf.PI / puntas + giro, q = i % 2 == 0 ? r : r * 0.45f;
                g.P(p + new Vector3(Mathf.Cos(a) * q, i % 2 == 0 ? r * 0.2f : 0f, Mathf.Sin(a) * q));
            }
            for (int i = 0; i < m; i++)
            {
                int u = 2 + i, v = 2 + (i + 1) % m;
                g.Tri(top, v, u); g.Tri(bot, u, v);
            }
            f.Sumar(g.Orientar());
        }
    }
}
