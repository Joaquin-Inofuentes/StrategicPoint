// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Humo de bengala de señal (EX-01). Emisor continuo: Active false = apagar.</summary>
    public readonly struct SignalSmokeCue : ICue
    {
        /// <summary>Identificador de la bengala.</summary>
        public readonly int FlareId;

        /// <summary>Posición (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Color del humo.</summary>
        public readonly SignalColor Color;

        /// <summary>true = humeando; false = apagar.</summary>
        public readonly bool Active;

        public SignalSmokeCue(int flareId, Vector3 position, SignalColor color, bool active)
        {
            FlareId = flareId;
            Position = position;
            Color = color;
            Active = active;
        }
    }
}
