// VFXFinal · WP-15 · contrato v1
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// Puertos de un ámbito, por tipo exacto. Registrar dos veces el mismo tipo es un error de configuración y lanza
    /// <see cref="InvalidOperationException"/>; pedir uno que falta con <see cref="Get{T}"/> también.
    /// </summary>
    public sealed class PortRegistry : IPortRegistry
    {
        private readonly Dictionary<Type, object> _ports = new Dictionary<Type, object>();

        /// <summary>Cantidad de puertos registrados.</summary>
        public int Count => _ports.Count;

        public void Register<T>(T implementation) where T : class
        {
            if (implementation == null)
            {
                throw new ArgumentNullException(nameof(implementation), "PortRegistry: no se puede registrar null como " + typeof(T).Name + ".");
            }

            if (_ports.ContainsKey(typeof(T)))
            {
                throw new InvalidOperationException("PortRegistry: el puerto " + typeof(T).Name + " ya estaba registrado.");
            }

            _ports.Add(typeof(T), implementation);
        }

        /// <summary>El puerto de ese tipo; lanza <see cref="InvalidOperationException"/> si no se registró.</summary>
        public T Get<T>() where T : class
        {
            if (TryGet(out T port))
            {
                return port;
            }

            throw new InvalidOperationException("Falta el puerto " + typeof(T).FullName
                + ": ningún proveedor de puertos lo registró (PortsProviderBehaviour/IPortSource del ámbito).");
        }

        public bool TryGet<T>(out T port) where T : class
        {
            if (_ports.TryGetValue(typeof(T), out object value))
            {
                port = (T)value;
                return true;
            }

            port = null;
            return false;
        }

        /// <summary>true si hay un puerto de ese tipo.</summary>
        public bool Contains<T>() where T : class
        {
            return _ports.ContainsKey(typeof(T));
        }
    }
}
