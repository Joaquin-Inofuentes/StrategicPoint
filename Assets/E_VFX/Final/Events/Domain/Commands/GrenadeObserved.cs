// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Estado de una granada de mano viva (puente: GrenadeThrownEvent y la posición de las granadas vivas).
    /// GrenadeMirrorModel la publica como GrenadeFlightStarted o GrenadeBounced. Comando del contrato v2-SP: lo
    /// publica sólo el puente (SpGrenadeAdapter).
    /// </summary>
    public readonly struct GrenadeObserved : IDomainCommand
    {
        /// <summary>Identidad de la granada (negativa, de EntityIdMap).</summary>
        public readonly EntityId GrenadeId;

        /// <summary>Quién la lanzó.</summary>
        public readonly EntityId Owner;

        /// <summary>Lanzada, rebotó o ya no está.</summary>
        public readonly GrenadeStage Stage;

        /// <summary>Tipo de granada (las del juego son explosivas: Fragmentation).</summary>
        public readonly GrenadeKind Kind;

        /// <summary>Posición (mundo): el origen al lanzarla, el punto del rebote o la última conocida.</summary>
        public readonly Vector3 Position;

        /// <summary>Velocidad (mundo, m/s).</summary>
        public readonly Vector3 Velocity;

        /// <summary>Normal del rebote (cero si no es un rebote).</summary>
        public readonly Vector3 Normal;

        /// <summary>Segundos de mecha que le quedan (0 si no se sabe).</summary>
        public readonly float FuseSeconds;

        public GrenadeObserved(
            EntityId grenadeId, EntityId owner, GrenadeStage stage, GrenadeKind kind, Vector3 position,
            Vector3 velocity, Vector3 normal, float fuseSeconds)
        {
            GrenadeId = grenadeId;
            Owner = owner;
            Stage = stage;
            Kind = kind;
            Position = position;
            Velocity = velocity;
            Normal = normal;
            FuseSeconds = fuseSeconds;
        }
    }
}
