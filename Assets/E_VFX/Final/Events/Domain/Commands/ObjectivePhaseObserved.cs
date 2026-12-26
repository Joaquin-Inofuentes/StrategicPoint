// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Cambió la fase del guion del juego (OperacionDirector.Fase por sondeo, o el evento de instancia
    /// MisionDirector.CambioDeFase). El puente ya la tradujo a términos neutros; la fase cruda va sólo para
    /// diagnóstico. La leen ObjectiveMirrorModel y LevelSegmentModel. Comando del contrato v2-SP: lo publica sólo el
    /// puente (SpPhaseProbe).
    /// </summary>
    public readonly struct ObjectivePhaseObserved : IDomainCommand
    {
        /// <summary>Qué guion: la Operación, la aldea (Nivel 1) o el tutorial.</summary>
        public readonly MissionTrack Track;

        /// <summary>Fase nueva, valor crudo del enum del juego (sólo diagnóstico).</summary>
        public readonly int Phase;

        /// <summary>Fase anterior, valor crudo (-1 al arrancar).</summary>
        public readonly int PreviousPhase;

        /// <summary>Misión (tramo) a la que pertenece la fase nueva.</summary>
        public readonly int MissionId;

        /// <summary>Objetivo que activa la fase nueva (-1 si no activa ninguno).</summary>
        public readonly int ObjectiveIndex;

        /// <summary>Tipo del objetivo activado.</summary>
        public readonly ObjectiveKind Kind;

        /// <summary>En curso, victoria o derrota.</summary>
        public readonly PhaseOutcome Outcome;

        /// <summary>Tramo del nivel en la fase nueva (decide clima y atmósfera).</summary>
        public readonly LevelTheme Segment;

        /// <summary>
        /// true si la fase retrocedió o se repitió (carga de partida, reinicio): se resincroniza sin festejar.
        /// </summary>
        public readonly bool IsJumpBack;

        /// <summary>Dónde está el objetivo (OperacionDirector.ObjetivoDelAnillo).</summary>
        public readonly Vector3 Position;

        /// <summary>false si la fase no tiene un punto en el mundo.</summary>
        public readonly bool HasPosition;

        /// <summary>Bajas del jugador en la misión hasta ahora (EstadisticasDeMision).</summary>
        public readonly int Kills;

        /// <summary>Tiros a la cabeza del jugador en la misión hasta ahora.</summary>
        public readonly int Headshots;

        /// <summary>Segundos de misión hasta ahora.</summary>
        public readonly float MissionSeconds;

        public ObjectivePhaseObserved(
            MissionTrack track, int phase, int previousPhase, int missionId, int objectiveIndex, ObjectiveKind kind,
            PhaseOutcome outcome, LevelTheme segment, bool isJumpBack, Vector3 position, bool hasPosition, int kills,
            int headshots, float missionSeconds)
        {
            Track = track;
            Phase = phase;
            PreviousPhase = previousPhase;
            MissionId = missionId;
            ObjectiveIndex = objectiveIndex;
            Kind = kind;
            Outcome = outcome;
            Segment = segment;
            IsJumpBack = isJumpBack;
            Position = position;
            HasPosition = hasPosition;
            Kills = kills;
            Headshots = headshots;
            MissionSeconds = missionSeconds;
        }
    }
}
