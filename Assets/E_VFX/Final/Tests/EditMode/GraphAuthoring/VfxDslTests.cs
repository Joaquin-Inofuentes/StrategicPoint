// VFXFinal · WP-16 · contrato v1
using System.IO;
using DaVinci.VFXFinal.GraphAuthoring;
using DaVinci.VFXFinal.GraphAuthoring.Samples;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Tests.EditMode.GraphAuthoring
{
    /// <summary>Reglas del DSL de VFX Graph y lectura de la muestra S2 (VFXGraphs/_Muestras/DSL_Chispas.vfx).</summary>
    public sealed class VfxDslTests
    {
        const string RejectPath = "Assets/E_VFX/Final/VFXGraphs/_Muestras/_PruebaRechazo.vfx";

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(RejectPath)) AssetDatabase.DeleteAsset(RejectPath);
        }

        [Test]
        public void Muestra_Chispas_TieneEventoPropiedadesGruposYNotas()
        {
            var r = Vfx.Inspect(DslVfxSample.VfxPath);
            Assert.AreEqual(0, r.Errors, string.Join(" | ", r.ErrorMessages));
            Assert.AreEqual(2, r.Systems);
            CollectionAssert.Contains(r.Events, DslVfxSample.EventName);
            CollectionAssert.Contains(r.ExposedProperties, "ColorChispa");
            CollectionAssert.Contains(r.ExposedProperties, "CantidadRafaga");
            CollectionAssert.Contains(r.OutputsShaderGraphs, DslVfxSample.ShaderPath);
            Assert.AreEqual(2, r.Groups);
            Assert.AreEqual(2, r.StickyNotes);
            Assert.IsEmpty(r.NamingViolations);
            foreach (var block in new[] { "VFXSpawnerBurst", "PositionSphere", "SetAttribute", "Gravity", "Drag", "CollisionPlane", "Orient" })
                CollectionAssert.Contains(r.BlockTypes, Vfx.BlockClassName(block)); // G1/P6 (PED-P3-01): en VFX 17.6 son PositionShape/CollisionShape
        }

        [Test]
        public void Muestra_Chispas_ExponeLasPropiedadesAlComponente()
        {
            var asset = AssetDatabase.LoadAssetAtPath<VisualEffectAsset>(DslVfxSample.VfxPath);
            Assert.IsNotNull(asset);
            var go = new GameObject("VFX prueba");
            try
            {
                var vfx = go.AddComponent<VisualEffect>();
                vfx.visualEffectAsset = asset;
                Assert.IsTrue(vfx.HasVector4("ColorChispa"), "ColorChispa");
                Assert.IsTrue(vfx.HasFloat("CantidadRafaga"), "CantidadRafaga");
                Assert.AreEqual(300f, vfx.GetFloat("CantidadRafaga"), 1e-4f);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Save_RechazaSistemaFueraDeGrupo()
        {
            var g = Vfx.NewGraph(RejectPath);
            g.System("Suelto", 16, VfxSpace.Local).SpawnRate(10f).OutputQuad(null, VfxBlend.Alpha, null);
            var e = Assert.Catch(() => g.Save());
            StringAssert.Contains("grupo", e.Message);
        }

        [Test]
        public void Save_RechazaNombresInvalidos()
        {
            var g = Vfx.NewGraph(RejectPath);
            var p = g.Exposed("color chispa", VfxType.Float, 1f, null);
            var s = g.System("Prueba", 16, VfxSpace.Local).SpawnRate(p).OutputQuad(null, VfxBlend.Alpha, null);
            g.Group("Sin numero", s);
            var e = Assert.Catch(() => g.Save());
            StringAssert.Contains("color chispa", e.Message);
            StringAssert.Contains("Sin numero", e.Message);
        }

        [Test]
        public void BloqueOSlotInexistente_DaErrorClaro()
        {
            var g = Vfx.NewGraph(RejectPath);
            var s = g.System("Prueba", 16, VfxSpace.Local);
            var e1 = Assert.Catch(() => s.Update("NoExiste"));
            StringAssert.Contains("NoExiste", e1.Message);
            var e2 = Assert.Catch(() => s.Update("Gravity", ("Fuerza", Vector3.zero)));
            StringAssert.Contains("Force", e2.Message, "el error lista los slots válidos");
        }
    }
}
