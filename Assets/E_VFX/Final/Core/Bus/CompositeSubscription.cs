// VFXFinal · WP-10 · contrato v1
using System;
using System.Runtime.ExceptionServices;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Agrupa suscripciones para darlas de baja juntas. <see cref="Dispose"/> las libera en orden inverso al de
    /// alta y deja el grupo vacío y reutilizable: una vista que se desenlaza y se vuelve a enlazar (pool, loop del
    /// showcase) usa el mismo grupo. Llamar a Dispose con el grupo vacío no hace nada.
    /// </summary>
    public sealed class CompositeSubscription : IDisposable
    {
        private ISubscription[] _items = Array.Empty<ISubscription>();
        private int _count;

        /// <summary>Suscripciones agregadas y todavía no liberadas por este grupo.</summary>
        public int Count => _count;

        public void Add(ISubscription subscription)
        {
            if (subscription == null)
            {
                throw new ArgumentNullException(nameof(subscription));
            }

            if (_count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length == 0 ? 4 : _items.Length * 2);
            }

            _items[_count] = subscription;
            _count++;
        }

        /// <summary>
        /// Libera todas, en orden inverso. Si alguna lanza, igual libera las demás y al final relanza la primera
        /// excepción.
        /// </summary>
        public void Dispose()
        {
            ExceptionDispatchInfo first = null;
            while (_count > 0)
            {
                _count--;
                ISubscription item = _items[_count];
                _items[_count] = null;
                try
                {
                    item.Dispose();
                }
                catch (Exception exception)
                {
                    if (first == null)
                    {
                        first = ExceptionDispatchInfo.Capture(exception);
                    }
                }
            }

            first?.Throw();
        }
    }
}
