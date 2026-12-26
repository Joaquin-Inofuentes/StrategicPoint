// VFXFinal · WP-15 · contrato v1
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Lista de <see cref="ITickable"/> de un ámbito. <see cref="Tick"/> los llama en orden de alta, sobre una foto del
    /// arreglo: agregar o quitar durante un Tick rige desde el Tick siguiente. Una excepción de un tickable se
    /// registra con <c>ILog.Error</c> y no corta a los demás. <see cref="Tick"/> no asigna memoria.
    /// </summary>
    public sealed class TickRegistry : ITickable
    {
        private readonly ILog _log;
        private ITickable[] _items = Array.Empty<ITickable>();

        public TickRegistry(ILog log)
        {
            _log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public int Count => _items.Length;

        /// <summary>Agrega (agregar dos veces el mismo no lo duplica).</summary>
        public void Add(ITickable tickable)
        {
            if (tickable == null)
            {
                throw new ArgumentNullException(nameof(tickable));
            }

            if (Array.IndexOf(_items, tickable) >= 0)
            {
                return;
            }

            ITickable[] next = new ITickable[_items.Length + 1];
            Array.Copy(_items, next, _items.Length);
            next[_items.Length] = tickable;
            _items = next;
        }

        /// <summary>Quita (si no estaba, no hace nada).</summary>
        public bool Remove(ITickable tickable)
        {
            int index = Array.IndexOf(_items, tickable);
            if (index < 0)
            {
                return false;
            }

            ITickable[] next = new ITickable[_items.Length - 1];
            Array.Copy(_items, 0, next, 0, index);
            Array.Copy(_items, index + 1, next, index, _items.Length - index - 1);
            _items = next;
            return true;
        }

        public void Clear()
        {
            _items = Array.Empty<ITickable>();
        }

        public void Tick(float deltaTime)
        {
            ITickable[] snapshot = _items;
            for (int i = 0; i < snapshot.Length; i++)
            {
                try
                {
                    snapshot[i].Tick(deltaTime);
                }
                catch (Exception exception)
                {
                    _log.Error("TickRegistry: " + snapshot[i].GetType().Name + ".Tick lanzó una excepción; se sigue con los demás. " + exception);
                }
            }
        }
    }
}
