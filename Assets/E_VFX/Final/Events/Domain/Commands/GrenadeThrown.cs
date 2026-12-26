// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Lanzamiento de una granada (lo escucha GrenadeModel).</summary>
    public readonly struct GrenadeThrown : IDomainCommand
    {
        /// <summary>Quién la lanzó.</summary>
        public readonly EntityId Thrower;

        /// <summary>Punto de salida (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Velocidad inicial (m/s, mundo).</summary>
        public readonly Vector3 Velocity;

        /// <summary>Tipo de granada.</summary>
        public readonly GrenadeKind Kind;

        /// <summary>Mecha: segundos hasta estallar si antes no toca el piso.</summary>
        public readonly float FuseSeconds;

        public GrenadeThrown(EntityId thrower, Vector3 origin, Vector3 velocity, GrenadeKind kind, float fuseSeconds)
        {
            Thrower = thrower;
            Origin = origin;
            Velocity = velocity;
            Kind = kind;
            FuseSeconds = fuseSeconds;
        }
    }
}
