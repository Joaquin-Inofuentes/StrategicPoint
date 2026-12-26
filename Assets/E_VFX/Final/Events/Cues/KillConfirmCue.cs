// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Anillo en el suelo y número flotante sobre el caído (LG-03).</summary>
    public readonly struct KillConfirmCue : ICue
    {
        /// <summary>Dónde cayó (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Número a mostrar: puntos o metros.</summary>
        public readonly int Value;

        /// <summary>true: Value es la distancia del disparo en metros; false: puntos.</summary>
        public readonly bool ValueIsMeters;

        /// <summary>true si fue en la cabeza.</summary>
        public readonly bool Headshot;

        public KillConfirmCue(Vector3 position, int value, bool valueIsMeters, bool headshot)
        {
            Position = position;
            Value = value;
            ValueIsMeters = valueIsMeters;
            Headshot = headshot;
        }
    }
}
