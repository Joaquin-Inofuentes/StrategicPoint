// VFXFinal · WP-12 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using DaVinci.VFXFinal.Catalog;
using NUnit.Framework;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>
    /// Valida los 29 seeds (<c>Seeds/*.effect.json</c>) y los textos del catálogo. Los seeds se leen con
    /// <see cref="JsonUtility"/> (DTO serializables); los mismos controles los hace <c>tools/seed_check.py</c> sin Unity.
    /// El esquema JSON lo valida <c>ArchitectureTests.Seeds_MatchSchema</c>.
    /// <para>G2b (Integrador, PED-W10-07 / PED-W27-03): las 10 semillas de logro (<c>LG-*</c>, catálogo v2-SP) suben de
    /// <c>Seeds/Logros/</c> a <c>Seeds/</c> cuando su rebanada está completa. Las reglas de Fase 1 de esta clase (tabla del
    /// plan, esquema 1, modelos conocidos, composición) no se les aplican: las validan <c>ArchitectureTests.Seeds_MatchSchema</c>
    /// y <c>ArchitectureTests.CatalogoV2</c>. Acá sólo se cuentan: 29 de Fase 1 + 10 de logro = 39.</para>
    /// </summary>
    [Category("Catalog")]
    public sealed class SeedTests
    {
        /// <summary>Variable de entorno que reemplaza la raíz revisada (la misma que usa ArchitectureTests).</summary>
        private const string RootOverrideVariable = "VFXFINAL_ARCH_ROOT";

        private const string CuesAssembly = "DaVinci.VFXFinal.Events.Cues";
        private const string CuesNamespace = "DaVinci.VFXFinal.Events.Cues.";

        /// <summary>G2b: prefijo de las semillas de logro (catálogo v2-SP), que esta clase sólo cuenta.</summary>
        private const string LogroPrefix = "LG-";

        // ------------------------------------------------------------------ tabla del plan (sección 3)

        private readonly struct PlanRow
        {
            public readonly int Number;
            public readonly string Code;
            public readonly string Slug;
            public readonly EffectMethod Method;
            public readonly bool Titular;
            public readonly float Loop;

            public PlanRow(int number, string code, string slug, EffectMethod method, bool titular, float loop)
            {
                Number = number;
                Code = code;
                Slug = slug;
                Method = method;
                Titular = titular;
                Loop = loop;
            }
        }

        private static readonly PlanRow[] Plan =
        {
            new PlanRow(1, "SH-OP-01", "ShOp01_Degradacion", EffectMethod.ShaderGraphLit, true, 8f),
            new PlanRow(2, "SH-OP-02", "ShOp02_TerrenoBosque", EffectMethod.ShaderGraphLit, false, 10f),
            new PlanRow(3, "SH-OP-03", "ShOp03_Carbonizacion", EffectMethod.ShaderGraphLit, true, 10f),
            new PlanRow(4, "SH-OP-04", "ShOp04_SangreEscurrida", EffectMethod.ShaderGraphLit, false, 8f),
            new PlanRow(5, "SH-TR-01", "ShTr01_VegetacionViento", EffectMethod.ShaderGraphLit, true, 8f),
            new PlanRow(6, "SH-TR-02", "ShTr02_VidrioRoto", EffectMethod.ShaderGraphLit, false, 6f),
            new PlanRow(7, "SH-TR-03", "ShTr03_Llamas", EffectMethod.ShaderGraphUnlit, true, 6f),
            new PlanRow(8, "SH-TR-04", "ShTr04_CharcoSangre", EffectMethod.ShaderGraphDecal, false, 8f),
            new PlanRow(9, "SH-EL-01", "ShEl01_Outline", EffectMethod.ShaderGraphUnlit, true, 8f),
            new PlanRow(10, "SH-EL-02", "ShEl02_Brasas", EffectMethod.ShaderGraphLit, false, 8f),
            new PlanRow(11, "SH-EL-03", "ShEl03_Disolucion", EffectMethod.ShaderGraphLit, true, 6f),
            new PlanRow(12, "SH-EL-04", "ShEl04_DistorsionCalor", EffectMethod.ShaderGraphUnlit, false, 6f),
            new PlanRow(13, "PP-01", "Pp01_ShockExplosion", EffectMethod.FullscreenShaderGraph, true, 4f),
            new PlanRow(14, "PP-02", "Pp02_AtmosferaGuerra", EffectMethod.FullscreenShaderGraph, false, 12f),
            new PlanRow(15, "PP-03", "Pp03_VinetaDano", EffectMethod.FullscreenShaderGraph, true, 6f),
            new PlanRow(16, "PS-01", "Ps01_ExplosionBombardeo", EffectMethod.VfxGraph, true, 8f),
            new PlanRow(17, "PS-02", "Ps02_Escombros", EffectMethod.VfxGraph, false, 6f),
            new PlanRow(18, "PS-03", "Ps03_FuegoChispas", EffectMethod.Shuriken, false, 8f),
            new PlanRow(19, "PS-04", "Ps04_SalpicaduraSangre", EffectMethod.VfxGraph, true, 4f),
            new PlanRow(20, "EC-01", "Ec01_BombardeoAereo", EffectMethod.Compuesto, true, 14f),
            new PlanRow(21, "EC-02", "Ec02_GranadaIncendiaria", EffectMethod.Compuesto, true, 14f),
            new PlanRow(22, "EC-03", "Ec03_DestruccionEtapas", EffectMethod.Compuesto, false, 12f),
            new PlanRow(23, "EC-04", "Ec04_MuerteSoldado", EffectMethod.Compuesto, false, 12f),
            new PlanRow(24, "EX-01", "Ex01_HumoBengala", EffectMethod.VfxGraph, false, 10f),
            new PlanRow(25, "EX-02", "Ex02_PropagacionFuego", EffectMethod.Compuesto, false, 20f),
            new PlanRow(26, "EX-03", "Ex03_ImpactosBala", EffectMethod.VfxGraph, false, 6f),
            new PlanRow(27, "EX-04", "Ex04_Trazadoras", EffectMethod.ShaderGraphUnlit, false, 4f),
            new PlanRow(28, "EX-05", "Ex05_Crateres", EffectMethod.ShaderGraphLit, false, 8f),
            new PlanRow(29, "EX-06", "Ex06_Clima", EffectMethod.Shuriken, false, 12f),
        };

        private static readonly string[] KnownModels =
        {
            "Vitals", "Destructible", "Combustion", "Wind", "Weather", "Explosion", "Bombardment", "Grenade",
            "Ballistics", "SoldierLifecycle", "Outline", "Crater", "SignalSmoke",
        };

        /// <summary>Shader Graph de partículas y subgraphs que comparten varios efectos (WP-16c).</summary>
        private static readonly string[] SharedGraphNames =
        {
            "VFX_Fuego", "VFX_Humo", "VFX_Chispa", "VFX_Sangre2", "PS_Fuego", "PS_Humo", "PS_Lluvia", "PS_Ceniza",
        };

        // ------------------------------------------------------------------ DTO para JsonUtility

        [Serializable]
        private sealed class ChecksDto
        {
            public string vertexDisplacement = string.Empty;
            public string dynamicByCode = string.Empty;
            public string cursadaMethod = string.Empty;
            public string trigonometry = string.Empty;
            public string vectorOps = string.Empty;
            public string subgraphs = string.Empty;
            public string stickyNotes = string.Empty;
            public string cleanProperties = string.Empty;
            public string playerInteraction = string.Empty;
            public string ownAssets = string.Empty;
        }

        [Serializable]
        private sealed class StationDto
        {
            public int row = -1;
            public int column = -1;
            public string kind = string.Empty;
            public bool interactive = false;
            public int span = 0;
        }

        [Serializable]
        private sealed class CaptureDto
        {
            public float minChangedVsNeutral = -1f;
            public float minChangedOverTime = -1f;
        }

        [Serializable]
        private sealed class SeedDto
        {
            public int schema = 0;
            public string code = string.Empty;
            public int number = 0;
            public string slug = string.Empty;
            public string name = string.Empty;
            public string category = string.Empty;
            public string description = string.Empty;
            public float loopSeconds = 0f;
            public float captureAtSeconds = -1f;
            public bool titular = false;
            public string method = string.Empty;
            public string dynamicDriver = string.Empty;
            public ChecksDto checks = new ChecksDto();
            public string[] graphs = new string[0];
            public string[] models = new string[0];
            public string[] composes = new string[0];
            public string[] listens = new string[0];
            public StationDto station = new StationDto();
            public CaptureDto capture = new CaptureDto();
        }

        /// <summary>Un seed leído, con sus textos de enumerado ya convertidos a los tipos del catálogo.</summary>
        private sealed class Entry
        {
            public string File = string.Empty;
            public SeedDto Seed = new SeedDto();
            public EffectCategory Category;
            public EffectMethod Method;
            public DynamicDriver Driver;
            public StationKind Kind;
            public ConsignaChecks Checks;

            /// <summary>"SH-OP", "PP", "EC"... (el código sin el número).</summary>
            public string Prefix
            {
                get
                {
                    int dash = Seed.code.LastIndexOf('-');
                    return dash < 0 ? string.Empty : Seed.code.Substring(0, dash);
                }
            }

            public bool IsCompound => Prefix == "EC" || Seed.code == "EX-02";
        }

        private readonly List<Entry> entries = new List<Entry>();
        private readonly List<string> loadErrors = new List<string>();
        private readonly List<string> parseErrors = new List<string>();

        /// <summary>G2b: semillas de logro ya subidas a <c>Seeds/</c> y las que siguen en <c>Seeds/Logros/</c>.</summary>
        private int logrosInSeeds;
        private int logrosPending;

        // ------------------------------------------------------------------ carga

        private static string Root
        {
            get
            {
                string overrideRoot = Environment.GetEnvironmentVariable(RootOverrideVariable);
                return string.IsNullOrEmpty(overrideRoot) ? Path.Combine(UnityDataPath(), "E_VFX/Final") : overrideRoot;
            }
        }

        /// <summary>
        /// Application.dataPath es nativo: fuera de Unity el runtime no puede compilar un método que lo llame. Aislado
        /// acá (sin inlining) sólo se compila si de verdad se usa.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string UnityDataPath()
        {
            return Application.dataPath;
        }

        [OneTimeSetUp]
        public void LoadSeeds()
        {
            entries.Clear();
            loadErrors.Clear();
            parseErrors.Clear();

            string folder = Path.Combine(Root, "Seeds");
            Assert.That(Directory.Exists(folder), Is.True, "No existe la carpeta " + folder);

            string[] files = Directory.GetFiles(folder, "*.effect.json", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.Ordinal);
            logrosInSeeds = 0;
            string pendingFolder = Path.Combine(folder, "Logros");
            logrosPending = Directory.Exists(pendingFolder)
                ? Directory.GetFiles(pendingFolder, "*.effect.json", SearchOption.TopDirectoryOnly).Length
                : 0;
            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                if (name.StartsWith(LogroPrefix, StringComparison.Ordinal))
                {
                    // G2b: semilla de logro ya subida (catálogo v2-SP); la valida ArchitectureTests, no las reglas de Fase 1.
                    logrosInSeeds++;
                    continue;
                }

                byte[] bytes = File.ReadAllBytes(file);
                if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
                {
                    loadErrors.Add(name + ": tiene BOM (debe ser UTF-8 sin BOM)");
                }

                SeedDto dto;
                try
                {
                    dto = JsonUtility.FromJson<SeedDto>(File.ReadAllText(file));
                }
                catch (ArgumentException exception)
                {
                    loadErrors.Add(name + ": JSON inválido: " + exception.Message);
                    continue;
                }

                if (dto == null)
                {
                    loadErrors.Add(name + ": JsonUtility no devolvió nada");
                    continue;
                }

                var entry = new Entry { File = name, Seed = dto };
                entry.Category = Parse<EffectCategory>(dto.category, name + " category", parseErrors);
                entry.Method = Parse<EffectMethod>(dto.method, name + " method", parseErrors);
                entry.Driver = Parse<DynamicDriver>(dto.dynamicDriver, name + " dynamicDriver", parseErrors);
                entry.Kind = Parse<StationKind>(dto.station.kind, name + " station.kind", parseErrors);
                ChecksDto c = dto.checks;
                string[] values =
                {
                    c.vertexDisplacement, c.dynamicByCode, c.cursadaMethod, c.trigonometry, c.vectorOps,
                    c.subgraphs, c.stickyNotes, c.cleanProperties, c.playerInteraction, c.ownAssets,
                };
                for (int i = 0; i < values.Length; i++)
                {
                    entry.Checks.Set(i, Parse<TriState>(values[i], name + " checks." + FichaText.CheckLabel(i), parseErrors));
                }

                entries.Add(entry);
            }
        }

        private static T Parse<T>(string text, string what, List<string> errors) where T : struct, Enum
        {
            if (!string.IsNullOrEmpty(text) && Enum.TryParse(text, false, out T value)
                && string.Equals(value.ToString(), text, StringComparison.Ordinal))
            {
                return value;
            }

            errors.Add(what + ": '" + text + "' no es un valor de " + typeof(T).Name);
            return default;
        }

        private static void AssertNoViolations(string title, List<string> violations)
        {
            if (violations.Count > 0)
            {
                Assert.Fail(title + " (" + violations.Count + "):\n  " + string.Join("\n  ", violations));
            }
        }

        private static PlanRow? PlanOf(string code)
        {
            for (int i = 0; i < Plan.Length; i++)
            {
                if (Plan[i].Code == code)
                {
                    return Plan[i];
                }
            }

            return null;
        }

        private Entry EntryOf(string code)
        {
            foreach (Entry entry in entries)
            {
                if (entry.Seed.code == code)
                {
                    return entry;
                }
            }

            return null;
        }

        private static bool IsNonShader(EffectMethod method)
        {
            return method == EffectMethod.FullscreenShaderGraph || method == EffectMethod.VfxGraph
                || method == EffectMethod.Shuriken || method == EffectMethod.Compuesto;
        }

        // ------------------------------------------------------------------ seeds

        [Test]
        public void Seeds_AreTwentyNineAndReadable()
        {
            var violations = new List<string>(loadErrors);
            if (entries.Count != 29)
            {
                violations.Add("hay " + entries.Count + " seeds de Fase 1; deben ser 29");
            }

            // G2b (PED-W10-07): 29 de Fase 1 + 10 de logro (en Seeds/ o todavía en Seeds/Logros/) = los 39 del catálogo v2-SP.
            int logros = logrosInSeeds + logrosPending;
            if (logros != 10 || entries.Count + logros != 39)
            {
                violations.Add("hay " + logros + " seeds de logro (" + logrosInSeeds + " en Seeds/ y " + logrosPending
                    + " en Seeds/Logros/) y " + (entries.Count + logros) + " en total; deben ser 10 y 39");
            }

            violations.AddRange(parseErrors);
            foreach (Entry entry in entries)
            {
                if (entry.Seed.schema != 1)
                {
                    violations.Add(entry.File + ": schema debe ser 1");
                }
            }

            AssertNoViolations("Seeds ilegibles o incompletos", violations);
        }

        [Test]
        public void Seeds_HaveUniqueCodesAndNumbersFromThePlan()
        {
            var violations = new List<string>();
            var codes = new HashSet<string>(StringComparer.Ordinal);
            var numbers = new HashSet<int>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                if (!codes.Add(seed.code))
                {
                    violations.Add(entry.File + ": código " + seed.code + " repetido");
                }

                if (!numbers.Add(seed.number))
                {
                    violations.Add(entry.File + ": número " + seed.number + " repetido");
                }

                if (entry.File != seed.code + "_" + seed.slug + ".effect.json")
                {
                    violations.Add(entry.File + ": el archivo debe llamarse " + seed.code + "_" + seed.slug + ".effect.json");
                }

                PlanRow? plan = PlanOf(seed.code);
                if (plan == null)
                {
                    violations.Add(entry.File + ": el código " + seed.code + " no está en la tabla del plan");
                    continue;
                }

                if (seed.number != plan.Value.Number)
                {
                    violations.Add(entry.File + ": el número de " + seed.code + " debe ser " + plan.Value.Number);
                }

                if (seed.slug != plan.Value.Slug)
                {
                    violations.Add(entry.File + ": el slug de " + seed.code + " debe ser " + plan.Value.Slug);
                }
            }

            for (int n = 1; n <= 29; n++)
            {
                if (!numbers.Contains(n))
                {
                    violations.Add("falta el seed del efecto número " + n);
                }
            }

            AssertNoViolations("Códigos y números", violations);
        }

        [Test]
        public void Seeds_MatchThePlanTable()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                PlanRow? plan = PlanOf(seed.code);
                if (plan == null)
                {
                    continue;   // ya lo informa Seeds_HaveUniqueCodesAndNumbersFromThePlan
                }

                if (entry.Method != plan.Value.Method)
                {
                    violations.Add(entry.File + ": el método debe ser " + plan.Value.Method + " (plan, sección 3)");
                }

                if (seed.titular != plan.Value.Titular)
                {
                    violations.Add(entry.File + ": titular debe ser " + (plan.Value.Titular ? "true" : "false"));
                }

                if (Math.Abs(seed.loopSeconds - plan.Value.Loop) > 1e-4f)
                {
                    violations.Add(entry.File + ": loopSeconds debe ser " + plan.Value.Loop + " (plan, sección 3)");
                }
            }

            AssertNoViolations("Seeds que no coinciden con la tabla del plan", violations);
        }

        [Test]
        public void Seeds_TextsFitTheFicha()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                if (string.IsNullOrEmpty(seed.name) || seed.name.Length > FichaText.MaxNameLength)
                {
                    violations.Add(entry.File + ": el nombre debe tener entre 1 y " + FichaText.MaxNameLength + " caracteres (tiene "
                        + (seed.name == null ? 0 : seed.name.Length) + ")");
                }

                int words = FichaText.WordCount(seed.description);
                if (words < 1 || words > FichaText.MaxDescriptionWords)
                {
                    violations.Add(entry.File + ": la descripción tiene " + words + " palabras (máximo " + FichaText.MaxDescriptionWords + ")");
                }

                if (seed.description != null && (seed.description != seed.description.Trim() || seed.description.Contains("  ")))
                {
                    violations.Add(entry.File + ": la descripción tiene blancos de más");
                }
            }

            AssertNoViolations("Textos que no entran en la ficha", violations);
        }

        [Test]
        public void Seeds_CaptureMomentIsInsideTheLoop()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                if (seed.loopSeconds <= 0f)
                {
                    violations.Add(entry.File + ": loopSeconds debe ser mayor que 0");
                }

                if (seed.captureAtSeconds < 0f || seed.captureAtSeconds >= seed.loopSeconds)
                {
                    violations.Add(entry.File + ": captureAtSeconds (" + seed.captureAtSeconds + ") debe estar en [0, " + seed.loopSeconds + ")");
                }

                CaptureDto capture = seed.capture;
                if (capture.minChangedVsNeutral < 0f || capture.minChangedVsNeutral > 1f
                    || capture.minChangedOverTime < 0f || capture.minChangedOverTime > 1f)
                {
                    violations.Add(entry.File + ": los umbrales de captura deben estar entre 0 y 1");
                }
            }

            AssertNoViolations("Momento y umbrales de captura", violations);
        }

        [Test]
        public void Seeds_GraphPathsAreWellFormed()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                var seen = new HashSet<string>(StringComparer.Ordinal);
                bool hasVfx = false;
                bool hasShaderGraph = false;
                foreach (string graph in seed.graphs)
                {
                    if (string.IsNullOrEmpty(graph) || graph.StartsWith("/", StringComparison.Ordinal)
                        || graph.StartsWith("Assets", StringComparison.Ordinal) || graph.Contains("..") || graph.Contains("\\"))
                    {
                        violations.Add(entry.File + ": la ruta '" + graph + "' debe ser relativa a Assets/E_VFX/Final/");
                        continue;
                    }

                    if (!seen.Add(graph))
                    {
                        violations.Add(entry.File + ": ruta repetida '" + graph + "'");
                    }

                    bool isVfx = graph.EndsWith(".vfx", StringComparison.Ordinal);
                    bool isShaderGraph = graph.EndsWith(".shadergraph", StringComparison.Ordinal);
                    bool isSubGraph = graph.EndsWith(".shadersubgraph", StringComparison.Ordinal);
                    hasVfx |= isVfx;
                    hasShaderGraph |= isShaderGraph;

                    if (isVfx && !graph.StartsWith("VFXGraphs/", StringComparison.Ordinal))
                    {
                        violations.Add(entry.File + ": el grafo VFX '" + graph + "' debe estar bajo VFXGraphs/");
                    }
                    else if (isSubGraph && !graph.StartsWith("Shaders/SubGraphs/", StringComparison.Ordinal))
                    {
                        violations.Add(entry.File + ": el subgraph '" + graph + "' debe estar bajo Shaders/SubGraphs/");
                    }
                    else if (isShaderGraph && !graph.StartsWith("Shaders/", StringComparison.Ordinal))
                    {
                        violations.Add(entry.File + ": el Shader Graph '" + graph + "' debe estar bajo Shaders/");
                    }
                    else if (!isVfx && !isShaderGraph && !isSubGraph)
                    {
                        violations.Add(entry.File + ": '" + graph + "' no es .shadergraph, .shadersubgraph ni .vfx");
                    }

                    string stem = Path.GetFileNameWithoutExtension(graph);
                    int underscore = stem.IndexOf('_');
                    string owner = underscore < 0 ? stem : stem.Substring(0, underscore);
                    bool known = owner == seed.code || PlanOf(owner) != null || Array.IndexOf(SharedGraphNames, stem) >= 0
                        || stem.StartsWith("SGS_", StringComparison.Ordinal);
                    if (!known)
                    {
                        violations.Add(entry.File + ": el grafo '" + graph + "' no es del efecto, de otro del plan ni compartido");
                    }
                }

                switch (entry.Method)
                {
                    case EffectMethod.VfxGraph:
                        if (!hasVfx)
                        {
                            violations.Add(entry.File + ": un efecto VfxGraph debe nombrar su .vfx");
                        }

                        break;
                    case EffectMethod.Shuriken:
                        if (hasVfx || seed.graphs.Length < 2)
                        {
                            violations.Add(entry.File + ": un efecto Shuriken nombra los Shader Graph de sus materiales y no tiene .vfx");
                        }

                        break;
                    case EffectMethod.FullscreenShaderGraph:
                        if (seed.graphs.Length != 1 || !hasShaderGraph)
                        {
                            violations.Add(entry.File + ": un post proceso tiene exactamente un .shadergraph");
                        }

                        break;
                    case EffectMethod.ShaderGraphLit:
                    case EffectMethod.ShaderGraphUnlit:
                    case EffectMethod.ShaderGraphDecal:
                        if (!hasShaderGraph)
                        {
                            violations.Add(entry.File + ": un shader debe nombrar su .shadergraph");
                        }

                        break;
                }
            }

            AssertNoViolations("Rutas de grafos", violations);
        }

        [Test]
        public void Seeds_ComposesReferenceExistingAtomicEffects()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                var seen = new HashSet<string>(StringComparer.Ordinal);
                foreach (string target in seed.composes)
                {
                    if (target == seed.code)
                    {
                        violations.Add(entry.File + ": no puede componerse a sí mismo");
                    }

                    if (!seen.Add(target))
                    {
                        violations.Add(entry.File + ": compone " + target + " dos veces");
                    }

                    Entry other = EntryOf(target);
                    if (other == null)
                    {
                        violations.Add(entry.File + ": compone " + target + ", que no existe");
                    }
                    else if (other.Seed.composes.Length > 0)
                    {
                        violations.Add(entry.File + ": compone " + target + ", que a su vez compone (sólo un nivel)");
                    }
                }

                if (entry.IsCompound && seed.composes.Length == 0)
                {
                    violations.Add(entry.File + ": un efecto complejo debe componer atómicos");
                }

                if (!entry.IsCompound && seed.composes.Length > 0)
                {
                    violations.Add(entry.File + ": sólo los EC-xx y EX-02 componen");
                }

                foreach (string model in seed.models)
                {
                    if (Array.IndexOf(KnownModels, model) < 0)
                    {
                        violations.Add(entry.File + ": modelo desconocido '" + model + "'");
                    }
                }

                if (seed.models.Length == 0)
                {
                    violations.Add(entry.File + ": models no puede estar vacío");
                }
            }

            AssertNoViolations("composes y models", violations);
        }

        [Test]
        public void Seeds_ListenedCuesExist()
        {
            Assembly cues = null;
            try
            {
                cues = Assembly.Load(CuesAssembly);
            }
            catch (Exception)
            {
                Assert.Ignore("No se pudo cargar " + CuesAssembly + " (todavía no existe).");
            }

            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                bool hasReset = false;
                foreach (string cue in entry.Seed.listens)
                {
                    hasReset |= cue == "ResetCue";
                    if (cues.GetType(CuesNamespace + cue, false) == null)
                    {
                        violations.Add(entry.File + ": el cue " + cue + " no existe en " + CuesNamespace.TrimEnd('.'));
                    }
                }

                if (!hasReset)
                {
                    violations.Add(entry.File + ": listens debe incluir ResetCue");
                }
            }

            AssertNoViolations("Cues escuchados", violations);
        }

        [Test]
        public void Seeds_StationsFollowTheGridWithoutCollisions()
        {
            var violations = new List<string>();
            var occupied = new Dictionary<string, string>(StringComparer.Ordinal);
            var rows = new Dictionary<int, List<Entry>>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                StationDto station = seed.station;
                string prefix = entry.Prefix;
                int expectedRow = RowOf(prefix);
                EffectCategory expectedCategory = CategoryOf(prefix);
                if (station.row != expectedRow)
                {
                    violations.Add(entry.File + ": la fila debe ser " + expectedRow);
                }

                if (entry.Category != expectedCategory)
                {
                    violations.Add(entry.File + ": la categoría debe ser " + expectedCategory);
                }

                StationKind expectedKind = prefix == "PP" ? StationKind.Monitor
                    : (entry.IsCompound ? StationKind.Arena : StationKind.Tarima);
                if (entry.Kind != expectedKind)
                {
                    violations.Add(entry.File + ": station.kind debe ser " + expectedKind);
                }

                if (station.interactive != entry.IsCompound)
                {
                    violations.Add(entry.File + ": station.interactive sólo es true en EC-xx y EX-02");
                }

                int expectedSpan = seed.code == "EX-02" ? 2 : 1;
                if (station.span != expectedSpan)
                {
                    violations.Add(entry.File + ": station.span debe ser " + expectedSpan);
                }

                if (station.column < 0)
                {
                    violations.Add(entry.File + ": station.column no puede ser negativa");
                    continue;
                }

                for (int c = station.column; c < station.column + Math.Max(1, station.span); c++)
                {
                    string cell = station.row + ":" + c;
                    if (occupied.TryGetValue(cell, out string other))
                    {
                        violations.Add(entry.File + ": la celda fila " + station.row + " columna " + c + " ya la ocupa " + other);
                    }
                    else
                    {
                        occupied.Add(cell, seed.code);
                    }
                }

                if (!rows.TryGetValue(station.row, out List<Entry> list))
                {
                    list = new List<Entry>();
                    rows.Add(station.row, list);
                }

                list.Add(entry);
            }

            foreach (KeyValuePair<int, List<Entry>> row in rows)
            {
                row.Value.Sort((a, b) => a.Seed.number.CompareTo(b.Seed.number));
                int expectedNext = 0;
                int lastEnd = -1;
                foreach (Entry entry in row.Value)
                {
                    StationDto station = entry.Seed.station;
                    if (station.column <= lastEnd)
                    {
                        violations.Add("fila " + row.Key + ": " + entry.Seed.code + " no sigue el orden de numeración");
                    }

                    if (row.Key != 6 && station.column != expectedNext)
                    {
                        violations.Add("fila " + row.Key + ": " + entry.Seed.code + " debería estar en la columna " + expectedNext + " (plan 8.1)");
                    }

                    expectedNext = station.column + Math.Max(1, station.span);
                    lastEnd = expectedNext - 1;
                }

                if (row.Value.Count > 0 && row.Value[0].Seed.station.column != 0)
                {
                    violations.Add("fila " + row.Key + ": la primera estación debe estar en la columna 0");
                }
            }

            AssertNoViolations("Grilla del showcase", violations);
        }

        [Test]
        public void Seeds_ChecksFollowTheRules()
        {
            var violations = new List<string>();
            foreach (Entry entry in entries)
            {
                SeedDto seed = entry.Seed;
                ConsignaChecks c = entry.Checks;
                if (c.StickyNotes != TriState.Yes || c.CleanProperties != TriState.Yes || c.OwnAssets != TriState.Yes
                    || c.CursadaMethod != TriState.Yes || c.DynamicByCode != TriState.Yes)
                {
                    violations.Add(entry.File + ": stickyNotes, cleanProperties, ownAssets, cursadaMethod y dynamicByCode deben ser Yes");
                }

                if (IsNonShader(entry.Method))
                {
                    // INT-5: un Compuesto declara lo que mide su composición (REV-B, hallazgo 3): Yes si algún atómico que
                    // compone desplaza vértices. Que coincida con lo medido lo verifica CatalogValidator en los dos sentidos.
                    bool compoundMeasured = entry.IsCompound && c.VertexDisplacement == TriState.Yes;
                    if (c.VertexDisplacement != TriState.NA && !compoundMeasured)
                    {
                        violations.Add(entry.File + ": vertexDisplacement debe ser NA para el método " + entry.Method
                            + (entry.IsCompound ? " (o Yes si la composición desplaza vértices)" : string.Empty));
                    }
                }
                else if (c.VertexDisplacement == TriState.NA)
                {
                    violations.Add(entry.File + ": vertexDisplacement debe ser Yes o No en un shader");
                }

                bool interactive = seed.station.interactive;
                TriState expectedInteraction = interactive ? TriState.Yes : TriState.NA;
                if (c.PlayerInteraction != expectedInteraction)
                {
                    violations.Add(entry.File + ": playerInteraction debe ser " + expectedInteraction);
                }

                if (entry.Driver == DynamicDriver.Ninguno)
                {
                    violations.Add(entry.File + ": dynamicByCode es Yes, dynamicDriver no puede ser Ninguno");
                }

                // INT-5: se quitó "un compuesto sin grafos propios declara NA en trigonometry, vectorOps y subgraphs". La
                // ficha mostraba "—" aunque la técnica estaba en lo que compone; ahora el seed declara lo medido sobre la
                // composición (Yes, o NA si ningún atómico la usa) y CatalogValidator falla si no coincide.
                if (entry.IsCompound && seed.graphs.Length == 0
                    && (c.Trigonometry == TriState.No || c.VectorOps == TriState.No || c.Subgraphs == TriState.No))
                {
                    violations.Add(entry.File + ": un compuesto sin grafos propios declara Yes (lo usa lo que compone) o NA, no No");
                }
            }

            AssertNoViolations("Checks de la consigna", violations);
        }

        [Test]
        public void Seeds_FulfilTheConsignaMatrix()
        {
            int opaque = 0, transparent = 0, choice = 0, vertices = 0, dynamicTitular = 0;
            int ppCursada = 0, ppDynamic = 0, particles = 0, complex = 0;
            var titulares = new List<string>();
            foreach (Entry entry in entries)
            {
                if (!entry.Seed.titular)
                {
                    continue;
                }

                titulares.Add(entry.Seed.code);
                ConsignaChecks c = entry.Checks;
                opaque += entry.Category == EffectCategory.ShaderOpaco ? 1 : 0;
                transparent += entry.Category == EffectCategory.ShaderTransparente ? 1 : 0;
                choice += entry.Category == EffectCategory.ShaderEleccion ? 1 : 0;
                vertices += c.VertexDisplacement == TriState.Yes ? 1 : 0;
                dynamicTitular += c.DynamicByCode == TriState.Yes ? 1 : 0;
                bool post = entry.Category == EffectCategory.PostProceso && entry.Method == EffectMethod.FullscreenShaderGraph;
                ppCursada += post && c.CursadaMethod == TriState.Yes ? 1 : 0;
                ppDynamic += post && c.DynamicByCode == TriState.Yes ? 1 : 0;
                particles += entry.Category == EffectCategory.Particulas
                    && (entry.Method == EffectMethod.VfxGraph || entry.Method == EffectMethod.Shuriken)
                    && c.CursadaMethod == TriState.Yes ? 1 : 0;
                complex += entry.Category == EffectCategory.Complejo && c.PlayerInteraction == TriState.Yes ? 1 : 0;
            }

            Assert.That(opaque, Is.GreaterThanOrEqualTo(2), "titulares de shader opaco");
            Assert.That(transparent, Is.GreaterThanOrEqualTo(2), "titulares de shader transparente");
            Assert.That(choice, Is.GreaterThanOrEqualTo(2), "titulares de shader a elección");
            Assert.That(vertices, Is.GreaterThanOrEqualTo(2), "titulares con desplazamiento de vértices");
            Assert.That(dynamicTitular, Is.GreaterThanOrEqualTo(1), "titulares dinámicos");
            Assert.That(ppCursada, Is.GreaterThanOrEqualTo(2), "post procesos titulares con el método de cursada");
            Assert.That(ppDynamic, Is.GreaterThanOrEqualTo(1), "post procesos titulares dinámicos");
            Assert.That(particles, Is.GreaterThanOrEqualTo(2), "partículas titulares con el método de cursada");
            Assert.That(complex, Is.GreaterThanOrEqualTo(2), "complejos titulares con interacción");

            var expected = new List<string>();
            foreach (PlanRow row in Plan)
            {
                if (row.Titular)
                {
                    expected.Add(row.Code);
                }
            }

            titulares.Sort(StringComparer.Ordinal);
            expected.Sort(StringComparer.Ordinal);
            Assert.That(string.Join(",", titulares), Is.EqualTo(string.Join(",", expected)), "titulares del plan (sección 3)");
        }

        private static int RowOf(string prefix)
        {
            switch (prefix)
            {
                case "SH-OP": return 0;
                case "SH-TR": return 1;
                case "SH-EL": return 2;
                case "PP": return 3;
                case "PS": return 4;
                case "EC": return 5;
                case "EX": return 6;
                default: return -1;
            }
        }

        private static EffectCategory CategoryOf(string prefix)
        {
            switch (prefix)
            {
                case "SH-OP": return EffectCategory.ShaderOpaco;
                case "SH-TR": return EffectCategory.ShaderTransparente;
                case "SH-EL": return EffectCategory.ShaderEleccion;
                case "PP": return EffectCategory.PostProceso;
                case "PS": return EffectCategory.Particulas;
                case "EC": return EffectCategory.Complejo;
                default: return EffectCategory.Extra;
            }
        }

        // ------------------------------------------------------------------ catálogo y textos de la ficha

        [Test]
        public void FichaText_HasTenCheckLabelsInTheSheetOrder()
        {
            string[] expected =
            {
                "Desplazamiento de vértices", "Dinámico por código", "Método de cursada", "Trigonometría",
                "Operaciones vectoriales", "Subgraphs", "Sticky notes", "Propiedades prolijas",
                "Interacción del jugador", "Assets propios",
            };
            Assert.That(ConsignaChecks.Count, Is.EqualTo(10));
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.That(FichaText.CheckLabel(i), Is.EqualTo(expected[i]), "etiqueta " + i);
            }

            Assert.Throws<ArgumentOutOfRangeException>(() => FichaText.CheckLabel(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => FichaText.CheckLabel(10));
        }

        [Test]
        public void FichaText_LabelsEveryMethodAndDriver()
        {
            Assert.That(FichaText.MethodLabel(EffectMethod.ShaderGraphLit), Is.EqualTo("Shader Graph Lit"));
            Assert.That(FichaText.MethodLabel(EffectMethod.FullscreenShaderGraph), Is.EqualTo("Fullscreen Shader Graph"));
            Assert.That(FichaText.MethodLabel(EffectMethod.VfxGraph), Is.EqualTo("VFX Graph"));
            Assert.That(FichaText.MethodLabel(EffectMethod.Shuriken), Is.EqualTo("Shuriken"));
            Assert.That(FichaText.MethodLabel(EffectMethod.Compuesto), Is.EqualTo("Compuesto"));
            foreach (EffectMethod method in Enum.GetValues(typeof(EffectMethod)))
            {
                Assert.That(string.IsNullOrEmpty(FichaText.MethodLabel(method)), Is.False, method.ToString());
            }

            Assert.That(FichaText.DriverLabel(DynamicDriver.Ninguno), Is.EqualTo("—"));
            Assert.That(FichaText.DriverLabel(DynamicDriver.Codigo), Is.EqualTo("código"));
            Assert.That(FichaText.DriverLabel(DynamicDriver.Animacion), Is.EqualTo("animación"));
            Assert.That(FichaText.DriverLabel(DynamicDriver.CodigoYAnimacion), Is.EqualTo("código y animación"));
        }

        [Test]
        public void FichaText_WordCountSplitsOnBlanks()
        {
            Assert.That(FichaText.WordCount(null), Is.EqualTo(0));
            Assert.That(FichaText.WordCount(string.Empty), Is.EqualTo(0));
            Assert.That(FichaText.WordCount("   "), Is.EqualTo(0));
            Assert.That(FichaText.WordCount("Una"), Is.EqualTo(1));
            Assert.That(FichaText.WordCount("Muros que se agrietan, se queman y pierden material."), Is.EqualTo(9));
            Assert.That(FichaText.WordCount("  dos \t palabras\n"), Is.EqualTo(2));
        }

        [Test]
        public void ConsignaChecks_GetAndSetFollowTheSheetOrder()
        {
            var checks = new ConsignaChecks();
            for (int i = 0; i < ConsignaChecks.Count; i++)
            {
                Assert.That(checks.Get(i), Is.EqualTo(TriState.No), "valor inicial " + i);
                checks.Set(i, TriState.Yes);
                Assert.That(checks.Get(i), Is.EqualTo(TriState.Yes));
            }

            var other = new ConsignaChecks();
            Assert.That(checks.SameAs(other), Is.False);
            for (int i = 0; i < ConsignaChecks.Count; i++)
            {
                other.Set(i, TriState.Yes);
            }

            Assert.That(checks.SameAs(other), Is.True);
            checks.Set(0, TriState.NA);
            Assert.That(checks.VertexDisplacement, Is.EqualTo(TriState.NA));
            checks.Set(9, TriState.NA);
            Assert.That(checks.OwnAssets, Is.EqualTo(TriState.NA));
            Assert.Throws<ArgumentOutOfRangeException>(() => checks.Get(10));
            Assert.That(new StationLayout().EffectiveSpan, Is.EqualTo(1));
            Assert.That(new StationLayout { Span = 2 }.EffectiveSpan, Is.EqualTo(2));
        }

        [Test]
        [Category("RequiresUnity")]
        public void EffectCatalog_FindsByCode()
        {
            EffectCatalog catalog = ScriptableObject.CreateInstance<EffectCatalog>();
            EffectDefinition first = ScriptableObject.CreateInstance<EffectDefinition>();
            EffectDefinition second = ScriptableObject.CreateInstance<EffectDefinition>();
            try
            {
                first.Code = "SH-OP-01";
                second.Code = "PP-03";
                catalog.SetEffects(new[] { first, null, second });
                Assert.That(catalog.Effects.Count, Is.EqualTo(2));
                Assert.That(catalog.Find("PP-03"), Is.SameAs(second));
                Assert.That(catalog.Find("SH-OP-01"), Is.SameAs(first));
                Assert.That(catalog.Find("EC-99"), Is.Null);
                Assert.That(catalog.Find(null), Is.Null);
                Assert.That(catalog.Find(string.Empty), Is.Null);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(first);
                UnityEngine.Object.DestroyImmediate(second);
                UnityEngine.Object.DestroyImmediate(catalog);
            }
        }
    }
}
