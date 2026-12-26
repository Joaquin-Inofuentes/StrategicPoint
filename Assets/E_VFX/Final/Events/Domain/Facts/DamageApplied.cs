// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Daño aplicado por VitalsModel, ya con multiplicadores.</summary>
    public readonly struct DamageApplied : IDomainEvent
    {
        /// <summary>Entidad dañada.</summary>
        public readonly EntityId Target;

        /// <summary>Tipo de la entidad dañada.</summary>
        public readonly EntityKind TargetKind;

        /// <summary>Daño efectivo.</summary>
        public readonly float Amount;

        /// <summary>Vida normalizada antes del golpe (0..1).</summary>
        public readonly float Health01Before;

        /// <summary>Vida normalizada después del golpe (0..1).</summary>
        public readonly float Health01After;

        /// <summary>Tipo de daño.</summary>
        public readonly DamageKind Kind;

        /// <summary>Punto de impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del golpe (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        public DamageApplied(
            EntityId target,
            EntityKind targetKind,
            float amount,
            float health01Before,
            float health01After,
            DamageKind kind,
            Vector3 point,
            Vector3 direction)
        {
            Target = target;
            TargetKind = targetKind;
            Amount = amount;
            Health01Before = health01Before;
            Health01After = health01After;
            Kind = kind;
            Point = point;
            Direction = direction;
        }
    }
}
