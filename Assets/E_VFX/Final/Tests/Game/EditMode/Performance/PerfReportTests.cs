// VFXFinal · WP-29 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using DaVinci.VFXFinal.Settings;
using DaVinci.VFXFinal.Settings.Performance;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Formatos de salida (CSV de ida y vuelta, JSON válido, Markdown) y consolidación por mediana de las corridas del
    /// ejecutable.
    /// </summary>
    [Category("WP29")]
    public sealed class PerfReportTests
    {
        [Test]
        public void CsvRow_RoundTrips()
        {
            PerfRun r = PerfTestRuns.On("Cuarteles", 12.5f, 18.25f, particles: 4321);
            r.OurDecalsMax = 7;
            r.OurOutlineMax = 11;
            r.OurGraphsMax = 13;
            r.DrawCallsMean = -1d;
            r.Notes = "con, coma y \"comillas\"\nsalto";
            r.Quality = "Media";
            r.ScreenWidth = 1920;
            r.ScreenHeight = 1080;
            r.DegradationLevelMax = 2;

            Assert.That(PerfReportFormat.TryParseCsvRow(PerfReportFormat.CsvHeader, PerfReportFormat.ToCsvRow(r), out PerfRun back), Is.True);
            Assert.That(back.Segment, Is.EqualTo("Cuarteles"));
            Assert.That(back.Mode, Is.EqualTo(PerfRun.ModeOn));
            Assert.That(back.Frames.Count, Is.EqualTo(r.Frames.Count));
            Assert.That(back.Frames.P95Ms, Is.EqualTo(12.5f).Within(1e-3f));
            Assert.That(back.Frames.P99Ms, Is.EqualTo(18.25f).Within(1e-3f));
            Assert.That(back.OurParticlesMax, Is.EqualTo(4321));
            Assert.That(back.OurDecalsMax, Is.EqualTo(7));
            Assert.That(back.OurOutlineMax, Is.EqualTo(11));
            Assert.That(back.OurGraphsMax, Is.EqualTo(13));
            Assert.That(back.DrawCallsMean, Is.EqualTo(-1d));
            Assert.That(back.DegradationLevelMax, Is.EqualTo(2));
            Assert.That(back.ScreenWidth, Is.EqualTo(1920));
            Assert.That(back.Notes, Does.Not.Contain(","));
        }

        [Test]
        public void Csv_UsesInvariantCulture_EvenWithCommaDecimalCulture()
        {
            CultureInfo previous = Thread.CurrentThread.CurrentCulture;
            try
            {
                Thread.CurrentThread.CurrentCulture = new CultureInfo("es-AR");
                string row = PerfReportFormat.ToCsvRow(PerfTestRuns.On("Ruta", 10.5f, 11.5f));
                Assert.That(row.Split(',').Length, Is.EqualTo(PerfReportFormat.CsvHeader.Split(',').Length));
                StringAssert.Contains("10.5", row);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = previous;
            }
        }

        [Test]
        public void TryParse_RejectsGarbage()
        {
            Assert.That(PerfReportFormat.TryParseCsvRow(PerfReportFormat.CsvHeader, "a,b,c", out _), Is.False);
            Assert.That(PerfReportFormat.TryParseCsvRow("x,y", "1,2", out _), Is.False);
            Assert.That(PerfReportFormat.TryParseCsvRow(null, null, out _), Is.False);
        }

        [Test]
        public void ReportJson_IsValidJson_WithVerdicts()
        {
            var runs = new List<PerfRun> { PerfTestRuns.On("Ciudad", 11f, 13f), PerfTestRuns.Off("Ciudad", 10f, 12f) };
            QualityQuotas q = QualityQuotaTable.For(QualityProfile.Medium);
            var verdicts = new List<BudgetVerdict> { PerformanceBudgetEvaluator.Compare(runs[0], runs[1], PerformanceBudget.ForBuild(), q) };

            string json = PerfReportFormat.ReportToJson("prueba \"con\" comillas", PerformanceBudget.ForBuild(), runs, verdicts);
            Dictionary<string, object> doc = PerfTestFiles.Parse(json, "informe");

            Assert.That(doc["cumple"], Is.EqualTo(true));
            Assert.That(((List<object>)doc["corridas"]).Count, Is.EqualTo(2));
            Assert.That(((List<object>)doc["veredictos"]).Count, Is.EqualTo(1));
        }

        [Test]
        public void RunJson_IsValidJson()
        {
            PerfRun r = PerfTestRuns.On("Ruta", 9f, 10f);
            r.Frames = new FrameStats(0, float.NaN, 0f, 0f, 0f, 0f);
            PerfTestFiles.Parse(PerfReportFormat.RunToJson(r), "corrida");
        }

        [Test]
        public void Markdown_HasVerdictTableAndFailingCriteria()
        {
            var on = PerfTestRuns.On("Ciudad", 14f, 16f);
            var off = PerfTestRuns.Off("Ciudad", 10f, 12f);
            QualityQuotas q = QualityQuotaTable.For(QualityProfile.Medium);
            var verdicts = new List<BudgetVerdict> { PerformanceBudgetEvaluator.Compare(on, off, PerformanceBudget.ForBuild(), q) };

            string md = PerfMarkdown.Build("Rendimiento", PerformanceBudget.ForBuild(), new List<PerfRun> { on, off }, verdicts, q);

            StringAssert.Contains("NO cumple", md);
            StringAssert.Contains("| Ciudad | encendido |", md);
            StringAssert.Contains("P1 FALLA", md);
        }

        [Test]
        public void Consolidation_TakesFieldMedians_AndMaxOfOurPeaks()
        {
            var reps = new List<PerfRun>
            {
                PerfTestRuns.On("Ruta", 10f, 20f, particles: 100),
                PerfTestRuns.On("Ruta", 30f, 12f, particles: 900),
                PerfTestRuns.On("Ruta", 11f, 14f, particles: 300),
            };

            PerfRun m = PerfConsolidation.Median(reps);

            Assert.That(m.Frames.P95Ms, Is.EqualTo(11f));
            Assert.That(m.Frames.P99Ms, Is.EqualTo(14f));
            Assert.That(m.OurParticlesMax, Is.EqualTo(900), "un cupo pasado una vez cuenta");
            Assert.That(m.Repetition, Is.EqualTo(3));
        }

        [Test]
        public void Consolidation_GroupsBySegmentAndMode_InReportOrder_AndEvaluates()
        {
            var runs = new List<PerfRun>
            {
                PerfTestRuns.Off("Ciudad", 10f, 12f), PerfTestRuns.On("Cuarteles", 10.5f, 12.5f), PerfTestRuns.On("Ciudad", 10.4f, 12.2f),
                PerfTestRuns.Off("Cuarteles", 10f, 12f), PerfTestRuns.On("Ciudad", 10.6f, 12.4f), PerfTestRuns.Off("Ciudad", 10.2f, 12.1f),
                PerfTestRuns.On("Ruta", 30f, 40f),
            };

            List<PerfRun> medians = PerfConsolidation.MediansBySegmentAndMode(runs);
            Assert.That(medians.ConvertAll(r => r.Segment + "/" + r.Mode), Is.EqualTo(new[]
            {
                "Cuarteles/encendido", "Cuarteles/apagado", "Ruta/encendido", "Ciudad/encendido", "Ciudad/apagado",
            }));

            List<BudgetVerdict> verdicts = PerfConsolidation.EvaluateAll(medians, PerformanceBudget.ForBuild(), QualityQuotaTable.For(QualityProfile.Medium));
            Assert.That(verdicts.ConvertAll(v => v.Segment), Is.EqualTo(new[] { "Cuarteles", "Ruta", "Ciudad" }));
            Assert.That(verdicts[0].Passed, Is.True, verdicts[0].Summary());
            Assert.That(verdicts[1].Passed, Is.False, "Ruta sin corrida apagada");
            Assert.That(verdicts[2].Passed, Is.True, verdicts[2].Summary());
        }
    }
}
