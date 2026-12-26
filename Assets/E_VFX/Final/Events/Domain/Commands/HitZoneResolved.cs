// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Zona del cuerpo de un impacto de bala a un soldado (puente: HeadshotEvent, que el juego publica antes del
    /// daño). HitAttributionModel la une con el daño y la muerte del mismo golpe; sin este comando, el golpe cuenta
    /// como cuerpo. Comando del contrato v2-SP: lo publica sólo el puente (SpCombatAdapter).
    /// </summary>
    public readonly struct HitZoneResolved : IDomainCommand
    {
        /// <summary>Quién disparó (EntityId.None si no se sabe).</summary>
        public readonly EntityId Shooter;

        /// <summary>A quién le pegó.</summary>
        public readonly EntityId Target;

        /// <summary>Cuerpo o cabeza.</summary>
        public readonly HitZone Zone;

        /// <summary>Punto del impacto (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del disparo (mundo, normalizada; cero si no se sabe).</summary>
        public readonly Vector3 Direction;

        /// <summary>Distancia del tirador al impacto, en metros (0 si no se sabe).</summary>
        public readonly float Distance;

        public HitZoneResolved(
            EntityId shooter, EntityId target, HitZone zone, Vector3 point, Vector3 direction, float distance)
        {
            Shooter = shooter;
            Target = target;
            Zone = zone;
            Point = point;
            Direction = direction;
            Distance = distance;
        }
    }
}
