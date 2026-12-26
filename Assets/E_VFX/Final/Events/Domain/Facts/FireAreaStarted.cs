// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Empezó un área de fuego (granada incendiaria).</summary>
    public readonly struct FireAreaStarted : IDomainEvent
    {
        /// <summary>Identificador del área.</summary>
        public readonly int AreaId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Duración prevista.</summary>
        public readonly float DurationSeconds;

        public FireAreaStarted(int areaId, Vector3 position, float radius, float durationSeconds)
        {
            AreaId = areaId;
            Position = position;
            Radius = radius;
            DurationSeconds = durationSeconds;
        }
    }
}
