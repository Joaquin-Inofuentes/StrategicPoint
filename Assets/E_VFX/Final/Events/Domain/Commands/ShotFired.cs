// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Disparo de un arma (lo escucha BallisticsModel).</summary>
    public readonly struct ShotFired : IDomainCommand
    {
        /// <summary>Quién disparó.</summary>
        public readonly EntityId Shooter;

        /// <summary>Boca del arma (mundo).</summary>
        public readonly Vector3 Origin;

        /// <summary>Dirección del disparo (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Velocidad del proyectil (m/s); la usa la trazadora.</summary>
        public readonly float Speed;

        /// <summary>Daño por impacto.</summary>
        public readonly float Damage;

        public ShotFired(EntityId shooter, Vector3 origin, Vector3 direction, float speed, float damage)
        {
            Shooter = shooter;
            Origin = origin;
            Direction = direction;
            Speed = speed;
            Damage = damage;
        }
    }
}
