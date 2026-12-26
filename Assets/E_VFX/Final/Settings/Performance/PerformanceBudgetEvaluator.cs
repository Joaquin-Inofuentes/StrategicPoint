// VFXFinal · WP-29 · contrato v2-SP
using System.Globalization;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Compara una corrida con los efectos encendidos contra la misma con los efectos apagados (mismo tramo, misma build)
    /// y arma los criterios del presupuesto (<see cref="PerformanceBudget"/>) y de los cupos (<see cref="QualityQuotas"/>):
    /// <list type="table">
    /// <item><term>V1</term><description>las dos corridas tienen cuadros suficientes.</description></item>
    /// <item><term>Z1</term><description>la referencia apagada no tiene nada nuestro vivo (si no, no es referencia).</description></item>
    /// <item><term>P1</term><description>delta de p95 ≤ 15 % de la referencia.</description></item>
    /// <item><term>P2</term><description>delta de p95 ≤ 2,0 ms.</description></item>
    /// <item><term>P3</term><description>delta de p99 ≤ 25 % de la referencia.</description></item>
    /// <item><term>G1</term><description>basura por cuadro atribuible (diferencia de medias) ≤ 0 + tolerancia.</description></item>
    /// <item><term>M1</term><description>memoria extra ≤ 150 MB.</description></item>
    /// <item><term>L1</term><description>carga extra ≤ 2 s (informativo si no se midió).</description></item>
    /// <item><term>Q1..Q4</term><description>partículas, calcomanías, outline y grafos máximos dentro del cupo.</description></item>
    /// </list>
    /// En el Editor (<see cref="PerformanceBudget.ForEditor"/>) los tiempos valen el doble y G1/M1 son informativos.
    /// </summary>
    public static class PerformanceBudgetEvaluator
    {
        private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;

        public static BudgetVerdict Compare(PerfRun on, PerfRun off, PerformanceBudget budget, in QualityQuotas quotas)
        {
            string segment = on != null ? on.Segment : off != null ? off.Segment : string.Empty;
            var verdict = new BudgetVerdict(segment);
            if (on == null || off == null || budget == null)
            {
                verdict.Add(new BudgetCheck("V1", false, "falta la corrida " + (on == null ? "encendida" : off == null ? "apagada" : "y el presupuesto")));
                return verdict;
            }

            int min = budget.MinimumFrames;
            bool enough = on.Frames.Count >= min && off.Frames.Count >= min;
            verdict.Add(new BudgetCheck("V1", enough, "cuadros: encendido " + on.Frames.Count + ", apagado " + off.Frames.Count + " (mínimo " + min + ")"));
            if (!enough)
            {
                return verdict;
            }

            QuotaUsage offPeak = off.PeakUsage;
            bool offClean = offPeak.Particles == 0 && offPeak.Decals == 0 && offPeak.OutlineTargets == 0 && offPeak.ActiveGraphs == 0;
            verdict.Add(new BudgetCheck("Z1", offClean, "referencia apagada sin nada nuestro vivo (" + offPeak + ")"));

            float offP95 = off.Frames.P95Ms;
            float deltaP95 = on.Frames.P95Ms - offP95;
            float allowedRel = offP95 * budget.P95RelativeMax;
            verdict.Add(new BudgetCheck("P1", deltaP95 <= allowedRel,
                "p95 " + Ms(on.Frames.P95Ms) + " contra " + Ms(offP95) + ": delta " + Ms(deltaP95) + " (" + Pct(deltaP95, offP95)
                + "; tope " + Pct(budget.P95RelativeMax) + " = " + Ms(allowedRel) + ")"));
            verdict.Add(new BudgetCheck("P2", deltaP95 <= budget.P95AbsoluteMaxMs,
                "delta de p95 " + Ms(deltaP95) + " (tope " + Ms(budget.P95AbsoluteMaxMs) + ")"));

            float offP99 = off.Frames.P99Ms;
            float deltaP99 = on.Frames.P99Ms - offP99;
            verdict.Add(new BudgetCheck("P3", deltaP99 <= offP99 * budget.P99RelativeMax,
                "p99 " + Ms(on.Frames.P99Ms) + " contra " + Ms(offP99) + ": delta " + Pct(deltaP99, offP99) + " (tope " + Pct(budget.P99RelativeMax) + ")"));

            bool gcMeasured = on.GcBytesPerFrameMean >= 0d && off.GcBytesPerFrameMean >= 0d;
            double gcDelta = gcMeasured ? on.GcBytesPerFrameMean - off.GcBytesPerFrameMean : double.NaN;
            verdict.Add(new BudgetCheck("G1", gcMeasured && gcDelta <= budget.OurGcBytesPerFrame + budget.GcToleranceBytes,
                gcMeasured
                    ? "basura por cuadro: encendido " + GcText(on.GcBytesPerFrameMean) + ", apagado " + GcText(off.GcBytesPerFrameMean)
                      + ", atribuible " + gcDelta.ToString("0", Ci) + " B (tope " + budget.OurGcBytesPerFrame + " + " + budget.GcToleranceBytes + " de ruido)"
                    : "basura por cuadro sin medir",
                !budget.StrictGcAndMemory || !gcMeasured));

            bool memMeasured = on.MemoryEndMb >= 0d && off.MemoryEndMb >= 0d;
            double memDelta = memMeasured ? on.MemoryEndMb - off.MemoryEndMb : double.NaN;
            verdict.Add(new BudgetCheck("M1", memMeasured && memDelta <= budget.ExtraMemoryMb,
                memMeasured ? "memoria extra " + memDelta.ToString("0.0", Ci) + " MB (tope " + budget.ExtraMemoryMb.ToString("0", Ci) + ")" : "memoria sin medir",
                !budget.StrictGcAndMemory || !memMeasured));

            bool loadMeasured = on.LoadSeconds >= 0d && off.LoadSeconds >= 0d;
            double loadDelta = loadMeasured ? on.LoadSeconds - off.LoadSeconds : double.NaN;
            verdict.Add(new BudgetCheck("L1", loadMeasured && loadDelta <= budget.ExtraLoadSeconds,
                loadMeasured ? "carga extra " + loadDelta.ToString("0.00", Ci) + " s (tope " + budget.ExtraLoadSeconds.ToString("0", Ci) + ")" : "carga sin medir",
                !loadMeasured));

            AddQuotaChecks(verdict, on.PeakUsage, quotas);
            return verdict;
        }

        /// <summary>Q1..Q4: el uso máximo contra los cupos.</summary>
        public static void AddQuotaChecks(BudgetVerdict verdict, in QuotaUsage peak, in QualityQuotas quotas)
        {
            if (verdict == null)
            {
                return;
            }

            verdict.Add(new BudgetCheck("Q1", peak.Particles <= quotas.Particles, "partículas nuestras máximas " + peak.Particles + " (cupo " + quotas.Particles + ")"));
            verdict.Add(new BudgetCheck("Q2", peak.Decals <= quotas.Decals, "calcomanías nuestras máximas " + peak.Decals + " (cupo " + quotas.Decals + ")"));
            verdict.Add(new BudgetCheck("Q3", peak.OutlineTargets <= quotas.OutlineTargets, "objetivos con outline máximos " + peak.OutlineTargets + " (cupo " + quotas.OutlineTargets + ")"));
            verdict.Add(new BudgetCheck("Q4", peak.ActiveGraphs <= quotas.ActiveGraphs, "grafos despiertos máximos " + peak.ActiveGraphs + " (cupo " + quotas.ActiveGraphs + ")"));
        }

        /// <summary>
        /// N1: la build con <c>-vfxoff</c> contra una referencia sin nuestra integración (la de G0, o la misma build si no
        /// hay otra): p95 dentro del ruido (menos de 2 %).
        /// </summary>
        public static BudgetCheck CompareNoise(PerfRun reference, PerfRun vfxOff, PerformanceBudget budget)
        {
            if (reference == null || vfxOff == null || budget == null || !reference.Frames.HasData || !vfxOff.Frames.HasData)
            {
                return new BudgetCheck("N1", false, "falta la referencia o la corrida con -vfxoff", true);
            }

            float delta = vfxOff.Frames.P95Ms - reference.Frames.P95Ms;
            float allowed = reference.Frames.P95Ms * budget.OffNoiseRelative;
            return new BudgetCheck("N1", delta <= allowed, "p95 con -vfxoff " + Ms(vfxOff.Frames.P95Ms) + " contra referencia " + Ms(reference.Frames.P95Ms)
                + ": delta " + Pct(delta, reference.Frames.P95Ms) + " (tope " + Pct(budget.OffNoiseRelative) + ")");
        }

        private static string GcText(double bytes) => bytes.ToString("0", Ci) + " B";

        private static string Ms(float ms) => ms.ToString("0.00", Ci) + " ms";

        private static string Pct(float fraction) => (fraction * 100f).ToString("0.#", Ci) + " %";

        private static string Pct(float delta, float reference)
        {
            if (reference <= 0f)
            {
                return "sin referencia";
            }

            return (delta / reference * 100f).ToString("+0.0;-0.0;0.0", Ci) + " %";
        }
    }
}
