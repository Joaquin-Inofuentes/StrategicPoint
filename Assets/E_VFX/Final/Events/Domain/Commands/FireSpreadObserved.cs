// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>
    /// El fuego pasó de un objeto a otro (contagio vegetal del juego, sonda de fuego). Se publica como FireSpread.
    /// Comando del contrato v2-SP: lo publica sólo el puente (SpFireProbe).
    /// </summary>
    public readonly struct FireSpreadObserved : IDomainCommand
    {
        /// <summary>Objeto que contagió.</summary>
        public readonly EntityId From;

        /// <summary>Objeto contagiado.</summary>
        public readonly EntityId To;

        /// <summary>Posición del que contagió (mundo).</summary>
        public readonly Vector3 FromPosition;

        /// <summary>Posición del contagiado (mundo).</summary>
        public readonly Vector3 ToPosition;

        public FireSpreadObserved(EntityId from, EntityId to, Vector3 fromPosition, Vector3 toPosition)
        {
            From = from;
            To = to;
            FromPosition = fromPosition;
            ToPosition = toPosition;
        }
    }
}
