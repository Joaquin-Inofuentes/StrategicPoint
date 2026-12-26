// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Cambió el tramo del nivel (bosque, ruta, ciudad). Lo publica LevelSegmentModel, que además pide clima y
    /// viento. Hecho del contrato v2-SP: un solo dueño por ámbito (regla I-10).
    /// </summary>
    public readonly struct LevelSegmentChanged : IDomainEvent
    {
        /// <summary>Tramo anterior.</summary>
        public readonly LevelTheme Previous;

        /// <summary>Tramo nuevo.</summary>
        public readonly LevelTheme Current;

        /// <summary>Misión del tramo nuevo.</summary>
        public readonly int MissionId;

        /// <summary>true si fue por carga de partida o salto hacia atrás.</summary>
        public readonly bool IsJumpBack;

        public LevelSegmentChanged(LevelTheme previous, LevelTheme current, int missionId, bool isJumpBack)
        {
            Previous = previous;
            Current = current;
            MissionId = missionId;
            IsJumpBack = isJumpBack;
        }
    }
}
