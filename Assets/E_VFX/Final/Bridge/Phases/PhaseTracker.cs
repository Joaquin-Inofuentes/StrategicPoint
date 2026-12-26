// VFXFinal · WP-12 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Sigue la fase de un guion del juego. La sonda le pasa el valor crudo (por sondeo de
    /// <c>OperacionDirector.Instancia.Fase</c>, una comparación por cuadro, o desde <c>MisionDirector.CambioDeFase</c>)
    /// y el rastreador dice si hay algo que publicar y con qué significado:
    /// avance de a una o salteando fases (SaltarA hacia adelante: <see cref="PhaseTransition.SkippedPhases"/>),
    /// retroceso (carga de partida, SaltarA hacia atrás: <see cref="PhaseTransition.IsJumpBack"/>), victoria y derrota
    /// (conservan el tramo en curso), vuelta desde un final (reinicio) y resincronización pedida
    /// (<see cref="RequestResync"/>: la próxima observación se publica aunque la fase no cambie).
    /// Repetir la misma fase no publica nada. Sin escena, sin reloj.
    /// </summary>
    public sealed class PhaseTracker
    {
        private readonly PhaseMap _map;
        private bool _hasCurrent;
        private PhaseInfo _current;
        private bool _hasInProgress;
        private LevelTheme _inProgressSegment;
        private int _inProgressMission;
        private LevelTheme _publishedSegment;
        private bool _resyncPending;

        public PhaseTracker(PhaseMap map)
        {
            _map = map ?? throw new ArgumentNullException(nameof(map));
            Reset();
        }

        public MissionTrack Track => _map.Track;

        /// <summary>true si ya vio alguna fase desde el último <see cref="Reset"/>.</summary>
        public bool HasPhase => _hasCurrent;

        /// <summary>Fase cruda actual (-1 si no hay).</summary>
        public int CurrentPhase => _hasCurrent ? _current.RawPhase : -1;

        /// <summary>Tramo publicado por última vez (el de respaldo si todavía no hubo fase).</summary>
        public LevelTheme CurrentSegment => _hasCurrent ? _publishedSegment : _map.FallbackSegment;

        /// <summary>true si hay una resincronización pendiente.</summary>
        public bool ResyncPending => _resyncPending;

        /// <summary>
        /// La próxima observación se publica aunque sea la misma fase, marcada como salto atrás (partida restaurada,
        /// salto de fase, sector cargado: <c>WorldResyncRequested</c>).
        /// </summary>
        public void RequestResync()
        {
            _resyncPending = true;
        }

        /// <summary>Olvida todo (cambio de escena, el director desapareció). La próxima fase será la primera.</summary>
        public void Reset()
        {
            _hasCurrent = false;
            _current = default;
            _hasInProgress = false;
            _inProgressSegment = _map.FallbackSegment;
            _inProgressMission = _map.FallbackMissionId;
            _publishedSegment = _map.FallbackSegment;
            _resyncPending = false;
        }

        /// <summary>
        /// Informa la fase cruda vista ahora. Devuelve true (con <paramref name="transition"/>) si hay que publicar
        /// <c>ObjectivePhaseObserved</c>. Un valor negativo significa "no hay director": no publica ni olvida.
        /// </summary>
        public bool Observe(int rawPhase, out PhaseTransition transition)
        {
            transition = default;
            if (rawPhase < 0)
            {
                return false;
            }

            if (_hasCurrent && rawPhase == _current.RawPhase && !_resyncPending)
            {
                return false;
            }

            PhaseInfo next = _map.Resolve(rawPhase);
            bool first = !_hasCurrent;
            int previous = first ? -1 : _current.RawPhase;
            bool jumpBack = _resyncPending;
            int skipped = 0;
            if (!first && !jumpBack)
            {
                if (_current.IsTerminal && !next.IsTerminal)
                {
                    jumpBack = true;   // de un final a una fase en curso: reinicio o carga
                }
                else if (!_current.IsTerminal && !next.IsTerminal)
                {
                    jumpBack = next.Order < _current.Order;
                    skipped = jumpBack ? 0 : Math.Max(0, next.Order - _current.Order - 1);
                }
            }

            LevelTheme segment;
            int missionId;
            if (next.IsTerminal)
            {
                segment = _hasInProgress ? _inProgressSegment : next.Segment;
                missionId = _hasInProgress ? _inProgressMission : next.MissionId;
            }
            else
            {
                segment = next.Segment;
                missionId = next.MissionId;
                _hasInProgress = true;
                _inProgressSegment = segment;
                _inProgressMission = missionId;
            }

            bool segmentChanged = first || segment != _publishedSegment;
            transition = new PhaseTransition(
                _map.Track, rawPhase, previous, missionId, next.ObjectiveIndex, next.Kind, next.Outcome, segment, jumpBack,
                skipped, first, segmentChanged);

            _hasCurrent = true;
            _current = next;
            _publishedSegment = segment;
            _resyncPending = false;
            return true;
        }
    }
}
