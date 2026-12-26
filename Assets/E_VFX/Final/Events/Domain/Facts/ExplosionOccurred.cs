// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Explosión (la publican BombardmentModel y GrenadeModel).</summary>
    public readonly struct ExplosionOccurred : IDomainEvent
    {
        /// <summary>Tipo de explosión.</summary>
        public readonly ExplosionKind Kind;

        /// <summary>Centro de la explosión (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal de la superficie donde estalló.</summary>
        public readonly Vector3 Normal;

        /// <summary>Radio de efecto.</summary>
        public readonly float Radius;

        /// <summary>Potencia normalizada (0..1).</summary>
        public readonly float Power01;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        public ExplosionOccurred(
            ExplosionKind kind,
            Vector3 position,
            Vector3 normal,
            float radius,
            float power01,
            SurfaceKind surface)
        {
            Kind = kind;
            Position = position;
            Normal = normal;
            Radius = radius;
            Power01 = power01;
            Surface = surface;
        }
    }
}
