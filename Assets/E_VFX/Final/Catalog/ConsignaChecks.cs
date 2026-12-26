// VFXFinal · WP-12 · contrato v1
using System;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>
    /// Las 10 consideraciones de la consigna que muestra la ficha. El orden de los campos es el de la ficha
    /// (y el de <see cref="FichaText.CheckLabel"/>): <see cref="Get"/> y <see cref="Set"/> trabajan con ese índice.
    /// </summary>
    [Serializable]
    public struct ConsignaChecks
    {
        /// <summary>Cantidad de consideraciones del checklist.</summary>
        public const int Count = 10;

        public TriState VertexDisplacement, DynamicByCode, CursadaMethod, Trigonometry, VectorOps,
                        Subgraphs, StickyNotes, CleanProperties, PlayerInteraction, OwnAssets;

        /// <summary>Valor del chequeo número <paramref name="index"/> (0 a 9, en el orden de la ficha).</summary>
        public TriState Get(int index)
        {
            switch (index)
            {
                case 0: return VertexDisplacement;
                case 1: return DynamicByCode;
                case 2: return CursadaMethod;
                case 3: return Trigonometry;
                case 4: return VectorOps;
                case 5: return Subgraphs;
                case 6: return StickyNotes;
                case 7: return CleanProperties;
                case 8: return PlayerInteraction;
                case 9: return OwnAssets;
                default: throw new ArgumentOutOfRangeException(nameof(index), index, "El checklist tiene 10 consideraciones (0 a 9).");
            }
        }

        /// <summary>Fija el chequeo número <paramref name="index"/> (0 a 9, en el orden de la ficha).</summary>
        public void Set(int index, TriState value)
        {
            switch (index)
            {
                case 0: VertexDisplacement = value; break;
                case 1: DynamicByCode = value; break;
                case 2: CursadaMethod = value; break;
                case 3: Trigonometry = value; break;
                case 4: VectorOps = value; break;
                case 5: Subgraphs = value; break;
                case 6: StickyNotes = value; break;
                case 7: CleanProperties = value; break;
                case 8: PlayerInteraction = value; break;
                case 9: OwnAssets = value; break;
                default: throw new ArgumentOutOfRangeException(nameof(index), index, "El checklist tiene 10 consideraciones (0 a 9).");
            }
        }

        /// <summary>True si los diez chequeos valen lo mismo en las dos instancias.</summary>
        public bool SameAs(in ConsignaChecks other)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Get(i) != other.Get(i))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
