// VFXFinal · WP-14 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings
{
    /// <summary>Ajuste de un efecto en el archivo del jugador.</summary>
    [Serializable]
    public sealed class EffectSettingData
    {
        /// <summary>Código de ficha ("SH-OP-01", "LG-04").</summary>
        public string code = string.Empty;

        /// <summary>Encendido.</summary>
        public bool enabled = true;

        /// <summary>Intensidad elegida: 0 a 1,5 (el panel muestra 0 a 150 %).</summary>
        public float intensity = 1f;
    }
}
