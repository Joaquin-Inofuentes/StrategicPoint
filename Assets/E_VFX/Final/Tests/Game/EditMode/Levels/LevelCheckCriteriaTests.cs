// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Levels
{
    /// <summary>Criterios N0..N7 que WP-18 suma a los checks de misión (Bug851a..Bug856a).</summary>
    [Category("WP25")]
    public sealed class LevelCheckCriteriaTests
    {
        private static LevelCheckMeasures Healthy(SegmentMask segment, float foliage, float weather, float seconds = 10f)
        {
            return new LevelCheckMeasures(true, segment, seconds, 9, 7, 3, 12, 40, 18, 1100, 2, 0, 1100, foliage, weather);
        }

        private static List<LevelCheckResult> Evaluate(in LevelCheckMeasures m, SegmentMask tramo)
        {
            var results = new List<LevelCheckResult>();
            LevelCheckCriteria.Evaluate(in m, tramo, results);
            return results;
        }

        private static LevelCheckResult Find(List<LevelCheckResult> results, string id)
        {
            foreach (LevelCheckResult result in results)
            {
                if (result.Id == id)
                {
                    return result;
                }
            }

            Assert.Fail("falta " + id);
            return default;
        }

        private static int Failures(List<LevelCheckResult> results)
        {
            int count = 0;
            foreach (LevelCheckResult result in results)
            {
                count += result.Fails ? 1 : 0;
            }

            return count;
        }

        [Test]
        public void NotBuilt_FailsWithN0Only()
        {
            List<LevelCheckResult> results = Evaluate(default, SegmentMask.Bosque);
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Id, Is.EqualTo("N0"));
            Assert.That(results[0].Fails, Is.True);
            StringAssert.Contains("PED-W25-03", results[0].Detail);
        }

        [Test]
        public void HealthyBosque_Ruta_Ciudad_HaveNoFailures()
        {
            Assert.That(Failures(Evaluate(Healthy(SegmentMask.Bosque, 1f, 0.35f), SegmentMask.Bosque)), Is.EqualTo(0));
            Assert.That(Failures(Evaluate(Healthy(SegmentMask.Ruta, 0f, 0f), SegmentMask.Ruta)), Is.EqualTo(0));
            Assert.That(Failures(Evaluate(Healthy(SegmentMask.Ciudad, 0f, 0.45f), SegmentMask.Ciudad)), Is.EqualTo(0));
        }

        [Test]
        public void Ruta_WithRainOrFoliage_FailsN5()
        {
            Assert.That(Find(Evaluate(Healthy(SegmentMask.Ruta, 0f, 0.3f), SegmentMask.Ruta), "N5").Fails, Is.True);
            Assert.That(Find(Evaluate(Healthy(SegmentMask.Ruta, 0.5f, 0f), SegmentMask.Ruta), "N5").Fails, Is.True);
            Assert.That(Find(Evaluate(Healthy(SegmentMask.Ciudad, 0.5f, 0.45f), SegmentMask.Ciudad), "N5").Fails, Is.True);
        }

        [Test]
        public void InsideTheGrace_N5IsOnlyInformative()
        {
            LevelCheckResult n5 = Find(Evaluate(Healthy(SegmentMask.Ruta, 1f, 1f, 1f), SegmentMask.Ruta), "N5");
            Assert.That(n5.Informative, Is.True);
            Assert.That(n5.Fails, Is.False);
        }

        [Test]
        public void WrongSegment_FailsN1_AndSkipsN5()
        {
            List<LevelCheckResult> results = Evaluate(Healthy(SegmentMask.Bosque, 1f, 0.35f), SegmentMask.Ruta);
            Assert.That(Find(results, "N1").Fails, Is.True);
            Assert.That(results.Exists(r => r.Id == "N5"), Is.False);
        }

        [Test]
        public void NoOutline_FailsN2_AndPropsAreInformativeInRuta()
        {
            var m = new LevelCheckMeasures(true, SegmentMask.Ruta, 10f, 4, 0, 0, 0, 0, 5, 0, 0, 0, 0, 0f, 0f);
            List<LevelCheckResult> results = Evaluate(in m, SegmentMask.Ruta);
            Assert.That(Find(results, "N2").Fails, Is.True);
            Assert.That(Find(results, "N3").Informative, Is.True);
            Assert.That(Find(results, "N6").Informative, Is.True, "sin variante SP no se cambia nada: se informa");
            Assert.That(Find(results, "N7").Informative, Is.True);
        }

        [Test]
        public void Bosque_WithoutRegisteredProps_FailsN3()
        {
            var m = new LevelCheckMeasures(true, SegmentMask.Bosque, 10f, 4, 4, 0, 0, 0, 5, 0, 0, 0, 0, 1f, 0.35f);
            Assert.That(Find(Evaluate(in m, SegmentMask.Bosque), "N3").Fails, Is.True);
        }
    }
}
