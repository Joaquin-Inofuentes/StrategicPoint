// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Silbido de un proyectil en camino (EC-01).</summary>
    public readonly struct ShellWhistleCue : ICue
    {
        /// <summary>Índice del proyectil.</summary>
        public readonly int ShellIndex;

        /// <summary>Punto de impacto previsto (mundo).</summary>
        public readonly Vector3 ImpactPoint;

        /// <summary>Segundos que faltan para el impacto.</summary>
        public readonly float SecondsToImpact;

        public ShellWhistleCue(int shellIndex, Vector3 impactPoint, float secondsToImpact)
        {
            ShellIndex = shellIndex;
            ImpactPoint = impactPoint;
            SecondsToImpact = secondsToImpact;
        }
    }
}
