// VFXFinal · auditoría 25/12
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Materiales propios de lo que <see cref="SpLevelDressing"/> agrega al nivel (los llena SpRootWiring).</summary>
    [Serializable]
    public sealed class SpDressingMaterials
    {
        [Tooltip("SH-OP-02: parche de piso.")]
        public Material Terrain;

        [Tooltip("SH-OP-04: paneles que reciben sangre.")]
        public Material BloodWall;

        [Tooltip("SH-TR-02: paños de vidrio.")]
        public Material Glass;

        [Tooltip("SH-TR-02: paño en esquirlas (el shader las mueve y dibuja las grietas con sus UV).")]
        public Mesh GlassShards;

        [Tooltip("SH-EL-03: copia del caído que se disuelve.")]
        public Material Body;
    }
}
