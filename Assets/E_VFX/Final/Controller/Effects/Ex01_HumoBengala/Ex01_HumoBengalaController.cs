// VFXFinal · A6 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Controller del humo de bengala (EX-01, efecto 24): <see cref="SignalFlareStarted"/> -> <see cref="SignalSmokeCue"/>
    /// activo (id, posición, color); <see cref="SignalFlareEnded"/> -> el mismo cue inactivo. Recuerda posición y color de
    /// cada bengala encendida porque el fin sólo trae el id; un fin de una bengala desconocida (o repetido) no publica.
    /// </summary>
    public sealed class Ex01_HumoBengalaController : ControllerBase
    {
        private readonly Dictionary<int, SignalSmokeCue> _lit = new Dictionary<int, SignalSmokeCue>();

        public Ex01_HumoBengalaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
            : base(domain, cues, clock, log)
        {
            On<SignalFlareStarted>(OnStarted);
            On<SignalFlareEnded>(OnEnded);
        }

        /// <summary>Bengalas encendidas que conoce el controller.</summary>
        public int LitCount => _lit.Count;

        /// <summary>Cuántos cues publicó (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        private void OnStarted(in SignalFlareStarted fact)
        {
            var cue = new SignalSmokeCue(fact.FlareId, fact.Position, fact.Color, true);
            _lit[fact.FlareId] = cue;
            Publish(in cue);
        }

        private void OnEnded(in SignalFlareEnded fact)
        {
            if (!_lit.TryGetValue(fact.FlareId, out SignalSmokeCue started))
            {
                return;
            }

            _lit.Remove(fact.FlareId);
            var cue = new SignalSmokeCue(fact.FlareId, started.Position, started.Color, false);
            Publish(in cue);
        }

        private void Publish(in SignalSmokeCue cue)
        {
            PublishedCount++;
            Cues.Publish(in cue);
        }

        /// <summary>Posición recordada de una bengala encendida (para diagnóstico).</summary>
        public bool TryGetPosition(int flareId, out Vector3 position)
        {
            if (_lit.TryGetValue(flareId, out SignalSmokeCue cue))
            {
                position = cue.Position;
                return true;
            }

            position = Vector3.zero;
            return false;
        }
    }
}
