// VFXFinal · WP-10 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.EditMode
{
    /// <summary>Azar determinista por semilla (anexo B, 2.2): reproducible, en rango y sin sesgo grosero.</summary>
    [Category("Core")]
    public sealed class RandomTests
    {
        [TestCase(12345)]
        [TestCase(0)]
        [TestCase(-7)]
        [TestCase(int.MaxValue)]
        public void SameSeed_ProducesSameSequence(int seed)
        {
            var a = new XorShiftRandom(seed);
            var b = new XorShiftRandom(seed);

            for (int i = 0; i < 1000; i++)
            {
                Assert.That(b.Value01(), Is.EqualTo(a.Value01()));
                Assert.That(b.Range(-50, 50), Is.EqualTo(a.Range(-50, 50)));
                Assert.That(b.Range(-2f, 3f), Is.EqualTo(a.Range(-2f, 3f)));
            }
        }

        [Test]
        public void KnownSeed_ProducesTheRecordedSequence()
        {
            // Fija el algoritmo: si alguien lo cambia, las capturas y los escenarios dejan de ser reproducibles.
            var random = new XorShiftRandom(12345);
            var values = new int[5];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = random.Range(0, 1000000);
            }

            Assert.That(values, Is.EqualTo(new[] { 271272, 389783, 650800, 9390, 839340 }));

            var floats = new XorShiftRandom(12345);
            Assert.That(floats.Value01(), Is.EqualTo(0.27127284f));
            Assert.That(floats.Value01(), Is.EqualTo(0.38978314f));
            Assert.That(floats.Value01(), Is.EqualTo(0.6508006f));
        }

        [Test]
        public void NeighbourSeeds_ProduceDifferentSequences()
        {
            var a = new XorShiftRandom(1);
            var b = new XorShiftRandom(2);
            int equal = 0;
            for (int i = 0; i < 64; i++)
            {
                if (a.Range(0, int.MaxValue) == b.Range(0, int.MaxValue))
                {
                    equal++;
                }
            }

            Assert.That(equal, Is.EqualTo(0));
        }

        [TestCase(42)]
        [TestCase(-1)]
        [TestCase(0)]
        public void Seed_ReturnsTheConstructorSeed(int seed)
        {
            Assert.That(new XorShiftRandom(seed).Seed, Is.EqualTo(seed));
        }

        [Test]
        public void ZeroSeed_IsNotDegenerate()
        {
            var random = new XorShiftRandom(0);
            var seen = new HashSet<int>();
            for (int i = 0; i < 100; i++)
            {
                seen.Add(random.Range(0, 1000000));
            }

            Assert.That(seen.Count, Is.GreaterThan(90));
        }

        [Test]
        public void Value01_StaysInHalfOpenUnitInterval()
        {
            var random = new XorShiftRandom(99);
            for (int i = 0; i < 100000; i++)
            {
                float value = random.Value01();
                Assert.That(value >= 0f && value < 1f, Is.True, "Value01 fuera de [0, 1): " + value);
            }
        }

        [TestCase(-5f, 5f)]
        [TestCase(5f, -5f)]
        [TestCase(0.1f, 0.3f)]
        [TestCase(1000f, 1000.5f)]
        public void RangeFloat_StaysWithinInclusiveBounds(float min, float max)
        {
            float low = min < max ? min : max;
            float high = min < max ? max : min;
            var random = new XorShiftRandom(7);
            for (int i = 0; i < 20000; i++)
            {
                float value = random.Range(min, max);
                Assert.That(value >= low && value <= high, Is.True, "fuera de rango: " + value);
            }
        }

        [Test]
        public void RangeFloat_EqualBounds_ReturnsThatValue()
        {
            Assert.That(new XorShiftRandom(3).Range(2.5f, 2.5f), Is.EqualTo(2.5f));
        }

        [Test]
        public void RangeInt_StaysWithinBounds_AndHitsEveryValue()
        {
            var random = new XorShiftRandom(11);
            var hits = new int[7];
            for (int i = 0; i < 7000; i++)
            {
                int value = random.Range(-3, 4);
                Assert.That(value, Is.InRange(-3, 3), "el máximo es exclusivo");
                hits[value + 3]++;
            }

            for (int i = 0; i < hits.Length; i++)
            {
                Assert.That(hits[i], Is.GreaterThan(0), "nunca salió " + (i - 3));
            }
        }

        [TestCase(5, 5)]
        [TestCase(5, 2)]
        public void RangeInt_EmptyOrInvertedRange_ReturnsMin(int min, int max)
        {
            Assert.That(new XorShiftRandom(1).Range(min, max), Is.EqualTo(min));
        }

        [Test]
        public void RangeInt_FullIntRange_DoesNotOverflow()
        {
            var random = new XorShiftRandom(5);
            bool sawNegative = false;
            bool sawPositive = false;
            for (int i = 0; i < 1000; i++)
            {
                int value = random.Range(int.MinValue, int.MaxValue);
                Assert.That(value, Is.LessThan(int.MaxValue));
                sawNegative |= value < 0;
                sawPositive |= value > 0;
            }

            Assert.That(sawNegative && sawPositive, Is.True);
        }

        [Test]
        public void Value01_IsRoughlyUniform()
        {
            var random = new XorShiftRandom(2024);
            var buckets = new int[10];
            const int Samples = 100000;
            for (int i = 0; i < Samples; i++)
            {
                buckets[(int)(random.Value01() * 10f)]++;
            }

            for (int i = 0; i < buckets.Length; i++)
            {
                Assert.That(buckets[i], Is.InRange(9500, 10500), "balde " + i);
            }
        }
    }
}
