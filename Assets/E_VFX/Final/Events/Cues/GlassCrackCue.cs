// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Fractura de un vidrio (SH-TR-02).</summary>
    public readonly struct GlassCrackCue : ICue
    {
        /// <summary>Vidrio al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Punto del impacto (mundo).</summary>
        public readonly Vector3 WorldPoint;

        /// <summary>Fractura (0..1).</summary>
        public readonly float Crack01;

        /// <summary>true = el vidrio estalla.</summary>
        public readonly bool Shatter;

        /// <summary>Dirección del impacto (mundo, normalizada).</summary>
        public readonly Vector3 Direction;

        public GlassCrackCue(EntityId target, Vector3 worldPoint, float crack01, bool shatter, Vector3 direction)
        {
            Target = target;
            WorldPoint = worldPoint;
            Crack01 = crack01;
            Shatter = shatter;
            Direction = direction;
        }
    }
}
