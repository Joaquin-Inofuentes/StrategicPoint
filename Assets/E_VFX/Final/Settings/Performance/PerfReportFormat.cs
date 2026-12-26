// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Formatos de salida de las mediciones (sin Unity): una fila CSV por corrida (con su lectura de vuelta, para
    /// consolidar), el CSV de cuadros, y JSON de corridas y veredictos. Números con punto decimal (cultura invariante);
    /// lo que no se midió va como −1. Los textos libres se limpian de comas, comillas y saltos de línea.
    /// </summary>
    public static class PerfReportFormat
    {
        public const string CsvHeader =
            "segmento,modo,origen,repeticion,cuadros,segundos,media_ms,p50_ms,p95_ms,p99_ms,max_ms,gc_media_b,gc_max_b,gc_recolecciones,"
            + "hilo_principal_ms,draw_calls_media,draw_calls_max,setpass_media,particulas_max,particulas_media,calcomanias_max,outline_max,"
            + "grafos_max,memoria_inicio_mb,memoria_fin_mb,heap_mb,carga_s,degradacion_max,explosiones,disparos,calidad,ancho,alto,notas";

        private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;

        public static string ToCsvRow(PerfRun r)
        {
            if (r == null)
            {
                throw new ArgumentNullException(nameof(r));
            }

            var sb = new StringBuilder(256);
            sb.Append(Clean(r.Segment)).Append(',').Append(Clean(r.Mode)).Append(',').Append(Clean(r.Source)).Append(',')
                .Append(r.Repetition.ToString(Ci)).Append(',').Append(r.Frames.Count.ToString(Ci)).Append(',').Append(D(r.Seconds, "0.###")).Append(',')
                .Append(F(r.Frames.MeanMs)).Append(',').Append(F(r.Frames.P50Ms)).Append(',').Append(F(r.Frames.P95Ms)).Append(',')
                .Append(F(r.Frames.P99Ms)).Append(',').Append(F(r.Frames.MaxMs)).Append(',')
                .Append(D(r.GcBytesPerFrameMean, "0.#")).Append(',').Append(r.GcBytesPerFrameMax.ToString(Ci)).Append(',').Append(r.GcCollections.ToString(Ci)).Append(',')
                .Append(D(r.MainThreadMsMean, "0.###")).Append(',').Append(D(r.DrawCallsMean, "0.#")).Append(',').Append(D(r.DrawCallsMax, "0")).Append(',')
                .Append(D(r.SetPassMean, "0.#")).Append(',')
                .Append(r.OurParticlesMax.ToString(Ci)).Append(',').Append(D(r.OurParticlesMean, "0.#")).Append(',').Append(r.OurDecalsMax.ToString(Ci)).Append(',')
                .Append(r.OurOutlineMax.ToString(Ci)).Append(',').Append(r.OurGraphsMax.ToString(Ci)).Append(',')
                .Append(D(r.MemoryStartMb, "0.0")).Append(',').Append(D(r.MemoryEndMb, "0.0")).Append(',').Append(D(r.ManagedHeapMb, "0.0")).Append(',')
                .Append(D(r.LoadSeconds, "0.00")).Append(',').Append(r.DegradationLevelMax.ToString(Ci)).Append(',')
                .Append(r.Explosions.ToString(Ci)).Append(',').Append(r.Shots.ToString(Ci)).Append(',')
                .Append(Clean(r.Quality)).Append(',').Append(r.ScreenWidth.ToString(Ci)).Append(',').Append(r.ScreenHeight.ToString(Ci)).Append(',')
                .Append(Clean(r.Notes));
            return sb.ToString();
        }

        /// <summary>Lee una fila escrita con <see cref="ToCsvRow"/> según <paramref name="header"/>. false si no se puede.</summary>
        public static bool TryParseCsvRow(string header, string row, out PerfRun run)
        {
            run = null;
            if (string.IsNullOrEmpty(header) || string.IsNullOrEmpty(row))
            {
                return false;
            }

            string[] names = header.Trim().Split(',');
            string[] cells = row.Trim().Split(',');
            if (cells.Length != names.Length)
            {
                return false;
            }

            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            for (int i = 0; i < names.Length; i++)
            {
                map[names[i]] = cells[i];
            }

            if (!map.ContainsKey("p95_ms") || !map.ContainsKey("cuadros"))
            {
                return false;
            }

            var r = new PerfRun
            {
                Segment = S(map, "segmento"),
                Mode = S(map, "modo"),
                Source = S(map, "origen"),
                Repetition = I(map, "repeticion", 1),
                Seconds = Dbl(map, "segundos", 0d),
                Frames = new FrameStats(I(map, "cuadros", 0), Flt(map, "media_ms"), Flt(map, "p50_ms"), Flt(map, "p95_ms"), Flt(map, "p99_ms"), Flt(map, "max_ms")),
                GcBytesPerFrameMean = Dbl(map, "gc_media_b", -1d),
                GcBytesPerFrameMax = (long)Dbl(map, "gc_max_b", -1d),
                GcCollections = I(map, "gc_recolecciones", -1),
                MainThreadMsMean = Dbl(map, "hilo_principal_ms", -1d),
                DrawCallsMean = Dbl(map, "draw_calls_media", -1d),
                DrawCallsMax = Dbl(map, "draw_calls_max", -1d),
                SetPassMean = Dbl(map, "setpass_media", -1d),
                OurParticlesMax = I(map, "particulas_max", 0),
                OurParticlesMean = Dbl(map, "particulas_media", 0d),
                OurDecalsMax = I(map, "calcomanias_max", 0),
                OurOutlineMax = I(map, "outline_max", 0),
                OurGraphsMax = I(map, "grafos_max", 0),
                MemoryStartMb = Dbl(map, "memoria_inicio_mb", -1d),
                MemoryEndMb = Dbl(map, "memoria_fin_mb", -1d),
                ManagedHeapMb = Dbl(map, "heap_mb", -1d),
                LoadSeconds = Dbl(map, "carga_s", -1d),
                DegradationLevelMax = I(map, "degradacion_max", 0),
                Explosions = I(map, "explosiones", 0),
                Shots = I(map, "disparos", 0),
                Quality = S(map, "calidad"),
                ScreenWidth = I(map, "ancho", 0),
                ScreenHeight = I(map, "alto", 0),
                Notes = S(map, "notas"),
            };
            run = r;
            return true;
        }

        /// <summary>CSV de cuadros: "cuadro,ms".</summary>
        public static string FramesCsv(float[] samplesMs, int count)
        {
            var sb = new StringBuilder(count * 10 + 16);
            sb.Append("cuadro,ms\n");
            if (samplesMs != null)
            {
                int n = Math.Min(count, samplesMs.Length);
                for (int i = 0; i < n; i++)
                {
                    sb.Append(i.ToString(Ci)).Append(',').Append(samplesMs[i].ToString("0.###", Ci)).Append('\n');
                }
            }

            return sb.ToString();
        }

        /// <summary>Una corrida como objeto JSON.</summary>
        public static string RunToJson(PerfRun r)
        {
            var sb = new StringBuilder(1024);
            AppendRun(sb, r, "  ");
            return sb.ToString();
        }

        /// <summary>Informe JSON: corridas y veredictos por tramo, con el presupuesto usado.</summary>
        public static string ReportToJson(string title, PerformanceBudget budget, IReadOnlyList<PerfRun> runs, IReadOnlyList<BudgetVerdict> verdicts)
        {
            var sb = new StringBuilder(4096);
            sb.Append("{\n  \"titulo\": ").Append(Q(title)).Append(",\n");
            if (budget != null)
            {
                sb.Append("  \"presupuesto\": { \"nombre\": ").Append(Q(budget.Name))
                    .Append(", \"p95_relativo\": ").Append(F(budget.P95RelativeMax))
                    .Append(", \"p95_absoluto_ms\": ").Append(F(budget.P95AbsoluteMaxMs))
                    .Append(", \"p99_relativo\": ").Append(F(budget.P99RelativeMax))
                    .Append(", \"memoria_extra_mb\": ").Append(F(budget.ExtraMemoryMb))
                    .Append(", \"carga_extra_s\": ").Append(F(budget.ExtraLoadSeconds)).Append(" },\n");
            }

            bool passed = true;
            if (verdicts != null)
            {
                for (int i = 0; i < verdicts.Count; i++)
                {
                    passed &= verdicts[i] != null && verdicts[i].Passed;
                }
            }

            sb.Append("  \"cumple\": ").Append(verdicts != null && verdicts.Count > 0 && passed ? "true" : "false").Append(",\n");
            sb.Append("  \"corridas\": [");
            if (runs != null)
            {
                for (int i = 0; i < runs.Count; i++)
                {
                    sb.Append(i == 0 ? "\n" : ",\n");
                    AppendRun(sb, runs[i], "    ");
                }
            }

            sb.Append("\n  ],\n  \"veredictos\": [");
            if (verdicts != null)
            {
                for (int i = 0; i < verdicts.Count; i++)
                {
                    BudgetVerdict v = verdicts[i];
                    if (v == null)
                    {
                        continue;
                    }

                    sb.Append(i == 0 ? "\n" : ",\n");
                    sb.Append("    { \"segmento\": ").Append(Q(v.Segment)).Append(", \"cumple\": ").Append(v.Passed ? "true" : "false").Append(", \"criterios\": [");
                    for (int c = 0; c < v.Checks.Count; c++)
                    {
                        BudgetCheck k = v.Checks[c];
                        sb.Append(c == 0 ? " " : ", ").Append("{ \"id\": ").Append(Q(k.Id)).Append(", \"ok\": ").Append(k.Ok ? "true" : "false")
                            .Append(", \"informativo\": ").Append(k.Informative ? "true" : "false").Append(", \"detalle\": ").Append(Q(k.Detail)).Append(" }");
                    }

                    sb.Append(" ] }");
                }
            }

            sb.Append("\n  ]\n}\n");
            return sb.ToString();
        }

        /// <summary>Texto JSON entre comillas, con los escapes mínimos.</summary>
        public static string Q(string s)
        {
            if (s == null)
            {
                return "null";
            }

            var sb = new StringBuilder(s.Length + 2);
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                        {
                            sb.Append("\\u").Append(((int)c).ToString("x4", Ci));
                        }
                        else
                        {
                            sb.Append(c);
                        }

                        break;
                }
            }

            return sb.Append('"').ToString();
        }

        private static void AppendRun(StringBuilder sb, PerfRun r, string indent)
        {
            if (r == null)
            {
                sb.Append(indent).Append("null");
                return;
            }

            sb.Append(indent).Append("{ \"segmento\": ").Append(Q(r.Segment)).Append(", \"modo\": ").Append(Q(r.Mode)).Append(", \"origen\": ").Append(Q(r.Source))
                .Append(", \"repeticion\": ").Append(r.Repetition.ToString(Ci)).Append(", \"segundos\": ").Append(D(r.Seconds, "0.###"))
                .Append(",\n").Append(indent).Append("  \"cuadros\": { \"n\": ").Append(r.Frames.Count.ToString(Ci)).Append(", \"media_ms\": ").Append(F(r.Frames.MeanMs))
                .Append(", \"p50_ms\": ").Append(F(r.Frames.P50Ms)).Append(", \"p95_ms\": ").Append(F(r.Frames.P95Ms)).Append(", \"p99_ms\": ").Append(F(r.Frames.P99Ms))
                .Append(", \"max_ms\": ").Append(F(r.Frames.MaxMs)).Append(" },\n")
                .Append(indent).Append("  \"gc\": { \"media_b\": ").Append(D(r.GcBytesPerFrameMean, "0.#")).Append(", \"max_b\": ").Append(r.GcBytesPerFrameMax.ToString(Ci))
                .Append(", \"recolecciones\": ").Append(r.GcCollections.ToString(Ci)).Append(" },\n")
                .Append(indent).Append("  \"render\": { \"hilo_principal_ms\": ").Append(D(r.MainThreadMsMean, "0.###")).Append(", \"draw_calls_media\": ").Append(D(r.DrawCallsMean, "0.#"))
                .Append(", \"draw_calls_max\": ").Append(D(r.DrawCallsMax, "0")).Append(", \"setpass_media\": ").Append(D(r.SetPassMean, "0.#")).Append(" },\n")
                .Append(indent).Append("  \"nuestro\": { \"particulas_max\": ").Append(r.OurParticlesMax.ToString(Ci)).Append(", \"particulas_media\": ").Append(D(r.OurParticlesMean, "0.#"))
                .Append(", \"calcomanias_max\": ").Append(r.OurDecalsMax.ToString(Ci)).Append(", \"outline_max\": ").Append(r.OurOutlineMax.ToString(Ci))
                .Append(", \"grafos_max\": ").Append(r.OurGraphsMax.ToString(Ci)).Append(", \"degradacion_max\": ").Append(r.DegradationLevelMax.ToString(Ci)).Append(" },\n")
                .Append(indent).Append("  \"memoria\": { \"inicio_mb\": ").Append(D(r.MemoryStartMb, "0.0")).Append(", \"fin_mb\": ").Append(D(r.MemoryEndMb, "0.0"))
                .Append(", \"heap_mb\": ").Append(D(r.ManagedHeapMb, "0.0")).Append(" }, \"carga_s\": ").Append(D(r.LoadSeconds, "0.00"))
                .Append(",\n").Append(indent).Append("  \"carga_provocada\": { \"explosiones\": ").Append(r.Explosions.ToString(Ci)).Append(", \"disparos\": ").Append(r.Shots.ToString(Ci))
                .Append(" }, \"calidad\": ").Append(Q(r.Quality)).Append(", \"resolucion\": ").Append(Q(r.ScreenWidth.ToString(Ci) + "x" + r.ScreenHeight.ToString(Ci)))
                .Append(", \"notas\": ").Append(Q(r.Notes)).Append(" }");
        }

        private static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            return s.Replace(',', ';').Replace('"', '\'').Replace('\n', ' ').Replace('\r', ' ');
        }

        private static string F(float v) => float.IsNaN(v) || float.IsInfinity(v) ? "-1" : v.ToString("0.###", Ci);

        private static string D(double v, string format) => double.IsNaN(v) || double.IsInfinity(v) ? "-1" : v.ToString(format, Ci);

        private static string S(Dictionary<string, string> map, string key) => map.TryGetValue(key, out string v) ? v : string.Empty;

        private static int I(Dictionary<string, string> map, string key, int fallback)
        {
            return map.TryGetValue(key, out string v) && int.TryParse(v, NumberStyles.Integer, Ci, out int n) ? n : fallback;
        }

        private static double Dbl(Dictionary<string, string> map, string key, double fallback)
        {
            return map.TryGetValue(key, out string v) && double.TryParse(v, NumberStyles.Float, Ci, out double d) ? d : fallback;
        }

        private static float Flt(Dictionary<string, string> map, string key) => (float)Dbl(map, key, 0d);
    }
}
