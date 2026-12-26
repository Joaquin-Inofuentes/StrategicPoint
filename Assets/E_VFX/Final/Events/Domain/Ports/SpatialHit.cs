// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>Resultado de una consulta de esfera de <see cref="ISpatialQuery"/>.</summary>
    public readonly struct SpatialHit
    {
        /// <summary>Entidad encontrada.</summary>
        public readonly EntityId Id;

        /// <summary>Tipo de la entidad.</summary>
        public readonly EntityKind Kind;

        /// <summary>Posición de la entidad (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Distancia al centro de la consulta.</summary>
        public readonly float Distance;

        public SpatialHit(EntityId id, EntityKind kind, Vector3 position, float distance)
        {
            Id = id;
            Kind = kind;
            Position = position;
            Distance = distance;
        }
    }
}
