// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Qué significa un valor crudo de fase del juego, en términos neutros.</summary>
    public readonly struct PhaseInfo
    {
        /// <summary>Valor crudo del enum del juego (<c>FaseOperacion</c>, <c>FaseDeMision</c>, paso del tutorial).</summary>
        public readonly int RawPhase;

        /// <summary>Posición en el recorrido (para saber si se avanzó o se retrocedió). Las fases finales no la usan.</summary>
        public readonly int Order;

        /// <summary>Objetivo que activa (-1 si ninguno).</summary>
        public readonly int ObjectiveIndex;

        public readonly ObjectiveKind Kind;
        public readonly PhaseOutcome Outcome;
        public readonly LevelTheme Segment;
        public readonly int MissionId;

        public PhaseInfo(
            int rawPhase, int order, int objectiveIndex, ObjectiveKind kind, PhaseOutcome outcome, LevelTheme segment,
            int missionId)
        {
            RawPhase = rawPhase;
            Order = order;
            ObjectiveIndex = objectiveIndex;
            Kind = kind;
            Outcome = outcome;
            Segment = segment;
            MissionId = missionId;
        }

        /// <summary>true para victoria o derrota.</summary>
        public bool IsTerminal => Outcome != PhaseOutcome.InProgress;
    }
}
