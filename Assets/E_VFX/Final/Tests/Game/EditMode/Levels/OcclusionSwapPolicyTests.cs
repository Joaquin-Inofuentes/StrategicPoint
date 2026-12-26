// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>Convivencia con TransparenciaDeOclusores (S01, N-6): nunca escribir con las copias del juego puestas.</summary>
    [Category("WP25")]
    public sealed class OcclusionSwapPolicyTests
    {
        private static RendererMaterialState State(bool copies, bool ours, bool originals)
        {
            return new RendererMaterialState(copies, ours, originals);
        }

        [Test]
        public void WhileTheGameHoldsTheRenderer_Waits()
        {
            Assert.That(OcclusionSwapPolicy.Decide(State(true, false, false), true), Is.EqualTo(OcclusionSwapAction.Defer));
            Assert.That(OcclusionSwapPolicy.Decide(State(true, false, false), false), Is.EqualTo(OcclusionSwapAction.Defer));
        }

        [Test]
        public void WantingTheEffect_AppliesOnlyOverTheOriginals()
        {
            Assert.That(OcclusionSwapPolicy.Decide(State(false, false, true), true), Is.EqualTo(OcclusionSwapAction.Apply));
            Assert.That(OcclusionSwapPolicy.Decide(State(false, true, false), true), Is.EqualTo(OcclusionSwapAction.None));
            Assert.That(OcclusionSwapPolicy.Decide(State(false, false, false), true), Is.EqualTo(OcclusionSwapAction.None),
                "otro sistema cambió el material: no se pelea");
        }

        [Test]
        public void NotWantingIt_RestoresOurs_IncludingWhenTheGameGaveThemBack()
        {
            Assert.That(OcclusionSwapPolicy.Decide(State(false, true, false), false), Is.EqualTo(OcclusionSwapAction.Restore));
            Assert.That(OcclusionSwapPolicy.Decide(State(false, false, true), false), Is.EqualTo(OcclusionSwapAction.None));
        }

        [Test]
        public void FullCycle_GameFadesAfterOurSwap_ThenGivesOursBack()
        {
            // 1) ponemos lo nuestro; 2) el juego lo guarda y muestra copias: esperar; 3) devuelve lo nuestro: nada que hacer;
            // 4) se apaga el efecto: restaurar.
            Assert.That(OcclusionSwapPolicy.Decide(State(false, false, true), true), Is.EqualTo(OcclusionSwapAction.Apply));
            Assert.That(OcclusionSwapPolicy.Decide(State(true, false, false), true), Is.EqualTo(OcclusionSwapAction.Defer));
            Assert.That(OcclusionSwapPolicy.Decide(State(false, true, false), true), Is.EqualTo(OcclusionSwapAction.None));
            Assert.That(OcclusionSwapPolicy.Decide(State(false, true, false), false), Is.EqualTo(OcclusionSwapAction.Restore));
        }

        [TestCase("MAT_Trimsheet (transparente)", true)]
        [TestCase("VFXF_MAT_Trimsheet_SH-OP-01 (transparente)", true)]
        [TestCase("MAT_Trimsheet", false)]
        [TestCase("MAT_Trimsheet (transparente) x", false)]
        [TestCase(null, false)]
        public void OcclusionCopies_AreRecognizedByTheGameSuffix(string name, bool expected)
        {
            Assert.That(OcclusionSwapPolicy.IsOcclusionCopy(name), Is.EqualTo(expected));
        }

        [Test]
        public void OnlyFadeableMaterials_AreUsable()
        {
            var fase1 = new HashSet<string> { "_ColorBase", "_Integridad", "_Quemado" };
            var variant = new HashSet<string> { "_Surface", "_BaseColor", "_BaseMap", "_Integridad" };
            var oldLit = new HashSet<string> { "_Surface", "_Color" };
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(fase1.Contains), Is.False, "grafos de Fase 1");
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(variant.Contains), Is.True, "variante SP");
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(oldLit.Contains), Is.True);
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(null), Is.False);
        }
    }
}
