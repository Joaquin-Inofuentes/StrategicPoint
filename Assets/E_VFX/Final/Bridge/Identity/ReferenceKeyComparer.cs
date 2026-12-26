// VFXFinal · WP-12 · contrato v2-SP
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Compara por referencia, sin pasar por <c>Equals</c> ni por el operador == de los objetos del motor (que dice
    /// "igual a null" cuando el objeto ya se destruyó). No se usa <c>GetInstanceID</c> (anexo D SP, 4.2).
    /// </summary>
    internal sealed class ReferenceKeyComparer<T> : IEqualityComparer<T> where T : class
    {
        public bool Equals(T x, T y)
        {
            return ReferenceEquals(x, y);
        }

        public int GetHashCode(T obj)
        {
            return RuntimeHelpers.GetHashCode(obj);
        }
    }
}
