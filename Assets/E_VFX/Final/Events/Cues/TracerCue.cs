// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Trazadora (EX-04).</summary>
    public readonly struct TracerCue : ICue
    {
        /// <summary>Inicio (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Fin (mundo).</summary>
        public readonly Vector3 End;

        /// <summary>Velocidad (m/s).</summary>
        public readonly float Speed;

        public TracerCue(Vector3 origin, Vector3 end, float speed)
        {
            Origin = origin;
            End = end;
            Speed = speed;
        }
    }
}
