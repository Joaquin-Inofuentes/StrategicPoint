// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Carbonización de un objeto (SH-OP-03).</summary>
    public readonly struct BurnVisualCue : ICue
    {
        /// <summary>Objeto al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Cuánto se quemó (0..1).</summary>
        public readonly float Burn01;

        /// <summary>Calor actual (0..1).</summary>
        public readonly float Heat01;

        /// <summary>Punto donde empezó el fuego (mundo).</summary>
        public readonly Vector3 WorldOrigin;

        public BurnVisualCue(EntityId target, float burn01, float heat01, Vector3 worldOrigin)
        {
            Target = target;
            Burn01 = burn01;
            Heat01 = heat01;
            WorldOrigin = worldOrigin;
        }
    }
}
