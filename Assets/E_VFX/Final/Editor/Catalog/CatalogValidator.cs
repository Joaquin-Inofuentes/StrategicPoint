// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Pipeline;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>Lo que el validador necesita del proyecto (real: AssetDatabase; en tests, un doble).</summary>
    public interface ICatalogProbe
    {
        /// <summary>Métricas del grafo (ruta completa Assets/...).</summary>
        GraphMetrics Graph(string assetPath);

        bool Exists(string assetPath);

        /// <summary>true si el prefab tiene algún ParticleSystem (método Shuriken).</summary>
        bool HasParticleSystem(string prefabAssetPath);

        /// <summary>Texturas, mallas o audio referenciados (recursivo) que viven fuera de <paramref name="root"/>.</summary>
        string[] ForeignMedia(string[] assetPaths, string root);
    }

    /// <summary>Sonda real sobre la base de assets. Reutiliza las métricas que ya juntó <see cref="GraphValidator"/>.</summary>
    public sealed class AssetDatabaseCatalogProbe : ICatalogProbe
    {
        private static readonly string[] ModelExtensions = { ".fbx", ".obj", ".blend", ".dae", ".3ds", ".max", ".ma", ".mb" };
        private readonly GraphValidationResult _known;
        private readonly IGraphInspector _inspector;

        public AssetDatabaseCatalogProbe(GraphValidationResult known, IGraphInspector inspector)
        {
            _known = known;
            _inspector = inspector ?? new DslGraphInspector();
        }

        public GraphMetrics Graph(string assetPath)
        {
            GraphMetrics found = _known != null ? _known.Find(assetPath) : null;
            return found ?? _inspector.Inspect(assetPath);
        }

        public bool Exists(string assetPath)
        {
            return File.Exists(PipelinePaths.ToFileSystem(assetPath));
        }

        public bool HasParticleSystem(string prefabAssetPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabAssetPath);
            if (prefab == null)
            {
                return false;
            }

            if (prefab.GetComponentsInChildren<ParticleSystem>(true).Length > 0)
            {
                return true;
            }

            // INT-3: un Shuriken que se instancia por pool vive en un prefab propio que la estación referencia por
            // config (PS-03: FireEmitterView). Se cuentan también los prefabs de los que depende la estación.
            string[] dependencies = AssetDatabase.GetDependencies(prefabAssetPath, true);
            for (int i = 0; i < dependencies.Length; i++)
            {
                if (dependencies[i] == prefabAssetPath || !dependencies[i].EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var other = AssetDatabase.LoadAssetAtPath<GameObject>(dependencies[i]);
                if (other != null && other.GetComponentsInChildren<ParticleSystem>(true).Length > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public string[] ForeignMedia(string[] assetPaths, string root)
        {
            var foreign = new List<string>();
            string[] dependencies = AssetDatabase.GetDependencies(assetPaths, true);
            string prefix = root.TrimEnd('/') + "/";
            for (int i = 0; i < dependencies.Length; i++)
            {
                string dependency = dependencies[i];
                if (dependency.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !IsMedia(dependency))
                {
                    continue;
                }

                // INT-3: los íconos de editor de los paquetes (p. ej. sg_graph_icon.png que arrastra un VFX con salida
                // Shader Graph) no son assets del efecto ni entran en un build. G2b C-13: también los de las carpetas
                // "Editor Resources" (los Gizmos de TextMeshPro que arrastra un TMP_Text, LG-05).
                if (dependency.StartsWith("Packages/", StringComparison.OrdinalIgnoreCase)
                    && (dependency.IndexOf("/Editor/", StringComparison.OrdinalIgnoreCase) >= 0
                        || dependency.IndexOf("/Editor Resources/", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    continue;
                }

                foreign.Add(dependency);
            }

            foreign.Sort(StringComparer.Ordinal);
            return foreign.ToArray();
        }

        private static bool IsMedia(string assetPath)
        {
            string extension = Path.GetExtension(assetPath).ToLowerInvariant();
            if (Array.IndexOf(ModelExtensions, extension) >= 0)
            {
                return true;
            }

            Type type = AssetDatabase.GetMainAssetTypeAtPath(assetPath);
            return type != null && (typeof(Texture).IsAssignableFrom(type) || typeof(Mesh).IsAssignableFrom(type)
                || typeof(AudioClip).IsAssignableFrom(type));
        }
    }

    /// <summary>Un check de un efecto en catalog_checks.json.</summary>
    [Serializable]
    public sealed class CheckEntry
    {
        public string check = string.Empty;       // clave del seed (vertexDisplacement...)
        public string label = string.Empty;       // etiqueta de la ficha
        public string declared = string.Empty;
        public string measured = string.Empty;
        public bool measurable = true;            // false: no se mide desde los grafos (se copia lo declarado)
        public bool ok = true;
        public string detail = string.Empty;
    }

    [Serializable]
    public sealed class EffectCheckEntry
    {
        public string code = string.Empty;
        public string slug = string.Empty;
        public bool integrated;
        public string status = string.Empty;      // ok, falla, pendiente
        public string method = string.Empty;
        public int descriptionWords;
        public int nameLength;
        public string[] graphs = new string[0];   // grafos medidos (los propios y, en compuestos, los de sus atómicos)
        public List<CheckEntry> checks = new List<CheckEntry>();
        public List<string> failures = new List<string>();
        public List<string> notes = new List<string>();
    }

    [Serializable]
    public sealed class CatalogChecksReport
    {
        public int schema = 1;
        public string generatedUtc = string.Empty;
        public string onlyEffect = string.Empty;
        public int effects;
        public int integrated;
        public int failing;
        public bool passed;
        public List<string> failures = new List<string>();
        public List<EffectCheckEntry> entries = new List<EffectCheckEntry>();
    }

    /// <summary>
    /// "El catálogo no puede mentir" (plan 7.2): compara lo declarado en el seed con lo medido en los grafos generados,
    /// escribe <c>Measured</c> en cada <see cref="EffectDefinition"/> y devuelve las diferencias (falla del gate).
    /// Nombre de 32 caracteres y descripción de 10 palabras como máximo se exigen siempre; los checks sólo en los
    /// efectos integrados (los pendientes muestran "PENDIENTE" y se miden cuando llega su rebanada).
    /// </summary>
    public static class CatalogValidator
    {
        public const string ReportFileName = "catalog_checks.json";

        private static readonly HashSet<string> TrigonometryNodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "sine", "cosine", "tangent", "arctangent2", "polarcoordinates",
        };

        private static readonly HashSet<string> VectorNodes = new HashSet<string>(StringComparer.Ordinal)
        {
            "dotproduct", "crossproduct", "normalize", "distance", "length", "reflection", "fresnel", "fresneleffect",
            "rotateaboutaxis",
        };

        /// <summary>Resultado de la validación.</summary>
        public sealed class Result
        {
            public readonly CatalogChecksReport Report = new CatalogChecksReport();

            public string ReportPath = string.Empty;

            public bool Passed => Report.passed;

            public IReadOnlyList<string> Failures => Report.failures;
        }

        /// <summary>
        /// Valida <paramref name="definitions"/>. Si <paramref name="writeMeasured"/>, guarda lo medido en cada
        /// definición (y la marca sucia). Con <paramref name="onlyEffect"/>, sólo ese efecto puede hacer fallar el gate
        /// (los demás se informan). Si <paramref name="reportsDirectory"/> no es null escribe catalog_checks.json.
        /// </summary>
        public static Result Validate(IReadOnlyList<EffectDefinition> definitions, PipelinePaths paths, ICatalogProbe probe,
            bool writeMeasured, string onlyEffect, string reportsDirectory, ILog log)
        {
            var result = new Result();
            CatalogChecksReport report = result.Report;
            report.generatedUtc = ReportWriter.UtcNow();
            report.onlyEffect = onlyEffect ?? string.Empty;

            var byCode = new Dictionary<string, EffectDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] != null && !string.IsNullOrEmpty(definitions[i].Code))
                {
                    byCode[definitions[i].Code] = definitions[i];
                }
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                EffectDefinition definition = definitions[i];
                if (definition == null)
                {
                    continue;
                }

                EffectCheckEntry entry = ValidateOne(definition, byCode, paths, probe, out ConsignaChecks measured);
                report.entries.Add(entry);
                report.effects++;
                if (definition.Integrated)
                {
                    report.integrated++;
                }

                if (writeMeasured)
                {
                    definition.Measured = measured;
                    EditorUtility.SetDirty(definition);
                }

                bool gates = string.IsNullOrEmpty(onlyEffect) || EffectCodeList.Matches(onlyEffect, definition.Code);
                if (entry.failures.Count > 0)
                {
                    if (gates)
                    {
                        report.failing++;
                        for (int f = 0; f < entry.failures.Count; f++)
                        {
                            report.failures.Add(definition.Code + ": " + entry.failures[f]);
                        }
                    }
                    else
                    {
                        entry.notes.Add("con fallas, pero fuera de -vfxOnly: no hace fallar esta corrida");
                    }
                }
            }

            report.passed = report.failures.Count == 0;
            if (!string.IsNullOrEmpty(reportsDirectory))
            {
                result.ReportPath = ReportWriter.Write(reportsDirectory, ReportFileName, report);
            }

            if (report.passed)
            {
                log.Info("Catálogo validado: " + report.effects + " efectos, " + report.integrated + " integrados, ninguna diferencia.");
            }
            else
            {
                log.Error("El catálogo miente en " + report.failing + " efectos:\n  - " + string.Join("\n  - ", report.failures));
            }

            return result;
        }

        /// <summary>Valida un efecto; devuelve la fila del reporte y lo medido.</summary>
        public static EffectCheckEntry ValidateOne(EffectDefinition definition, IReadOnlyDictionary<string, EffectDefinition> byCode,
            PipelinePaths paths, ICatalogProbe probe, out ConsignaChecks measured)
        {
            var entry = new EffectCheckEntry
            {
                code = definition.Code ?? string.Empty,
                slug = definition.Slug ?? string.Empty,
                integrated = definition.Integrated,
                method = definition.Method.ToString(),
                descriptionWords = FichaText.WordCount(definition.Description),
                nameLength = definition.DisplayName != null ? definition.DisplayName.Length : 0,
            };

            if (entry.descriptionWords > 10)
            {
                entry.failures.Add("la descripción tiene " + entry.descriptionWords + " palabras (máximo 10)");
            }

            if (entry.nameLength > 32)
            {
                entry.failures.Add("el nombre tiene " + entry.nameLength + " caracteres (máximo 32)");
            }

            if (entry.nameLength == 0)
            {
                entry.failures.Add("falta el nombre");
            }

            ConsignaChecks declared = definition.Declared;
            if (!definition.Integrated)
            {
                measured = AllNotApplicable();
                entry.status = entry.failures.Count > 0 ? "falla" : "pendiente";
                entry.notes.Add("estación no integrada: los checks se miden cuando llegue la rebanada");
                return entry;
            }

            List<string> graphPaths = GraphsToMeasure(definition, byCode, paths, entry);
            entry.graphs = graphPaths.ToArray();
            var graphs = new List<GraphMetrics>();
            for (int i = 0; i < graphPaths.Count; i++)
            {
                GraphMetrics metrics = probe.Graph(graphPaths[i]);
                if (metrics == null || !metrics.exists)
                {
                    entry.failures.Add("falta el grafo " + graphPaths[i]);
                    continue;
                }

                graphs.Add(metrics);
                if (metrics.Errors > 0)
                {
                    entry.failures.Add("el grafo " + graphPaths[i] + " tiene " + metrics.Errors + " errores");
                }

                // Los Shader Graph de las salidas de un VFX también cuentan (vértices, trigonometría, vectores).
                for (int o = 0; metrics.outputShaderGraphs != null && o < metrics.outputShaderGraphs.Length; o++)
                {
                    string output = ToAssetPath(paths, metrics.outputShaderGraphs[o]);
                    if (!graphPaths.Contains(output) && output.StartsWith(paths.Root + "/", StringComparison.OrdinalIgnoreCase))
                    {
                        GraphMetrics outputMetrics = probe.Graph(output);
                        if (outputMetrics != null && outputMetrics.exists)
                        {
                            graphs.Add(outputMetrics);
                        }
                    }
                }
            }

            string stationPrefab = paths.StationPrefab(definition.Code, definition.Slug);
            measured = new ConsignaChecks();

            // INT-5 (REV-B, hallazgo 3): una sola regla para todos, también para los Compuestos. Lo medido es la unión de los
            // grafos propios y los de lo que se compone, y un NA con la técnica presente falla como cualquier diferencia.
            // (INT-3 había dejado de juzgar el NA de un Compuesto; la ficha mostraba "—" aunque la técnica estaba en lo que
            // compone. Ahora los seeds de EC-01..EC-04 y EX-02 declaran lo medido.)

            // 1 · Desplazamiento de vértices: el bloque Position del vértice tiene una conexión entrante.
            string vertexIn = FirstWhere(graphs, g => g.vertexPositionConnected);
            measured.VertexDisplacement = Compare(entry, "vertexDisplacement", 0, declared.VertexDisplacement,
                vertexIn != null, true, vertexIn != null ? "Position conectado en " + vertexIn : "ningún grafo conecta Position");

            // 2 · Dinámico por código: alguna propiedad o global que la vista pueda escribir. La otra mitad (que la vista
            // de verdad la escriba) la verifica el test de la rebanada: acá sólo se mide en un sentido.
            string dynamic = FirstWhere(graphs, g => HasAny(g.propertyNames) || HasAny(g.exposedProperties));
            measured.DynamicByCode = CompareOneWay(entry, "dynamicByCode", 1, declared.DynamicByCode, dynamic != null,
                dynamic != null ? "propiedades en " + dynamic : "ningún grafo tiene propiedades ni globales");

            // 3 · Método de cursada: el método declarado y el tipo de asset generado coinciden.
            bool methodOk = MethodMatches(definition, graphs, probe, stationPrefab, out string methodDetail);
            measured.CursadaMethod = Compare(entry, "cursadaMethod", 2, declared.CursadaMethod, methodOk, true, methodDetail);

            // 4 · Trigonometría: Sine, Cosine, Tangent, Arctangent2 o Polar Coordinates.
            string trig = FirstNode(graphs, TrigonometryNodes);
            measured.Trigonometry = Compare(entry, "trigonometry", 3, declared.Trigonometry, trig != null, true,
                trig != null ? "nodo " + trig : "sin nodos trigonométricos");

            // 5 · Operaciones vectoriales.
            string vector = FirstNode(graphs, VectorNodes);
            measured.VectorOps = Compare(entry, "vectorOps", 4, declared.VectorOps, vector != null, true,
                vector != null ? "nodo " + vector : "sin operaciones vectoriales");

            // 6 · Subgraphs: al menos un nodo SubGraph (o un subgraph de VFX).
            string sub = FirstWhere(graphs, g => g.subGraphs > 0);
            measured.Subgraphs = Compare(entry, "subgraphs", 5, declared.Subgraphs, sub != null, true,
                sub != null ? "subgraph en " + sub : "ningún grafo usa subgraphs");

            // 7 · Sticky notes: hay notas y ningún nodo fuera de la lista de cursada queda sin la suya.
            string withoutNote = FirstWhere(graphs, g => HasAny(g.nonCursadaNodesWithoutNote));
            string withNotes = FirstWhere(graphs, g => g.stickyNotes > 0);
            bool notesOk = graphs.Count > 0 && withoutNote == null && withNotes != null;
            measured.StickyNotes = Compare(entry, "stickyNotes", 6, declared.StickyNotes, notesOk, true,
                withoutNote != null ? "nodos sin nota en " + withoutNote : (withNotes != null ? "notas en " + withNotes : "sin sticky notes"));

            // 8 · Propiedades prolijas: todos los nombres cumplen la convención (11.3).
            string badNames = FirstWhere(graphs, g => HasAny(g.namingViolations));
            bool namesOk = graphs.Count > 0 && badNames == null;
            measured.CleanProperties = Compare(entry, "cleanProperties", 7, declared.CleanProperties, namesOk, true,
                badNames != null ? "nombres fuera de convención en " + badNames : "todos los nombres cumplen");

            // 9 · Interacción del jugador: no se mide desde los grafos (la verifica el test de la estación).
            measured.PlayerInteraction = declared.PlayerInteraction;
            entry.checks.Add(new CheckEntry
            {
                check = "playerInteraction",
                label = FichaText.CheckLabel(8),
                declared = declared.PlayerInteraction.ToString(),
                measured = declared.PlayerInteraction.ToString(),
                measurable = false,
                detail = "no se mide desde los grafos (test de la estación)",
            });

            // 10 · Assets propios: toda textura, malla o audio referenciado vive bajo Assets/E_VFX/Final/.
            var roots = new List<string>(graphPaths);
            if (probe.Exists(stationPrefab))
            {
                roots.Add(stationPrefab);
            }

            string[] foreign = roots.Count > 0 ? probe.ForeignMedia(roots.ToArray(), paths.Root) : new string[0];
            bool ownOk = foreign.Length == 0;
            measured.OwnAssets = Compare(entry, "ownAssets", 9, declared.OwnAssets, ownOk, true,
                ownOk ? "sin referencias fuera de " + paths.Root : "fuera de " + paths.Root + ": " + string.Join(", ", foreign));

            entry.status = entry.failures.Count > 0 ? "falla" : "ok";
            return entry;
        }

        /// <summary>
        /// Grafos que se miden: los del seed y, en un compuesto, también los de los efectos que compone (si están en el
        /// catálogo). Rutas completas, sin repetir.
        /// </summary>
        private static List<string> GraphsToMeasure(EffectDefinition definition, IReadOnlyDictionary<string, EffectDefinition> byCode,
            PipelinePaths paths, EffectCheckEntry entry)
        {
            var result = new List<string>();
            AddGraphs(definition.GraphPaths, paths, result);
            if (definition.Method == EffectMethod.Compuesto && definition.Composes != null)
            {
                for (int i = 0; i < definition.Composes.Length; i++)
                {
                    if (byCode != null && byCode.TryGetValue(definition.Composes[i], out EffectDefinition composed) && composed != null)
                    {
                        AddGraphs(composed.GraphPaths, paths, result);
                    }
                    else
                    {
                        entry.notes.Add("compone " + definition.Composes[i] + ", que no está en el catálogo");
                    }
                }
            }

            return result;
        }

        private static void AddGraphs(string[] relativePaths, PipelinePaths paths, List<string> result)
        {
            if (relativePaths == null)
            {
                return;
            }

            for (int i = 0; i < relativePaths.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(relativePaths[i]))
                {
                    continue;
                }

                string assetPath = ToAssetPath(paths, relativePaths[i]);
                if (!result.Contains(assetPath))
                {
                    result.Add(assetPath);
                }
            }
        }

        private static string ToAssetPath(PipelinePaths paths, string path)
        {
            string normalized = PipelinePaths.Normalize(path);
            return normalized.StartsWith("Assets/", StringComparison.Ordinal) ? normalized : paths.Root + "/" + normalized.TrimStart('/');
        }

        private static bool MethodMatches(EffectDefinition definition, List<GraphMetrics> graphs, ICatalogProbe probe,
            string stationPrefab, out string detail)
        {
            switch (definition.Method)
            {
                case EffectMethod.ShaderGraphLit:
                case EffectMethod.ShaderGraphUnlit:
                case EffectMethod.ShaderGraphDecal:
                case EffectMethod.FullscreenShaderGraph:
                    {
                        GraphMetrics shaderGraph = FirstOfKind(graphs, GraphValidator.KindShaderGraph);
                        if (shaderGraph == null)
                        {
                            detail = "el método es " + definition.Method + " pero no hay ningún .shadergraph";
                            return false;
                        }

                        if (!TargetMatches(definition.Method, shaderGraph.target))
                        {
                            detail = "el target del grafo (" + shaderGraph.target + ") no es " + definition.Method;
                            return false;
                        }

                        detail = ".shadergraph " + shaderGraph.path;
                        return true;
                    }

                case EffectMethod.VfxGraph:
                    {
                        GraphMetrics vfx = FirstOfKind(graphs, GraphValidator.KindVfx);
                        detail = vfx != null ? ".vfx " + vfx.path : "el método es VfxGraph pero no hay ningún .vfx";
                        return vfx != null;
                    }

                case EffectMethod.Shuriken:
                    {
                        bool has = probe.Exists(stationPrefab) && probe.HasParticleSystem(stationPrefab);
                        detail = has ? "ParticleSystem en la estación" : "el método es Shuriken pero la estación no tiene ParticleSystem";
                        return has;
                    }

                case EffectMethod.Compuesto:
                    {
                        bool has = definition.Composes != null && definition.Composes.Length > 0;
                        detail = has ? "compone " + string.Join(", ", definition.Composes) : "es Compuesto pero no compone ningún efecto";
                        return has;
                    }

                default:
                    detail = "método desconocido " + definition.Method;
                    return false;
            }
        }

        /// <summary>Si el DSL informa el target, tiene que corresponder al método (si no lo informa, no se juzga).</summary>
        private static bool TargetMatches(EffectMethod method, string target)
        {
            if (string.IsNullOrEmpty(target))
            {
                return true;
            }

            string t = target.ToLowerInvariant();
            if (!t.Contains("lit") && !t.Contains("decal") && !t.Contains("fullscreen"))
            {
                return true;   // INT-3: el target no trae el sub-target (p. ej. "Universal" a secas): no se juzga
            }

            switch (method)
            {
                case EffectMethod.ShaderGraphLit: return t.Contains("lit") && !t.Contains("unlit");
                case EffectMethod.ShaderGraphUnlit: return t.Contains("unlit");
                case EffectMethod.ShaderGraphDecal: return t.Contains("decal");
                case EffectMethod.FullscreenShaderGraph: return t.Contains("fullscreen");
                default: return true;
            }
        }

        /// <summary>
        /// Compara en los dos sentidos: lo medido es Yes si está presente; si no, NA cuando se declaró NA y No en otro caso.
        /// </summary>
        private static TriState Compare(EffectCheckEntry entry, string key, int index, TriState declared, bool present,
            bool measurable, string detail)
        {
            TriState measured = present ? TriState.Yes : (declared == TriState.NA ? TriState.NA : TriState.No);
            Add(entry, key, index, declared, measured, measurable, detail);
            return measured;
        }

        /// <summary>Sólo falla si se declaró Yes y no está presente; si no, lo medido es lo declarado.</summary>
        private static TriState CompareOneWay(EffectCheckEntry entry, string key, int index, TriState declared, bool present, string detail)
        {
            TriState measured = declared == TriState.Yes && !present ? TriState.No : declared;
            Add(entry, key, index, declared, measured, true, detail);
            return measured;
        }

        private static void Add(EffectCheckEntry entry, string key, int index, TriState declared, TriState measured, bool measurable, string detail)
        {
            bool ok = measured == declared;
            entry.checks.Add(new CheckEntry
            {
                check = key,
                label = FichaText.CheckLabel(index),
                declared = declared.ToString(),
                measured = measured.ToString(),
                measurable = measurable,
                ok = ok,
                detail = detail ?? string.Empty,
            });

            if (!ok)
            {
                entry.failures.Add(key + " (" + FichaText.CheckLabel(index) + "): declarado " + declared + ", medido "
                    + measured + " — " + detail);
            }
        }

        private static ConsignaChecks AllNotApplicable()
        {
            var checks = new ConsignaChecks
            {
                VertexDisplacement = TriState.NA,
                DynamicByCode = TriState.NA,
                CursadaMethod = TriState.NA,
                Trigonometry = TriState.NA,
                VectorOps = TriState.NA,
                Subgraphs = TriState.NA,
                StickyNotes = TriState.NA,
                CleanProperties = TriState.NA,
                PlayerInteraction = TriState.NA,
                OwnAssets = TriState.NA,
            };
            return checks;
        }

        private static string FirstWhere(List<GraphMetrics> graphs, Func<GraphMetrics, bool> predicate)
        {
            for (int i = 0; i < graphs.Count; i++)
            {
                if (predicate(graphs[i]))
                {
                    return graphs[i].path;
                }
            }

            return null;
        }

        private static string FirstNode(List<GraphMetrics> graphs, HashSet<string> names)
        {
            for (int i = 0; i < graphs.Count; i++)
            {
                if (NodeNames.ContainsAny(graphs[i].nodeTypes, names, out string found))
                {
                    return found + " (" + graphs[i].path + ")";
                }
            }

            return null;
        }

        private static GraphMetrics FirstOfKind(List<GraphMetrics> graphs, string kind)
        {
            for (int i = 0; i < graphs.Count; i++)
            {
                if (graphs[i].kind == kind)
                {
                    return graphs[i];
                }
            }

            return null;
        }

        private static bool HasAny(string[] values)
        {
            return values != null && values.Length > 0;
        }
    }
}
