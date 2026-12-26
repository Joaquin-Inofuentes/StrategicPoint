// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Settings.Performance;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Rendimiento
{
    /// <summary>
    /// Dónde y cómo se guardan las mediciones de rendimiento (Editor). Con la copia de trabajo bajo <c>D:\Temp\vfx\</c>, en
    /// <c>D:\Temp\vfx\out\perf\</c> (<c>editor\</c> para <c>Bug880a/b</c>, <c>build\</c> para el ejecutable); en otro
    /// proyecto, en <c>Logs\vfx_perf\</c> del proyecto (nunca fuera de él). Por corrida: <c>&lt;nombre&gt;.json</c>,
    /// <c>.csv</c> (encabezado + una fila) y <c>_cuadros.csv</c>.
    /// </summary>
    public static class VfxRendimientoArchivos
    {
        /// <summary>Segundos medidos por tramo en el Editor (anexo F SP, 4.4, <c>Bug880a</c>: "20 s").</summary>
        public const float SegundosDeMedicionEditor = 20f;

        /// <summary>Calentamiento después de cada salto (anexo F SP, 6.1: "espera 8 s").</summary>
        public const float SegundosDeEspera = 8f;

        /// <summary>Fracción de la carga de estrés (anexo F SP, 6.1: "a la mitad").</summary>
        public const float CargaDeMedicion = 0.5f;

        private const string RaizPermitida = "D:/Temp/vfx/";

        /// <summary>Carpeta raíz de salida (sin crearla).</summary>
        public static string Raiz()
        {
            string proyecto = Path.GetDirectoryName(Application.dataPath) ?? ".";
            string normal = proyecto.Replace('\\', '/');
            if (normal.StartsWith(RaizPermitida, StringComparison.OrdinalIgnoreCase))
            {
                return Path.Combine("D:/Temp/vfx/out", "perf");
            }

            return Path.Combine(proyecto, "Logs", "vfx_perf");
        }

        /// <summary>Subcarpeta de <see cref="Raiz"/> ("editor" o "build").</summary>
        public static string Carpeta(string sub) => Path.Combine(Raiz(), sub);

        /// <summary>Escribe una corrida del Editor como <c>&lt;check&gt;_&lt;tramo&gt;</c> (json, csv y cuadros).</summary>
        public static string EscribirCorrida(string check, PerfRun corrida, string cuadrosCsv)
        {
            string dir = Carpeta("editor");
            string stem = check + "_" + corrida.Segment.ToLowerInvariant();
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, stem + ".json"), PerfReportFormat.RunToJson(corrida) + "\n");
                File.WriteAllText(Path.Combine(dir, stem + ".csv"), PerfReportFormat.CsvHeader + "\n" + PerfReportFormat.ToCsvRow(corrida) + "\n");
                if (cuadrosCsv != null)
                {
                    File.WriteAllText(Path.Combine(dir, stem + "_cuadros.csv"), cuadrosCsv);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[VFXFinal] No se pudo escribir la medición en " + dir + ": " + e.Message);
                return null;
            }

            return Path.Combine(dir, stem + ".csv");
        }

        /// <summary>Corridas guardadas en <paramref name="dir"/> cuyo nombre empieza con <paramref name="prefijo"/>.</summary>
        public static List<PerfRun> Leer(string dir, string prefijo, out List<string> problemas)
        {
            var corridas = new List<PerfRun>();
            problemas = new List<string>();
            if (!Directory.Exists(dir))
            {
                problemas.Add("no existe " + dir);
                return corridas;
            }

            foreach (string archivo in Directory.GetFiles(dir, prefijo + "*.csv"))
            {
                if (archivo.EndsWith("_cuadros.csv", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    string[] lineas = File.ReadAllLines(archivo);
                    if (lineas.Length >= 2 && PerfReportFormat.TryParseCsvRow(lineas[0], lineas[1], out PerfRun r))
                    {
                        corridas.Add(r);
                    }
                    else
                    {
                        problemas.Add(Path.GetFileName(archivo) + ": no es una fila de medición");
                    }
                }
                catch (Exception e)
                {
                    problemas.Add(Path.GetFileName(archivo) + ": " + e.Message);
                }
            }

            return corridas;
        }

        /// <summary>Antigüedad en horas del CSV de una corrida del Editor (infinito si no existe).</summary>
        public static double HorasDesde(string check, string tramo)
        {
            string archivo = Path.Combine(Carpeta("editor"), check + "_" + tramo.ToLowerInvariant() + ".csv");
            return File.Exists(archivo) ? (DateTime.Now - File.GetLastWriteTime(archivo)).TotalHours : double.PositiveInfinity;
        }

        /// <summary>Escribe un informe (json + csv de corridas + md) con <paramref name="nombre"/> en <paramref name="dir"/>.</summary>
        public static string EscribirInforme(string dir, string nombre, string titulo, PerformanceBudget presupuesto, IReadOnlyList<PerfRun> corridas,
            IReadOnlyList<BudgetVerdict> veredictos, in QualityQuotas cupos)
        {
            try
            {
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, nombre + ".json"), PerfReportFormat.ReportToJson(titulo, presupuesto, corridas, veredictos));
                var csv = new System.Text.StringBuilder();
                csv.Append(PerfReportFormat.CsvHeader).Append('\n');
                foreach (PerfRun r in corridas)
                {
                    csv.Append(PerfReportFormat.ToCsvRow(r)).Append('\n');
                }

                File.WriteAllText(Path.Combine(dir, nombre + ".csv"), csv.ToString());
                string md = PerfMarkdown.Build(titulo, presupuesto, corridas, veredictos, cupos);
                File.WriteAllText(Path.Combine(dir, nombre + ".md"), md);
                return Path.Combine(dir, nombre + ".md");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[VFXFinal] No se pudo escribir el informe en " + dir + ": " + e.Message);
                return null;
            }
        }
    }
}
