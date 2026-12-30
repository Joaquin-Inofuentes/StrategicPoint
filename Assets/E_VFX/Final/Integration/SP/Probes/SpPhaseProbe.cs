// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Probes
{
    /// <summary>
    /// Fase de la misión → <c>ObjectivePhaseObserved</c> (anexo D SP, 4: cada cuadro, una comparación). El valor crudo sale
    /// de <see cref="SpMissionState.RawPhase"/>; <see cref="PhaseTracker"/> (WP-12) decide si hay algo que publicar.
    /// <c>MisionDirector.CambioDeFase</c> no se escucha: el sondeo por cuadro lo ve igual y sin gancho de instancia.
    /// Reglas de orden (PED-W11-01, PED-W11-02, PED-W12-02):
    /// <list type="bullet">
    /// <item>Mientras el juego restaura una partida no muestrea (la fase intermedia no se gasta).</item>
    /// <item>Partida restaurada: <c>SpSaveAdapter</c> publica <c>WorldResyncRequested(SaveRestored)</c> y llama a
    /// <see cref="RequestResync"/>; la fase siguiente sale con <c>IsJumpBack</c>.</item>
    /// <item>Salto que el rastreador detecta solo (retroceso, vuelta desde un final o fases salteadas por
    /// <c>SaltarA</c>): primero <c>WorldResyncRequested(PhaseJump)</c>, después la fase. Nunca por carga de sector.</item>
    /// <item><c>PreviousPhase = -1</c> sólo en la primera fase de la escena (lo garantiza el rastreador).</item>
    /// </list>
    /// Actualiza el objetivo en curso y el tramo (superficie del suelo) del contexto.
    /// </summary>
    public sealed class SpPhaseProbe : ISpProbe
    {
        private readonly SpBridgeContext _context;
        private readonly PhaseTracker _tracker;

        public SpPhaseProbe(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _tracker = context.HasTrack ? new PhaseTracker(MapFor(context)) : null;
        }

        private static PhaseMap MapFor(SpBridgeContext context)
        {
            // La campaña comparte guion y cambia de tramo según la escena.
            if (context.Track == MissionTrack.Campaign && SpSceneTable.TryTheme(context.SceneName, out LevelTheme theme))
            {
                return PhaseMap.Campaign(theme);
            }

            return PhaseMap.For(context.Track);
        }

        /// <summary>false en escenas sin guion conocido (no publica).</summary>
        public bool HasTracker => _tracker != null;

        /// <summary>Fase cruda publicada por última vez (-1 si ninguna).</summary>
        public int CurrentPhase => _tracker?.CurrentPhase ?? -1;

        /// <summary>La próxima fase observada se publica aunque no cambie, como salto atrás.</summary>
        public void RequestResync()
        {
            _tracker?.RequestResync();
        }

        public void Sample(float now)
        {
            if (_tracker == null || _context.Commands.IsMuted)
            {
                return;
            }

            bool resyncRequested = _tracker.ResyncPending;
            if (!_tracker.Observe(SpMissionState.RawPhase(_context.Track), out PhaseTransition transition))
            {
                return;
            }

            if (!resyncRequested && !transition.IsFirst && (transition.IsJumpBack || transition.SkippedPhases > 0))
            {
                _context.Commands.Publish(new WorldResyncRequested(ResyncReason.PhaseJump));
                _context.ResetWorldMemory();
            }

            _context.ObjectiveIndex = transition.ObjectiveIndex;
            _context.Surfaces.SetTheme(transition.Segment);
            bool hasPosition = SpMissionState.TryObjectivePosition(_context.Track, transition.ObjectiveIndex, out Vector3 position);
            _context.Commands.Publish(transition.ToCommand(position, hasPosition, SpMissionState.Kills(), SpMissionState.Headshots(),
                SpMissionState.MissionSeconds()));
        }
    }
}
