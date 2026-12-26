// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Viento para vegetación, llamas, humo, clima y atmósfera.</summary>
    public readonly struct WindCue : ICue
    {
        /// <summary>Dirección normalizada (mundo).</summary>
        public readonly Vector3 Direction;

        /// <summary>Fuerza normalizada (0..1).</summary>
        public readonly float Strength01;

        /// <summary>Ráfaga (0..1).</summary>
        public readonly float Gust01;

        public WindCue(Vector3 direction, float strength01, float gust01)
        {
            Direction = direction;
            Strength01 = strength01;
            Gust01 = gust01;
        }
    }
}
