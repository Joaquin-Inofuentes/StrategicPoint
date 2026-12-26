// VFXFinal · WP-29 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// El informe de rendimiento en Markdown (lo que va a <c>evidencia\F2SP\G3\rendimiento.md</c>): presupuesto, tabla por
    /// tramo con encendido contra apagado, veredicto con los criterios que fallan y lo que no se pudo medir. Sin Unity.
    /// </summary>
    public static class PerfMarkdown
    {
        private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;

        public static string Build(string title, PerformanceBudget budget, IReadOnlyList<PerfRun> runs, IReadOnlyList<BudgetVerdict> verdicts, in QualityQuotas quotas)
        {
            var sb = new StringBuilder(4096);
            sb.Append("# ").Append(title ?? "Rendimiento").Append("\n\n");
            bool all = verdicts != null && verdicts.Count > 0;
            if (verdicts != null)
            {
                foreach (BudgetVerdict v in verdicts)
                {
                    all &= v != null && v.Passed;
                }
            }

            sb.Append("**Veredicto:** ").Append(all ? "cumple el presupuesto en todos los tramos medidos." : "NO cumple (ver abajo).").Append("\n\n");
            if (budget != null)
            {
                sb.Append("Presupuesto (").Append(budget.Name).Append("): p95 ≤ +").Append((budget.P95RelativeMax * 100f).ToString("0.#", Ci))
                    .Append(" % y ≤ +").Append(budget.P95AbsoluteMaxMs.ToString("0.0#", Ci)).Append(" ms; p99 ≤ +")
                    .Append((budget.P99RelativeMax * 100f).ToString("0.#", Ci)).Append(" %; basura atribuible 0 B/cuadro (+")
                    .Append(budget.GcToleranceBytes).Append(" de ruido); memoria ≤ +").Append(budget.ExtraMemoryMb.ToString("0", Ci))
                    .Append(" MB; carga ≤ +").Append(budget.ExtraLoadSeconds.ToString("0", Ci)).Append(" s.\n\n");
            }

            sb.Append("Cupos usados: ").Append(quotas.ToString()).Append(".\n\n");
            sb.Append("| Tramo | Modo | Cuadros | Media ms | p50 | p95 | p99 | Máx | GC B/cuadro | Draw calls | SetPass | Partículas máx | Calcomanías | Outline | Grafos | Memoria MB | Carga s |\n");
            sb.Append("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
            if (runs != null)
            {
                foreach (PerfRun r in runs)
                {
                    if (r == null)
                    {
                        continue;
                    }

                    sb.Append("| ").Append(r.Segment).Append(" | ").Append(r.Mode).Append(" | ").Append(r.Frames.Count.ToString(Ci))
                        .Append(" | ").Append(F(r.Frames.MeanMs)).Append(" | ").Append(F(r.Frames.P50Ms)).Append(" | ").Append(F(r.Frames.P95Ms))
                        .Append(" | ").Append(F(r.Frames.P99Ms)).Append(" | ").Append(F(r.Frames.MaxMs))
                        .Append(" | ").Append(D(r.GcBytesPerFrameMean, "0")).Append(" | ").Append(D(r.DrawCallsMean, "0")).Append(" | ").Append(D(r.SetPassMean, "0"))
                        .Append(" | ").Append(r.OurParticlesMax.ToString(Ci)).Append(" | ").Append(r.OurDecalsMax.ToString(Ci)).Append(" | ").Append(r.OurOutlineMax.ToString(Ci))
                        .Append(" | ").Append(r.OurGraphsMax.ToString(Ci)).Append(" | ").Append(D(r.MemoryEndMb, "0")).Append(" | ").Append(D(r.LoadSeconds, "0.00")).Append(" |\n");
                }
            }

            sb.Append("\n## Criterios por tramo\n\n");
            if (verdicts != null)
            {
                foreach (BudgetVerdict v in verdicts)
                {
                    if (v == null)
                    {
                        continue;
                    }

                    sb.Append("### ").Append(v.Segment).Append(v.Passed ? " — cumple" : " — NO cumple").Append("\n\n");
                    foreach (BudgetCheck c in v.Checks)
                    {
                        sb.Append("- ").Append(c.ToString()).Append('\n');
                    }

                    sb.Append('\n');
                }
            }

            sb.Append("Valores −1 = no medido (contador no disponible en este ejecutable o sin dato).\n");
            return sb.ToString();
        }

        private static string F(float v) => float.IsNaN(v) ? "−1" : v.ToString("0.00", Ci);

        private static string D(double v, string format) => v < 0d || double.IsNaN(v) ? "−1" : v.ToString(format, Ci);
    }
}
