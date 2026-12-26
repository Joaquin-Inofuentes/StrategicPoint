// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Contorno de una entidad (SH-EL-01).</summary>
    public readonly struct OutlineStateCue : ICue
    {
        /// <summary>Entidad a la que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Categoría (decide el color).</summary>
        public readonly OutlineCategory Category;

        /// <summary>true = dibujar el contorno.</summary>
        public readonly bool Enabled;

        /// <summary>Realce (0..1).</summary>
        public readonly float Boost01;

        public OutlineStateCue(EntityId target, OutlineCategory category, bool enabled, float boost01)
        {
            Target = target;
            Category = category;
            Enabled = enabled;
            Boost01 = boost01;
        }
    }
}
