// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Llama continua (SH-TR-03). Active true al empezar y false al terminar, con el mismo FlameId.</summary>
    public readonly struct FlameCue : ICue
    {
        /// <summary>Identificador de la llama.</summary>
        public readonly int FlameId;

        /// <summary>Base de la llama (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Tamaño (metros).</summary>
        public readonly float Size;

        /// <summary>Intensidad (0..1).</summary>
        public readonly float Intensity01;

        /// <summary>true = encendida; false = apagar.</summary>
        public readonly bool Active;

        public FlameCue(int flameId, Vector3 position, float size, float intensity01, bool active)
        {
            FlameId = flameId;
            Position = position;
            Size = size;
            Intensity01 = intensity01;
            Active = active;
        }
    }
}
