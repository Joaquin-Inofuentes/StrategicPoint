// VFXFinal · WP-19 · contrato v1 · WP-P5 contrato v2-SP (Unity 6) · WP-27: 39 estaciones y logros pendientes en el reporte
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Showcase;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityBuildReport = UnityEditor.Build.Reporting.BuildReport;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Build de humo del showcase (anexo D, sección 4): <c>BuildPipeline.BuildPlayer</c> con SÓLO
    /// <c>Scenes/VFX_Showcase.unity</c>, Windows x64, Mono, desarrollo, en <c>&lt;vfxOut&gt;\VFXShowcase.exe</c>.
    /// No modifica <c>EditorBuildSettings</c>. Si el backend de scripting no es Mono, lo cambia sólo durante el build y
    /// lo restaura. Escribe <c>&lt;vfxOut&gt;\build_report.json</c> y <c>smoke_build_&lt;fechahora&gt;.json</c> en reportes.
    /// WP-P5 (Unity 6 / StrategicPoint): el backend se maneja con <c>NamedBuildTarget</c> (los métodos por
    /// <c>BuildTargetGroup</c> están obsoletos); el player compila TODO el proyecto (Assembly-CSharp de StrategicPoint
    /// incluido), así que el reporte guarda versión del editor y backend de entrada; el build reescribe el prefiltrado de
    /// shaders de TODOS los assets de URP del proyecto (lección L31), por lo que se guarda el hash de cada uno antes y,
    /// terminado el build, se restauran los que cambiaron (salvo <c>-vfxKeepBuildSideEffects</c>) y se listan en el reporte.
    /// Se niega a construir fuera de la carpeta del proyecto o de <see cref="AllowedOutputRoot"/>.
    /// WP-27: el reporte anota cuántas estaciones tiene el catálogo (se esperan 39) y qué efectos de logro siguen
    /// PENDIENTES (sin estación integrada); con <see cref="RequireLogrosArgument"/> (build de entrega) un catálogo que no
    /// tiene los 39 o con algún logro pendiente es una falla y no se construye.
    /// </summary>
    public static class ShowcaseSmokeBuild
    {
        public const string ScenePath = "Assets/E_VFX/Final/Scenes/VFX_Showcase.unity";
        public const string ExecutableName = "VFXShowcase.exe";
        public const string KeepSideEffectsArgument = "-vfxKeepBuildSideEffects";
        public const string RequireLogrosArgument = "-vfxRequireLogros";

        /// <summary>Carpeta raíz de las salidas de las pruebas de la Fase 2 (fuera del proyecto): sólo se construye acá o dentro del proyecto.</summary>
        public const string AllowedOutputRoot = @"D:\Temp\vfx\";

        private const int MaxMessages = 200;

        [Serializable]
        public sealed class Result
        {
            public int schema = 3;
            public string startedUtc = string.Empty;
            public string unityVersion = string.Empty;
            public string inputBackend = string.Empty;
            public string project = string.Empty;
            public int expectedStations = LogroShowcase.TotalStations;
            public int catalogEffects;
            public int logroEffects;
            public List<string> pendingLogros = new List<string>();
            public bool requireLogros;
            public bool urpAssetsRestored;
            public List<string> urpAssetsRewrittenByBuild = new List<string>();
            public string scene = ScenePath;
            public string output = string.Empty;
            public string result = string.Empty;       // Succeeded, Failed, Cancelled, Unknown
            public bool succeeded;
            public int totalErrors;
            public int totalWarnings;
            public double seconds;
            public long sizeBytes;
            public string scriptingBackend = string.Empty;
            public bool backendRestored = true;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();

            public bool Succeeded => succeeded;
        }

        public static Result Build(string outputFolder, string reportsDirectory, ILog log)
        {
            DateTime startedLocal = DateTime.Now;
            var result = new Result
            {
                startedUtc = ReportWriter.UtcNow(),
                unityVersion = UnityEngine.Application.unityVersion,
                inputBackend = ShowcaseInputSources.AutoBackendName,
                project = ProjectRoot(),
            };
            if (string.IsNullOrWhiteSpace(outputFolder))
            {
                throw new ArgumentException("Falta la carpeta de salida (-vfxOut).", nameof(outputFolder));
            }

            if (!IsAllowedOutput(outputFolder))
            {
                throw new ArgumentException("La carpeta de salida " + outputFolder + " está fuera del proyecto y de " + AllowedOutputRoot + ".", nameof(outputFolder));
            }

            Directory.CreateDirectory(outputFolder);
            InspectCatalog(result, log);
            if (result.requireLogros && (result.catalogEffects != result.expectedStations || result.pendingLogros.Count > 0))
            {
                result.result = "Failed";
                result.errors.Add("Con " + RequireLogrosArgument + ": el catálogo tiene " + result.catalogEffects + " efectos (se esperan "
                    + result.expectedStations + ") y " + result.pendingLogros.Count + " logros pendientes (" + string.Join(", ", result.pendingLogros) + ").");
                log.Error(result.errors[result.errors.Count - 1]);
                WriteReports(result, outputFolder, reportsDirectory, startedLocal, log);
                return result;
            }

            string executable = Path.Combine(outputFolder, ExecutableName);
            result.output = executable;

            if (AssetDatabase.LoadMainAssetAtPath(ScenePath) == null)
            {
                result.result = "Failed";
                result.errors.Add("No existe " + ScenePath + ": correr GenerateAll primero.");
                log.Error(result.errors[0]);
                WriteReports(result, outputFolder, reportsDirectory, startedLocal, log);
                return result;
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = executable,
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                subtarget = (int)StandaloneBuildSubtarget.Player,
                options = BuildOptions.Development,
            };

            NamedBuildTarget standalone = NamedBuildTarget.Standalone;
            ScriptingImplementation previous = PlayerSettings.GetScriptingBackend(standalone);
            bool changedBackend = previous != ScriptingImplementation.Mono2x;
            if (changedBackend)
            {
                log.Warn("El backend de Standalone es " + previous + ": se usa Mono sólo durante el build de humo y se restaura.");
                PlayerSettings.SetScriptingBackend(standalone, ScriptingImplementation.Mono2x);
            }

            Dictionary<string, byte[]> urpBefore = SnapshotUrpAssets();
            result.scriptingBackend = ScriptingImplementation.Mono2x.ToString();
            try
            {
                log.Info("Build de humo: " + ScenePath + " -> " + executable);
                UnityBuildReport report = BuildPipeline.BuildPlayer(options);
                Read(report, result);
            }
            finally
            {
                if (changedBackend)
                {
                    PlayerSettings.SetScriptingBackend(standalone, previous);
                    result.backendRestored = PlayerSettings.GetScriptingBackend(standalone) == previous;
                }

                RestoreUrpAssets(urpBefore, result, log);
            }

            if (result.succeeded)
            {
                log.Info("Build de humo correcto: " + executable + " (" + result.sizeBytes + " bytes, " + result.totalWarnings
                    + " avisos, " + result.seconds.ToString("0.0") + " s).");
            }
            else
            {
                log.Error("Build de humo con resultado " + result.result + ": " + result.totalErrors + " errores.\n  - "
                    + string.Join("\n  - ", result.errors));
            }

            WriteReports(result, outputFolder, reportsDirectory, startedLocal, log);
            return result;
        }

        /// <summary>
        /// WP-27: anota en el reporte cuántos efectos tiene el catálogo y cuáles de logro siguen sin estación integrada.
        /// Un catálogo que no es de 39 se avisa (y falla sólo con <see cref="RequireLogrosArgument"/>).
        /// </summary>
        private static void InspectCatalog(Result result, ILog log)
        {
            result.requireLogros = CommandLineArgs.Has(RequireLogrosArgument);
            EffectCatalog catalog = CatalogBuilder.Load(new PipelinePaths());
            if (catalog == null)
            {
                result.warnings.Add("No se pudo leer el catálogo de efectos: no se anotan estaciones ni logros pendientes.");
                return;
            }

            List<EffectDefinition> definitions = CatalogBuilder.DefinitionsOf(catalog);
            result.catalogEffects = definitions.Count;
            for (int i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] != null && definitions[i].Category == EffectCategory.Logro)
                {
                    result.logroEffects++;
                    if (!definitions[i].Integrated)
                    {
                        result.pendingLogros.Add(definitions[i].Code);
                    }
                }
            }

            if (result.catalogEffects != result.expectedStations)
            {
                string text = "El catálogo tiene " + result.catalogEffects + " efectos y el showcase completo tiene " + result.expectedStations + ".";
                result.warnings.Add(text);
                log.Warn(text);
            }

            if (result.pendingLogros.Count > 0)
            {
                log.Warn("Logros pendientes (estación PENDIENTE en el ejecutable): " + string.Join(", ", result.pendingLogros) + ".");
            }
        }

        /// <summary>true si la carpeta está dentro del proyecto o de <see cref="AllowedOutputRoot"/>.</summary>
        public static bool IsAllowedOutput(string outputFolder)
        {
            string full = Path.GetFullPath(outputFolder).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            string project = ProjectRoot().TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            return full.StartsWith(project, StringComparison.OrdinalIgnoreCase)
                || full.StartsWith(AllowedOutputRoot, StringComparison.OrdinalIgnoreCase);
        }

        private static string ProjectRoot()
        {
            return Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath, ".."));
        }

        // ------------------------------------------------------------------ efectos laterales del build sobre URP

        /// <summary>Ruta de proyecto -> contenido del archivo, de cada asset de URP y de URP Global Settings dentro de Assets/ (son chicos).</summary>
        private static Dictionary<string, byte[]> SnapshotUrpAssets()
        {
            var snapshot = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            string root = ProjectRoot();
            foreach (string filter in new[] { "t:UniversalRenderPipelineAsset", "t:UniversalRenderPipelineGlobalSettings" })
            {
                foreach (string guid in AssetDatabase.FindAssets(filter, new[] { "Assets" }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    string file = string.IsNullOrEmpty(path) ? string.Empty : Path.Combine(root, path);
                    if (file.Length > 0 && File.Exists(file) && !snapshot.ContainsKey(path))
                    {
                        snapshot.Add(path, File.ReadAllBytes(file));
                    }
                }
            }

            return snapshot;
        }

        /// <summary>
        /// Compara con la foto de antes del build: lo que cambió se lista en el reporte y, salvo
        /// <see cref="KeepSideEffectsArgument"/>, se vuelve a escribir con el contenido original para que la huella del
        /// legado no cambie.
        /// </summary>
        private static void RestoreUrpAssets(Dictionary<string, byte[]> before, Result result, ILog log)
        {
            result.urpAssetsRestored = true;
            if (before == null || before.Count == 0)
            {
                return;
            }

            string root = ProjectRoot();
            var changed = new List<string>();
            foreach (KeyValuePair<string, byte[]> entry in before)
            {
                string file = Path.Combine(root, entry.Key);
                if (File.Exists(file) && Hash(File.ReadAllBytes(file)) != Hash(entry.Value))
                {
                    changed.Add(entry.Key);
                }
            }

            result.urpAssetsRewrittenByBuild.AddRange(changed);
            if (changed.Count == 0)
            {
                return;
            }

            bool keep = CommandLineArgs.Has(KeepSideEffectsArgument);
            log.Warn("El build reescribió " + changed.Count + " asset(s) de URP: " + string.Join(", ", changed)
                + (keep ? " (se conservan por " + KeepSideEffectsArgument + ")." : "; se restauran a su contenido de antes del build."));
            if (keep)
            {
                result.urpAssetsRestored = false;
                return;
            }

            try
            {
                foreach (string path in changed)
                {
                    File.WriteAllBytes(Path.Combine(root, path), before[path]);
                }

                foreach (string path in changed)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }
            }
            catch (IOException exception)
            {
                result.urpAssetsRestored = false;
                log.Warn("No se pudieron restaurar los assets de URP: " + exception.Message);
            }
        }

        private static string Hash(byte[] bytes)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty);
            }
        }

        private static void Read(UnityBuildReport report, Result result)
        {
            if (report == null)
            {
                result.result = "Unknown";
                result.errors.Add("BuildPipeline.BuildPlayer no devolvió reporte.");
                return;
            }

            BuildSummary summary = report.summary;
            result.result = summary.result.ToString();
            result.succeeded = summary.result == BuildResult.Succeeded;
            result.totalErrors = summary.totalErrors;
            result.totalWarnings = summary.totalWarnings;
            result.seconds = summary.totalTime.TotalSeconds;
            result.sizeBytes = (long)summary.totalSize;

            BuildStep[] steps = report.steps;
            for (int s = 0; steps != null && s < steps.Length; s++)
            {
                BuildStepMessage[] messages = steps[s].messages;
                for (int m = 0; messages != null && m < messages.Length; m++)
                {
                    string text = steps[s].name + ": " + messages[m].content;
                    if ((messages[m].type == UnityEngine.LogType.Error || messages[m].type == UnityEngine.LogType.Exception
                        || messages[m].type == UnityEngine.LogType.Assert) && result.errors.Count < MaxMessages)
                    {
                        result.errors.Add(text);
                    }
                    else if (messages[m].type == UnityEngine.LogType.Warning && result.warnings.Count < MaxMessages)
                    {
                        result.warnings.Add(text);
                    }
                }
            }

            if (!result.succeeded && result.errors.Count == 0)
            {
                result.errors.Add("El build terminó con " + summary.result + " sin mensajes de error (ver el log de Unity).");
            }
        }

        private static void WriteReports(Result result, string outputFolder, string reportsDirectory, DateTime startedLocal, ILog log)
        {
            try
            {
                ReportWriter.Write(outputFolder, "build_report.json", result);
                if (!string.IsNullOrEmpty(reportsDirectory))
                {
                    ReportWriter.Write(reportsDirectory, "smoke_build_" + ReportWriter.Timestamp(startedLocal) + ".json", result);
                }
            }
            catch (IOException exception)
            {
                log.Warn("No se pudo escribir el reporte del build de humo: " + exception.Message);
            }
        }
    }
}
