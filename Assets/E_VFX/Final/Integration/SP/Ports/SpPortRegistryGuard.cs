// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Envoltura del registro de puertos del ámbito: deja pasar el primer registro de cada tipo y descarta (con aviso)
    /// los repetidos. <c>PortRegistry</c> lanza ante un tipo repetido y eso tiraría el armado entero del ámbito; acá un
    /// proveedor agregado por un check no puede romper la escena del juego. Registra por el tipo exacto pedido.
    /// </summary>
    public sealed class SpPortRegistryGuard : IPortRegistry
    {
        private readonly IPortRegistry _inner;
        private readonly HashSet<Type> _registered = new HashSet<Type>();
        private readonly List<string> _skipped = new List<string>();

        public SpPortRegistryGuard(IPortRegistry inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        /// <summary>Tipos que se descartaron por repetidos (para el registro).</summary>
        public IReadOnlyList<string> Skipped => _skipped;

        /// <summary>true si ya se registró un puerto de ese tipo.</summary>
        public bool Contains<T>() where T : class => _registered.Contains(typeof(T));

        public void Register<T>(T implementation) where T : class
        {
            if (implementation == null)
            {
                return;
            }

            if (!_registered.Add(typeof(T)))
            {
                _skipped.Add(typeof(T).Name);
                return;
            }

            _inner.Register(implementation);
        }
    }
}
