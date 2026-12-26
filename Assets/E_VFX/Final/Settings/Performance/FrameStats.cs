// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Resumen del tiempo de cuadro de una corrida, en milisegundos: cantidad de cuadros válidos, media, p50, p95, p99 y
    /// máximo. Percentil por rango más cercano (el índice ⌈p·n⌉ − 1 de los cuadros ordenados), igual que
    /// <c>BancoDeRafagas</c> de StrategicPoint. Lo arma <see cref="FrameStatsCalculator"/>.
    /// </summary>
    public readonly struct FrameStats
    {
        public readonly int Count;
        public readonly float MeanMs;
        public readonly float P50Ms;
        public readonly float P95Ms;
        public readonly float P99Ms;
        public readonly float MaxMs;

        public FrameStats(int count, float meanMs, float p50Ms, float p95Ms, float p99Ms, float maxMs)
        {
            Count = count;
            MeanMs = meanMs;
            P50Ms = p50Ms;
            P95Ms = p95Ms;
            P99Ms = p99Ms;
            MaxMs = maxMs;
        }

        /// <summary>true si hay al menos un cuadro.</summary>
        public bool HasData => Count > 0;

        public override string ToString()
        {
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            return Count + " cuadros, media " + MeanMs.ToString("0.00", ci) + " ms, p50 " + P50Ms.ToString("0.00", ci) + ", p95 "
                + P95Ms.ToString("0.00", ci) + ", p99 " + P99Ms.ToString("0.00", ci) + ", máx " + MaxMs.ToString("0.00", ci);
        }
    }
}
