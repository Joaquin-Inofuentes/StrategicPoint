// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Terminó un área de fuego.</summary>
    public readonly struct FireAreaEnded : IDomainEvent
    {
        /// <summary>Identificador del área.</summary>
        public readonly int AreaId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        public FireAreaEnded(int areaId, Vector3 position)
        {
            AreaId = areaId;
            Position = position;
        }
    }
}
