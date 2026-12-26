// VFXFinal · WP-29 · contrato v2-SP
using System.Linq;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// El presupuesto del anexo F SP, 6.2 (p95 ≤ +15 % y ≤ +2,0 ms; p99 ≤ +25 %; basura; memoria; carga) y los cupos, en el
    /// ejecutable y en el Editor (tiempos al doble). Es la lógica que hace fallar a <c>Bug880b</c> y al consolidado.
    /// </summary>
    [Category("WP29")]
    public sealed class PerformanceBudgetEvaluatorTests
    {
        private static readonly QualityQuotas Medium = QualityQuotaTable.For(QualityProfile.Medium);

        private static BudgetCheck Check(BudgetVerdict v, string id) => v.Checks.Single(c => c.Id == id);

        [Test]
        public void WithinBudget_Passes()
        {
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(PerfTestRuns.On("Ciudad", 11.0f, 14.0f), PerfTestRuns.Off("Ciudad", 10.0f, 12.0f),
                PerformanceBudget.ForBuild(), Medium);

            Assert.That(v.Passed, Is.True, v.Summary());
            Assert.That(v.Segment, Is.EqualTo("Ciudad"));
        }

        [Test]
        public void P95_RelativeLimit_Fails_WhenMoreThan15PercentWorse()
        {
            // 10 ms → 11,6 ms: +16 % (pasa el 15 %), +1,6 ms (dentro de 2 ms).
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(PerfTestRuns.On("Ruta", 11.6f, 12.0f), PerfTestRuns.Off("Ruta", 10.0f, 12.0f),
                PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "P1").Ok, Is.False);
            Assert.That(Check(v, "P2").Ok, Is.True);
            Assert.That(v.Passed, Is.False);
            StringAssert.Contains("P1", v.Summary());
        }

        [Test]
        public void P95_AbsoluteLimit_Fails_OnSlowBaseline_EvenUnder15Percent()
        {
            // 20 ms → 22,5 ms: +12,5 % (dentro del 15 %) pero +2,5 ms (pasa los 2,0 ms).
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(PerfTestRuns.On("Cuarteles", 22.5f, 25f), PerfTestRuns.Off("Cuarteles", 20f, 24f),
                PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "P1").Ok, Is.True);
            Assert.That(Check(v, "P2").Ok, Is.False);
            Assert.That(v.Passed, Is.False);
        }

        [Test]
        public void P99_Fails_WhenMoreThan25PercentWorse()
        {
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(PerfTestRuns.On("Ciudad", 10.5f, 15.1f), PerfTestRuns.Off("Ciudad", 10f, 12f),
                PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "P3").Ok, Is.False);
        }

        [Test]
        public void Editor_DoublesTimeLimits()
        {
            PerfRun on = PerfTestRuns.On("Ciudad", 12.8f, 16f);   // +28 %, +2,8 ms
            PerfRun off = PerfTestRuns.Off("Ciudad", 10f, 12f);

            Assert.That(PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), Medium).Passed, Is.False);
            BudgetVerdict editor = PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForEditor(), Medium);
            Assert.That(editor.Passed, Is.True, editor.Summary());
            Assert.That(PerformanceBudget.ForEditor().P95AbsoluteMaxMs, Is.EqualTo(4f));
        }

        [Test]
        public void Gc_IsStrictInBuild_AndInformativeInEditor()
        {
            PerfRun on = PerfTestRuns.Make("Ruta", PerfRun.ModeOn, 10f, 12f, gcMean: 900d);
            PerfRun off = PerfTestRuns.Make("Ruta", PerfRun.ModeOff, 10f, 12f, gcMean: 100d);

            BudgetVerdict build = PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), Medium);
            BudgetVerdict editor = PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForEditor(), Medium);

            Assert.That(Check(build, "G1").Fails, Is.True);
            Assert.That(Check(editor, "G1").Ok, Is.False);
            Assert.That(Check(editor, "G1").Informative, Is.True);
            Assert.That(editor.Passed, Is.True);
        }

        [Test]
        public void Gc_WithinNoiseTolerance_Passes()
        {
            PerfRun on = PerfTestRuns.Make("Ruta", PerfRun.ModeOn, 10f, 12f, gcMean: 100d + PerformanceBudget.BuildGcToleranceBytes);
            PerfRun off = PerfTestRuns.Make("Ruta", PerfRun.ModeOff, 10f, 12f, gcMean: 100d);

            Assert.That(Check(PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), Medium), "G1").Ok, Is.True);
        }

        [Test]
        public void Memory_AndLoad_Limits()
        {
            PerfRun on = PerfTestRuns.Make("Ciudad", PerfRun.ModeOn, 10f, 12f, memoryMb: 1200d, loadSeconds: 13.5d);
            PerfRun off = PerfTestRuns.Make("Ciudad", PerfRun.ModeOff, 10f, 12f, memoryMb: 1000d, loadSeconds: 10d);

            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "M1").Fails, Is.True, "200 MB extra > 150");
            Assert.That(Check(v, "L1").Fails, Is.True, "3,5 s extra > 2");
        }

        [Test]
        public void UnmeasuredLoad_IsInformative()
        {
            PerfRun on = PerfTestRuns.Make("Ciudad", PerfRun.ModeOn, 10f, 12f, loadSeconds: -1d);
            PerfRun off = PerfTestRuns.Make("Ciudad", PerfRun.ModeOff, 10f, 12f, loadSeconds: -1d);

            BudgetCheck l1 = Check(PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), Medium), "L1");
            Assert.That(l1.Informative, Is.True);
            Assert.That(l1.Fails, Is.False);
        }

        [Test]
        public void TooFewFrames_FailsV1_AndStops()
        {
            PerfRun on = PerfTestRuns.Make("Ruta", PerfRun.ModeOn, 10f, 12f, frames: 50);
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(on, PerfTestRuns.Off("Ruta", 10f, 12f), PerformanceBudget.ForBuild(), Medium);

            Assert.That(v.Passed, Is.False);
            Assert.That(v.Checks.Count, Is.EqualTo(1));
            Assert.That(v.Checks[0].Id, Is.EqualTo("V1"));
        }

        [Test]
        public void OffReference_WithOurParticles_FailsZ1()
        {
            PerfRun off = PerfTestRuns.Make("Cuarteles", PerfRun.ModeOff, 10f, 12f, particles: 40);
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(PerfTestRuns.On("Cuarteles", 10f, 12f), off, PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "Z1").Fails, Is.True);
        }

        [Test]
        public void Quotas_AreChecked_AgainstPeakUsage()
        {
            PerfRun on = PerfTestRuns.On("Ciudad", 10f, 12f, particles: QualityQuotaTable.MediumParticles + 1);
            on.OurDecalsMax = QualityQuotaTable.MediumDecals;
            on.OurOutlineMax = QualityQuotaTable.MediumOutline + 3;
            on.OurGraphsMax = 1;

            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(on, PerfTestRuns.Off("Ciudad", 10f, 12f), PerformanceBudget.ForBuild(), Medium);

            Assert.That(Check(v, "Q1").Fails, Is.True);
            Assert.That(Check(v, "Q2").Ok, Is.True, "justo en el cupo entra");
            Assert.That(Check(v, "Q3").Fails, Is.True);
            Assert.That(Check(v, "Q4").Ok, Is.True);
        }

        [Test]
        public void MissingRun_FailsV1()
        {
            BudgetVerdict v = PerformanceBudgetEvaluator.Compare(null, PerfTestRuns.Off("Ruta", 10f, 12f), PerformanceBudget.ForBuild(), Medium);

            Assert.That(v.Passed, Is.False);
            Assert.That(v.Segment, Is.EqualTo("Ruta"));
        }

        [Test]
        public void Noise_VfxOffWithin2Percent()
        {
            var budget = PerformanceBudget.ForBuild();
            Assert.That(PerformanceBudgetEvaluator.CompareNoise(PerfTestRuns.Off("Ciudad", 10f, 12f), PerfTestRuns.Off("Ciudad", 10.15f, 12f), budget).Ok, Is.True);
            Assert.That(PerformanceBudgetEvaluator.CompareNoise(PerfTestRuns.Off("Ciudad", 10f, 12f), PerfTestRuns.Off("Ciudad", 10.3f, 12f), budget).Ok, Is.False);
        }

        [Test]
        public void AllowedDelta_IsTheSmallerOfBothLimits()
        {
            var b = PerformanceBudget.ForBuild();
            Assert.That(b.AllowedP95DeltaMs(10f), Is.EqualTo(1.5f).Within(1e-5f));
            Assert.That(b.AllowedP95DeltaMs(40f), Is.EqualTo(2.0f).Within(1e-5f));
        }
    }
}
