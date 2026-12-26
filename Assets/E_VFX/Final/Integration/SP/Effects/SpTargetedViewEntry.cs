// VFXFinal · WP-25 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Prefab de una vista dirigida (SH-OP-01, SH-OP-03, SH-TR-01) que se instancia por sector con sus objetivos.</summary>
    [Serializable]
    public sealed class SpTargetedViewEntry
    {
        public string EffectCode;

        public GameObject ViewPrefab;
    }
}
