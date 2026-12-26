// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>El fuego pasó de un nodo a otro.</summary>
    public readonly struct FireSpread : IDomainEvent
    {
        /// <summary>Nodo de origen.</summary>
        public readonly EntityId From;

        /// <summary>Nodo contagiado.</summary>
        public readonly EntityId To;

        /// <summary>Posición del origen (mundo).</summary>
        public readonly Vector3 FromPosition;

        /// <summary>Posición del contagiado (mundo).</summary>
        public readonly Vector3 ToPosition;

        public FireSpread(EntityId from, EntityId to, Vector3 fromPosition, Vector3 toPosition)
        {
            From = from;
            To = to;
            FromPosition = fromPosition;
            ToPosition = toPosition;
        }
    }
}
