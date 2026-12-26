// VFXFinal · WP-29 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Clasificación de costo de los 39 efectos y el decorador de <c>IEffectTuning</c> que aplica la degradación: los
    /// logros, el outline y la viñeta de daño nunca se apagan; los opcionales se apagan en los escalones altos; partículas y
    /// calcomanías bajan su intensidad; sin asignar memoria.
    /// </summary>
    [Category("WP29")]
    public sealed class DegradedEffectTuningTests
    {
        private sealed class FixedTuning : IEffectTuning
        {
            public float Value = 1f;
            public bool Enabled = true;

            public bool IsEnabled(string effectCode) => Enabled;

            public float Intensity(string effectCode) => Value;
        }

        private static DegradationGovernor GovernorAt(int level)
        {
            var g = new DegradationGovernor(new DegradationGovernorSettings(16.7f, windowsToDegrade: 1, cooldownSeconds: 0f),
                QualityQuotaTable.For(QualityProfile.High));
            for (int guard = 0; g.Level < level && guard < 1000000; guard++)
            {
                g.AddFrame(100f);
            }

            Assert.That(g.Level, Is.EqualTo(level));
            return g;
        }

        [Test]
        public void EveryRosterEffect_IsClassified()
        {
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                Assert.That(EffectCostTable.IsKnown(code), Is.True, code + " sin clase de costo");
            }

            Assert.That(EffectCostTable.IsKnown("XX-99"), Is.False);
        }

        [Test]
        public void LevelZero_IsTransparent()
        {
            var inner = new FixedTuning { Value = 0.7f };
            var tuning = new DegradedEffectTuning(inner, GovernorAt(0));
            for (int i = 0; i < EffectRoster.Count; i++)
            {
                string code = EffectRoster.At(i).Code;
                Assert.That(tuning.IsEnabled(code), Is.True, code);
                Assert.That(tuning.Intensity(code), Is.EqualTo(0.7f).Within(1e-6f), code);
            }
        }

        [Test]
        public void NeverShed_AtMaxLevel_LogrosOutlineAndDamageVignette()
        {
            var tuning = new DegradedEffectTuning(new FixedTuning(), GovernorAt(DegradationLadder.MaxLevel));
            foreach (string code in new[] { "LG-01", "LG-04", "LG-08", "LG-10", "SH-EL-01", "PP-03", "EC-03", "EC-04" })
            {
                Assert.That(tuning.IsEnabled(code), Is.True, code);
                Assert.That(tuning.Intensity(code), Is.EqualTo(1f), code);
            }
        }

        [Test]
        public void Optionals_AreShed_FromLevelThree()
        {
            var two = new DegradedEffectTuning(new FixedTuning(), GovernorAt(2));
            var three = new DegradedEffectTuning(new FixedTuning(), GovernorAt(3));
            foreach (string code in new[] { "SH-EL-04", "PP-02", "SH-TR-02", "EX-04", "EX-05", "SH-OP-04", "SH-EL-03", "SH-EL-02" })
            {
                Assert.That(two.IsEnabled(code), Is.True, code + " en nivel 2");
                Assert.That(three.IsEnabled(code), Is.False, code + " en nivel 3");
                Assert.That(three.Intensity(code), Is.EqualTo(0f), code);
            }
        }

        [Test]
        public void Particles_AndDecals_ScaleWithTheStep()
        {
            DegradationGovernor g = GovernorAt(2);
            var tuning = new DegradedEffectTuning(new FixedTuning { Value = 1.2f }, g);

            Assert.That(tuning.Intensity("PS-01"), Is.EqualTo(1.2f * g.Step.ParticleFactor).Within(1e-5f));
            Assert.That(tuning.Intensity("SH-TR-04"), Is.EqualTo(1.2f * g.Step.DecalFactor).Within(1e-5f));
            Assert.That(tuning.Intensity("SH-OP-01"), Is.EqualTo(1.2f).Within(1e-5f), "materiales: costo fijo, no se degradan en vivo");
            Assert.That(tuning.Intensity("PP-01"), Is.EqualTo(1.2f).Within(1e-5f), "con una pasada menos o ninguna, el shock sigue entero");
        }

        [Test]
        public void Shock_IsHalved_WhenTwoPassesAreRemoved()
        {
            var tuning = new DegradedEffectTuning(new FixedTuning(), GovernorAt(4));
            Assert.That(tuning.Intensity("PP-01"), Is.EqualTo(0.5f));
        }

        [Test]
        public void InnerOff_StaysOff_AndNaNCountsAsOne()
        {
            var off = new DegradedEffectTuning(new FixedTuning { Enabled = false }, GovernorAt(0));
            Assert.That(off.IsEnabled("PS-01"), Is.False);

            var nan = new DegradedEffectTuning(new FixedTuning { Value = float.NaN }, GovernorAt(0));
            Assert.That(nan.Intensity("PS-01"), Is.EqualTo(1f));

            var none = new DegradedEffectTuning(null, GovernorAt(0));
            Assert.That(none.IsEnabled("PS-01"), Is.True);
            Assert.That(none.Intensity("PS-01"), Is.EqualTo(1f));
        }

        [Test]
        public void Queries_DoNotAllocate()
        {
            var tuning = new DegradedEffectTuning(new FixedTuning(), GovernorAt(3));
            string[] codes = new string[EffectRoster.Count];
            for (int i = 0; i < codes.Length; i++)
            {
                codes[i] = EffectRoster.At(i).Code;
            }

            float sink = 0f;
            for (int i = 0; i < codes.Length; i++)
            {
                sink += tuning.Intensity(codes[i]);   // calentar
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int k = 0; k < 500; k++)
            {
                for (int i = 0; i < codes.Length; i++)
                {
                    sink += tuning.Intensity(codes[i]);
                    sink += tuning.IsEnabled(codes[i]) ? 1f : 0f;
                }
            }

            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Assert.That(allocated, Is.EqualTo(0), "la consulta asignó " + allocated + " bytes (" + sink + ")");
        }

        [Test]
        public void NullGovernor_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new DegradedEffectTuning(new FixedTuning(), null));
        }
    }
}
