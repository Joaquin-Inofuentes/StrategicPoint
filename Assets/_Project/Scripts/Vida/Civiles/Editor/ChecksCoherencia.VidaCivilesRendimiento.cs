using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Vida.Gente;

namespace SP.EditorTools
{
    // Relativo, no solo el tope absoluto de TOT-REN: cada nivel con civiles de fabrica se compara contra el mismo nivel sin ellos
    // (pares medidos en una misma maquina) y su fila versionada contra la mediana anotada.
    public static partial class ChecksCoherencia
    {
        const string ParesDeCiviles = "Docs/FASE_TOTAL/sub/sub25_datos/rendimiento_unificada.tsv";
        const double EmpeoraMaximo = 1.15, P95DeCiviles = 16.0;

        static List<Dictionary<string, string>> TablaConNombres(string ruta)
        {
            var filas = File.Exists(ruta) ? File.ReadAllLines(ruta).Where(l => l.Length > 0 && !l.StartsWith("#")).Select(l => l.Split('\t')).ToList() : new List<string[]>();
            return filas.Skip(1).Where(f => f.Length == filas[0].Length)
                .Select(f => filas[0].Select((n, i) => (n, f[i])).ToDictionary(x => x.n, x => x.Item2)).ToList();
        }

        [Coherencia("VIDA-CIV-EMPEORA los niveles con civiles de fabrica cuestan 15 % o menos que sin ellos, p95 16 ms, y no empeoran")]
        static List<string> VidaCivEmpeora()
        {
            var f = new List<string>(); var inv = CultureInfo.InvariantCulture;
            var pares = TablaConNombres(ParesDeCiviles);
            var medicion = TablaConNombres(MedirEscenas.Versionada);
            double N(Dictionary<string, string> d, string k) => double.Parse(d[k], inv);
            double Mediana(IEnumerable<double> v) { var o = v.OrderBy(x => x).ToList(); return (o[(o.Count - 1) / 2] + o[o.Count / 2]) * 0.5; }
            foreach (var escena in GenteDeNivel.DeFabrica)
            {
                string nombre = escena.Substring("SC_".Length).ToLowerInvariant();
                var con = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "con").ToList();
                var sin = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "sin").ToList();
                if (con.Count < 3 || sin.Count < 3) { f.Add(escena + ": encendido sin 3 pares medidos en " + ParesDeCiviles); continue; }
                double c = Mediana(con.Select(d => N(d, "ms_p50"))), s = Mediana(sin.Select(d => N(d, "ms_p50")));
                if (c > s * EmpeoraMaximo) f.Add(string.Format(inv, "{0}: mediana {1:0.00} ms con civiles contra {2:0.00} sin", escena, c, s));
                double p95 = con.Max(d => N(d, "ms_p95"));
                if (p95 > P95DeCiviles) f.Add(string.Format(inv, "{0}: p95 {1:0.00} ms con civiles", escena, p95));
                var fila = medicion.FirstOrDefault(d => d["escenario"] == nombre);
                if (fila == null) f.Add(escena + ": sin fila en " + MedirEscenas.Versionada);
                else if (N(fila, "ms_p50") > c * EmpeoraMaximo) f.Add(string.Format(inv, "{0}: empeoro, mediana versionada {1:0.00} ms contra {2:0.00} anotada", escena, N(fila, "ms_p50"), c));
            }
            return f;
        }
    }
}
