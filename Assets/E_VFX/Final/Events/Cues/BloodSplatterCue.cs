// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Salpicadura de sangre (PS-04).</summary>
    public readonly struct BloodSplatterCue : ICue
    {
        /// <summary>Origen (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección principal (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Cantidad (0..1).</summary>
        public readonly float Amount01;

        public BloodSplatterCue(Vector3 position, Vector3 direction, float amount01)
        {
            Position = position;
            Direction = direction;
            Amount01 = amount01;
        }
    }
}
