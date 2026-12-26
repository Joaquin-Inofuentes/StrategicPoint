// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Consolidación de las corridas del ejecutable (anexo F SP, 6.1: "cada medición se repite tres veces y se toma la
    /// mediana"): agrupa por tramo y modo, toma la mediana campo a campo (no la corrida mediana: cada número es la mediana
    /// de las repeticiones) y compara encendido contra apagado por tramo. Los máximos de lo nuestro (partículas,
    /// calcomanías, outline, grafos, degradación) se toman como el máximo de las repeticiones, no la mediana: un cupo
    /// pasado una sola vez cuenta.
    /// </summary>
    public static class PerfConsolidation
    {
        /// <summary>Tramos en orden de informe.</summary>
        public static readonly string[] Segments = { "Cuarteles", "Ruta", "Ciudad" };

        public static PerfRun Median(IReadOnlyList<PerfRun> reps)
        {
            if (reps == null || reps.Count == 0)
            {
                return null;
            }

            PerfRun first = reps[0];
            var r = new PerfRun
            {
                Segment = first.Segment,
                Mode = first.Mode,
                Source = first.Source,
                Repetition = reps.Count,
                Quality = first.Quality,
                ScreenWidth = first.ScreenWidth,
                ScreenHeight = first.ScreenHeight,
                Notes = "mediana de " + reps.Count,
                Seconds = Med(reps, x => x.Seconds),
                Frames = new FrameStats(
                    (int)Med(reps, x => x.Frames.Count),
                    (float)Med(reps, x => x.Frames.MeanMs),
                    (float)Med(reps, x => x.Frames.P50Ms),
                    (float)Med(reps, x => x.Frames.P95Ms),
                    (float)Med(reps, x => x.Frames.P99Ms),
                    (float)Med(reps, x => x.Frames.MaxMs)),
                GcBytesPerFrameMean = Med(reps, x => x.GcBytesPerFrameMean),
                GcBytesPerFrameMax = (long)Med(reps, x => x.GcBytesPerFrameMax),
                GcCollections = (int)Med(reps, x => x.GcCollections),
                MainThreadMsMean = Med(reps, x => x.MainThreadMsMean),
                DrawCallsMean = Med(reps, x => x.DrawCallsMean),
                DrawCallsMax = Med(reps, x => x.DrawCallsMax),
                SetPassMean = Med(reps, x => x.SetPassMean),
                OurParticlesMean = Med(reps, x => x.OurParticlesMean),
                MemoryStartMb = Med(reps, x => x.MemoryStartMb),
                MemoryEndMb = Med(reps, x => x.MemoryEndMb),
                ManagedHeapMb = Med(reps, x => x.ManagedHeapMb),
                LoadSeconds = Med(reps, x => x.LoadSeconds),
                Explosions = (int)Med(reps, x => x.Explosions),
                Shots = (int)Med(reps, x => x.Shots),
            };

            for (int i = 0; i < reps.Count; i++)
            {
                PerfRun x = reps[i];
                r.OurParticlesMax = Math.Max(r.OurParticlesMax, x.OurParticlesMax);
                r.OurDecalsMax = Math.Max(r.OurDecalsMax, x.OurDecalsMax);
                r.OurOutlineMax = Math.Max(r.OurOutlineMax, x.OurOutlineMax);
                r.OurGraphsMax = Math.Max(r.OurGraphsMax, x.OurGraphsMax);
                r.DegradationLevelMax = Math.Max(r.DegradationLevelMax, x.DegradationLevelMax);
            }

            return r;
        }

        /// <summary>Medianas por (tramo, modo), en el orden de <see cref="Segments"/> y encendido antes que apagado.</summary>
        public static List<PerfRun> MediansBySegmentAndMode(IEnumerable<PerfRun> runs)
        {
            var groups = new Dictionary<string, List<PerfRun>>(StringComparer.OrdinalIgnoreCase);
            var order = new List<string>();
            if (runs != null)
            {
                foreach (PerfRun run in runs)
                {
                    if (run == null)
                    {
                        continue;
                    }

                    string key = run.Segment + "|" + run.Mode;
                    if (!groups.TryGetValue(key, out List<PerfRun> list))
                    {
                        list = new List<PerfRun>();
                        groups.Add(key, list);
                        order.Add(key);
                    }

                    list.Add(run);
                }
            }

            order.Sort((a, b) => Rank(a).CompareTo(Rank(b)));
            var result = new List<PerfRun>(order.Count);
            foreach (string key in order)
            {
                result.Add(Median(groups[key]));
            }

            return result;
        }

        /// <summary>Un veredicto por tramo que tenga corrida encendida o apagada (si falta una, V1 falla).</summary>
        public static List<BudgetVerdict> EvaluateAll(IReadOnlyList<PerfRun> medians, PerformanceBudget budget, in QualityQuotas quotas)
        {
            var verdicts = new List<BudgetVerdict>();
            var segments = new List<string>();
            if (medians != null)
            {
                foreach (PerfRun m in medians)
                {
                    if (m != null && !Contains(segments, m.Segment))
                    {
                        segments.Add(m.Segment);
                    }
                }
            }

            foreach (string segment in segments)
            {
                verdicts.Add(PerformanceBudgetEvaluator.Compare(Find(medians, segment, PerfRun.ModeOn), Find(medians, segment, PerfRun.ModeOff), budget, quotas));
            }

            return verdicts;
        }

        public static PerfRun Find(IReadOnlyList<PerfRun> runs, string segment, string mode)
        {
            if (runs == null)
            {
                return null;
            }

            for (int i = 0; i < runs.Count; i++)
            {
                PerfRun r = runs[i];
                if (r != null && string.Equals(r.Segment, segment, StringComparison.OrdinalIgnoreCase) && r.Mode == mode)
                {
                    return r;
                }
            }

            return null;
        }

        private static bool Contains(List<string> list, string s)
        {
            foreach (string x in list)
            {
                if (string.Equals(x, s, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static int Rank(string key)
        {
            int bar = key.IndexOf('|');
            string segment = bar >= 0 ? key.Substring(0, bar) : key;
            string mode = bar >= 0 ? key.Substring(bar + 1) : string.Empty;
            int s = Segments.Length;
            for (int i = 0; i < Segments.Length; i++)
            {
                if (string.Equals(Segments[i], segment, StringComparison.OrdinalIgnoreCase))
                {
                    s = i;
                    break;
                }
            }

            return s * 2 + (mode == PerfRun.ModeOn ? 0 : 1);
        }

        private static double Med(IReadOnlyList<PerfRun> reps, Func<PerfRun, double> field)
        {
            var values = new double[reps.Count];
            for (int i = 0; i < reps.Count; i++)
            {
                values[i] = field(reps[i]);
            }

            Array.Sort(values);
            int n = values.Length;
            return n % 2 == 1 ? values[n / 2] : (values[n / 2 - 1] + values[n / 2]) * 0.5d;
        }
    }
}
