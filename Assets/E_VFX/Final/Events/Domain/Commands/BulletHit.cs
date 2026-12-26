// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Impacto de bala ya resuelto por el motor (Fase 2: lo publica el adaptador del legacy).</summary>
    public readonly struct BulletHit : IDomainCommand
    {
        /// <summary>Punto de impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Normal de la superficie impactada.</summary>
        public readonly Vector3 Normal;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        /// <summary>Entidad impactada; None si fue escenario.</summary>
        public readonly EntityId Target;

        /// <summary>Dirección de la bala (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Daño del impacto.</summary>
        public readonly float Damage;

        public BulletHit(
            Vector3 point,
            Vector3 normal,
            SurfaceKind surface,
            EntityId target,
            Vector3 direction,
            float damage)
        {
            Point = point;
            Normal = normal;
            Surface = surface;
            Target = target;
            Direction = direction;
            Damage = damage;
        }
    }
}
