// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Empujón radial a la vegetación, por ejemplo por una explosión (SH-TR-01).</summary>
    public readonly struct FoliageImpulseCue : ICue
    {
        /// <summary>Centro del empujón (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Fuerza (0..1).</summary>
        public readonly float Strength01;

        public FoliageImpulseCue(Vector3 position, float radius, float strength01)
        {
            Position = position;
            Radius = radius;
            Strength01 = strength01;
        }
    }
}
