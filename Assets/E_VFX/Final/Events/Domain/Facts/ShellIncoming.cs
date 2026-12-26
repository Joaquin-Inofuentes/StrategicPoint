// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Domain
{
    /// <summary>Aviso de un proyectil en camino (lo publica BombardmentModel con anticipación).</summary>
    public readonly struct ShellIncoming : IDomainEvent
    {
        /// <summary>Índice del proyectil dentro del bombardeo.</summary>
        public readonly int ShellIndex;

        /// <summary>Punto de impacto previsto (mundo).</summary>
        public readonly Vector3 ImpactPoint;

        /// <summary>Segundos que faltan para el impacto.</summary>
        public readonly float SecondsToImpact;

        /// <summary>Radio de la explosión prevista.</summary>
        public readonly float Radius;

        public ShellIncoming(int shellIndex, Vector3 impactPoint, float secondsToImpact, float radius)
        {
            ShellIndex = shellIndex;
            ImpactPoint = impactPoint;
            SecondsToImpact = secondsToImpact;
            Radius = radius;
        }
    }
}
