// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Onda de choque en pantalla (PP-01).</summary>
    public readonly struct ScreenShockCue : ICue
    {
        /// <summary>Origen de la onda (mundo); la vista lo proyecta por cámara.</summary>
        public readonly Vector3 WorldPosition;

        /// <summary>Fuerza (0..1).</summary>
        public readonly float Strength01;

        /// <summary>Duración.</summary>
        public readonly float DurationSeconds;

        public ScreenShockCue(Vector3 worldPosition, float strength01, float durationSeconds)
        {
            WorldPosition = worldPosition;
            Strength01 = strength01;
            DurationSeconds = durationSeconds;
        }
    }
}
