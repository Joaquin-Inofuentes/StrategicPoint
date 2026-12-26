// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Impacto de bala (EX-03).</summary>
    public readonly struct ImpactCue : ICue
    {
        /// <summary>Punto de impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Normal de la superficie.</summary>
        public readonly Vector3 Normal;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        public ImpactCue(Vector3 point, Vector3 normal, SurfaceKind surface)
        {
            Point = point;
            Normal = normal;
            Surface = surface;
        }
    }
}
