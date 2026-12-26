// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Cráter nuevo; si se agrandó uno existente, llega con el mismo identificador.</summary>
    public readonly struct CraterCreated : IDomainEvent
    {
        /// <summary>Identificador del cráter.</summary>
        public readonly int CraterId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal del suelo.</summary>
        public readonly Vector3 Normal;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Material del suelo.</summary>
        public readonly SurfaceKind Surface;

        public CraterCreated(int craterId, Vector3 position, Vector3 normal, float radius, SurfaceKind surface)
        {
            CraterId = craterId;
            Position = position;
            Normal = normal;
            Radius = radius;
            Surface = surface;
        }
    }
}
