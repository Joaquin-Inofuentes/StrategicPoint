// VFXFinal · WP-12 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>Un cambio de fase ya interpretado por PhaseTracker; el adaptador le suma posición y estadísticas.</summary>
    public readonly struct PhaseTransition
    {
        public readonly MissionTrack Track;
        public readonly int Phase;

        /// <summary>-1 en la primera observación.</summary>
        public readonly int PreviousPhase;

        public readonly int MissionId;
        public readonly int ObjectiveIndex;
        public readonly ObjectiveKind Kind;
        public readonly PhaseOutcome Outcome;

        /// <summary>Tramo de la fase nueva. Victoria y derrota conservan el tramo que estaba en curso.</summary>
        public readonly LevelTheme Segment;

        /// <summary>Retroceso, repetición forzada o vuelta desde un final: se resincroniza sin festejar.</summary>
        public readonly bool IsJumpBack;

        /// <summary>Fases en curso salteadas al avanzar (SaltarA hacia adelante); 0 si fue de a una.</summary>
        public readonly int SkippedPhases;

        /// <summary>true en la primera fase que ve el rastreador (arranque o carga de escena).</summary>
        public readonly bool IsFirst;

        /// <summary>true si cambió el tramo respecto de la fase anterior (o es la primera).</summary>
        public readonly bool SegmentChanged;

        public PhaseTransition(
            MissionTrack track, int phase, int previousPhase, int missionId, int objectiveIndex, ObjectiveKind kind,
            PhaseOutcome outcome, LevelTheme segment, bool isJumpBack, int skippedPhases, bool isFirst, bool segmentChanged)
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
            SkippedPhases = skippedPhases;
            IsFirst = isFirst;
            SegmentChanged = segmentChanged;
        }

        /// <summary>El comando del contrato, con lo que sólo el adaptador puede leer del juego.</summary>
        public ObjectivePhaseObserved ToCommand(
            Vector3 position, bool hasPosition, int kills, int headshots, float missionSeconds)
        {
            return new ObjectivePhaseObserved(
                Track, Phase, PreviousPhase, MissionId, ObjectiveIndex, Kind, Outcome, Segment, IsJumpBack, position,
                hasPosition, kills, headshots, missionSeconds);
        }
    }
}
