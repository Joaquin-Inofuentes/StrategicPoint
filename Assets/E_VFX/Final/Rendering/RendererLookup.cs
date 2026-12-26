// VFXFinal · WP-P4 · contrato v2-SP
namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Resultado de buscar un renderer por nombre en la lista de un asset de URP (<see cref="RendererIndexResolver"/>).
    /// <see cref="Index"/> es la primera coincidencia (o <see cref="NotFound"/>); <see cref="Matches"/> cuenta cuántas
    /// entradas tienen ese nombre. Sólo una coincidencia única vale como índice resuelto: dos renderers con el mismo
    /// nombre vuelven ambigua la búsqueda y se tratan como "no encontrado".
    /// </summary>
    public readonly struct RendererLookup
    {
        public const int NotFound = -1;

        public RendererLookup(int index, int matches, int count)
        {
            Index = index;
            Matches = matches;
            Count = count;
        }

        /// <summary>Primera posición con el nombre buscado; <see cref="NotFound"/> si no hay ninguna.</summary>
        public int Index { get; }

        /// <summary>Cantidad de entradas con el nombre buscado.</summary>
        public int Matches { get; }

        /// <summary>Largo de la lista donde se buscó (0 si no había asset o lista).</summary>
        public int Count { get; }

        /// <summary>true si hay exactamente una entrada con ese nombre.</summary>
        public bool IsUnique => Matches == 1;

        /// <summary>El índice si la coincidencia es única; si no, <paramref name="fallback"/>.</summary>
        public int IndexOr(int fallback)
        {
            return IsUnique ? Index : fallback;
        }

        public override string ToString()
        {
            return "RendererLookup(índice " + Index + ", coincidencias " + Matches + ", de " + Count + ")";
        }
    }
}
