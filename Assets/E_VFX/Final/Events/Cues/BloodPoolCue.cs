// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Charco de sangre que crece (SH-TR-04). Active false = retirar.</summary>
    public readonly struct BloodPoolCue : ICue
    {
        /// <summary>Identificador del charco.</summary>
        public readonly int PoolId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal del suelo.</summary>
        public readonly Vector3 Normal;

        /// <summary>Radio final.</summary>
        public readonly float Radius;

        /// <summary>Segundos hasta llegar al radio final.</summary>
        public readonly float GrowSeconds;

        /// <summary>true = crece o se mantiene; false = retirar.</summary>
        public readonly bool Active;

        public BloodPoolCue(int poolId, Vector3 position, Vector3 normal, float radius, float growSeconds, bool active)
        {
            PoolId = poolId;
            Position = position;
            Normal = normal;
            Radius = radius;
            GrowSeconds = growSeconds;
            Active = active;
        }
    }
}
