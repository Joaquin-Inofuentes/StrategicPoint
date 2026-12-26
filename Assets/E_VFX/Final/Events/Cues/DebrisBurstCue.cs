// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Escombros (PS-02).</summary>
    public readonly struct DebrisBurstCue : ICue
    {
        /// <summary>Origen (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Dirección principal (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        /// <summary>Material de los escombros.</summary>
        public readonly SurfaceKind Material;

        /// <summary>Cantidad (0..1).</summary>
        public readonly float Amount01;

        /// <summary>true = escombros incandescentes.</summary>
        public readonly bool Hot;

        public DebrisBurstCue(Vector3 position, Vector3 direction, SurfaceKind material, float amount01, bool hot)
        {
            Position = position;
            Direction = direction;
            Material = material;
            Amount01 = amount01;
            Hot = hot;
        }
    }
}
