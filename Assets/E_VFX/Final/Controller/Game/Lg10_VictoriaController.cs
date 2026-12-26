// VFXFinal · WP-24 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// LG-10 · Victoria. <c>GameWon</c> (de <c>ObjectiveMirrorModel</c>, WP-11) → <see cref="VictoryFinaleCue"/> con el
    /// punto y el puntaje total, sonido <c>Victory</c> y, agendados con el planificador del ámbito, los sonidos
    /// <c>FlareLaunch</c> y <c>FlareBurst</c> de cada bengala en los mismos tiempos que la vista (salida i = primera +
    /// i x intervalo; estallido = salida + vuelo).
    /// <para>Punto: el del hecho (la extracción); si el juego no dio uno, el del último objetivo activado o cumplido; si
    /// tampoco, el origen con un aviso. Un segundo <c>GameWon</c> reinicia la agenda. Todo sale por <c>Cues</c> (en el
    /// juego, la compuerta de "LG-10": apagado, los sonidos agendados tampoco salen). Al cerrar el ámbito se cancela lo
    /// agendado sin publicar. Acá no hay tiempo de Unity: la toma final y su cámara son del juego.</para>
    /// </summary>
    public sealed class Lg10_VictoriaController : ControllerBase
    {
        /// <summary>Misión del tramo Bosque de la Operación (<c>MissionIds.OperationForest</c>): su cierre también festeja.</summary>
        private const int ForestMissionId = 1;

        private readonly IScheduler _scheduler;
        private readonly Lg10_VictoriaControllerSettings _settings;
        private readonly List<IScheduledCall> _pending = new List<IScheduledCall>();

        private Vector3 _lastObjective;
        private bool _hasObjective;

        public Lg10_VictoriaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IScheduler scheduler,
            Lg10_VictoriaControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
            _settings = settings.Sanitized();
            On<ObjectiveActivated>(OnObjectiveActivated);
            On<ObjectiveCompleted>(OnObjectiveCompleted);
            On<GameWon>(OnGameWon);
            On<MissionCompleted>(OnMissionCompleted);
        }

        /// <summary>Ajustes efectivos (ya saneados).</summary>
        public Lg10_VictoriaControllerSettings Settings => _settings;

        /// <summary>Finales publicados (pruebas y diagnóstico).</summary>
        public int FinaleCount { get; private set; }

        /// <summary>Punto del último final.</summary>
        public Vector3 LastPosition { get; private set; }

        /// <summary>Sonidos de bengala agendados que todavía no salieron.</summary>
        public int PendingSounds
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _pending.Count; i++)
                {
                    if (_pending[i] != null && _pending[i].IsPending)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        private void OnObjectiveActivated(in ObjectiveActivated fact)
        {
            Remember(fact.Position, fact.HasPosition);
        }

        private void OnObjectiveCompleted(in ObjectiveCompleted fact)
        {
            Remember(fact.Position, fact.HasPosition);
        }

        private void Remember(Vector3 position, bool hasPosition)
        {
            if (!hasPosition)
            {
                return;
            }

            _lastObjective = position;
            _hasObjective = true;
        }

        private void OnGameWon(in GameWon fact)
        {
            Vector3 position;
            if (fact.HasPosition)
            {
                position = fact.Position;
            }
            else if (_hasObjective)
            {
                position = _lastObjective;
            }
            else
            {
                position = Vector3.zero;
                Log.Warn("Lg10_VictoriaController: GameWon sin punto y sin objetivos con punto; el final va al origen.");
            }

            Finale(position, fact.TotalScore);
        }

        private void OnMissionCompleted(in MissionCompleted fact)
        {
            if (fact.MissionId == ForestMissionId && _hasObjective)
            {
                Finale(_lastObjective, fact.Score);
            }
        }

        private void Finale(Vector3 position, int score)
        {
            CancelPending();
            FinaleCount++;
            LastPosition = position;
            Cues.Publish(new VictoryFinaleCue(position, Math.Max(0, score)));
            Cues.Publish(new SoundCue(SoundId.Victory, position, _settings.VictoryVolume, 1f));

            Vector3 burstPoint = position + Vector3.up * _settings.BurstHeight;
            for (int i = 0; i < _settings.FlareCount; i++)
            {
                float pitch = _settings.PitchFor(i);
                _pending.Add(_scheduler.After(_settings.LaunchTime(i),
                    () => Cues.Publish(new SoundCue(SoundId.FlareLaunch, position, _settings.LaunchVolume, pitch))));
                _pending.Add(_scheduler.After(_settings.BurstTime(i),
                    () => Cues.Publish(new SoundCue(SoundId.FlareBurst, burstPoint, _settings.BurstVolume, 2f - pitch))));
            }
        }

        private void CancelPending()
        {
            for (int i = 0; i < _pending.Count; i++)
            {
                IScheduledCall call = _pending[i];
                if (call != null && call.IsPending)
                {
                    call.Cancel();
                }
            }

            _pending.Clear();
        }

        protected override void OnDispose()
        {
            CancelPending();
        }
    }
}
