// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Un objetivo pasó a estar activo. Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP: un solo dueño por
    /// ámbito (regla I-10).
    /// </summary>
    public readonly struct ObjectiveActivated : IDomainEvent
    {
        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Índice del objetivo dentro de la misión.</summary>
        public readonly int Index;

        /// <summary>Tipo de objetivo.</summary>
        public readonly ObjectiveKind Kind;

        /// <summary>Dónde está (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>false si no tiene un punto en el mundo (sin baliza).</summary>
        public readonly bool HasPosition;

        public ObjectiveActivated(int missionId, int index, ObjectiveKind kind, Vector3 position, bool hasPosition)
        {
            MissionId = missionId;
            Index = index;
            Kind = kind;
            Position = position;
            HasPosition = hasPosition;
        }
    }
}
