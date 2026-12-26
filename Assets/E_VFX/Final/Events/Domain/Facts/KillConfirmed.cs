// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Una baja, atribuida. Lo publica HitAttributionModel. Hecho del contrato v2-SP: un solo dueño por ámbito (regla
    /// I-10).
    /// </summary>
    public readonly struct KillConfirmed : IDomainEvent
    {
        /// <summary>Quién mató.</summary>
        public readonly EntityId Killer;

        /// <summary>Quién murió.</summary>
        public readonly EntityId Victim;

        /// <summary>Tipo de la víctima.</summary>
        public readonly EntityKind VictimKind;

        /// <summary>Zona del golpe final.</summary>
        public readonly HitZone Zone;

        /// <summary>Origen del golpe final.</summary>
        public readonly DamageKind Cause;

        /// <summary>Dónde cayó (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Puntos de la baja (0 si no hay puntaje instalado: LG-03 muestra entonces los metros).</summary>
        public readonly int Points;

        /// <summary>Distancia del tirador a la víctima, en metros (0 si no se sabe).</summary>
        public readonly float Distance;

        public KillConfirmed(
            EntityId killer, EntityId victim, EntityKind victimKind, HitZone zone, DamageKind cause, Vector3 position,
            int points, float distance)
        {
            Killer = killer;
            Victim = victim;
            VictimKind = victimKind;
            Zone = zone;
            Cause = cause;
            Position = position;
            Points = points;
            Distance = distance;
        }
    }
}
