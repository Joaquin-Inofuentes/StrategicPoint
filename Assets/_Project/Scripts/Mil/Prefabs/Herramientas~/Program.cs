// previsualizar [--familias a,b] [--png salida.png] [--detalle] [--contra-todo] [--activado | --roto]
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEngine;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

static class Program
{
    static int estadoDibujado;   // --estado: 1 = activado, 2 = roto (restos visibles)
    static int Main(string[] args)
    {
        estadoDibujado = Array.IndexOf(args, "--activado") >= 0 ? 1 : Array.IndexOf(args, "--roto") >= 0 ? 2 : 0;
        string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        var raiz = Arg("--fichas");
        var soloF = Arg("--familias")?.Split(',').ToHashSet();
        var archivos = Directory.GetFiles(raiz, "*.txt").ToDictionary(Path.GetFileNameWithoutExtension, File.ReadAllText);
        var cat = new CatalogoDePiezas(archivos);
        foreach (var e in cat.Errores) if (soloF == null || soloF.Any(f => e.StartsWith(f))) Console.WriteLine("LECTURA " + e);
        var fichas = cat.Todos.Where(f => soloF == null || soloF.Contains(f.Familia)).ToList();
        if (fichas.Count == 0) { Console.WriteLine("sin fichas para esas familias"); return 1; }
        if (soloF != null) foreach (var f in soloF) if (!RegistroDeFamilias.Todas.ContainsKey(f)) Console.WriteLine("SIN CLASE de familia: " + f);

        var conteo = Conteo.Medir(args.Contains("--contra-todo") ? cat.Todos : fichas);
        Console.WriteLine($"candidatos={conteo.Candidatos} distintos={conteo.Distintos} variantes={conteo.Variantes.Count} fallan={conteo.Fallan.Count} familias={conteo.Familias}");
        bool Mia(string id) => soloF == null || soloF.Contains(id.Substring(0, id.LastIndexOf('-')));
        foreach (var v in conteo.Variantes.Where(v => Mia(v.id) || Mia(v.con))) Console.WriteLine($"  variante {v.id} se confunde con {v.con}");
        foreach (var v in conteo.Fallan.Where(v => Mia(v.id))) Console.WriteLine($"  FALLA {v.id}: {v.motivo}");

        if (args.Contains("--caras"))
        {
            var malas = new List<(string id, float pct)>();
            foreach (var f in fichas) { var p = RegistroDeFamilias.Planear(f); if (p != null) malas.Add((f.Id, Invertidas(p))); }
            foreach (var m in malas.Where(m => m.pct > 1.5f).OrderByDescending(m => m.pct)) Console.WriteLine($"  CARAS {m.id}: {m.pct:0.0}% de pixeles muestran una cara invertida");
            Console.WriteLine($"caras: {malas.Count(m => m.pct > 1.5f)} piezas con mas de 1.5% invertido, {malas.Count(m => m.pct > 10f)} con mas de 10%");
        }
        var png = Arg("--png");
        if (png != null) Dibujar(png, fichas);
        if (args.Contains("--detalle"))
            foreach (var f in fichas)
            {
                var p = RegistroDeFamilias.Planear(f); if (p == null) continue;
                p.Limites(out var a, out var b); var t = b - a;
                Console.WriteLine($"  {f.Id}: tris={p.Triangulos} colores={p.Materiales().Count} grupos={p.Grupos.Count} tam={t.x:0.00}x{t.y:0.00}x{t.z:0.00}");
            }
        return conteo.Fallan.Count == 0 ? 0 : 2;
    }

    static readonly Dictionary<Mat, (int r, int g, int b)> Colores = new Dictionary<Mat, (int, int, int)>
    {
        { Mat.Metal, (0x6b, 0x70, 0x76) }, { Mat.MetalOscuro, (0x34, 0x37, 0x3d) }, { Mat.Acero, (0x9a, 0xa0, 0xa6) }, { Mat.Laton, (0xb5, 0x8a, 0x35) },
        { Mat.Goma, (0x22, 0x22, 0x26) }, { Mat.Madera, (0x8a, 0x5a, 0x2e) }, { Mat.MaderaOscura, (0x4c, 0x2f, 0x1a) }, { Mat.Oliva, (0x4d, 0x57, 0x2b) },
        { Mat.Arena, (0xb3, 0x9a, 0x6a) }, { Mat.Gris, (0x7d, 0x80, 0x82) }, { Mat.Blanco, (0xdc, 0xdc, 0xd6) }, { Mat.Negro, (0x18, 0x19, 0x1c) },
        { Mat.Rojo, (0xa8, 0x24, 0x1c) }, { Mat.Azul, (0x23, 0x55, 0x8f) }, { Mat.Amarillo, (0xd6, 0xa8, 0x14) }, { Mat.Naranja, (0xd0, 0x62, 0x14) },
        { Mat.Verde, (0x2f, 0x7a, 0x3a) }, { Mat.Vidrio, (0x6f, 0x96, 0xaa) }, { Mat.Hormigon, (0x9b, 0x97, 0x8e) }, { Mat.Tela, (0x6a, 0x68, 0x4a) },
        { Mat.Cuero, (0x5d, 0x3f, 0x2a) }, { Mat.LuzVerde, (0x40, 0xff, 0x90) }, { Mat.LuzRoja, (0xff, 0x40, 0x30) }, { Mat.LuzAmbar, (0xff, 0xc0, 0x30) }, { Mat.LuzCian, (0x50, 0xe0, 0xff) }
    };

    // Hoja de contactos: por pieza, vista 3/4 grande + perfil chico. 6 columnas.
    static void Dibujar(string ruta, List<FichaDePieza> fichas)
    {
        const int celda = 320, cols = 5;
        int filas = (fichas.Count + cols - 1) / cols, w = cols * celda, h = Math.Max(1, filas) * celda;
        var rgb = new byte[w * h * 3];
        for (int i = 0; i < rgb.Length; i += 3) { rgb[i] = 58; rgb[i + 1] = 62; rgb[i + 2] = 70; }
        for (int n = 0; n < fichas.Count; n++)
        {
            var f = fichas[n]; PlanoDePieza p;
            try { p = RegistroDeFamilias.Planear(f); } catch (Exception e) { Console.WriteLine(f.Id + " " + e.Message); continue; }
            if (p == null) continue;
            int ox = n % cols * celda, oy = n / cols * celda;
            Vista(rgb, w, p, f, ox, oy + 14, celda, celda * 2 / 3 - 14, Quaternion.Euler(-24f, 0, 0) * Quaternion.Euler(0, -125f, 0));
            Vista(rgb, w, p, f, ox, oy + celda * 2 / 3, celda / 2, celda / 3, Quaternion.Euler(0, -90f, 0));
            Vista(rgb, w, p, f, ox + celda / 2, oy + celda * 2 / 3, celda / 2, celda / 3, Quaternion.Euler(0, 180f, 0));
            Texto(rgb, w, ox + 4, oy + 3, f.Id);
            for (int i = 0; i < celda; i++) { Pixel(rgb, w, ox + i, oy, 120, 126, 136); Pixel(rgb, w, ox, oy + i, 120, 126, 136); }
        }
        GuardarPng(ruta, rgb, w, h);
        Console.WriteLine("png: " + ruta);
    }

    static void Vista(byte[] rgb, int w, PlanoDePieza p, FichaDePieza f, int ox, int oy, int an, int al, Quaternion q)
    {
        var tris = new List<(Vector3 a, Vector3 b, Vector3 c, (int r, int g, int b) col)>();
        var min = new Vector3(1e9f, 1e9f, 1e9f); var max = -min;
        foreach (var g in p.Grupos)
        {
            if (!Visible(g)) continue;
            foreach (var kv in g.PorMaterial)
            {
                var m = (Mat)kv.Key;
                if (m == Mat.Acento) m = Enum.TryParse(f.Paleta, out Mat x) && x != Mat.Acento ? x : Mat.Oliva;
                var col = Colores[m]; var v = kv.Value;
                for (int i = 0; i + 2 < v.T.Count; i += 3)
                {
                    Vector3 a = q * Pose(g, v.V[v.T[i]]), b = q * Pose(g, v.V[v.T[i + 1]]), c = q * Pose(g, v.V[v.T[i + 2]]);
                    tris.Add((a, b, c, col));
                    min = Vector3.Min(min, Vector3.Min(a, Vector3.Min(b, c))); max = Vector3.Max(max, Vector3.Max(a, Vector3.Max(b, c)));
                }
            }
        }
        float s = Math.Min((an - 10) / Math.Max(0.001f, max.x - min.x), (al - 10) / Math.Max(0.001f, max.y - min.y));
        var z = new float[an * al]; for (int i = 0; i < z.Length; i++) z[i] = 1e9f;
        var luz = new Vector3(-0.4f, 0.75f, -0.55f).normalized;
        foreach (var t in tris)
        {
            var nor = Vector3.Cross(t.b - t.a, t.c - t.a).normalized;
            if (nor.z > 0.001f) continue;   // Unity no dibuja caras traseras
            float k = 0.45f + 0.65f * Math.Max(0f, Vector3.Dot(nor, luz));
            Vector3 P(Vector3 v) => new Vector3(an * 0.5f + (v.x - (min.x + max.x) * 0.5f) * s, al * 0.5f - (v.y - (min.y + max.y) * 0.5f) * s, v.z);
            Vector3 a = P(t.a), b = P(t.b), c = P(t.c);
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Math.Abs(area) < 1e-5f) continue;
            int x0 = Math.Max(0, (int)Math.Min(a.x, Math.Min(b.x, c.x))), x1 = Math.Min(an - 1, (int)Math.Max(a.x, Math.Max(b.x, c.x)) + 1);
            int y0 = Math.Max(0, (int)Math.Min(a.y, Math.Min(b.y, c.y))), y1 = Math.Min(al - 1, (int)Math.Max(a.y, Math.Max(b.y, c.y)) + 1);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float w0 = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area, w1 = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area, w2 = 1 - w0 - w1;
                    if (w0 < -0.001f || w1 < -0.001f || w2 < -0.001f) continue;
                    float d = w0 * a.z + w1 * b.z + w2 * c.z;
                    if (d >= z[y * an + x]) continue;
                    z[y * an + x] = d;
                    Pixel(rgb, w, ox + x, oy + y, (int)Math.Min(255, t.col.r * k + 8), (int)Math.Min(255, t.col.g * k + 8), (int)Math.Min(255, t.col.b * k + 8));
                }
        }
    }

    static bool Visible(Grupo g)
    {
        for (var x = g; x != null; x = x.Padre)
        {
            if (x.Movimiento == Mov.Dano && estadoDibujado != 2) return false;
            if (x.Movimiento == Mov.Muestra && estadoDibujado == 0) return false;
            if (x.Movimiento == Mov.Oculta && estadoDibujado != 0) return false;
        }
        return true;
    }

    // Misma pose que VistaPiezaMil.Estado con progreso 1 (aplicada de hijo a padre).
    static Vector3 Pose(Grupo g, Vector3 v)
    {
        if (estadoDibujado == 0) return v;
        for (var x = g; x != null; x = x.Padre)
        {
            if (x.Movimiento == Mov.Desliza) v += x.Eje.normalized * x.Cantidad;
            else if (x.Movimiento == Mov.Rota) v = x.Pivote + Quaternion.AngleAxis(x.Cantidad, x.Eje) * (v - x.Pivote);
        }
        return v;
    }

    // Porcentaje de pixeles (6 vistas) cuya cara mas cercana mira hacia atras: Unity no la dibuja y se ve un agujero.
    static float Invertidas(PlanoDePieza p)
    {
        const int L = 96; int total = 0, mal = 0;
        foreach (var q in new[] { Quaternion.Euler(0, 0, 0), Quaternion.Euler(0, 90f, 0), Quaternion.Euler(0, 180f, 0), Quaternion.Euler(0, 270f, 0), Quaternion.Euler(-90f, 0, 0), Quaternion.Euler(-35f, 0, 0) * Quaternion.Euler(0, 45f, 0) })
        {
            var z = new float[L * L]; var atras = new bool[L * L]; for (int i = 0; i < z.Length; i++) z[i] = 1e9f;
            p.Limites(out var a0, out var a1); var centro = (a0 + a1) * 0.5f; float e = Math.Max(0.001f, (a1 - a0).magnitude);
            foreach (var g in p.Grupos)
            {
                if (g.OcultoEnReposo) continue;
                foreach (var m in g.PorMaterial.Values)
                    for (int i = 0; i + 2 < m.T.Count; i += 3)
                    {
                        Vector3 P(int k) { var v = q * (m.V[m.T[i + k]] - centro) / e; return new Vector3((v.x + 0.5f) * (L - 1), (v.y + 0.5f) * (L - 1), v.z); }
                        Vector3 a = P(0), b = P(1), c = P(2);
                        float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
                        if (Math.Abs(area) < 1e-5f) continue;
                        bool trasera = Vector3.Cross(b - a, c - a).z > 0f;
                        int x0 = Math.Max(0, (int)Math.Min(a.x, Math.Min(b.x, c.x))), x1 = Math.Min(L - 1, (int)Math.Max(a.x, Math.Max(b.x, c.x)) + 1);
                        int y0 = Math.Max(0, (int)Math.Min(a.y, Math.Min(b.y, c.y))), y1 = Math.Min(L - 1, (int)Math.Max(a.y, Math.Max(b.y, c.y)) + 1);
                        for (int y = y0; y <= y1; y++)
                            for (int x = x0; x <= x1; x++)
                            {
                                float w0 = ((b.x - x) * (c.y - y) - (b.y - y) * (c.x - x)) / area, w1 = ((c.x - x) * (a.y - y) - (c.y - y) * (a.x - x)) / area, w2 = 1 - w0 - w1;
                                if (w0 < 0f || w1 < 0f || w2 < 0f) continue;
                                float d = w0 * a.z + w1 * b.z + w2 * c.z;
                                int k = y * L + x;
                                if (d < z[k] - 1e-5f) { z[k] = d; atras[k] = trasera; }
                                else if (d < z[k] + 1e-5f && !trasera) atras[k] = false;
                            }
                    }
            }
            for (int i = 0; i < z.Length; i++) if (z[i] < 1e8f) { total++; if (atras[i]) mal++; }
        }
        return total == 0 ? 0f : 100f * mal / total;
    }

    static void Pixel(byte[] rgb, int w, int x, int y, int r, int g, int b)
    {
        int i = (y * w + x) * 3; if (i < 0 || i + 2 >= rgb.Length) return;
        rgb[i] = (byte)r; rgb[i + 1] = (byte)g; rgb[i + 2] = (byte)b;
    }

    static readonly Dictionary<char, string> Fuente = new Dictionary<char, string>
    {
        {'a',"010101111101101"},{'b',"110101110101110"},{'c',"011100100100011"},{'d',"110101101101110"},{'e',"111100110100111"},{'f',"111100110100100"},{'g',"011100101101011"},
        {'h',"101101111101101"},{'i',"111010010010111"},{'j',"001001001101010"},{'k',"101101110101101"},{'l',"100100100100111"},{'m',"101111111101101"},{'n',"110101101101101"},
        {'o',"010101101101010"},{'p',"110101110100100"},{'q',"010101101111011"},{'r',"110101110101101"},{'s',"011100010001110"},{'t',"111010010010010"},{'u',"101101101101111"},
        {'v',"101101101101010"},{'w',"101101111111101"},{'x',"101101010101101"},{'y',"101101010010010"},{'z',"111001010100111"},{'-',"000000111000000"},{'_',"000000000000111"},
        {'0',"111101101101111"},{'1',"010110010010111"},{'2',"111001111100111"},{'3',"111001111001111"},{'4',"101101111001001"},{'5',"111100111001111"},{'6',"111100111101111"},
        {'7',"111001001001001"},{'8',"111101111101111"},{'9',"111101111001111"}
    };

    static void Texto(byte[] rgb, int w, int x, int y, string s)
    {
        foreach (var c in s.ToLowerInvariant())
        {
            if (Fuente.TryGetValue(c, out var bits))
                for (int i = 0; i < 15; i++) if (bits[i] == '1')
                    for (int dx = 0; dx < 2; dx++) for (int dy = 0; dy < 2; dy++) Pixel(rgb, w, x + i % 3 * 2 + dx, y + i / 3 * 2 + dy, 240, 240, 240);
            x += 8;
        }
    }

    static void GuardarPng(string ruta, byte[] rgb, int w, int h)
    {
        var crudo = new MemoryStream();
        for (int y = 0; y < h; y++) { crudo.WriteByte(0); crudo.Write(rgb, y * w * 3, w * 3); }
        var comp = new MemoryStream();
        using (var z = new ZLibStream(comp, CompressionLevel.Fastest, true)) z.Write(crudo.ToArray());
        var tabla = new uint[256];
        for (uint n = 0; n < 256; n++) { uint c = n; for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320u ^ (c >> 1) : c >> 1; tabla[n] = c; }
        using var f = File.Create(ruta);
        void BE(Stream s, uint v) { s.WriteByte((byte)(v >> 24)); s.WriteByte((byte)(v >> 16)); s.WriteByte((byte)(v >> 8)); s.WriteByte((byte)v); }
        void Bloque(string tipo, byte[] datos)
        {
            BE(f, (uint)datos.Length);
            var t = System.Text.Encoding.ASCII.GetBytes(tipo).Concat(datos).ToArray();
            f.Write(t);
            uint c = 0xffffffffu; foreach (var b in t) c = tabla[(c ^ b) & 0xff] ^ (c >> 8);
            BE(f, c ^ 0xffffffffu);
        }
        f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var ih = new MemoryStream(); BE(ih, (uint)w); BE(ih, (uint)h); ih.Write(new byte[] { 8, 2, 0, 0, 0 });
        Bloque("IHDR", ih.ToArray()); Bloque("IDAT", comp.ToArray()); Bloque("IEND", new byte[0]);
    }
}
