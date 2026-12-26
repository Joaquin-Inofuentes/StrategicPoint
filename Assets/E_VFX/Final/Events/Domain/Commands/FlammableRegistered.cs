// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Alta de un nodo inflamable (lo escucha CombustionModel).</summary>
    public readonly struct FlammableRegistered : IDomainCommand
    {
        /// <summary>Identificador del nodo.</summary>
        public readonly EntityId Id;

        /// <summary>Posición de mundo.</summary>
        public readonly Vector3 Position;

        /// <summary>Radio de contagio hacia los vecinos.</summary>
        public readonly float Radius;

        /// <summary>Combustible: cuanto más, más tarda en consumirse.</summary>
        public readonly float Fuel;

        /// <summary>Intensidad mínima (0..1) que lo enciende.</summary>
        public readonly float IgnitionThreshold;

        public FlammableRegistered(EntityId id, Vector3 position, float radius, float fuel, float ignitionThreshold)
        {
            Id = id;
            Position = position;
            Radius = radius;
            Fuel = fuel;
            IgnitionThreshold = ignitionThreshold;
        }
    }
}
