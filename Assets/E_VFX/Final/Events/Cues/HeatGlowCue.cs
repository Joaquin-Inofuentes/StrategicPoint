// VFXFinal · WP-11 · contrato v1
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>Brasas: calor que se enfría con el tiempo (SH-EL-02).</summary>
    public readonly struct HeatGlowCue : ICue
    {
        /// <summary>Objeto al que va dirigido.</summary>
        public readonly EntityId Target;

        /// <summary>Calor inicial (0..1).</summary>
        public readonly float Heat01;

        /// <summary>Segundos hasta enfriarse del todo.</summary>
        public readonly float CoolSeconds;

        public HeatGlowCue(EntityId target, float heat01, float coolSeconds)
        {
            Target = target;
            Heat01 = heat01;
            CoolSeconds = coolSeconds;
        }
    }
}
