// VFXFinal · WP-16 · contrato v1
using System.IO;
using System.Linq;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.GraphAuthoring.Samples;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Tests.EditMode.GraphAuthoring
{
    /// <summary>Reglas del DSL de Shader Graph (plan 11.3) y lectura de las muestras generadas.</summary>
    public sealed class SgDslTests
    {
        const string RejectPath = "Assets/E_VFX/Final/Shaders/_Muestras/_PruebaRechazo.shadergraph";

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(RejectPath)) AssetDatabase.DeleteAsset(RejectPath);
        }

        [Test]
        public void Nombres_DePropiedad_SeValidan()
        {
            Assert.IsNull(SgNaming.CheckDisplayName("Velocidad Viento"));
            Assert.IsNotNull(SgNaming.CheckDisplayName("Float"), "nombre por defecto");
            Assert.IsNotNull(SgNaming.CheckDisplayName("velocidad"), "minúscula");
            Assert.IsNotNull(SgNaming.CheckDisplayName("UV"), "muy corto");
            Assert.IsNull(SgNaming.CheckExposedReference("_VelocidadViento"));
            Assert.IsNotNull(SgNaming.CheckExposedReference("VelocidadViento"), "sin guion bajo");
            Assert.IsNotNull(SgNaming.CheckExposedReference("_VFX_Algo"), "prefijo de global");
            Assert.IsNull(SgNaming.CheckGlobalReference("_VFX_ColorNiebla"));
            Assert.IsNotNull(SgNaming.CheckGlobalReference("_ColorNiebla"));
            Assert.IsNull(SgNaming.CheckGroupTitle("1 · Base"));
            Assert.IsNotNull(SgNaming.CheckGroupTitle("Base"));
        }

        [Test]
        public void Save_RechazaNodoFueraDeGrupo_SinEscribir()
        {
            var g = Sg.NewGraph(RejectPath, SgTarget.UrpUnlit(null));
            var n = g.Node("MultiplyNode").In("A", 1f).In("B", 2f);
            g.Fragment.BaseColor(n.Out());
            var e = Assert.Catch(() => g.Save());
            StringAssert.Contains("grupo", e.Message.ToLowerInvariant());
            Assert.IsFalse(File.Exists(RejectPath), "Save rechazado no debe escribir el archivo");
        }

        [Test]
        public void Save_RechazaNombreDePropiedadInvalido_SinEscribir()
        {
            var e = Assert.Catch(() =>
            {
                var g = Sg.NewGraph(RejectPath, SgTarget.UrpUnlit(null));
                using (g.Group("1 · Base"))
                {
                    g.Sticky("Prueba", "Grupo de prueba para verificar que un nombre de propiedad por defecto (Float) hace fallar el guardado del grafo.");
                    var p = g.Float("Float", "_Float", 1f);
                    g.Fragment.BaseColor(p.Port);
                }
                g.Save();
            });
            StringAssert.Contains("Float", e.Message);
            StringAssert.DoesNotContain("no está activo", e.Message);
            Assert.IsFalse(File.Exists(RejectPath));
        }

        [Test]
        public void Muestra_LitOndulado_TieneDesplazamientoYGrupos()
        {
            var r = Sg.Inspect(DslSamples.LitPath);
            Assert.AreEqual(0, r.Errors, string.Join(" | ", r.ErrorMessages));
            Assert.IsTrue(r.VertexPositionConnected);
            Assert.GreaterOrEqual(r.Groups, 1);
            Assert.GreaterOrEqual(r.StickyNotes, 1);
            Assert.IsEmpty(r.NonCursadaNodesWithoutNote);
            Assert.IsEmpty(r.NamingViolations);
        }

        [Test]
        public void Muestra_SubGraph_DeclaraSusSalidas()
        {
            var r = Sg.Inspect(DslSamples.SubPath);
            Assert.IsTrue(r.IsSubGraph);
            Assert.AreEqual(0, r.Errors, string.Join(" | ", r.ErrorMessages));
            CollectionAssert.IsSubsetOf(new[] { "Onda", "Inversa" }, r.Outputs);
            var user = Sg.Inspect(DslSamples.UsesSubPath);
            Assert.AreEqual(1, user.SubGraphs);
        }

        [Test]
        public void Muestra_ParticulaVfx_SoportaVfxGraph()
        {
            var r = Sg.Inspect(DslVfxSample.ShaderPath);
            Assert.AreEqual(0, r.Errors, string.Join(" | ", r.ErrorMessages));
            Assert.IsTrue(r.SupportsVfx);
            Assert.IsTrue(r.PropertyReferences.Contains("_ColorParticula"));
        }

        [Test]
        public void Muestras_CompilanSinErrores()
        {
            foreach (var path in new[] { DslSamples.AdditivePath, DslSamples.FullscreenPath, DslSamples.DecalPath, DslSamples.XRayPath })
            {
                var r = Sg.Inspect(path);
                Assert.AreEqual(0, r.Errors, path + ": " + string.Join(" | ", r.ErrorMessages));
                Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<Shader>(path), path);
            }
        }
    }
}
