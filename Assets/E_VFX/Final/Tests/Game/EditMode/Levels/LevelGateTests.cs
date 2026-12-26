// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>La capa de tramo: convivencia, tramo con gracia, escena y Mobile (anexo B SP, 3; anexo E SP, 3.1).</summary>
    [Category("WP25")]
    public sealed class LevelGateTests
    {
        private const float Long = 60f;

        [TestCase("EX-05")]
        [TestCase("EX-04")]
        [TestCase("EC-01")]
        [TestCase("SH-OP-02")]
        [TestCase("SH-OP-04")]
        [TestCase("SH-TR-02")]
        [TestCase("SH-EL-03")]
        public void FormerlyOff_IsOnInTheForest(string code)
        {
            Assert.That(LevelGate.Factor(code, SceneKind.Operacion, SegmentMask.Bosque, Long, false), Is.GreaterThan(0f));
        }

        [Test]
        public void Complementa_UsesItsFactor()
        {
            Assert.That(LevelGate.Factor("PP-03", SceneKind.Operacion, SegmentMask.Ciudad, Long, false), Is.EqualTo(0.8f).Within(1e-6f));
            Assert.That(LevelGate.Factor("PS-04", SceneKind.Operacion, SegmentMask.Bosque, Long, false), Is.EqualTo(1f).Within(1e-6f));
            Assert.That(LevelGate.Factor("EX-03", SceneKind.Operacion, SegmentMask.Ruta, Long, false), Is.EqualTo(1f));
        }

        [Test]
        public void OutsideItsSegment_IsZero_AfterTheGrace_AndPassesInsideIt()
        {
            Assert.That(LevelGate.Factor("SH-TR-01", SceneKind.Operacion, SegmentMask.Ruta, 1f, false), Is.EqualTo(1f), "gracia");
            Assert.That(LevelGate.Factor("SH-TR-01", SceneKind.Operacion, SegmentMask.Ruta, LevelGate.SegmentGraceSeconds, false),
                Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("SH-TR-01", SceneKind.Operacion, SegmentMask.Bosque, Long, false), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor("PP-02", SceneKind.Operacion, SegmentMask.Ruta, Long, false), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("EX-06", SceneKind.Operacion, SegmentMask.Ruta, 0.5f, false), Is.EqualTo(1f),
                "el fundido de salida de la lluvia llega a la vista");
        }

        [Test]
        public void UnknownSegment_DoesNotFilter_AndNaNCountsAsPastTheGrace()
        {
            Assert.That(LevelGate.Factor("SH-TR-01", SceneKind.Operacion, SegmentMask.None, Long, false), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor("SH-TR-01", SceneKind.Operacion, SegmentMask.Ruta, float.NaN, false), Is.EqualTo(0f));
        }

        [Test]
        public void Mobile_TurnsOffDepthReaders_AndReducesParticles()
        {
            Assert.That(LevelGate.Factor("PP-02", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("SH-EL-04", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("SH-TR-04", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("PS-01", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(0.6f).Within(1e-6f));
            Assert.That(LevelGate.Factor("PS-04", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(0.6f).Within(1e-6f));
            Assert.That(LevelGate.Factor("SH-EL-01", SceneKind.Operacion, SegmentMask.Bosque, Long, true), Is.EqualTo(1f));
        }

        [Test]
        public void Tutorial_HasNoObjectiveMissionOrVictoryBanners()
        {
            Assert.That(LevelGate.Factor("EX-03", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor("LG-01", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor("LG-04", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor("LG-06", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("LG-10", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("SH-OP-01", SceneKind.Tutorial, SegmentMask.None, Long, false), Is.EqualTo(0f));
        }

        [Test]
        public void Menus_GetNothing_AndForeignCodesPassThrough()
        {
            Assert.That(LevelGate.Factor("EX-03", SceneKind.None, SegmentMask.None, Long, false), Is.EqualTo(0f));
            Assert.That(LevelGate.Factor("CU-01", SceneKind.Operacion, SegmentMask.Ruta, Long, true), Is.EqualTo(1f));
            Assert.That(LevelGate.Factor((string)null, SceneKind.Operacion, SegmentMask.Ruta, Long, false), Is.EqualTo(1f));
        }
    }
}
