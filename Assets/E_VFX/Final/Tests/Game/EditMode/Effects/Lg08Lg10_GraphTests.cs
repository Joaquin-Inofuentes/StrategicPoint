// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.F2;
using DaVinci.VFXFinal.Editor.Pipeline;
using DaVinci.VFXFinal.GraphAuthoring;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Effects
{
    /// <summary>
    /// Los cinco grafos de WP-24 (LG-08: barrido de pantalla y cinta; LG-10: estandarte, color de victoria y bengalas) se
    /// generan con el DSL, importan sin errores y pasan <see cref="GraphValidator"/> (grupos con nota, nombres de
    /// propiedades, nodos no vistos con nota). Las propiedades expuestas son las que usa la vista. Necesitan el Editor
    /// (AssetDatabase, Shader Graph, VFX Graph): fuera de Unity quedan inconclusas. Los subgraphs SGS_* de WP-17 tienen que
    /// estar generados antes (F2Forja / GenerateAll).
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    [Category("NecesitaEditor")]
    public sealed class Lg08Lg10_GraphTests
    {
        private const string Root = "Assets/E_VFX/Final/";

        [Test]
        public void Lg08_Graphs_Generate_Import_AndPassTheValidator()
        {
            Build(new Lg08_MisionCumplidaGraphs());

            SgReport sweep = CheckShaderGraph(Lg08_MisionCumplidaGraphs.SweepGraphPath, false);
            CollectionAssert.Contains(sweep.PropertyReferences, Lg08_MisionCumplidaViewConfig.AvanceProperty);
            CollectionAssert.Contains(sweep.PropertyReferences, Lg08_MisionCumplidaViewConfig.LentitudProperty);
            CollectionAssert.Contains(sweep.PropertyReferences, Lg08_MisionCumplidaViewConfig.FranjasProperty);

            SgReport ribbon = CheckShaderGraph(Lg08_MisionCumplidaGraphs.RibbonGraphPath, true);
            CollectionAssert.Contains(ribbon.PropertyReferences, Lg08_MisionCumplidaViewConfig.DespliegueProperty);
            CollectionAssert.Contains(ribbon.PropertyReferences, Lg08_MisionCumplidaViewConfig.OpacidadProperty);
        }

        [Test]
        public void Lg10_Graphs_Generate_Import_AndPassTheValidator()
        {
            Build(new Lg10_VictoriaGraphs());

            SgReport standard = CheckShaderGraph(Lg10_VictoriaGraphs.StandardGraphPath, true);
            CollectionAssert.Contains(standard.PropertyReferences, Lg10_VictoriaViewConfig.IzadoProperty);
            CollectionAssert.Contains(standard.PropertyReferences, Lg10_VictoriaViewConfig.AmplitudAltaProperty);
            SgReport color = CheckShaderGraph(Lg10_VictoriaGraphs.ColorGraphPath, false);
            CollectionAssert.Contains(color.PropertyReferences, Lg10_VictoriaViewConfig.CambioProperty);
            CollectionAssert.Contains(color.PropertyReferences, Lg10_VictoriaViewConfig.BarridoProperty);

            string vfxPath = Root + Lg10_VictoriaGraphs.FlaresGraphPath;
            VfxReport flares = Vfx.Inspect(vfxPath);
            Assert.That(flares.Errors, Is.EqualTo(0), string.Join(" | ", flares.ErrorMessages));
            Assert.That(flares.Systems, Is.EqualTo(4), "estela, estallido, brillos y humo");
            Assert.That(flares.Groups, Is.EqualTo(4));
            Assert.That(flares.StickyNotes, Is.GreaterThanOrEqualTo(flares.Groups), "una nota por grupo");
            Assert.That(flares.NamingViolations, Is.Empty);
            CollectionAssert.Contains(flares.Events, Lg10_VictoriaViewConfig.BurstEvent);
            foreach (string property in new[]
            {
                Lg10_VictoriaViewConfig.HeadPositionProperty, Lg10_VictoriaViewConfig.TrailRateProperty,
                Lg10_VictoriaViewConfig.FlareColorProperty, Lg10_VictoriaViewConfig.BurstPointProperty,
                Lg10_VictoriaViewConfig.SparkCountProperty, Lg10_VictoriaViewConfig.GlitterCountProperty,
                Lg10_VictoriaViewConfig.SmokeCountProperty, Lg10_VictoriaViewConfig.GravityProperty,
            })
            {
                CollectionAssert.Contains(flares.ExposedProperties, property);
            }

            string outputs = string.Join(";", flares.OutputsShaderGraphs);
            StringAssert.Contains("VFX_Chispa.shadergraph", outputs);
            StringAssert.Contains("VFX_Humo.shadergraph", outputs);
            GraphMetrics metrics = new DslGraphInspector().Inspect(vfxPath);
            Assert.That(metrics.ok, Is.True, vfxPath + ": " + string.Join(" | ", metrics.faults));
        }

        // ------------------------------------------------------------------ apoyo

        private static void Build(IEffectGraphBuilder builder)
        {
            var log = new ListLog();
            try
            {
                var context = new GraphBuildContext(new PipelinePaths(), log);
                context.BeginBuilder();
                builder.Build(context);
                context.EndBuilder(builder.GetType().Name);
            }
            catch (System.Security.SecurityException)
            {
                Assert.Inconclusive("Necesita Unity (AssetDatabase, Shader Graph y VFX Graph son nativos).");
            }

            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
        }

        private static SgReport CheckShaderGraph(string relativePath, bool vertexDisplacement)
        {
            string path = Root + relativePath;
            SgReport sg = Sg.Inspect(path);
            Assert.That(sg.Errors, Is.EqualTo(0), path + ": " + string.Join(" | ", sg.ErrorMessages));
            Assert.That(sg.NamingViolations.Length, Is.EqualTo(0), path + ": " + string.Join(" | ", sg.NamingViolations));
            Assert.That(sg.Groups, Is.GreaterThan(0), path);
            Assert.That(sg.StickyNotes, Is.GreaterThanOrEqualTo(sg.Groups), path + ": una nota por grupo");
            Assert.That(sg.NonCursadaNodesWithoutNote.Length, Is.EqualTo(0), path + ": " + string.Join(", ", sg.NonCursadaNodesWithoutNote));
            GraphMetrics metrics = new DslGraphInspector().Inspect(path);
            Assert.That(metrics.ok, Is.True, path + ": " + string.Join(" | ", metrics.faults));
            if (vertexDisplacement)
            {
                Assert.That(metrics.vertexPositionConnected, Is.True, path + ": Vertex.Position conectado (check V de la semilla)");
            }

            return sg;
        }
    }
}
