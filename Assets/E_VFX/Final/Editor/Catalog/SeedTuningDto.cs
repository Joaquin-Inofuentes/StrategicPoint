// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>Campo <c>tuning</c> del seed de esquema 2, para JsonUtility (valores por defecto si la clave falta).</summary>
    [Serializable]
    public sealed class SeedTuningDto
    {
        /// <summary>Nombre de <c>EffectControlKind</c>: Event, Persistent o Screen.</summary>
        public string control = string.Empty;

        public bool warnWhenDisabled = false;

        public bool defaultEnabled = true;
    }
}
