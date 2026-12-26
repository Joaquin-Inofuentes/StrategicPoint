// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Pedido de encendido. Con Target None enciende por zona (Point + Radius).</summary>
    public readonly struct IgniteRequested : IDomainCommand
    {
        /// <summary>Nodo a encender; None = todos los nodos dentro de Radius alrededor de Point.</summary>
        public readonly EntityId Target;

        /// <summary>Punto de encendido (mundo).</summary>
        public readonly Vector3 Point;

        /// <summary>Radio de la zona (sólo si Target es None).</summary>
        public readonly float Radius;

        /// <summary>Intensidad del encendido (0..1); se compara con el umbral de cada nodo.</summary>
        public readonly float Intensity01;

        public IgniteRequested(EntityId target, Vector3 point, float radius, float intensity01)
        {
            Target = target;
            Point = point;
            Radius = radius;
            Intensity01 = intensity01;
        }
    }
}
