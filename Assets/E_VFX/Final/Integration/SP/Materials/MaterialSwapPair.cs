// VFXFinal · WP-13 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Materials
{
    /// <summary>Un par "material original del juego → material nuestro" (<c>VFXF_…</c>, anexo B SP, 6).</summary>
    [Serializable]
    public struct MaterialSwapPair
    {
        [Tooltip("Material de StrategicPoint tal como lo usan los renderers del sector.")]
        public Material Original;

        [Tooltip("Material nuestro (VFXF_…): referencia las texturas del original, no las copia.")]
        public Material Replacement;

        public MaterialSwapPair(Material original, Material replacement)
        {
            Original = original;
            Replacement = replacement;
        }

        /// <summary>true si los dos materiales están y son distintos.</summary>
        public bool IsUsable => Original != null && Replacement != null && Original != Replacement;
    }
}
