// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Anota el tipo de cada mensaje que despacha un bus (evento <see cref="IBusDiagnostics.Published"/>), en orden.
    /// No guarda los valores: para eso, suscribirse al cue en el test. <see cref="Dispose"/> deja de escuchar.
    /// </summary>
    public sealed class CueSpy : IDisposable
    {
        private readonly IBusDiagnostics _bus;
        private readonly List<Type> _published = new List<Type>();
        private bool _disposed;

        public CueSpy(IBusDiagnostics bus)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _bus.Published += OnPublished;
        }

        /// <summary>Tipos despachados desde la creación o el último <see cref="Clear"/>, en orden.</summary>
        public IReadOnlyList<Type> Published => _published;

        /// <summary>Cuántas veces se despachó un <typeparamref name="T"/>.</summary>
        public int Count<T>()
        {
            int count = 0;
            for (int i = 0; i < _published.Count; i++)
            {
                if (_published[i] == typeof(T))
                {
                    count++;
                }
            }

            return count;
        }

        public void Clear()
        {
            _published.Clear();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _bus.Published -= OnPublished;
        }

        private void OnPublished(Type type)
        {
            _published.Add(type);
        }
    }
}
