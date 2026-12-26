// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// Fuego del juego, muestreado por la sonda (5 Hz). Radius = 0: un objeto que arde (IgnitionStarted,
    /// BurnProgressChanged, BurnedOut); Radius &gt; 0: un incendio de área (FireAreaStarted y FireAreaEnded). Lo
    /// traduce CombustionMirrorModel. Comando del contrato v2-SP: lo publica sólo el puente (SpFireProbe).
    /// </summary>
    public readonly struct IgnitionObserved : IDomainCommand
    {
        /// <summary>Objeto o área que arde.</summary>
        public readonly EntityId Id;

        /// <summary>Se encendió, sigue ardiendo o se apagó.</summary>
        public readonly IgnitionState State;

        /// <summary>Punto del fuego (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Radio del área en metros (0 = un objeto).</summary>
        public readonly float Radius;

        /// <summary>Cuánto se quemó (0..1).</summary>
        public readonly float Burn01;

        /// <summary>Calor actual (0..1).</summary>
        public readonly float Heat01;

        /// <summary>Duración prevista del área, en segundos (0 si no se sabe).</summary>
        public readonly float DurationSeconds;

        public IgnitionObserved(
            EntityId id, IgnitionState state, Vector3 point, float radius, float burn01, float heat01,
            float durationSeconds)
        {
            Id = id;
            State = state;
            Point = point;
            Radius = radius;
            Burn01 = burn01;
            Heat01 = heat01;
            DurationSeconds = durationSeconds;
        }
    }
}
