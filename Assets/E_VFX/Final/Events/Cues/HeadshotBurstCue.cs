// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Destello dorado en el punto de un tiro a la cabeza (LG-02).</summary>
    public readonly struct HeadshotBurstCue : ICue
    {
        /// <summary>Punto del impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del disparo (las chispas salen en contra).</summary>
        public readonly Vector3 Direction;

        public HeadshotBurstCue(Vector3 point, Vector3 direction)
        {
            Point = point;
            Direction = direction;
        }
    }
}
