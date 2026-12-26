// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>
    /// Espejo del guion del juego (anexo D SP, 5.1): traduce las fases observadas en objetivos y misiones. El guion
    /// es del juego; el modelo no decide nada, sólo detecta cambios. Reglas:
    /// <list type="bullet">
    /// <item>Primera fase en curso: <see cref="MissionStarted"/> y <see cref="ObjectiveActivated"/> (si la fase
    /// activa un objetivo).</item>
    /// <item>Cambia el objetivo dentro de la misión: <see cref="ObjectiveCompleted"/> del anterior y
    /// <see cref="ObjectiveActivated"/> del nuevo.</item>
    /// <item>Cambia la misión: <see cref="ObjectiveCompleted"/> del objetivo abierto, <see cref="MissionCompleted"/>
    /// (bajas, tiros a la cabeza y segundos de <c>EstadisticasDeMision</c> como diferencia entre el arranque y el
    /// máximo visto, sirva el contador por misión o acumulado; mejor racha y puntaje de los hechos
    /// <see cref="StreakChanged"/> y <see cref="ScoreChanged"/>), y después <see cref="MissionStarted"/> de la
    /// nueva.</item>
    /// <item>Victoria: cierra objetivo y misión y publica <see cref="GameWon"/> una vez. Derrota:
    /// <see cref="MissionFailed"/> una vez.</item>
    /// <item>La misma fase avisada dos veces no publica nada.</item>
    /// <item>Salto hacia atrás (<c>IsJumpBack</c>), o primera fase dentro de <c>ResyncAdoptSeconds</c> después de un
    /// reinicio fuerte: se adopta sin festejar (sólo <see cref="ObjectiveActivated"/> del objetivo actual, para la
    /// baliza). Una fase en curso de una misión ya cerrada (reintento tras la derrota) también se adopta.</item>
    /// <item><see cref="SubObjectiveObserved"/> completado -> <see cref="SubObjectiveCompleted"/> una vez por
    /// (tipo, sujeto); la reanimación y los sujetos sin identidad son repetibles, con ventana de duplicado.</item>
    /// <item>Arranque de partida: la primera fase de la escena llega marcada como salto (PED-W12-02); si es el primer
    /// objetivo (fase anterior -1, sin misión) se anuncia igual, salvo <c>SkipSceneStartAnnouncement</c> o dentro de la
    /// ventana de un reinicio.</item>
    /// <item>El guion del tutorial se ignora salvo <c>IncludeTutorial</c>.</item>
    /// </list>
    /// </summary>
    public sealed class ObjectiveMirrorModel : IDisposable
    {
        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly ObjectiveMirrorSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private readonly HashSet<long> _subObjectivesDone = new HashSet<long>();
        private readonly Dictionary<long, float> _repeatableTimes = new Dictionary<long, float>();

        private bool _hasLast;
        private MissionTrack _lastTrack;
        private int _lastPhase;
        private int _lastPrevious;
        private int _lastMission;
        private int _lastObjective;
        private PhaseOutcome _lastOutcome;

        private bool _hasMission;
        private int _missionId;
        private bool _missionOpen;
        private float _missionClockStart;
        private int _killsStart;
        private int _killsMax;
        private int _headshotsStart;
        private int _headshotsMax;
        private float _secondsStart;
        private float _secondsMax;
        private int _bestStreak;
        private int _scoreAtStart;
        private float _runSeconds;

        private int _objectiveIndex = -1;
        private ObjectiveKind _objectiveKind;
        private Vector3 _objectivePosition;
        private bool _objectiveHasPosition;

        private int _scoreTotal;
        private bool _gameWon;
        private float _adoptUntil = float.NegativeInfinity;
        private bool _disposed;

        public ObjectiveMirrorModel(IDomainBus domain, IClock clock, ObjectiveMirrorSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _settings = settings.Resolved();

            _subscriptions.Add(_domain.Subscribe<ObjectivePhaseObserved>(OnPhaseObserved));
            _subscriptions.Add(_domain.Subscribe<SubObjectiveObserved>(OnSubObjectiveObserved));
            _subscriptions.Add(_domain.Subscribe<StreakChanged>(OnStreakChanged));
            _subscriptions.Add(_domain.Subscribe<ScoreChanged>(OnScoreChanged));
            _subscriptions.Add(_domain.Subscribe<WorldResyncRequested>(OnResync));
        }

        /// <summary>Ajustes efectivos.</summary>
        public ObjectiveMirrorSettings Settings => _settings;

        /// <summary>true si hay una misión en curso.</summary>
        public bool HasOpenMission => _hasMission && _missionOpen;

        /// <summary>Misión actual (o la última, si está cerrada); -1 si nunca hubo.</summary>
        public int MissionId => _hasMission ? _missionId : -1;

        /// <summary>Objetivo activo; -1 si no hay.</summary>
        public int ObjectiveIndex => _objectiveIndex;

        /// <summary>true si ya se publicó la victoria (hasta un reinicio o salto hacia atrás).</summary>
        public bool GameWonPublished => _gameWon;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
            _subObjectivesDone.Clear();
            _repeatableTimes.Clear();
        }

        // ---------------------------------------------------------------- fases

        private void OnPhaseObserved(in ObjectivePhaseObserved observed)
        {
            if (!_settings.IncludeTutorial && observed.Track == MissionTrack.Tutorial)
            {
                return;
            }

            if (IsRepeat(observed))
            {
                return;
            }

            Remember(observed);
            bool adopting = _clock.Time <= _adoptUntil;
            _adoptUntil = float.NegativeInfinity;
            bool silent = (observed.IsJumpBack && !IsSceneStart(observed)) || adopting;
            if (silent)
            {
                Adopt(observed);
                return;
            }

            if (HasOpenMission)
            {
                Fold(observed);
            }

            switch (observed.Outcome)
            {
                case PhaseOutcome.Victory:
                    CloseObjective();
                    CompleteMission();
                    if (!_gameWon)
                    {
                        _gameWon = true;
                        _domain.Publish(new GameWon(_scoreTotal, _runSeconds, observed.Position, observed.HasPosition));
                    }

                    return;

                case PhaseOutcome.Defeat:
                    if (HasOpenMission)
                    {
                        _missionOpen = false;
                        _objectiveIndex = -1;
                        _domain.Publish(new MissionFailed(_missionId, _settings.DefeatReason));
                    }

                    return;
            }

            if (!_hasMission || observed.MissionId != _missionId)
            {
                if (_hasMission)
                {
                    CloseObjective();
                    CompleteMission();
                }

                StartMission(observed);
                Activate(observed);
                return;
            }

            if (!_missionOpen)
            {
                Adopt(observed);   // reintento de una misión ya cerrada
                return;
            }

            if (observed.ObjectiveIndex != _objectiveIndex)
            {
                CloseObjective();
                Activate(observed);
            }
        }

        /// <summary>
        /// El puente marca como salto la primera fase de la escena (PED-W12-02); si además es el primer objetivo de un
        /// guion recién empezado (fase anterior -1, sin misión todavía), es el arranque de la partida y se anuncia.
        /// </summary>
        private bool IsSceneStart(in ObjectivePhaseObserved observed)
        {
            return !_settings.SkipSceneStartAnnouncement && !_hasMission && observed.PreviousPhase < 0
                && observed.ObjectiveIndex == 0 && observed.Outcome == PhaseOutcome.InProgress;
        }

        private bool IsRepeat(in ObjectivePhaseObserved observed)
        {
            return _hasLast && observed.Track == _lastTrack && observed.Phase == _lastPhase
                && observed.PreviousPhase == _lastPrevious && observed.MissionId == _lastMission
                && observed.ObjectiveIndex == _lastObjective && observed.Outcome == _lastOutcome;
        }

        private void Remember(in ObjectivePhaseObserved observed)
        {
            _hasLast = true;
            _lastTrack = observed.Track;
            _lastPhase = observed.Phase;
            _lastPrevious = observed.PreviousPhase;
            _lastMission = observed.MissionId;
            _lastObjective = observed.ObjectiveIndex;
            _lastOutcome = observed.Outcome;
        }

        private void Adopt(in ObjectivePhaseObserved observed)
        {
            _hasMission = true;
            _missionId = observed.MissionId;
            _missionOpen = observed.Outcome == PhaseOutcome.InProgress;
            _gameWon = observed.Outcome == PhaseOutcome.Victory;
            StartStats(observed);
            _objectiveIndex = -1;
            if (_missionOpen)
            {
                Activate(observed);
            }
        }

        private void StartMission(in ObjectivePhaseObserved observed)
        {
            _hasMission = true;
            _missionId = observed.MissionId;
            _missionOpen = true;
            StartStats(observed);
            _objectiveIndex = -1;
            _domain.Publish(new MissionStarted(observed.MissionId, observed.Segment));
        }

        private void StartStats(in ObjectivePhaseObserved observed)
        {
            _killsStart = _killsMax = Math.Max(0, observed.Kills);
            _headshotsStart = _headshotsMax = Math.Max(0, observed.Headshots);
            _secondsStart = _secondsMax = MirrorMath.NonNegative(observed.MissionSeconds);
            _bestStreak = 0;
            _scoreAtStart = _scoreTotal;
            _missionClockStart = _clock.Time;
        }

        private void Fold(in ObjectivePhaseObserved observed)
        {
            _killsMax = Math.Max(_killsMax, observed.Kills);
            _headshotsMax = Math.Max(_headshotsMax, observed.Headshots);
            _secondsMax = Mathf.Max(_secondsMax, MirrorMath.NonNegative(observed.MissionSeconds));
        }

        private void Activate(in ObjectivePhaseObserved observed)
        {
            if (observed.ObjectiveIndex < 0)
            {
                return;
            }

            _objectiveIndex = observed.ObjectiveIndex;
            _objectiveKind = observed.Kind;
            _objectivePosition = observed.Position;
            _objectiveHasPosition = observed.HasPosition;
            _domain.Publish(new ObjectiveActivated(
                _missionId, _objectiveIndex, _objectiveKind, _objectivePosition, _objectiveHasPosition));
        }

        private void CloseObjective()
        {
            if (_objectiveIndex < 0)
            {
                return;
            }

            int index = _objectiveIndex;
            _objectiveIndex = -1;
            _domain.Publish(new ObjectiveCompleted(_missionId, index, _objectiveKind, _objectivePosition, _objectiveHasPosition));
        }

        private void CompleteMission()
        {
            if (!HasOpenMission)
            {
                return;
            }

            _missionOpen = false;
            float seconds = _secondsMax - _secondsStart;
            if (!(seconds > 0f))
            {
                seconds = Mathf.Max(0f, _clock.Time - _missionClockStart);
            }

            _runSeconds += seconds;
            _domain.Publish(new MissionCompleted(
                _missionId, seconds, _killsMax - _killsStart, _headshotsMax - _headshotsStart, _bestStreak,
                _scoreTotal - _scoreAtStart));
        }

        // ---------------------------------------------------------------- sub-objetivos y datos de otros modelos

        private void OnSubObjectiveObserved(in SubObjectiveObserved observed)
        {
            if (observed.Stage != SubObjectiveStage.Completed)
            {
                return;
            }

            long key = ((long)observed.Kind << 32) | (uint)observed.Subject.Value;
            bool repeatable = observed.Kind == SubObjectiveKind.Revive || observed.Subject.IsNone;
            if (repeatable)
            {
                float now = _clock.Time;
                if (_repeatableTimes.TryGetValue(key, out float last) && now >= last
                    && now - last <= _settings.RepeatableDedupeSeconds)
                {
                    return;
                }

                _repeatableTimes[key] = now;
            }
            else if (!_subObjectivesDone.Add(key))
            {
                return;
            }

            _domain.Publish(new SubObjectiveCompleted(
                observed.Kind, observed.Subject, observed.Instigator, observed.ObjectiveIndex, observed.Position));
        }

        private void OnStreakChanged(in StreakChanged fact)
        {
            if (fact.Level > _bestStreak)
            {
                _bestStreak = fact.Level;
            }
        }

        private void OnScoreChanged(in ScoreChanged fact)
        {
            _scoreTotal = fact.Total;
        }

        private void OnResync(in WorldResyncRequested request)
        {
            if (!ResyncPolicy.IsHard(request.Reason))
            {
                return;
            }

            _adoptUntil = _clock.Time + _settings.ResyncAdoptSeconds;
            _hasLast = false;
            _subObjectivesDone.Clear();
            _repeatableTimes.Clear();
        }
    }
}
