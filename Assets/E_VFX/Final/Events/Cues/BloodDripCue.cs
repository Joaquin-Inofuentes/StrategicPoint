// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Sangre que escurre sobre una superficie (SH-OP-04).</summary>
    public readonly struct BloodDripCue : ICue
    {
        /// <summary>Objeto al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Punto de la herida (mundo).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>Normal de la superficie en ese punto.</summary>
        public readonly Vector3 Normal;

        /// <summary>Cantidad (0..1).</summary>
        public readonly float Amount01;

        public BloodDripCue(EntityId target, Vector3 worldPoint, Vector3 normal, float amount01)
        {
            Target = target;
            WorldPoint = worldPoint;
            Normal = normal;
            Amount01 = amount01;
        }
    }
}
