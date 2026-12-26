// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Tabla de un guion del juego: qué es cada valor crudo de fase. Un valor que no está en la tabla se trata como
    /// fase en curso del tramo de respaldo, con orden = valor crudo (sirve para el tutorial, que avanza por pasos).
    /// </summary>
    public sealed class PhaseMap
    {
        private readonly Dictionary<int, PhaseInfo> _phases = new Dictionary<int, PhaseInfo>();

        public PhaseMap(MissionTrack track, LevelTheme fallbackSegment, int fallbackMissionId, ObjectiveKind fallbackKind,
            bool unknownPhaseIsObjective)
        {
            Track = track;
            FallbackSegment = fallbackSegment;
            FallbackMissionId = fallbackMissionId;
            FallbackKind = fallbackKind;
            UnknownPhaseIsObjective = unknownPhaseIsObjective;
        }

        public MissionTrack Track { get; }
        public LevelTheme FallbackSegment { get; }
        public int FallbackMissionId { get; }
        public ObjectiveKind FallbackKind { get; }

        /// <summary>true si una fase desconocida activa el objetivo de su mismo número (tutorial).</summary>
        public bool UnknownPhaseIsObjective { get; }

        public int Count => _phases.Count;

        /// <summary>Agrega una fase. Devuelve el mapa para encadenar.</summary>
        public PhaseMap Add(PhaseInfo info)
        {
            if (info.RawPhase < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(info), "Las fases crudas son >= 0 (-1 es \"sin fase\").");
            }

            _phases[info.RawPhase] = info;
            return this;
        }

        public bool Contains(int rawPhase) => _phases.ContainsKey(rawPhase);

        /// <summary>Lo que significa un valor crudo (de la tabla o de respaldo).</summary>
        public PhaseInfo Resolve(int rawPhase)
        {
            if (_phases.TryGetValue(rawPhase, out PhaseInfo info))
            {
                return info;
            }

            return new PhaseInfo(rawPhase, rawPhase, UnknownPhaseIsObjective ? rawPhase : -1, FallbackKind,
                PhaseOutcome.InProgress, FallbackSegment, FallbackMissionId);
        }

        /// <summary>
        /// <c>SP.Operacion.FaseOperacion</c>: Infiltrar 0, Puestos 1, CentroDeDatos 2, Huir 3, Resistir 4, Extraer 5,
        /// Victoria 6, Derrota 7. Tramos del anexo B SP, 1: Bosque = 0..2, Ruta = 3, Ciudad = 4..5.
        /// </summary>
        public static PhaseMap Operation()
        {
            return new PhaseMap(MissionTrack.Operation, LevelTheme.Forest, MissionIds.OperationForest, ObjectiveKind.Reach, false)
                .Add(new PhaseInfo(0, 0, 0, ObjectiveKind.Eliminate, PhaseOutcome.InProgress, LevelTheme.Forest, MissionIds.OperationForest))
                .Add(new PhaseInfo(1, 1, 1, ObjectiveKind.Destroy, PhaseOutcome.InProgress, LevelTheme.Forest, MissionIds.OperationForest))
                .Add(new PhaseInfo(2, 2, 2, ObjectiveKind.Interact, PhaseOutcome.InProgress, LevelTheme.Forest, MissionIds.OperationForest))
                .Add(new PhaseInfo(3, 3, 3, ObjectiveKind.Survive, PhaseOutcome.InProgress, LevelTheme.Road, MissionIds.OperationRoad))
                .Add(new PhaseInfo(4, 4, 4, ObjectiveKind.Defend, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.OperationCity))
                .Add(new PhaseInfo(5, 5, 5, ObjectiveKind.Reach, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.OperationCity))
                .Add(new PhaseInfo(6, 6, -1, ObjectiveKind.Reach, PhaseOutcome.Victory, LevelTheme.City, MissionIds.OperationCity))
                .Add(new PhaseInfo(7, 7, -1, ObjectiveKind.Survive, PhaseOutcome.Defeat, LevelTheme.City, MissionIds.OperationCity));
        }

        /// <summary>
        /// <c>SP.Mision.FaseDeMision</c> (aldea, Nivel 1): Infiltrar 0, Resistir 1, Rescatar 2, Escapar 3, Victoria 4,
        /// Derrota 5. Un solo tramo, derivado de Ciudad (anexo B SP, 7).
        /// </summary>
        public static PhaseMap Village()
        {
            return new PhaseMap(MissionTrack.Village, LevelTheme.City, MissionIds.Village, ObjectiveKind.Reach, false)
                .Add(new PhaseInfo(0, 0, 0, ObjectiveKind.Reach, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.Village))
                .Add(new PhaseInfo(1, 1, 1, ObjectiveKind.Defend, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.Village))
                .Add(new PhaseInfo(2, 2, 2, ObjectiveKind.Interact, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.Village))
                .Add(new PhaseInfo(3, 3, 3, ObjectiveKind.Reach, PhaseOutcome.InProgress, LevelTheme.City, MissionIds.Village))
                .Add(new PhaseInfo(4, 4, -1, ObjectiveKind.Reach, PhaseOutcome.Victory, LevelTheme.City, MissionIds.Village))
                .Add(new PhaseInfo(5, 5, -1, ObjectiveKind.Survive, PhaseOutcome.Defeat, LevelTheme.City, MissionIds.Village));
        }

        /// <summary>Tutorial: cada paso es un objetivo "interactuar" del tramo Bosque; no tiene victoria ni derrota propias.</summary>
        public static PhaseMap Tutorial()
        {
            return new PhaseMap(MissionTrack.Tutorial, LevelTheme.Forest, MissionIds.Tutorial, ObjectiveKind.Interact, true);
        }

        /// <summary>Valor crudo de victoria en la campaña (las fases en curso son el índice de la fase, 0..n-1).</summary>
        public const int CampaignVictory = 1000;

        /// <summary>Valor crudo de derrota en la campaña.</summary>
        public const int CampaignDefeat = 1001;

        /// <summary>Niveles 3 a 5 y Dominio: cada fase es un objetivo del tramo de la escena.</summary>
        public static PhaseMap Campaign(LevelTheme segment)
        {
            return new PhaseMap(MissionTrack.Campaign, segment, MissionIds.Campaign, ObjectiveKind.Reach, true)
                .Add(new PhaseInfo(CampaignVictory, CampaignVictory, -1, ObjectiveKind.Reach, PhaseOutcome.Victory, segment, MissionIds.Campaign))
                .Add(new PhaseInfo(CampaignDefeat, CampaignDefeat, -1, ObjectiveKind.Survive, PhaseOutcome.Defeat, segment, MissionIds.Campaign));
        }

        /// <summary>El mapa de un guion (la campaña sin escena conocida usa Bosque; ver <see cref="Campaign"/>).</summary>
        public static PhaseMap For(MissionTrack track)
        {
            switch (track)
            {
                case MissionTrack.Village:
                    return Village();
                case MissionTrack.Tutorial:
                    return Tutorial();
                case MissionTrack.Campaign:
                    return Campaign(LevelTheme.Forest);
                default:
                    return Operation();
            }
        }
    }
}
