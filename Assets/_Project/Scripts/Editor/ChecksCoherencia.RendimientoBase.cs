using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SP.EditorTools
{
    // Plan §13, primer renglon (A08-01): la mediana de simulacion por cuadro de cada escena no empeora mas de 15 % contra la linea base
    // y el p95 no pasa de 16 ms. Base y HEAD se miden en la MISMA maquina y corrida (Tools/Linux/rendimiento.py): comparar contra un
    // archivo medido en otra maquina media la maquina. Sin esa medicion la prueba no esta en verde: esta NO VERIFICADA.
    public static partial class ChecksCoherencia
    {
        const string CarpetaDeMedicion = "Logs/rendimiento/";

        // Columnas por nombre: escenario, ms_p50, ms_p95.
        static Dictionary<string, double[]> LeerRendimiento(string ruta)
        {
            var filas = File.ReadAllLines(ruta).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t')).ToList();
            int p50 = System.Array.IndexOf(filas[0], "ms_p50"), p95 = System.Array.IndexOf(filas[0], "ms_p95");
            return filas.Skip(1).ToDictionary(f => f[0], f => new[] {
                double.Parse(f[p50], CultureInfo.InvariantCulture), double.Parse(f[p95], CultureInfo.InvariantCulture) });
        }

        static string CommitActual()
        {
            using (var p = Process.Start(new ProcessStartInfo("git", "rev-parse HEAD") { RedirectStandardOutput = true, UseShellExecute = false }))
            {
                string s = p.StandardOutput.ReadToEnd().Trim();
                p.WaitForExit();
                return s;
            }
        }

        // Publica para poder probarla con archivos de mentira.
        public static List<string> CompararRendimiento(string carpeta, string commit)
        {
            const string Correr = " (porton.sh <etiqueta> --rendimiento)";
            var fallas = new List<string>();
            string sello = carpeta + "medido.txt";
            if (!File.Exists(sello) || !File.Exists(carpeta + "base.tsv") || !File.Exists(carpeta + "resumen.tsv"))
            { fallas.Add("NO VERIFICADA: sin medicion fresca en esta maquina" + Correr); return fallas; }
            if (File.ReadAllLines(sello)[0].Trim() != commit)
            { fallas.Add("NO VERIFICADA: sin medicion fresca en esta maquina, la que hay es de otro commit" + Correr); return fallas; }
            var antes = LeerRendimiento(carpeta + "base.tsv");
            var ahora = LeerRendimiento(carpeta + "resumen.tsv");
            if (antes.Count == 0) fallas.Add("NO VERIFICADA: la medicion esta vacia" + Correr);
            foreach (var kv in antes)
            {
                if (!ahora.TryGetValue(kv.Key, out var m)) { fallas.Add(kv.Key + " sin medir en HEAD"); continue; }
                if (m[0] > kv.Value[0] * 1.15)
                    fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0} mediana {1:0.00} ms, base {2:0.00} (+{3:0} %, tope +15 %)", kv.Key, m[0], kv.Value[0], (m[0] / kv.Value[0] - 1) * 100));
                if (m[1] > 16.0) fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0} p95 {1:0.00} ms (tope 16)", kv.Key, m[1]));
            }
            return fallas;
        }

        [Coherencia("TOT-REN-MEDIANA")]
        public static List<string> Ren_Mediana() => CompararRendimiento(CarpetaDeMedicion, CommitActual());

        [Coherencia("COH-REN-COMPARA sin medicion fresca no hay verde, y la comparacion usa +15 % y 16 ms")]
        public static List<string> Ren_Compara()
        {
            var fallas = new List<string>();
            string d = "Temp/ren_prueba/";
            Directory.CreateDirectory(d);
            foreach (var f in Directory.GetFiles(d)) File.Delete(f);
            if (CompararRendimiento(d, "c1").All(x => !x.StartsWith("NO VERIFICADA"))) fallas.Add("sin archivos no dice NO VERIFICADA");
            File.WriteAllText(d + "base.tsv", "escenario\tms_p50\tms_p95\na\t1.00\t2\nb\t1.00\t2\n");
            File.WriteAllText(d + "resumen.tsv", "escenario\tms_p50\tms_p95\na\t1.14\t2\nb\t1.00\t15.9\n");
            File.WriteAllText(d + "medido.txt", "c1\n");
            if (CompararRendimiento(d, "c1").Count != 0) fallas.Add("dentro de los topes deberia pasar");
            if (CompararRendimiento(d, "c2").All(x => !x.StartsWith("NO VERIFICADA"))) fallas.Add("una medicion de otro commit no puede valer");
            File.WriteAllText(d + "resumen.tsv", "escenario\tms_p50\tms_p95\na\t1.16\t2\nb\t1.00\t16.1\n");
            if (CompararRendimiento(d, "c1").Count != 2) fallas.Add("+16 % y p95 16,1 deberian dar dos fallas");
            return fallas;
        }
    }
}
