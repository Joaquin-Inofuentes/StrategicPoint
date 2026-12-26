// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Daño que el juego ya aplicó (puente: DamageTakenEvent). VitalsMirrorModel lo publica como DamageApplied; nadie
    /// lo vuelve a aplicar. Comando del contrato v2-SP: lo publica sólo el puente (SpCombatAdapter).
    /// </summary>
    public readonly struct DamageObserved : IDomainCommand
    {
        /// <summary>Quién recibió el daño.</summary>
        public readonly EntityId Target;

        /// <summary>Tipo de entidad del blanco.</summary>
        public readonly EntityKind TargetKind;

        /// <summary>Quién lo causó (Health.LastAttackerId; EntityId.None si no se sabe).</summary>
        public readonly EntityId Attacker;

        /// <summary>Vida perdida, en puntos del juego.</summary>
        public readonly float Amount;

        /// <summary>Vida antes del golpe (0..1).</summary>
        public readonly float Health01Before;

        /// <summary>Vida después del golpe (0..1).</summary>
        public readonly float Health01After;

        /// <summary>Origen del daño.</summary>
        public readonly DamageKind Kind;

        /// <summary>Punto del golpe (mundo); si el juego no lo da, el centro del blanco.</summary>
        public readonly Vector3 Point;

        /// <summary>Dirección del golpe (mundo, normalizada; cero si no se sabe).</summary>
        public readonly Vector3 Direction;

        public DamageObserved(
            EntityId target, EntityKind targetKind, EntityId attacker, float amount, float health01Before,
            float health01After, DamageKind kind, Vector3 point, Vector3 direction)
        {
            Target = target;
            TargetKind = targetKind;
            Attacker = attacker;
            Amount = amount;
            Health01Before = health01Before;
            Health01After = health01After;
            Kind = kind;
            Point = point;
            Direction = direction;
        }
    }
}
