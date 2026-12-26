// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Falló una misión (FaseOperacion.Derrota). Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP: un solo
    /// dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct MissionFailed : IDomainEvent
    {
        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Por qué.</summary>
        public readonly MissionFailReason Reason;

        public MissionFailed(int missionId, MissionFailReason reason)
        {
            MissionId = missionId;
            Reason = reason;
        }
    }
}
