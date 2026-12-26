// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.Pipeline;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    // ====================================================================== builders de prueba
    // Viven en un assembly de tests: BuilderDiscovery los deja afuera de GenerateAll y sólo los ve si se le pide.

    public sealed class PipelineTestGraphBuilderB : IEffectGraphBuilder
    {
        public string EffectCode => "ZZ-TS-02";

        public void Build(IGraphBuildContext context)
        {
        }
    }

    public sealed class PipelineTestGraphBuilderA : IEffectGraphBuilder
    {
        public string EffectCode => "ZZ-TS-01";

        public void Build(IGraphBuildContext context)
        {
        }
    }

    public abstract class PipelineTestAbstractGraphBuilder : IEffectGraphBuilder
    {
        public string EffectCode => "ZZ-TS-00";

        public void Build(IGraphBuildContext context)
        {
        }
    }

    public sealed class PipelineTestGraphBuilderWithArgument : IEffectGraphBuilder
    {
        public PipelineTestGraphBuilderWithArgument(int value)
        {
            Value = value;
        }

        public int Value { get; }

        public string EffectCode => "ZZ-TS-09";

        public void Build(IGraphBuildContext context)
        {
        }
    }

    public sealed class PipelineTestAssetBuilderComplex : IEffectAssetBuilder
    {
        public string EffectCode => "ZZ-TS-01";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
        }
    }

    public sealed class PipelineTestAssetBuilderAtomicB : IEffectAssetBuilder
    {
        public string EffectCode => "ZZ-TS-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
        }
    }

    public sealed class PipelineTestAssetBuilderAtomicA : IEffectAssetBuilder
    {
        public string EffectCode => "ZZ-TS-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
        }
    }

    // ====================================================================== pruebas sin motor

    /// <summary>
    /// Lógica pura del pipeline (sin AssetDatabase ni objetos de Unity): también corren fuera de Unity con el
    /// VfxTestRunner de la compilación sombra.
    /// </summary>
    [TestFixture]
    [Category("Pipeline")]
    public sealed class PipelinePureTests
    {
        private static readonly Type[] GraphCandidates =
        {
            typeof(PipelineTestGraphBuilderB), typeof(PipelineTestAbstractGraphBuilder), typeof(string),
            typeof(PipelineTestGraphBuilderA), typeof(PipelineTestGraphBuilderB),
        };

        [Test]
        public void Discovery_FindsTestGraphBuilders_OrderedByCode()
        {
            List<BuilderDiscovery.Found<IEffectGraphBuilder>> found = BuilderDiscovery.GraphBuilders(GraphCandidates, true);

            Assert.That(found.Count, Is.EqualTo(2), "abstractos, repetidos y tipos ajenos quedan afuera");
            Assert.That(found[0].Instance.EffectCode, Is.EqualTo("ZZ-TS-01"));
            Assert.That(found[1].Instance.EffectCode, Is.EqualTo("ZZ-TS-02"));
            Assert.That(found[0].Type, Is.EqualTo(typeof(PipelineTestGraphBuilderA)));
        }

        [Test]
        public void Discovery_SkipsTestAssemblies_UnlessAsked()
        {
            Assert.That(BuilderDiscovery.IsTestAssembly(typeof(PipelinePureTests).Assembly), Is.True);
            Assert.That(BuilderDiscovery.IsTestAssembly(typeof(BuilderDiscovery).Assembly), Is.False);
            Assert.That(BuilderDiscovery.GraphBuilders(GraphCandidates, false), Is.Empty,
                "los builders de prueba no deben correr en GenerateAll");
        }

        [Test]
        public void Discovery_AssetBuilders_OrderedByOrderThenCode()
        {
            var candidates = new[]
            {
                typeof(PipelineTestAssetBuilderComplex), typeof(PipelineTestAssetBuilderAtomicB), typeof(PipelineTestAssetBuilderAtomicA),
            };

            List<BuilderDiscovery.Found<IEffectAssetBuilder>> found = BuilderDiscovery.AssetBuilders(candidates, true);

            Assert.That(found.Count, Is.EqualTo(3));
            Assert.That(found[0].Type, Is.EqualTo(typeof(PipelineTestAssetBuilderAtomicA)));
            Assert.That(found[1].Type, Is.EqualTo(typeof(PipelineTestAssetBuilderAtomicB)));
            Assert.That(found[2].Type, Is.EqualTo(typeof(PipelineTestAssetBuilderComplex)));
        }

        [Test]
        public void Discovery_OnlyCode_FiltersForVfxOnly()
        {
            List<BuilderDiscovery.Found<IEffectGraphBuilder>> all = BuilderDiscovery.GraphBuilders(GraphCandidates, true);

            List<BuilderDiscovery.Found<IEffectGraphBuilder>> only = BuilderDiscovery.OnlyCode(all, "ZZ-TS-02", b => b.EffectCode);

            Assert.That(only.Count, Is.EqualTo(1));
            Assert.That(only[0].Instance.EffectCode, Is.EqualTo("ZZ-TS-02"));
            Assert.That(BuilderDiscovery.OnlyCode(all, string.Empty, b => b.EffectCode).Count, Is.EqualTo(2));
        }

        [Test]
        public void Discovery_BuilderWithoutEmptyConstructor_FailsNamingIt()
        {
            var exception = Assert.Throws<InvalidOperationException>(() =>
                BuilderDiscovery.GraphBuilders(new[] { typeof(PipelineTestGraphBuilderWithArgument) }, true));

            StringAssert.Contains(nameof(PipelineTestGraphBuilderWithArgument), exception.Message);
        }

        [Test]
        public void Paths_OnlyGeneratedFoldersAndRelative()
        {
            var paths = new PipelinePaths();

            Assert.That(paths.Generated("Data/Catalog/X.asset", ".asset"), Is.EqualTo("Assets/E_VFX/Final/Data/Catalog/X.asset"));
            Assert.That(paths.Generated("Assets/E_VFX/Final/Materials/M.mat", ".mat"), Is.EqualTo("Assets/E_VFX/Final/Materials/M.mat"));
            Assert.Throws<ArgumentException>(() => paths.Generated("Scripts/X.asset", ".asset"));
            Assert.Throws<ArgumentException>(() => paths.Generated("Data/../Core/X.asset", ".asset"));
            Assert.Throws<ArgumentException>(() => paths.Generated("Data/X.mat", ".asset"));
            Assert.Throws<ArgumentException>(() => paths.Generated("Assets/Otra/Data/X.asset", ".asset"));
            Assert.Throws<ArgumentException>(() => paths.Generated(@"C:\Data\X.asset", ".asset"));
            Assert.That(paths.StationPrefab("SH-OP-01", "ShOp01_Degradacion"),
                Is.EqualTo("Assets/E_VFX/Final/Prefabs/Stations/SH-OP-01_ShOp01_Degradacion_Station.prefab"));
        }

        [Test]
        public void CommandLine_ReadsOwnArguments()
        {
            var args = new[] { "Unity.exe", "-batchmode", "-vfxOnly", "SH-TR-03", "-vfxOut", "D:\\out\\x", "-quit" };

            Assert.That(CommandLineArgs.Value(args, "-vfxOnly"), Is.EqualTo("SH-TR-03"));
            Assert.That(CommandLineArgs.Value(args, "-VFXOUT"), Is.EqualTo("D:\\out\\x"));
            Assert.That(CommandLineArgs.Value(args, "-vfxReports"), Is.Null);
            Assert.That(CommandLineArgs.Value(new[] { "-vfxOnly", "-quit" }, "-vfxOnly"), Is.Null);
            Assert.That(CommandLineArgs.Value(new[] { "-vfxOnly" }, "-vfxOnly"), Is.Null);
        }

        [Test]
        public void CommandLine_ContinueFlagAndCodeLists()   // INT-3
        {
            Assert.That(CommandLineArgs.Has(new[] { "Unity.exe", "-VFXCONTINUE" }, CommandLineArgs.Continue), Is.True);
            Assert.That(CommandLineArgs.Has(new[] { "Unity.exe", "-quit" }, CommandLineArgs.Continue), Is.False);
            Assert.That(EffectCodeList.Parse(" SH-OP-01, PP-03 ,,PS-04,PP-03"), Is.EqualTo(new[] { "SH-OP-01", "PP-03", "PS-04" }));
            Assert.That(EffectCodeList.Parse(null), Is.Empty);
            Assert.That(EffectCodeList.Matches("SH-OP-01,PP-03", "PP-03"), Is.True);
            Assert.That(EffectCodeList.Matches("SH-OP-01,PP-03", "PP-0"), Is.False);
            Assert.That(EffectCodeList.Matches(string.Empty, "X"), Is.True);

            List<BuilderDiscovery.Found<IEffectGraphBuilder>> all = BuilderDiscovery.GraphBuilders(GraphCandidates, true);
            Assert.That(BuilderDiscovery.OnlyCode(all, "ZZ-TS-02,NADA", b => b.EffectCode).Count, Is.EqualTo(1));
        }

        [TestCase("Color Base", true)]
        [TestCase("Intensidad Emision", true)]
        [TestCase("_ColorBase", true)]
        [TestCase("_VFX_ShockCenter", true)]
        [TestCase("Intensidad Emision|_IntensidadEmision", true)]
        [TestCase("Color Base (_ColorBase)", true)]
        [TestCase("Float", false)]
        [TestCase("Color (1)", false)]
        [TestCase("color base", false)]
        [TestCase("_colorBase", false)]
        [TestCase("Ab", false)]
        [TestCase("Una Propiedad Con Un Nombre Larguisimo", false)]
        [TestCase("Color Base|_color", false)]
        public void PropertyNaming_FollowsConvention(string name, bool valid)
        {
            Assert.That(PropertyNaming.Check(name) == null, Is.EqualTo(valid), PropertyNaming.Check(name));
        }

        [Test]
        public void NodeNames_NormalizeClassAndDisplayNames()
        {
            Assert.That(NodeNames.Normalize("SineNode"), Is.EqualTo("sine"));
            Assert.That(NodeNames.Normalize("UnityEditor.ShaderGraph.PolarCoordinatesNode"), Is.EqualTo("polarcoordinates"));
            Assert.That(NodeNames.Normalize("Dot Product"), Is.EqualTo("dotproduct"));
            Assert.That(NodeNames.Normalize("Fresnel Effect"), Is.EqualTo("fresneleffect"));
        }

        [Test]
        public void GraphValidator_FaultsForMissingNotesGroupsAndNames()
        {
            var clean = HonestMetrics("Assets/E_VFX/Final/Shaders/SH-OP-01_Degradacion.shadergraph");
            GraphValidator.Evaluate(clean);
            Assert.That(clean.ok, Is.True, string.Join("; ", clean.faults));

            var dirty = HonestMetrics("Assets/E_VFX/Final/Shaders/Prueba.shadergraph");
            dirty.groups = 0;
            dirty.nonCursadaNodesWithoutNote = new[] { "VoronoiNode" };
            dirty.propertyNames = new[] { "Float" };
            dirty.compileErrors = 1;
            GraphValidator.Evaluate(dirty);

            Assert.That(dirty.ok, Is.False);
            Assert.That(dirty.faults.Length, Is.EqualTo(4), string.Join("; ", dirty.faults));
            Assert.That(dirty.fileNameOk, Is.False, "Prueba.shadergraph no sigue <Código>_<Nombre>");
        }

        /// <summary>Métricas de un grafo prolijo (las usa también el test del validador del catálogo).</summary>
        internal static GraphMetrics HonestMetrics(string path)
        {
            var metrics = new GraphMetrics
            {
                path = path,
                kind = GraphValidator.KindOf(path),
                exists = true,
                nodes = 6,
                groups = 3,
                stickyNotes = 3,
                subGraphs = 1,
                vertexPositionConnected = true,
                nodeTypes = new[] { "PropertyNode", "MultiplyNode", "DotProductNode", "SubGraphNode", "VoronoiNode" },
                propertyNames = new[] { "Color Base|_ColorBase", "_VFX_Danio" },
            };
            return metrics;
        }
    }

    // ====================================================================== pruebas con el Editor

    /// <summary>
    /// Contextos, catálogo y validador contra la base de assets real, en una carpeta temporal
    /// (<c>Assets/__VFXFinalPipelineTests</c>) que se borra al terminar cada prueba.
    /// </summary>
    [TestFixture]
    [Category("Pipeline")]
    public sealed class PipelineTests
    {
        private const string TempRoot = "Assets/__VFXFinalPipelineTests";
        private string _seedDirectory;

        [SetUp]
        public void SetUp()
        {
            DeleteTemp();
            AssetFolders.Ensure(TempRoot);
            _seedDirectory = Path.Combine(Path.GetTempPath(), "VFXFinalPipelineTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_seedDirectory);
        }

        [TearDown]
        public void TearDown()
        {
            DeleteTemp();
            if (_seedDirectory != null && Directory.Exists(_seedDirectory))
            {
                Directory.Delete(_seedDirectory, true);
            }
        }

        // ------------------------------------------------------------------ descubrimiento con TypeCache

        [Test]
        public void Discovery_TypeCacheFindsTestBuilders_ButProductionListDoesNot()
        {
            var candidates = new List<Type>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<IEffectGraphBuilder>())
            {
                if (type != typeof(PipelineTestGraphBuilderWithArgument))   // ése se prueba aparte: no tiene constructor vacío
                {
                    candidates.Add(type);
                }
            }

            List<BuilderDiscovery.Found<IEffectGraphBuilder>> withTests = BuilderDiscovery.GraphBuilders(candidates, true);
            List<BuilderDiscovery.Found<IEffectGraphBuilder>> production = BuilderDiscovery.GraphBuilders();

            Assert.That(withTests.Exists(f => f.Type == typeof(PipelineTestGraphBuilderA)), Is.True);
            Assert.That(production.Exists(f => f.Type == typeof(PipelineTestGraphBuilderA)), Is.False);
        }

        // ------------------------------------------------------------------ contextos: crear y actualizar sin cambiar GUID

        [Test]
        public void AssetContext_Data_CreatesThenUpdates_KeepingGuid()
        {
            var context = new AssetBuildContext(new PipelinePaths(TempRoot), null, new ListLog());

            context.BeginBuilder();
            EffectDefinition first = context.Data<EffectDefinition>("Data/Pruebas/Dato.asset", d => d.Number = 1);
            Assert.That(context.Ledger.Created, Is.EqualTo(1));
            string guid = AssetDatabase.AssetPathToGUID(TempRoot + "/Data/Pruebas/Dato.asset");

            context.BeginBuilder();
            EffectDefinition second = context.Data<EffectDefinition>("Data/Pruebas/Dato.asset", d => d.Number = 2);

            Assert.That(context.Ledger.Updated, Is.EqualTo(1));
            Assert.That(context.Ledger.Created, Is.EqualTo(0));
            Assert.That(AssetDatabase.AssetPathToGUID(TempRoot + "/Data/Pruebas/Dato.asset"), Is.EqualTo(guid));
            Assert.That(second, Is.SameAs(first));
            Assert.That(second.Number, Is.EqualTo(2));
        }

        [Test]
        public void AssetContext_Material_CreatesThenUpdates_KeepingGuid()
        {
            string shaderPath = TempRoot + "/Shaders/Pruebas/PruebaPipeline.shader";
            AssetFolders.EnsureFor(shaderPath);
            File.WriteAllText(PipelinePaths.ToFileSystem(shaderPath),
                "Shader \"Hidden/VFXFinal/PruebaPipeline\" { SubShader { Pass { } } }");
            AssetDatabase.ImportAsset(shaderPath, ImportAssetOptions.ForceSynchronousImport);
            var context = new AssetBuildContext(new PipelinePaths(TempRoot), null, new ListLog());

            Material first = context.Material("Materials/Pruebas/Prueba.mat", "Shaders/Pruebas/PruebaPipeline.shader", m => m.renderQueue = 2001);
            string guid = AssetDatabase.AssetPathToGUID(TempRoot + "/Materials/Pruebas/Prueba.mat");
            Material second = context.Material("Materials/Pruebas/Prueba.mat", "Shaders/Pruebas/PruebaPipeline.shader", m => m.renderQueue = 2002);

            Assert.That(string.IsNullOrEmpty(guid), Is.False);
            Assert.That(AssetDatabase.AssetPathToGUID(TempRoot + "/Materials/Pruebas/Prueba.mat"), Is.EqualTo(guid));
            // INT: Unity puede devolver otra instancia en memoria del mismo asset; lo que importa es ruta + GUID + valores.
            Assert.That(second != null, Is.True);
            Assert.That(AssetDatabase.GetAssetPath(second), Is.EqualTo(TempRoot + "/Materials/Pruebas/Prueba.mat"));
            Assert.That(second.renderQueue, Is.EqualTo(2002));
            Assert.That(second.shader, Is.EqualTo(AssetDatabase.LoadAssetAtPath<Shader>(shaderPath)));
        }

        [Test]
        public void AssetContext_Prefab_OverwritesKeepingGuid_AndDestroysTemporary()
        {
            var context = new AssetBuildContext(new PipelinePaths(TempRoot), null, new ListLog());
            GameObject temporary = null;

            context.Prefab("Prefabs/Pruebas/Caja.prefab", () => temporary = new GameObject("Caja"));
            string guid = AssetDatabase.AssetPathToGUID(TempRoot + "/Prefabs/Pruebas/Caja.prefab");
            Assert.That(temporary == null, Is.True, "el contexto destruye el GameObject temporal");

            GameObject saved = context.Prefab("Prefabs/Pruebas/Caja.prefab", () =>
            {
                var root = new GameObject("Caja");
                new GameObject("Tapa").transform.SetParent(root.transform);
                return root;
            });

            Assert.That(AssetDatabase.AssetPathToGUID(TempRoot + "/Prefabs/Pruebas/Caja.prefab"), Is.EqualTo(guid));
            Assert.That(saved.transform.Find("Tapa"), Is.Not.Null);
        }

        [Test]
        public void AssetContext_RefusesForeignTypeAndOutsidePaths()
        {
            var context = new AssetBuildContext(new PipelinePaths(TempRoot), null, new ListLog());
            context.Data<EffectDefinition>("Data/Pruebas/Uno.asset", null);

            Assert.Throws<InvalidOperationException>(() => context.Data<EffectCatalog>("Data/Pruebas/Uno.asset", null),
                "no se borra un asset de otro tipo para recrearlo");
            Assert.Throws<ArgumentException>(() => context.Data<EffectDefinition>("Scripts/Uno.asset", null));
            Assert.Throws<InvalidOperationException>(() => context.Load<Material>("Materials/NoExiste.mat"));
        }

        [Test]
        public void GraphContext_MissingSharedSubGraph_FailsWithClearMessage()
        {
            var context = new GraphBuildContext(new PipelinePaths(TempRoot), new ListLog());

            var exception = Assert.Throws<InvalidOperationException>(() => context.SharedSubGraph("SGS_NoExiste"));

            StringAssert.Contains("SGS_NoExiste", exception.Message);
        }

        // ------------------------------------------------------------------ catálogo desde seeds de prueba

        [Test]
        public void Catalog_FromTestSeeds_CreatesDefinitions_KeepsGuids_AndDetectsIntegration()
        {
            WriteSeed("ZZ-TS-02", 902, "ZzTs02_Segundo", "Segundo efecto", "Prueba del catálogo con dos seeds.");
            WriteSeed("ZZ-TS-01", 901, "ZzTs01_Primero", "Primer efecto", "Prueba del catálogo con dos seeds.");
            var paths = new PipelinePaths(TempRoot);
            var log = new ListLog();

            SeedSet seeds = SeedImporter.LoadDirectory(_seedDirectory);
            Assert.That(seeds.Ok, Is.True, seeds.Describe());
            Assert.That(seeds.Seeds.Count, Is.EqualTo(2));
            Assert.That(seeds.Seeds[0].code, Is.EqualTo("ZZ-TS-01"), "ordenados por número");

            CatalogBuilder.Result first = CatalogBuilder.Build(paths, seeds, log);
            EffectDefinition one = first.Catalog.Find("ZZ-TS-01");
            Assert.That(first.Catalog.Effects.Count, Is.EqualTo(2));
            Assert.That(first.Catalog.ContractVersion, Is.EqualTo(1));
            Assert.That(one, Is.Not.Null);
            Assert.That(one.DisplayName, Is.EqualTo("Primer efecto"));
            Assert.That(one.Declared.VertexDisplacement, Is.EqualTo(TriState.Yes));
            Assert.That(one.Declared.PlayerInteraction, Is.EqualTo(TriState.NA));
            Assert.That(one.Station.Kind, Is.EqualTo(StationKind.Tarima));
            Assert.That(one.GraphPaths, Is.EqualTo(new[] { "Shaders/ZZ-TS-01_Prueba.shadergraph" }));
            Assert.That(one.Integrated, Is.False, "todavía no hay prefab de estación");
            string definitionGuid = AssetDatabase.AssetPathToGUID(paths.DefinitionAsset("ZZ-TS-01", "ZzTs01_Primero"));
            string catalogGuid = AssetDatabase.AssetPathToGUID(paths.CatalogAsset);

            string station = paths.StationPrefab("ZZ-TS-01", "ZzTs01_Primero");
            AssetFolders.EnsureFor(station);
            var temporary = new GameObject("Estacion");
            PrefabUtility.SaveAsPrefabAsset(temporary, station);
            Object.DestroyImmediate(temporary);

            CatalogBuilder.Result second = CatalogBuilder.Build(paths, seeds, log);

            Assert.That(second.Created, Is.EqualTo(0), "la segunda corrida no crea nada");
            Assert.That(AssetDatabase.AssetPathToGUID(paths.DefinitionAsset("ZZ-TS-01", "ZzTs01_Primero")), Is.EqualTo(definitionGuid));
            Assert.That(AssetDatabase.AssetPathToGUID(paths.CatalogAsset), Is.EqualTo(catalogGuid));
            Assert.That(second.Catalog.Find("ZZ-TS-01").Integrated, Is.True);
            Assert.That(second.Catalog.Find("ZZ-TS-02").Integrated, Is.False);
        }

        [Test]
        public void SeedImporter_ReportsBadValuesAndNames()
        {
            WriteSeed("ZZ-TS-01", 901, "ZzTs01_Primero", "Primer efecto", "Bien.", category: "Inventada");
            File.WriteAllText(Path.Combine(_seedDirectory, "ZZ-TS-03_MalNombre.effect.json"),
                SeedJson("ZZ-TS-03", 903, "ZzTs03_Tercero", "Tercero", "Bien.", "ShaderOpaco"));

            SeedSet seeds = SeedImporter.LoadDirectory(_seedDirectory);

            Assert.That(seeds.Ok, Is.False);
            string all = string.Join("\n", seeds.Errors);
            StringAssert.Contains("category", all);
            StringAssert.Contains("ZZ-TS-03_ZzTs03_Tercero.effect.json", all, "el archivo debe llamarse <Código>_<Slug>");
        }

        // ------------------------------------------------------------------ el catálogo no puede mentir

        [Test]
        public void Validator_HonestDefinition_Passes_AndWritesMeasured()
        {
            EffectDefinition honest = Definition("ZZ-TS-01", TriState.No);
            try
            {
                CatalogValidator.Result result = Validate(honest);

                Assert.That(result.Passed, Is.True, string.Join("\n", result.Failures));
                Assert.That(honest.Measured.VertexDisplacement, Is.EqualTo(TriState.Yes));
                Assert.That(honest.Measured.Trigonometry, Is.EqualTo(TriState.No));
                Assert.That(honest.Measured.PlayerInteraction, Is.EqualTo(TriState.NA));
            }
            finally
            {
                Object.DestroyImmediate(honest);
            }
        }

        [Test]
        public void Validator_DetectsLyingCheck()
        {
            EffectDefinition liar = Definition("ZZ-TS-01", TriState.Yes);   // declara trigonometría y el grafo no tiene
            try
            {
                CatalogValidator.Result result = Validate(liar);

                Assert.That(result.Passed, Is.False);
                Assert.That(result.Failures.Count, Is.EqualTo(1), string.Join("\n", result.Failures));
                StringAssert.Contains("trigonometry", result.Failures[0]);
                StringAssert.Contains("ZZ-TS-01", result.Failures[0]);
                Assert.That(liar.Measured.Trigonometry, Is.EqualTo(TriState.No), "lo medido queda escrito para la ficha");
            }
            finally
            {
                Object.DestroyImmediate(liar);
            }
        }

        [Test]
        public void Validator_TextLimits_ApplyEvenToPendingEffects()
        {
            EffectDefinition pending = Definition("ZZ-TS-01", TriState.Yes);
            pending.Integrated = false;
            pending.Description = "una dos tres cuatro cinco seis siete ocho nueve diez once";
            pending.DisplayName = new string('N', 33);
            try
            {
                CatalogValidator.Result result = Validate(pending);

                Assert.That(result.Passed, Is.False);
                Assert.That(result.Failures.Count, Is.EqualTo(2), "descripción y nombre; los checks de un pendiente no se miden");
                Assert.That(result.Report.entries[0].status, Is.EqualTo("falla"));
            }
            finally
            {
                Object.DestroyImmediate(pending);
            }
        }

        // ------------------------------------------------------------------ ayudas

        private static CatalogValidator.Result Validate(EffectDefinition definition)
        {
            var probe = new FakeProbe();
            GraphMetrics metrics = PipelinePureTests.HonestMetrics("Assets/E_VFX/Final/Shaders/ZZ-TS-01_Prueba.shadergraph");
            GraphValidator.Evaluate(metrics);
            probe.Graphs[metrics.path] = metrics;
            return CatalogValidator.Validate(new[] { definition }, new PipelinePaths(), probe, true, null, null, new ListLog());
        }

        private static EffectDefinition Definition(string code, TriState trigonometry)
        {
            var definition = ScriptableObject.CreateInstance<EffectDefinition>();
            definition.Code = code;
            definition.Slug = "ZzTs01_Prueba";
            definition.DisplayName = "Efecto de prueba";
            definition.Description = "Descripción corta del efecto de prueba.";
            definition.Number = 901;
            definition.Method = EffectMethod.ShaderGraphLit;
            definition.LoopSeconds = 4f;
            definition.GraphPaths = new[] { "Shaders/ZZ-TS-01_Prueba.shadergraph" };
            definition.Composes = new string[0];
            definition.Integrated = true;
            definition.Declared = new ConsignaChecks
            {
                VertexDisplacement = TriState.Yes,
                DynamicByCode = TriState.Yes,
                CursadaMethod = TriState.Yes,
                Trigonometry = trigonometry,
                VectorOps = TriState.Yes,
                Subgraphs = TriState.Yes,
                StickyNotes = TriState.Yes,
                CleanProperties = TriState.Yes,
                PlayerInteraction = TriState.NA,
                OwnAssets = TriState.Yes,
            };
            return definition;
        }

        private void WriteSeed(string code, int number, string slug, string name, string description, string category = "ShaderOpaco")
        {
            File.WriteAllText(Path.Combine(_seedDirectory, code + "_" + slug + ".effect.json"),
                SeedJson(code, number, slug, name, description, category));
        }

        private static string SeedJson(string code, int number, string slug, string name, string description, string category)
        {
            return "{\n"
                + "  \"schema\": 1, \"code\": \"" + code + "\", \"number\": " + number + ", \"slug\": \"" + slug + "\",\n"
                + "  \"name\": \"" + name + "\", \"category\": \"" + category + "\", \"description\": \"" + description + "\",\n"
                + "  \"loopSeconds\": 4.0, \"captureAtSeconds\": 2.0, \"titular\": false,\n"
                + "  \"method\": \"ShaderGraphLit\", \"dynamicDriver\": \"Codigo\",\n"
                + "  \"checks\": { \"vertexDisplacement\": \"Yes\", \"dynamicByCode\": \"Yes\", \"cursadaMethod\": \"Yes\",\n"
                + "    \"trigonometry\": \"No\", \"vectorOps\": \"Yes\", \"subgraphs\": \"Yes\", \"stickyNotes\": \"Yes\",\n"
                + "    \"cleanProperties\": \"Yes\", \"playerInteraction\": \"NA\", \"ownAssets\": \"Yes\" },\n"
                + "  \"graphs\": [\"Shaders/" + code + "_Prueba.shadergraph\"], \"models\": [], \"composes\": [], \"listens\": [\"ResetCue\"],\n"
                + "  \"station\": { \"row\": 0, \"column\": 0, \"kind\": \"Tarima\", \"interactive\": false, \"span\": 1 },\n"
                + "  \"capture\": { \"minChangedVsNeutral\": 0.02, \"minChangedOverTime\": 0.01 }\n"
                + "}\n";
        }

        private static void DeleteTemp()
        {
            if (AssetDatabase.IsValidFolder(TempRoot))
            {
                AssetDatabase.DeleteAsset(TempRoot);
            }
        }

        /// <summary>Doble de la sonda: grafos en memoria, sin prefabs ni dependencias externas.</summary>
        private sealed class FakeProbe : ICatalogProbe
        {
            public readonly Dictionary<string, GraphMetrics> Graphs = new Dictionary<string, GraphMetrics>(StringComparer.OrdinalIgnoreCase);

            public GraphMetrics Graph(string assetPath)
            {
                return Graphs.TryGetValue(assetPath, out GraphMetrics metrics) ? metrics : new GraphMetrics { path = assetPath };
            }

            public bool Exists(string assetPath)
            {
                return Graphs.ContainsKey(assetPath);
            }

            public bool HasParticleSystem(string prefabAssetPath)
            {
                return false;
            }

            public string[] ForeignMedia(string[] assetPaths, string root)
            {
                return new string[0];
            }
        }
    }
}
