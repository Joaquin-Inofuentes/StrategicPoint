// VFXFinal · WP-17 · contrato v2-SP
// Punto de entrada de la forja F2: mallas + subgrafos compartidos de los efectos de logro.
//   - Código: F2Forja.BuildAll(ILog) (para que lo llame el pipeline).
//   - Menú:   VFXFinal/F2/Generar forja F2.
//   - Batch:  -executeMethod DaVinci.VFXFinal.Editor.F2.F2Forja.BuildBatch  (escribe out\reports\f2_forja.json y sale con 0 si
//             todo importó sin errores y GraphValidator aprobó los siete subgrafos).
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static class F2Forja
    {
        public const string ReportPath = @"D:\Temp\vfx\out\reports\f2_forja.json";

        /// <summary>Genera las siete mallas y los siete subgrafos. Idempotente.</summary>
        public static void BuildAll(ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            F2Assets.BuildMeshes(log);
            F2SubGraphs.BuildAll(log);
        }

        [MenuItem("VFXFinal/F2/Generar forja F2")]
        public static void BuildMenu()
        {
            BuildAll(new DebugLog());
        }

        [Serializable]
        private sealed class Report
        {
            public bool Ok;
            public string Exception;
            public List<string> Meshes = new List<string>();
            public List<SgReport> SubGraphs = new List<SgReport>();
            public List<GraphMetrics> Validation = new List<GraphMetrics>();
        }

        public static void BuildBatch()
        {
            var report = new Report();
            int code = 0;
            try
            {
                var log = new DebugLog();
                BuildAll(log);
                report.Meshes.AddRange(F2MeshNames.All);
                var inspector = new DslGraphInspector();
                report.Ok = log.ErrorCount == 0;
                for (int i = 0; i < F2SubGraphs.All.Length; i++)
                {
                    string path = F2SubGraphs.PathOf(F2SubGraphs.All[i]);
                    SgReport sg = Sg.Inspect(path);
                    report.SubGraphs.Add(sg);
                    GraphMetrics metrics = inspector.Inspect(path);
                    report.Validation.Add(metrics);
                    if (sg.Errors > 0 || !metrics.ok)
                    {
                        report.Ok = false;
                    }
                }

                code = report.Ok ? 0 : 10;
            }
            catch (Exception e)
            {
                report.Exception = e.ToString();
                Debug.LogError("[F2Forja] " + e);
                code = 10;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(ReportPath));
            File.WriteAllText(ReportPath, JsonUtility.ToJson(report, true));
            Debug.Log("[F2Forja] BuildBatch termina con código " + code);
            EditorApplication.Exit(code);
        }

        private sealed class DebugLog : ILog
        {
            public int ErrorCount;

            public void Info(string message)
            {
                Debug.Log(message);
            }

            public void Warn(string message)
            {
                Debug.LogWarning(message);
            }

            public void Error(string message)
            {
                ErrorCount++;
                Debug.LogError(message);
            }
        }
    }
}
