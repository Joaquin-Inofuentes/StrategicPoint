// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Mismo presupuesto que <see cref="OutlineBudget.Select"/> (prioridad mayor primero, después distancia menor, a
    /// igualdad el orden de llegada; hasta <c>maxTargets</c> dentro de <c>maxDistance</c>) pero en O(n·log k) en lugar de
    /// O(n²): descarta primero los que están lejos y guarda los k mejores en un montículo acotado. Pensado para muchos
    /// actores (WP-25 registra soldados, armas, munición y vehículos: cientos de candidatos en la Ciudad), donde la
    /// inserción de <see cref="OutlineBudget"/> recorre n²/4 comparaciones por cuadro. Puro y sin asignaciones: los
    /// buffers los da el llamador, como en <see cref="OutlineBudget"/>.
    /// <para>Elige exactamente el mismo conjunto que <see cref="OutlineBudget.Select"/> cuando ninguna distancia es NaN
    /// (lo prueban <c>OutlineBudgetTopKTests</c> con miles de casos al azar). Con NaN, éste es el correcto: la inserción
    /// original deja que un candidato con distancia NaN "tape" a uno mejor de la misma prioridad.</para>
    /// </summary>
    public static class OutlineBudgetTopK
    {
        /// <summary>
        /// Marca en <paramref name="selected"/> los elegidos entre los primeros <paramref name="count"/> candidatos y
        /// devuelve cuántos son. <paramref name="heap"/> es un buffer de trabajo del mismo largo (se usan los primeros
        /// <c>min(maxTargets, count)</c>).
        /// </summary>
        public static int Select(int[] priorities, float[] distances, int count, int maxTargets, float maxDistance, bool[] selected, int[] heap)
        {
            if (count <= 0)
            {
                return 0;
            }

            for (int i = 0; i < count; i++)
            {
                selected[i] = false;
            }

            int limit = maxTargets > 0 ? maxTargets : 0;
            if (limit == 0)
            {
                return 0;
            }

            // Montículo de máximos según "peor": en la raíz, el peor de los k guardados.
            int size = 0;
            for (int i = 0; i < count; i++)
            {
                float d = distances[i];
                if (float.IsNaN(d) || d > maxDistance)
                {
                    continue;
                }

                if (size < limit)
                {
                    heap[size] = i;
                    SiftUp(heap, size, priorities, distances);
                    size++;
                }
                else if (Before(i, heap[0], priorities, distances))
                {
                    heap[0] = i;
                    SiftDown(heap, size, priorities, distances);
                }
            }

            for (int k = 0; k < size; k++)
            {
                selected[heap[k]] = true;
            }

            return size;
        }

        /// <summary>true si <paramref name="a"/> va antes que <paramref name="b"/> (es mejor).</summary>
        private static bool Before(int a, int b, int[] priorities, float[] distances)
        {
            if (priorities[a] != priorities[b])
            {
                return priorities[a] > priorities[b];
            }

            if (distances[a] != distances[b])
            {
                return distances[a] < distances[b];
            }

            return a < b;   // la inserción original es estable: a igualdad gana el que llegó primero
        }

        private static void SiftUp(int[] heap, int index, int[] priorities, float[] distances)
        {
            while (index > 0)
            {
                int parent = (index - 1) >> 1;
                if (!Before(heap[parent], heap[index], priorities, distances))
                {
                    return;   // el padre ya es peor o igual: montículo válido
                }

                int t = heap[parent];
                heap[parent] = heap[index];
                heap[index] = t;
                index = parent;
            }
        }

        private static void SiftDown(int[] heap, int size, int[] priorities, float[] distances)
        {
            int index = 0;
            while (true)
            {
                int left = index * 2 + 1;
                if (left >= size)
                {
                    return;
                }

                int worst = left;
                int right = left + 1;
                if (right < size && Before(heap[left], heap[right], priorities, distances))
                {
                    worst = right;
                }

                if (!Before(heap[index], heap[worst], priorities, distances))
                {
                    return;
                }

                int t = heap[index];
                heap[index] = heap[worst];
                heap[worst] = t;
                index = worst;
            }
        }
    }
}
