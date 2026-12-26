// VFXFinal · WP-25b · contrato v2-SP
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Editor;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.Effects;
using DaVinci.VFXFinal.Editor.Effects.SP;
using DaVinci.VFXFinal.GraphAuthoring;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.SP
{
    /// <summary>
    /// Variantes SP de los grafos (PED-W25-01) sin Unity: nombres que busca WP-25, rutas, códigos de los builders y
    /// propiedades que escriben las vistas, contra la tabla <see cref="SpVariantContract"/> y contra lo literal del pedido.
    /// </summary>
    [Category("WP25b")]
    public sealed class SpVariantContractTests
    {
        [Test]
        public void ThereAreExactlyTheThreeRequestedVariants()
        {
            Assert.That(SpVariantContract.All.Select(v => v.Code), Is.EqualTo(new[] { "SH-OP-01", "SH-OP-03", "SH-TR-01" }));
            Assert.That(SpVariantContract.All.Select(v => v.GraphName), Is.EqualTo(new[]
            {
                "SH-OP-01_Degradacion_SP", "SH-OP-03_Carbonizacion_SP", "SH-TR-01_VegetacionViento_SP",
            }));
        }

        /// <summary>WP-25 arma el nombre con <c>ScenePlan.TrySlug</c> + "_SP" (<c>SpSwapMaterialFactory.VariantGraphName</c>).</summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void GraphName_IsTheOneW25LooksUp(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            Assert.That(ScenePlan.TrySlug(v.Code, out string slug), Is.True, v.Code + " no está en ScenePlan");
            int cut = slug.IndexOf('_');
            string fase1 = cut >= 0 ? v.Code + slug.Substring(cut) : v.Code;
            Assert.That(v.Fase1GraphName, Is.EqualTo(fase1));
            Assert.That(v.GraphName, Is.EqualTo(fase1 + SpVariantContract.VariantSuffix));
            Assert.That(Path.GetFileNameWithoutExtension(v.RelativePath), Is.EqualTo(v.GraphName));
        }

        [Test]
        public void Fase1GraphNames_MatchTheFase1Builders_WhichStayUntouched()
        {
            Assert.That(ShOp01_DegradacionGraphs.GraphPath, Is.EqualTo("Shaders/SH-OP-01_Degradacion.shadergraph"));
            Assert.That(ShOp03_CarbonizacionGraphs.GraphPath, Is.EqualTo("Shaders/SH-OP-03_Carbonizacion.shadergraph"));
            Assert.That(ShTr01_VegetacionVientoGraphs.GraphPath, Is.EqualTo("Shaders/SH-TR-01_VegetacionViento.shadergraph"));
            Assert.That(SpVariantContract.Find("SH-OP-01").Fase1GraphName, Is.EqualTo(Path.GetFileNameWithoutExtension(ShOp01_DegradacionGraphs.GraphPath)));
            Assert.That(SpVariantContract.Find("SH-OP-03").Fase1GraphName, Is.EqualTo(Path.GetFileNameWithoutExtension(ShOp03_CarbonizacionGraphs.GraphPath)));
            Assert.That(SpVariantContract.Find("SH-TR-01").Fase1GraphName, Is.EqualTo(Path.GetFileNameWithoutExtension(ShTr01_VegetacionVientoGraphs.GraphPath)));
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void Path_IsUnderShaders_AndFollowsTheFileNameConvention(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            StringAssert.StartsWith("Shaders/", v.RelativePath, "WP-25 busca bajo Assets/E_VFX/Final/Shaders (con subcarpetas)");
            StringAssert.EndsWith(".shadergraph", v.RelativePath);
            Assert.That(GraphValidator.FileNameOk(v.AssetPath, GraphValidator.KindShaderGraph), Is.True, v.AssetPath);
            Assert.That(v.ShaderName, Is.EqualTo("VFXFinal/" + v.GraphName));
        }

        [Test]
        public void Builders_PointAtTheContract_AndKeepTheirEffectCode()
        {
            var builders = new IEffectGraphBuilder[]
            {
                new ShOp01_DegradacionSpGraphs(), new ShOp03_CarbonizacionSpGraphs(), new ShTr01_VegetacionVientoSpGraphs(),
            };
            Assert.That(builders.Select(b => b.EffectCode), Is.EqualTo(new[] { "SH-OP-01", "SH-OP-03", "SH-TR-01" }));
            Assert.That(ShOp01_DegradacionSpGraphs.GraphPath, Is.EqualTo(SpVariantContract.ShOp01Path));
            Assert.That(ShOp03_CarbonizacionSpGraphs.GraphPath, Is.EqualTo(SpVariantContract.ShOp03Path));
            Assert.That(ShTr01_VegetacionVientoSpGraphs.GraphPath, Is.EqualTo(SpVariantContract.ShTr01Path));
        }

        /// <summary>Lo literal de PED-W25-01 (tabla "Propiedades que tiene que conservar").</summary>
        [Test]
        public void ViewProperties_AreExactlyThoseOfPedW2501()
        {
            Assert.That(SpVariantContract.Find("SH-OP-01").ViewProperties, Is.EquivalentTo(new[]
            {
                "_Integridad", "_Quemado", "_Impacto0", "_Impacto1", "_Impacto2", "_Impacto3", "_Calor",
            }));
            Assert.That(SpVariantContract.Find("SH-OP-03").ViewProperties, Is.EquivalentTo(new[] { "_Calor", "_OrigenQuemado", "_Quemado" }));
            Assert.That(SpVariantContract.Find("SH-TR-01").ViewProperties, Is.EquivalentTo(new[]
            {
                "_AmplitudOnda", "_AnchoOnda", "_DecaimientoOnda", "_VelocidadOnda", "_Quemado",
            }));
            Assert.That(SpVariantContract.Find("SH-TR-01").Globals, Is.EquivalentTo(new[]
            {
                "_VFX_VientoDireccion", "_VFX_VientoFuerza", "_VFX_VientoRafaga", "_VFX_Empujador", "_VFX_ImpulsoOrigen", "_VFX_ImpulsoTiempo",
            }));
        }

        /// <summary>Lo que copia <c>SpSwapMaterialFactory.CopySurface</c> tiene que existir en las tres.</summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void GameSurface_HasWhatTheW25FactoryCopies(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            Assert.That(v.RequiredExposed().ToArray(), Is.SupersetOf(new[] { "_BaseMap", "_BaseColor", "_BumpMap", "_Smoothness", "_Metallic" }));
            Assert.That(v.RequiredExposed().ToArray(), Does.Not.Contain("_ColorBase"),
                "con _ColorBase la fábrica escribe el color ahí y el juego no lo encuentra para fundir");
        }

        [Test]
        public void ShEl02_UsesTheShOp01Variant_WithCalor()
        {
            SpVariantContract.Variant v = SpVariantContract.ForCompanion("SH-EL-02");
            Assert.That(v, Is.Not.Null);
            Assert.That(v.Code, Is.EqualTo("SH-OP-01"));
            Assert.That(v.ViewProperties, Does.Contain("_Calor"));
            Assert.That(ScenePlan.CompanionOf("SH-OP-01"), Is.EqualTo("SH-EL-02"), "W25 pone SH-EL-02 sobre los objetivos de SH-OP-01");
        }

        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void AllReferences_FollowTheNamingConvention(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            foreach (string reference in v.RequiredExposed())
            {
                Assert.That(PropertyNaming.CheckReference(reference), Is.Null, reference);
                Assert.That(SgNaming.CheckExposedReference(reference), Is.Null, reference);
            }

            foreach (string global in v.Globals)
            {
                Assert.That(PropertyNaming.CheckReference(global), Is.Null, global);
                Assert.That(SgNaming.CheckGlobalReference(global), Is.Null, global);
            }
        }

        /// <summary>
        /// Con "Allow Material Override" (que agrega <c>_Surface</c>) el material pasa la prueba de WP-25; sin ella no: por
        /// eso los builders la encienden (PED-W25b-01 agrega la opción al DSL).
        /// </summary>
        [TestCase("SH-OP-01")]
        [TestCase("SH-OP-03")]
        [TestCase("SH-TR-01")]
        public void WithMaterialOverride_TheGameCanFadeIt(string code)
        {
            SpVariantContract.Variant v = SpVariantContract.Find(code);
            var with = new HashSet<string>(v.RequiredExposed().Concat(SpVariantContract.MaterialOverrideProperties));
            var without = new HashSet<string>(v.RequiredExposed());
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(with.Contains), Is.True);
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(without.Contains), Is.False);
        }
    }
}
