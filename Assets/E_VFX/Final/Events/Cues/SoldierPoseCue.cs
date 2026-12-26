// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Pose del maniquí del soldado (EC-04).</summary>
    public readonly struct SoldierPoseCue : ICue
    {
        /// <summary>Soldado al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Estado a mostrar.</summary>
        public readonly SoldierState State;

        /// <summary>Dirección del golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Duración de la transición o del estado.</summary>
        public readonly float DurationSeconds;

        /// <summary>Tipo de daño.</summary>
        public readonly DamageKind Cause;

        public SoldierPoseCue(
            EntityId target,
            SoldierState state,
            Vector3 direction,
            float durationSeconds,
            DamageKind cause)
        {
            Target = target;
            State = state;
            Direction = direction;
            DurationSeconds = durationSeconds;
            Cause = cause;
        }
    }
}
