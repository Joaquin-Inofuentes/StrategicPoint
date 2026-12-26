// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Empezó una misión (tramo). Lo publica ObjectiveMirrorModel. Hecho del contrato v2-SP: un solo dueño por ámbito
    /// (regla I-10).
    /// </summary>
    public readonly struct MissionStarted : IDomainEvent
    {
        /// <summary>Misión.</summary>
        public readonly int MissionId;

        /// <summary>Tramo en el que empieza.</summary>
        public readonly LevelTheme Segment;

        public MissionStarted(int missionId, LevelTheme segment)
        {
            MissionId = missionId;
            Segment = segment;
        }
    }
}
