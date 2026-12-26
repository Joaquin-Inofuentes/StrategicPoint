// VFXFinal · WP-10 · contrato v2-SP
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Events.Cues
{
    /// <summary>
    /// Cambio de ajustes de un efecto para las vistas con estado (clases Permanente y Pantalla). Lo publica el
    /// servicio de ajustes en el bus del ámbito, fuera de la compuerta.
    /// </summary>
    public readonly struct EffectTuningCue : ICue
    {
        /// <summary>Número del efecto (1 a 39).</summary>
        public readonly int EffectNumber;

        /// <summary>Encendido.</summary>
        public readonly bool Enabled;

        /// <summary>Intensidad (0 a 1,5).</summary>
        public readonly float Intensity;

        public EffectTuningCue(int effectNumber, bool enabled, float intensity)
        {
            EffectNumber = effectNumber;
            Enabled = enabled;
            Intensity = intensity;
        }
    }
}
