// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Sonido puntual (lo ejecuta SoundView con su tabla de clips).</summary>
    public readonly struct SoundCue : ICue
    {
        /// <summary>Sonido a reproducir.</summary>
        public readonly SoundId Id;

        /// <summary>Posición (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Volumen (0..1).</summary>
        public readonly float Volume01;

        /// <summary>Multiplicador de tono (1 = normal).</summary>
        public readonly float Pitch;

        public SoundCue(SoundId id, Vector3 position, float volume01, float pitch)
        {
            Id = id;
            Position = position;
            Volume01 = volume01;
            Pitch = pitch;
        }
    }
}
