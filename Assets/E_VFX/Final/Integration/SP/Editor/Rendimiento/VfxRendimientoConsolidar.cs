// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Rendimiento
{
    /// <summary>
    /// Consolida las mediciones del ejecutable (<c>-vfxmetrics</c>, tres tramos × encendido/apagado × N repeticiones):
    /// mediana por tramo y modo, comparación con el presupuesto del ejecutable (<see cref="PerformanceBudget.ForBuild"/>) y
    /// los cupos del perfil Media (el de la medición, anexo F SP, 6.1), y escribe <c>rendimiento.json</c>, <c>.csv</c> y
    /// <c>.md</c>. Sin Play: se puede correr en batch.
    /// <code>-executeMethod DaVinci.VFXFinal.Integration.SP.Rendimiento.VfxRendimientoConsolidar.Correr
    ///     [-vfxperf-in D:\Temp\vfx\out\perf\build] [-vfxperf-md D:\Temp\vfx\evidencia\F2SP\G3\rendimiento.md] [-vfxperf-perfil Media]</code>
    /// Sale con 0 si cumple, 1 si no cumple, 2 si no hay mediciones.
    /// </summary>
    public static class VfxRendimientoConsolidar
    {
        public static void Correr()
        {
            string[] args = Environment.GetCommandLineArgs();
            string entrada = Valor(args, "-vfxperf-in") ?? VfxRendimientoArchivos.Carpeta("build");
            string md = Valor(args, "-vfxperf-md");
            QualityProfile perfil = PerfilDe(Valor(args, "-vfxperf-perfil"));
            int codigo = Consolidar(entrada, md, perfil, out string resumen);
            Debug.Log("[VFXFinal] " + resumen);
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(codigo);
            }
        }

        /// <summary>Consolida y devuelve 0 (cumple), 1 (no cumple) o 2 (sin mediciones).</summary>
        public static int Consolidar(string entrada, string copiaMarkdown, QualityProfile perfil, out string resumen)
        {
            List<PerfRun> corridas = VfxRendimientoArchivos.Leer(entrada, "vfxmetrics_", out List<string> problemas);
            if (corridas.Count == 0)
            {
                resumen = "no hay mediciones en " + entrada + (problemas.Count > 0 ? " (" + string.Join("; ", problemas) + ")" : string.Empty);
                return 2;
            }

            List<PerfRun> medianas = PerfConsolidation.MediansBySegmentAndMode(corridas);
            QualityQuotas cupos = QualityQuotaTable.For(perfil);
            PerformanceBudget presupuesto = PerformanceBudget.ForBuild();
            List<BudgetVerdict> veredictos = PerfConsolidation.EvaluateAll(medianas, presupuesto, cupos);
            string salida = VfxRendimientoArchivos.Raiz();
            string archivo = VfxRendimientoArchivos.EscribirInforme(salida, "rendimiento",
                "Rendimiento de la integración VFX (ejecutable, mediana de " + corridas.Count + " corridas)", presupuesto, medianas, veredictos, cupos);
            if (archivo != null && !string.IsNullOrEmpty(copiaMarkdown))
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(copiaMarkdown) ?? ".");
                    File.Copy(archivo, copiaMarkdown, true);
                }
                catch (Exception e)
                {
                    problemas.Add("no se pudo copiar a " + copiaMarkdown + ": " + e.Message);
                }
            }

            bool cumple = veredictos.Count > 0;
            var partes = new List<string>();
            foreach (BudgetVerdict v in veredictos)
            {
                cumple &= v.Passed;
                partes.Add(v.Summary());
            }

            resumen = (cumple ? "CUMPLE" : "NO CUMPLE") + " (" + corridas.Count + " corridas, " + medianas.Count + " medianas): " + string.Join(" | ", partes)
                + (archivo != null ? " -> " + archivo : string.Empty) + (problemas.Count > 0 ? " [avisos: " + string.Join("; ", problemas) + "]" : string.Empty);
            return cumple ? 0 : 1;
        }

        [MenuItem("VFXFinal/Rendimiento/Consolidar mediciones del ejecutable")]
        private static void Menu()
        {
            Consolidar(VfxRendimientoArchivos.Carpeta("build"), null, QualityProfile.Medium, out string resumen);
            Debug.Log("[VFXFinal] " + resumen);
        }

        [MenuItem("VFXFinal/Rendimiento/Medir en el Editor (Bug880a y Bug880b)")]
        private static void MenuMedirEnEditor()
        {
            Debug.Log("[VFXFinal] " + global::SP.EditorTools.ChecksBugs065.CorrerLista("Bug880a,Bug880b"));
        }

        private static QualityProfile PerfilDe(string texto)
        {
            switch ((texto ?? "media").Trim().ToLowerInvariant())
            {
                case "baja":
                case "low":
                    return QualityProfile.Low;
                case "alta":
                case "high":
                    return QualityProfile.High;
                default:
                    return QualityProfile.Medium;
            }
        }

        private static string Valor(string[] args, string clave)
        {
            for (int i = 0; i + 1 < args.Length; i++)
            {
                if (string.Equals(args[i], clave, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }

            return null;
        }
    }
}
