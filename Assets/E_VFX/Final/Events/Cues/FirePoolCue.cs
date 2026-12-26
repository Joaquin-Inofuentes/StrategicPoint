// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Charco de fuego de la granada incendiaria (EC-02). Emisor continuo: Active false = apagar.</summary>
    public readonly struct FirePoolCue : ICue
    {
        /// <summary>Identificador del área.</summary>
        public readonly int AreaId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Duración prevista.</summary>
        public readonly float DurationSeconds;

        /// <summary>true = encendido; false = apagar.</summary>
        public readonly bool Active;

        public FirePoolCue(int areaId, Vector3 position, float radius, float durationSeconds, bool active)
        {
            AreaId = areaId;
            Position = position;
            Radius = radius;
            DurationSeconds = durationSeconds;
            Active = active;
        }
    }
}
