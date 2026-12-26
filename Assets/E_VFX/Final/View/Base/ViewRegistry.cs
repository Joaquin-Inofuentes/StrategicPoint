// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Implementación de <see cref="IViewRegistry"/> del ámbito: una lista por tipo, en un diccionario de la
    /// instancia (nada estático). <see cref="All{T}"/> no asigna memoria una vez creada la lista de ese tipo.
    /// </summary>
    public sealed class ViewRegistry : IViewRegistry
    {
        private readonly Dictionary<Type, IList> _lists = new Dictionary<Type, IList>();

        public ViewRegistry()
        {
        }

        public void Register<T>(T item) where T : class
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            List<T> list = ListOf<T>(true);
            if (!list.Contains(item))
            {
                list.Add(item);
            }
        }

        public void Unregister<T>(T item) where T : class
        {
            if (item == null)
            {
                return;
            }

            ListOf<T>(false)?.Remove(item);
        }

        public IReadOnlyList<T> All<T>() where T : class
        {
            return ListOf<T>(true);
        }

        /// <summary>Cantidad de registrados con ese tipo.</summary>
        public int Count<T>() where T : class
        {
            List<T> list = ListOf<T>(false);
            return list == null ? 0 : list.Count;
        }

        /// <summary>Vacía todas las listas (al cerrar el ámbito). Las listas que devolvió <see cref="All{T}"/> siguen válidas, vacías.</summary>
        public void Clear()
        {
            foreach (KeyValuePair<Type, IList> pair in _lists)
            {
                pair.Value.Clear();
            }
        }

        private List<T> ListOf<T>(bool create) where T : class
        {
            if (_lists.TryGetValue(typeof(T), out IList existing))
            {
                return (List<T>)existing;
            }

            if (!create)
            {
                return null;
            }

            var list = new List<T>();
            _lists.Add(typeof(T), list);
            return list;
        }
    }
}
