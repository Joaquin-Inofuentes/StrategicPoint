// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Alta de un objetivo con contorno estilo L4D2 (lo escucha OutlineModel).</summary>
    public readonly struct OutlineTargetRegistered : IDomainCommand
    {
        /// <summary>Entidad con contorno.</summary>
        public readonly EntityId Id;

        /// <summary>Categoría (decide el color).</summary>
        public readonly OutlineCategory Category;

        /// <summary>Prioridad: si dos contornos compiten, gana el mayor.</summary>
        public readonly int Priority;

        public OutlineTargetRegistered(EntityId id, OutlineCategory category, int priority)
        {
            Id = id;
            Category = category;
            Priority = priority;
        }
    }
}
