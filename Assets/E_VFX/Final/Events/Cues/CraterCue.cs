// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Cráter (EX-05). Active false = se recicló.</summary>
    public readonly struct CraterCue : ICue
    {
        /// <summary>Identificador del cráter.</summary>
        public readonly int CraterId;

        /// <summary>Centro (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Normal del suelo.</summary>
        public readonly Vector3 Normal;

        /// <summary>Radio.</summary>
        public readonly float Radius;

        /// <summary>Material del suelo.</summary>
        public readonly SurfaceKind Surface;

        /// <summary>true = mostrar; false = retirar.</summary>
        public readonly bool Active;

        public CraterCue(int craterId, Vector3 position, Vector3 normal, float radius, SurfaceKind surface, bool active)
        {
            CraterId = craterId;
            Position = position;
            Normal = normal;
            Radius = radius;
            Surface = surface;
            Active = active;
        }
    }
}
