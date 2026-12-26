// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Fuego con chispas (PS-03). Emisor continuo: Active true al empezar y false al terminar.</summary>
    public readonly struct FireFxCue : ICue
    {
        /// <summary>Identificador del fuego.</summary>
        public readonly int FireId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Intensidad (0..1).</summary>
        public readonly float Intensity01;

        /// <summary>true = encendido; false = apagar.</summary>
        public readonly bool Active;

        public FireFxCue(int fireId, Vector3 position, float radius, float intensity01, bool active)
        {
            FireId = fireId;
            Position = position;
            Radius = radius;
            Intensity01 = intensity01;
            Active = active;
        }
    }
}
