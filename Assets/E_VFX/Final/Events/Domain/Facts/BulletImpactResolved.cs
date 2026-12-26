// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Impacto de bala resuelto (por raycast en el showcase o desde el legacy en Fase 2).</summary>
    public readonly struct BulletImpactResolved : IDomainEvent
    {
        /// <summary>Punto de impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Normal de la superficie.</summary>
        public readonly Vector3 Normal;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        /// <summary>Entidad impactada; None si fue escenario.</summary>
        public readonly EntityId Target;

        /// <summary>Dirección de la bala (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        public BulletImpactResolved(
            Vector3 point,
            Vector3 normal,
            SurfaceKind surface,
            EntityId target,
            Vector3 direction)
        {
            Point = point;
            Normal = normal;
            Surface = surface;
            Target = target;
            Direction = direction;
        }
    }
}
