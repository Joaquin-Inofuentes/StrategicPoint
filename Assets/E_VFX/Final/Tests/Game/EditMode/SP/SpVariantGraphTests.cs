// VFXFinal · WP-25b · contrato v2-SP
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.Effects.SP;
using DaVinci.VFXFinal.GraphAuthoring;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.SP
{
    /// <summary>
    /// Variantes SP con Unity: leen los <c>.shadergraph</c> generados (<c>GenerateOnly -vfxOnly SH-OP-01,SH-OP-03,SH-TR-01</c>)
    /// y el shader importado. Si el grafo no está generado, el test se ignora (el runner en sombra los excluye con
    /// <c>--exclude Unity</c>). Comprueban: validador (Q5) sin faltas, grupos y notas, nombres, propiedades del contrato,
    /// "Allow Material Override" y que el material resultante pasa la prueba de WP-25 y acepta la copia transparente del juego.
    /// </summary>
    [TestFixture]
    [Category("WP25b")]
    [Category("Unity")]
    public sealed class SpVariantGraphTests
    {
        private static void RequireGraph(SpVariantContract.Variant v)
        {
            if (!File.Exists(v.AssetPath))
            {
                Assert.Ignore("Falta " + v.AssetPath + " (correr GenerateOnly -vfxOnly " + v.Code + ").");
            }
        }

        private static Shader RequireShader(SpVariantContract.Variant v)
        {
            RequireGraph(v);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(v.AssetPath);
            Assert.That(shader, Is.Not.Null, "no se importó el shader de " + v.AssetPath);
            return shader;
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Graph_HasNoErrors_GroupsAndNotes(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            RequireGraph(v);
            SgReport r = Sg.Inspect(v.AssetPath);
            Assert.That(r.Errors, Is.EqualTo(0), string.Join(" | ", r.ErrorMessages));
            Assert.That(r.Groups, Is.GreaterThanOrEqualTo(5));
            Assert.That(r.StickyNotes, Is.GreaterThanOrEqualTo(r.Groups), "una nota por grupo");
            Assert.That(r.GroupTitles[0], Is.EqualTo("1 · Superficie del juego"));
            Assert.That(r.NonCursadaNodesWithoutNote, Is.Empty);
            Assert.That(r.NamingViolations, Is.Empty);
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Graph_IsLitOpaque_WithMaterialOverride(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            RequireGraph(v);
            SgReport r = Sg.Inspect(v.AssetPath);
            StringAssert.Contains("Lit", r.Target);
            StringAssert.Contains("Opaco", r.Target);
            StringAssert.Contains("OverrideMaterial", r.Target, "sin Allow Material Override no hay _Surface (PED-W25b-01)");
            StringAssert.DoesNotContain("AlphaClip", r.Target, "sin recorte por defecto: el alfa es del juego");
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Graph_DeclaresEveryContractProperty(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            RequireGraph(v);
            SgReport r = Sg.Inspect(v.AssetPath);
            Assert.That(r.PropertyReferences, Is.SupersetOf(v.RequiredExposed().ToArray()));
            Assert.That(r.GlobalReferences, Is.SupersetOf(v.Globals));
            Assert.That(r.PropertyReferences, Does.Not.Contain("_ColorBase"));
        }

        [Test]
        public void TreeVariant_KeepsWindAndHasNoProceduralLeaf()
        {
            SpVariantContract.Variant v = SpVariantContract.Find("SH-TR-01");
            RequireGraph(v);
            SgReport r = Sg.Inspect(v.AssetPath);
            Assert.That(r.VertexPositionConnected, Is.True);
            Assert.That(r.SubGraphPaths.Any(p => p.Contains("SGS_VientoDesplazamiento")), Is.True);
            Assert.That(r.NodeTypes, Does.Not.Contain("VertexColorNode"), "las mallas del juego no traen color de vértice");
            Assert.That(r.NodeTypes, Does.Not.Contain("GradientNoiseNode"), "sin recorte procedural");
            Assert.That(r.PropertyReferences, Does.Not.Contain("_FormaHoja"));
        }

        [Test]
        public void DegradationVariant_CarriesHeatForShEl02()
        {
            SpVariantContract.Variant v = SpVariantContract.Find("SH-OP-01");
            RequireGraph(v);
            SgReport r = Sg.Inspect(v.AssetPath);
            Assert.That(r.PropertyReferences, Does.Contain("_Calor"));
            Assert.That(r.SubGraphPaths.Any(p => p.Contains("SGS_RampaCalor")), Is.True);
            Assert.That(r.VertexPositionConnected, Is.True, "abolladura por impacto, como Fase 1");
        }

        /// <summary>El gate Q5 del pipeline (GraphValidator con el inspector real) no le encuentra faltas.</summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Validator_PassesTheGraph(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            RequireGraph(v);
            GraphMetrics m = new DslGraphInspector().Inspect(v.AssetPath);
            Assert.That(m.ok, Is.True, string.Join("; ", m.faults));
            Assert.That(m.fileNameOk, Is.True);
            Assert.That(m.compileErrors, Is.EqualTo(0), string.Join(" | ", m.compileMessages));
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Shader_HasTheNameAndPropertiesW25Expects(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            Shader shader = RequireShader(v);
            Assert.That(shader.name, Is.EqualTo(v.ShaderName));
            foreach (string p in v.RequiredExposed().Concat(SpVariantContract.MaterialOverrideProperties))
            {
                Assert.That(shader.FindPropertyIndex(p), Is.GreaterThanOrEqualTo(0), v.GraphName + " sin " + p);
            }

            int baseMap = shader.FindPropertyIndex(SpVariantContract.BaseMap);
            Assert.That(shader.GetPropertyFlags(baseMap) & ShaderPropertyFlags.NoScaleOffset, Is.EqualTo(ShaderPropertyFlags.None),
                "_BaseMap con escala y desplazamiento (la fábrica de WP-25 los copia)");
            Assert.That(shader.GetPropertyFlags(baseMap) & ShaderPropertyFlags.MainTexture, Is.EqualTo(ShaderPropertyFlags.MainTexture));
            int bump = shader.FindPropertyIndex(SpVariantContract.BumpMap);
            Assert.That(shader.GetPropertyTextureDefaultName(bump), Is.EqualTo("bump"), "sin textura, normal plana");
            Assert.That(shader.GetPropertyType(shader.FindPropertyIndex(SpVariantContract.BaseColor)), Is.EqualTo(ShaderPropertyType.Color));
        }

        /// <summary>
        /// Lo que hacen <c>SpSwapMaterialFactory</c> (crear y copiar) y <c>SpPrefabMaterialSwapper</c> (aceptar por
        /// <c>OcclusionSwapPolicy.CanFadeUnderOcclusion</c>), y después lo que hace <c>TransparenciaDeOclusores.CopiaTransparente</c>.
        /// </summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Material_PassesW25Check_AndTakesTheGameTransparentCopy(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            Shader shader = RequireShader(v);
            var ours = new Material(shader) { name = "VFXF_Prueba_" + v.Code };
            Material copy = null;
            try
            {
                ours.SetColor(SpVariantContract.BaseColor, new Color(0.5f, 0.4f, 0.3f, 1f));
                ours.SetFloat("_Surface", 0f);
                Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(ours.HasProperty), Is.True);
                foreach (string p in v.ViewProperties)
                {
                    Assert.That(ours.HasProperty(p), Is.True, "la vista escribe " + p);
                }

                // TransparenciaDeOclusores.CopiaTransparente (S01 N-6; TransparenciaDeOclusores.cs:175-191 y :218).
                copy = new Material(ours) { name = ours.name + OcclusionSwapPolicy.OcclusionCopySuffix };
                copy.SetFloat("_Surface", 1f);
                copy.SetFloat("_Blend", 0f);
                copy.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
                copy.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
                copy.SetFloat("_ZWrite", 0f);
                copy.SetOverrideTag("RenderType", "Transparent");
                copy.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                copy.DisableKeyword("_ALPHATEST_ON");
                copy.renderQueue = (int)RenderQueue.Transparent;
                Color c = copy.GetColor(SpVariantContract.BaseColor);
                c.a = 0.3f;
                copy.SetColor(SpVariantContract.BaseColor, c);

                Assert.That(shader.keywordSpace.FindKeyword("_SURFACE_TYPE_TRANSPARENT").isValid, Is.True,
                    "el shader tiene que poder pasar a transparente sin cambiar de shader");
                Assert.That(copy.IsKeywordEnabled("_SURFACE_TYPE_TRANSPARENT"), Is.True);
                Assert.That(copy.GetColor(SpVariantContract.BaseColor).a, Is.EqualTo(0.3f).Within(1e-4f));
                Assert.That(OcclusionSwapPolicy.IsOcclusionCopy(copy.name), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(ours);
                if (copy != null)
                {
                    Object.DestroyImmediate(copy);
                }
            }
        }

        /// <summary>
        /// Después de "Armar perfiles de nivel" (WP-25): los materiales <c>VFXF_&lt;original&gt;_&lt;código&gt;.mat</c> usan la
        /// variante (pares &gt; 0 por código; aceptación de PED-W25-01). Ignorado si la herramienta todavía no corrió.
        /// </summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void W25Tool_MaterialsUseTheVariant(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            const string folder = "Assets/E_VFX/Final/Data/Game/Bridge/Materials";
            if (!AssetDatabase.IsValidFolder(folder))
            {
                Assert.Ignore("Falta " + folder + " (correr VFXFinal/Juego/Armar perfiles de nivel después de generar los grafos).");
            }

            Shader shader = RequireShader(v);
            int ofCode = 0;
            int withVariant = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!Path.GetFileNameWithoutExtension(path).EndsWith("_" + v.Code, System.StringComparison.Ordinal))
                {
                    continue;
                }

                ofCode++;
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material != null && material.shader == shader)
                {
                    withVariant++;
                }
            }

            Assert.That(ofCode, Is.GreaterThan(0), "la herramienta no armó materiales para " + v.Code);
            Assert.That(withVariant, Is.EqualTo(ofCode), "algún material de " + v.Code + " quedó con el grafo de Fase 1");
        }
    }
}
