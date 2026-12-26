// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>Qué se instala en cada escena (anexo B SP, 7) y con qué nombres de asset.</summary>
    [Category("WP25")]
    public sealed class ScenePlanTests
    {
        [TestCase("SC_Operacion", SceneKind.Operacion)]
        [TestCase("SC_Gameplay", SceneKind.Gameplay)]
        [TestCase("SC_Tutorial", SceneKind.Tutorial)]
        [TestCase("SC_MainMenu", SceneKind.None)]
        [TestCase("SC_Loading", SceneKind.None)]
        [TestCase("SC_TestLevel", SceneKind.None)]
        [TestCase("SC_Operacion_Cuarteles", SceneKind.None)]
        public void KindOf_MapsTheMainScenes(string scene, SceneKind expected)
        {
            Assert.That(ScenePlan.KindOf(scene), Is.EqualTo(expected));
        }

        [Test]
        public void Operacion_InstallsEverythingThatIsOnInGame()
        {
            List<string> codes = ScenePlan.CodesFor(SceneKind.Operacion);
            Assert.That(codes.Count, Is.EqualTo(39), "todos los efectos");
            Assert.That(codes, Does.Contain("EX-05").And.Contain("EC-01").And.Contain("EX-04"));
            Assert.That(codes, Does.Contain("PP-03").And.Contain("LG-10").And.Contain("SH-EL-01"));
        }

        [Test]
        public void Gameplay_IsTheGenericLayer_WithoutForestOnlyEffects()
        {
            List<string> codes = ScenePlan.CodesFor(SceneKind.Gameplay);
            Assert.That(codes, Does.Not.Contain("SH-TR-01").And.Not.Contain("EX-02"));
            Assert.That(codes, Does.Contain("EX-03").And.Contain("LG-06").And.Contain("PS-04"));
        }

        [Test]
        public void Tutorial_IsImpactsExplosionsOutline_AndTheLogrosOfItsSeeds()
        {
            Assert.That(ScenePlan.CodesFor(SceneKind.Tutorial), Is.EqualTo(new[]
            {
                "SH-EL-01", "PP-01", "PS-01", "PS-04", "EX-03", "LG-01", "LG-02", "LG-03", "LG-04", "LG-05", "LG-07",
            }));
            Assert.That(ScenePlan.CodesFor(SceneKind.None), Is.Empty);
        }

        [Test]
        public void Slugs_MatchTheRoster_AndGiveAssetNames()
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                Assert.That(ScenePlan.TrySlug(entry.Code, out string slug), Is.True, entry.Code);
                Assert.That(slug, Is.EqualTo(entry.Slug), entry.Code);
                Assert.That(ScenePlan.InstallerAssetName(entry.Code), Is.EqualTo(slug + "Installer"));
                Assert.That(ScenePlan.ViewPrefabNames(entry.Code), Is.EqualTo(new[] { "VFXF_" + slug + "View", slug + "View" }));
            }
        }

        [Test]
        public void Targeted_AreTheThreeMaterialEffects_AndTheEmbersThatRideOnThem()
        {
            Assert.That(ScenePlan.IsTargeted("SH-OP-01"), Is.True);
            Assert.That(ScenePlan.IsTargeted("SH-OP-03"), Is.True);
            Assert.That(ScenePlan.IsTargeted("SH-TR-01"), Is.True);
            Assert.That(ScenePlan.IsTargeted("SH-EL-02"), Is.True);
            foreach (string code in new[] { "SH-OP-02", "SH-OP-04", "SH-TR-02", "SH-EL-03" })
            {
                Assert.That(ScenePlan.IsTargeted(code), Is.True, code);
            }
            Assert.That(ScenePlan.IsTargeted("SH-EL-01"), Is.False, "el outline se enlaza por actor, no por sector");
            Assert.That(ScenePlan.IsTargeted(null), Is.False);
            Assert.That(ScenePlan.CompanionOf("SH-OP-01"), Is.EqualTo("SH-EL-02"));
            Assert.That(ScenePlan.CompanionOf("SH-OP-03"), Is.Null, "SH-OP-03 ya escribe _Calor en el barril");
            Assert.That(ScenePlan.CompanionOf("SH-TR-01"), Is.Null, "el follaje no hace brasas");
            Assert.That(ScenePlan.CompanionOf("SH-EL-02"), Is.Null);
        }
    }
}
