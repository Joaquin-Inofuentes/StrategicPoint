// VFXFinal · WP-23 · contrato v2-SP
using System;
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
    /// Los dos grafos de WP-23 se generan con el DSL, importan sin errores y pasan <see cref="GraphValidator"/> (grupos,
    /// una nota por grupo, nombres de propiedades, nodos no vistos con nota). Necesitan el Editor (AssetDatabase, Shader
    /// Graph): fuera de Unity quedan inconclusas.
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    [Category("NecesitaEditor")]
    public sealed class Lg07Lg09_GraphTests
    {
        [Test]
        public void Lg07_Graph_Generates_Imports_AndPassesTheValidator()
        {
            BuildAndCheck(new Lg07_RecogerItemGraphs(), Lg07_RecogerItemGraphs.GraphPath, true);
        }

        [Test]
        public void Lg09_Graph_Generates_Imports_AndPassesTheValidator()
        {
            BuildAndCheck(new Lg09_MedallaLogroGraphs(), Lg09_MedallaLogroGraphs.GraphPath, true);
        }

        private static void BuildAndCheck(IEffectGraphBuilder builder, string relativePath, bool vertexDisplacement)
        {
            var log = new ListLog();
            string path = "Assets/E_VFX/Final/" + relativePath;
            try
            {
                var paths = new PipelinePaths();
                var context = new GraphBuildContext(paths, log);
                context.BeginBuilder();
                builder.Build(context);
                context.EndBuilder(builder.GetType().Name);
            }
            catch (System.Security.SecurityException)
            {
                Assert.Inconclusive("Necesita Unity (AssetDatabase y Shader Graph son nativos).");
            }

            SgReport sg = Sg.Inspect(path);
            Assert.That(sg.Errors, Is.EqualTo(0), path + ": " + string.Join(" | ", sg.ErrorMessages));
            Assert.That(sg.NamingViolations.Length, Is.EqualTo(0), path + ": " + string.Join(" | ", sg.NamingViolations));
            Assert.That(sg.Groups, Is.GreaterThan(0), path);
            Assert.That(sg.StickyNotes, Is.GreaterThanOrEqualTo(sg.Groups), path + ": una nota por grupo");
            Assert.That(sg.NonCursadaNodesWithoutNote.Length, Is.EqualTo(0), path + ": " + string.Join(", ", sg.NonCursadaNodesWithoutNote));
            GraphMetrics metrics = new DslGraphInspector().Inspect(path);
            Assert.That(metrics.ok, Is.True, path + ": " + string.Join(" | ", metrics.faults));
            Assert.That(log.Errors, Is.Empty, string.Join(" | ", log.Errors));
            if (vertexDisplacement)
            {
                Assert.That(metrics.vertexPositionConnected, Is.True, path + ": Vertex.Position tiene que estar conectado (check V de la semilla)");
            }
        }
    }
}
