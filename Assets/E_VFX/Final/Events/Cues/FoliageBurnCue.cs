// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Quemado de una mata de vegetación (SH-TR-01).</summary>
    public readonly struct FoliageBurnCue : ICue
    {
        /// <summary>Mata a la que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Cuánto se quemó (0..1).</summary>
        public readonly float Burn01;

        public FoliageBurnCue(EntityId target, float burn01)
        {
            Target = target;
            Burn01 = burn01;
        }
    }
}
