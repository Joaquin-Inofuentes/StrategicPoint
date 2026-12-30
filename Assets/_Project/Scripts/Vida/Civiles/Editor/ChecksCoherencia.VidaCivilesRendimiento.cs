using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Vida.Gente;

namespace SP.EditorTools
{
    // Cada nivel con civiles de fabrica: en pares alternados con/sin, medidos en un mismo arranque, la mediana sube 15 % como mucho y
    // el p95 (mediana de las pasadas) entra en 16 ms; ademas su fila de la tabla versionada no pasa 16 ms de p95.
    // Correccion autorizada por el coordinador (antes: estaba mal planteada):
    //   antes media ademas UNA pasada de la tabla contra una referencia tomada en otro arranque (la de Operacion, sin civiles);
    //   el ruido entre arranques (1,03-1,3x) la ponia roja donde nada habia cambiado (Gameplay). Ahora compara solo pares del mismo
    //   arranque. La deriva de la tabla la cubre TOT-REN-MEDIANA-VERSIONADA. Para que los pares no queden viejos, falla si
    //   Scripts/Vida/Civiles cambio despues del commit que midieron o si hay menos de 6 pares por nivel. Umbrales sin cambios.
    public static partial class ChecksCoherencia
    {
        const string ParesDeCiviles = "Docs/FASE_TOTAL/sub/sub25_datos/rendimiento_pares.tsv";
        const string CarpetaDeCiviles = "Assets/_Project/Scripts/Vida/Civiles";
        const double EmpeoraMaximo = 1.15, P95DeCiviles = 16.0;
        const int ParesMinimos = 6;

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

        static (int salida, string texto) CivGit(string argumentos)
        {
            var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", argumentos) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true });
            string texto = p.StandardOutput.ReadToEnd(); p.StandardError.ReadToEnd(); p.WaitForExit();
            return (p.ExitCode, texto.Trim());
        }

        // La linea "# commit <sha>" del archivo de pares: el codigo de civiles sigue siendo el que se midio.
        static void CivParesAlDia(List<string> f)
        {
            string commit = File.Exists(ParesDeCiviles) ? File.ReadAllLines(ParesDeCiviles).Where(l => l.StartsWith("# commit ")).Select(l => l.Split(' ')[2]).FirstOrDefault() : null;
            if (commit == null) { f.Add(ParesDeCiviles + " no anota el commit medido"); return; }
            var cambiados = CivGit("diff --name-only " + commit + " -- " + CarpetaDeCiviles);
            if (cambiados.salida != 0) { f.Add("no se puede comparar con el commit medido " + commit); return; }
            var nuevos = CivGit("ls-files --others --exclude-standard -- " + CarpetaDeCiviles);
            // Antes contaba como cambio CUALQUIER archivo distinto del commit medido. El commit e4006395 borro el .meta huerfano de una
            // carpeta vacia (Vista/Esqueletos.meta: la carpeta no esta en el repositorio y Unity borra ese .meta al importar) y la prueba
            // pedia volver a medir sin que hubiera cambiado nada de los civiles. Ahora no cuenta el .meta BORRADO de algo que ya no
            // existe, ni las pruebas (carpetas Editor/, que no corren en el juego y no cambian lo que cuesta un civil: sin esto, corregir
            // esta misma prueba pedia volver a medir). El codigo de juego, los datos, los prefabs y sus .meta siguen contando igual, asi
            // que no es mas debil para lo que mide: que los civiles medidos sean los que corren.
            var todos = (cambiados.texto + "\n" + nuevos.texto).Split('\n').Where(l => l.Length > 0)
                .Where(l => !l.Contains("/Editor/"))
                .Where(l => !(l.EndsWith(".meta") && !File.Exists(l) && !File.Exists(l.Substring(0, l.Length - 5)) && !Directory.Exists(l.Substring(0, l.Length - 5)))).ToList();
            if (todos.Count > 0) f.Add("los civiles cambiaron despues de medir (" + commit + "), volver a medir: " + string.Join(" ", todos.Take(5).Select(Path.GetFileName)));
        }

        [Coherencia("VIDA-CIV-EMPEORA los niveles con civiles de fabrica cuestan 15 % o menos que sin ellos (pares al dia) y p95 16 ms")]
        static List<string> VidaCivEmpeora()
        {
            var f = new List<string>(); var inv = CultureInfo.InvariantCulture;
            var pares = TablaConNombres(ParesDeCiviles);
            CivTopeDeTabla(TablaConNombres(MedirEscenas.Versionada), f);
            CivParesAlDia(f);
            foreach (var escena in GenteDeNivel.DeFabrica)
            {
                string nombre = CivEscenario(escena);
                var con = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "con").ToList();
                var sin = pares.Where(d => d["escenario"] == nombre && d["civiles"] == "sin").ToList();
                int completos = con.Select(d => d["pasada"]).Intersect(sin.Select(d => d["pasada"])).Count();
                if (completos < ParesMinimos) { f.Add($"{escena}: {completos} pares en {ParesDeCiviles}, hacen falta {ParesMinimos}"); continue; }
                double c = CivMediana(con.Select(d => CivNumero(d, "ms_p50"))), s = CivMediana(sin.Select(d => CivNumero(d, "ms_p50")));
                if (c > s * EmpeoraMaximo) f.Add(string.Format(inv, "{0}: mediana {1:0.00} ms con civiles contra {2:0.00} sin", escena, c, s));
                double p95 = CivMediana(con.Select(d => CivNumero(d, "ms_p95")));
                if (p95 > P95DeCiviles) f.Add(string.Format(inv, "{0}: p95 {1:0.00} ms con civiles en los pares", escena, p95));
            }
            return f;
        }
    }
}
