// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Daño visible sobre la superficie de un destruible (SH-OP-01).</summary>
    public readonly struct SurfaceDamageCue : ICue
    {
        /// <summary>Destruible al que va dirigido (cada vista compara con su EntityLink).</summary>
        public readonly EntityId Target;

        /// <summary>Integridad normalizada (0..1).</summary>
        public readonly float Integrity01;

        /// <summary>Etapa actual (0 = intacto).</summary>
        public readonly int Stage;

        /// <summary>Punto del último golpe (mundo).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>Radio de la marca del golpe.</summary>
        public readonly float Radius;

        /// <summary>Quemado de la superficie (0..1).</summary>
        public readonly float Burn01;

        public SurfaceDamageCue(
            EntityId target,
            float integrity01,
            int stage,
            Vector3 worldPoint,
            float radius,
            float burn01)
        {
            Target = target;
            Integrity01 = integrity01;
            Stage = stage;
            WorldPoint = worldPoint;
            Radius = radius;
            Burn01 = burn01;
        }
    }
}
