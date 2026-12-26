// VFXFinal · WP-19 · contrato v1 · WP-P4: renderer de efectos resuelto por nombre · WP-27: el catálogo del pipeline son las 39 semillas
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.Rendering;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Rendering;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>Opciones de una corrida.</summary>
    public sealed class GenerationOptions
    {
        /// <summary>Código de <c>-vfxOnly</c> (o lista separada por comas); vacío o null = todos los efectos.</summary>
        public string OnlyEffectCode = string.Empty;

        /// <summary>INT-3 (<c>-vfxContinue</c>): un builder de efecto que lanza no corta la corrida; se registra y se sigue (salida 10 al final).</summary>
        public bool ContinueOnError;

        /// <summary>Carpeta de los reportes JSON.</summary>
        public string ReportsDirectory = ReportWriter.DefaultReportsDirectory;

        /// <summary>Raíz de los assets (sólo los tests la cambian).</summary>
        public PipelinePaths Paths = new PipelinePaths();

        /// <summary>Inspector de grafos (sólo los tests lo cambian).</summary>
        public IGraphInspector Inspector = new DslGraphInspector();
    }

    /// <summary>
    /// <c>GenerateAll</c> / <c>GenerateOnly</c> / <c>ValidateAll</c> (contrato v1.1 D, anexo C WP-19). Cada paso tiene
    /// nombre, duración y conteos en el reporte; una excepción corta la corrida y nombra al builder (código 10). Si la
    /// generación termina pero hay grafos con faltas o checks que mienten, el código es 11. Nunca lanza: devuelve el
    /// reporte con <c>exitCode</c>.
    /// </summary>
    public sealed class GenerationPipeline
    {
        public const string StepSeeds = "00 Seeds";
        public const string StepSharedAssets = "01 Mallas y audio compartidos";
        public const string StepSharedGraphs = "02 Subgraphs y grafos compartidos";
        public const string StepGraphs = "03 Grafos de efectos";
        public const string StepImport = "04 Importar y validar grafos";
        public const string StepInstallers = "05 Instaladores de modelos y compartidos";
        public const string StepAssets = "06 Assets de efectos";
        public const string StepRenderer = "07 Renderer y asset de URP";
        public const string StepCatalog = "08 Catálogo";
        public const string StepScene = "09 Fichas y escena";
        public const string StepReport = "10 Reporte";

        private const int MaxErrorText = 4000;

        private readonly GenerationOptions _options;
        private readonly PipelinePaths _paths;
        private readonly PipelineLog _log;
        private BuildReport _report;
        private SeedSet _seeds;
        private GraphValidationResult _graphs;
        private CatalogBuilder.Result _catalog;
        private bool _aborted;

        public GenerationPipeline(GenerationOptions options, PipelineLog log)
        {
            _options = options ?? new GenerationOptions();
            _paths = _options.Paths ?? new PipelinePaths();
            _log = log ?? new PipelineLog();
        }

        private bool OnlyOne => !string.IsNullOrEmpty(_options.OnlyEffectCode);

        // ================================================================== generación

        /// <summary>Corre los 10 pasos del contrato D y escribe <c>generate_&lt;fechahora&gt;.json</c>.</summary>
        public BuildReport Generate()
        {
            DateTime startedLocal = DateTime.Now;
            _report = new BuildReport
            {
                kind = OnlyOne ? "GenerateOnly" : "GenerateAll",
                onlyEffect = _options.OnlyEffectCode ?? string.Empty,
                continueOnError = _options.ContinueOnError,
                startedUtc = ReportWriter.UtcNow(),
            };
            _aborted = false;
            Stopwatch total = Stopwatch.StartNew();
            bool previousAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            try
            {
                Step(StepSeeds, ImportSeeds);
                Step(StepSharedAssets, step => Call(step, "SharedAssets.BuildAll", () => SharedAssets.BuildAll(_log), true));
                Step(StepSharedGraphs, BuildSharedGraphs);
                Step(StepGraphs, BuildEffectGraphs);
                Step(StepImport, ImportAndValidateGraphs);
                Step(StepInstallers, step => Call(step, "ModelInstallerAssets.BuildAll",
                    () => ModelInstallerAssets.BuildAll(_paths, _log, step), false));
                bool rendererWasRegistered = EffectsRendererRegistered();
                Step(StepAssets, BuildEffectAssets);
                Step(StepRenderer, BuildRenderer);
                // G1 (C-12, PED-G1-05): el paso 06 configura las cámaras con el índice del renderer de efectos, pero el
                // renderer entra al asset de URP en el paso 07, que a su vez necesita los materiales del 06. En una copia
                // nueva (renderer todavía no registrado) se repite el 06 una vez, ya con el índice resuelto.
                if (!rendererWasRegistered && EffectsRendererRegistered())
                {
                    Step(StepAssets + " (otra vez: renderer registrado en el paso 07)", BuildEffectAssets);
                }

                Step(StepCatalog, BuildCatalog);
                Step(StepScene, BuildScene);
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = previousAsync;
            }

            Finish(total, startedLocal, "generate_", ExitCodes.Generation);
            return _report;
        }

        // ================================================================== validación sin regenerar

        /// <summary><c>ValidateAll</c>: grafos + catálogo existente, sin escribir assets. Escribe <c>validate_&lt;fechahora&gt;.json</c>.</summary>
        public BuildReport Validate()
        {
            DateTime startedLocal = DateTime.Now;
            _report = new BuildReport { kind = "ValidateAll", startedUtc = ReportWriter.UtcNow() };
            _aborted = false;
            Stopwatch total = Stopwatch.StartNew();
            bool previousAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            try
            {
                Step(StepImport, ImportAndValidateGraphs);
                Step(StepCatalog, step =>
                {
                    EffectCatalog catalog = CatalogBuilder.Load(_paths);
                    if (catalog == null)
                    {
                        throw new InvalidOperationException("No hay catálogo en " + _paths.CatalogAsset + ": correr GenerateAll primero.");
                    }

                    List<EffectDefinition> definitions = CatalogBuilder.DefinitionsOf(catalog);
                    var probe = new AssetDatabaseCatalogProbe(_graphs, _options.Inspector);
                    CatalogValidator.Result checks = CatalogValidator.Validate(definitions, _paths, probe, false, null,
                        _options.ReportsDirectory, _log);
                    RecordChecks(step, checks, definitions.Count);
                });
            }
            finally
            {
                ShaderUtil.allowAsyncCompilation = previousAsync;
            }

            Finish(total, startedLocal, "validate_", ExitCodes.Validation);   // en validación, un corte es falla de validación
            return _report;
        }

        // ================================================================== pasos

        private void ImportSeeds(StepEntry step)
        {
            _seeds = LogroCatalogSource.Load(PipelinePaths.ToFileSystem(_paths.Seeds));   // WP-27: 29 de Fase 1 + 10 de logro (Seeds/ y Seeds/Logros/)
            step.items = _seeds.Seeds.Count;
            if (!_seeds.Ok)
            {
                throw new InvalidOperationException("Seeds con errores en " + _paths.Seeds + ":\n" + _seeds.Describe());
            }

            if (OnlyOne)
            {
                string[] codes = EffectCodeList.Parse(_options.OnlyEffectCode);
                for (int i = 0; i < codes.Length; i++)
                {
                    if (_seeds.Find(codes[i]) == null)
                    {
                        throw new InvalidOperationException("-vfxOnly " + codes[i] + ": no hay seed con ese código.");
                    }
                }
            }

            _log.Info("Seeds: " + _seeds.Seeds.Count + " importados.");
        }

        /// <summary>G1 (C-12): ¿el asset de URP activo ya tiene el renderer de efectos? (búsqueda por nombre, sin avisos).</summary>
        private static bool EffectsRendererRegistered()
        {
            var active = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline
                as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
            return ShowcaseRendererIndex.IndexOf(active) >= 0;
        }

        private void BuildSharedGraphs(StepEntry step)
        {
            Call(step, "SharedSubGraphs.BuildAll", () => SharedSubGraphs.BuildAll(_log), false);

            // Opcionales de WP-16c: si existen, se llaman (por reflexión, para no depender de que estén).
            CallOptionalStatic(step, "DaVinci.VFXFinal.Editor.Shared.SharedVfxSubGraphs");
            CallOptionalStatic(step, "DaVinci.VFXFinal.Editor.Shared.SharedParticleGraphs");
            // G2a (PED-W17-02): forja F2 (mallas y subgrafos compartidos de la Fase 2), después de los compartidos de Fase 1.
            CallOptionalStatic(step, "DaVinci.VFXFinal.Editor.F2.F2Forja");
            Refresh();
        }

        private void BuildEffectGraphs(StepEntry step)
        {
            List<BuilderDiscovery.Found<IEffectGraphBuilder>> builders = BuilderDiscovery.OnlyCode(
                BuilderDiscovery.GraphBuilders(), _options.OnlyEffectCode, b => b.EffectCode);
            step.items = builders.Count;
            WarnIfNone(builders.Count, "builders de grafos");
            var context = new GraphBuildContext(_paths, _log);
            for (int i = 0; i < builders.Count; i++)
            {
                BuilderDiscovery.Found<IEffectGraphBuilder> found = builders[i];
                var entry = new BuilderEntry { builder = found.Name, effectCode = found.Instance.EffectCode ?? string.Empty };
                step.builders.Add(entry);
                Stopwatch watch = Stopwatch.StartNew();
                context.BeginBuilder();
                try
                {
                    found.Instance.Build(context);
                    context.EndBuilder(found.Name);
                }
                catch (Exception exception)
                {
                    entry.ok = false;
                    entry.error = Describe(exception);
                    if (!_options.ContinueOnError)
                    {
                        throw new BuilderFailedException(found.Name, exception);
                    }

                    RecordContinuedFailure(step, entry, exception);
                }
                finally
                {
                    entry.seconds = watch.Elapsed.TotalSeconds;
                    context.Ledger.CopyTo(entry);
                    step.created += entry.created;
                    step.updated += entry.updated;
                }
            }

            Refresh();
        }

        /// <summary>INT-3 (<c>-vfxContinue</c>): anota la falla del builder (reporte + log) y deja seguir la corrida.</summary>
        private void RecordContinuedFailure(StepEntry step, BuilderEntry entry, Exception exception)
        {
            Exception root = exception is TargetInvocationException && exception.InnerException != null ? exception.InnerException : exception;
            string line = (string.IsNullOrEmpty(entry.effectCode) ? "?" : entry.effectCode) + " · " + entry.builder + " · "
                + root.GetType().Name + ": " + root.Message;
            step.errors++;
            step.ok = false;
            step.messages.Add("FALLA (sigue por -vfxContinue): " + line);
            _report.builderFailures.Add(line);
            _log.Error("Builder falló (sigue por -vfxContinue): " + line + "\n" + root);
        }

        private void ImportAndValidateGraphs(StepEntry step)
        {
            Refresh();
            _graphs = GraphValidator.Run(_paths, _options.Inspector, _options.ReportsDirectory, _log);
            step.items = _graphs.Graphs.Count;
            if (!string.IsNullOrEmpty(_graphs.ReportPath))
            {
                _report.files.Add(_graphs.ReportPath);
            }

            // Con -vfxOnly, sólo los grafos de ese efecto (los de su seed o con su código en el nombre) cortan el gate;
            // las faltas de los demás quedan en graphs.json y en los mensajes del paso.
            var only = new List<SeedDto>();
            if (OnlyOne && _seeds != null)
            {
                string[] codes = EffectCodeList.Parse(_options.OnlyEffectCode);
                for (int c = 0; c < codes.Length; c++)
                {
                    SeedDto seed = _seeds.Find(codes[c]);
                    if (seed != null)
                    {
                        only.Add(seed);
                    }
                }
            }

            int gating = 0;
            for (int i = 0; i < _graphs.Graphs.Count; i++)
            {
                GraphMetrics metrics = _graphs.Graphs[i];
                if (metrics.ok)
                {
                    continue;
                }

                bool counts = !OnlyOne;
                for (int s = 0; !counts && s < only.Count; s++)
                {
                    counts = BelongsTo(metrics.path, only[s]);
                }
                if (counts)
                {
                    gating++;
                }

                step.messages.Add((counts ? string.Empty : "(fuera de -vfxOnly) ") + metrics.path + ": " + string.Join("; ", metrics.faults));
            }

            step.errors = gating;
            _report.graphFaults = gating;
        }

        private bool BelongsTo(string graphPath, SeedDto seed)
        {
            string fileName = Path.GetFileName(graphPath);
            if (fileName.StartsWith(seed.code + "_", StringComparison.Ordinal))
            {
                return true;
            }

            for (int i = 0; seed.graphs != null && i < seed.graphs.Length; i++)
            {
                if (string.Equals(_paths.ToAssetPath(seed.graphs[i]), graphPath, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private void BuildEffectAssets(StepEntry step)
        {
            List<BuilderDiscovery.Found<IEffectAssetBuilder>> builders = BuilderDiscovery.OnlyCode(
                BuilderDiscovery.AssetBuilders(), _options.OnlyEffectCode, b => b.EffectCode);
            step.items = builders.Count;
            WarnIfNone(builders.Count, "builders de assets");
            var context = new AssetBuildContext(_paths, _seeds, _log);
            for (int i = 0; i < builders.Count; i++)
            {
                BuilderDiscovery.Found<IEffectAssetBuilder> found = builders[i];
                var entry = new BuilderEntry
                {
                    builder = found.Name,
                    effectCode = found.Instance.EffectCode ?? string.Empty,
                    order = found.Instance.Order,
                };
                step.builders.Add(entry);
                Stopwatch watch = Stopwatch.StartNew();
                context.BeginBuilder();
                try
                {
                    found.Instance.Build(context);
                    context.EndBuilder(found.Name);
                }
                catch (Exception exception)
                {
                    entry.ok = false;
                    entry.error = Describe(exception);
                    if (!_options.ContinueOnError)
                    {
                        throw new BuilderFailedException(found.Name, exception);
                    }

                    context.AbandonBuilder();
                    RecordContinuedFailure(step, entry, exception);
                }
                finally
                {
                    entry.seconds = watch.Elapsed.TotalSeconds;
                    context.Ledger.CopyTo(entry);
                    step.created += entry.created;
                    step.updated += entry.updated;
                }
            }

            AssetDatabase.SaveAssets();
            Refresh();
        }

        private void BuildRenderer(StepEntry step)
        {
            Call(step, "RendererDataBuilder.Build", () => RendererDataBuilder.Build(_log), false);
            Call(step, "UrpAssetPatcher.Apply", () => UrpAssetPatcher.Apply(_log), false);
            // WP-P4: el índice ya no es un 2 fijo; se informa el resuelto por nombre en cada asset de URP del perfil.
            foreach (string line in UrpAssetPatcher.Describe(UrpAssetPatcher.DetectProfile(), ProjectRenderingProfile.EffectsRendererName))
            {
                step.messages.Add("renderer de efectos: " + line);
            }

            AssetDatabase.SaveAssets();
        }

        private void BuildCatalog(StepEntry step)
        {
            _catalog = CatalogBuilder.Build(_paths, _seeds, _log);
            step.items = _catalog.Definitions.Count;
            step.created = _catalog.Created;
            step.updated = _catalog.Updated;

            var probe = new AssetDatabaseCatalogProbe(_graphs, _options.Inspector);
            CatalogValidator.Result checks = CatalogValidator.Validate(_catalog.Definitions, _paths, probe, true,
                _options.OnlyEffectCode, _options.ReportsDirectory, _log);
            RecordChecks(step, checks, _catalog.Definitions.Count);
            AssetDatabase.SaveAssets();
        }

        private void BuildScene(StepEntry step)
        {
            EffectCatalog catalog = _catalog != null ? _catalog.Catalog : CatalogBuilder.Load(_paths);
            if (catalog == null)
            {
                throw new InvalidOperationException("No hay catálogo para armar la escena.");
            }

            // FichaPrefabBuilder (WP-18) es opcional para el pipeline: si expone Build(ILog) o Build(ILog, EffectCatalog)
            // se llama antes de la escena; si no, la escena arma sus fichas.
            CallOptionalStatic(step, "DaVinci.VFXFinal.Editor.Showcase.FichaPrefabBuilder", catalog);
            Call(step, "ShowcaseSceneBuilder.Build", () => ShowcaseSceneBuilder.Build(_log, catalog), false);
            AssetDatabase.SaveAssets();
            Refresh();
            step.items = CatalogBuilder.DefinitionsOf(catalog).Count;
        }

        // ================================================================== infraestructura

        private void Step(string name, Action<StepEntry> body)
        {
            StepEntry step = _report.AddStep(name);
            if (_aborted)
            {
                step.skipped = true;
                step.ok = false;
                step.messages.Add("no corrió: un paso anterior falló");
                return;
            }

            _log.Info("Paso " + name + "...");
            Stopwatch watch = Stopwatch.StartNew();
            try
            {
                body(step);
            }
            catch (BuilderFailedException failure)
            {
                Abort(step, name, failure.Builder, failure.InnerException ?? failure);
            }
            catch (Exception exception)
            {
                Abort(step, name, string.Empty, exception);
            }
            finally
            {
                step.seconds = watch.Elapsed.TotalSeconds;
                _log.Info("Paso " + name + ": " + (step.ok ? "listo" : "FALLÓ") + " en " + step.seconds.ToString("0.00") + " s.");
            }
        }

        private void Abort(StepEntry step, string stepName, string builder, Exception exception)
        {
            step.ok = false;
            step.errors++;
            _aborted = true;
            _report.failedStep = stepName;
            _report.failedBuilder = builder ?? string.Empty;
            _report.error = Describe(exception);
            step.messages.Add("FALLA" + (string.IsNullOrEmpty(builder) ? string.Empty : " en " + builder) + ": " + exception.Message);
            _log.Error("Generación cortada en el paso " + stepName
                + (string.IsNullOrEmpty(builder) ? string.Empty : ", builder " + builder) + ":\n" + exception);
        }

        /// <summary>Corre un punto de entrada y, si lanza, lo nombra como builder.</summary>
        private void Call(StepEntry step, string name, Action action, bool refreshAfter)
        {
            var entry = new BuilderEntry { builder = name };
            step.builders.Add(entry);
            step.items++;
            Stopwatch watch = Stopwatch.StartNew();
            try
            {
                action();
            }
            catch (Exception exception)
            {
                entry.ok = false;
                entry.error = Describe(exception);
                throw new BuilderFailedException(name, exception);
            }
            finally
            {
                entry.seconds = watch.Elapsed.TotalSeconds;
            }

            if (refreshAfter)
            {
                Refresh();
            }
        }

        /// <summary>
        /// Llama <c>public static Build(ILog)</c> / <c>BuildAll(ILog)</c> (o con un <see cref="EffectCatalog"/> de segundo
        /// argumento) de un tipo opcional del mismo assembly, si existe.
        /// </summary>
        private void CallOptionalStatic(StepEntry step, string typeName, EffectCatalog catalog = null)
        {
            Type type = typeof(GenerationPipeline).Assembly.GetType(typeName, false);
            if (type == null)
            {
                step.messages.Add(typeName + ": no está (opcional)");
                return;
            }

            const BindingFlags Flags = BindingFlags.Public | BindingFlags.Static;
            MethodInfo method = type.GetMethod("BuildAll", Flags, null, new[] { typeof(ILog) }, null)
                ?? type.GetMethod("Build", Flags, null, new[] { typeof(ILog) }, null);
            object[] arguments = { _log };
            if (method == null && catalog != null)
            {
                method = type.GetMethod("Build", Flags, null, new[] { typeof(ILog), typeof(EffectCatalog) }, null);
                arguments = new object[] { _log, catalog };
            }

            if (method == null)
            {
                step.messages.Add(typeName + ": existe pero no expone Build/BuildAll(ILog); no se llama");
                return;
            }

            string name = type.Name + "." + method.Name;
            Call(step, name, () =>
            {
                try
                {
                    method.Invoke(null, arguments);
                }
                catch (TargetInvocationException exception) when (exception.InnerException != null)
                {
                    throw new InvalidOperationException(exception.InnerException.Message, exception.InnerException);
                }
            }, false);
        }

        private void RecordChecks(StepEntry step, CatalogValidator.Result checks, int effects)
        {
            step.items = Math.Max(step.items, effects);
            step.errors = checks.Report.failing;
            _report.catalogFailures = checks.Report.failing;
            if (!string.IsNullOrEmpty(checks.ReportPath))
            {
                _report.files.Add(checks.ReportPath);
            }

            for (int i = 0; i < checks.Failures.Count; i++)
            {
                step.messages.Add(checks.Failures[i]);
            }
        }

        private void WarnIfNone(int count, string what)
        {
            if (count == 0 && OnlyOne)
            {
                _log.Warn("-vfxOnly " + _options.OnlyEffectCode + ": no hay " + what + " para ese código.");
            }
        }

        private void Finish(Stopwatch total, DateTime startedLocal, string prefix, int abortCode)
        {
            StepEntry reportStep = _report.AddStep(StepReport);
            _report.finishedUtc = ReportWriter.UtcNow();
            _report.totalSeconds = total.Elapsed.TotalSeconds;
            if (_aborted || _report.builderFailures.Count > 0)
            {
                _report.exitCode = abortCode;
                if (_report.builderFailures.Count > 0)
                {
                    _log.Error("Builders que fallaron (" + _report.builderFailures.Count + "):\n  " + string.Join("\n  ", _report.builderFailures));
                }
            }
            else if (_report.graphFaults > 0 || _report.catalogFailures > 0)
            {
                _report.exitCode = ExitCodes.Validation;
            }
            else
            {
                _report.exitCode = ExitCodes.Ok;
            }

            _report.success = _report.exitCode == ExitCodes.Ok;
            _report.warnings.AddRange(_log.Warnings);
            _report.errors.AddRange(_log.Errors);
            try
            {
                string path = ReportWriter.Write(_options.ReportsDirectory, prefix + ReportWriter.Timestamp(startedLocal) + ".json", _report);
                reportStep.messages.Add(path);
                _log.Info("Reporte: " + path + " · salida " + ExitCodes.Describe(_report.exitCode));
            }
            catch (IOException exception)
            {
                reportStep.ok = false;
                _log.Error("No se pudo escribir el reporte: " + exception.Message);
            }
            catch (UnauthorizedAccessException exception)
            {
                reportStep.ok = false;
                _log.Error("No se pudo escribir el reporte: " + exception.Message);
            }
        }

        private static void Refresh()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        }

        private static string Describe(Exception exception)
        {
            string text = exception.GetType().Name + ": " + exception.Message + "\n" + exception.StackTrace;
            return text.Length > MaxErrorText ? text.Substring(0, MaxErrorText) : text;
        }

        /// <summary>Lleva el nombre del builder que lanzó hasta <see cref="Step"/>.</summary>
        private sealed class BuilderFailedException : Exception
        {
            public BuilderFailedException(string builder, Exception inner)
                : base(builder + ": " + inner.Message, inner)
            {
                Builder = builder;
            }

            public string Builder { get; }
        }
    }

    /// <summary>
    /// Rutas del pipeline. Todo lo que reciben los builders es relativo a <see cref="Root"/> (<c>Assets/E_VFX/Final</c>);
    /// sólo los tests usan otra raíz.
    /// </summary>
    public sealed class PipelinePaths
    {
        public const string DefaultRoot = "Assets/E_VFX/Final";

        /// <summary>Carpetas donde los builders pueden escribir (anexo B 11.1).</summary>
        public static readonly string[] GeneratedFolders =
        {
            "Shaders", "VFXGraphs", "Materials", "Prefabs", "Data", "Textures", "Meshes", "Audio", "Scenes",
        };

        public PipelinePaths() : this(DefaultRoot)
        {
        }

        public PipelinePaths(string root)
        {
            if (string.IsNullOrWhiteSpace(root))
            {
                throw new ArgumentException("Falta la raíz.", nameof(root));
            }

            Root = Normalize(root).TrimEnd('/');
            if (!Root.StartsWith("Assets/", StringComparison.Ordinal) && Root != "Assets")
            {
                throw new ArgumentException("La raíz debe estar bajo Assets/: " + root, nameof(root));
            }
        }

        public string Root { get; }

        public string Seeds => Root + "/Seeds";

        public string CatalogAsset => Root + "/Data/Catalog/EffectCatalog.asset";

        public string ShowcaseScene => Root + "/Scenes/VFX_Showcase.unity";

        public string DefinitionAsset(string code, string slug)
        {
            return Root + "/Data/Catalog/" + code + "_" + slug + ".asset";
        }

        public string StationPrefab(string code, string slug)
        {
            return Root + "/Prefabs/Stations/" + code + "_" + slug + "_Station.prefab";
        }

        /// <summary>
        /// Ruta completa de una relativa a la raíz. Rechaza rutas absolutas, con "..", vacías o de otra carpeta de Assets.
        /// Acepta también la ruta ya completa (con el prefijo de la raíz).
        /// </summary>
        public string ToAssetPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentException("Ruta vacía.", nameof(relativePath));
            }

            string relative = Normalize(relativePath.Trim());
            if (relative.StartsWith(Root + "/", StringComparison.Ordinal))
            {
                relative = relative.Substring(Root.Length + 1);
            }

            if (relative.StartsWith("/", StringComparison.Ordinal) || relative.IndexOf(':') >= 0
                || relative.StartsWith("Assets/", StringComparison.Ordinal) || relative.StartsWith("Packages/", StringComparison.Ordinal))
            {
                throw new ArgumentException("La ruta " + relativePath + " debe ser relativa a " + Root + "/.", nameof(relativePath));
            }

            string[] parts = relative.Split('/');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0 || parts[i] == "." || parts[i] == "..")
                {
                    throw new ArgumentException("La ruta " + relativePath + " tiene segmentos vacíos, '.' o '..'.", nameof(relativePath));
                }
            }

            return Root + "/" + relative;
        }

        /// <summary>
        /// Como <see cref="ToAssetPath"/>, pero además exige una carpeta generada como primer segmento y la extensión
        /// <paramref name="extension"/> (si no es null).
        /// </summary>
        public string Generated(string relativePath, string extension)
        {
            string assetPath = ToAssetPath(relativePath);
            string relative = ToRelative(assetPath);
            int slash = relative.IndexOf('/');
            string top = slash > 0 ? relative.Substring(0, slash) : string.Empty;
            if (Array.IndexOf(GeneratedFolders, top) < 0)
            {
                throw new ArgumentException("La ruta " + relativePath + " no está en una carpeta generada ("
                    + string.Join(", ", GeneratedFolders) + ").", nameof(relativePath));
            }

            if (!string.IsNullOrEmpty(extension) && !assetPath.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("La ruta " + relativePath + " debe terminar en " + extension + ".", nameof(relativePath));
            }

            return assetPath;
        }

        public string ToRelative(string assetPath)
        {
            string normalized = Normalize(assetPath);
            return normalized.StartsWith(Root + "/", StringComparison.Ordinal) ? normalized.Substring(Root.Length + 1) : normalized;
        }

        public static string Normalize(string path)
        {
            return (path ?? string.Empty).Replace('\\', '/');
        }

        /// <summary>Ruta del disco de una ruta de assets (relativa a la carpeta del proyecto).</summary>
        public static string ToFileSystem(string assetPath)
        {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            return Path.Combine(projectRoot, Normalize(assetPath)).Replace('\\', '/');
        }
    }

    /// <summary>Crea carpetas de assets con <c>AssetDatabase.CreateFolder</c> (así existen sus .meta y el GUID es estable).</summary>
    public static class AssetFolders
    {
        /// <summary>Crea (si falta) la carpeta que contiene a <paramref name="assetPath"/>.</summary>
        public static void EnsureFor(string assetPath)
        {
            string normalized = PipelinePaths.Normalize(assetPath);
            int slash = normalized.LastIndexOf('/');
            if (slash > 0)
            {
                Ensure(normalized.Substring(0, slash));
            }
        }

        /// <summary>Crea (si falta) la carpeta <paramref name="folder"/> y sus padres.</summary>
        public static void Ensure(string folder)
        {
            string normalized = PipelinePaths.Normalize(folder).TrimEnd('/');
            if (normalized.Length == 0 || AssetDatabase.IsValidFolder(normalized))
            {
                return;
            }

            int slash = normalized.LastIndexOf('/');
            if (slash <= 0)
            {
                throw new ArgumentException("Carpeta inválida: " + folder, nameof(folder));
            }

            string parent = normalized.Substring(0, slash);
            Ensure(parent);
            string guid = AssetDatabase.CreateFolder(parent, normalized.Substring(slash + 1));
            if (string.IsNullOrEmpty(guid))
            {
                throw new IOException("AssetDatabase.CreateFolder no pudo crear " + normalized + ".");
            }
        }
    }
}
