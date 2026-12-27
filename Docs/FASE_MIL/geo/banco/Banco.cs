// Banco sin Editor: mide familias de geometría con las mismas reglas que la prueba de Unity.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Mil.Geo.Modelo;
using SP.Mil.Geo.Pruebas;
using SP.Mil.Geo.Vista;
using UnityEngine;

static class Banco
{
    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string dir = args[0];
        int img = Array.IndexOf(args, "-img");
        var familias = args.Skip(1).Where((a, i) => !a.StartsWith("-") && i + 1 != img + 1).ToList();
        var archivos = familias.Count > 0 ? familias.Select(f => Path.Combine(dir, f + ".txt")) : Directory.GetFiles(dir, "*.txt").OrderBy(x => x);
        var cat = CatalogoGeo.Leer(archivos.Select(File.ReadAllText).ToList());
        foreach (var e in cat.Errores) Console.WriteLine("ERROR de datos: " + e);
        var reloj = System.Diagnostics.Stopwatch.StartNew();
        var m = MedicionGeo.MedirTodo(cat.Todos);
        bool detalle = familias.Count > 0 || args.Contains("-v");
        if (detalle)
            foreach (var x in m)
                Console.WriteLine($"{x.Id,-32} tris {x.Triangulos[0],5}/{x.Triangulos[1],4}/{x.Triangulos[2],4}  {x.Tam.x:0.0}x{x.Tam.y:0.0}x{x.Tam.z:0.0}  "
                    + (x.Fallas.Count > 0 ? "FALLA " + string.Join(" | ", x.Fallas) : x.Confundido != null ? "VARIANTE de " + x.Confundido : "ok"));
        var tris = m.Where(x => x.Cuenta).Select(x => x.Triangulos[0]).OrderBy(t => t).ToList();
        Console.WriteLine($"candidatos={m.Count} distintos={m.Count(x => x.Cuenta)} variantes={m.Count(x => x.Fallas.Count == 0 && x.Confundido != null)} fallan={m.Count(x => x.Fallas.Count > 0)} familias={m.Where(x => x.Cuenta).Select(x => x.Familia).Distinct().Count()} medianaTris={(tris.Count > 0 ? tris[tris.Count / 2] : 0)} ms={reloj.ElapsedMilliseconds}");
        if (args.Contains("-conteo")) File.WriteAllText(Path.Combine(dir, "..", "conteo_banco.txt"), MedicionGeo.TextoDeConteo(m));
        int k = Array.IndexOf(args, "-img");
        if (k >= 0) Hoja(cat.Todos, args[k + 1]);
        return 0;
    }

    // Vista 3/4 por software (z-buffer) para mirar la forma sin Unity. Escribe PPM.
    static void Hoja(IReadOnlyList<FichaGeo> fichas, string ruta)
    {
        const int C = 300, S = 2;
        int cols = 5, filas = (fichas.Count + cols - 1) / cols, W = cols * C, H = filas * C;
        var img = new byte[W * H * 3];
        var q = G.Euler(new Vector3(24f, -145f, 0f));
        Vector3 ade = q * Vector3.forward, der = q * Vector3.right, arr = q * Vector3.up, luz = (G.Euler(new Vector3(42f, -25f, 0f)) * Vector3.forward) * -1f;
        for (int n = 0; n < fichas.Count; n++)
        {
            ArmadoGeo a;
            try { a = ArmadoGeo.Construir(fichas[n], 1); } catch { continue; }
            var centro = (a.Min + a.Max) * 0.5f;
            float radio = Mathf.Max(0.01f, (a.Max - a.Min).magnitude * 0.5f), esc = C * S * 0.48f / radio;
            var z = new float[C * S * C * S]; var col = new Vector3[C * S * C * S];
            for (int i = 0; i < z.Length; i++) { z[i] = float.MaxValue; col[i] = new Vector3(0.10f, 0.12f, 0.16f); }
            var p = new Vector3[3]; var nn = new Vector3[3];
            foreach (var m in a.Lods[0])
            {
                var t = PaletaGeo.Tonos[m.Material];
                var basec = new Vector3(t.Color.r, t.Color.g, t.Color.b);
                for (int i = 0; i < m.T.Count; i += 3)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        var v = m.V[m.T[i + j]] - centro;
                        p[j] = new Vector3(C * S * 0.5f + Vector3.Dot(v, der) * esc, C * S * 0.5f - Vector3.Dot(v, arr) * esc, Vector3.Dot(v, ade));
                        nn[j] = m.N[m.T[i + j]];
                    }
                    float area = (p[1].x - p[0].x) * (p[2].y - p[0].y) - (p[1].y - p[0].y) * (p[2].x - p[0].x);
                    if (Math.Abs(area) < 1e-6f) continue;
                    if (Vector3.Dot(Vector3.Cross(m.V[m.T[i + 1]] - m.V[m.T[i]], m.V[m.T[i + 2]] - m.V[m.T[i]]), ade) > 0f) continue;   // cara trasera, como en Unity
                    int x0 = Math.Max(0, (int)Math.Min(p[0].x, Math.Min(p[1].x, p[2].x))), x1 = Math.Min(C * S - 1, (int)Math.Max(p[0].x, Math.Max(p[1].x, p[2].x)) + 1);
                    int y0 = Math.Max(0, (int)Math.Min(p[0].y, Math.Min(p[1].y, p[2].y))), y1 = Math.Min(C * S - 1, (int)Math.Max(p[0].y, Math.Max(p[1].y, p[2].y)) + 1);
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                        {
                            float px = x + 0.5f, py = y + 0.5f;
                            float w0 = ((p[1].x - px) * (p[2].y - py) - (p[1].y - py) * (p[2].x - px)) / area;
                            float w1 = ((p[2].x - px) * (p[0].y - py) - (p[2].y - py) * (p[0].x - px)) / area;
                            float w2 = 1f - w0 - w1;
                            if (w0 < -1e-4f || w1 < -1e-4f || w2 < -1e-4f) continue;
                            float d = w0 * p[0].z + w1 * p[1].z + w2 * p[2].z;
                            int o = y * C * S + x;
                            if (d >= z[o]) continue;
                            z[o] = d;
                            var nor = (nn[0] * w0 + nn[1] * w1 + nn[2] * w2).normalized;
                            float l = 0.45f + 0.75f * Mathf.Max(0f, Vector3.Dot(nor, luz));
                            col[o] = basec * (t.Emision > 0f ? 1.3f : l);
                        }
                }
            }
            int ox = n % cols * C, oy = n / cols * C;
            for (int y = 0; y < C; y++)
                for (int x = 0; x < C; x++)
                {
                    var c = (col[y * S * C * S + x * S] + col[y * S * C * S + x * S + 1] + col[(y * S + 1) * C * S + x * S] + col[(y * S + 1) * C * S + x * S + 1]) * 0.25f;
                    if (x == 0 || y == 0) c = new Vector3(0.3f, 0.3f, 0.3f);
                    int o = ((oy + y) * W + ox + x) * 3;
                    img[o] = (byte)Mathf.Clamp(Mathf.Pow(c.x, 0.85f) * 255f, 0, 255); img[o + 1] = (byte)Mathf.Clamp(Mathf.Pow(c.y, 0.85f) * 255f, 0, 255); img[o + 2] = (byte)Mathf.Clamp(Mathf.Pow(c.z, 0.85f) * 255f, 0, 255);
                }
        }
        using var salida = File.Create(ruta);
        var cab = System.Text.Encoding.ASCII.GetBytes($"P6\n{W} {H}\n255\n");
        salida.Write(cab, 0, cab.Length); salida.Write(img, 0, img.Length);
    }
}
