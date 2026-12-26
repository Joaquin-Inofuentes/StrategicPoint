// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Cambio de estado del ciclo de vida del soldado (lo publica SoldierLifecycleModel).</summary>
    public readonly struct SoldierStateChanged : IDomainEvent
    {
        /// <summary>Soldado.</summary>
        public readonly EntityId Id;

        /// <summary>Estado nuevo.</summary>
        public readonly SoldierState State;

        /// <summary>Duración prevista del estado; 0 = sin fin previsto.</summary>
        public readonly float StateSeconds;

        /// <summary>Posición del soldado (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección del último golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Tipo del último daño.</summary>
        public readonly DamageKind Cause;

        public SoldierStateChanged(
            EntityId id,
            SoldierState state,
            float stateSeconds,
            Vector3 position,
            Vector3 direction,
            DamageKind cause)
        {
            Id = id;
            State = state;
            StateSeconds = stateSeconds;
            Position = position;
            Direction = direction;
            Cause = cause;
        }
    }
}
