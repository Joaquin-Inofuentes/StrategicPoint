// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Estela de un caído hacia el contador (LG-05).</summary>
    public readonly struct KillTrailCue : ICue
    {
        /// <summary>Dónde cayó (mundo).</summary>
        public readonly Vector3 From;

        public KillTrailCue(Vector3 from)
        {
            From = from;
        }
    }
}
