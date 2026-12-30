using System;
using System.Collections.Generic;

namespace SP.Efectos
{
    // Pool de tope fijo para todo SP.Efectos. Al llenarse recicla el mas viejo: el tope es real. Despues de llenarse
    // Pedir/Devolver no asignan memoria (indices en arreglos y una lista enlazada de activos, del mas viejo al mas nuevo).
    public sealed class PoolDeCampo<T> where T : class
    {
        readonly T[] items;
        readonly int[] anterior, siguiente, libres;
        readonly bool[] activo;
        readonly Dictionary<T, int> indice;
        readonly Func<T> crear;
        readonly Action<T> alPedir, alDevolver;
        int creados, nLibres, activos, primero = -1, ultimo = -1;

        public PoolDeCampo(int tope, Func<T> crear, Action<T> alPedir = null, Action<T> alDevolver = null)
        {
            tope = Math.Max(0, tope);
            this.crear = crear ?? throw new ArgumentNullException(nameof(crear));
            this.alPedir = alPedir;
            this.alDevolver = alDevolver;
            items = new T[tope];
            anterior = new int[tope];
            siguiente = new int[tope];
            libres = new int[tope];
            activo = new bool[tope];
            indice = new Dictionary<T, int>(tope);
        }

        public int Tope => items.Length;
        public int Creados => creados;
        public int Activos => activos;

        // null solo si el tope es 0 o la fabrica no pudo crear.
        public T Pedir()
        {
            if (items.Length == 0) return null;
            int i;
            if (nLibres > 0) i = libres[--nLibres];
            else if (creados < items.Length)
            {
                var nuevo = crear();
                if (nuevo == null) return null;
                i = creados++;
                items[i] = nuevo;
                indice[nuevo] = i;
            }
            else
            {
                i = primero;
                Desenlazar(i);
                alDevolver?.Invoke(items[i]);
            }
            Enlazar(i);
            alPedir?.Invoke(items[i]);
            return items[i];
        }

        public bool Devolver(T item)
        {
            if (item == null || !indice.TryGetValue(item, out var i) || !activo[i]) return false;
            Desenlazar(i);
            libres[nLibres++] = i;
            alDevolver?.Invoke(item);
            return true;
        }

        public bool EstaActivo(T item) => item != null && indice.TryGetValue(item, out var i) && activo[i];

        // Recorrido de activos sin asignar (del mas viejo al mas nuevo). Para devolver dentro del bucle, pedir Siguiente antes.
        public T Primero() => primero < 0 ? null : items[primero];
        public T Siguiente(T item) => item != null && indice.TryGetValue(item, out var i) && activo[i] && siguiente[i] >= 0 ? items[siguiente[i]] : null;

        public void DevolverTodos()
        {
            while (primero >= 0) Devolver(items[primero]);
        }

        // Devuelve todo y entrega cada elemento creado a 'destruir'. El pool queda como nuevo.
        public void Vaciar(Action<T> destruir = null)
        {
            DevolverTodos();
            for (int i = 0; i < creados; i++)
            {
                destruir?.Invoke(items[i]);
                items[i] = null;
            }
            indice.Clear();
            creados = nLibres = activos = 0;
            primero = ultimo = -1;
        }

        void Enlazar(int i)
        {
            activo[i] = true;
            anterior[i] = ultimo;
            siguiente[i] = -1;
            if (ultimo >= 0) siguiente[ultimo] = i; else primero = i;
            ultimo = i;
            activos++;
        }

        void Desenlazar(int i)
        {
            activo[i] = false;
            int a = anterior[i], s = siguiente[i];
            if (a >= 0) siguiente[a] = s; else primero = s;
            if (s >= 0) anterior[s] = a; else ultimo = a;
            activos--;
        }
    }
}
