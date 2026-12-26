// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain.Ports
{
    /// <summary>Resultado de un raycast de <see cref="ISpatialQuery"/>. <c>default</c> = no tocó nada.</summary>
    public readonly struct RayHit
    {
        /// <summary>true si el rayo tocó algo.</summary>
        public readonly bool HasHit;

        /// <summary>Punto de contacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Normal de la superficie.</summary>
        public readonly Vector3 Normal;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        /// <summary>Entidad tocada; None si fue escenario.</summary>
        public readonly EntityId Target;

        /// <summary>Distancia desde el origen del rayo.</summary>
        public readonly float Distance;

        public RayHit(bool hasHit, Vector3 point, Vector3 normal, SurfaceKind surface, EntityId target, float distance)
        {
            HasHit = hasHit;
            Point = point;
            Normal = normal;
            Surface = surface;
            Target = target;
            Distance = distance;
        }
    }
}
