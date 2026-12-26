// VFXFinal · WP-19 · contrato v1
using System;
using UnityEditor;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Puntos de entrada de <c>-executeMethod</c> (anexo D, sección 4). Cada uno termina con
    /// <c>EditorApplication.Exit(código)</c>: 0 correcto, 10 generación, 11 validación, 12 build, 13 captura.
    /// Argumentos propios: <c>-vfxOnly &lt;código[,código...]&gt;</c>, <c>-vfxOut &lt;carpeta&gt;</c>, (opcional)
    /// <c>-vfxReports &lt;carpeta&gt;</c> para cambiar <c>D:\Temp\vfx\out\reports</c> y (INT-3) la bandera
    /// <c>-vfxContinue</c>: los builders de efectos que lanzan no cortan la corrida (se registran y la salida es 10).
    /// </summary>
    public static class BatchEntry
    {
        public const string DefaultBuildOut = @"D:\Temp\vfx\out\builds\humo_showcase";
        public const string DefaultGraphShotsOut = @"D:\Temp\vfx\out\capturas\grafos";

        /// <summary>C2: genera todo (grafos, assets, renderer, catálogo, escena) y valida.</summary>
        public static void GenerateAll()
        {
            Exit(RunGeneration(null), "GenerateAll");
        }

        /// <summary>C2b: <c>-vfxOnly SH-TR-03</c>: sólo los builders de ese efecto (más los pasos compartidos, idempotentes).</summary>
        public static void GenerateOnly()
        {
            string code = CommandLineArgs.Value(CommandLineArgs.Only);
            if (string.IsNullOrEmpty(code))
            {
                new PipelineLog().Error("GenerateOnly necesita -vfxOnly <código> (por ejemplo -vfxOnly SH-TR-03).");
                Exit(ExitCodes.Generation, "GenerateOnly");
                return;
            }

            Exit(RunGeneration(code), "GenerateOnly");
        }

        /// <summary>C8: valida grafos y catálogo sin regenerar.</summary>
        public static void ValidateAll()
        {
            int code;
            try
            {
                var options = new GenerationOptions { ReportsDirectory = ReportWriter.ReportsDirectory() };
                code = new GenerationPipeline(options, new PipelineLog()).Validate().exitCode;
            }
            catch (Exception exception)
            {
                new PipelineLog().Error("ValidateAll falló: " + exception);
                code = ExitCodes.Validation;
            }

            Exit(code, "ValidateAll");
        }

        /// <summary>C7: build de humo de <c>Scenes/VFX_Showcase.unity</c> en <c>-vfxOut</c> (por defecto <see cref="DefaultBuildOut"/>).</summary>
        public static void BuildShowcaseSmoke()
        {
            int code;
            var log = new PipelineLog();
            try
            {
                string output = CommandLineArgs.Value(CommandLineArgs.Out);
                ShowcaseSmokeBuild.Result result = ShowcaseSmokeBuild.Build(string.IsNullOrEmpty(output) ? DefaultBuildOut : output,
                    ReportWriter.ReportsDirectory(), log);
                code = result.Succeeded ? ExitCodes.Ok : ExitCodes.Build;
            }
            catch (Exception exception)
            {
                log.Error("BuildShowcaseSmoke falló: " + exception);
                code = ExitCodes.Build;
            }

            Exit(code, "BuildShowcaseSmoke");
        }

        /// <summary>
        /// C9 (con ventana): por ahora escribe <c>&lt;vfxOut&gt;\PENDIENTES.md</c> con la lista de grafos y el esquema de
        /// nombres de las capturas, y sale con 0. La máquina de estados de captura real está en <see cref="GraphShots"/>.
        /// </summary>
        public static void CaptureGraphsInteractive()
        {
            int code;
            var log = new PipelineLog();
            try
            {
                string output = CommandLineArgs.Value(CommandLineArgs.Out);
                string path = GraphShots.WritePending(string.IsNullOrEmpty(output) ? DefaultGraphShotsOut : output,
                    GraphShots.Plan(new PipelinePaths()), log);
                log.Info("Capturas de grafos pendientes: " + path);
                code = ExitCodes.Ok;
            }
            catch (Exception exception)
            {
                log.Error("CaptureGraphsInteractive falló: " + exception);
                code = ExitCodes.Capture;
            }

            Exit(code, "CaptureGraphsInteractive");
        }

        /// <summary>Uso manual: la misma generación que C2, sin cerrar el Editor.</summary>
        [MenuItem("VFXFinal/Generar todo")]
        private static void GenerateAllFromMenu()
        {
            var options = new GenerationOptions { ReportsDirectory = ReportWriter.ReportsDirectory() };
            BuildReport report = new GenerationPipeline(options, new PipelineLog()).Generate();
            new PipelineLog().Info("Generar todo terminó: salida " + ExitCodes.Describe(report.exitCode)
                + (string.IsNullOrEmpty(report.failedStep) ? string.Empty : " · paso " + report.failedStep + " " + report.failedBuilder));
        }

        private static int RunGeneration(string onlyCode)
        {
            try
            {
                var options = new GenerationOptions
                {
                    OnlyEffectCode = onlyCode ?? string.Empty,
                    ContinueOnError = CommandLineArgs.Has(CommandLineArgs.Continue),
                    ReportsDirectory = ReportWriter.ReportsDirectory(),
                };
                return new GenerationPipeline(options, new PipelineLog()).Generate().exitCode;
            }
            catch (Exception exception)
            {
                new PipelineLog().Error("La generación falló fuera de un paso: " + exception);
                return ExitCodes.Generation;
            }
        }

        private static void Exit(int code, string method)
        {
            new PipelineLog().Info(method + " sale con " + ExitCodes.Describe(code) + ".");
            EditorApplication.Exit(code);
        }
    }
}
