// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Un sub-objetivo se cumplió. Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP: un solo dueño por
    /// ámbito (regla I-10).
    /// </summary>
    public readonly struct SubObjectiveCompleted : IDomainEvent
    {
        /// <summary>Qué sub-objetivo.</summary>
        public readonly SubObjectiveKind Kind;

        /// <summary>El objeto del sub-objetivo.</summary>
        public readonly EntityId Subject;

        /// <summary>Quién lo hizo (EntityId.None si no se sabe).</summary>
        public readonly EntityId Instigator;

        /// <summary>Objetivo al que pertenece (-1 si no se sabe).</summary>
        public readonly int ObjectiveIndex;

        /// <summary>Dónde (mundo).</summary>
        public readonly Vector3 Position;

        public SubObjectiveCompleted(
            SubObjectiveKind kind, EntityId subject, EntityId instigator, int objectiveIndex, Vector3 position)
        {
            Kind = kind;
            Subject = subject;
            Instigator = instigator;
            ObjectiveIndex = objectiveIndex;
            Position = position;
        }
    }
}
