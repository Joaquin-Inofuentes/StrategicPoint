// VFXFinal · WP-14 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Ajustes de accesibilidad.</summary>
    [Serializable]
    public sealed class AccessibilitySettingsData
    {
        /// <summary>Limita a <see cref="SettingsLimits.FlashCap"/> la intensidad de los efectos con destellos.</summary>
        public bool reduceFlashes;

        /// <summary>Escala del temblor de pantalla: 0 = sin temblor, 1 = el de diseño.</summary>
        public float shakeScale = 1f;
    }
}
