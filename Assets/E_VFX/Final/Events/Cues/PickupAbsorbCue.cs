// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Absorción del objeto levantado hacia quien lo levantó (LG-07).</summary>
    public readonly struct PickupAbsorbCue : ICue
    {
        /// <summary>Dónde estaba el objeto (mundo).</summary>
        public readonly Vector3 Position;

        /// <summary>Quién lo levantó.</summary>
        public readonly EntityId Collector;

        /// <summary>Qué levantó.</summary>
        public readonly PickupKind Kind;

        public PickupAbsorbCue(Vector3 position, EntityId collector, PickupKind kind)
        {
            Position = position;
            Collector = collector;
            Kind = kind;
        }
    }
}
