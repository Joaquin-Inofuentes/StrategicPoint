// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Estado del contorno de una entidad (lo publica OutlineModel).</summary>
    public readonly struct OutlineStateChanged : IDomainEvent
    {
        /// <summary>Entidad.</summary>
        public readonly EntityId Id;

        /// <summary>Categoría.</summary>
        public readonly OutlineCategory Category;

        /// <summary>true = el contorno se dibuja.</summary>
        public readonly bool Enabled;

        /// <summary>Realce: 0 o 1.</summary>
        public readonly float Boost01;

        public OutlineStateChanged(EntityId id, OutlineCategory category, bool enabled, float boost01)
        {
            Id = id;
            Category = category;
            Enabled = enabled;
            Boost01 = boost01;
        }
    }
}
