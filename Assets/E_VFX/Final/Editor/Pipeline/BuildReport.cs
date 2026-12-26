// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Reporte de una corrida del pipeline (<c>out\reports\generate_&lt;fechahora&gt;.json</c>, anexo D 7.3): por paso y
    /// por builder, duración, assets creados o actualizados y errores. Los nombres de campo en minúscula son los del
    /// JSON (JsonUtility serializa los campos públicos tal cual).
    /// </summary>
    [Serializable]
    public sealed class BuildReport
    {
        public int schema = 1;
        public string kind = string.Empty;          // GenerateAll, GenerateOnly, ValidateAll
        public string onlyEffect = string.Empty;    // código de -vfxOnly (vacío = todos)
        public string startedUtc = string.Empty;
        public string finishedUtc = string.Empty;
        public double totalSeconds;
        public bool success;
        public int exitCode;
        public string failedStep = string.Empty;
        public string failedBuilder = string.Empty;
        public string error = string.Empty;
        public int graphFaults;
        public int catalogFailures;
        public bool continueOnError;                // INT-3: -vfxContinue
        public List<string> builderFailures = new List<string>();   // INT-3: "código · builder · mensaje" de cada builder que lanzó
        public List<StepEntry> steps = new List<StepEntry>();
        public List<string> warnings = new List<string>();
        public List<string> errors = new List<string>();
        public List<string> files = new List<string>();  // reportes escritos

        public StepEntry AddStep(string name)
        {
            var step = new StepEntry { name = name };
            steps.Add(step);
            return step;
        }
    }

    [Serializable]
    public sealed class StepEntry
    {
        public string name = string.Empty;
        public bool ok = true;
        public bool skipped;
        public double seconds;
        public int items;      // builders, grafos, efectos... según el paso
        public int created;
        public int updated;
        public int errors;
        public List<string> messages = new List<string>();
        public List<BuilderEntry> builders = new List<BuilderEntry>();
    }

    [Serializable]
    public sealed class BuilderEntry
    {
        public string builder = string.Empty;     // nombre completo del tipo
        public string effectCode = string.Empty;
        public int order;
        public bool ok = true;
        public double seconds;
        public int created;
        public int updated;
        public string error = string.Empty;
        public List<string> assets = new List<string>();
    }

    /// <summary>Lo que un contexto anota mientras corre un builder (assets creados o actualizados).</summary>
    public sealed class AssetLedger
    {
        private readonly List<string> _assets = new List<string>();

        public int Created { get; private set; }

        public int Updated { get; private set; }

        public IReadOnlyList<string> Assets => _assets;

        public void Record(string assetPath, bool created)
        {
            if (created)
            {
                Created++;
            }
            else
            {
                Updated++;
            }

            _assets.Add((created ? "+ " : "~ ") + assetPath);
        }

        public void CopyTo(BuilderEntry entry)
        {
            entry.created = Created;
            entry.updated = Updated;
            entry.assets.AddRange(_assets);
        }

        public void Clear()
        {
            _assets.Clear();
            Created = 0;
            Updated = 0;
        }
    }

    /// <summary>
    /// <see cref="ILog"/> del pipeline: escribe en la consola de Unity con el prefijo <c>[VFXFinal]</c> (en batch va al
    /// <c>-logFile</c>) y guarda avisos y errores para el reporte.
    /// </summary>
    public sealed class PipelineLog : ILog
    {
        private const int MaxKept = 500;
        private readonly string _prefix;
        private readonly List<string> _warnings = new List<string>();
        private readonly List<string> _errors = new List<string>();

        public PipelineLog(string prefix = "[VFXFinal] ")
        {
            _prefix = prefix ?? string.Empty;
        }

        public IReadOnlyList<string> Warnings => _warnings;

        public IReadOnlyList<string> Errors => _errors;

        public void Info(string message)
        {
            Debug.Log(_prefix + message);
        }

        public void Warn(string message)
        {
            if (_warnings.Count < MaxKept)
            {
                _warnings.Add(message);
            }

            Debug.LogWarning(_prefix + message);
        }

        public void Error(string message)
        {
            if (_errors.Count < MaxKept)
            {
                _errors.Add(message);
            }

            Debug.LogError(_prefix + message);
        }
    }

    /// <summary>Escribe los reportes JSON en UTF-8 sin BOM.</summary>
    public static class ReportWriter
    {
        /// <summary>Carpeta por defecto de los reportes (anexo D 7.3).</summary>
        public const string DefaultReportsDirectory = @"D:\Temp\vfx\out\reports";

        /// <summary>Carpeta de reportes: <c>-vfxReports</c> si se pasó; si no, la de por defecto.</summary>
        public static string ReportsDirectory()
        {
            string fromArgs = CommandLineArgs.Value(CommandLineArgs.Reports);
            return string.IsNullOrEmpty(fromArgs) ? DefaultReportsDirectory : fromArgs;
        }

        /// <summary>Fecha y hora local para nombres de archivo: <c>yyyyMMdd_HHmmss</c>.</summary>
        public static string Timestamp(DateTime local)
        {
            return local.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
        }

        public static string UtcNow()
        {
            return DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        }

        /// <summary>Serializa <paramref name="dto"/> con JsonUtility (con sangría) y lo escribe; devuelve la ruta.</summary>
        public static string Write(string directory, string fileName, object dto)
        {
            return WriteText(directory, fileName, JsonUtility.ToJson(dto, true));
        }

        public static string WriteText(string directory, string fileName, string text)
        {
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, fileName);
            File.WriteAllText(path, text ?? string.Empty, new UTF8Encoding(false));
            return path;
        }
    }
}
