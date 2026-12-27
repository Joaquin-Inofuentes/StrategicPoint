using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using SP.Mil.Geo.Modelo;
using SP.Mil.Geo.Vista;
using UnityEngine;

namespace SP.Mil.Geo.Pruebas
{
    // Distinción (PLAN_FASE_MIL §3) y calidad (§4) medidas en CPU. Puro: lo usan las pruebas de Unity y el banco.
    public sealed class Descriptor
    {
        public const int Lado = 64;
        public const float IoUMaximo = 0.85f, ProfundidadMinima = 0.03f;   // congelados desde el piloto
        public readonly ulong[][] Mascara = { new ulong[64], new ulong[64], new ulong[64] };
        public readonly float[][] Hondo = { new float[4096], new float[4096], new float[4096] };

        public static Descriptor De(ArmadoGeo a)
        {
            var d = new Descriptor();
            var centro = (a.Min + a.Max) * 0.5f;
            var tam = a.Max - a.Min;
            float mayor = Mathf.Max(0.001f, tam.x, tam.y, tam.z);
            for (int v = 0; v < 3; v++) for (int i = 0; i < 4096; i++) d.Hondo[v][i] = float.MaxValue;
            var q = new Vector3[3];
            foreach (var s in a.Lods[0])
                for (int i = 0; i < s.T.Count; i += 3)
                {
                    for (int k = 0; k < 3; k++) q[k] = (s.V[s.T[i + k]] - centro) / mayor + Vector3.one * 0.5f;   // cubo unidad
                    d.Raster(0, q[0].x, q[0].y, q[0].z, q[1].x, q[1].y, q[1].z, q[2].x, q[2].y, q[2].z);            // frente
                    d.Raster(1, q[0].z, q[0].y, q[0].x, q[1].z, q[1].y, q[1].x, q[2].z, q[2].y, q[2].x);            // perfil
                    d.Raster(2, q[0].x, q[0].z, 1f - q[0].y, q[1].x, q[1].z, 1f - q[1].y, q[2].x, q[2].z, 1f - q[2].y);   // planta
                }
            return d;
        }

        void Raster(int v, float ax, float ay, float az, float bx, float by, float bz, float cx, float cy, float cz)
        {
            ax *= Lado; ay *= Lado; bx *= Lado; by *= Lado; cx *= Lado; cy *= Lado;
            float area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
            if (Math.Abs(area) < 1e-6f) return;
            int x0 = Math.Max(0, (int)Math.Floor(Math.Min(ax, Math.Min(bx, cx)))), x1 = Math.Min(Lado - 1, (int)Math.Floor(Math.Max(ax, Math.Max(bx, cx))));
            int y0 = Math.Max(0, (int)Math.Floor(Math.Min(ay, Math.Min(by, cy)))), y1 = Math.Min(Lado - 1, (int)Math.Floor(Math.Max(ay, Math.Max(by, cy))));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float w0 = ((bx - px) * (cy - py) - (by - py) * (cx - px)) / area;
                    float w1 = ((cx - px) * (ay - py) - (cy - py) * (ax - px)) / area;
                    float w2 = 1f - w0 - w1;
                    if (w0 < -1e-4f || w1 < -1e-4f || w2 < -1e-4f) continue;
                    float z = w0 * az + w1 * bz + w2 * cz;
                    int p = y * Lado + x;
                    Mascara[v][y] |= 1UL << x;
                    if (z < Hondo[v][p]) Hondo[v][p] = z;
                }
        }

        static int Unos(ulong x)
        {
            x -= (x >> 1) & 0x5555555555555555UL;
            x = (x & 0x3333333333333333UL) + ((x >> 2) & 0x3333333333333333UL);
            return (int)((((x + (x >> 4)) & 0x0F0F0F0F0F0F0F0FUL) * 0x0101010101010101UL) >> 56);
        }

        // Se confunden si en las TRES vistas la superposición pasa 0,85 y la profundidad difiere menos de 3 %.
        public static bool SeConfunden(Descriptor a, Descriptor b)
        {
            for (int v = 0; v < 3; v++)
            {
                int i = 0, u = 0;
                for (int y = 0; y < Lado; y++) { i += Unos(a.Mascara[v][y] & b.Mascara[v][y]); u += Unos(a.Mascara[v][y] | b.Mascara[v][y]); }
                if (u > 0 && i <= IoUMaximo * u) return false;
            }
            for (int v = 0; v < 3; v++)
            {
                double suma = 0; int n = 0;
                for (int p = 0; p < 4096; p++)
                    if (a.Hondo[v][p] != float.MaxValue && b.Hondo[v][p] != float.MaxValue) { suma += Math.Abs(a.Hondo[v][p] - b.Hondo[v][p]); n++; }
                if (n > 0 && suma / n >= ProfundidadMinima) return false;
            }
            return true;
        }
    }

    public sealed class Medida
    {
        public string Id, Familia, Confundido;          // Confundido: id con el que se confunde (variante)
        public readonly List<string> Fallas = new List<string>();   // "REGLA: motivo"
        public int[] Triangulos = new int[3];
        public Vector3 Tam;
        public Descriptor Descriptor;
        public bool Cuenta => Fallas.Count == 0 && Confundido == null;
    }

    public static class MedicionGeo
    {
        public static (int min, int max) Presupuesto(ClaseGeo c)
        {
            switch (c)
            {
                case ClaseGeo.Prop: return (150, 1500);
                case ClaseGeo.Vegetacion: return (150, 2500);
                case ClaseGeo.Roca: return (150, 2000);
                case ClaseGeo.Modular: return (300, 4000);
                default: return (500, 6000);
            }
        }

        static bool Finito(Vector3 v) => !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z));

        public static Medida Medir(FichaGeo f)
        {
            var m = new Medida { Id = f.Id, Familia = f.Familia };
            ArmadoGeo a;
            try { a = ArmadoGeo.Construir(f); }
            catch (Exception e) { m.Fallas.Add("INST: " + e.GetType().Name + " " + e.Message.Split('\n')[0]); return m; }
            m.Triangulos = a.Triangulos; m.Tam = a.Max - a.Min;
            var (min, max) = Presupuesto(f.Clase);
            if (a.Triangulos[0] < min || a.Triangulos[0] > max) m.Fallas.Add($"TOPE: {a.Triangulos[0]} triángulos, {f.Clase} admite {min}-{max}");
            if (a.Lods[0].Count > 4) m.Fallas.Add($"TOPE: {a.Lods[0].Count} materiales (máx. 4)");
            if (a.Triangulos[1] > a.Triangulos[0] * 0.5f) m.Fallas.Add($"NIVEL: LOD1 {a.Triangulos[1]}/{a.Triangulos[0]} pasa 50 %");
            if (a.Triangulos[2] > a.Triangulos[0] * 0.2f) m.Fallas.Add($"NIVEL: LOD2 {a.Triangulos[2]}/{a.Triangulos[0]} pasa 20 %");
            if (!a.Curva) m.Fallas.Add("NIVEL: sin rasgo curvo ni biselado");
            if (a.Piezas < 3 && a.TriangulosDeDetalle < a.Triangulos[0] * 0.2f) m.Fallas.Add("NIVEL: sin detalle secundario (menos de 3 piezas y <20 % en detalle)");
            foreach (var lod in a.Lods)
                foreach (var s in lod)
                    for (int i = 0; i < s.V.Count; i++)
                        if (!Finito(s.V[i]) || !Finito(s.N[i]) || s.N[i].sqrMagnitude < 0.5f) { m.Fallas.Add("NORMALES: valor no finito o normal nula"); goto fin; }
            fin:
            float mayor = Mathf.Max(m.Tam.x, m.Tam.y, m.Tam.z), menor = Mathf.Min(m.Tam.x, m.Tam.y, m.Tam.z);
            if (!(mayor <= 40f) || !(menor >= 0.02f)) m.Fallas.Add($"TOPE: tamaño fuera de rango ({m.Tam.x:0.##}x{m.Tam.y:0.##}x{m.Tam.z:0.##} m)");
            if (a.Colisiones.Count > 3) m.Fallas.Add($"COLISION: {a.Colisiones.Count} primitivas (máx. 3)");
            if (f.Solida && a.Colisiones.Count == 0) m.Fallas.Add("COLISION: sólida sin colisionador");
            if (a.Colisiones.Any(k => !Finito(k.Centro) || !Finito(k.Tam) || k.Tam.x <= 0 || k.Tam.y <= 0 || k.Tam.z <= 0)) m.Fallas.Add("COLISION: primitiva degenerada");
            if (a.PiezasSueltas > 0) m.Fallas.Add($"FLOTA: {a.PiezasSueltas} piezas sueltas en el aire");
            m.Descriptor = Descriptor.De(a);
            return m;
        }

        // Compara en orden de id contra todos los anteriores que sí cuentan. Firma repetida o sin cambio E = variante.
        public static List<Medida> MedirTodo(IReadOnlyList<FichaGeo> fichas, Action<int> avance = null)
        {
            var r = new List<Medida>(fichas.Count);
            var firmas = new Dictionary<string, string>(StringComparer.Ordinal);
            var cuentan = new List<Medida>();
            var porFamilia = new Dictionary<string, int>();
            for (int i = 0; i < fichas.Count; i++)
            {
                var f = fichas[i];
                var m = Medir(f);
                r.Add(m);
                avance?.Invoke(i);
                if (firmas.TryGetValue(f.Firma, out var otro)) { m.Confundido = otro; continue; }
                firmas[f.Firma] = f.Id;
                if (m.Fallas.Count > 0) continue;
                foreach (var o in cuentan)
                    if (Descriptor.SeConfunden(m.Descriptor, o.Descriptor)) { m.Confundido = o.Id; break; }
                if (m.Confundido != null) continue;
                porFamilia.TryGetValue(f.Familia, out var n);
                if (n >= 15) { m.Fallas.Add("TOPE: la familia ya tiene 15"); continue; }
                porFamilia[f.Familia] = n + 1;
                cuentan.Add(m);
            }
            return r;
        }

        public static string TextoDeConteo(IReadOnlyList<Medida> m)
        {
            var s = new StringBuilder("# Lo escribe MIL-GEO-CONTEO con -escribirConteo. No editar a mano.\n");
            s.Append("distintos=").Append(m.Count(x => x.Cuenta)).Append('\n');
            s.Append("total=").Append(m.Count).Append('\n');
            s.Append("familias=").Append(m.Where(x => x.Cuenta).Select(x => x.Familia).Distinct().Count()).Append('\n');
            foreach (var x in m)
                if (x.Fallas.Count > 0) s.Append("falla ").Append(x.Id).Append(": ").Append(x.Fallas[0].Replace('\n', ' ')).Append('\n');
                else if (x.Confundido != null) s.Append("variante ").Append(x.Id).Append(": ").Append(x.Confundido).Append('\n');
            return s.ToString();
        }
    }
}
