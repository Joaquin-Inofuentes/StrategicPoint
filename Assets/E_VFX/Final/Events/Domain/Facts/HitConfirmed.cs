// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Un golpe a un soldado, atribuido (HitZoneResolved + DamageApplied). Lo publica HitAttributionModel. Hecho del
    /// contrato v2-SP: un solo dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct HitConfirmed : IDomainEvent
    {
        /// <summary>Quién disparó.</summary>
        public readonly EntityId Shooter;

        /// <summary>A quién le pegó.</summary>
        public readonly EntityId Target;

        /// <summary>Tipo del blanco.</summary>
        public readonly EntityKind TargetKind;

        /// <summary>Cuerpo o cabeza.</summary>
        public readonly HitZone Zone;

        /// <summary>Vida perdida.</summary>
        public readonly float Amount;

        /// <summary>true si el golpe lo mató.</summary>
        public readonly bool Lethal;

        /// <summary>Punto del impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del disparo (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Distancia del tirador, en metros (0 si no se sabe).</summary>
        public readonly float Distance;

        public HitConfirmed(
            EntityId shooter, EntityId target, EntityKind targetKind, HitZone zone, float amount, bool lethal,
            Vector3 point, Vector3 direction, float distance)
        {
            Shooter = shooter;
            Target = target;
            TargetKind = targetKind;
            Zone = zone;
            Amount = amount;
            Lethal = lethal;
            Point = point;
            Direction = direction;
            Distance = distance;
        }
    }
}
