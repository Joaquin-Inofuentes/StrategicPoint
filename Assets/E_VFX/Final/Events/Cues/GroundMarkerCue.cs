// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Marca en el piso del punto de impacto (EC-01). Emisor continuo: Active false = retirar.</summary>
    public readonly struct GroundMarkerCue : ICue
    {
        /// <summary>Identificador de la marca.</summary>
        public readonly int MarkerId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Segundos que faltan para el impacto.</summary>
        public readonly float SecondsToImpact;

        /// <summary>true = mostrar; false = retirar.</summary>
        public readonly bool Active;

        public GroundMarkerCue(int markerId, Vector3 position, float radius, float secondsToImpact, bool active)
        {
            MarkerId = markerId;
            Position = position;
            Radius = radius;
            SecondsToImpact = secondsToImpact;
            Active = active;
        }
    }
}
