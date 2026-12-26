// VFXFinal · WP-10 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>
    /// Cómo se configura un efecto en el panel de opciones (campo <c>tuning</c> del seed de esquema 2). Para los 29 de
    /// Fase 1 (esquema 1) el dato equivalente está en <see cref="EffectRoster"/>.
    /// </summary>
    [Serializable]
    public struct EffectTuningDefaults
    {
        /// <summary>Clase de control: evento, permanente o pantalla.</summary>
        public EffectControlKind Control;

        /// <summary>true si el panel avisa al apagarlo.</summary>
        public bool WarnWhenDisabled;

        /// <summary>true si arranca encendido.</summary>
        public bool DefaultEnabled;
    }
}
