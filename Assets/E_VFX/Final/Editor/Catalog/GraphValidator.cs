// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Pipeline;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>Métricas de un grafo (plan 11.4). Una fila de <c>graphs.json</c>.</summary>
    [Serializable]
    public sealed class GraphMetrics
    {
        public string path = string.Empty;            // Assets/E_VFX/Final/...
        public string kind = string.Empty;            // shadergraph, shadersubgraph, vfx
        public bool exists;
        public string inspectError = string.Empty;
        public int nodes;
        public int groups;
        public int stickyNotes;
        public int subGraphs;
        public int systems;                           // sólo VFX
        public int dslErrors;                         // Errors del reporte del DSL
        public int compileErrors;                     // ShaderUtil.GetShaderMessages (sólo .shadergraph)
        public string[] compileMessages = new string[0];
        public bool vertexPositionConnected;
        public string target = string.Empty;          // si el DSL lo informa
        public string[] nodeTypes = new string[0];
        public string[] nonCursadaNodesWithoutNote = new string[0];
        public string[] propertyNames = new string[0];
        public string[] exposedProperties = new string[0];
        public string[] outputShaderGraphs = new string[0];
        public string[] namingViolations = new string[0];
        public bool fileNameOk = true;
        public string[] notes = new string[0];        // avisos que no son faltas
        public string[] faults = new string[0];       // faltas del gate Q5
        public bool ok;

        public int Errors => dslErrors + compileErrors;
    }

    /// <summary>De dónde salen las métricas de un grafo (el DSL real o un doble en los tests).</summary>
    public interface IGraphInspector
    {
        GraphMetrics Inspect(string assetPath);
    }

    /// <summary>Inspector real: <c>Sg.Inspect</c> / <c>Vfx.Inspect</c> + mensajes del compilador de shaders.</summary>
    public sealed class DslGraphInspector : IGraphInspector
    {
        private const int MaxMessages = 20;

        public GraphMetrics Inspect(string assetPath)
        {
            var metrics = new GraphMetrics { path = assetPath, kind = GraphValidator.KindOf(assetPath) };
            metrics.exists = File.Exists(PipelinePaths.ToFileSystem(assetPath));
            if (!metrics.exists)
            {
                GraphValidator.Evaluate(metrics);
                return metrics;
            }

            try
            {
                if (metrics.kind == GraphValidator.KindShaderGraph || metrics.kind == GraphValidator.KindSubGraph)
                {
                    SgReport report = Sg.Inspect(assetPath);
                    if (report != null)
                    {
                        metrics.nodes = report.Nodes;
                        metrics.groups = report.Groups;
                        metrics.stickyNotes = report.StickyNotes;
                        metrics.subGraphs = report.SubGraphs;
                        metrics.dslErrors = report.Errors;
                        metrics.vertexPositionConnected = report.VertexPositionConnected;
                        metrics.nodeTypes = report.NodeTypes ?? new string[0];
                        metrics.propertyNames = report.PropertyNames ?? new string[0];
                        metrics.nonCursadaNodesWithoutNote = report.NonCursadaNodesWithoutNote ?? new string[0];
                        metrics.target = OptionalString(report, "Target", "TargetName", "Material");
                    }

                    if (metrics.kind == GraphValidator.KindShaderGraph)
                    {
                        ReadShaderMessages(assetPath, metrics);
                    }
                }
                else if (metrics.kind == GraphValidator.KindVfx)
                {
                    VfxReport report = Vfx.Inspect(assetPath);
                    if (report != null)
                    {
                        metrics.systems = report.Systems;
                        metrics.groups = report.Groups;
                        metrics.stickyNotes = report.StickyNotes;
                        metrics.subGraphs = report.Subgraphs;
                        metrics.dslErrors = report.Errors;
                        metrics.exposedProperties = report.ExposedProperties ?? new string[0];
                        metrics.outputShaderGraphs = report.OutputsShaderGraphs ?? new string[0];
                        metrics.nodeTypes = OptionalStrings(report, "OperatorTypes", "BlockTypes", "NodeTypes");
                        metrics.nodes = Math.Max(OptionalInt(report, "Nodes"), metrics.nodeTypes.Length);
                    }
                }
            }
            catch (Exception exception)
            {
                metrics.inspectError = exception.GetType().Name + ": " + exception.Message;
            }

            GraphValidator.Evaluate(metrics);
            return metrics;
        }

        private static void ReadShaderMessages(string assetPath, GraphMetrics metrics)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
            if (shader == null)
            {
                metrics.compileErrors++;
                metrics.compileMessages = new[] { "no hay Shader importado para el grafo" };
                return;
            }

            ShaderMessage[] messages = ShaderUtil.GetShaderMessages(shader);
            var errors = new List<string>();
            for (int i = 0; messages != null && i < messages.Length; i++)
            {
                if (messages[i].severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error)
                {
                    metrics.compileErrors++;
                    if (errors.Count < MaxMessages)
                    {
                        errors.Add(messages[i].message + " (línea " + messages[i].line + ")");
                    }
                }
            }

            if (metrics.compileErrors == 0 && ShaderUtil.ShaderHasError(shader))
            {
                metrics.compileErrors = 1;
                errors.Add("ShaderUtil.ShaderHasError = true");
            }

            metrics.compileMessages = errors.ToArray();
        }

        // Campos o propiedades que el DSL puede agregar más adelante (se leen si existen).

        private static string OptionalString(object source, params string[] names)
        {
            object value = OptionalMember(source, names);
            return value != null ? value.ToString() : string.Empty;
        }

        private static string[] OptionalStrings(object source, params string[] names)
        {
            var all = new List<string>();
            for (int i = 0; i < names.Length; i++)
            {
                if (OptionalMember(source, names[i]) is string[] values)
                {
                    all.AddRange(values);
                }
            }

            return all.ToArray();
        }

        private static int OptionalInt(object source, string name)
        {
            return OptionalMember(source, name) is int value ? value : 0;
        }

        private static object OptionalMember(object source, params string[] names)
        {
            Type type = source.GetType();
            const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public;
            for (int i = 0; i < names.Length; i++)
            {
                FieldInfo field = type.GetField(names[i], Flags);
                if (field != null)
                {
                    return field.GetValue(source);
                }

                PropertyInfo property = type.GetProperty(names[i], Flags);
                if (property != null && property.GetIndexParameters().Length == 0)
                {
                    return property.GetValue(source);
                }
            }

            return null;
        }
    }

    /// <summary>Convención de nombres de propiedades (plan 11.3).</summary>
    public static class PropertyNaming
    {
        public const int MinDisplayLength = 3;
        public const int MaxDisplayLength = 32;

        private static readonly Regex Exposed = new Regex(@"^_[A-Z][A-Za-z0-9]*$");
        private static readonly Regex Global = new Regex(@"^_VFX_[A-Z][A-Za-z0-9]*$");
        private static readonly Regex Word = new Regex(@"^[A-ZÁÉÍÓÚÑÜ0-9][A-Za-zÁÉÍÓÚÑÜáéíóúñü0-9]*$");
        private static readonly Regex WithReference = new Regex(@"^(.+?)\s*\((_[A-Za-z0-9_]+)\)$");

        /// <summary>Nombres por defecto de Shader Graph y VFX Graph (prohibidos).</summary>
        private static readonly HashSet<string> Defaults = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Float", "Vector1", "Vector2", "Vector3", "Vector4", "Color", "Texture2D", "Texture2D Array", "Texture3D",
            "Cubemap", "Virtual Texture", "Boolean", "Bool", "Gradient", "Matrix2", "Matrix3", "Matrix4", "Sampler State",
            "Integer", "Int", "Uint", "Position", "Texture", "Mesh", "Property", "New Property",
        };

        /// <summary>null si el nombre cumple; si no, el motivo. Acepta "Nombre", "_Referencia", "Nombre|_Ref" y "Nombre (_Ref)".</summary>
        public static string Check(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "nombre vacío";
            }

            string trimmed = name.Trim();
            int bar = trimmed.IndexOf('|');
            if (bar >= 0)
            {
                return Combine(Check(trimmed.Substring(0, bar)), Check(trimmed.Substring(bar + 1)));
            }

            Match withReference = WithReference.Match(trimmed);
            if (withReference.Success)
            {
                return Combine(CheckDisplay(withReference.Groups[1].Value), CheckReference(withReference.Groups[2].Value));
            }

            return trimmed[0] == '_' ? CheckReference(trimmed) : CheckDisplay(trimmed);
        }

        public static string CheckReference(string reference)
        {
            if (Global.IsMatch(reference) || Exposed.IsMatch(reference))
            {
                return null;
            }

            return "\"" + reference + "\": la referencia debe ser _PascalCase (expuesta) o _VFX_PascalCase (global)";
        }

        public static string CheckDisplay(string display)
        {
            if (display.Length < MinDisplayLength || display.Length > MaxDisplayLength)
            {
                return "\"" + display + "\": el nombre visible debe tener entre " + MinDisplayLength + " y " + MaxDisplayLength + " caracteres";
            }

            if (Defaults.Contains(display))
            {
                return "\"" + display + "\": es un nombre por defecto";
            }

            if (display.IndexOf("  ", StringComparison.Ordinal) >= 0 || display.Trim() != display)
            {
                return "\"" + display + "\": espacios de más";
            }

            string[] words = display.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (!Word.IsMatch(words[i]))
                {
                    return "\"" + display + "\": cada palabra empieza con mayúscula y sólo lleva letras o números (\"" + words[i] + "\")";
                }
            }

            return null;
        }

        private static string Combine(string a, string b)
        {
            if (a == null)
            {
                return b;
            }

            return b == null ? a : a + "; " + b;
        }
    }

    /// <summary>Nombres de nodos normalizados para comparar ("SineNode", "Sine", "UnityEditor.ShaderGraph.SineNode" -> "sine").</summary>
    public static class NodeNames
    {
        public static string Normalize(string nodeType)
        {
            if (string.IsNullOrEmpty(nodeType))
            {
                return string.Empty;
            }

            string name = nodeType;
            int dot = name.LastIndexOf('.');
            if (dot >= 0 && dot < name.Length - 1)
            {
                name = name.Substring(dot + 1);
            }

            name = name.Replace(" ", string.Empty).Replace("_", string.Empty).ToLowerInvariant();
            if (name.Length > 4 && name.EndsWith("node", StringComparison.Ordinal))
            {
                name = name.Substring(0, name.Length - 4);
            }

            return name;
        }

        public static bool ContainsAny(IEnumerable<string> nodeTypes, HashSet<string> normalizedNames, out string found)
        {
            found = null;
            if (nodeTypes == null)
            {
                return false;
            }

            foreach (string type in nodeTypes)
            {
                if (normalizedNames.Contains(Normalize(type)))
                {
                    found = type;
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Resultado de recorrer los grafos.</summary>
    public sealed class GraphValidationResult
    {
        public readonly List<GraphMetrics> Graphs = new List<GraphMetrics>();

        public int Faults { get; internal set; }

        public int CompileErrors { get; internal set; }

        public string ReportPath { get; internal set; } = string.Empty;

        public bool Passed => Faults == 0;

        public GraphMetrics Find(string assetPath)
        {
            for (int i = 0; i < Graphs.Count; i++)
            {
                if (string.Equals(Graphs[i].path, assetPath, StringComparison.OrdinalIgnoreCase))
                {
                    return Graphs[i];
                }
            }

            return null;
        }
    }

    [Serializable]
    public sealed class GraphsReport
    {
        public int schema = 1;
        public string generatedUtc = string.Empty;
        public string root = string.Empty;
        public int total;
        public int withFaults;
        public int compileErrors;
        public List<GraphMetrics> graphs = new List<GraphMetrics>();
    }

    /// <summary>
    /// Recorre todos los <c>.shadergraph</c>, <c>.shadersubgraph</c> y <c>.vfx</c> bajo <c>Assets/E_VFX/Final</c>, los
    /// inspecciona y escribe <c>out\reports\graphs.json</c> (plan 11.4). Una falta en cualquier grafo es falla del gate Q5.
    /// </summary>
    public static class GraphValidator
    {
        public const string KindShaderGraph = "shadergraph";
        public const string KindSubGraph = "shadersubgraph";
        public const string KindVfx = "vfx";
        public const string ReportFileName = "graphs.json";

        private static readonly Regex EffectGraphName = new Regex(@"^(SH-(OP|TR|EL)|PP|PS|EC|EX)-\d{2}_[A-Z][A-Za-z0-9_]*$");
        private static readonly Regex SharedSubGraphName = new Regex(@"^SGS_[A-Z][A-Za-z0-9_]*$");
        private static readonly Regex SharedVfxName = new Regex(@"^(VFXS?|PS)_[A-Z][A-Za-z0-9_]*$");   // VFX_Fuego, VFXS_*, PS_Humo (compartidos)

        public static string KindOf(string path)
        {
            string extension = Path.GetExtension(path ?? string.Empty).ToLowerInvariant();
            switch (extension)
            {
                case ".shadergraph": return KindShaderGraph;
                case ".shadersubgraph": return KindSubGraph;
                case ".vfx": return KindVfx;
                default: return string.Empty;
            }
        }

        /// <summary>Rutas (Assets/...) de todos los grafos bajo la raíz (sin <c>_Spikes/</c>), ordenadas.</summary>
        public static List<string> FindGraphs(PipelinePaths paths)
        {
            var result = new List<string>();
            string fileSystemRoot = PipelinePaths.ToFileSystem(paths.Root);
            if (!Directory.Exists(fileSystemRoot))
            {
                return result;
            }

            string[] files = Directory.GetFiles(fileSystemRoot, "*", SearchOption.AllDirectories);
            for (int i = 0; i < files.Length; i++)
            {
                if (KindOf(files[i]).Length == 0)
                {
                    continue;
                }

                string relative = files[i].Substring(fileSystemRoot.Length).Replace('\\', '/').TrimStart('/');
                if (relative.StartsWith("_Spikes/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;   // carpeta temporal de los spikes: no es parte del showcase
                }

                result.Add(paths.Root + "/" + relative);
            }

            result.Sort(StringComparer.Ordinal);
            return result;
        }

        /// <summary>Inspecciona todos los grafos y escribe graphs.json en <paramref name="reportsDirectory"/> (si no es null).</summary>
        public static GraphValidationResult Run(PipelinePaths paths, IGraphInspector inspector, string reportsDirectory, ILog log)
        {
            var result = new GraphValidationResult();
            List<string> graphs = FindGraphs(paths);
            for (int i = 0; i < graphs.Count; i++)
            {
                result.Graphs.Add(inspector.Inspect(graphs[i]));
            }

            var report = new GraphsReport { generatedUtc = ReportWriter.UtcNow(), root = paths.Root };
            for (int i = 0; i < result.Graphs.Count; i++)
            {
                GraphMetrics metrics = result.Graphs[i];
                report.graphs.Add(metrics);
                if (!metrics.ok)
                {
                    result.Faults++;
                    log.Error("Grafo con faltas: " + metrics.path + ": " + string.Join("; ", metrics.faults));
                }

                result.CompileErrors += metrics.Errors;
            }

            report.total = result.Graphs.Count;
            report.withFaults = result.Faults;
            report.compileErrors = result.CompileErrors;
            if (!string.IsNullOrEmpty(reportsDirectory))
            {
                result.ReportPath = ReportWriter.Write(reportsDirectory, ReportFileName, report);
            }

            log.Info("Grafos: " + report.total + " inspeccionados, " + report.withFaults + " con faltas, "
                + report.compileErrors + " errores de compilación.");
            return result;
        }

        /// <summary>Calcula nombres, faltas y <c>ok</c> de una métrica ya llena (también para los dobles de los tests).</summary>
        public static void Evaluate(GraphMetrics metrics)
        {
            var faults = new List<string>();
            var notes = new List<string>();
            var naming = new List<string>();

            if (!metrics.exists)
            {
                faults.Add("el archivo no existe");
            }

            if (!string.IsNullOrEmpty(metrics.inspectError))
            {
                faults.Add("no se pudo inspeccionar: " + metrics.inspectError);
            }

            if (metrics.dslErrors > 0)
            {
                faults.Add(metrics.dslErrors + " errores del grafo");
            }

            if (metrics.compileErrors > 0)
            {
                faults.Add(metrics.compileErrors + " errores de compilación del shader");
            }

            if (metrics.exists && metrics.groups == 0 && (metrics.nodes > 0 || metrics.systems > 0))
            {
                faults.Add("tiene nodos o sistemas pero ningún grupo");
            }

            if (metrics.nonCursadaNodesWithoutNote != null && metrics.nonCursadaNodesWithoutNote.Length > 0)
            {
                faults.Add("nodos fuera de la lista de cursada sin sticky note: " + string.Join(", ", metrics.nonCursadaNodesWithoutNote));
            }

            AddNaming(metrics.propertyNames, naming);
            AddNaming(metrics.exposedProperties, naming);
            if (naming.Count > 0)
            {
                faults.Add("propiedades con nombres que no cumplen la convención: " + naming.Count);
            }

            metrics.fileNameOk = FileNameOk(metrics.path, metrics.kind);
            if (!metrics.fileNameOk)
            {
                notes.Add("el nombre de archivo no sigue la convención (<Código>_<Nombre>, SGS_, VFX_, VFXS_ o PS_)");
            }

            if (metrics.kind == KindShaderGraph && metrics.exists && metrics.stickyNotes == 0)
            {
                notes.Add("sin sticky notes (recomendado: una por grupo)");
            }

            metrics.namingViolations = naming.ToArray();
            metrics.faults = faults.ToArray();
            metrics.notes = notes.ToArray();
            metrics.ok = faults.Count == 0;
        }

        public static bool FileNameOk(string path, string kind)
        {
            string name = Path.GetFileNameWithoutExtension(path ?? string.Empty);
            if (kind == KindSubGraph)
            {
                return SharedSubGraphName.IsMatch(name);
            }

            return EffectGraphName.IsMatch(name) || SharedVfxName.IsMatch(name) || SharedSubGraphName.IsMatch(name);
        }

        private static void AddNaming(string[] names, List<string> violations)
        {
            if (names == null)
            {
                return;
            }

            for (int i = 0; i < names.Length; i++)
            {
                string problem = PropertyNaming.Check(names[i]);
                if (problem != null)
                {
                    violations.Add(problem);
                }
            }
        }
    }
}
