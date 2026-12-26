// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Muerte que el juego ya decidió (puente: EntityDiedEvent y Health.LastAttackerId). VitalsMirrorModel la publica
    /// como EntityDied y SoldierStateChanged. Comando del contrato v2-SP: lo publica sólo el puente
    /// (SpCombatAdapter).
    /// </summary>
    public readonly struct DeathObserved : IDomainCommand
    {
        /// <summary>Quién murió.</summary>
        public readonly EntityId Id;

        /// <summary>Tipo de entidad.</summary>
        public readonly EntityKind Kind;

        /// <summary>Quién lo mató (EntityId.None si no se sabe).</summary>
        public readonly EntityId Killer;

        /// <summary>Origen del golpe final.</summary>
        public readonly DamageKind Cause;

        /// <summary>
        /// true si el golpe final fue en la cabeza (hubo HeadshotEvent para este blanco en el mismo cuadro).
        /// </summary>
        public readonly bool Headshot;

        /// <summary>Dónde murió (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección del golpe final (mundo, normalizada; cero si no se sabe).</summary>
        public readonly Vector3 Direction;

        public DeathObserved(
            EntityId id, EntityKind kind, EntityId killer, DamageKind cause, bool headshot, Vector3 position,
            Vector3 direction)
        {
            Id = id;
            Kind = kind;
            Killer = killer;
            Cause = cause;
            Headshot = headshot;
            Position = position;
            Direction = direction;
        }
    }
}
