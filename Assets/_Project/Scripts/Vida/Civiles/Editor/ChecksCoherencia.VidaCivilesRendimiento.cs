using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Vida.Gente;

namespace SP.EditorTools
{
    // Cada nivel con civiles de fabrica: (1) +15 % de mediana como mucho contra el mismo nivel sin ellos y p95 16 ms, en pares de una
    // misma maquina; (2) su fila de la tabla versionada no pasa 16 ms de p95 ni sube 15 % contra la referencia, descontando cuanto mas
    // lenta o rapida es la maquina que midio (mediana de las razones de las demas escenas).
    public static partial class ChecksCoherencia
    {
        const string ParesDeCiviles = "Docs/FASE_TOTAL/sub/sub25_datos/rendimiento_pares_911e1210.tsv";
        const string ReferenciaDeCiviles = "Docs/FASE_TOTAL/sub/sub25_datos/referencia_tabla_911e1210.tsv";
        const double EmpeoraMaximo = 1.15, P95DeCiviles = 16.0;

        static List<Dictionary<string, string>> TablaConNombres(string ruta)
        {
            var filas = File.Exists(ruta) ? File.ReadAllLines(ruta).Where(l => l.Length > 0 && !l.StartsWith("#")).Select(l => l.Split('\t')).ToList() : new List<string[]>();
            return filas.Skip(1).Where(f => f.Length == filas[0].Length)
                .Select(f => filas[0].Select((n, i) => (n, f[i])).ToDictionary(x => x.n, x => x.Item2)).ToList();
        }

        static double CivNumero(Dictionary<string, string> d, string k) => double.Parse(d[k], CultureInfo.InvariantCulture);
        static double CivMediana(IEnumerable<double> v) { var o = v.OrderBy(x => x).ToList(); return (o[(o.Count - 1) / 2] + o[o.Count / 2]) * 0.5; }
        static string CivEscenario(string escena) => escena.Substring("SC_".Length).ToLowerInvariant();

        // Fila de la tabla versionada de cada nivel con civiles: existe y entra en 16 ms.
        static void CivTopeDeTabla(List<Dictionary<string, string>> tabla, List<string> f)
        {
            foreach (var escena in GenteDeNivel.DeFabrica)
            {
                var fila = tabla.FirstOrDefault(d => d["escenario"] == CivEscenario(escena));
                if (fila == null) f.Add(escena + ": sin fila en " + MedirEscenas.Versionada);
                else if (CivNumero(fila, "ms_p95") > P95DeCiviles) f.Add(string.Format(CultureInfo.InvariantCulture, "{0}: p95 {1:0.00} ms en la tabla versionada", escena, CivNumero(fila, "ms_p95")));
            }
        }

        [Coherencia("VIDA-CIV-EMPEORA los niveles con civiles de fabrica cuestan 15 % o menos que sin ellos, p95 16 ms, y no empeoran")]
        static List<string> VidaCivEmpeora()
        {
            var f = new List<string>(); var inv = CultureInfo.InvariantCulture;
            var pares = TablaConNombres(ParesDeCiviles);
            var tabla = TablaConNombres(MedirEscenas.Versionada);
            var referencia = TablaConNombres(ReferenciaDeCiviles).ToDictionary(d => d["escenario"], d => CivNumero(d, "ms_p50"));
            CivTopeDeTabla(tabla, f);
            var conCiviles = GenteDeNivel.DeFabrica.Select(CivEscenario).ToList();
            var razones = tabla.Where(d => !conCiviles.Contains(d["escenario"]) && referencia.ContainsKey(d["escenario"]))
                .Select(d => CivNumero(d, "ms_p50") / referencia[d["escenario"]]).ToList();
            if (razones.Count < 10) { f.Add("menos de 10 escenas en comun con " + ReferenciaDeCiviles); return f; }
            double maquina = CivMediana(razones);
            foreach (var escena in GenteDeNivel.DeFabrica)
            {
                string nombre = CivEscenario(escena);
                var con = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "con").ToList();
                var sin = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "sin").ToList();
                if (con.Count < 3 || sin.Count < 3) { f.Add(escena + ": encendido sin 3 pares medidos en " + ParesDeCiviles); continue; }
                double c = CivMediana(con.Select(d => CivNumero(d, "ms_p50"))), s = CivMediana(sin.Select(d => CivNumero(d, "ms_p50")));
                if (c > s * EmpeoraMaximo) f.Add(string.Format(inv, "{0}: mediana {1:0.00} ms con civiles contra {2:0.00} sin", escena, c, s));
                double p95 = CivMediana(con.Select(d => CivNumero(d, "ms_p95")));
                if (p95 > P95DeCiviles) f.Add(string.Format(inv, "{0}: p95 {1:0.00} ms con civiles en los pares", escena, p95));
                var fila = tabla.FirstOrDefault(d => d["escenario"] == nombre);
                if (fila != null && referencia.TryGetValue(nombre, out var antes) && CivNumero(fila, "ms_p50") > antes * maquina * EmpeoraMaximo)
                    f.Add(string.Format(inv, "{0}: empeoro, {1:0.00} ms en la tabla contra {2:0.00} de referencia x maquina {3:0.00}", escena, CivNumero(fila, "ms_p50"), antes, maquina));
            }
            return f;
        }
    }
}
