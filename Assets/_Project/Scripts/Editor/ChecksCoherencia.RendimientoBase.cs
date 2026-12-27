using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SP.EditorTools
{
    // Plan §13, primer renglon (A08-01): la mediana de simulacion por cuadro de cada escena no empeora mas de 15 % contra la linea base
    // y el p95 no pasa de 16 ms. La medicion (MedirEscenas, de rendimiento) necesita Play: aca solo se comparan archivos.
    public static partial class ChecksCoherencia
    {
        public const string BaseDeRendimiento = "Docs/FASE_TOTAL/rendimiento_base.tsv";
        public const string MedicionFresca = "Logs/rendimiento/resumen.tsv";          // la de esta corrida (porton.sh completo)
        public const string MedicionVersionada = "Docs/FASE_TOTAL/rendimiento_medicion.tsv";   // si no hay fresca, la ultima commiteada

        // Columnas por nombre; una escena que fallo al medir queda sin numeros (null).
        static Dictionary<string, double[]> LeerRendimiento(string ruta)
        {
            var r = new Dictionary<string, double[]>();
            var filas = File.ReadAllLines(ruta).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t')).ToList();
            if (filas.Count == 0) return r;
            int p50 = System.Array.IndexOf(filas[0], "ms_p50"), p95 = System.Array.IndexOf(filas[0], "ms_p95");
            foreach (var f in filas.Skip(1))
                r[f[0]] = f.Length > System.Math.Max(p50, p95) && double.TryParse(f[p50], NumberStyles.Float, CultureInfo.InvariantCulture, out var a)
                    && double.TryParse(f[p95], NumberStyles.Float, CultureInfo.InvariantCulture, out var b) && a >= 0 ? new[] { a, b } : null;
            return r;
        }

        [Coherencia("TOT-REN-MEDIANA")]
        public static List<string> Ren_Mediana()
        {
            var fallas = new List<string>();
            string ruta = File.Exists(MedicionFresca) ? MedicionFresca : MedicionVersionada;
            if (!File.Exists(BaseDeRendimiento) || !File.Exists(ruta)) { fallas.Add("sin medicion: falta " + (File.Exists(BaseDeRendimiento) ? ruta : BaseDeRendimiento)); return fallas; }
            var antes = LeerRendimiento(BaseDeRendimiento);
            var ahora = LeerRendimiento(ruta);
            foreach (var kv in antes.Where(x => x.Value != null))
            {
                if (!ahora.TryGetValue(kv.Key, out var m) || m == null) { fallas.Add(kv.Key + " sin medir en " + ruta); continue; }
                if (m[0] > kv.Value[0] * 1.15)
                    fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0} mediana {1:0.00} ms, base {2:0.00} (+{3:0} %, tope +15 %)", kv.Key, m[0], kv.Value[0], (m[0] / kv.Value[0] - 1) * 100));
                if (m[1] > 16.0) fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0} p95 {1:0.00} ms (tope 16)", kv.Key, m[1]));
            }
            UnityEngine.Debug.Log($"[Rendimiento] {antes.Count} escenas contra {ruta}: {fallas.Count} fallas");
            return fallas;
        }
    }
}
