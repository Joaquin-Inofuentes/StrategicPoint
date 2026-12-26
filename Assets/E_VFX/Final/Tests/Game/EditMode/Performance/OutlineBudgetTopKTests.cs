// VFXFinal · WP-29 · contrato v2-SP
using System;
using System.Diagnostics;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Performance
{
    /// <summary>
    /// Rendimiento del outline con muchos actores: <see cref="OutlineBudgetTopK"/> elige el mismo conjunto que
    /// <see cref="OutlineBudget.Select"/> (Fase 1) en miles de casos al azar, sin asignar, y escala mejor con cientos de
    /// candidatos. La medición de tiempos es informativa (se escribe en el resultado); el criterio duro es la equivalencia y
    /// la cero asignación, más una cota floja (TopK no más lento que la inserción con 1000 candidatos).
    /// </summary>
    [Category("WP29")]
    public sealed class OutlineBudgetTopKTests
    {
        private static void Fill(Random rnd, int n, int[] pri, float[] dist, bool ties)
        {
            for (int i = 0; i < n; i++)
            {
                pri[i] = rnd.Next(1, 7);
                dist[i] = ties ? rnd.Next(0, 12) * 10f : (float)(rnd.NextDouble() * 150d);
            }
        }

        [Test]
        public void SameSelection_AsInsertionBudget_OnRandomCases()
        {
            var rnd = new Random(2929);
            const int Max = 300;
            var pri = new int[Max];
            var dist = new float[Max];
            var selA = new bool[Max];
            var selB = new bool[Max];
            var order = new int[Max];
            var heap = new int[Max];
            for (int c = 0; c < 3000; c++)
            {
                int n = rnd.Next(0, Max + 1);
                int k = rnd.Next(0, 40);
                float maxDistance = rnd.Next(0, 4) == 0 ? float.PositiveInfinity : (float)(rnd.NextDouble() * 160d);
                Fill(rnd, n, pri, dist, c % 3 == 0);

                int a = OutlineBudget.Select(pri, dist, n, k, maxDistance, selA, order);
                int b = OutlineBudgetTopK.Select(pri, dist, n, k, maxDistance, selB, heap);

                Assert.That(b, Is.EqualTo(a), "caso " + c + ": cantidad (n " + n + ", k " + k + ")");
                for (int i = 0; i < n; i++)
                {
                    Assert.That(selB[i], Is.EqualTo(selA[i]), "caso " + c + ": candidato " + i);
                }
            }
        }

        [Test]
        public void EdgeCases()
        {
            var pri = new[] { 3, 3, 3 };
            var dist = new[] { 5f, 5f, 5f };
            var sel = new bool[3];
            var heap = new int[3];

            Assert.That(OutlineBudgetTopK.Select(pri, dist, 0, 2, 100f, sel, heap), Is.EqualTo(0));
            Assert.That(OutlineBudgetTopK.Select(pri, dist, 3, 0, 100f, sel, heap), Is.EqualTo(0));
            Assert.That(OutlineBudgetTopK.Select(pri, dist, 3, 2, 100f, sel, heap), Is.EqualTo(2));
            Assert.That(sel, Is.EqualTo(new[] { true, true, false }), "a igualdad gana el orden de llegada");
            Assert.That(OutlineBudgetTopK.Select(pri, dist, 3, 2, 4f, sel, heap), Is.EqualTo(0), "todos lejos");
        }

        [Test]
        public void NaNDistance_NeverBlocksABetterCandidate()
        {
            // Misma prioridad: [5 m, NaN, 3 m] con cupo 1 → el de 3 m (la inserción original elige el de 5 m).
            var pri = new[] { 2, 2, 2 };
            var dist = new[] { 5f, float.NaN, 3f };
            var sel = new bool[3];
            var heap = new int[3];

            Assert.That(OutlineBudgetTopK.Select(pri, dist, 3, 1, 100f, sel, heap), Is.EqualTo(1));
            Assert.That(sel, Is.EqualTo(new[] { false, false, true }));
        }

        [Test]
        public void DoesNotAllocate()
        {
            var rnd = new Random(7);
            const int N = 1000;
            var pri = new int[N];
            var dist = new float[N];
            var sel = new bool[N];
            var heap = new int[N];
            Fill(rnd, N, pri, dist, false);
            OutlineBudgetTopK.Select(pri, dist, N, 24, 100f, sel, heap);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int k = 0; k < 50; k++)
            {
                OutlineBudgetTopK.Select(pri, dist, N, 24, 100f, sel, heap);
            }

            Assert.That(GC.GetAllocatedBytesForCurrentThread() - before, Is.EqualTo(0));
        }

        [Test]
        public void ScalesBetter_WithManyActors_Informative()
        {
            var rnd = new Random(11);
            var report = new System.Text.StringBuilder();
            double ratioAt1000 = 0d;
            foreach (int n in new[] { 24, 100, 300, 1000 })
            {
                var pri = new int[n];
                var dist = new float[n];
                var sel = new bool[n];
                var work = new int[n];
                Fill(rnd, n, pri, dist, false);
                int reps = Math.Max(20, 20000 / n);
                double insertion = Time(() => OutlineBudget.Select(pri, dist, n, 24, 120f, sel, work), reps);
                double topK = Time(() => OutlineBudgetTopK.Select(pri, dist, n, 24, 120f, sel, work), reps);
                report.Append("n=").Append(n).Append(": inserción ").Append(insertion.ToString("0.000")).Append(" µs, top-k ")
                    .Append(topK.ToString("0.000")).Append(" µs; ");
                if (n == 1000)
                {
                    ratioAt1000 = topK / Math.Max(1e-9, insertion);
                }
            }

            Console.WriteLine("OutlineBudget por llamada: " + report);
            Assert.That(ratioAt1000, Is.LessThan(1.0d), "con 1000 candidatos top-k debería ganarle a la inserción: " + report);
        }

        private static double Time(Action action, int reps)
        {
            action();
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < reps; i++)
            {
                action();
            }

            sw.Stop();
            return sw.Elapsed.TotalMilliseconds * 1000d / reps;
        }
    }
}
