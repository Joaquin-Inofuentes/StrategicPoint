// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Ráfaga de explosión (PS-01).</summary>
    public readonly struct ExplosionBurstCue : ICue
    {
        /// <summary>Tipo de explosión.</summary>
        public readonly ExplosionKind Kind;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal de la superficie.</summary>
        public readonly Vector3 Normal;

        /// <summary>Escala visual (1 = estándar).</summary>
        public readonly float Scale;

        /// <summary>Material de la superficie.</summary>
        public readonly SurfaceKind Surface;

        public ExplosionBurstCue(ExplosionKind kind, Vector3 position, Vector3 normal, float scale, SurfaceKind surface)
        {
            Kind = kind;
            Position = position;
            Normal = normal;
            Scale = scale;
            Surface = surface;
        }
    }
}
