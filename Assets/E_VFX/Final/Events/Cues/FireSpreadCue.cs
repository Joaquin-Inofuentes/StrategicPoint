// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Arco de chispas de un contagio de fuego (EX-02).</summary>
    public readonly struct FireSpreadCue : ICue
    {
        /// <summary>Origen del contagio (mundo).</summary>
        public readonly Vector3 From;

        /// <summary>Destino del contagio (mundo).</summary>
        public readonly Vector3 To;

        public FireSpreadCue(Vector3 from, Vector3 to)
        {
            From = from;
            To = to;
        }
    }
}
