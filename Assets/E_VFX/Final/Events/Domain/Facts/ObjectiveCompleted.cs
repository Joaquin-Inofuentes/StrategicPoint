// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Un objetivo se cumplió. Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP: un solo dueño por ámbito
    /// (regla I-10).
    /// </summary>
    public readonly struct ObjectiveCompleted : IDomainEvent
    {
        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Índice del objetivo dentro de la misión.</summary>
        public readonly int Index;

        /// <summary>Tipo de objetivo.</summary>
        public readonly ObjectiveKind Kind;

        /// <summary>Dónde estaba (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>false si no tenía un punto en el mundo.</summary>
        public readonly bool HasPosition;

        public ObjectiveCompleted(int missionId, int index, ObjectiveKind kind, Vector3 position, bool hasPosition)
        {
            MissionId = missionId;
            Index = index;
            Kind = kind;
            Position = position;
            HasPosition = hasPosition;
        }
    }
}
