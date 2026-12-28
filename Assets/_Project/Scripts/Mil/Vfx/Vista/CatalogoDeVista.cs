using System;
using System.Collections.Generic;
using UnityEngine;

// Tablas puras (sin llamadas al motor): capas de particulas, texturas por formula y mallas por codigo.
// Las usan la vista en juego y la medicion en CPU, asi que lo que se mide es lo que se dibuja.
namespace SP.Mil.Fx.Vista
{
    public readonly struct CapaFx
    {
        public readonly float Gravedad, Crece, MaxEnPantalla;
        public readonly bool Aditiva, Estirada, Propia;
        public readonly string Textura;
        public CapaFx(float gravedad, float crece, bool aditiva, bool estirada, float pantalla, string textura, bool propia)
        {
            Gravedad = gravedad; Crece = crece; Aditiva = aditiva; Estirada = estirada; MaxEnPantalla = pantalla; Textura = textura; Propia = propia;
        }
    }

    public static class CapasFx
    {
        // Las 12 primeras son las de SP.Vfx.Capa (mismos valores que VfxNucleo); el resto son nuevas, en NucleoMil.
        static readonly Dictionary<string, CapaFx> capas = new Dictionary<string, CapaFx>
        {
            { "Brillo", new CapaFx(0f, 0.6f, true, false, 0.14f, "", false) }, { "Chispa", new CapaFx(0.8f, 1f, true, true, 0.25f, "", false) },
            { "Fuego", new CapaFx(-0.12f, 1.7f, false, false, 0.2f, "", false) }, { "Humo", new CapaFx(-0.04f, 2.4f, false, false, 0.2f, "", false) },
            { "Polvo", new CapaFx(0.05f, 2.2f, false, false, 0.18f, "", false) }, { "Esquirla", new CapaFx(1.2f, 1f, false, false, 0.25f, "", false) },
            { "Gota", new CapaFx(1f, 1f, false, true, 0.25f, "", false) }, { "Copo", new CapaFx(0f, 1f, false, false, 0.25f, "", false) },
            { "Hoja", new CapaFx(0.06f, 1f, false, false, 0.25f, "", false) }, { "Estrella", new CapaFx(0f, 1f, true, false, 0.08f, "", false) },
            { "Cruz", new CapaFx(0f, 1f, false, false, 0.06f, "", false) }, { "Burbuja", new CapaFx(-0.1f, 1f, false, false, 0.08f, "", false) },

            { "Aro", new CapaFx(0f, 2f, true, false, 0.14f, "aro", true) }, { "Cuadro", new CapaFx(0.6f, 1f, false, false, 0.12f, "cuadro", true) },
            { "Triangulo", new CapaFx(0.4f, 1f, false, false, 0.12f, "triangulo", true) }, { "Luna", new CapaFx(0f, 1.3f, true, false, 0.14f, "luna", true) },
            { "Rombo", new CapaFx(0f, 0.8f, true, false, 0.1f, "rombo", true) }, { "Runa", new CapaFx(-0.05f, 1f, true, false, 0.1f, "runa", true) },
            { "Hexagono", new CapaFx(0f, 1.2f, true, false, 0.12f, "hexagono", true) }, { "Raya", new CapaFx(0f, 1f, true, true, 0.25f, "disco", true) },
            { "Niebla", new CapaFx(0f, 1.8f, false, false, 0.22f, "niebla", true) }, { "Pluma", new CapaFx(0.08f, 1f, false, false, 0.12f, "pluma", true) },
            { "Barro", new CapaFx(1.1f, 1.2f, false, false, 0.15f, "salpicadura", true) }, { "Destello", new CapaFx(0f, 1f, true, false, 0.12f, "destello", true) },
        };

        public static IEnumerable<string> Nombres => capas.Keys;
        public static bool Existe(string nombre) => capas.ContainsKey(nombre);
        public static CapaFx De(string nombre) => capas.TryGetValue(nombre, out var c) ? c : capas["Brillo"];
    }

    // Alfa de cada textura en u,v ∈ [-1,1]. 64x64 en juego.
    public static class FormulasDeTextura
    {
        static float Abs(float v) => v < 0f ? -v : v;
        static float R(float u, float v) => (float)Math.Sqrt(u * u + v * v);
        static float Ang(float u, float v) => (float)Math.Atan2(v, u);
        static float C01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        static float Sin(float v) => (float)Math.Sin(v);
        static float Ruido(float x, float y)
        {
            int xi = (int)Math.Floor(x), yi = (int)Math.Floor(y);
            float fx = x - xi, fy = y - yi;
            float H(int a, int b) { unchecked { uint h = (uint)(a * 374761393 + b * 668265263); h = (h ^ (h >> 13)) * 1274126177; return (h & 0xffff) / 65535f; } }
            float i = H(xi, yi) + (H(xi + 1, yi) - H(xi, yi)) * fx, s = H(xi, yi + 1) + (H(xi + 1, yi + 1) - H(xi, yi + 1)) * fx;
            return i + (s - i) * fy;
        }
        static float Segmento(float u, float v, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay, t = C01(((u - ax) * dx + (v - ay) * dy) / (dx * dx + dy * dy));
            return R(u - ax - dx * t, v - ay - dy * t);
        }

        static readonly Dictionary<string, Func<float, float, float>> formulas = new Dictionary<string, Func<float, float, float>>
        {
            { "disco", (u, v) => (1f - R(u, v)) * 1.8f },
            { "aro", (u, v) => 1f - Abs(R(u, v) - 0.72f) * 7f },
            { "cuadro", (u, v) => Abs(u) < 0.7f && Abs(v) < 0.7f ? 1f : 0f },
            { "triangulo", (u, v) => v > -0.7f && v < 0.8f - Abs(u) * 1.7f ? 1f : 0f },
            { "luna", (u, v) => Math.Min((1f - R(u, v)) * 4f, (R(u - 0.35f, v - 0.15f) - 0.7f) * 5f) },
            { "rombo", (u, v) => (1f - Abs(u) * 1.8f - Abs(v)) * 4f },
            { "runa", (u, v) => Math.Max(1f - Abs(R(u, v) - 0.8f) * 9f, 1f - Math.Min(Segmento(u, v, 0f, -0.55f, 0f, 0.55f), Math.Min(Segmento(u, v, 0f, 0.2f, 0.4f, 0.5f), Segmento(u, v, -0.4f, -0.3f, 0.35f, 0.05f))) * 10f) },
            { "hexagono", (u, v) => 1f - Abs(Math.Max(Abs(u) * 0.866f + Abs(v) * 0.5f, Abs(v)) - 0.72f) * 8f },
            { "niebla", (u, v) => (1f - R(u, v)) * (0.25f + Ruido(u * 3f + 9f, v * 3f + 4f)) },
            { "pluma", (u, v) => (1f - (u * u * 9f + v * v * 1.1f)) * 3f * (0.6f + 0.4f * Abs(Sin(v * 14f + Abs(u) * 9f))) },
            { "salpicadura", (u, v) => (0.55f + 0.3f * Ruido(Ang(u, v) * 3f + 11f, 2f) - R(u, v)) * 5f },
            { "destello", (u, v) => Math.Max((1f - R(u, v) * 2.5f), (1f - Abs(u) * 12f) * (1f - Abs(v))) + Math.Max(0f, (1f - Abs(v) * 12f) * (1f - Abs(u))) },
            // sellos de suelo
            { "crater", (u, v) => { float r = R(u, v) + (Ruido(u * 4f, v * 4f) - 0.5f) * 0.25f; return Math.Max((0.45f - r) * 4f, 1f - Abs(r - 0.68f) * 7f); } },
            { "quemadura", (u, v) => (1f - R(u, v) - (Ruido(u * 3.5f + 3f, v * 3.5f) - 0.5f) * 0.8f) * 1.6f },
            { "grieta", (u, v) => { float a = Ang(u, v), r = R(u, v), d = Abs(Sin(a * 3.5f + (Ruido(r * 5f, a * 2f) - 0.5f) * 1.6f)); return r < 0.95f ? (0.16f - d * (0.3f + r)) * 9f : 0f; } },
            { "runa_suelo", (u, v) => { float r = R(u, v), a = Ang(u, v); return Math.Max(Math.Max(1f - Abs(r - 0.9f) * 14f, 1f - Abs(r - 0.6f) * 14f), r > 0.62f && r < 0.88f && Sin(a * 12f) > 0.6f ? 1f : (r < 0.6f && Abs(Sin(a * 2.5f)) < 0.09f ? 1f : 0f)); } },
            { "charco", (u, v) => (0.75f + 0.35f * (Ruido(Ang(u, v) * 2f + 5f, 7f) - 0.5f) - R(u, v)) * 6f },
            { "aro_suelo", (u, v) => 1f - Abs(R(u, v) - 0.85f) * 9f },
            { "reticula", (u, v) => { float r = R(u, v); return Math.Max(1f - Abs(r - 0.75f) * 14f, (Abs(u) < 0.05f || Abs(v) < 0.05f) && r > 0.45f && r < 0.98f ? 1f : 0f); } },
            { "flecha", (u, v) => (v > 0f && v < 0.9f - Abs(u) * 1.4f) || (v <= 0f && v > -0.85f && Abs(u) < 0.2f) ? 1f : 0f },
            { "cruz_suelo", (u, v) => Math.Min(Abs(u - v), Abs(u + v)) < 0.18f && R(u, v) < 0.95f ? 1f : 0f },
            { "panal", (u, v) => { float x = u * 3f, y = v * 3f / 0.866f; int f = (int)Math.Floor(y); float fx = Abs(x + (f & 1) * 0.5f - (float)Math.Floor(x + (f & 1) * 0.5f) - 0.5f), fy = Abs(y - f - 0.5f); return R(u, v) < 0.95f && Math.Max(fx, fy) > 0.38f ? 1f : 0f; } },
            { "espiral_suelo", (u, v) => { float r = R(u, v); return r < 0.95f ? (Sin(Ang(u, v) * 3f + r * 11f) - 0.6f) * 3f : 0f; } },
            { "huella", (u, v) => Math.Max((1f - R(u * 2.2f, (v + 0.25f) * 1.6f)) * 5f, (1f - R(u * 2.4f, (v - 0.55f) * 2.6f)) * 5f) },
        };

        public static IEnumerable<string> Nombres => formulas.Keys;
        public static bool Existe(string nombre) => formulas.ContainsKey(nombre);
        public static float Alfa(string nombre, float u, float v) => C01((formulas.TryGetValue(nombre, out var f) ? f : formulas["disco"])(u, v));
    }

    // Mallas de ancho 1 (x, z de -0.5 a 0.5) y alto 1. Vertices con alfa propio.
    public sealed class DatosDeMalla
    {
        public readonly List<Vector3> V = new List<Vector3>();
        public readonly List<float> A = new List<float>();
        public readonly List<int> T = new List<int>();
    }

    public static class FormulasDeMalla
    {
        static readonly Dictionary<string, DatosDeMalla> hechas = new Dictionary<string, DatosDeMalla>();
        public static readonly string[] Nombres = { "esfera", "domo", "toro", "columna", "cono", "embudo", "pinchos", "cubo", "tubo", "cristal", "piramide", "estrella", "espiral", "disco", "aspas", "jaula", "anillos", "hongo" };
        const float Tau = 6.2831853f;

        public static DatosDeMalla De(string nombre)
        {
            if (hechas.TryGetValue(nombre, out var d)) return d;
            d = new DatosDeMalla();
            switch (nombre)
            {
                case "esfera": Revolucion(d, 16, 10, k => { float a = (k - 0.5f) * 3.14159265f; return (Cos(a) * 0.5f, Sin(a) * 0.5f, 0.45f); }); break;
                case "domo": Revolucion(d, 18, 7, k => { float a = k * 1.5707963f; return (Cos(a) * 0.5f, Sin(a), 0.15f + 0.6f * (1f - k)); }); break;
                case "toro": Revolucion(d, 24, 8, k => (0.42f + 0.08f * Cos(k * Tau), 0.08f * Sin(k * Tau), 0.75f)); break;
                case "columna": Revolucion(d, 14, 5, k => (0.5f - 0.12f * k, k, 0.8f * (1f - k))); break;
                case "cono": Revolucion(d, 16, 4, k => (0.5f * (1f - k), k, 0.6f)); break;
                case "embudo": Revolucion(d, 18, 6, k => (0.06f + 0.44f * k * k, k, 0.55f)); break;
                case "tubo": Revolucion(d, 24, 2, k => (0.5f, k * 0.25f, 0.8f * (1f - k))); break;
                case "disco": Revolucion(d, 24, 3, k => (0.5f * k, 0.02f, 0.25f + 0.6f * k)); break;
                case "hongo": Revolucion(d, 18, 12, k => k < 0.5f ? (0.12f + 0.04f * k, k * 1.2f, 0.7f) : (0.5f * Sin((k - 0.5f) * 2f * 3.14159265f) + 0.1f * (1f - k), 0.6f + 0.4f * (k - 0.5f) * 2f, 0.6f)); break;
                case "cristal": Revolucion(d, 6, 3, k => (k < 0.25f ? k : k < 0.5f ? 0.25f : 0.25f * (1f - (k - 0.5f) * 2f), k, 0.8f)); break;
                case "piramide": Revolucion(d, 4, 3, k => (0.5f * (1f - k), k, 0.7f)); break;
                case "cubo": Revolucion(d, 4, 4, k => (k < 0.34f ? 0.7f * k * 3f : k < 0.67f ? 0.7f : 0.7f * (1f - k) * 3f, k < 0.34f ? 0f : k < 0.67f ? (k - 0.34f) * 3f : 1f, 0.55f)); break;
                case "pinchos": for (int i = 0; i < 9; i++) { float a = i * 2.39996f, r = i == 0 ? 0f : 0.16f + 0.3f * (i / 9f); Pincho(d, new Vector3(Cos(a) * r, 0f, Sin(a) * r), new Vector3(Cos(a) * r * 1.6f, 1f - i * 0.07f, Sin(a) * r * 1.6f), 0.08f); } break;
                case "estrella": for (int i = 0; i < 12; i++) { float y = 1f - 2f * (i + 0.5f) / 12f, rr = (float)Math.Sqrt(1f - y * y), a = i * 2.39996f; Pincho(d, Vector3.zero, new Vector3(Cos(a) * rr, y, Sin(a) * rr) * 0.5f, 0.06f); } break;
                case "espiral": for (int i = 0; i < 40; i++) { float k = i / 40f, a = k * Tau * 3f; Pincho(d, new Vector3(Cos(a), 0f, Sin(a)) * (0.5f - 0.35f * k) + new Vector3(0f, k, 0f), new Vector3(Cos(a + 0.5f), 0f, Sin(a + 0.5f)) * (0.5f - 0.35f * (k + 0.025f)) + new Vector3(0f, k + 0.025f, 0f), 0.04f); } break;
                case "aspas": for (int i = 0; i < 4; i++) { float a = i * Tau / 4f; Pincho(d, new Vector3(0f, 0.5f, 0f), new Vector3(Cos(a) * 0.5f, 0.5f, Sin(a) * 0.5f), 0.1f); } break;
                case "jaula": for (int i = 0; i < 8; i++) { float a = i * Tau / 8f; var p = new Vector3(Cos(a) * 0.5f, 0f, Sin(a) * 0.5f); Pincho(d, p, p + new Vector3(0f, 1f, 0f), 0.03f); var q = new Vector3(Cos(a + Tau / 8f) * 0.5f, 1f, Sin(a + Tau / 8f) * 0.5f); Pincho(d, p + new Vector3(0f, 1f, 0f), q, 0.03f); } break;
                case "anillos": for (int j = 0; j < 3; j++) { float y = 0.15f + j * 0.35f, r = 0.5f - j * 0.12f; for (int i = 0; i < 14; i++) { float a = i * Tau / 14f, b = a + Tau / 14f; Pincho(d, new Vector3(Cos(a) * r, y, Sin(a) * r), new Vector3(Cos(b) * r, y, Sin(b) * r), 0.03f); } } break;
                default: return De("esfera");
            }
            hechas[nombre] = d;
            return d;
        }

        static float Cos(float a) => (float)Math.Cos(a);
        static float Sin(float a) => (float)Math.Sin(a);

        static void Revolucion(DatosDeMalla d, int lados, int pisos, Func<float, (float radio, float y, float alfa)> perfil)
        {
            int b = d.V.Count;
            for (int p = 0; p <= pisos; p++)
            {
                var (r, y, a) = perfil(p / (float)pisos);
                for (int g = 0; g <= lados; g++)
                {
                    float t = g * Tau / lados;
                    d.V.Add(new Vector3(Cos(t) * r, y, Sin(t) * r));
                    d.A.Add(a * (g % 4 == 0 ? 1f : 0.7f));
                }
            }
            for (int p = 0; p < pisos; p++)
                for (int g = 0; g < lados; g++)
                {
                    int i = b + p * (lados + 1) + g, j = i + lados + 1;
                    d.T.Add(i); d.T.Add(j); d.T.Add(i + 1); d.T.Add(i + 1); d.T.Add(j); d.T.Add(j + 1);
                }
        }

        // Huso fino de 'desde' a 'hasta'.
        static void Pincho(DatosDeMalla d, Vector3 desde, Vector3 hasta, float grosor)
        {
            var eje = hasta - desde;
            var x = Vector3.Cross(eje, Mathf.Abs(eje.normalized.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f)).normalized * grosor;
            var z = Vector3.Cross(x, eje).normalized * grosor;
            int b = d.V.Count;
            d.V.Add(desde + x); d.V.Add(desde + z); d.V.Add(desde - x); d.V.Add(desde - z); d.V.Add(hasta);
            for (int i = 0; i < 4; i++) d.A.Add(0.8f);
            d.A.Add(0.5f);
            for (int i = 0; i < 4; i++) { d.T.Add(b + i); d.T.Add(b + (i + 1) % 4); d.T.Add(b + 4); }
        }
    }
}
