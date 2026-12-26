// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Bucle de sonido por clave (lo ejecuta el servicio de audio). On = false lo corta.</summary>
    public readonly struct SoundLoopCue : ICue
    {
        /// <summary>Sonido.</summary>
        public readonly SoundId Id;

        /// <summary>Clave del bucle (única por fuente, por ejemplo el EntityId del objeto que arde).</summary>
        public readonly int Key;

        /// <summary>Posición (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>true: suena o se actualiza; false: se corta.</summary>
        public readonly bool On;

        /// <summary>Volumen (0..1).</summary>
        public readonly float Volume01;

        public SoundLoopCue(SoundId id, int key, Vector3 position, bool on, float volume01)
        {
            Id = id;
            Key = key;
            Position = position;
            On = on;
            Volume01 = volume01;
        }
    }
}
