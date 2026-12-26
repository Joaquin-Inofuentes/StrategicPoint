// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Percentiles y media de tiempos de cuadro sin asignar memoria: el llamador da el arreglo de trabajo (del mismo largo
    /// o mayor). Descarta valores no finitos o no positivos (un cuadro de 0 ms no existe: es un error de medición).
    /// </summary>
    public static class FrameStatsCalculator
    {
        /// <summary>
        /// Resume los primeros <paramref name="count"/> valores de <paramref name="samplesMs"/> usando
        /// <paramref name="scratch"/> para ordenar (no toca <paramref name="samplesMs"/>).
        /// </summary>
        public static FrameStats Compute(float[] samplesMs, int count, float[] scratch)
        {
            if (samplesMs == null || scratch == null || count <= 0)
            {
                return default;
            }

            int n = 0;
            double sum = 0d;
            int limit = Math.Min(count, Math.Min(samplesMs.Length, scratch.Length));
            for (int i = 0; i < limit; i++)
            {
                float v = samplesMs[i];
                if (float.IsNaN(v) || float.IsInfinity(v) || v <= 0f)
                {
                    continue;
                }

                scratch[n++] = v;
                sum += v;
            }

            if (n == 0)
            {
                return default;
            }

            Array.Sort(scratch, 0, n);
            return new FrameStats(n, (float)(sum / n), Percentile(scratch, n, 0.50f), Percentile(scratch, n, 0.95f),
                Percentile(scratch, n, 0.99f), scratch[n - 1]);
        }

        /// <summary>Percentil por rango más cercano sobre los primeros <paramref name="n"/> valores ya ordenados.</summary>
        public static float Percentile(float[] sorted, int n, float p)
        {
            if (sorted == null || n <= 0)
            {
                return 0f;
            }

            // p llega como float (0,99f = 0,990000009...): Mono hace el producto en double y Ceiling(99,0000009) daba un rango
            // de más (p99 de 1..100 = 100 en Unity, 99 en la sombra .NET). Con p redondeado a 6 decimales y el producto en
            // double sale lo mismo en todos los runtimes (G3-06 del Integrador).
            double rank = Math.Round((double)p, 6) * n;
            int index = (int)Math.Ceiling(rank) - 1;
            if (index < 0)
            {
                index = 0;
            }

            if (index > n - 1)
            {
                index = n - 1;
            }

            return sorted[index];
        }
    }
}
