// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de daño a una entidad. Lo resuelven VitalsModel y DestructibleModel.</summary>
    public readonly struct DamageRequested : IDomainCommand
    {
        /// <summary>Entidad que recibe el daño.</summary>
        public readonly EntityId Target;

        /// <summary>Daño bruto, antes de los multiplicadores del modelo.</summary>
        public readonly float Amount;

        /// <summary>Tipo de daño.</summary>
        public readonly DamageKind Kind;

        /// <summary>Punto de impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Posición de la entidad al recibir el golpe (mundo).</summary>
        public readonly Vector3 TargetPosition;

        /// <summary>Quién causó el daño; None si no hay causante.</summary>
        public readonly EntityId Instigator;

        public DamageRequested(
            EntityId target,
            float amount,
            DamageKind kind,
            Vector3 point,
            Vector3 direction,
            Vector3 targetPosition,
            EntityId instigator)
        {
            Target = target;
            Amount = amount;
            Kind = kind;
            Point = point;
            Direction = direction;
            TargetPosition = targetPosition;
            Instigator = instigator;
        }
    }
}
