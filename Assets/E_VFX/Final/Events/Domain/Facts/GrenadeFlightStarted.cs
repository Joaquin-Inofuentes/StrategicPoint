// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Una granada empezó a volar.</summary>
    public readonly struct GrenadeFlightStarted : IDomainEvent
    {
        /// <summary>Identificador de la granada.</summary>
        public readonly int GrenadeId;

        /// <summary>Punto de salida (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Velocidad inicial (m/s, mundo).</summary>
        public readonly Vector3 Velocity;

        /// <summary>Mecha restante.</summary>
        public readonly float FuseSeconds;

        /// <summary>Tipo de granada.</summary>
        public readonly GrenadeKind Kind;

        public GrenadeFlightStarted(
            int grenadeId,
            Vector3 origin,
            Vector3 velocity,
            float fuseSeconds,
            GrenadeKind kind)
        {
            GrenadeId = grenadeId;
            Origin = origin;
            Velocity = velocity;
            FuseSeconds = fuseSeconds;
            Kind = kind;
        }
    }
}
