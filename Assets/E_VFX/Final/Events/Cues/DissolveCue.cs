// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Disolución de un objeto (SH-EL-03).</summary>
    public readonly struct DissolveCue : ICue
    {
        /// <summary>Objeto al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Duración de la disolución.</summary>
        public readonly float DurationSeconds;

        /// <summary>Dirección del frente de disolución (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>true = aparece en lugar de desaparecer.</summary>
        public readonly bool Reverse;

        public DissolveCue(EntityId target, float durationSeconds, Vector3 direction, bool reverse)
        {
            Target = target;
            DurationSeconds = durationSeconds;
            Direction = direction;
            Reverse = reverse;
        }
    }
}
