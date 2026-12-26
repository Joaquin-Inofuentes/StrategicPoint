// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Sacudida de cámara (EC-01, EC-02).</summary>
    public readonly struct CameraShakeCue : ICue
    {
        /// <summary>Origen (mundo); la vista atenúa por distancia.</summary>
        public readonly Vector3 WorldPosition;

        /// <summary>Fuerza (0..1).</summary>
        public readonly float Strength01;

        /// <summary>Duración.</summary>
        public readonly float DurationSeconds;

        public CameraShakeCue(Vector3 worldPosition, float strength01, float durationSeconds)
        {
            WorldPosition = worldPosition;
            Strength01 = strength01;
            DurationSeconds = durationSeconds;
        }
    }
}
