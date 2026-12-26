// VFXFinal · WP-29 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>Percentiles del tiempo de cuadro (rango más cercano), filtrado de basura de medición y cero asignación.</summary>
    [Category("WP29")]
    public sealed class FrameStatsCalculatorTests
    {
        [Test]
        public void Compute_OneToHundred_GivesNearestRankPercentiles()
        {
            var samples = new float[100];
            for (int i = 0; i < 100; i++)
            {
                samples[99 - i] = i + 1;   // desordenado a propósito
            }

            FrameStats s = FrameStatsCalculator.Compute(samples, 100, new float[100]);

            Assert.That(s.Count, Is.EqualTo(100));
            Assert.That(s.MeanMs, Is.EqualTo(50.5f).Within(1e-4f));
            Assert.That(s.P50Ms, Is.EqualTo(50f));
            Assert.That(s.P95Ms, Is.EqualTo(95f));
            Assert.That(s.P99Ms, Is.EqualTo(99f));
            Assert.That(s.MaxMs, Is.EqualTo(100f));
        }

        [Test]
        public void Compute_IgnoresNonFiniteAndNonPositive_AndDoesNotTouchInput()
        {
            var samples = new[] { 10f, float.NaN, -3f, 0f, float.PositiveInfinity, 20f, 30f };
            var copy = (float[])samples.Clone();

            FrameStats s = FrameStatsCalculator.Compute(samples, samples.Length, new float[samples.Length]);

            Assert.That(s.Count, Is.EqualTo(3));
            Assert.That(s.MeanMs, Is.EqualTo(20f).Within(1e-4f));
            Assert.That(s.MaxMs, Is.EqualTo(30f));
            Assert.That(samples, Is.EqualTo(copy));
        }

        [Test]
        public void Compute_EmptyOrNull_GivesNoData()
        {
            Assert.That(FrameStatsCalculator.Compute(null, 5, new float[5]).HasData, Is.False);
            Assert.That(FrameStatsCalculator.Compute(new float[5], 0, new float[5]).HasData, Is.False);
            Assert.That(FrameStatsCalculator.Compute(new[] { float.NaN }, 1, new float[1]).HasData, Is.False);
        }

        [Test]
        public void Compute_SingleSpike_MovesP99ButNotP95()
        {
            var samples = new float[1000];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = 10f;
            }

            samples[500] = 80f;
            FrameStats s = FrameStatsCalculator.Compute(samples, samples.Length, new float[samples.Length]);

            Assert.That(s.P95Ms, Is.EqualTo(10f));
            Assert.That(s.P99Ms, Is.EqualTo(10f), "un solo pico en 1000 cuadros no llega al p99 por rango más cercano");
            Assert.That(s.MaxMs, Is.EqualTo(80f));
        }

        [Test]
        public void Compute_DoesNotAllocate()
        {
            var samples = new float[4096];
            var scratch = new float[4096];
            var rnd = new Random(29);
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = 5f + (float)rnd.NextDouble() * 20f;
            }

            FrameStatsCalculator.Compute(samples, samples.Length, scratch);   // calentar (JIT)
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int k = 0; k < 20; k++)
            {
                FrameStatsCalculator.Compute(samples, samples.Length, scratch);
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.EqualTo(0), "Compute asignó " + allocated + " bytes");
        }
    }
}
