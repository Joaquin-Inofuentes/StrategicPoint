// VFXFinal · WP-25 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Un par del intercambio por prefab: el material original de StrategicPoint, el efecto, y el material nuestro
    /// (<c>VFXF_&lt;original&gt;_&lt;efecto&gt;</c>) que generó la herramienta copiando textura y color base del original.
    /// </summary>
    [Serializable]
    public sealed class PrefabSwapPair
    {
        [Tooltip("Material del juego (no se modifica).")]
        public Material Original;

        [Tooltip("Código del efecto: SH-TR-01, SH-OP-01 o SH-OP-03.")]
        public string EffectCode;

        [Tooltip("Material nuestro (VFXF_), con la variante SP del grafo.")]
        public Material Replacement;
    }
}
