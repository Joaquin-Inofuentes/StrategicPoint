// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Distorsión por calor (SH-EL-04). Emisor continuo: Active true al empezar y false al terminar.</summary>
    public readonly struct HeatHazeCue : ICue
    {
        /// <summary>Identificador de la fuente de calor.</summary>
        public readonly int SourceId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Fuerza (0..1).</summary>
        public readonly float Strength01;

        /// <summary>true = activa; false = apagar.</summary>
        public readonly bool Active;

        public HeatHazeCue(int sourceId, Vector3 position, float radius, float strength01, bool active)
        {
            SourceId = sourceId;
            Position = position;
            Radius = radius;
            Strength01 = strength01;
            Active = active;
        }
    }
}
